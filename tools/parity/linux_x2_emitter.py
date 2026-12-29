"""B158. Check the first Sea Canthller mouth overlaps in the private X2 recording."""
import argparse
import csv
from hashlib import sha256
import json
from pathlib import Path

import linux_movie_audit as audit
import linux_x2_cx4 as window
from linux_wram_reference import sea_reference
from linux_x2_water import PLANES, background, half, private, rgb5, tile_pixel, u16
from linux_movie_audit import digest, require

ACTIVE = (216, 605)
PUBLISH = r"""
local ports=assert(io.open(out.."ports.csv","w"))
ports:write("frame,at,value,pc,tick,v,h,clock\n")
local function watch()
 for _,base in ipairs({0,0x030000,0x060000,0x070000,0x080000}) do
  for _,reg in ipairs({0x2123,0x2124,0x2125,0x212A,0x212B,0x212C,0x212D,0x212E,0x212F,0x2130,0x2131,0x2132,0x420C,0x2101,0x2105,0x2109,0x210C}) do
   local bus=base+reg
   local key=event.on_bus_write(function(at,value)
    local r=emu.getregisters()
    ports:write(table.concat({emu.framecount()+1,at,value%256,r.PC,emu.totalexecutedcycles(),r.V,r.H,b(0x9CC)},","),"\n")
   end,bus,"Screen flags "..bus,"System Bus")
   assert(key and #key>1)
  end
 end
end
watch()
local function dump(i,dom,n,start,label)
 local stream=assert(io.open(out..i.."-"..(label or dom)..".bin","wb"))
 local bytes=memory.read_bytes_as_array(start or 0,n,dom)
 local first=bytes[0]~=nil and 0 or 1
 for p=first,n+first-1,256 do
  stream:write(string.char(table.unpack(bytes,p,math.min(p+255,n+first-1))))
 end
 stream:close()
end
local function details(i)
 if i<@FIRST@ or i>@FINAL@ then return end
 dump(i,"OAM",544)
 dump(i,"CGRAM",512)
 dump(i,"WRAM",8192)
 dump(i,"WRAM",1024,0x1E000,"edges")
 dump(i,"VRAM",65536)
 ports:flush()
end
"""


def observer(folder, view):
    mode = "paused-a" if view == "paused-a" else "normal"
    src = window.script(folder, mode)
    needle = "local function sample(i)"
    require(src.count(needle) == src.count(" client.screenshot") == src.count("\nlog:close()") == 1,
            "Review the audit template")
    if view == "normal":
        obs = PUBLISH.replace("@FIRST@", str(ACTIVE[0])).replace("@FINAL@", str(ACTIVE[1]))
        return (src.replace(needle, obs+needle).replace(" client.screenshot", " details(i)\n client.screenshot")
                .replace("\nlog:close()", "\nports:close()\nlog:close()"))
    if view == "paused-a":
        return src
    mask = PLANES[view]
    select = "emu.setrenderplanes(" + ",".join("true" if c == "1" else "false" for c in mask) + ")\n"
    return src.replace(needle, select+needle)


def capture(root, view, emulator, movie, rom, cx4, timeout):
    ref = sea_reference()
    require(digest(movie) == ref["movieSha256"] and audit.inspect(movie, rom, cx4) == ("X2", 6086),
            "Check movie, ROM and CX4")
    folder = private(root)/view
    mode = "paused-a" if view == "paused-a" else "normal"
    audit.capture(folder, emulator, movie, rom, cx4, "X2", mode, timeout,
                  script_text=observer(folder, view), x11_shm=False)


DEST = audit.ROOT / "docs/parity/cloud-reviews/b158-emitter.json"
PLANE_DEST = DEST.with_name("b158-planes.json")
REFERENCE = audit.ROOT / "docs/parity/native-cx4-windows/movie.json"
POINTS = (346, 347, 432, 433)
REGISTERS = (0x2123, 0x2124, 0x2125, 0x212C, 0x212D, 0x2130, 0x2131, 0x420C)


def checked_run(base, view):
    """Require the established image, movie, core, device, input and memory receipts."""
    reference = json.loads(REFERENCE.read_bytes())
    folder = private(base/view)
    mode = "paused-a" if view == "paused-a" else "normal"
    require((folder/"read.lua").read_text(encoding="utf-8") == observer(folder, view),
            "Unexpected Lua observer")
    movie = folder/"recording.bk2"
    cx4 = folder/"emulator/Firmware/SNES_cx4.rom"
    require(audit.inspect(movie, folder/"source.sfc", cx4) == ("X2", 6086), "Wrong input or hardware")
    run = audit.read_run(folder, mode, "X2", 6086, visits=window.LAST+1)
    for key, saved in (("movie", "movieSha256"), ("rom", "romSha1"),
                       ("emulator", "emuHawkSha256"), ("core", "coreFileSha256")):
        require(run[key] == reference[saved], "Wrong " + key)
    require(set(run["dimensions"]) == {(256, 224)}, "Expected native video dimensions")
    for name, value in reference["hashes"].items():
        require(digest(folder/name) == value, "Recheck " + name)
    require(digest(folder/"edges.csv") == reference["commandTraceSha256"], "Different CX4 commands")
    checksum = sha256("".join(run["images"].values()).encode("ascii")).hexdigest()
    if view in ("normal", "paused-a"):
        require(checksum == reference["pngListSha256"], "Different frame sequence")
    return run, checksum


def publication_trace(folder):
    ports = {}
    direct = []
    with (folder/"ports.csv").open(encoding="ascii", newline="") as stream:
        rows = csv.DictReader(stream)
        require(rows.fieldnames == "frame at value pc tick v h clock".split(), "Unexpected port fields")
        last = -1
        for record in rows:
            frame, bus, value, pc, tick, v, h, clock = map(int, record.values())
            require(0 < frame <= window.LAST and 0 <= value <= 255 and tick > last,
                    "Nonconsecutive port trace")
            last = tick
            key = bus & 65535
            if key in (0x212A, 0x212B, 0x212E, 0x212F) and frame <= POINTS[-1]+1:
                direct.append((frame, key, value, pc, clock))
            if key in REGISTERS:
                ports.setdefault(frame, {})[key] = (value, clock, pc)
    require(direct == [(219, k, value, pc, 193) for k, value, pc in (
        (0x212A, 0, 0x0391CB), (0x212B, 0, 0x0391D1),
        (0x212E, 0x17, 0x0391D9), (0x212F, 0x13, 0x0391E1))], "Unexpected direct window setup")
    return ports


def command(row):
    """The wide endpoint words can cross zero. Only the low byte selects each slope."""
    center = (row["angle"]-128) & 255
    narrow = row["pc"] == "039324"
    spread = 0 if narrow else 16
    return (row["cx"], row["cy"], row["x"]+23, row["y"]+24,
            (center-spread) & 65535, center+spread, 256 if narrow else 0)


def point_owner(oam, vram, x, y):
    """First nontransparent 8×8 or 16×16 OBJ in the recorded, unrotated order."""
    for slot in range(128):
        a, b, number, attr = oam[slot*4:slot*4+4]
        flags = (oam[512+slot//4] >> (2*(slot % 4))) & 3
        a -= (flags & 1)*256
        side = 16 if flags & 2 else 8
        dx, dy = x-a, (y-b) & 255
        if not (0 <= dx < side and dy < side):
            continue
        if attr & 64:
            dx = side-1-dx
        if attr & 128:
            dy = side-1-dy
        tile = ((number+(dy//8)*16) & 240) | ((number+dx//8) & 15)
        ink = tile_pixel(vram, 0xC000+(attr & 1)*0x2000, tile, dx & 7, dy & 7, 4)
        if ink:
            return slot, a, b, number, attr, 128+((attr >> 1) & 7)*16+ink
    return None


def setup(row, flags):
    clock = row["clock"]
    require(all(flags[key][1] == clock for key in REGISTERS), "Wrong submitted clock")
    values = [flags[key][0] for key in REGISTERS]
    require(values == [34 if row["pc"] == "039324" else 0, 2, 0 if clock & 1 else 34,
                       23, 19, 130, 127, 12], "Different beam settings")
    require([flags[k][2] for k in REGISTERS] ==
            [0x7E210E, 0x7E2113, 0x7E2118, 0x7E2339, 0x7E233E, 0x7E2104, 0x7E2109, 0x7E2319],
            "Unexpected publishing instruction")
    return values


def predicted(row, pair):
    from native_cx4_windows import edges
    result = edges(command(row))
    offset = 512*(row["clock"] & 1)
    for page, key in enumerate(("left", "right")):
        start = offset+page*256
        data = pair[start:start+226]
        require(sha256(data).hexdigest().upper() == row[key] and
                data == bytes(e[page] for e in result[:226]), "Boundary mismatch")
    return result


def mouth_bounds(row):
    """Bounding box of the two lower cells. This can only exclude, never establish, an overlap."""
    x = row["x"]-row["cx"]
    y = row["y"]-row["cy"]
    return x+14, x+29, y+24, y+31


def possible(row, edges):
    left, right, top, bottom = mouth_bounds(row)
    if bottom < 0 or top >= 224:
        return False
    return any(max(0, left, a) <= min(255, right, b)
               for a, b in edges[max(0, top):min(224, bottom+1)])


def input_bytes(folder, i, name, size, run=None):
    raw = (folder/f"{i}-{name}.bin").read_bytes()
    require(len(raw) == size, f"Short {name} at {i}")
    if run is not None:
        digest_cell = run["rows"][i][run["fields"].index(f"{name}:{size}")]
        require(sha256(raw).hexdigest().upper() == digest_cell, f"Wrong {name} on {i}")
    return raw


def mouth_pixels(oam, vram, row, edges):
    x0, x1, y0, y1 = mouth_bounds(row)
    overlaps = []
    for y in range(max(0, y0), min(223, y1)+1):
        left, right = edges[y]
        for x in range(max(0, left, x0), min(255, right, x1)+1):
            hit = point_owner(oam, vram, x, y)
            if hit and hit[3] in (0xDE, 0xDF) and hit[4] == 0x6D and hit[2] == y0 and hit[1] == (
                    x0+8 if hit[3] == 0xDE else x0):
                overlaps.append((x, y, hit))
    return overlaps


def sample(folder, run, row, edges, flags):
    from PIL import Image
    i = row["frame"]
    screen = i+1
    ports = setup(row, flags)
    w = input_bytes(folder, i, "WRAM", 8192)
    shown = input_bytes(folder, screen, "WRAM", 8192)
    slot = row["slot"]
    require(slot == 0xED8 and w[slot+10] == 0x2A and w[u16(w, slot+0x33)+10] == 0x29
            and [u16(w, 0x1E5D), u16(w, 0x1E60)] == [row["cx"], row["cy"]]
            and w[0x1FAD] == 3 and w[0x9CC] == row["clock"]
            and [u16(w, slot+k) for k in (5, 8)] == [row["x"], row["y"]], "Wrong linked part")
    require(w[0x95C:0x96A] == shown[0x90C:0x91A] and
            w[0x1FA8:0x1FAC] == bytes((23, 19, 0, 0)) and
            [w[k] for k in (0xC5, 0xC6, 0xC8, 0xC1, 0xC2, 0xC9, 0xCA, 0xC4)] == ports,
            "Wrong control buffer or interrupt latches")
    for channel, start in enumerate((0x90C, 0x913)):
        address = 0xE000+(row["clock"] & 1)*512+channel*256
        require([shown[start], u16(shown, start+1), shown[start+3], u16(shown, start+4), shown[start+6]]
                == [240, address, 241, address+112, 0], "Unexpected HDMA row selection")
    require(u16(w, 0xBD) == row["cx"] and u16(w, 0xBF) == 8 and w[0xCE:0xD0] == bytes((10, 9)),
            "Unexpected BG3 layout or scroll")
    oam = input_bytes(folder, screen, "OAM", 544, run)
    vram = input_bytes(folder, screen, "VRAM", 65536, run)
    colors = input_bytes(folder, screen, "CGRAM", 512, run)
    y0 = mouth_bounds(row)[2]
    overlaps = mouth_pixels(oam, vram, row, edges)
    require(overlaps, "No winning opaque mouth sample")
    x, y, owner = overlaps[0]
    require(y == y0+1 and edges[y0] == (255, 0) and owner[3] == 0xDE,
            "First nonempty row or winning cell changed")
    before = point_owner(oam, vram, x, y0)
    require(before and before[:5] == owner[:5], "Adjacent row belongs to a different OBJ")
    inks = [u16(colors, v[-1]*2) for v in (before, owner)]
    water = [background(vram, x+u16(w, 0xBD), k+1+u16(w, 0xBF))[1] for k in (y0, y)]
    require(water == [13, 13], "Need the same opaque BG3 index on both rows")
    bg = u16(colors, 2*water[0])
    with Image.open(folder/f"native-{screen}.png") as frame:
        displayed = [rgb5(frame.getpixel((x, k))) for k in (y0, y)]
    require(displayed[0] == half(inks[0], bg) and displayed[1] != half(inks[1], bg),
            "The window boundary does not match the BG3 test")
    if row["clock"] & 1:
        require(displayed[1] == inks[1], "Unmasked pixel lost its OBJ color")
    else:
        require(displayed[1] != inks[1], "Masked pixel retained its OBJ color")
    return dict(input=i, display=screen, tick=row["clock"], phase=row["phase"], angle=row["angle"],
                child=[row["x"], row["y"]], camera=[row["cx"], row["cy"]],
                cell=[w[slot+k] for k in (0x16, 0x17, 0x0F)], command=list(command(row)),
                ports=ports, overlapCount=len(overlaps), x=x, y=y, oam=owner[0], water=bg,
                objectColors=inks, displayed=displayed)


def evidence(root):
    folder = private(root/"normal")
    run, checksum = checked_run(root, "normal")
    ports = publication_trace(folder)
    first = {}
    count = 0
    points = []
    for row in window.entries(folder/"edges.csv"):
        i = row["frame"]
        if i > POINTS[-1] or row["pc"] not in ("039242", "039324"):
            continue
        bounds = predicted(row, input_bytes(folder, i, "edges", 1024))
        count += 1
        if possible(row, bounds):
            key = (row["pc"], row["clock"] & 1)
            first.setdefault(key, i)
        if i in POINTS:
            points.append(sample(folder, run, row, bounds, ports[i+1]))
    require(first == {("039242", 1): 346, ("039242", 0): 347, ("039324", 1): 432, ("039324", 0): 433},
            "Earlier overlap candidate")
    require(tuple(p["input"] for p in points) == POINTS and count == 209, "Incomplete command set")
    return dict(revision=run["rom"], core=audit.CORES["X2"], frames=window.LAST+1,
                pngListSha256=checksum, edgeCopies=count, points=points)


def publication(row, ports):
    """Match the next window write to the submitted logic clock, including a held post."""
    for step in (1, 2):
        screen = row["frame"]+step
        if 0x2125 in ports.get(screen, {}):
            setup(row, ports[screen])
            return screen
    raise ValueError(f"No window publication after {row['frame']}")


def check_pixel(clock, source, normal, without_obj, without_bg3):
    """Both disabled-plane runs must distinguish the two explanations."""
    require(normal == without_bg3, "BG3 still changes the pixel inside the window")
    if clock & 1:
        require(normal == source and normal != without_obj, "Missing OBJ on odd submission")
    else:
        require(normal == without_obj and normal != source, "Visible OBJ on even submission")


def plane_evidence(root):
    """Check three complete video runs and the bounded interval with raw display domains."""
    from collections import Counter
    from PIL import Image
    from native_obj_order import unpack, row_budget
    views = ("normal", "bg123", "bg12obj")
    folder = private(root/"normal")
    checks = {}
    for view in views:
        run, checks[view] = checked_run(root, view)
        if view == "normal":
            base = run
        else:
            for key in ("fields", "states", "rows", "emulator", "movie", "rom", "core"):
                require(base[key] == run[key], f"{view} changed {key}")
    require(len(set(checks.values())) == len(views), "A disabled plane had no effect")
    ports = publication_trace(folder)
    counts = {beam: Counter() for beam in ("wide", "narrow")}
    controls, delayed = [], []
    last = -1
    for row in window.entries(folder/"edges.csv"):
        i = row["frame"]
        if i > ACTIVE[1]-2 or row["pc"] not in ("039242", "039324"):
            continue
        bounds = predicted(row, input_bytes(folder, i, "edges", 1024))
        screen = publication(row, ports)
        require(screen > last, "Repeated or reversed display")
        last = screen
        tier = "wide" if row["pc"] == "039242" else "narrow"
        parity = "Odd" if row["clock"] & 1 else "Even"
        c = counts[tier]
        c["commands"] += 1
        if screen == i+2:
            delayed.append(i)
            c["deferred"] += 1
        if not possible(row, bounds):
            continue
        c["candidates"] += 1
        oam = input_bytes(folder, screen, "OAM", 544, base)
        vram = input_bytes(folder, screen, "VRAM", 65536, base)
        colors = input_bytes(folder, screen, "CGRAM", 512, base)
        hits = mouth_pixels(oam, vram, row, bounds)
        if not hits:
            continue
        entries = unpack(oam)
        for y in {p[1] for p in hits}:
            sprites, tiles = row_budget(entries, y)
            require(sprites <= 32 and tiles <= 34, "Need overflow analysis")
        c["displays"+parity] += 1
        c["pixels"+parity] += len(hits)
        if screen == i+2:
            c["deferredDisplays"] += 1
            c["deferredPixels"] += len(hits)
        points = [(x, y) for x, y, _ in hits]
        if i in POINTS:
            points.append((hits[0][0], hits[0][1]-1))
        values = []
        for view in views:
            with Image.open(root/view/f"native-{screen}.png") as image:
                values.append([rgb5(image.getpixel(point)) for point in points])
        for pos, (_, _, hit) in enumerate(hits):
            check_pixel(row["clock"], u16(colors, hit[-1]*2), *(sample[pos] for sample in values))
        if i in POINTS:
            controls.append(dict(input=i, display=screen, x=points[0][0], y=points[0][1],
                                 **{view: [v[-1], v[0]] for view, v in zip(views, values, strict=True)}))
    require(delayed == [248, 258, 265, 271, 278, *range(510, 604, 2)], "Unexpected held window")
    require([p["input"] for p in controls] == list(POINTS), "Missing first crossing")
    return dict(views={k: PLANES[k] for k in views}, frames=window.LAST+1,
                pngListSha256=checks, counts=counts, lastDisplay=last, controls=controls)



def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--planes", action="store_true", help="Also check separate OBJ and BG3 omissions")
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--timeout", type=int, default=2400)
    for name in ("emulator", "movie", "rom", "cx4"):
        parser.add_argument("--"+name, type=Path)
    args = parser.parse_args()
    root = private(args.output)
    if args.capture:
        if not (args.emulator and args.emulator.name == "EmuHawk.exe" and args.movie and args.rom and args.cx4):
            parser.error("Supply --emulator, --movie, --rom and --cx4")
        root.mkdir(parents=True, mode=0o700, exist_ok=False)
        for view in (("normal", "bg123", "bg12obj") if args.planes else ("normal",)):
            capture(root, view, args.emulator.resolve(), args.movie, args.rom, args.cx4, args.timeout)
    data = evidence(root)
    reports = {DEST: data}
    if args.planes:
        reports[PLANE_DEST] = plane_evidence(root)
    for target, report in reports.items():
        if args.write:
            target.write_text(json.dumps(report, indent=2)+"\n", encoding="utf-8")
        else:
            require(report == json.loads(target.read_bytes()), "Recheck "+target.name)
    print("Verified", data["edgeCopies"], "edge copies and", len(data["points"]), "overlaps")


if __name__ == "__main__":
    main()
