"""Verify the admitted stage-04 foreground event, NMI, door and RGB5 overlaps."""
from collections import defaultdict
import csv
from hashlib import sha256

import linux_probe_series as series
from linux_probe_series import Trial, require, u16
from linux_x1_light import obj
from linux_x2_water import half

TRIALS = {
    "approach": Trial("4bb183546eaf62e638dfcc8991506e95453b9c8afc120496110d151ab45124ad",
        pilot_hash="27C4EC7BCE2D95EA7EC1DF4505D9BC520295C73C8AD9049981EC75EC1F53EA00"),
    "climb": Trial("3ad76d0221c20186b52c15ba7015e9508ea49826ffb7274d1183acd70d8d4260", "approach", 2085,
        pilot_hash="A5C90981DAAF9982C58EFB8BD93FCE08C99D1F8CD7AE1EE6117C1BCD940B2C4F"),
    "band-bg1": Trial("86377480f61bd1f873cd4e96f910030213be471c180f3d57104a07754a440985", "approach", 2085),
    "band-bg2": Trial("0192ab8451b6786c39932168925b19469109680c93d3be1cd9004f5b9f4fbe79", "approach", 2085),
    "band-empty": Trial("f0c8d5507fa88db23413f32b5ee5e8ea91a0978a793505b08bc64615458f0387", "approach", 2085),
    "band-noobj": Trial("3f020627bc09c867852c835bc8b73b25d1a82230c6f40626ba6fc2f116cef5f5", "approach", 2085),
    "band-normal": Trial("b6821444a56d9a17c70b688a1f55a78334ac75cccad90efbb0a60872655b6350", "approach", 2085),
    "band-obj": Trial("aea2c81ce349c7a245ddfeb4370fdb58b3defe5394f9c09ac2897a8b11601342", "approach", 2085),
    "band-off": Trial("967f14d39d16b4d6744b2c6d0464a8612b694df1bd91707f9391a53d1e004903", "approach", 2085),
    "clear-normal": Trial("bab7f28fa913bc2de77ba069be183f51c518c7f448bf74acfa44184d3ca00994", "climb", 5000),
    "clear-off": Trial("519e45914e86c58f8944c85f4b3d926e4916f9c86c24055199590329d277e034", "climb", 5000),
    "entry-normal": Trial("00c422ddb6c4002bb24cf428b893f8cedac86c97e6ca3f007a5785db95857f68", "approach", 1515),
    "entry-off": Trial("ed32f58d5f86137aa9e6c85701179e7afd775b3c84c9e3ab0d01d7b9e1276f1e", "approach", 1515),
    "limit-1023": Trial("345f519568be205306d4baf8e06010e8cb96ca88cfe9625de1ee0157da8ea5ba", "approach", 2085),
    "limit-1024": Trial("6094ec2fa849857ceee92bb01483263ad4325130a63162a3dc0ad8df14c2c41c", "approach", 2085),
    "limit-2031": Trial("16c6cc5686d85fc192a9cb910797195f10308f6037dedea227b0a77299b38184", "approach", 2085),
    "limit-2032": Trial("8e4e464107b0417f3eb3cae126a280a473f072713838c1fd21c018293fa4d657", "approach", 2085),
    "upper-normal": Trial("63cf587e4c5c244933bb0d3956e12d83d8ce8eca78831acb2cc300601417d4a9", "climb", 4900),
    "upper-off": Trial("c8862c4f2eafd335f98821a4d13c14ee2ba0f75d5f28b2dbe202354236ba7058", "climb", 4900),
}

FIELDS = "frame lag stage playerX playerY cameraX cameraY bg3x bg3y math window".split()
BAND = ("normal", "off", "bg1", "bg2", "obj", "noobj", "empty")
LIMITS = (1023, 1024, 2031, 2032)
ACTIVE = (19, 16, 2, 75)
CLEAR = (19, 0, 0, 0)
NMI = ("7E20FF", "7E2101", "7E2106", "7E2336", "7E233B", "7E233E")
SCENES = {"entry": (1516, 1524), "band": (2089, 2121), "upper": (4901, 4911),
          "clear": (5089, 5097)}


def route(folder):
    raw = csv.reader((folder/"stage.csv").read_text("ascii").splitlines())
    names = next(raw)
    # The first recorder calls both +2 fields step. Preserve the distinct offsets.
    require(names[14] == "step" and names[34] in ("step", "substep"), "Unknown stage log")
    names[34] = "substep"
    require(len(set(names)) == len(names) == 37, "Unexpected columns")
    states, events = {}, defaultdict(list)
    for values in raw:
        require(len(values) == len(names), "Truncated stage log")
        n, site = int(values[0]), values[1]
        if site == "state":
            require(n not in states, "Duplicate advance")
            states[n] = dict(zip(names[2:], map(int, values[2:])))
        else:
            events[n+1].append(site)
    return states, events


def masks(row):
    return tuple(row[k] for k in ("tm", "ts", "c9", "ca"))


def timeline(first, second):
    a, e = first
    b, f = second
    require(e[828] == ["before", "009ABC"] and e[1519] == ["39B9DF", "39BA6D"]
            and e[1520] == ["39B9FD", "39BA6D"], "Unexpected start or admission")
    require([(a[n]["x"], a[n]["left"], a[n]["slot"], a[n]["phase"], masks(a[n]))
             for n in range(1517, 1521)] ==
            [(1023, 895, 0, 0, CLEAR), (1025, 897, 0x1D28, 0, CLEAR),
             (1026, 898, 0x1D28, 2, ACTIVE), (1028, 900, 0x1D28, 2, ACTIVE)],
            "Wrong sweep, phase or masks")
    require(list(b) == list(range(2086, 5155)), "Missing climb advance")
    held = [n for n, row in b.items() if row["logic"] == (b.get(n-1) or a[n-1])["logic"]]
    require(held == [2650, 2655, 2662, 2666, 2679, 2684, 2740], "Altered gameplay holds")
    for n, row in b.items():
        blocked = 4790 <= n < 5093
        active = n < 5093
        expected = (["39B9FD", "39BA80", "39BA03"] if n == 5093 else
                    [] if blocked or n in held or not active else ["39B9FD"])
        require(f.get(n, []) == expected, f"Dispatch differs on {n}")
        require(row["door"] == int(blocked) and row["slot"] == (0x1D28 if active else 0)
                and row["link"] == 0x8000+active and masks(row) == (ACTIVE if active else CLEAR),
                f"Door mask, slot or link differs on {n}")
    require(b[4904]["x"] == 2031 and b[4905]["x"] == 2032 and b[4905]["action"] == 0x1C
            and (b[5093]["x"], b[5093]["y"], b[5093]["left"]) == (2075, 687, 2048),
            "Different natural crossing")
    return dict(logicHolds=held, timeBase="post-advance", doorBlocked=303, crossing=4905,
                cleanup=5093, cleanupScreen=5094, afterCrossing=5093-4905,
                positions=[dict(advance=n, player=[r["x"], r["y"]], camera=[r["left"], r["top"]],
                                action=r["action"], door=r["door"], slot=r["slot"], phase=r["phase"],
                                link=r["link"], shadows=list(masks(r)))
                           for states, points in ((a, [1517, 1518, 1519, 1520, 2103, 2104]),
                                                  (b, [4789, 4790, 4904, 4905, 5092, 5093, 5094]))
                           for n in points for r in [states[n]]])


def taps(folder):
    grouped = defaultdict(list)
    for line in (folder/"receipt.txt").read_text("ascii").splitlines():
        f = line.split()
        if f[0] == "tap" and f[2].startswith("7E"):
            require(len(f) == 12, "Malformed NMI row")
            grouped[int(f[1])+1].append((f[2], *map(int, f[3:])))
    return grouped


def effect(tap, prior, masked):
    require(tuple(v[0] for v in tap) == NMI, "NMI order or multiplicity")
    effective = CLEAR if masked else prior
    require(all(v[4:8] == effective for v in tap[:5]) and tap[5][4:8] == prior,
            "Temporary change not restored or unexpected masks")
    require(tuple(tap[i][3] for i in (3, 4, 1, 2)) == effective, "Different NMI values")
    return list(effective)


def point(blocks, images, origin, x, y, slot):
    v, o, c = (blocks[n] for n in ("VRAM", "OAM", "CGRAM"))
    u, r = origin[0]+x, origin[1]+y+1
    pos, word = series.descriptor(v, 1, u, r)
    index = series.lookup(v, word, u, r)
    k = y*256+x
    background, final = images["off"][k], images["normal"][k]
    require(index and u16(c, 2*index) == images["bg1"][k] == background, "BG1 texel")
    sample = dict(at=[x, y], mapByte=pos, descriptor=word, bgIndex=index, bgColor=background,
                  visible=final, oamSlot=slot)
    if slot is None:
        require(images["obj"][k] == images["empty"][k] and final == background, "Missing OBJ control")
        return sample
    tile, attr, ink = obj(v, o, slot, x, y)
    source = u16(c, 2*ink)
    require(source == images["obj"][k] != images["empty"][k] and
            final == half(source, background) != background, "OBJ operand or half sum differs")
    return dict(sample, tile=tile, attribute=attr, objIndex=ink, objColor=source)


def actor(previous, current, rom):
    """Two queued OBJ transfers, using the WRAM from the advance before display."""
    transfers = []
    for a in (0x500, 0x508):
        dst = u16(previous, a+1)*2
        length = u16(previous, a+3)
        src = int.from_bytes(previous[a+5:a+8], "little")
        offset = ((src >> 16) & 127)*32768 + (src & 32767)
        require(src & 0x8000 and dst in (0xC000, 0xC200) and 0 < length <= 512
                and offset+length <= len(rom)
                and rom[offset:offset+length] == current[dst:dst+length], "Different OBJ transfer")
        transfers.append(dict(source=src, offset=offset, vramByte=dst, length=length))
    return dict(x=u16(previous, 0x9DD), y=u16(previous, 0x9E0), image=previous[0x9EF] & 127,
                marker=previous[0x9E7], pointer=int.from_bytes(previous[0x18:0x1B], "little"),
                uploads=transfers)


def overlap(images, blocks, prior):
    """Require both isolated backgrounds and explain every observed changed pixel."""
    v, c = blocks["VRAM"], blocks["CGRAM"]
    palette = [u16(c, 2*i) for i in range(256)]
    bg1 = (prior["left"], prior["top"])
    bg2 = (prior["bg2x"], prior["bg2y"])
    front, rear = series.grid(v, 1, bg1), series.grid(v, 2, bg2)
    require([palette[i] for i in front] == images["bg1"] and
            [palette[i] for i in rear] == images["bg2"] and
            set(images["empty"]) == {palette[0]}, "Layer prediction differs")
    normal, off, alone, noobj = (images[p] for p in ("normal", "off", "obj", "noobj"))
    delta = [i for i, pair in enumerate(zip(normal, off)) if pair[0] != pair[1]]
    require(all(front[i] and noobj[i] == off[i] == images["bg1"][i]
                and normal[i] == half(alone[i], noobj[i]) for i in delta), "Unexplained overlap")
    return len(delta)


def checked_scene(folders, tag, states, pinned, rom):
    lo, hi = SCENES[tag]
    planes = BAND if tag == "band" else ("normal", "off")
    controls, rows = series.layers(folders, tag, planes, FIELDS, list(range(lo, hi+1)))
    hashes = {p: sha256() for p in planes}
    visits = {p: taps(f) for p, f in controls.items()}
    records, points, poses = [], [], []
    previous = None
    for n, row in rows.items():
        s, prev = states[n], states[n-1]
        blk = series.memory(controls["normal"], n, row)
        w = blk["WRAM"]
        require([int(row[k]) for k in FIELDS[2:]] ==
                [s[k] for k in ("stage", "x", "y", "left", "top", "bg3x", "bg3y", "ca", "low")],
                f"Mismatch with full route at {tag}/{n}")
        require(tuple(w[j] for j in (0xC1, 0xC2, 0xC9, 0xCA)) == masks(s)
                and u16(w, 0xFA20) == s["link"] and w[0x1F2A] == s["door"],
                f"Wrong event state at {n}")
        normal = effect(visits["normal"][n], masks(prev), False)
        for p in planes[1:]:
            effect(visits[p][n], masks(prev), p == "off")
        images = series.colors(controls, n, hashes)
        if tag == "band":
            changed = overlap(images, blk, prev)
            if 2102 <= n <= 2106:
                pinned[n] = (row, images["normal"], images["off"], w)
            if n in (2104, 2105):
                poses.append(dict(advance=n, **actor(previous, blk["VRAM"], rom)))
            if n == 2104:
                origin = (prev["left"], prev["top"])
                points = [point(blk, images, origin, x, y, slot) for x, y, slot in
                          ((131, 137, 24), (135, 131, 28), (138, 130, 28), (128, 142, None))]
        else:
            require(images["normal"] == images["off"], "Unexpected edge overlap")
            changed = 0
        records.append(dict(advance=n, x=s["x"], lag=int(row["lag"]), shadow=s["ca"],
                            screen=normal, changed=changed))
        previous = w
    record = dict(**series.summary(controls, hashes, rows), observations=records,
                  changed=sum(r["changed"] for r in records))
    if tag == "band":
        record.update(points=points, poses=poses, isolatedLayerPixels=2*256*224*len(rows))
    return record


def boundary(log, x):
    calls = [line.split() for line in log.splitlines() if line.startswith(
        ("loaded 2103 ", "compare ", "leaving ", "restored "))]
    inside = 1024 <= x < 2032
    pc = "39BA7F" if inside else "39BA83"
    flags = 0xB4 if inside else (0xB5 if x < 1024 else 0x37)
    expected = [("loaded", "39BA72", 1668, 0x14), ("compare", "39BA72", x, 0x14),
                ("leaving", pc, x, flags), ("restored", pc, 1668, flags)]
    require(len(calls) == 4, "Missing controlled call")
    for line, (op, target, a, p) in zip(calls, expected):
        require(line[:3] == [op, "2103", target] and list(map(int, line[3:])) ==
                [0x1D28, a, p, 1668, 16, 2, 75], "Wrong compare, flags or restore")
    return dict(x=x, inside=inside, returnPc=pc, flags=flags)


def trial(folder, x, pinned):
    q = boundary((folder/"receipt.txt").read_text("ascii"), x)
    rows = series.records(folder, FIELDS, list(range(2102, 2107)))
    visit = taps(folder)
    hashes = {"compare": sha256()}
    deltas = []
    for n, row in rows.items():
        original, normal, off, w = pinned[n]
        cleared = not q["inside"] and n >= 2103
        released = cleared and n > 2103
        require([k for k in row if row[k] != original[k]] == (["math", "WRAM"] if cleared else []),
                "Unexpected change beyond event state")
        current = series.memory(folder, n, row)["WRAM"]
        if n == 2103:
            q["changedWram"] = [j for j, (a, b) in enumerate(zip(w, current)) if a != b]
            require(q["changedWram"] == ([0xC2, 0xC9, 0xCA, 0x1D28, 0x1D29, 0xFA20] if cleared else []),
                    "Unexpected mutation at the controlled comparison")
        require(tuple(current[j] for j in (0xC1, 0xC2, 0xC9, 0xCA)) == (CLEAR if cleared else ACTIVE)
                and u16(current, 0xFA20) == 0x8001-cleared and current[0x1D28] == 1-cleared,
                "Unexpected foreground slot")
        effect(visit[n], CLEAR if released else ACTIVE, False)
        actual = series.colors({"compare": folder}, n, hashes)["compare"]
        require(actual == (off if released else normal), "Controlled display differs")
        deltas.append(sum(a != b for a, b in zip(actual, normal)))
    return dict(q, changed=deltas, rgbaSha256=hashes["compare"].hexdigest().upper(),
                tableSha256=series.digest(folder/"frames.csv"))


def analyze(folders):
    proof = series.provenance(folders, "X3", TRIALS)
    approach, climb = route(folders["approach"]), route(folders["climb"])
    clock = timeline(approach, climb)
    rom = (folders["approach"]/"source.sfc").read_bytes()
    pinned = {}
    scenes = {name: checked_scene(folders, name, (approach if name in ("entry", "band") else climb)[0],
                                  pinned, rom) for name in SCENES}
    limits = [trial(folders[f"limit-{x}"], x, pinned) for x in LIMITS]
    return dict(provenance=proof, timing=clock, scenes=scenes, limits=limits)


def guide(data):
    band = data["scenes"]["band"]
    clock = data["timing"]
    lines = [
        "# X3 USA, stage 04 foreground through the upper door", "",
        "Family 2 record 6 (`$3C:DCBF`, file `$1E5CBF`) at (1152,1920) uses `$08/80`. "
        "The `$39:BA6D` predicate accepts 1024 ≤ X < 2032. Its caller needs both an allocated "
        "event and an eligible visit. In this CP0 route the door delays removal until X=2075.", "",
        "## Admission and release", "",
        "Counts identify completed advances. A PC callback tagged n sees the counter before image n+1. "
        "The first `$00:9ABC` at counter 827 sets `$1FAE=4` and `$1FB5=0`. A camera move from "
        "895 to 897 scans the column and assigns `$1D28`, linked through `$FA20`. The first "
        "`$39:B9DF` visit changes the shadows one advance later. The following NMI copies "
        "`$C9/$CA` at `$7E:2101/2106` and `$C1/$C2` at `$7E:2336/233B`. The table shows "
        "post-advance shadows in TM, TS, CGWSEL and CGADSUB order.", "",
        "| Advance | Player | Camera | $09DA | $1F2A | Slot | Phase | $FA20 | Shadows |",
        "| ---: | --- | --- | --- | ---: | --- | ---: | --- | --- |",
    ]
    for r in clock["positions"]:
        lines.append(f"| {r['advance']} | {tuple(r['player'])} | {tuple(r['camera'])} | "
                     f"`{r['action']:02X}` | {r['door']} | `{r['slot']:04X}` | {r['phase']} | "
                     f"`{r['link']:04X}` | `{' '.join(f'{q:02X}' for q in r['shadows'])}` |")
    lines.extend([
        "", "The `$39:B9FD` check (file `$1CB9FD`) is absent during the entire 4790–5092 "
        "door interval. Advance 4905 crosses 2032 while the player is in action `$1C`. "
        f"There are {clock['afterCrossing']} advances from crossing to release. At 5093 "
        "the door flag has dropped when `$39:B9FD`, `$39:BA80` and `$39:BA03` run. "
        "The display registers still receive `13 10 02 4B`. They receive `13 00 00 00` on "
        "5094. Seven earlier advances also lack the call, with unchanged `$09CC` at "
        + ", ".join(map(str, clock["logicHolds"])) + ".", "",
        "The paired images at 1516–1524, 4901–4911 and 5089–5097 have zero changed dots. "
        "The register taps establish the edge timing. Only the interior sample has a visible overlap.", "",
        "## Controlled boundary tests", "",
        "Reuse the state at 2085. On advance 2103 with D=`$1D28`, supply a word in A "
        "at `$39:BA72` (file `$1CBA72`) for the two comparisons. Restore A=1668 on exit "
        "with the resulting flags intact. P at input is `$14`, with 16-bit A and 8-bit X/Y. "
        "The player does not move to the test position. The first control passing at 1024 "
        "uses the same natural player and camera as the one failing at 1023.", "",
        "| A | Kept | Return PC | P | Changed dots against normal, 2102–2106 |",
        "| ---: | --- | --- | --- | --- |",
    ])
    for q in data["limits"]:
        lines.append(f"| {q['x']} | {'yes' if q['inside'] else 'no'} | "
                     f"`{q['returnPc'][:2]}:{q['returnPc'][2:]}` | `{q['flags']:02X}` | "
                     f"{', '.join(map(str, q['changed']))} |")
    lines.extend([
        "", "Outside the interval only `$C2/$C9/$CA`, `$1D28/$1D29` and `$FA20` differ "
        "in WRAM on advance 2103. The next three images exactly match the disabled control. "
        "For each boundary trial the other four memory domain hashes match the normal run "
        "on all five advances.", "",
        "## Visible overlap", "",
        "One control temporarily zeros `$C2/$C9/$CA` between `$7E:20FF` and `$7E:233E` "
        "in each NMI, restoring all three shadows before the next game visit. Five more views "
        "isolate BG1, BG2, OBJ, the backgrounds together and the backdrop. Normal and control "
        "logs agree on inputs to the scene, counters, lag flags and all five memory domains.", "",
        f"Across {band['samples']} images from 2089 through 2121, both isolated tilemaps "
        f"match {band['isolatedLayerPixels']:,} RGB5 dots at the previous scroll, with one "
        f"line added to Y before lookup. At all {band['changed']:,} dots that changed, "
        "the disabled view equals BG1 with sprites hidden. The enabled color is the floor "
        "of (BG1 + OBJ) / 2 per five-bit channel. These checks cover measured overlaps. "
        "They leave other layer priorities and other kinds of actors open.", "",
        "Image 2104 has 375 changed dots. Use camera (1536,2048) and BG2 (896,1408). "
        "Map locations are byte offsets in VRAM. OBJ slots 24 and 28 use attribute `$62`.", "",
        "| Pixel | BG1 map | Word | BG1 index | BG1 alone | OAM | OBJ index | OBJ alone | Visible |",
        "| --- | --- | --- | --- | --- | ---: | --- | --- | --- |",
    ])
    for r in band["points"]:
        detail = ("none | — | —" if r["oamSlot"] is None else
                  f"{r['oamSlot']} | `{r['objIndex']:02X}` | `{r['objColor']:04X}`")
        lines.append(f"| {tuple(r['at'])} | `{r['mapByte']:04X}` | `{r['descriptor']:04X}` | "
                     f"`{r['bgIndex']:02X}` | `{r['bgColor']:04X}` | {detail} | `{r['visible']:04X}` |")
    lines.extend([
        "", "Use the displayed pose for the overlap. Both transfers from the preceding "
        "`$0500/$0508` records match current VRAM byte for byte. The first targets `$C000` "
        "and the second targets `$C200`. The pose pointer comes from `$18`.", "",
        "| Image | WRAM at | Position | Pose | Marker | Pointer | First source | Second source |",
        "| ---: | ---: | --- | --- | --- | --- | --- | --- |",
    ])
    for r in band["poses"]:
        a, b = r["uploads"]
        lines.append(f"| {r['advance']} | {r['advance']-1} | ({r['x']}, {r['y']}) | "
                     f"`{r['image']:02X}` | `{r['marker']:02X}` | `{r['pointer']:06X}` | "
                     f"`{a['source']:06X}` | `{b['source']:06X}` |")
    lines.extend([
        "", "## Reproduction", "",
        "Use the pinned X3 USA image, CX4 and Linux BizHawk 2.11 BSNESv115+. The approach "
        "starts at power on. The climb branches from 2085. Layer and comparison trials "
        "load the appropriate approach or climb state. Keep the original Lua recipes, raw "
        "observations and all inputs private. See the [receipt](linux-x3-foreground.json) "
        "for route hashes, per-image counts and the two queued transfers.", "",
        "Run `python -B tools/parity/linux_x3_foreground.py FIRST --capture --private-recipes "
        "RECIPES --emulator PATH/EmuHawk.exe --rom X3 --cx4 CX4 --timeout 3900`. Use a new "
        "directory outside Git for each capture. Run the same verifier with `FIRST --repeat SECOND` "
        "to compare every CSV, image, memory block and completion receipt. Add `--markdown` to "
        "regenerate this guide. No XSharp replay is included.", "",
    ])
    return "\n".join(lines)


if __name__ == "__main__":
    series.main("X3", TRIALS, analyze, guide)
