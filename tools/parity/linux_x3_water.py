"""Audit X3 stage 04 BG3, the door release and the final scanline on BSNESv115+.

Only the numeric receipt and generated Markdown belong in the checkout.
Use the reviewed private recipe directory to capture, or verify an existing
private capture directory with --output alone. Never run arbitrary Lua.
"""
import argparse
from collections import Counter
import csv
from hashlib import sha1, sha256
import json
from pathlib import Path
import re
import sys

import linux_movie_audit as audit
from linux_movie_audit import require, digest
from linux_x2_water import (PLANES, SIZES, background, half, object_index,
                            private, read_screens, rgb5, u16)


GROUPS = {
    "entry": (1221, ((1377, 1387), (1413, 1433), (1456, 1467), (1510, 1524), (1550, 1563))),
    "door": (4380, ((4436, 4442), (4528, 4534), (4646, 4652), (4738, 5000))),
    "beam": (4920, ((4992, 5000),)),
}
FIELDS = "frame lag stage playerX playerY cameraX cameraY bg3x bg3y math window WRAM VRAM CGRAM OAM APURAM".split()
# Fixed digests of the reviewed observers with private paths removed. The
# pilot contains controller inputs and is retained separately from the code.
SCRIPTS = {
    "pilot": "85c43de05eef71eb0567b53ca3bcfebf95ae8a83cd9170b5a72f6b91403c22b7",
    "entry-normal": "3dc9476913c9b37fd217545cb8adc7c2f317ba12fd3a1bbb856a56e3990acc2f",
    "entry-bg12obj": "c7302596b2ddf74f60216b917f2fe522dc6faa41d2769a750df68a31cbba4a94",
    "entry-bg123": "b770aed827dba68614ea46965d1c0e998c39ed636fac168a41242ffebf9d9ba2",
    "entry-obj": "596677884773762a47058e71125ab55cebf6501a8e13f970d9f2d171259f310f",
    "door-normal": "cfdf3b6ba4a328611922be878b7a286ef333f1b6e14804e2f8d7dbcab4b6a53f",
    "door-bg12obj": "99bbee71fff72c7b4fabd68a1f562e2bb9c0bcc0cc96183d8b2d9ba7c733622a",
    "beam-normal": "63aa83543efd86476d52e1a77a2cc0f01acadcab7213f5aeeac1758f6a4a297a",
    "beam-bg12obj": "47832bc11191fd1f2963acc1d9710969ec7e8e6a8341ff41049db4f968325adb",
}
TOKEN = "[[private]]"
PILOT_LOG = "6E20AC76E01FCE3E0AB80C2DDA919DDD9EA2AC675345582E237361C4F72E4546"


def indices(group):
    return [i for a, b in GROUPS[group][1] for i in range(a, b + 1)]


def sealed(name, text):
    require(name in SCRIPTS and sha256(text.encode("utf-8")).hexdigest() == SCRIPTS[name],
            f"Unreviewed private observer {name}")
    require(text.count(TOKEN) == (1 if name == "pilot" else 2), "Unexpected path count")
    return text


def render(name, observer, base):
    """Bind only the output and the prepared state path in a reviewed observer."""
    require(not any(char in str(base) for char in "[]\r\n\x00"), "Invalid Lua path")
    text = sealed(name, observer).replace(TOKEN, "[[" + (base/name).as_posix() + "/]]", 1)
    if name != "pilot":
        seed = GROUPS[name.split("-")[0]][0]
        path = base/"pilot"/f"stage-{seed}.State"
        text = text.replace(TOKEN, "[[" + path.as_posix() + "]]", 1)
    return text


def capture(base, opt):
    require(sys.platform == "linux" and opt.private_recipes and opt.emulator and
            opt.emulator.is_file() and opt.emulator.name == "EmuHawk.exe" and
            opt.rom and opt.cx4 and opt.timeout > 0, "Require Linux, recipes, EmuHawk.exe, ROM and CX4")
    require(sha1(opt.rom.read_bytes()).hexdigest() == audit.REVISIONS["X3"] and
            sha1(opt.cx4.read_bytes()).hexdigest() == audit.CX4, "Different revision or CX4")
    recipes = private(opt.private_recipes)
    scripts = {n: render(n, (recipes/(n+".lua")).read_text("utf-8"), base) for n in SCRIPTS}
    base.mkdir(mode=0o700, parents=True, exist_ok=False)
    for name, code in scripts.items():
        folder = base/name
        print("Recording", name, file=sys.stderr, flush=True)
        audit.capture(folder, opt.emulator, None, opt.rom, opt.cx4, "X3", "normal", opt.timeout,
                      script_text=code)
        audit.playback_checks(folder, "normal", "X3")
        if name == "pilot":
            require(digest(folder/"stage.csv") == PILOT_LOG, "Route changed before layer capture")
            for seed, _ in GROUPS.values():
                require((folder/f"stage-{seed}.State").is_file(), "Missing private state")



def process(folder, name):
    text = (folder/"read.lua").read_text("utf-8")
    text = re.sub(r"\[\[[^\]\n]*\]\]", TOKEN, text)
    sealed(name, text)
    portable = folder/"emulator"
    module = audit.MODULES[audit.CORES["X3"]]
    require(sha1((folder/"source.sfc").read_bytes()).hexdigest() == audit.REVISIONS["X3"] and
            sha1((portable/"Firmware/SNES_cx4.rom").read_bytes()).hexdigest() == audit.CX4 and
            not (folder/"recording.bk2").exists(), f"Unexpected inputs in {name}")
    build = (digest(portable/"EmuHawk.exe"), digest(portable/"dll"/(module+".zst")))
    return build, audit.playback_checks(folder, "normal", "X3")


def pilot(folder):
    require(digest(folder/"stage.csv") == PILOT_LOG, "Route not reproduced")
    with (folder/"stage.csv").open(encoding="ascii") as stream:
        rows = [r for r in csv.DictReader(stream) if r["site"] == "state" and int(r["frame"]) >= 800]
    require([int(r["frame"]) for r in rows] == list(range(800, 5001)), "Missing pilot visits")
    return {int(r["frame"]): r for r in rows}


def read_records(folder, group, route):
    start, windows = GROUPS[group]
    log = (folder/"receipt.txt").read_text("ascii").splitlines()
    require(log[:2] == ["core 2.11 BSNESv115+ Lua 5.4", f"loaded {start}"] and
            log[-1] == f"end {windows[-1][1]}", f"Wrong state or core in {group}")
    rows = list(csv.reader((folder/"frames.csv").read_text("ascii").splitlines()))
    require(rows and rows[0] == FIELDS and all(len(row) == len(FIELDS) for row in rows)
            and [int(row[0]) for row in rows[1:]] == indices(group), f"Malformed records in {group}")
    result = {}
    for row in rows[1:]:
        i = int(row[0])
        same = "frame stage x y left top bg3x bg3y ca low".split()
        require(row[1] == "0" and row[:1] + row[2:11] == [route[i][k] for k in same],
                f"Different pilot state at {i}")
        require(all(re.fullmatch("[A-F0-9]{64}", s) for s in row[11:]), f"Bad memory digest at {i}")
        result[i] = dict(zip(FIELDS, row))
    return result


def beam(rows):
    """Read the last direct TM write from an independent observer. H and V are core counters."""
    visits = []
    for line in rows:
        if not line.startswith("visit "):
            continue
        label, frame, key, *data = line.split()
        require(label == "visit" and len(data) == 14, "Unexpected bus trace fields")
        cycles, y, x, pc, d, tm, ts, c6, c9, ca, wet, on, enable, height = map(int, data)
        if d != 0x1D78:
            continue
        visits.append(dict(image=int(frame)+1, bus=key, v=y, h=x, ticks=cycles, pc=f"{pc:06X}",
                           tm=tm, ts=ts, c6=c6, c9=c9, ca=ca, wet=wet, active=on,
                           enable=enable, height=height))
    stores = [v for v in visits if v["bus"].startswith("W")]
    require([v["bus"] for v in stores] == ["W06212C", "W06212D", "W062124", "W062130",
                                        "W062131", "W06212E"], "Different release sequence")
    require(len({v["image"] for v in stores}) == 1 and
            all(a["ticks"] < b["ticks"] for a, b in zip(visits, visits[1:])), "Unordered writes")
    require(stores[0]["pc"] == "39B829" and stores[0]["tm"] == 0x13 and
            stores[0]["height"] == 0x05FF and stores[0]["wet"] == 1, "Wrong TM write source")
    require(visits[-1]["bus"] == "39B84A" and
            (visits[-1]["wet"], visits[-1]["active"], visits[-1]["enable"]) == (0, 0, 0),
            "Incomplete cleanup")
    return visits, stores[0]


def windows(w):
    """Decode the indirect non-repeating entries for the active WH0/WH1 table."""
    runs = []
    addr = 0x902
    while len(runs) < 224:
        require(addr < 0x912, "Descriptor overrun")
        count = w[addr]
        if count == 0:
            require(runs, "No first interval")
            runs += [runs[-1]] * (224 - len(runs))
            break
        ptr = u16(w, addr+1)
        require(count < 128 and ptr in (0x912, 0x914), "Unexpected indirect run")
        left, right = w[ptr:ptr+2]
        require(not left and right in (0, 255), "Unexpected window edges")
        runs += [right] * count
        addr += 3
    return runs[:224]


def display_runs(w, prior, i, release):
    """The [0,0] interval still includes column zero. Use -1 for no BG3."""
    if not prior[0xC1] & 4:
        require(not w[0xC1] & 4 and i > release["image"], "Unexpected enable transition")
        return [-1] * 224
    runs = windows(w)
    if not w[0xC1] & 4:
        line = release["v"]
        require(i == release["image"] and 0 < line < 224 and 0 < release["h"] < 256
                and not any(runs), "Inconsistent release")
        # Here the only selected dot of the scanline has already passed.
        runs[line:] = [-1] * (224-line)
    return runs


def state(folder, row, route):
    values = {}
    i = int(row["frame"])
    for name, size in SIZES.items():
        if name == "APURAM":
            continue
        raw = (folder/f"{i}-{name}.bin").read_bytes()
        require(len(raw) == (8192 if name == "WRAM" else size), f"Wrong {name} size at {i}")
        if name != "WRAM":
            require(sha256(raw).hexdigest().upper() == row[name], f"Different {name} at {i}")
        values[name] = raw
    w = values["WRAM"]
    p = route[i]
    observed = (w[0x1FAE], w[0x1FB5], u16(w, 0x9DD), u16(w, 0x9E0), w[0x9FF],
                w[0x9DA], w[0x9DB], u16(w, 0x1E5D), u16(w, 0x1E60), u16(w, 0xBD),
                int.from_bytes(w[0xBF:0xC1], "little", signed=True), w[0xC1], w[0xC2],
                w[0xC9], w[0xCA], w[0x1F2A], w[0x1F53], w[0x902])
    fields = "stage cp x y hp action step left top bg3x bg3y tm ts c9 ca door water low".split()
    require(observed == tuple(int(p[f]) for f in fields) and observed[:2] == (4, 1),
            f"Different low WRAM at {i}")
    require(w[0xCE:0xD0] == bytes((8, 9)), "Expected a 32-by-32 BG3 map and Mode 1")
    return values



# The two measured 16x16 OBJ cases use the same byte addressing as X2.
POINTS = ((1424, 128, 132, 26), (1424, 119, 134, 26),
          (1428, 115, 127, 30), (1428, 122, 130, 25),
          (1466, 9, 90, 0), (1466, 9, 91, 0), (1467, 9, 90, 0))


def points(i, ram, images, dx, dy, ends):
    result = []
    w, v, c, o = (ram[k] for k in ("WRAM", "VRAM", "CGRAM", "OAM"))
    for frame, x, y, slot in POINTS:
        if i != frame:
            continue
        word, index = background(v, (x+dx) & 255, (y+1+dy) & 255)
        tile, attr, selector = object_index(o, v, slot, x, y)
        source = u16(c, 2*selector)
        colors = {name: rgb5(im.getpixel((x, y))) for name, im in images.items()}
        require(colors["bg12obj"] == source == colors["obj"] and
                colors["normal"] != colors["bg123"], "Did not isolate the observed OBJ")
        wet = x <= ends[y] and bool(index)
        color = u16(c, 2*index) if index else None
        require(colors["normal"] == (half(source, color) if wet else source), "Point blend mismatch")
        result.append(dict(frame=i, x=x, y=y, slot=slot, tile=tile, attr=attr,
                           objCgram=selector, objColor=source, bg3Word=word, bg3Index=index,
                           bg3Color=color, selected=wet, final=colors["normal"], noObj=colors["bg123"],
                           playerX256=int.from_bytes(w[0x9DC:0x9DF], "little"),
                           playerY256=int.from_bytes(w[0x9DF:0x9E2], "little"),
                           cameraX=u16(w, 0x1E5D), cameraY=u16(w, 0x1E60),
                           action=w[0x9DA], step=w[0x9DB], imageSet=w[0x9EE],
                           image=w[0x9EF], marker=w[0x9E7]))
    return result


def pattern(vram):
    words = [0x2802 + j % 4 for j in range(32)] + [0x2C01] * 992
    require([u16(vram, 0x1000+2*j) for j in range(1024)] == words, "Different BG3 map")
    return [bytes(background(vram, x, y)[1] for x in range(256)) for y in range(256)]


def scan(i, images, grid, dx, dy, ends, cgram):
    """Predict the high-priority operation over the measured lower image."""
    upper, lower = images["normal"].load(), images["bg12obj"].load()
    palette = [u16(cgram, 2*j) for j in range(16)]
    counts = [0] * 16
    first, column = None, 0
    for y, end in enumerate(ends):
        indices = grid[(y+1+dy) & 255]
        for x in range(256):
            selected = indices[(x+dx) & 255] if x <= end else 0
            sub, actual = rgb5(lower[x, y]), rgb5(upper[x, y])
            expected = half(sub, palette[selected]) if selected else sub
            if expected != actual:
                raise ValueError(f"Unexpected pixel on image {i} at ({x},{y})")
            counts[selected] += 1
            if sub != actual:
                if not x:
                    column += 1
                elif first is None:
                    first = y
    return first, column, counts


def compare(group, folders, records, route, release):
    hashes = {k: sha256() for k in folders}
    low = sha256()
    inputs, points_checked, frames = {}, [], []
    counts = Counter()
    data = grid = None
    for i, row in records.items():
        ram = state(folders["normal"], row, route)
        w, v, c = (ram[k] for k in ("WRAM", "VRAM", "CGRAM"))
        low.update(w)
        images = read_screens(folders, i, hashes)
        # Index 0 is transparent. BG3 color 14 covers the interior here.
        sources = v[:96] + v[0x1000:0x1800]
        if grid is None:
            grid, data = pattern(v), sources
        require(sources == data, f"BG3 changed at {i}")
        inputs[i] = w
        if i-1 not in inputs:
            continue
        previous = inputs[i-1]
        dx, dy = u16(previous, 0xBD), int.from_bytes(previous[0xBF:0xC1], "little", signed=True)
        ends = display_runs(w, previous, i, release)
        line, dots, used = scan(i, images, grid, dx, dy, ends, c)
        target = next((y for y, right in enumerate(ends) if right > 0), None)
        require(line == target and dots == sum(right >= 0 for right in ends), f"Unexpected edge at {i}")
        counts.update({j: k for j, k in enumerate(used) if k})
        points_checked.extend(points(i, ram, images, dx, dy, ends))
        frames.append([i, int(row["cameraY"]), dx, dy, int(row["bg3y"]), line, dots,
                       u16(w, 0x1D78), u16(w, 0x1D7C), w[0x1F25], w[0x1F53] & 1,
                       w[0xC1], w[0xC2], w[0xCA], *[u16(c, 2*k) for k in (9, 10, 11, 14)]])
    require(len(frames) == len(records) - len(GROUPS[group][1]) and
            sum(counts.values()) == len(frames)*256*224, "Missing comparison")
    require(len(points_checked) == (len(POINTS) if group == "entry" else 0), "Missing point samples")
    return dict(windows=[list(pair) for pair in GROUPS[group][1]],
                settings={k: PLANES[k] for k in folders}, capturesPerProcess=len(records),
                matchedTraceSha256=digest(folders["normal"]/"frames.csv"),
                lowWramSha256=low.hexdigest().upper(), bg3BytesSha256=sha256(data).hexdigest().upper(),
                rgbaSha256={k: h.hexdigest().upper() for k, h in hashes.items()},
                comparedImages=len(frames), matchedRgb5Pixels=sum(counts.values()),
                changedColumnZeroPixels=sum(row[6] for row in frames),
                pixelsByIndex={str(k): counts[k] for k in sorted(counts)},
                zeroIndexMeaning="Outside window, disabled BG3 or transparent texel.",
                fields=("frame cameraY displayHofs displayVofs currentVofs firstChangedInterior "
                        "changedColumnZero slotHeader slotWord04 lock wet tm ts math c9 c10 c11 c14").split(),
                rows=frames, samples=points_checked)



def read_layers(folders, route):
    records, logs = {}, {}
    for group in GROUPS:
        names = [n for n in SCRIPTS if n.startswith(group + "-")]
        paired = [read_records(folders[n], group, route) for n in names]
        require(all(p == paired[0] for p in paired), f"Different layer records for {group}")
        require(len({digest(folders[n]/"frames.csv") for n in names}) == 1,
                f"Different raw traces for {group}")
        records[group] = paired[0]
        if group == "beam":
            for name in names:
                receipt = (folders[name]/"receipt.txt").read_bytes()
                logs[name] = receipt
                other = folders[name.replace("beam-", "door-")]
                for i, row in records[group].items():
                    fn = f"native-{i}.png"
                    require(row == records["door"][i] and
                            digest(folders[name]/fn) == digest(other/fn), f"Bus probes changed {name} at {i}")
    require(len(set(logs.values())) == 1, "Probe timing changed with plane selection")
    log = logs["beam-normal"]
    visits, release = beam(log.decode("ascii").splitlines())
    return records, release, dict(observations=visits, pairedLogSha256=sha256(log).hexdigest().upper(),
                                  checkedImagesPerProbe=len(records["beam"]))


def summarize(folders, executable, module, warnings):
    route = pilot(folders["pilot"])
    records, release, events = read_layers(folders, route)
    comparisons = {}
    for group in ("entry", "door"):
        dirs = {key.split("-")[1]: path for key, path in folders.items() if key.startswith(group + "-")}
        comparisons[group] = compare(group, dirs, records[group], route, release)
    return dict(game="X3", core=audit.CORES["X3"], romSha1=audit.REVISIONS["X3"],
                cx4Sha1=audit.CX4, emuhawkSha256=executable, waterboxFileSha256=module,
                scope="Two selector writes at the stage request, then controller input. "
                      "Predict BG3 over the measured lower image. No independent scene render.",
                pilotSha256=PILOT_LOG, pilotStates=len(route), bus=events,
                warnings=warnings, **comparisons)


def verify(base):
    folders = {k: private(base/k) for k in SCRIPTS}
    builds, warnings = set(), {}
    for name, folder in folders.items():
        build, alerts = process(folder, name)
        warnings[name] = alerts
        builds.add(build)
    require(len(builds) == 1, "Different BizHawk builds")
    return summarize(folders, *builds.pop(), warnings)


def guide(data):
    """Render the selected numeric observations from a verified receipt."""
    first, door = data["entry"], data["door"]
    visits = data["bus"]["observations"]
    stores = [v for v in visits if v["bus"].startswith("W")]
    tm = stores[0]
    lines = [
        "# X3 stage 04 water at the entrance and exit", "",
        "Read the [CPU trace](../native-code/x3/x3-shared-39b89f.md) with the "
        "[sample rows, source hashes and bus observations](linux-x3-water.json). "
        "The experiment starts BizHawk 2.11 from power-on, muted at 100% in a private Xvfb display. "
        "At the first `$00:9ABC` request it writes stage 04 to `$1FAE` and checkpoint 01 "
        "to `$1FB5`. Only controller input follows those two writes. The player defeats "
        "Hotareeca and takes door 98. The inputs and prepared states stay private.", "",
        f"The pilot records {data['pilotStates']:,} consecutive states from 800 through 5000. "
        "Frame numbers label the state after each advance. Memory callbacks on this core see "
        "the preceding count during that advance. X and Y in the image start at zero.", "",
        "| Measurement | Frames per process | Frames with predecessor | Matching RGB5 pixels | Changed dots at X=0 |",
        "| --- | ---: | ---: | ---: | ---: |",
    ]
    for name, rec in (("Entrance", first), ("Exit", door)):
        lines.append(f"| {name} | {rec['capturesPerProcess']} | {rec['comparedImages']} | "
                     f"{rec['matchedRgb5Pixels']:,} | {rec['changedColumnZeroPixels']:,} |")
    lines += [
        "", "The player trace, camera and full WRAM, VRAM, OAM, CGRAM and APURAM hashes match "
        "between the selected layer settings. The entrance includes two extra controls, one "
        "with only OBJ and one without OBJ. Every reported comparison takes the lower "
        "operand from the matched image with BG3 disabled. It tests a composition rule. "
        "Independent lower-layer rendering and XSharp scene parity remain open.", "",
        "## Sampling rule", "",
        "Use Mode 1 with BG3 priority, `BG3SC=$08`, `TM=$17`, `TS=$13` and `$C9/$CA=$02/$7F` "
        "while active. For frame `t` read the published indirect WH0/WH1 descriptors from "
        "`$0902`. A zero count ends the table and the last programmed limits persist. "
        "The endpoints are inclusive. An interval [0,0] selects **one** dot on each line.", "",
        "Use the scroll shadows of `t−1`. Sample BG3 at "
        "`((x+HOFS) & 255, (y+1+VOFS) & 255)`. The first tile row uses "
        "`$2802..$2805`. The following rows use `$2C01`. The opaque interior "
        "uses CGRAM 14 in X3, compared with [13 in X2](linux-x2-water.json). "
        "When the window selects a nonzero BG3 texel, average the two operands and "
        "round down separately in each five-bit channel. Otherwise keep the lower color.", "",
        "## Observable edge", "",
        "Interior means X=1 through 255. The camera and shadow columns are current. "
        "The display column uses the preceding shadow. Wet is bit zero of `$1F53`. "
        "The last two columns describe the observed image.", "",
        "| Image | Camera Y | Shadow VOFS | Display VOFS | Slot +4 | Wet | First interior row | X=0 dots |",
        "| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    rows = {r[0]: r for group in (first, door) for r in group["rows"]}
    for i in (1382, 1383, 1428, 1429, 1466, 1467, 4438, 4530, 4648, 4741, 4742, 4743,
              4964, 4965, 4966, 4995, 4996, 4997):
        r = rows[i]
        edge = r[5] if r[5] is not None else "—"
        lines.append(f"| {i} | {r[1]} | {r[4]} | {r[3]} | `${r[8]:04X}` | {r[10]} | {edge} | {r[6]} |")
    lines += [
        "", "Door opening starts on image 4438. The player enters the crossing state on "
        "4530. The camera reaches X=4608 on 4648. The horizontal BG3 shadow still reads "
        "4352. The door retires on 4741 and `$39:B7FD` arms the height in slot `$1D78`. "
        "The CPU has 31 visits without an interior interval before cleanup. At the display, "
        "the last interior line is still present at 4965. A new window reaches the display "
        "one advance later. The slot word at +4 is meaningful as a moving height only "
        "during the drain.", "",
        "## Two OBJ controls", "",
        "Slot 0 is the health meter. For each point the OBJ-only and no-BG3 images "
        "agree with the decoded source. Removing OBJ changes the final pixel. "
        "The BG3 column gives the map word and CGRAM index even when the window "
        "excludes that point.", "",
        "| Image | Point | OAM | Tile / attributes | OBJ index | Source | BG3 | Selected | Final |",
        "| ---: | --- | ---: | --- | --- | --- | --- | --- | --- |",
    ]
    for p in first["samples"]:
        choice = "yes" if p["selected"] else "no"
        lines.append(f"| {p['frame']} | ({p['x']},{p['y']}) | {p['slot']} | "
                     f"`${p['tile']:02X}/${p['attr']:02X}` | `${p['objCgram']:02X}` | "
                     f"`${p['objColor']:04X}` | `${p['bg3Word']:04X}` / {p['bg3Index']} | "
                     f"{choice} | `${p['final']:04X}` |")

    lines += [
        "", "## Last scanline", "",
        "Two independent observers with D=`$1D78` record the same bus visits. Their "
        "images 4992–5000 and domain hashes match the respective observers without "
        "the execution and write callbacks. V and H are counters reported by this core. "
        "The write callback sees the advanced PC before the bus transfer completes. "
        "The V/H columns identify that callback.", "",
        "| Image | Store site | PPU register | V | H |",
        "| ---: | --- | --- | ---: | ---: |",
    ]
    for v, register in zip(stores, ("TM", "TS", "W12SEL", "CGWSEL", "CGADSUB", "TMW")):
        pc = int(v["pc"], 16)-3
        lines.append(f"| {v['image']} | `${pc >> 16:02X}:{pc & 65535:04X}` | "
                     f"`${v['bus'][-4:]}` {register} | {v['v']} | {v['h']} |")
    lost = sum(224-rows[i][6] for i in range(tm["image"], 5001))
    lines += [
        "", "On the last update, `$39:B861` precedes the word increment. At `$39:B876` the "
        "height is `$05FF`. The TM store removes BG3 before `$39:B85D` clears the wet bit. "
        "At `$39:B860` the descriptor `$08D1` and wet bit are clear. The slot still has "
        "status `$41`. The jump at `$39:B84A` hands it to `$02:D917` for removal. "
        "The computed mask `$C4` remains `$80` until the next NMI.", "",
        f"On image {tm['image']} the first write callback is at V={tm['v']}, H={tm['h']}. "
        "The bus transfer completes six master clocks later, at V=43, H=170. This core "
        "uses FastPPU. Its line snapshot is already complete by this point. "
        f"Column zero changes on rows 0–{tm['v']-1} inclusive. There are no more changed "
        f"dots after that. Using the last window alone would include {lost:,} extra dots "
        "through image 5000. A whole-frame decision based only on the final TM would "
        f"miss {tm['v']} dots. The measured cut applies to this route and core. "
        "Other workloads can move the write to another scanline.", "",
        "## Reproduce", "",
        "Run from the XSharp root. Keep inputs, checked Lua recipes, process directories, "
        "states and images in private storage. A fresh capture requires the matching "
        "BizHawk 2.11 Linux executable and module, Xvfb, Mono and the X3 files. "
        "Use a fresh output path. To recheck an existing run omit `--capture` and "
        "all input paths. Verification uses Python 3 with Pillow. The Markdown report "
        "and numeric receipt contain no input log or frame dump.", "",
        "```sh",
        'python3 -B tools/parity/linux_x3_water.py --output "$PRIVATE/x3" --capture \\',
        '  --private-recipes "$RECIPES" --emulator "$BIZHAWK/EmuHawk.exe" \\',
        '  --rom "$XSHARP_TEST_ROM_X3" --cx4 "$CX4" > "$PRIVATE/linux-x3-water.json"',
        'python3 -B tools/parity/linux_x3_water.py --output "$PRIVATE/x3" --markdown > "$PRIVATE/linux-x3-water.md"',
        'for ext in json md; do',
        '  cmp "$PRIVATE/linux-x3-water.$ext" "docs/parity/cloud-reviews/linux-x3-water.$ext"',
        'done',
        "```", "",
    ]
    return "\n".join(lines)



def main():
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("--output", type=Path, required=True, help="Private capture directory outside Git")
    cli.add_argument("--capture", action="store_true", help="Recreate the prepared route and all observers")
    cli.add_argument("--timeout", type=int, default=2400, help="Seconds per process")
    for field in ("private-recipes", "emulator", "rom", "cx4"):
        cli.add_argument("--" + field, type=Path)
    cli.add_argument("--markdown", action="store_true", help="Print the guide instead of JSON")
    opt = cli.parse_args()
    base = private(opt.output)
    if opt.capture:
        capture(base, opt)
    data = verify(base)
    if opt.markdown:
        print(guide(data), end="")
    else:
        print(json.dumps(data, indent=2))


if __name__ == "__main__":
    main()
