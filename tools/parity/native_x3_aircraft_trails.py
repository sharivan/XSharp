"""B355. Bind two X3 effect producers to their private scheduler, queues and displayed image."""
from collections import Counter, defaultdict
from dataclasses import dataclass
from pathlib import Path

import annotated_routines as asm
import linux_x3_aircraft_trails as capture
from linux_movie_audit import require
from linux_x2_water import u16
import native_x3_aircraft_replay as flight
from native_probe import Probe
from native_x3_object_order import check_queues, SELECTORS


SLOTS = range(0x1818, 0x1D18, 32)
DIAGONAL, BURST, ASSIGNED = 0x07FD20, 0x04D6FB, 0x02D8C1
OUTPUT = {DIAGONAL: 0x07FDD3, BURST: 0x04D6DE}
CALLER = {0x07BC2C: 0x07BBFF, 0x07C42E: 0x07C40D}
LUT = {0x0114: (-15, -15, 31, 31), 0x0214: (-15, -15, 31, 31),
       0x0314: (-31, -31, 63, 63), 0x0317: (-63, 0, 127, 47)}


@dataclass
class Life:
    label: int
    start: int
    owner: int
    x: int
    y: int
    last: int = 0
    queue: int = -1
    first: int = 0
    submissions: int = 0
    pieces: int = 0
    exposed: int = 0
    pixels: int = 0
    mixed: int = 0
    covered: int = 0
    masked: int = 0
    cut: int = 0


def spawn(image, event, busy, prior):
    """Use the observed entry fields. Only the allocator chooses a destination."""
    diagonal = event["site"] == DIAGONAL
    p = Probe(image, db=6, d=event["d"], m=8, ix=16 if diagonal and not event["p"] & 16 else 8,
              p=event["p"], a=event["a"], x=event["x"], y=event["y"])
    for slot in busy:
        p.put(slot, 1)
    # Free records can retain bytes that the two producers do not write.
    for slot in SLOTS:
        if slot not in busy:
            for i in range(32):
                p.put(slot+i, prior[slot+i])
            break
    p.put(0x09CB, event["logic"])
    p.put(0x09CC, event["divider"])
    p.put(0x09D6, event["rng"], 2)
    p.put(0x1E5D, event["camx"], 2)
    p.put(0x1E60, event["camy"], 2)
    p.put(0x1FB2, prior[0x1FB2])
    start = DIAGONAL
    if not diagonal:
        p.put(p.d+5, event["wx"], 2)
        p.put(p.d+8, event["wy"], 2)
        p.put(p.d+56, prior[p.d+56])
        start = CALLER[event["caller"]]
    p.run(start, stop=(0x07FD36, *CALLER), limit=3000)
    return p


def visit(p, slot, low):
    """One normal small-pool pass with just this owner and empty queues."""
    for k in range(6):
        p.put(0xE8+k, 0)
    for address in (0x1E5D, 0x1E60, 0x09CB):
        p.put(address, u16(low, address), 2)
    p.put(0x1F5D, low[0x1F5D])
    p.put(0x09E9, low[0x09E9])
    p.run(0x00DB07, limit=2500)
    queues = [i for i in range(6) if p.byte(0xE8+i)]
    if not queues:
        return None
    i, = queues
    require(p.byte(0xE8+i) == 1 and p.word(0x700+64*i) == slot, "Expected one isolated submission")
    return SELECTORS[i]


def starts(image, rows, lows):
    """Match each producer, including every no-op, before following any child."""
    groups = defaultdict(list)
    for r in rows:
        groups[r["frame"]].append(r)
    births = []
    counts, times = Counter(), defaultdict(list)
    for t, group in groups.items():
        prior = lows[t-1]
        busy = {s for s in SLOTS if prior[s]}
        for i, r in enumerate(group):
            pc = r["site"]
            if pc == ASSIGNED and r["slot"] in SLOTS:
                busy.add(r["slot"])
                continue
            if pc not in OUTPUT:
                continue
            diagonal = pc == DIAGONAL
            key = 0 if diagonal else r["id"]
            times[key].append(t)
            end = 0x07FD36 if diagonal else r["caller"]
            j = next(k for k in range(i+1, len(group)) if group[k]["site"] == end)
            out = group[j]
            path = group[i+1:j]
            flag = not r["logic"] & 7 if diagonal else not r["divider"] & 3
            extra = not diagonal and not r["divider"] & 15
            counts[key, "command"] += int(extra)
            p = spawn(image, r, busy, prior)
            require((r["camx"], r["camy"]) == (u16(prior, 0x1E5D), u16(prior, 0x1E60))
                    and (r["logic"], r["divider"]) == (lows[t][0x09CB], lows[t][0x09CC]),
                    f"Producer clock or camera {t}")
            require(p.pc == end and p.word(0x09D6) == out["rng"] and
                    (p.m, p.ix, p.d) == (8 if diagonal else 16, 8, r["d"]) and
                    p.trace.count(0x04BE35) == 2*int(flag)+int(extra) and
                    p.trace.count(0x018000) == int(extra), f"Producer or RNG {t}")
            if diagonal:
                require(r["caller"] == 0x0497CA and r["d"] == 0x09D8 and r["p"] & 32,
                        f"Diagonal caller {t}")
            else:
                require(end == (0x07C42E if key == 0x0317 else 0x07BC2C) and r["p"] & 48 == 16,
                        f"Secondary caller {t}")
                require(tuple(r["w"+str(i)] for i in (0, 2, 4, 6, 8)) ==
                        tuple(v & 65535 for v in (*LUT[key], 3)), f"Effect mask {t}")
                if key != 0x0317:
                    before = group[i-1]
                    require(before["site"] == 0x07BBF4 and before["d"] == r["d"]
                            and before["rng"] == r["rng"], f"Plane producer {t}")
            expected = [0x07FD33 if diagonal else 0x04D6AE, 0x02D859, ASSIGNED, OUTPUT[pc]]
            require([q["site"] for q in path] == (expected if flag else []), f"Reservation sequence {t}")
            if not flag:
                continue
            a, b, first, result = path
            s = next(slot for slot in SLOTS if slot not in busy)
            require(first["slot"] == s == result["slot"] and p.byte(s) == 1 and
                    first["caller"] == b["caller"] == (0x07FD6F if diagonal else 0x04D6B7),
                    f"Small-pool assignment {t}")
            require(tuple(p.word(s+k) for k in (5, 8, 10, 26, 28)) ==
                    tuple(result[k] for k in ("wx", "wy", "id", "vx", "vy")), f"Effect fields {t}")
            if diagonal:
                require((r["biascb"], r["attrcb"]) == (0xF0, 0x2B), f"Graphics lookup {t}")
                label = result["id"] >> 8
                require(result["id"] & 255 == 16 and 38 <= label <= 42, f"Transient selector {t}")
            else:
                require((r["mode"] & 1, r["player"] & 48) == (0, 32), f"Palette source {t}")
                label = key
                require(a["w4"] == 0x0508 and result["id"] == 0x0502 and
                        (a["w0"], a["w2"]) == (result["wx"], result["wy"]), f"Secondary position {t}")
            for slot in busy:
                p.put(slot, 0)
            p.put(0x7F82CB, r["biascb"])
            p.put(0x7F83CB, r["attrcb"])
            births.append((Life(label, t, s, result["wx"], result["wy"]), p))
    return births, counts, times


def replay(image, run, shown, lows):
    """Check all bytes until release, then bind each queued owner to the next actual OAM DMA."""
    births, counts, times = starts(image, run["rows"], lows)
    submissions = defaultdict(dict)
    remaining = {(r["frame"], r["slot"]): r for r in run["rows"] if r["site"] == 0x02F414}
    for life, p in births:
        s = life.owner
        for t in range(life.start, life.start+64):
            low = lows[t]
            if life.label < 256 and t != life.start:
                r = remaining.pop((t, s))
                require((r["camx"], r["camy"], r["wx"], r["wy"]) ==
                        (u16(low, 0x1E5D), u16(low, 0x1E60), p.word(s+5), p.word(s+8)),
                        f"Pre-move camera {t} {s:04X}")
            queue = visit(p, s, low)
            record = bytes(p.byte(s+k) for k in range(32))
            if not p.byte(s) and low[s]:
                # A later allocator can reuse the retired record before this display ends.
                allocated, = (r for r in run["rows"] if r["frame"] == t and r["site"] == ASSIGNED
                              and r["slot"] == s)
                require((t, s, allocated["caller"], allocated["id"], u16(low, s+10)) ==
                        (2332, 0x1838, 0x00DF3F, 0x0502, 0x2833) and allocated["p"] & 2 and
                        (allocated["wx"], allocated["wy"]) == (p.word(s+5), p.word(s+8)) and
                        low[s+14:s+32] == record[14:], "Unexpected reuse after retirement")
                counts[life.label, "reuse"] += 1
            else:
                require(record == low[s:s+32], f"Slot {t} {s:04X}")
            if not p.byte(s):
                require(queue is None, f"Retired effect submitted {t}")
                life.last = t
                break
            if queue is None:
                continue
            require(s not in submissions[t+1] and life.queue in (-1, queue), f"Duplicate owner {t}")
            require(not life.first or t+1 == life.first+life.submissions, f"Split display span at {t}")
            life.queue = queue
            life.first = life.first or t+1
            life.submissions += 1
            submissions[t+1][s] = life
        require(life.last, f"Unbounded effect at {life.start}")
    require(not remaining, "Unexpected diagonal update")
    for t, c in shown.items():
        check_queues(c, lows[c.start])
        actual = {}
        for a, kind in zip(c.actors, c.kinds, strict=True):
            if (kind, a.group, a.attr) in ((0x0010, 0xA8, 0x2B), (0x0502, 8, 0x24)):
                require(a.owner not in actual, f"Two submissions {t}")
                actual[a.owner] = a.queue
        require(actual == {s: life.queue for s, life in submissions[t].items()}, f"Owner or queue {t}")
    return [life for life, _ in births], counts, times, submissions


def omitted_parts(t, image, command, placements, owners):
    """Identify which in-bounds parts ran out of OAM after the reserved slots."""
    from native_obj_order import project

    if command.reserve + len(placements) < 128:
        return []
    full = project("X3", image, command.actors, command.camera, 0)
    require(len(full) < 128, f"Check a larger unreserved packet at {t}")
    return [(t, command.reserve, len(full), part.entry.slot, part.owner, part.entry.x, part.entry.y)
            for part in full[len(placements):] if part.owner in owners]


def check_display(t, projected, vram, oam, colors, scroll, subscroll, sample):
    """Check every opaque effect point, including what appears in front of it."""
    from linux_x2_water import half
    from linux_x3_tunnel import object_colors, object_cutoffs, stage_cell, visible_objects, visible_source

    x1, y1, x2, y2 = scroll
    exposed = set()
    # Apply range and tile limits to the entire OAM list, including the
    # reserved slots. Keep each effect's unoccluded silhouette separately.
    winners = visible_objects(vram, oam, colors)
    cutoffs = object_cutoffs(oam)
    losses = []
    # Fetch can drop a different sprite on the same scanline, revealing
    # an effect or the stage below. Check those coordinates as well.
    for slot in projected.keys() | {s for s, _ in cutoffs}:
        life = projected.get(slot)
        attr = oam[4*slot+3]
        priority, palette = attr >> 4 & 3, attr >> 1 & 7
        if life:
            require((priority, palette) == (2, 5 if life.label < 256 else 2),
                    f"Effect priority {t} slot {slot}")
        for (x, y), ink in object_colors(vram, oam, colors, (slot,), priority, palette).items():
            cut = x >= cutoffs.get((slot, y), 256)
            if not life and not cut:
                continue
            obj = winners.get((x, y))
            bg1 = stage_cell(vram, 1, x+x1, y+y1+1)
            bg2 = stage_cell(vram, 2, x+x2, y+y2+1)
            source, value = visible_source(bg1, bg2, obj)
            is_obj = source.startswith("OBJ")
            expected = value if is_obj else u16(colors, 2*value) & 0x7fff
            visible = is_obj and obj[2] == slot
            if subscroll is not None and (not is_obj or oam[4*obj[2]+3] & 8):
                u, v = subscroll
                index = flight.sub(vram, x+u, y+v+1)
                if index:
                    expected = half(expected, u16(colors, 2*index))
                    if visible and life:
                        life.mixed += 1
            actual = sample(x, y)
            require(actual == expected, f"{source} pixel {t} {x},{y} slot {slot}, {actual} != {expected}")
            if cut:
                if life:
                    life.cut += 1
                if (not obj or obj[2] > slot) and actual != ink:
                    losses.append((t, x, y, slot, source, obj[2] if obj else None))
            elif obj[2] != slot:
                life.masked += 1
            elif not is_obj:
                life.covered += 1
            else:
                life.pixels += 1
                if life.owner not in exposed:
                    life.exposed += 1
                    exposed.add(life.owner)
    return sorted(losses, key=lambda p: (p[2], p[1], p[3]))


def pixels(folder, image, run, shown, offsets, ports, submissions):
    """Resolve $03:8F70 ownership on the display following each command."""
    from PIL import Image
    from linux_x2_water import rgb5

    omitted, fetch = [], []
    for t, owners in sorted(submissions.items()):
        if not owners:
            continue
        setup = tuple(ports[t][p] for p in (0x2100, 0x2105, 0x2109, 0x210C,
                                            0x212C, 0x212D, 0x2130, 0x2131, 0x420C))
        mixed = setup == (15, 9, 9, 0, 19, 4, 2, 127, 0)
        require(mixed or setup == (15, 9, 10, 0, 19, 0, 0, 0, 0), f"PPU setup {t}")
        require(mixed == (t <= 2206), f"Color math change {t}")
        require(ports[t][0x2102] == ports[t][0x2103] == 0, f"Rotated OAM at {t}")
        projected = {}
        command = shown[t]
        placements = command.project(image)
        omitted.extend(omitted_parts(t, image, command, placements, owners))
        for part in placements:
            if part.owner in owners:
                life = owners[part.owner]
                life.pieces += 1
                projected[part.entry.slot] = life
        if not projected:
            continue

        # CPU and scanout are consecutive in this interval. BG1 and BG2
        # use the preceding scroll mirrors. BG3 uses the captured port writes.
        low = (folder / f"{t-1}-LOW.bin").read_bytes()
        scroll = tuple(u16(low, a) for a in range(0xB5, 0xBD, 2))
        subscroll = None
        if mixed:
            subscroll = tuple(lo+256*hi for lo, hi in (offsets[t, 0x2111], offsets[t, 0x2112]))
        page = run["domains"][t]["VRAM"]
        vram = (folder / f"map-{page}.bin").read_bytes()
        oam = (folder / f"{t}-OAM.bin").read_bytes()
        colors = (folder / f"{t}-CGRAM.bin").read_bytes()
        with Image.open(folder / f"native-{t}.png") as frame:
            screen = frame.convert("RGB")
        fetch.extend(check_display(t, projected, vram, oam, colors, scroll, subscroll,
                                   lambda x, y: rgb5(screen.getpixel((x, y)))))
    return omitted, fetch


def collect(base, image):
    run = capture.receipt(base)
    folder = Path(base)/"trails"
    shown, offsets, ports = flight.stream(folder, image, run)
    lows = {t: (folder / f"{t}-LOW.bin").read_bytes() for t in range(capture.flight.FIRST, run["frames"])}
    lives, counts, times, submissions = replay(image, run, shown, lows)
    omitted, fetch = pixels(folder, image, run, shown, offsets, ports, submissions)
    proof = {k: run[k] for k in ("frames", "rgb", "low", "events")}
    proof.update(omitted=omitted, fetch=fetch)
    return lives, counts, times, proof
