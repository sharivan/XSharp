"""X2 USA stage 12. Validate both teleports and the first water publication on Linux."""
from collections import defaultdict
import csv
from functools import lru_cache
from hashlib import sha256

import linux_probe_series as series
from linux_probe_series import Trial, require, u16
from linux_x2_water import background, half, rgb5

TRIALS = {
    "pads": Trial("d1f339e8ea6365234e4156e421e0f30953df910d8d4264e84c2585fc75d506ce",
                  pilot_hash="3C0ADE89340699EAD2001C676877C8389FFFFAE5B618C08F01F1A58D05401682"),
    "no-water": Trial("f40dbd21b7bd4b064562c1e77f61c0b95d8fa2a7d94ae184b194450b1822b9da",
                      pilot_hash="3C0ADE89340699EAD2001C676877C8389FFFFAE5B618C08F01F1A58D05401682")
}
FIELDS = "frame lag stage playerX playerY cameraX cameraY bg3x bg3y math window".split()
WINDOWS = ((1735, 1739), (1784, 1787), (2087, 2091), (2143, 2146), (2285, 2289),
           (2314, 2323), (2442, 2448))
PADS = ((0, 1, 0x1518, (200, 410), (344, 346, 370, 394)),
        (1, 4, 0x15D8, (344, 890), (182, 191, 215, 239)))
CONTACTS = ("2AF06E", "2AF084", "2AF0A0", "2AF0DB", "2AF0E0", "009932")
WATER = "w182C w00BF w1840 w1F40".split()
WORLD = "w09DD w09E0 w1E5D w1E60".split()


def values(row, keys):
    return tuple(int(row[k]) for k in keys)


def row_at(rows, frame, site):
    matches = [q for q in rows[frame] if q["site"] == site]
    require(len(matches) == 1, f"Expected one {site} at counter {frame}")
    return matches[0]


def read_route(path):
    frames = defaultdict(list)
    sites = defaultdict(list)
    for row in csv.DictReader(path.read_text("ascii").splitlines()):
        require(None not in row and None not in row.values(), "Truncated observation")
        frame = int(row["frame"])
        frames[frame].append(row)
        sites[row["site"]].append(frame)
    require([k for k in sites["state"] if k >= 1149] == list(range(1149, 2493)), "Missing state")
    require(sites["before"] == [1148], "Unexpected stage preparation")
    after = row_at(frames, 1148, "00979A")
    require(values(after, ("b1FAD", "b1FAE", "b1FB4", "b1FD9", "b09CC")) == (12, 3, 0, 0, 58)
            and all(int(after[f"b{a:04X}"]) == 0xDC for a in range(0x1FBB, 0x1FCA, 2)),
            "Different stage or weapon preparation")
    require(sites["0098F6"] == [1391, 1905, 2286], "Unexpected gameplay pass boundaries")
    for k, room, origin in zip(sites["0098F6"], (0, 1, 4),
                               ((128, 768, 0, 768), (512, 768, 384, 768), (304, 1088, 256, 1024))):
        row = row_at(frames, k, "0098F6")
        require(values(row, WORLD) == origin and values(row, ("b1FB4", "tick", "b1FD9")) == (room, 0, 0),
                f"Unexpected home for selector {room}")
    return frames, sites


def pad_sequence(frames, sites, i):
    source, dest, slot, center, ticks = PADS[i]
    base = sites["0098F6"][i]
    positions = []
    for site, tick in zip(CONTACTS, (*ticks, ticks[-1], ticks[-1])):
        k = base+tick
        require(len(sites[site]) == 2 and sites[site][i] == k, f"Unexpected visit of {site}")
        tap = row_at(frames, k, site)
        q = row_at(frames, k+1, "state")
        require(values(tap, ("tick", "b1FD9", "b1FB4", "b1F36", "b00D2")) ==
                (tick, 0, dest if site in ("2AF0E0", "009932") else source, 128 if site == "009932" else 0, 4),
                f"Transfer order at {site}")
        require(values(tap, [f"w{p:04X}" for p in (slot+5, slot+8)]) == center, "Wrong pad")
        if site not in ("2AF0E0", "009932"):
            positions.append(dict(tick=tick, cpu=site, advance=k+1, clock=int(tap["b09CC"]),
                                  atPc=list(values(tap, WORLD[:2])), player=list(values(q, WORLD[:2])),
                                  selector=int(q["b1FB4"]), request=int(q["b1F36"])))
    x, y = center
    require([p["player"] for p in positions] == [[x, y], [x, y+5], [x+23, y+5], [x+24, y+5]],
            "Different pull or shake")
    edge = base+ticks[-1]
    require([a["site"] for a in frames[edge] if a["site"] in CONTACTS] == list(CONTACTS[3:]),
            "Out of order pad writes")
    require(values(row_at(frames, edge+1, "state"), ("b00D2", "b1FB4", "b1F36")) == (14, dest, 128),
            "Missing room request")
    lo, hi = edge+32, edge+33
    for k, pc, flag in ((lo, "00DA55", 128), (hi, "00DA6D", 0)):
        require(values(row_at(frames, k, pc), ("b1FB4", "b1F36", "w1F40", "b1FD9")) == (dest, flag, 0, 0),
                "Wrong handoff or clear")
    return dict(source=source, destination=dest, padSlot=f"{slot:04X}", center=list(center),
                steps=positions, clearCounters=[lo, hi])


def heights(t):
    """End of one logical visit in this rematch, with the initial 626 reader already present."""
    require(0 <= t <= 176, "Outside the sampled room")
    published = max(1136, 1265-t) if t >= 2 else 0
    private = max(1136, 1265-t) if t else 0
    prior = max(1136, 1266-t) if t >= 3 else 626
    scroll = (1024-prior) & 65535 if t >= 3 else 8
    return prior, scroll, private, published


def publication(frames, sites):
    require(sites["07C0BF"] == [2286] and sites["07C0FC"] == sites["07C1A5"] == [2316],
            "Missing entry or resource poll")
    require(sites["04DA2D"] == list(range(2317, 2445)), "Expected 128 individual stores")
    require(sites["02E389"] == [*range(2257, 2286), 2314, *range(2316, 2492)],
            "Reader order during the load")
    at_entry = row_at(frames, 2286, "07C0BF")
    require(values(at_entry, "b1F18 b1F39 b1FBD b09FF b09CC".split()+WATER) ==
            (4, 1, 220, 16, 182, 626, 8, 0, 0), "Missing rematch flag or wrong shared line")
    held = [row_at(frames, i, "state") for i in range(2287, 2317)]
    require(all(values(q, "lag b09CC b09DA".split()+WATER) == (0, 182, 34, *heights(0)) for q in held),
            "Entry queue or clock changed")
    trace = []
    for t in range(1, 177):
        index = 2316+t
        k = index-1
        order = [r["site"] for r in frames[k] if r["site"] != "state"]
        first = (["07C0FC", "07C1A5"] if t == 1 else []) + ["02E389", "04D924"]
        require(order[:len(first)] == first, f"Reader must precede writer at visit {t}")
        if 2 <= t <= 129:
            require(order == first+["04DA2D"], f"Unexpected publication order at visit {t}")
        read, state = row_at(frames, k, "02E389"), row_at(frames, index, "state")
        require(values(read, WATER) == heights(t-1), f"Reader input differs at visit {t}")
        require(values(state, ("tick", "b09CC", *WATER)) == (t, (182+t) & 255, *heights(t)),
                f"WRAM at visit {t}")
        if t <= 130:
            writer = row_at(frames, k, "04D924")
            require(values(writer, WATER) == heights(t)[:2]+heights(t-1)[2:],
                    f"Reader result at visit {t}")
            if 2 <= t <= 129:
                store = row_at(frames, k, "04DA2D")
                require(values(store, WATER) == heights(t)[:3]+heights(t-1)[3:],
                        f"Wrong private value before store at visit {t}")
        if t in (1, 2, 3, 4, 128, 129, 130, 131, 176):
            trace.append(dict(tick=t, advance=index, clock=int(state["b09CC"]), order=order,
                              previous=int(read["w1F40"]), reader=int(state["w182C"]),
                              vofs=f"{int(state['w00BF']):04X}", private=int(state["w1840"]),
                              shared=int(state["w1F40"])))
    return dict(firstReaderCounter=sites["02E389"][0], entryCounter=2286, heldClock=182,
                heldAdvances=len(held), records=trace, stores=len(sites["04DA2D"]))


def actor(w, base):
    phase = base + (2 if base == 0x9D8 else 1)
    return dict(phase=[w[phase], w[phase+1]], x=u16(w, base+5), y=u16(w, base+8),
                image=w[base+23] & 127, marker=w[base+15])


def check_snapshot(index, w, state):
    for key in (*WORLD, *WATER, *"b09CC b1FAD b1FAE b1FB4 b1FD9 b1F18 b1F36 b09DA b09DB b09FF".split()):
        a = int(key[1:], 16)
        require((w[a] if key[0] == "b" else u16(w, a)) == int(state[key]), f"Bad {key} at {index}")
    require([u16(w, a) for a in range(0x1FBA, 0x1FCA, 2)] == [0xDC00]*8, "Changed weapon condition")
    p = dict(advance=index, room=w[0x1FB4], clock=w[0x9CC], task=w[0xD2], latch=w[0x1F39], player=actor(w, 0x9D8),
             camera=list(values(state, WORLD[2:])), screens=w[0xC1:0xC3].hex().upper(),
             math=w[0xC9:0xCB].hex().upper())
    require(w[0x1FAD] == 12 and w[0x1FD9] == 0, "Wrong stage or rematch mask")
    if index < 2200:
        _, dest, slot, point, _ = PADS[int(index > 2000)]
        require(w[slot] != 0 and u16(w, slot+10) == 13+256*dest
                and (u16(w, slot+5), u16(w, slot+8)) == point, "Wrong pad record")
        p.update(pad=f"{slot:04X}", step=w[slot+2])
    else:
        require(w[0x1F18] == w[0x1FB4] == 4 and w[0x1F39] == int(index >= 2286) and w[0x1F36] == 0
                and w[0x1818] != 0 and w[0x1822] == 0x20 and w[0xD18] != 0 and w[0xD22] == 0x1E,
                "Incorrect reader or body in the rematch room")
        p.update(body=actor(w, 0xD18), reader=u16(w, 0x182C), shared=u16(w, 0x1F40),
                 writerPhase=w[0x1839], waterY=u16(w, 0x1840), scroll=f"{u16(w, 0xBF):04X}")
        if index < 2317:
            require(w[0xD58] == w[0x1838] == 0, "Barrier or writer appeared early")
        else:
            require(w[0xD58] != 0 and w[0x1838] != 0 and u16(w, 0xD62) == 0x021E
                    and u16(w, 0x1842) == 0x041C and u16(w, 0xD49) == 0xD58
                    and u16(w, 0xD8B) == 0xD18, "Missing partner, water or backlinks")
            p["barrier"] = actor(w, 0xD58)
            require(p["writerPhase"] == (4 if index <= 2445 else 2), "Wrong water phase")
    return p


@lru_cache(maxsize=2)
def water_grid(source):
    return tuple(bytes(background(source, x, y)[1] for x in range(256)) for y in range(512))



def blend(k, lower, palette, bg2):
    """Predict the two measured rematch screen combinations with BG3 disabled in the control."""
    if not k:
        return lower
    if lower != palette[0]:
        return half(palette[k], lower)
    if bg2:
        return half(palette[k], palette[bg2])
    return palette[k]


def compare_pair(index, images, blocks, before, actual):
    from PIL import ImageChops
    full, lower = images["normal"], images["no-water"]
    box = ImageChops.difference(full, lower).getbbox()
    first = None if not box else box[1]
    result = dict(advance=index, firstChangedRow=first)
    if index < 2317:
        return result
    w, v, c = (blocks[k] for k in ("WRAM", "VRAM", "CGRAM"))
    screen, sub, dx, previous = values(before, "b00C1 b00C2 w00BD w00BF".split())
    require(screen == 0x15 and sub in (0x13, 0x11) and w[0xCA] == 0x5F and w[0xC9] == 2
            and dx == 256 and before["b00CA"] == "95" and before["b00C9"] == "2",
            "Unexpected screens or color math")
    bg1 = series.grid(v, 1, values(before, WORLD[2:]))
    bg2 = series.grid(v, 2, values(before, ("w1E9D", "w1EA0"))) if sub & 2 else bytes(256*224)
    pattern = water_grid(v[:0x2000])
    palette = [u16(c, x*2) for x in range(256)]
    require(all(col != palette[0] for j, col in enumerate(palette) if j % 16),
            "Backdrop also appears in a solid BG or OBJ entry")
    scan = full.load()
    below = lower.load()
    counts = [0, 0]
    changed = bare = second = 0
    for y in range(224):
        lines = [pattern[(y+dy+1) & 511] for dy in (previous, actual)]
        for x in range(256):
            a, b = rgb5(scan[x, y]), rgb5(below[x, y])
            p = 256*y+x
            if b == palette[0]:
                require(not bg1[p], "Solid BG1 at a backdrop coordinate")
                if lines[0][x]:
                    bare += not bg2[p]
                    second += bool(bg2[p])
            changed += a != b
            for i, line in enumerate(lines):
                counts[i] += blend(line[x], b, palette, bg2[p]) != a
    require(counts[0] == 0, f"{counts[0]} unmatched RGB5 dots on advance {index}")
    result.update(previousScroll=f"{previous:04X}", currentScroll=f"{actual:04X}",
                  previousSub=f"{sub:02X}", changedDots=changed, fullWater=bare, mixedWithBg2=second,
                  previousMisses=counts[0], currentMisses=counts[1])
    return result

def analyze(folders):
    r = series.provenance(folders, "X2", TRIALS)
    normal = folders["pads"]
    require(series.digest(normal/"frames.csv") == series.digest(folders["no-water"]/"frames.csv"),
            "Layer control changed the observations")
    frames, sites = read_route(normal/"stage.csv")
    r["pads"] = [pad_sequence(frames, sites, i) for i in range(2)]
    r["room"] = publication(frames, sites)
    r["snapshots"], r["images"] = [], []
    indices = [n for start, end in WINDOWS for n in range(start, end+1)]
    observations = series.records(normal, FIELDS, indices)
    views = {"normal": normal, "no-water": folders["no-water"]}
    hashes = {k: sha256() for k in views}
    for index, row in observations.items():
        state = row_at(frames, index, "state")
        require(values(row, FIELDS[1:7]) == values(state, ["lag", "b1FAD", *WORLD]), "Unexpected state")
        blocks = series.memory(normal, index, row)
        r["snapshots"].append(check_snapshot(index, blocks["WRAM"], state))
        images = series.read_screens(views, index, hashes)
        before = row_at(frames, index-1, "state")
        r["images"].append(compare_pair(index, images, blocks, before, int(state["w00BF"])))
    r["observations"] = series.summary(views, hashes, observations)
    return r


def guide(r):
    marks = []
    for pad in r["pads"]:
        for step in pad["steps"]:
            marks.append(f"| {pad['source']} | `{pad['padSlot']}` | {step['tick']} | "
                         f"{step['advance']} | `{step['cpu'][:2]}:{step['cpu'][2:]}` | "
                         f"{tuple(step['atPc'])} | {tuple(step['player'])} | "
                         f"{step['selector']} | `{step['request']:02X}` |")
    water = [f"| {q['tick']} | {q['advance']} | {q['clock']} | {q['previous']} | "
             f"{q['reader']} | `{q['vofs']}` | {q['private']} | {q['shared']} |"
             for q in r["room"]["records"]]
    images = [a for a in r["images"] if "previousMisses" in a]
    picture = [f"| {a['advance']} | `{a['previousScroll']}` | `{a['currentScroll']}` | "
               f"{a['firstChangedRow'] if a['firstChangedRow'] is not None else 'none'} | "
               f"{a['changedDots']:,} | {a['previousMisses']:,} | {a['currentMisses']:,} |" for a in images]
    return "\n".join([
        "# X2 USA stage 12, the two pads to Bubble Crab", "",
        "The first shared water height in the rematch is 1263. The reader consumes it one gameplay "
        "visit later. On this route the prior shared word is zero. A retained low byte equal to 112 "
        "in the [isolated control](../native-crab-waterline/README.md) is still a separate condition.", "",
        "## Route and clock", "",
        "Use Linux BizHawk 2.11 BSNESv115+ with the pinned X2 USA image and the "
        "matching CX4. Start from power on. On the first `$00:979A` at counter 1148 set stage "
        "`$1FAD=12` (decimal), `$1FAE=3` and eight weapon words `$1FBA..1FC9` to `$DC00`. "
        "The title path leaves `$09CC` at decimal 58. This prepares access to the fortress. "
        "It does not supply either checkpoint selector, the rematch mask, actor positions, "
        "movement, water height, transfer request or resource completion.", "",
        "Count t from the first `$00:98F6` in each room. A PC observation sees the advance counter "
        "before the corresponding image. The first counters are 1391, 1905 and 2286. For room 0 "
        "hold Right on t40–394 and add B from t45 except when t modulo 28 is 16. For room 1 "
        "hold Left on t40–239 and B on t40–69, 72–98 and 165–172. Use neutral inputs in room 4.", "",
        "| From | Pad WRAM | t | Advance | PC | X at PC | X after advance | Selector | Request |",
        "| ---: | --- | ---: | ---: | --- | --- | --- | ---: | --- |", *marks, "",
        "Each `$2A:F0DB` (file `$1570DB`) writes `$1FB4` and `$2A:F0E0` writes `$1F36=$80`. "
        "`$00:9932` follows in the same advance and `$D2` becomes `$0E`. The first pad is "
        "`$0D/01` at (200,410), the second `$0D/04` at (344,890). The last position in each "
        "group reflects the shake sequence. The mask `$1FD9` stays clear. The `$00:DA55..DA6D` "
        "observations bracket the clear at counters 1817–1818 and 2176–2177. Both preserve the "
        "selector, clear the request and show shared `$1F40=0` at both ends. That last observation "
        "alone cannot distinguish clearing zero from preserving it.", "",
        "## Room 4", "",
        "The homes are (128,768), (512,768) and (304,1088), with cameras (0,768), (384,768) and "
        "(256,1024). The destination uses `$1F18=4`. The first reader visit at counter 2257 "
        "precedes admission of the boss at `$07:C0BF` (file `$03C0BF`). On advance 2286 the "
        "latch `$1F39` changes from 0 to 1. The body at `$0D18` starts despite `$1FBD=$DC`.", "",
        "On advances 2287–2316 `$09CC` stays at 182, player action `$22`, shared height zero, "
        "reader height 626 and scroll 8. The frontend lag flag stays clear on all 30. During "
        "this interval `$02:E389` is observed at counter 2314. Do not equate its visit or the "
        "display counter with a new controller tick. On counter 2316 the order is `$07:C0FC`, "
        "`$07:C1A5`, `$02:E389` and `$04:D924`.", "",
        "| t | Advance | $09CC | Prior $1F40 | $182C | BG3 VOFS | Private $1840 | Shared $1F40 |",
        "| ---: | ---: | ---: | ---: | ---: | --- | ---: | ---: |", *water, "",
        "The writer `$1C/04` at `$1838` starts beside reader `$20` at `$1818`. "
        "On t1 the body is (464,1088), image 14, marker `$80`. Its barrier at `$0D58` "
        "links back to `$0D18`. X is (304,1088), image 27, marker `$82`. On t2 the reader "
        "still sees zero. At `$04:DA2D` (file `$025A2D`) the new private integer is 1263, "
        "the old shared value is zero and the following state has 1263 in both fields. "
        "There are 128 consecutive stores through t129. At t130 writer phase 4 becomes 2. "
        "Image numbers in the [receipt](linux-x2-rematch.json) use the low seven bits of "
        "`+$17`. Markers are the entire byte at `+$0F`. These are slot observations.", "",
        "## Image alignment", "",
        "A separate route disables only BG3. The game state log and all sampled WRAM, VRAM, "
        "CGRAM, OAM and APURAM hashes must agree. Compare the 256×224 RGB5 images at normal "
        "speed. Use the preceding BG3 scroll, screen masks and BG2 positions with the current "
        "tiles and colors. The vertical address includes the one-line PPU offset. A transparent "
        "BG3 texel leaves the observed lower color. A visible one mixes by per-channel floor "
        "average with a nontransparent lower layer. A missing second operand leaves the full "
        "water color. In these samples the backdrop has no equal solid palette entry.", "",
        "On 2317 TM/TS are still `$15/$13` on screen. BG2 can be the second operand even "
        "where the view without BG3 shows the backdrop. At 658 such pixels use BG2 scroll "
        "(0,1024), before the change to (16,1176). Another 1,264 show full water. On 2318 TS "
        "is `$11`. On 2319 the newly calculated vertical scroll is still one image early.", "",
        "| Advance | Prior VOFS | Current VOFS | First changed row | Changed dots | Prior misses | Current misses |",
        "| ---: | --- | --- | ---: | ---: | ---: | ---: |", *picture, "",
        f"The prior-scroll calculation matches {len(images)*256*224:,} sampled dots. Substituting "
        f"the current BG3 scroll alone misses {sum(a['currentMisses'] for a in images):,}. "
        "This comparison uses the no-BG3 image as a measured input. It does not model every "
        "priority case or compare a complete scene to XSharp.", "",
        "## Reproduction", "",
        "Use `python -B tools/parity/linux_x2_rematch.py FIRST --repeat SECOND` on two separate "
        "private directories. Add `--markdown` for this guide. To collect each directory use "
        "`--capture --private-recipes RECIPES --emulator PATH/EmuHawk.exe --rom X2 --cx4 CX4 "
        "--timeout 2600`. The directory must be new and outside Git. The reviewed private recipes "
        "are `pads.lua` and `no-water.lua`. Do not publish the emulator, ROM, firmware, "
        "images or memory blocks.", "",
    ])


if __name__ == "__main__":
    series.main("X2", TRIALS, analyze, guide)
