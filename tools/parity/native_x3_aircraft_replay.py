"""B355–359. Match the private command stream to post-DMA OAM and the displayed pixels."""

from collections import Counter, defaultdict

from linux_movie_audit import require
import linux_x3_aircraft as capture
from linux_x2_water import half, rgb5, tile_pixel, u16
from native_obj_order import ink, row_budget, unpack
from native_x3_aircraft import X, ZERO, SABER, PAL, BUILD, asm, speech
from native_x3_object_order import NMI, read_events, timeline


def stream(folder, image, run):
    """Only use exposures linked to a complete CPU packet and a later DMA."""
    events = read_events(folder)
    commands, uploads, ports = timeline(events)
    times = tuple(range(capture.FIRST, run["frames"]))
    require(tuple(r["frame"] for r in events if r["at"] == NMI) == uploads == times,
            "Nonconsecutive NMI or OAM DMA")
    require(tuple(c.start for c in commands) == tuple(c.returned for c in commands) == times,
            "Revisit command to display alignment")
    require(all(a["tick"] < b["tick"] for a, b in zip(events, events[1:])), "Invalid event order")
    offsets = defaultdict(list)
    for e in events:
        if e["at"] & 65535 in (0x2111, 0x2112):
            offsets[e["frame"], e["at"] & 65535].append(e["value"])
    shown = {}
    for c, t in zip(commands[:-1], uploads[1:], strict=True):
        oam = unpack((folder/f"{t}-OAM.bin").read_bytes())
        pieces = c.project(image)
        require(all(part.entry == oam[part.entry.slot] for part in pieces) and
                all(e.y == 240 for e in oam[c.reserve+len(pieces):]), f"Different OAM {t}")
        shown[t] = c
    return shown, offsets, ports


def validate_cell(folder, image, t, state, actor, cell):
    a = cell.actor
    require((actor.group, actor.attr, actor.bias) == (a.group, a.attr, a.bias),
            f"Actor output {t}")
    obj = (folder/f"obj-{state['vram']}.bin").read_bytes()
    for _, dest, size, lo, bank in cell.rows:
        start = dest*2-0xC000
        require(obj[start:start+size] == asm.read(image, (bank << 16) | lo, size),
                f"Different transfer at {t}")
    palette = (folder/f"{t}-CGRAM.bin").read_bytes()
    offset = 256 + 16*(actor.attr & 14)
    require(palette[offset:offset+32] == asm.read(image, PAL[a.owner], 32),
            f"Different OBJ row {t} at {a.owner:04X}")


def origin(folder, t, offsets):
    # Mode 1, $2109=$09. Horizontal 512x256 map at word $0800, characters at $0000.
    def pair(port):
        lo, hi = offsets[t, port]
        return lo | (hi << 8)
    return (folder/f"{t}-VRAM.bin").read_bytes(), pair(0x2111), pair(0x2112)


def sub(vram, x, y):
    x, y = x & 511, y & 255
    word = u16(vram, 0x1000+(x >> 8)*2048+64*(y >> 3)+2*((x & 255) >> 3))
    u, v = (x & 7) ^ (7 if word & 0x4000 else 0), (y & 7) ^ (7 if word & 0x8000 else 0)
    i = tile_pixel(vram, 0, word & 1023, u, v, 2)
    return ((word >> 10) & 7)*4+i if i else 0


def sample(folder, image, t, command, state, owner, context=None):
    """Check all unoccluded samples of one actor, accounting for other OAM entries."""
    from PIL import Image
    oam = unpack((folder/f"{t}-OAM.bin").read_bytes())
    colors = (folder/f"{t}-CGRAM.bin").read_bytes()
    obj = bytes(0xC000)+(folder/f"obj-{state['vram']}.bin").read_bytes()
    with Image.open(folder/f"native-{t}.png") as picture:
        screen = picture.convert("RGB")
    counts = Counter()
    checked = set()
    painted = {}
    for p in command.project(image):
        if p.owner != owner:
            continue
        e = p.entry
        for dy in range(e.side):
            y = (e.y+dy) & 255
            if y >= 224:
                continue
            if y not in checked:
                n, tiles = row_budget(oam, y)
                require(n <= 32 and tiles <= 34, f"Potential overflow at {t} line {y}")
                checked.add(y)
            for x in range(max(0, e.x), min(256, e.x+e.side)):
                i = ink(e, obj, x, y)
                if not i or any(ink(old, obj, x, y) for old in oam[:e.slot]):
                    continue
                expected = u16(colors, i*2)
                alternate = u16(asm.read(image, BUILD+2*(i & 15), 2), 0) if owner == SABER else expected
                if context:
                    vram, u, v = context
                    index = sub(vram, x+u, y+v+1)
                    if index:
                        expected = half(expected, u16(colors, 2*index))
                        alternate = half(alternate, u16(colors, 2*index))
                        counts["mixed"] += 1
                actual = rgb5(screen.getpixel((x, y)))
                require(actual == expected, f"Pixel {t} {x},{y} source {i}, {actual} != {expected}")
                counts["points"] += 1
                counts["different"] += actual != alternate
                painted[x, y] = actual
    return counts, painted


def effects(shown):
    """Separate the small diagonal particles and secondary effects from actual pellets."""
    records = defaultdict(list)
    for t, c in shown.items():
        for a, kind in zip(c.actors, c.kinds, strict=True):
            if a.group == 0x26 and kind & 255 == 0x14:
                label = f"Plane {kind >> 8}"
            elif (kind, a.group, a.attr) == (0x10, 0xA8, 0x2B):
                label = "Diagonal"
            elif (kind, a.group, a.attr) == (0x0502, 8, 0x24):
                label = "Secondary"
            elif (kind, a.group, a.attr) == (0, 8, 0x64):
                label = f"Pellet ${a.owner:04X}"
            elif (kind, a.group, a.attr) == (0x0317, 0x27, 0x61):
                label = "Carrier flash"
            else:
                continue
            records[label].append(t)
    return {k: (min(v), max(v), len(v), len(set(v))) for k, v in records.items()}


def exposure(folder, image, run, shown, cells):
    visits = defaultdict(list)
    for t, c in shown.items():
        for a in c.actors:
            key = a.owner, a.pose & 127
            if key not in cells or cells[key].actor.group != a.group:
                continue
            state = run["states"][t-capture.FIRST]
            validate_cell(folder, image, t, state, a, cells[key])
            visits[key].append(t)
    require(visits.keys() == cells.keys(), "Missing actor or pose")
    return dict(visits)


def mouth(folder, image, run, shown):
    """The actor precedes the window update. Its input lives in the previous display's low WRAM."""
    def state(t):
        return (folder/f"{t}-LOW.bin").read_bytes()

    start = next(int(row["frame"]) for row in run["states"] if row["partner"] == "14")
    end = next(int(row["frame"]) for row in run["states"] if row["partner"] == "16")
    data = [state(t) for t in range(start, end+1)]
    signals = [(b[0x1F3F], b[0x1F50], b[0x1F51]) for b in data[:-1]]
    rows = speech(image, signals)
    direct = ticks = finished = 0
    for j, (b, row) in enumerate(zip(data, rows, strict=True)):
        t = start+j
        expected = (b[ZERO+2], b[ZERO+15], b[ZERO+19], u16(b, ZERO+20), b[ZERO+23])
        require(expected == row[:5], f"Different script record {t}, {expected} != {row[:5]}")
        actor, = [a for a in shown[t+1].actors if a.owner == ZERO]
        require(actor.pose == row[4], f"Different submitted partner at {t}")
        if 0 < j < len(data)-1:
            _, visible, flag = signals[j-1]
            ticks += row[-1]
            finished += bool(row[-1] and (visible != 1 or flag != 0))
            direct += (99 if flag else 0) != (row[4] & 127)
    return (start, end, ticks, finished, direct)


def mixed_blade(folder, image, run, shown, visits, offsets, ports):
    out = {}
    for i in range(7, 14):
        totals = Counter()
        for t in visits[SABER, i]:
            setup = tuple(ports[t][p] for p in (0x2100, 0x2105, 0x2109, 0x210C,
                                                0x212C, 0x212D, 0x2130, 0x2131, 0x420C))
            mixed = setup == (15, 9, 9, 0, 19, 4, 2, 127, 0)
            require(mixed or setup == (15, 9, 10, 0, 19, 0, 0, 0, 0), f"Different PPU setup at {t}")
            require(mixed == (t <= 2206), f"Different color math switch {t}")
            context = origin(folder, t, offsets) if mixed else None
            observed, _ = sample(folder, image, t, shown[t], run["states"][t-capture.FIRST], SABER, context)
            totals.update(observed)
        out[i] = totals["points"], totals["mixed"], totals["different"]
    return out


def spans(values):
    """Inclusive stretches during which the open cell is displayed."""
    result = []
    for t in values:
        if not result or result[-1][1]+1 != t:
            result.append([t, t])
        else:
            result[-1][1] = t
    return tuple(map(tuple, result))


def proof(run):
    return (run["frames"], run["distinct"], run["hashes"], run["rgb"], run["low"], run["warnings"])


def collect(base, image, cells):
    normal, held = base/"normal", base/"held"
    first, second = capture.receipt(normal), capture.receipt(held, True)
    require(first["common"] == second["common"] and first["domains"][:2418] == second["domains"][:2418],
            "Different common playback")
    n, _, _ = stream(normal, image, first)
    h, offsets, ports = stream(held, image, second)
    require(all(n[t] == h[t] for t in range(capture.FIRST+1, 2418)), "Different common commands")
    times, fast = exposure(normal, image, first, n, cells), exposure(held, image, second, h, cells)

    def pixels(t, actor):
        return sample(normal, image, t, n[t], first["states"][t-capture.FIRST], actor)

    pilots = {pose: (min(ts), max(ts), len(ts), pixels(min(ts), X)[0]["points"])
              for (actor, pose), ts in times.items() if actor == X}
    witnesses = {(t, actor): pixels(t, actor)[0]["points"] for t, actor in
                 ((1289, 0x1838), (1591, 0x1898), (2099, 0x10D8), (2203, 0x1118))}
    for t in (2415, 2516, 2524):
        require(pixels(t, X)[0]["points"] == 525, f"Different standing pilot {t}")
    idle, speaking, still = [pixels(t, ZERO)[1] for t in (2515, 2516, 2524)]
    require(idle == still and idle.keys() == speaking.keys(), "Different partner footprint")
    changed = sum(idle[k] != speaking[k] for k in idle)
    return dict(receipts=(proof(first), proof(second)), common=first["common"], effects=effects(n),
                witnesses=witnesses, pilots=pilots, speaking=changed, neutral=spans(times[ZERO, 99]),
                accelerated=spans(fast[ZERO, 99]), mouth=mouth(held, image, second, h),
                blade=mixed_blade(held, image, second, h, fast, offsets, ports),
                slash={i: (min(fast[SABER, i]), max(fast[SABER, i])) for i in range(7, 14)})
