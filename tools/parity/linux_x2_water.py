"""Verify the X2 stage 03 BG3 surface in private Linux BizHawk 2.11 captures.

Use --capture with a new non-Git directory and the matching inputs. To
repeat the comparison offline, keep those directories at the same paths.
Only the JSON receipt printed to stdout is suitable for publication.
"""
import argparse
from collections import Counter
import csv
from hashlib import sha256
import json
from pathlib import Path
import sys

import linux_movie_audit as audit
from linux_movie_audit import ROOT, digest, require
from linux_wram_reference import sea_reference


WINDOWS = ((1, 2), (89, 137), (5838, 5845), (5955, 5999), (6016, 6021))
INDICES = [i for a, b in WINDOWS for i in range(a, b+1)]
# BG1–BG4 then OBJ priorities 0–3. Normal leaves the original settings intact.
PLANES = {"normal": None, "bg12obj": "11011111", "bg123": "11110000", "obj": "00001111"}
SIZES = {"WRAM": 131072, "VRAM": 65536, "CGRAM": 512, "OAM": 544, "APURAM": 65536}
FIELDS = "frame lag stage x256 y256 action step hp rng cameraX cameraY".split()
POINTS = ((5967, 10, 87, 0), (5968, 10, 87, 0), (5968, 105, 90, 24), (5968, 105, 91, 24))


def script(root, mode):
    """Reuse the version, sound, speed and read-only checks of the paired trials."""
    source = audit.render(root, "X2", "normal")
    require(source.count("local LAST = 60") == source.count("local function sample(i)") ==
            source.count(" file:write(i)") == source.count(" client.screenshot") == 1,
            "Review capture template changes")
    source = source.replace("local LAST = 60", f"local LAST = {INDICES[-1]}")
    mask = PLANES[mode]
    flags = "" if mask is None else "emu.setrenderplanes(" + ",".join(
        "true" if bit == "1" else "false" for bit in mask) + ")"
    helper = """
local function dump(i,dom,n)
 local stream=assert(io.open(out..i.."-"..dom..".bin","wb"))
 local bytes=memory.read_bytes_as_array(0,n,dom)
 local base=bytes[0]~=nil and 0 or 1
 for p=base,n+base-1,256 do
  stream:write(string.char(table.unpack(bytes,p,math.min(p+255,n+base-1))))
 end
 stream:close()
end
""" + flags + "\n"
    source = source.replace("local function sample(i)", helper+"local function sample(i)")
    window = " or ".join(f"(i>={a} and i<={b})" for a, b in WINDOWS)
    progress = ' if i%120==0 then put("heartbeat",i) end\n' if mode == "normal" else ""
    source = source.replace(" file:write(i)", progress+f" if not ({window}) then return end\n file:write(i)")
    if mode == "normal":
        source = source.replace(" client.screenshot", """ dump(i,"WRAM",8192)
 dump(i,"CGRAM",512)
 dump(i,"OAM",544)
 dump(i,"VRAM",65536)
 client.screenshot""")
    return source


def private(path):
    full = path.resolve()
    require(not path.is_symlink() and not any((d / ".git").exists() for d in (full, *full.parents)),
            "Choose a private directory outside Git")
    return full


def check_mode(folder, mode, ref):
    portable = folder / "emulator"
    movie = folder / "recording.bk2"
    game, length = audit.inspect(movie, folder / "source.sfc", portable / "Firmware/SNES_cx4.rom")
    require((game, length) == ("X2", 6086) and digest(movie) == ref["movieSha256"],
            "Different recording or hardware")
    require((folder / "read.lua").read_text("utf-8") == script(folder, mode), "Unexpected layer observer")
    proof = (folder / "runtime.txt").read_text("utf-8").splitlines()
    expected = ("version 2.11 Lua 5.4", "image SNES "+audit.REVISIONS["X2"].upper(),
                "movie true true 6086 PLAY true", "core BSNESv115+ BSNESv115+",
                f"verified {INDICES[-1]+1} normal false 100 true 0")
    require(all(line in proof for line in expected), "Incomplete layer playback")
    module = audit.MODULES[audit.CORES["X2"]]
    build = (digest(portable / "EmuHawk.exe"), digest(portable / "dll" / (module+".zst")))
    return build, audit.playback_checks(folder, "normal", "X2")


def read_tables(folders):
    base = folders["normal"]
    tables = []
    for name, fields in (("frames.csv", FIELDS), ("domains.csv", ["frame", *[f"{k}:{v}" for k, v in SIZES.items()]])):
        raw = (base / name).read_bytes()
        require(all((p / name).read_bytes() == raw for p in folders.values()), "Planes changed "+name)
        rows = list(csv.reader(raw.decode("ascii").splitlines()))
        require(rows and rows[0] == fields and all(len(row) == len(fields) for row in rows)
                and [int(row[0]) for row in rows[1:]] == INDICES, "Bad layer records in "+name)
        tables.append({int(row[0]): dict(zip(fields, row)) for row in rows[1:]})
    return tuple(tables)


def u16(data, a):
    return data[a] | (data[a+1] << 8)


def rgb5(pixel):
    r, g, b = pixel
    return (r >> 3) | ((g >> 3) << 5) | ((b >> 3) << 10)


def half(first, second):
    """Round down in each five-bit channel, masking each channel's low bit before shifting."""
    return (first & second) + (((first ^ second) & 0x7BDE) >> 1)


def tile_pixel(vram, start, tile, x, y, planes):
    """Decode just the requested index in SNES planar VRAM, with byte addresses."""
    addr = start + tile * planes * 8 + y * 2
    return sum(((vram[addr + (n//2)*16 + (n & 1)] >> (7-x)) & 1) << n for n in range(planes))


def background(vram, x, y):
    """Return the BG3 map word and CGRAM index, or zero for a transparent texel."""
    x, y = x & 255, y & 511
    word = u16(vram, 0x1000+2*((y//8)*32+x//8))
    px = 7-(x & 7) if word & 0x4000 else x & 7
    py = 7-(y & 7) if word & 0x8000 else y & 7
    index = tile_pixel(vram, 0, word & 1023, px, py, 2)
    return word, ((word >> 10) & 7)*4 + index if index else 0


def object_index(oam, vram, slot, x, y):
    """Only for the two observed 16×16 OBJ records, using the VRAM byte base $C000."""
    left, top, number, attr = oam[4*slot:4*slot+4]
    high = (oam[512+slot//4] >> (2*(slot % 4))) & 3
    require(high == 2 and attr & 1 == 0, "Expected a 16×16 OBJ on the first page")
    px, py = x-left, (y-top) & 255
    require(0 <= px < 16 and py < 16, "Point outside the specified OBJ")
    px = 15-px if attr & 0x40 else px
    py = 15-py if attr & 0x80 else py
    tile = ((number + (py//8)*16) & 0xF0) | ((number + px//8) & 15)
    index = tile_pixel(vram, 0xC000, tile, px & 7, py & 7, 4)
    require(index, "Transparent OBJ at sample point")
    return tile, attr, 128 + ((attr >> 1) & 7)*16 + index


def read_scene(path, ref):
    raw = path.read_bytes().replace(b"\r\n", b"\n")
    require(b"\r" not in raw and sha256(raw.replace(b"\n", b"\r\n")).hexdigest().upper()
            == ref["captureFiles"]["scene.csv"], "Different full scene reference")
    ordered = list(csv.DictReader(raw.decode("ascii").splitlines()))
    require([int(row["frame"]) for row in ordered] == list(range(6087)), "Scene frame order")
    return ordered


def state(folder, i, row, domains, scene):
    values = {}
    for name, size in SIZES.items():
        if name == "APURAM":
            continue
        data = (folder / f"{i}-{name}.bin").read_bytes()
        require(len(data) == (8192 if name == "WRAM" else size), f"Unexpected {name} size at {i}")
        if name != "WRAM":
            require(sha256(data).hexdigest().upper() == domains[f"{name}:{size}"],
                    f"{name} differs from domain log at {i}")
        values[name] = data
    w = values["WRAM"]
    fields = [i, 0, w[0x1FAD], int.from_bytes(w[0x9DC:0x9DF], "little"),
              int.from_bytes(w[0x9DF:0x9E2], "little"), w[0x9DA], w[0x9DB], w[0x9FF],
              u16(w, 0x9D6), u16(w, 0x1E5D), u16(w, 0x1E60)]
    require([int(row[k]) for k in FIELDS] == fields and fields[2] == 3, f"WRAM/row mismatch at {i}")
    fields = ("frame", "lag", "stage", "x256", "y256", "hp", "cameraX", "cameraY")
    earlier = ("frame", "lag", "stage", "playerX", "playerY", "playerHP", "camX", "camY")
    require(all(row[k] == scene[target] for k, target in zip(fields, earlier))
            and domains["CGRAM:512"] == scene["cgram"], f"Different scene at {i}")
    require(w[0x1838] == 1 and w[0x1842] == 0x20 and u16(w, 0x1F40) == 0
            and w[0xC1:0xC3] == bytes((0x17, 0x13)) and w[0xC7] == 0 and w[0xC9] == 2
            and w[0xCA] in (0x5F, 0x7F) and w[0xCE:0xD0] == bytes((10, 9)),
            f"Unrecognized controller at {i}")
    height = u16(w, 0x184C)
    horizontal = u16(w, 0xBD)
    vertical = int.from_bytes(w[0xBF:0xC1], "little", signed=True)
    require(horizontal == int(row["cameraX"]) and vertical == min(8, int(row["cameraY"])-height),
            f"Unexpected scroll at {i}")
    return values, (horizontal, vertical, height, w[0xCA], w[0x1FB4])


def read_screens(folders, i, hashes):
    from PIL import Image
    screens = {}
    for mode, folder in folders.items():
        with Image.open(folder / f"native-{i}.png") as img:
            require(img.size == (256, 224) and img.mode == "RGB", f"Unexpected capture format at {i}")
            hashes[mode].update(sha256(img.convert("RGBA").tobytes()).digest())
            screens[mode] = img.copy()
    return screens


def first_wet(vertical):
    """For the sampled VOFS interval only, with a transparent preceding page."""
    require(-224 <= vertical <= 8, "Outside sampled layout")
    return max(0, -vertical-1)


def pixel_samples(i, images, ram, dx, dy):
    v, c, oam = (ram[name] for name in ("VRAM", "CGRAM", "OAM"))
    result = []
    for frame, x, y, slot in POINTS:
        if frame != i:
            continue
        w = ram["WRAM"]
        word, index = background(v, x+dx, y+1+dy)
        tile, attr, selector = object_index(oam, v, slot, x, y)
        source = u16(c, 2*selector)
        colors = {k: rgb5(img.getpixel((x, y))) for k, img in images.items()}
        bg = u16(c, index*2) if index else None
        require(source == colors["bg12obj"] == colors["obj"] and colors["normal"] != colors["bg123"],
                f"Failed to isolate winning OBJ at {frame}, ({x},{y})")
        require(colors["normal"] == (half(source, bg) if index else source), "Point blend mismatch")
        result.append(dict(frame=i, x=x, y=y, slot=slot, objTile=tile, objAttr=attr, objCgram=selector,
                           objColor=source, mapWord=word, bgCgram=index or None, bgColor=bg,
                           final=colors["normal"], withoutOBJ=colors["bg123"],
                           playerX256=int.from_bytes(w[0x9DC:0x9DF], "little"),
                           playerY256=int.from_bytes(w[0x9DF:0x9E2], "little"),
                           action=w[0x9DA], step=w[0x9DB], imageSet=w[0x9EE], image=w[0x9EF],
                           marker=w[0x9E7], cameraX=u16(w, 0x1E5D), cameraY=u16(w, 0x1E60)))
    return result


def scan(images, pattern, cgram, dx, dy, i):
    """Use the matched no-BG3 output as a measured input. Predict the normal image."""
    from PIL import ImageChops
    normal, lower = images["normal"], images["bg12obj"]
    box = ImageChops.difference(normal, lower).getbbox()
    first = first_wet(dy)
    require(box and box == (0, first, 256, 224), f"Unexpected first changed row at {i}")
    top, sub = normal.load(), lower.load()
    colors = [u16(cgram, 2*k) for k in range(16)]
    used = Counter()
    for y in range(224):
        indices = pattern[(y+dy+1) & 511]
        for x in range(256):
            index = indices[(x+dx) & 255]
            value = rgb5(sub[x, y])
            expected = half(colors[index], value) if index else value
            if expected != rgb5(top[x, y]):
                raise ValueError(f"Unexpected RGB5 result at {i}, ({x},{y})")
            used[index] += 1
    return first, used


def verify(folders, scene_path):
    ref = sea_reference()
    scene = read_scene(scene_path, ref)
    builds, warnings = set(), {}
    for mode, folder in folders.items():
        build, alert = check_mode(folder, mode, ref)
        builds.add(build)
        warnings[mode] = alert
    require(len(builds) == 1 and set(folders) == set(PLANES), "Mixed builds or missing layer control")
    executable, module = builds.pop()
    rows, domains = read_tables(folders)
    base = folders["normal"]
    hashes = {mode: sha256() for mode in folders}
    memory = sha256()
    scroll, traces, samples, counts, instants = {}, [], [], Counter(), []
    tile_bytes, pattern = None, None
    for i in INDICES:
        ram, scroll[i] = state(base, i, rows[i], domains[i], scene[i])
        memory.update(ram["WRAM"])
        images = read_screens(folders, i, hashes)
        vram, cgram = ram["VRAM"], ram["CGRAM"]
        sources = vram[:96]+vram[0x1000:0x2000]
        if pattern is None:
            expected = [0x2802 + k % 4 for k in range(32)] + [0x2C01]*992 + [0]*1024
            require(expected == [u16(vram, 0x1000+2*j) for j in range(2048)], "Unexpected BG3 layout")
            tile_bytes = sources
            pattern = [bytes(background(vram, x, y)[1] for x in range(256)) for y in range(512)]
        require(sources == tile_bytes and u16(cgram, 26) == 0x1840, "BG3 sources changed")
        _, vertical, height, math, checkpoint = scroll[i]
        if i-1 not in scroll:
            continue
        dx, dy = scroll[i-1][:2]
        line, used = scan(images, pattern, cgram, dx, dy, i)
        counts.update(used)
        if first_wet(vertical) != line:
            instants.append(i)
        samples.extend(pixel_samples(i, images, ram, dx, dy))
        traces.append([i, checkpoint, int(rows[i]["cameraY"]), height, math,
                       vertical, dy, line, *[u16(cgram, j*2) for j in (9, 10, 11)]])
    require(len(traces) == len(INDICES)-len(WINDOWS) and len(samples) == len(POINTS),
            "Missing adjacent pair or OBJ sample")
    require(instants and sum(counts.values()) == 256*224*len(traces), "Ineffective scroll control")
    return dict(scope="X2 BG3 water compositing using a measured image without BG3 as the lower operand.",
                game="X2", core=audit.CORES["X2"], romSha1=audit.REVISIONS["X2"], cx4Sha1=audit.CX4,
                movieSha256=ref["movieSha256"], emuhawkSha256=executable, waterboxFileSha256=module,
                windows=[list(w) for w in WINDOWS], capturedPerProcess=len(INDICES),
                planeSettings=PLANES, identicalDomainLogSha256=digest(base/"domains.csv"),
                identicalPlayerLogSha256=digest(base/"frames.csv"),
                sceneCrlfSha256=ref["captureFiles"]["scene.csv"],
                lowWramSha256=memory.hexdigest().upper(), bg3BytesSha256=sha256(tile_bytes).hexdigest().upper(),
                sequenceRgbaSha256={k: h.hexdigest().upper() for k, h in hashes.items()},
                comparedImages=len(traces), matchedRgb5Pixels=sum(counts.values()),
                pixelsByIndex={str(k): v for k, v in sorted(counts.items())},
                differentRowsWithCurrentScroll=instants,
                fields="frame checkpoint cameraY height cgadsub currentVofs previousVofs firstWet c9 c10 c11".split(),
                rows=traces, samples=samples, warnings=warnings)


def run(opt):
    base = private(opt.output)
    folders = {key: private(base/key) for key in PLANES}
    if opt.replacement:
        require(not opt.capture, "A replacement is for offline verification only")
        folders["normal"] = private(opt.replacement)
    require(len(set(folders.values())) == len(PLANES), "Reused capture path")
    if opt.capture:
        require(sys.platform == "linux" and opt.movie and opt.rom and opt.cx4 and opt.timeout > 0
                and opt.emulator and opt.emulator.is_file() and opt.emulator.name == "EmuHawk.exe",
                "Require EmuHawk.exe, a private BK2, the matching ROM and CX4")
        ref = sea_reference()
        read_scene(opt.scene, ref)
        require(digest(opt.movie) == ref["movieSha256"] and
                audit.inspect(opt.movie, opt.rom, opt.cx4) == ("X2", 6086), "Different movie")
        base.mkdir(mode=0o700, parents=True, exist_ok=False)
        for mode, folder in folders.items():
            audit.capture(folder, opt.emulator, opt.movie, opt.rom, opt.cx4, "X2", "normal",
                          opt.timeout, script_text=script(folder, mode))
    return verify(folders, opt.scene)


def main():
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("--output", type=Path, required=True, help="Private layer directories")
    cli.add_argument("--scene", type=Path, required=True, help="Private Sea Canthller scene.csv")
    cli.add_argument("--capture", action="store_true", help="Run four new private processes before checking")
    cli.add_argument("--timeout", type=int, default=1200)
    cli.add_argument("--replacement", type=Path, help="Offline alternate normal directory after an interrupted run")
    for name in ("emulator", "movie", "rom", "cx4"):
        cli.add_argument("--"+name, type=Path)
    print(json.dumps(run(cli.parse_args()), indent=2))


if __name__ == "__main__":
    main()
