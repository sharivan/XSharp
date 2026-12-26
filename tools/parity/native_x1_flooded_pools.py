"""X1 flooded foreground cells and the fortress BG2 plane, without exported imagery."""
import argparse
from collections import Counter
from hashlib import sha1
import json
from struct import unpack

import annotated_routines as asm
import native_layouts as layouts
import native_palette_cycles as cycles
import native_placements as placements
import native_resource_streams as streams
import native_stage_jobs as jobs
import native_tile_programs as tiles
import native_x1_stage_composition as display
from native_probe import M, X, Probe
from test_x1_bank81_effects import foreground
from test_x1_stage_admission import STOP, _clear_lists, _publish, _ready_step


DEST = asm.ROOT / "docs/parity/native-x1-flooded-pools"
SPEC = layouts.GAMES["X1"]
BAND = (1024, 2816, 768, 1024)
SURFACES = ((288, 704), (608, 688), (1056, 688), (1024, 848), (1408, 848))
PORTS = (0x212C, 0x212D, 0x2130, 0x2131, 0x420C)


def _require(ok, message):
    if not ok:
        raise ValueError(message)


def _at(at):
    return dict(bus=asm.label(at), fileOffset=f"{asm.offset(at):06X}")


def _hex(n):
    return f"{n:02X}"


def _records(image, stage):
    return placements.decode_directory(image, placements.DIRECTORIES["X1"])[stage][2]


class Layer:
    """Expand each scene once. The variant service replaces foreground layout bytes only."""

    def __init__(self, image, stage, back, cpu=None):
        row = layouts.pointer_rows(image, SPEC)[stage]
        layer = layouts.read_layer(layouts.Footprint(image), SPEC, row, back)
        self.width = layer.layout.width
        self.height = layer.layout.height
        self.maps = layer.maps
        self.materials = layer.materials
        self.map_base = layer.pointers[3]
        self.scenes = [layer.map_words(i) for i in range(layer.layout.count)]
        self.grid = list(layer.layout.grid)
        if not back and cpu is not None:
            self.grid = [cpu.byte(0x7EE800 + i % self.width + 32 * (i // self.width))
                         for i in range(len(self.grid))]

    def cell(self, x, y):
        _require(0 <= x < 256 * self.width and 0 <= y < 256 * self.height, "Outside layout")
        scene = self.grid[(y // 256) * self.width + x // 256]
        return self.scenes[scene][(y // 16 % 16) * 16 + (x // 16 % 16)]

    def descriptor(self, x, y):
        cell = self.cell(x, y)
        index = (y // 8 % 2) * 2 + x // 8 % 2
        return self.maps[cell][index], self.map_base + 8 * cell + 2 * index

    def cells(self):
        for y in range(0, self.height * 256, 16):
            for x in range(0, self.width * 256, 16):
                yield x, y, self.cell(x, y)

    def high(self):
        for x, y, cell in self.cells():
            for i, word in enumerate(self.maps[cell]):
                if word & 0x2000:
                    yield x + (i % 2) * 8, y + (i // 2) * 8


def _variant(image, stage, flag):
    cpu = foreground(image, stage)
    cpu.put(0x1F88, flag)
    cpu.p &= ~(M | X)
    cpu.run(0x80BC72)
    cpu.p |= M | X
    addresses = [a for a, _ in cpu.writes if 0x7EE800 <= a < 0x7EEC00]
    expected = list(range(0x7EE841, 0x7EE845)) + list(range(0x7EE864, 0x7EE868))
    _require(sorted(addresses) == (expected if stage == 2 and flag & 64 else []),
             "Unexpected variant layout writes")
    return cpu


def _material(cpu, x, y):
    """Run the secondary effect's rounded lookup, stopping before pose selection."""
    cpu.d = display.EFFECT
    cpu.put(0xBAD, x, 2)
    cpu.put(0xBB0, y, 2)
    cpu.put(cpu.d + 0x29, 0xA5A5, 2)
    cpu.run(0x82EF35, stop=(0x82EF5D, 0x82EFA8, *STOP))
    _require(cpu.pc == (0x82EF5D if cpu.x == 14 else 0x82EFA8) and 0x8490A0 in cpu.trace
             and cpu.word(cpu.d + 0x29) == 0xA5A5 and cpu.s == 0x1FF, "Surface sample did not return")
    return cpu.x


def _spans(points):
    result = []
    for x, y in sorted(points, key=lambda p: (p[1], p[0])):
        if result and result[-1][0] == y and result[-1][2] == x:
            result[-1][2] += 16
        else:
            result.append([y, x, x + 16])
    return result


def _foreground(image, stage):
    dry_cpu = _variant(image, stage, 0)
    wet_cpu = _variant(image, stage, 0x5C)
    dry = Layer(image, stage, False, dry_cpu)
    wet = Layer(image, stage, False, wet_cpu)
    changes, reserve = Counter(), Counter()
    front, checks = {13: [], 14: []}, Counter()
    for x, y, cell in wet.cells():
        old = dry.cell(x, y)
        kind = wet.materials.get(cell)
        if old != cell:
            changes[f"{dry.materials[old]:02X} to {kind:02X}"] += 1
        if kind not in front:
            continue
        if y >= 1024:
            reserve[kind] += 1
            continue
        front[kind].append((x, y))
        if stage == 2:
            # For a visible point X with foreground camera L in [0,X],
            # X - L + floor(L/2) >= floor(X/2). BG2 Y is exactly Y-256.
            _require(y + 15 - 256 < 512 or y - 256 >= 688 or x // 2 >= 240,
                     "High-priority BG2 can overlap a flooded cell")
        if kind == 14:
            for w in wet.maps[cell][:2]:
                _require((w >> 10 & 7) == (1 if stage == 2 else 5), "Wrong surface palette")
                checks["high" if w & 0x2000 else "low"] += 1
            if stage == 2:
                _require(_material(wet_cpu, x, y) == 14 and _material(dry_cpu, x, y) != 14,
                         "Rounded material lookup disagrees with the variant")
    rows = _spans(front[14])
    _require(sum(changes.values()) == (340 if stage == 2 else 0), "Unexpected map delta")
    if stage == 2:
        _require(all(dry.materials.get(v) not in front for x, y, v in dry.cells() if y < 1024),
                 "Unexpected water in the base rows")
        _require([(left, y) for y, left, _ in rows] == sorted(SURFACES, key=lambda pt: (pt[1], pt[0])),
                 "Unexpected stage 02 surface starts")
    return wet, dict(changedCells=sum(changes.values()), transitions=dict(sorted(changes.items())),
                     surfaceCells=len(front[14]), interiorCells=len(front[13]),
                     surfaceRuns=rows, surfacePriorities=dict(checks),
                     excludedSurfaceCells=reserve[14], excludedInteriorCells=reserve[13])


def _phase_words(image, stage):
    """Read the palette after the real placement is admitted and its worker ticks."""
    profile = cycles.PROFILES["X1"]
    rows = _records(image, stage)
    event = rows[0 if stage == 2 else 41]
    selector = event.parameter
    script = cycles._program(image, profile, selector)
    _require((event.kind, event.selector, selector) == (1, 0x33, 0x16 if stage == 2 else 0x15),
             "Unexpected palette event")
    cpu = cycles._actor(image, profile, selector, stage, event)
    if stage == 2:
        cpu.put(0x1F88, 0x5C)
    cycles._dispatch(cpu, profile)
    cycles._published(cpu, profile, script, 0)
    first = script["firstColor"]
    _require(first == (16 if stage == 2 else 80) and script["count"] == 16,
             "Unexpected color range")
    cpu.put(profile.hp, 16)
    cpu.put(profile.player, 288 if stage == 2 else 1688, 2)
    frames = []
    for i in range(25):
        if i:
            cycles._dispatch(cpu, profile)
        if not (i % 8):
            if i:
                cycles._published(cpu, profile, script, (i // 8) % 3, (i // 8 - 1) % 3)
            frames.append({slot: cpu.word(0x300 + 2 * slot) for slot in range(first, first + 16)})
        _require(cpu.byte(profile.slot + 19) == 8 - i % 8, "Unexpected palette hold")
        _require(not any((a & 65535) in (0xC0, 0xC1, 0xC3, 0xC9, 0xCA) for a, v in cpu.writes),
                 "Palette task changed screen controls")
    _require(frames[-1] == frames[0] and script["period"] == 24, "Wrong palette cycle")
    changed = [_hex(slot) for slot in frames[0] if len({f[slot] for f in frames}) > 1]
    return frames[:-1], dict(event=event.index, selector=_hex(selector), placement=_at(event.address),
                             header=script["header"], playerX=cycles._box(image, profile, selector)[:2],
                             period=script["period"], changingSlots=changed)


def _window_writes(cpu):
    return [(a & 65535, v) for a, v in cpu.writes if 0x2123 <= a & 65535 < 0x212C
            or 0x212E <= a & 65535 <= 0x212F]


def _patterns(image):
    cpu = Probe(image, db=0x86)
    cpu.run(0x80801F, stop=(0x808052,), limit=3000)
    _require(dict(_window_writes(cpu)) == {r: 255 if r in (0x2127, 0x2129) else 0
                                            for r in (*range(0x2123, 0x212C), 0x212E, 0x212F)},
             "Unexpected reset window controls")
    cpu.run(0x8088EC)
    _require([display._port(cpu, r) for r in (0x2105, 0x2107, 0x2108, 0x210B)] ==
             [[9], [0x51], [0x59], [0x11]] and not _window_writes(cpu),
             "Expected mode 1 and shared word base 1000h")
    cpu.x = 0
    cpu.run(0x808B90, limit=2500)
    _require([display._port(cpu, r) for r in (0x2115, 0x2116, 0x2117)] == [[128], [0], [16]],
             "Expected initial pattern at word 1000h")
    ports = [(a & 65535, v) for a, v in cpu.writes if a & 65535 in (0x2118, 0x2119)]
    _require([a for a, _ in ports] == [0x2118, 0x2119] * 256, "Incomplete pattern")
    return bytes(v for _, v in ports)


def _characters(image, stage, resources, dynamic, first):
    slot = resources["stages"][stage]
    _, queue = jobs.probe(image, resources, int(slot["selector"], 16), deferred=False)
    raw, = queue
    mode, dest, size, offset, bank = unpack("<BHHHB", raw)
    _require((mode, dest, offset, bank) == (128, 0x1100, 0, 127) and size <= slot["outputBytes"],
             "Invalid character transfer")
    _require(len(dynamic["stages"][stage]["selectors"]) == 1
             and not tiles.probe(image, dynamic, stage, 0)[1], "Unaccounted tile program")
    worker = streams.probe("X1", image, int(slot["resource"], 16), base=0)[0]
    return first + bytes(worker.byte(0x7F0000 + j) for j in range(size)), slot["resource"]


def _ink(data, word, x, y):
    """Resolve one planar character. A zero nibble remains transparent."""
    u = x & 7
    v = y & 7
    u = 7 - u if word & 0x4000 else u
    v = 7 - v if word & 0x8000 else v
    pos = (word & 1023) * 32 + 2 * v
    return sum((data[pos + offset] >> (7 - u) & 1) << k for k, offset in enumerate((0, 1, 16, 17)))


def _sample(data, layer, x, y):
    w, addr = layer.descriptor(x, y)
    ink = _ink(data, w, x, y)
    _require(ink, "The requested pixel is transparent")
    return dict(map=_hex(layer.cell(x, y)), descriptor=_at(addr), word=f"{w:04X}",
                high=bool(w & 0x2000), slot=_hex(16 * (w >> 10 & 7) + ink))


def _colors(frames, plane):
    return [frame[int(plane["slot"], 16)] for frame in frames]


def _sample_pair(data, front, back, frames, x, y):
    """No intervening OBJ, BG3 or brightness modulation. Both scrolls track the same camera."""
    top, bottom = _sample(data, back, x, y), _sample(data, front, x, y)
    _require(top["high"] and not bottom["high"], "Sample does not isolate BG2 over BG1")
    a, b = _colors(frames, top), _colors(frames, bottom)
    def fmt(colors):
        return [f"{c:04X}" for c in colors]

    return dict(x=x, y=y, bg2=top, bg1=bottom, highOnly=fmt(a), lowOnly=fmt(b),
                combined=fmt(display.half_add(c, d) for c, d in zip(a, b)))


def _fortress_band(back, data, palette):
    left, right, top, bottom = BAND
    cells = {(x, y) for x, y in back.high() if y >= top}
    _require(cells == {(x, y) for y in range(top, bottom, 8) for x in range(left, right, 8)},
             "Wrong extent of the bottom priority region")
    counts = Counter(back.descriptor(x, y)[0] for x, y in cells)
    _require(all(w >> 10 & 7 == 5 and w & 0x2000 for w in counts), "Unexpected BG2 attribute")
    indices = {w: Counter(_ink(data, w, x, y) for x in range(8) for y in range(8)) for w in counts}
    _require(not any(0 in q for q in indices.values()), "Transparent pixel in uniform band")
    animated = {int(code, 16) - 80 for code in palette["changingSlots"]}
    moving = {w: sum(n for k, n in q.items() if k in animated) for w, q in indices.items()}
    pixels = sum(counts[w] * moving[w] for w in counts)
    _require(indices[0x3408] == {8: 64}, "Tile eight must be solid index eight")
    _require(all(moving[back.descriptor(x, y)[0]] == 0 for x in range(left, right, 8)
                 for y in (768, 776)), "Unexpected cycling index on surface")
    return dict(bounds=list(BAND), descriptors=len(cells), flatTiles=counts[0x3408],
                pixels=len(cells) * 64, animatedPixels=pixels,
                animatedTiles=sorted(_hex(w & 1023) for w in counts if moving[w]))


def _ready(image, stage, checkpoint, flag):
    cpu = _variant(image, stage, flag)
    # The foreground helper loads the two foreground buffers. Populate the
    # corresponding background buffers for incremental camera requests.
    back = Layer(image, stage, True)
    for i, scene in enumerate(back.grid):
        cpu.put(0x7EEC00 + i % back.width + 32 * (i // back.width), scene)
    for scene, words in enumerate(back.scenes):
        for j, word in enumerate(words):
            cpu.put(0x7EA600 + 512 * scene + 2 * j, word, 2)
    for address, value in ((0x1F81, checkpoint), (0x1F9A, 16), (0x1F11, 6), (0x1F12, 6),
                           (0xC0, 0x17), (0xB3, 15), (0xD2, 6)):
        cpu.put(address, value)
    for visit in range(12):
        _ready_step(cpu, visit)
        _require(not _window_writes(cpu), "Stage setup rewrote a window")
    return cpu


def _ports(cpu):
    _publish(cpu)
    _require(not _window_writes(cpu) and display._port(cpu, 0x2132) == [32, 64, 128],
             "Expected retained window and black fixed color")
    result = []
    for port in PORTS:
        value, = display._port(cpu, port)
        result.append(_hex(value))
    for port, reg in ((0x210D, 0xB4), (0x210E, 0xB6), (0x210F, 0xB8), (0x2110, 0xBA)):
        _require(display._port(cpu, port) == [cpu.byte(reg), cpu.byte(reg + 1)],
                 "Scroll publisher differs from its shadow")
    return result


def _event_visit(cpu, x, y):
    cpu.put(0xBAD, x, 2)
    cpu.put(0xBB0, y, 2)
    cpu.put(0xBCF, 16)
    cpu.run(0x80D3B1, stop=STOP, limit=10000)
    _require(cpu.pc not in STOP and not _window_writes(cpu), "Unexpected event boundary")
    writes = [asm.label(pc) for pc in cpu.trace if pc in (0x81F708, 0x81FC24, 0x81FC3B)]
    return dict(player=[x, y], writers=writes, ports=_ports(cpu))


def _scroll(cpu, dx, dy):
    """Advance a controlled foreground camera by a small, unclamped delta."""
    x, y = cpu.word(0x1E4D), cpu.word(0x1E50)
    display._camera(cpu, x + dx, y + dy, x + dx + 128)
    cpu.put(0x1E6A, x, 2)
    cpu.put(0x1E6C, y, 2)
    _clear_lists(cpu)
    saved = cpu.d, cpu.p, cpu.db
    cpu.run(0x80DEF1, stop=STOP, limit=12000)
    _require(cpu.pc == 0x80DF1D and cpu.s == 0x1FF and (cpu.d, cpu.p, cpu.db) == saved,
             "Bad background camera exit")
    return [cpu.word(a) for a in (0xB4, 0xB6, 0xB8, 0xBA)]


def _admission(image, stage, cp, flag):
    cpu = _ready(image, stage, cp, flag)
    phase = cpu.byte(0x1E89)
    event_ids = (0, 2) if stage == 2 else ((41, 42) if cp == 3 else (58, 59))
    _require(all(cpu.byte(0x7EFA02 + 5 * i) for i in event_ids), "Missing expected placement")
    data = dict(checkpoint=cp, flag=_hex(flag), phase=_hex(phase), confirmed=list(event_ids),
                player=[cpu.word(0xBAD), cpu.word(0xBB0)],
                scroll=[cpu.word(a) for a in (0xB4, 0xB6, 0xB8, 0xBA)], ports=_ports(cpu))
    off, on = ["17", "00", "00", "00", "00"], ["17", "15", "02", "7F", "00"]
    _require(data["ports"] == off, "Unexpected first display controls")
    if stage == 2:
        cases, expected = [(128, 624)], [off]
    elif cp == 3:
        cases, expected = [(1664, 655), (1664, 656), (1688, 680), (1584, 780)], [off, on, on, on]
    else:
        cases, expected = [(2832, 624), (2816, 624), (2815, 624), (2816, 624)], [off, off, on, off]
    steps = [_event_visit(cpu, x, y) for x, y in cases]
    _require([row["ports"] for row in steps] == expected, "Unexpected region transition")
    data["events"] = steps
    step = _scroll(cpu, 4 if cp != 4 else -4, 4)
    x, y, bx, by = step
    if stage == 2:
        _require(phase == 14 and 0x80DFDD in cpu.trace and (bx, by) == (x // 2, y - 256),
                 "Wrong half-speed background")
    else:
        _require(phase == 4 and 0x80DFCA in cpu.trace and (bx, by) == (x, y),
                 "Wrong full-speed background")
    data.update(steppedScroll=step, steppedPorts=_ports(cpu))
    return data


def describe(image):
    """Compare bounded CPU visits, map metadata and small BGR555 observations."""
    _require(sha1(image).hexdigest() == asm.REVISIONS["X1"], "Wrong X1 revision")
    resources = jobs.catalogue("X1", image)
    dynamic = tiles.catalogue("X1", image)
    initial = _patterns(image)
    rows = []
    for stage in (2, 11):
        front, cells = _foreground(image, stage)
        back = Layer(image, stage, True)
        frames, palette = _phase_words(image, stage)
        data, resource = _characters(image, stage, resources, dynamic, initial)
        events = _records(image, stage)
        _require(not any((r.kind, r.selector) in ((1, 0x19), (2, 0x10)) for r in events),
                 "Unexpected stage 01 marker or follower")
        crossings = [{**_at(r.address), "index": r.index, "x": r.x, "parameter": _hex(r.parameter)}
                     for r in events if (r.kind, r.selector) == (2, 4)]
        row = dict(stage=_hex(stage), resource=resource, foreground=cells, script=palette,
                   crossings=crossings, samples=[])
        if stage == 2:
            expected = {(x, y) for y in range(512, 688, 8) for x in range(16, 240, 8)}
            _require(set(back.high()) == expected, "Unexpected high BG2 coverage")
            row.update(highBounds=[16, 240, 512, 688],
                       admissions=[_admission(image, stage, 0, flag) for flag in (0, 0x5C)])
            for x, y in SURFACES:
                plane = _sample(data, front, x, y + 1)
                row["samples"].append(dict(x=x, y=y + 1, bg1=plane,
                                           colors=[f"{c:04X}" for c in _colors(frames, plane)]))
        else:
            row.update(band=_fortress_band(back, data, palette),
                       admissions=[_admission(image, stage, cp, 0) for cp in (3, 4)],
                       enable={**_at(events[42].address), "rect": _at(0x86EC82)})
            for x, y in ((1568, 768), (1575, 770), (1578, 859),
                         (2656, 768), (2663, 770), (2700, 824)):
                row["samples"].append(_sample_pair(data, front, back, frames, x, y))
        rows.append(row)
    return dict(game="X1", romSha1=asm.REVISIONS["X1"], scope="CPU writes and conditional layer samples",
                screenRegisters=[f"{v:04X}" for v in PORTS], stages=rows)


def render(report):
    forest, fortress = report["stages"]
    cells, band = forest["foreground"], fortress["band"]
    lines = [
        "# X1 flooded pools and the fortress blend", "",
        f"USA 1.0 `{report['romSha1']}`. Level package **02** selects stage `$02`. Package **11** uses "
        "decimal numbering and selects stage `$0B`. Coordinates are world pixels and right and bottom "
        "ends are exclusive. The [evidence](evidence.json) includes the headerless file offsets, "
        "placement records, palette ranges and CPU observations.", "",
        "| Location | Surface source | Color source |",
        "| --- | --- | --- |",
        "| Chameleon pools | Foreground variant in BG1. The player can also trigger sprite effects. "
        "| BG palette 1, including the cycle at `$85:80DB`. The tested path has no color math. |",
        "| Fortress shafts | High-priority BG2 tiles extend across the bottom 256-pixel row of the "
        "background from X 1024 to 2816. | BG palette 5, usually slot `$58`. In the active region the "
        "PPU takes the half sum of two opaque inputs, with BG2 in front of low BG1. |", "",
        "Neither path requests the [stage 01 BG3 surface](../native-x1-stage-composition/README.md) "
        "or its follower. The tests found no window clipping of the surface. A region that **enables "
        "color math** and tiles that **bound the visible color** serve different purposes.", "",
        "## Foreground placement", "",
        "Start package 02 at checkpoint zero, camera (0,512), player (128,512). The "
        "[variant service](../native-code/x1/x1-stage-variant.md) checks overflow after testing the "
        "word at `$1F87` in 16-bit accumulator mode. Bit 6 of `$1F88` selects the altered layout. "
        "Controls include 00, 3F, 40, 5C, 80 and FF hex. Only `$7E:E841..E844` and `$7E:E864..E867` "
        "change in that foreground layout. Expanding the new scene IDs changes "
        f"{cells['changedCells']} 16-pixel map words within the examined scene grid.", "",
        "| Material change | Cells |", "| --- | ---: |",
    ]
    for transition, count in cells["transitions"].items():
        lines.append(f"| `{transition}` | {count} |")
    lines.extend([
        "", "The variant has 63 surface cells (material `$0E`) and 210 submerged cells (`$0D`) "
        "in rows Y below 1024. The base grid has none there. Another 63 and 210 in the lower source "
        "rows are excluded from the foreground comparison. At Y 864 material `$0D` starts at X 1344 "
        "and occupies [1344,1392) and [1408,1664). At (1104,864) material `$3B` remains under the "
        "surface on both paths. Water contact cannot be inferred by extending the surface downward.", "",
        "| Package | First Y | Surface X range |", "| --- | ---: | --- |",
    ])
    for row in (forest, fortress):
        for y, left, right in row["foreground"]["surfaceRuns"]:
            lines.append(f"| {int(row['stage'], 16):02d} | {y} | [{left},{right}) |")
    lines.extend([
        "", "Each of the 63 Chameleon cells was also read by the [type 1 ID 18 follower]"
        "(../native-code/x1/x1-pool-f3cf-18.md) lookup at `$82:EF35`, entering the current foreground "
        "through `$84:90A0`. This controlled sample stops before pose selection. The effect rounds Y "
        "to `(playerY+8) & $FFF0`, temporarily adds an eight-pixel probe offset and accepts exactly "
        "`$0E`. For the left pool the accepted inputs are X [288,384), Y [696,712). Events 2 and 18 "
        "place these effects. The [player's own effects](../native-code/x1/x1-water-surface.md) have "
        "additional HP and edge gates.", "",
        "All 126 top quadrants use BG1 palette 1. Of these, 106 have high priority and 20 low. "
        "The [background camera](../native-code/x1/x1-event-03.md) at checkpoint zero uses mode "
        "`$0E`, which targets half horizontal speed and Y minus 256. High BG2 tiles occur only in "
        "[16,240) × [512,688) of this background. The shallow edges project above this strip. For a "
        "visible world X and left camera L, BG2 X is `X−L+floor(L/2)`, at least `floor(X/2)`. The "
        "deeper cells start at X 1024 or beyond, outside that strip at stable scroll. Event 0, type 1 "
        "ID `$33` selector `$16`, loads 16 colors at CGRAM index `$10`. Its player interval is "
        "[0,1984). Slots 11, 12, 17, 18, 19, 1A and 1B hex change over three eight-visit phases. "
        "The later type 2 ID 04 crossings at X 5184 and 6976 lie well beyond the pools.", "",
        "| Chameleon sample | Map | BG1 word | Priority | CGRAM | BGR555 across the three phases |",
        "| --- | --- | --- | --- | --- | --- |",
    ])
    for row in forest["samples"]:
        tile = row["bg1"]
        lines.append(f"| ({row['x']},{row['y']}) | {tile['map']} | {tile['word']} | "
                     f"{'High' if tile['high'] else 'Low'} | {tile['slot']} | {' / '.join(row['colors'])} |")
    lines.extend([
        "", "## Fortress controls and geometry", "",
        "The [full-speed mode](../native-code/x1/x1-shared-80dfca.md) at checkpoints 3 and 4 "
        "keeps both scrolls aligned on the controlled camera steps. The initial screen controls "
        "match the Chameleon cases. At checkpoint 3 the player begins at (1600,512), camera "
        "(1536,512). [Event 42](../native-code/x1/x1-event-00.md) at `$85:A400` uses rectangle "
        "`$86:EC82`. Every player visit in [1664,1712) × [656,704) reaches `$81:F708` four times. "
        "Selectors 3E, 3F, 2E and 0A hex set the two screen control pairs, minimum camera X 1536 "
        "and maximum camera Y 768. The enable persists after leaving that rectangle. At checkpoint "
        "4 the player begins at (2832,512), camera (2704,512). [Event 59]"
        "(../native-code/x1/x1-event-04.md) at `$85:A486` enables on crossing X 2816 to the left at "
        "`$81:FC24` and clears on the forward crossing at `$81:FC3B`.", "",
        "The camera preload admits the real placements. Subsequent visits control player coordinates "
        "directly. The table records writes by the [display publisher]"
        "(../native-code/x1/x1-shared-808a45.md), in hexadecimal order TM, TS, CGWSEL, CGADSUB, HDMAEN.", "",
        "| Package | Checkpoint | Flag 1F88 | Player | Writer | 212C 212D 2130 2131 420C |",
        "| --- | ---: | --- | --- | --- | --- |",
    ])
    for row in (forest, fortress):
        for start in row["admissions"]:
            for visit in start["events"]:
                x, y = visit["player"]
                writers = visit["writers"]
                action = "None" if not writers else writers[0] + (" ×4" if len(writers) == 4 else "")
                lines.append(f"| {int(row['stage'], 16):02d} | {start['checkpoint']} | {start['flag']} | "
                             f"({x},{y}) | {action} | `{' '.join(visit['ports'])}` |")
    lines.extend([
        "", "The reset sets the window enable masks to zero. The sampled setup, event visits and "
        "publisher do not rewrite `$2123..212B` or `$212E..212F`. Fixed color writes are `20 40 80` "
        "hex, setting all components to zero. Under `17 15 02 7F`, the main screen enables BG1, BG2, "
        "BG3 and OBJ. The subscreen excludes BG2. CGWSEL selects the subscreen without color-window "
        "clipping and CGADSUB requests half addition. These samples use opaque tiles on both screens, "
        "with no intervening sprite or BG3.", "",
        f"The bottom BG2 strip contains {band['descriptors']:,} high priority, palette 5 descriptors. "
        f"All {band['pixels']:,} pixels have nonzero indices. The initial pattern writer "
        "[at $80:8B90](../native-code/x1/x1-shared-808b90.md) makes tile 08 solid index 8. "
        f"{band['flatTiles']:,} descriptors select this tile. The [stage transfer]"
        "(../native-stage-jobs/x1.md) supplies the remaining characters from resource 94 hex. "
        "Events 41 and 58 select palette program `$15` at `$85:80F8`, covering player X [1376,2960). "
        f"Only {band['animatedPixels']} pixels, on tiles AE and AF hex, use slots 51 through 53 "
        "that change every eight visits. The first 16 lines use none of the cycling slots.", "",
        "| World | BG2 slot | BG2 alone | BG1 slot | BG1 alone | Half sum |",
        "| --- | --- | --- | --- | --- | --- |",
    ])
    for row in fortress["samples"]:
        def runs(key):
            colors = row[key]
            return colors[0] if len(set(colors)) == 1 else " / ".join(colors)

        lines.append(f"| ({row['x']},{row['y']}) | {row['bg2']['slot']} | {runs('highOnly')} | "
                     f"{row['bg1']['slot']} | {runs('lowOnly')} | {runs('combined')} |")
    lines.extend([
        "", "The last columns are conditional BGR555 values before brightness, using "
        "`floor((main+sub)/2)` per channel. To test the normal non-interlaced projection at a given "
        "published scroll, subtract horizontal scroll from world X and vertical scroll plus one "
        "from world Y. At (1536,719) the first three samples land at (32,48), (39,50), (42,139). "
        "At (2560,655) the other three land at (96,112), (103,114), (140,168). Select a published "
        "frame without foreground objects over those points. Compare both planes and the palette "
        "phase independently of their final sum.", "",
        "## Engine and replay", "",
        "[BackgroundFollow](../../../XSharp/Engine/Entities/Logical/BackgroundFollow.cs) provides "
        "full and half-X tracking with a 16-pixel step and 256-pixel correction. The fortress branch "
        "of [DrawBlendedLayers](../../../XSharp/Engine/SnesColorComposition.cs) samples lower terrain "
        "and actors separately from upper background. [ForegroundBlend.Composite]"
        "(../../../XSharp/Engine/Entities/Logical/ForegroundBlend.cs) averages opaque five-bit "
        "channels. These source paths are consistent with the two opaque input samples. Live layer "
        "priority, preemption by sprites, palette timing and rendered parity need separate measurement.", "",
        "Run `python -B tools/parity/native_x1_flooded_pools.py` with `XSHARP_TEST_ROM_X1` set. "
        "Use `--write` after reviewing changed evidence. The [tests]"
        "(../../../tools/parity/test_x1_flooded_pools.py) also compare the camera encodings when "
        "all three revisions are supplied. The probes follow the [stage admission fixtures]"
        "(../../../tools/parity/test_x1_stage_admission.py). They substitute the audited level buffers, "
        "omit external transfers and scheduler waits, and execute camera and display code separately "
        "from the [palette worker](../native-palette-cycles/README.md). Only the listed CPU paths "
        "and conditional colors are established. No image or tile data is emitted.", "",
    ])
    return "\n".join(lines)


def documents(image):
    report = describe(image)
    return {"README.md": render(report), "evidence.json": json.dumps(report, indent=2) + "\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    asm.verify(documents(asm.load_game("X1")), DEST, args.write)
    print("Verified both X1 flooded layouts and four controlled checkpoint entries.")


if __name__ == "__main__":
    main()
