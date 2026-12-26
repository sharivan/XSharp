"""Exercise door map edits, terrain lookups and the transfer queues in the three US releases."""
import argparse
from collections import Counter
from dataclasses import dataclass, replace
from functools import lru_cache
from hashlib import sha1
import json
from struct import unpack
from zipfile import ZipFile

import annotated_routines as asm
import native_layouts as layouts
from native_placements import DIRECTORIES, decode_directory, stream_location
from native_probe import M, X, Probe

DEST = asm.ROOT / "docs/parity/native-door-maps"
QUEUE = 0x7EF000
SEQUENCE = ("initial", "repeat", "restore")
OPEN = (0, 1, 2, 3, 4, 5)
CLOSE = (0, 3, 1, 4, 2, 5)
LEFT = (0, 1, 2)
KINDS = ("opening", "closing", "map", "material")
ALTERNATES = {"X1": {2: 0x1F88, 4: 0x1F96, 6: 0x1F90}, "X2": {}, "X3": {2: 0x1FC0, 3: 0x1FBE}}


@dataclass(frozen=True)
class Title:
    stage: int
    camera: int
    pointer: int
    cursor: int
    slot: int
    write: int
    publish: int
    terrain: int
    tiles: int
    dma: int
    reset_size: int


GAMES = {
    "X1": Title(0x1F7A, 0x1E4D, 0x0B95, 0xA5, 0x1628, 0x849111, 0x80B8D7, 0x8490A4, 0x80B995, 0x80BA09, 0),
    "X2": Title(0x1FAD, 0x1E5D, 0x09C5, 0xA6, 0x1518, 0x08CBCD, 0x00B69A, 0x08CB60, 0x00B758, 0x7E2408, 0x5DE),
    "X3": Title(0x1FAE, 0x1E5D, 0x09C5, 0xA6, 0x1518, 0x04BEC0, 0x00BB6C, 0x04BE53, 0x00BC2A, 0x7E244E, 0x624),
}


@dataclass(frozen=True)
class Family:
    opened: int
    closed: int
    mask: int
    opening: int
    closing: int
    calls: tuple
    loads: tuple
    horizontal: bool = False
    fixed: bool = False


X1 = Family(0x86D913, 0x86D8CB, 0x7F, 0x81E8CB, 0x81E82C,
            (0x81E75F, 0x81E790, 0x81E801),
            (0x81E8E1, 0x81E900, 0x81E916, 0x81E930, 0x81E953, 0x81E969,
             0x81E840, 0x81E87A, 0x81E8AA))
X2 = Family(0x06E405, 0x06E375, 0x7F, 0x01E240, 0x01E192,
            (0x01E079, 0x01E0AE, 0x01E133),
            (0x01E265, 0x01E284, 0x01E29A, 0x01E2B4, 0x01E2D7, 0x01E2ED,
             0x01E1B5, 0x01E1EF, 0x01E21F))
X3 = Family(0x06D653, 0x06D59F, 0x3F, 0x01E317, 0x01E269,
            (0x01E13F, 0x01E18A, 0x01E21F),
            (0x01E33C, 0x01E35B, 0x01E371, 0x01E38B, 0x01E3AE, 0x01E3C4,
             0x01E28C, 0x01E2C6, 0x01E2F6))
FAMILIES = {
    "X1": {
        7: X1,
        0x15: replace(X1, calls=(0x81EBF1, None, 0x81EC36)),
        0x16: replace(X1, closed=0x86DBB6, closing=0x81EDBC, calls=(0x81ED01, 0x81ED32, 0x81ED93),
                      loads=X1.loads[:6] + (0x81EDC3, 0x81EDEC, 0x81EE0B), fixed=True),
    },
    "X2": {
        7: X2,
        0x11: replace(X2, opened=0x06E519, closed=0x06E3BD),
        6: Family(0x06E365, 0x06E375, 0x7F, 0x01DE92, 0x01DDF3,
                  (0x01DD33, 0x01DD5C, 0x01DDC8),
                  (0x01DEA8, 0x01DEC7, 0x01DEDD, 0x01DEF7, 0x01DF1A, 0x01DF30,
                   0x01DE07, 0x01DE41, 0x01DE71), horizontal=True),
    },
    "X3": {7: X3, 0x11: replace(X3, opened=0x06D737, closed=0x06D5F9)},
}


@lru_cache(maxsize=2)
def _reset_copy(game, image):
    """Run the original reset loop once per image. Keep its bytes in memory for the per-stage probes."""
    cpu = Probe(image, db=0)
    cpu.run(0x00801A, stop={0x008038}, limit=5000)
    size = GAMES[game].reset_size
    copied = bytes(cpu.byte(0x7E2000 + k) for k in range(size))
    if copied != asm.read(image, 0x088000, size) or cpu.trace.count(0x00802E) != size // 2:
        raise ValueError("WRAM copy at reset differs")
    return copied


class Receipt(layouts.Footprint):
    def __init__(self, image):
        super().__init__(image)
        self.records = {kind: {} for kind in KINDS}
        self.counts = Counter()

    def check(self, kind, bus, size):
        self.counts[kind] += size
        return self.read(kind, bus, size)


class DoorProbe(Probe):
    """Record effective data reads. Direct page pointer fetches have 16-bit bus addresses."""

    def __init__(self, image, game, stage, alternate=False, proof=None):
        super().__init__(image, db=layouts.GAMES[game].directory >> 16)
        self.game, self.stage, self.spec = game, stage, GAMES[game]
        self.proof = proof or Receipt(image)
        self.reads = []
        self.put(self.spec.stage, stage)
        self.flag = ALTERNATES[game][stage] if alternate else None
        if self.flag:
            self.put(self.flag, 0x40)
        if self.spec.reset_size:
            for i, b in enumerate(_reset_copy(game, image)):
                self.put(0x7E2000 + i, b)
        directory = layouts.GAMES[game]
        self.row = stage
        if game == "X3":
            self.run(0x00BE98)
            self.row = 16 if stage == 14 else layouts.VARIANTS[stage] if alternate else stage
            if self.x != 3 * self.row:
                raise ValueError("Unexpected X3 layer selector")
        row = layouts.pointer_rows(image, directory)[self.row]
        layer = layouts.read_layer(layouts.Footprint(image), directory, row, False, descriptors=False)
        self.base = directory.map_base
        self.maps, self.materials = row[3:5]
        self.put(self.spec.pointer - 3, self.materials, 3)
        self.put(self.spec.pointer, self.maps, 3)
        self.info = info = layer.layout
        for j in range(info.height):
            for i in range(info.width):
                self.put(0x7EE800 + 32 * j + i, info.grid[info.width * j + i])
        for i, b in enumerate(layer.expanded()):
            self.put(self.base + i, b)
        if game == "X1":
            self.p &= ~(M | X)
            self.run(0x80BC72)
            self.p |= M | X
        self.owners = {}
        for j in range(info.height):
            for i in range(info.width):
                key = self.byte(0x7EE800 + 32 * j + i)
                self.owners.setdefault(key, []).append((i, j))

    def byte(self, addr):
        if addr >= 0x10000 and addr & 0x8000 and addr >> 16 not in (0x7E, 0x7F) and self.trace:
            self.reads.append((self.trace[-1], addr))
        return super().byte(addr)

    def cell(self, x, y):
        if not (0 <= x < 256 * self.info.width and 0 <= y < 256 * self.info.height):
            raise ValueError("Door cell outside the selected scene grid")
        scene = self.byte(0x7EE800 + 32 * (y >> 8) + (x >> 8))
        if scene >= self.info.count:
            raise ValueError("Door targets an unexpanded scene")
        return scene, self.base + 512 * scene + ((x & 0xF0) >> 3) + ((y & 0xF0) << 1)

    def terrain_at(self, x, y):
        """Query the native material reader at a pixel with a separate zero-offset point actor."""
        _, addr = self.cell(x, y)
        number = self.word(addr)
        if number >= layouts.MAP_COUNT:
            raise ValueError("Investigate out-of-range material lookup")
        self.d = 0x1000
        self.put(self.d + 5, x, 2)
        self.put(self.d + 8, y, 2)
        self.put(self.d + 0x29, 0, 2)
        self.reads.clear()
        self.run(self.spec.terrain)
        data = self.materials + number
        # The M16 fetch includes a neighbour. AND #$00FF discards it, so only credit the low byte.
        pc = self.spec.write - 9
        if self.reads != [(pc, data), (pc, data + 1)] or self.y != number & 255:
            raise ValueError("Unexpected effective material address or map ID")
        if self.a != self.proof.check("material", data, 1)[0]:
            raise ValueError("Terrain result differs")
        return number, self.a


def coordinates(event, family):
    x, y = event.x, event.y
    if family.horizontal:
        return [(x + dx, y + dy) for dy in (0, 16) for dx in (-16, 0, 16)]
    return [(x + dx, y + dy) for dx in (0, 16) for dy in (-16, 0, 16)]


def vram_word(x, y):
    return 0x5000 + ((x & 0x100) << 2) + ((x & 0xF0) >> 3) + ((y & 0xF0) << 2)


def _drain(cpu, destinations):
    """Match the actual channel-zero registers in order. Do not implement VRAM or an NMI clock."""
    cpu.d = 0
    cpu.run(cpu.spec.dma, limit=500)
    expected = [(0x4300, 1), (0x4301, 0x18)] if destinations else []
    for i, word in enumerate(destinations):
        src = QUEUE + 8 * i + 4
        expected.extend([(0x2115, 0x80), (0x2116, word & 255), (0x2117, word >> 8),
                         (0x4305, 4), (0x4306, 0), (0x4302, src & 255),
                         (0x4303, (src >> 8) & 255), (0x4304, 0x7E), (0x420B, 1)])
    actual = [(a & 0xFFFF, v) for a, v in cpu.writes if 0x2100 <= (a & 0xFFFF) <= 0x43FF]
    if actual != expected or cpu.word(cpu.spec.cursor):
        raise ValueError("DMA request order, size, register state or final queue cursor differs")


@dataclass(frozen=True)
class Patch:
    source: int | None
    order: tuple
    visible: tuple
    destinations: tuple
    requested: tuple


def patch(cpu, event, phase, camera=None):
    """Enter at a JSR site or at the X3 bypass check and stop before unrelated caller effects."""
    f = FAMILIES[cpu.game][event.selector]
    spec, x, y = cpu.spec, event.x, event.y
    left, top = (max(x - 120, 0), max(y - 112, 0)) if camera is None else camera
    cpu.put(spec.camera, left, 2)
    cpu.put(spec.camera + 3, top, 2)
    if cpu.word(spec.cursor):
        raise ValueError("Expected an empty tile queue")
    cpu.d = spec.slot
    cpu.put(cpu.d + 5, x, 2)
    cpu.put(cpu.d + 8, y, 2)
    cpu.put(cpu.d + 10, event.selector)
    cpu.put(cpu.d + 11, event.parameter)
    cpu.put(cpu.d + 26, y if f.horizontal else x, 2)
    cpu.reads.clear()
    closing = phase == "restore"
    site = f.calls[SEQUENCE.index(phase)]
    if site is None:
        raise ValueError("This door has no second opening call")
    start, stop, skip = site, (site + 3,), False
    if cpu.game == "X3" and phase == "initial":
        start, stop, skip = 0x01E139, (0x01E142, 0x01E14E), bool(event.parameter & 0x40)
    elif cpu.game == "X3" and closing:
        start, stop, skip = 0x01E217, (0x01E222, 0x01E22E), (event.parameter & 0x1F) == 0x11
    cpu.run(start, stop=stop, limit=2200)
    if (cpu.m, cpu.ix, cpu.d, cpu.s, cpu.db) != (8, 8, spec.slot, 0x1FF, f.opened >> 16):
        raise ValueError("Register contract after door edit differs")
    if cpu.pc != stop[int(skip)] or (site in cpu.trace) == skip:
        raise ValueError("Door branch took an unexpected path")
    if skip:
        if cpu.reads or cpu.writes:
            raise ValueError("Skipped door call still wrote memory or read data")
        return Patch(None, (), (), (), ())
    order = LEFT if closing and f.fixed else CLOSE if closing else OPEN
    target = f.closing if closing else f.opening
    calls = [pc for pc in cpu.trace if pc in (target, spec.write, spec.publish)]
    if calls != [target] + [spec.write, spec.publish] * len(order):
        raise ValueError("Foreground edit must precede each publication")
    if closing:
        cursor = f.closed if f.fixed else f.closed + 6 * cpu.stage
        loads = f.loads[6:]
        data = cpu.proof.check("closing", cursor, 6)
        pattern = unpack("<3H", data) * 2
    else:
        cursor = f.opened + 12 * (event.parameter & f.mask)
        loads = f.loads[:6]
        data = cpu.proof.check("opening", cursor, 12)
        pattern = unpack("<6H", data)
    expected = [(pc, cursor + 2 * i + b) for i, pc in enumerate(loads) for b in (0, 1)]
    if [r for r in cpu.reads if r[0] in loads] != expected:
        raise ValueError("Indirect pattern reads differ from the selected table")
    if cpu.word(cpu.d + 0x27) != (cursor + len(data) - 2) & 0xFFFF:
        raise ValueError("Incorrect final slot cursor")
    coords = coordinates(event, f)
    reads, edits, queue, words, visible = [], [], bytearray(), [], []
    for i in order:
        px, py = coords[i]
        _, dest = cpu.cell(px, py)
        number = pattern[i]
        edits.extend([(dest, number & 255), (dest + 1, number >> 8)])
        if not (-16 <= px - left < 272 and -16 <= py - top < 240):
            continue
        visible.append(i)
        source = cpu.maps + 8 * number
        if number >= layouts.MAP_COUNT or (cpu.maps ^ (source + 7)) >> 16:
            raise ValueError("Invalid descriptor or lookup crossing a bank")
        raw = cpu.proof.check("map", source, 8)
        reads.extend((spec.tiles + 10 * (b // 2), source + b) for b in range(8))
        for row in (0, 1):
            dest_word = vram_word(px, py) + row * 32
            words.append(dest_word)
            queue.extend((0x80, dest_word & 255, dest_word >> 8, 4))
            queue.extend(raw[4 * row:4 * row + 4])
    if [r for r in cpu.reads if r[0] not in loads] != reads:
        raise ValueError("Unexpected descriptor read")
    if [(a, v) for a, v in cpu.writes if cpu.base <= a < 0x7EA600] != edits:
        raise ValueError("Foreground addresses, order or map values differ")
    queue_offsets = [a - QUEUE for a, _ in cpu.writes if QUEUE <= a < QUEUE + 0x800]
    if sorted(queue_offsets) != list(range(len(queue))) or cpu.word(spec.cursor) != len(queue):
        raise ValueError("Unexpected queue write range or cursor")
    if bytes(cpu.byte(QUEUE + k) for k in range(len(queue))) != queue:
        raise ValueError("Queue payload differs from the selected descriptor")
    _drain(cpu, words)
    return Patch(cursor, order, tuple(visible), tuple(words), pattern[:3] if f.fixed and closing else pattern)


def packaged_doors(root, game, stage):
    file, stream = stream_location(game, stage)
    with ZipFile(root / game / file) as archive:
        if stream == "events/native.json":
            entities = json.loads(archive.read("entities/entities.json"))
        else:
            source = json.loads(archive.read(stream))
            if source["stageId"] != stage:
                raise ValueError("Unexpected alternate event stream")
            entities = source["entities"]
    result = {}
    for item in entities:
        if item["ClassName"] == "boss_door":
            props = item["Properties"]
            point = tuple(int(props["origin"][axis]) for axis in "xy")
            if point in result:
                raise ValueError("Duplicate packaged boss door at one position")
            result[point] = props
    return result


@dataclass
class Case:
    points: list
    references: list
    phases: dict
    cells: dict
    package: str
    properties: dict | None


def trace_door(cpu, event, entities):
    """Run all applicable call windows in order, then reset edited cells for the next placement."""
    game, key = cpu.game, event.selector
    f = FAMILIES[game][key]
    points = coordinates(event, f)
    refs = [cpu.cell(*point) for point in points]
    for i, (x, y) in enumerate(points[:6]):
        for col, row in cpu.owners[refs[i][0]]:
            if (col, row) != (x >> 8, y >> 8):
                neighbor = 256 * col + (x & 255), 256 * row + (y & 255)
                if cpu.cell(*neighbor) != refs[i]:
                    raise ValueError("Mismatched scene alias")
                points.append(neighbor)
                refs.append(refs[i])

    def sample():
        return [cpu.terrain_at(*pos) for pos in points]

    samples = {"before": sample()}
    phases = {}
    for phase, site in zip(SEQUENCE, f.calls):
        if site is None:
            continue
        result = phases[phase] = patch(cpu, event, phase)
        if result.visible != result.order:
            raise ValueError("The centered camera should admit all edited cells")
        samples[phase] = sample()
    for (_, addr), (value, _) in zip(refs[:6], samples["before"][:6]):
        cpu.put(addr, value, 2)

    entity = entities.get((event.x, event.y))
    if entity is None:
        status = "noBossDoor"
    else:
        status = "sameOriginAs07" if game == "X1" and key == 0x15 else "matched"
        if f.horizontal != (entity.get("Orientation", "VERTICAL") == "HORIZONTAL"):
            raise ValueError("Door orientation differs in the package")
        for phase, result in phases.items():
            if result.source is None:
                continue
            field = "ClosingMaps" if phase == "restore" else "OpeningMaps"
            if list(result.requested) != entity[field]:
                raise ValueError(f"{game}/{cpu.stage} event {event.index} differs in {field}")
        if key == 7 and bool(event.parameter & 0x80) != entity.get("secondDoor", False):
            raise ValueError("Type 07 final flag differs")
    return Case(points, refs, phases, samples, status, entity)


def _differences(a, b, component):
    return [i for i, (v, w) in enumerate(zip(a, b)) if v[component] != w[component]]


def _compact(cpu, event, case):
    phases, cells = case.phases, case.cells
    reveal = phases.get("repeat", phases["initial"])
    if not reveal.source:
        raise ValueError("Opening did not reach its table")
    row = dict(stage=cpu.stage, event=event.index, placement=asm.label(event.address),
               selector=f"{event.selector:02X}", parameter=f"{event.parameter:02X}",
               x=event.x, y=event.y, directory=cpu.row, package=case.package,
               opening=asm.label(reveal.source),
               closing=asm.label(phases["restore"].source) if phases["restore"].source else None,
               editedCells=sum(len(p.order) for p in phases.values()),
               dmaCommands=sum(len(p.destinations) for p in phases.values()))
    if cpu.flag:
        row["progressByte"] = f"{cpu.flag:04X}"
    if skip := [name for name, p in phases.items() if p.source is None]:
        row["skipped"] = skip
    for key, index in (("changedMap", 0), ("changedMaterial", 1)):
        diff = _differences(cells["before"][:6], cells["restore"][:6], index)
        if diff:
            row[key] = diff
    if len(case.points) > 6:
        row["aliases"] = [
            dict(cell=case.references[:6].index(ref), x=x, y=y, scene=ref[0], address=asm.label(ref[1]),
                 materials=[entries[i][1] for entries in cells.values()])
            for i, ((x, y), ref) in enumerate(zip(case.points, case.references)) if i >= 6]
    return row


def cases(game, image, root, proof, *, alternates=True):
    if sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError(f"Unexpected {game} revision")
    directory = decode_directory(image, DIRECTORIES[game])
    for stage, (_, _, events) in enumerate(directory):
        doors = [e for e in events if e.kind == 0 and e.selector in FAMILIES[game]]
        entities = packaged_doors(root, game, stage) if doors else {}
        if not doors:
            continue
        for variant in range(1 + int(alternates and stage in ALTERNATES[game])):
            cpu = DoorProbe(image, game, stage, bool(variant), proof)
            matched = set()
            for event in doors:
                case = trace_door(cpu, event, entities)
                if case.package == "matched":
                    matched.add((event.x, event.y))
                yield cpu, event, case
            if matched != set(entities):
                raise ValueError("Packaged boss door not accounted for by a placement")


def _coverage(game, proof):
    spans, seen = [], set()
    for item in proof.ranges():
        off = asm.offset(asm.address(item["address"].replace(":", "")))
        span = range(off, off + item["length"])
        if not seen.isdisjoint(span):
            raise ValueError("Door receipt ranges overlap in the file")
        seen.update(span)
        spans.append(dict(item, fileOffset=f"{off:06X}"))
    overlaps = []
    old = set()
    sources = [layouts.DEST]
    if game == "X1":
        sources.append(layouts.DEST.parent / "native-aux-maps")
    for directory in sources:
        ledger = json.loads((directory / f"{game.lower()}.json").read_text(encoding="utf-8"))
        if ledger["romSha1"] != asm.REVISIONS[game]:
            raise ValueError("Prior range report uses another revision")
        for prior in ledger["ranges"]:
            addr = asm.address(prior["address"].replace(":", ""))
            off, size = asm.offset(addr), prior["length"]
            for current in spans:
                start = int(current["fileOffset"], 16)
                left, right = max(start, off), min(start + current["length"], off + size)
                if left < right:
                    if asm.receipt(proof.image, addr, size)["sha256"] != prior["sha256"]:
                        raise ValueError("Prior range no longer matches the supplied image")
                    overlaps.append(dict(source=directory.name, kind=current["kind"], priorKind=prior["kind"],
                                         fileOffset=f"{left:06X}", length=right - left))
                    old.update(range(left, right))
    return spans, overlaps, len(seen), len(old)


def _family(ident, f):
    return dict(selector=f"{ident:02X}", mask=f"{f.mask:02X}", opening=asm.label(f.opening),
                closing=asm.label(f.closing), openBase=asm.label(f.opened), closeBase=asm.label(f.closed),
                horizontal=f.horizontal, fixedClose=f.fixed, calls=[asm.label(pc) if pc else None for pc in f.calls],
                loadSites=[asm.label(pc) for pc in f.loads])


def describe(game, image, root=layouts.LEVELS, *, observe=None):
    proof = Receipt(image)
    spec = GAMES[game]
    events = []
    for cpu, event, case in cases(game, image, root, proof):
        events.append(_compact(cpu, event, case))
        if observe:
            observe(cpu, event, case)
    ranges, overlaps, total, shared = _coverage(game, proof)
    source = spec.dma if not spec.reset_size else spec.dma - 0x7E2000 + 0x088000
    routines = dict(write=asm.label(spec.write), publish=asm.label(spec.publish), terrain=asm.label(spec.terrain),
                    tiles=[asm.label(spec.tiles + 10 * j) for j in range(4)],
                    material=asm.label(spec.write - 9), dma=asm.label(spec.dma), dmaSource=asm.label(source))
    return dict(schemaVersion=1, game=game, romSha1=asm.REVISIONS[game], routines=routines,
                families=[_family(i, f) for i, f in FAMILIES[game].items()],
                placements=sum("progressByte" not in e for e in events), scenarios=len(events),
                queueEntries=sum(e["dmaCommands"] for e in events), readBytes=dict(proof.counts),
                bytes=total, sharedBytes=shared, ranges=ranges, overlaps=overlaps, cases=events)


def render(reports):
    lines = [
        "# Door edits, collision and DMA requests", "",
        "Run `python tools/parity/native_door_maps.py --write` with the three pinned USA images, "
        "the checked-in level packages and the [layout](../native-layouts/README.md) and "
        "[auxiliary map](../native-aux-maps/README.md) receipts. Omit `--write` to verify. "
        "Run `python -m unittest discover -s tools/parity -p test_native_door_maps.py` for the boundary cases.", "",
        "## Evidence and limits", "",
        "The placement stream supplies coordinates, ID and parameter. Each placement gets a fresh "
        "view of the unmodified foreground. The fixture expands the reviewed layout in Python and "
        "installs its map and material pointers in WRAM. It executes X1 scene substitutions at "
        "`80:BC72` and X3 directory selection at `00:BE98`. Additional cases set bit 6 in one "
        "progress byte. X3 stage 14 (decimal) selects directory 16 and the secondary event stream "
        "of `11.xlevel`. Its closing lookup still uses stage 14.", "",
        "Each scenario starts at the three patch call sites when present, including X3's two "
        "bypass checks. The animation, admission test, room script, traversal, automatic scroll "
        "and other actors are outside these call windows. This tests what each call would do, "
        "without assuming that every door is reachable in one game. The three operations are "
        "ordered samples, without a frame count. Each starts with an empty queue and a synthetic "
        "camera at `(max(0,x-120), max(0,y-112))`. Every edited cell fits. The extra tests put each "
        "edge exactly on, inside and outside the camera bounds.", "",
        "| Game | ID 07 | Other doors | Cases with variants | DMA starts | Effective source bytes | Shared with prior layouts | Remaining before global union |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for game, report in reports.items():
        regular = sum(c["selector"] == "07" and "progressByte" not in c for c in report["cases"])
        lines.append(f"| [{game}]({game.lower()}.json) | {regular} | {report['placements'] - regular} | "
                     f"{report['scenarios']} | {report['queueEntries']} | {report['bytes']} | "
                     f"{report['sharedBytes']} | {report['bytes'] - report['sharedBytes']} |")
    lines += ["", "## What was read", "",
              "Each JSON range has a bus address, headerless hexadecimal file offset, byte count and "
              "digest. `readBytes` includes repeated accesses for the named field. `ranges` merges "
              "only adjacent records and counts each file byte once. `overlaps` locates intersections "
              "with the layout reports. The global ledger must still intersect these with other studies. "
              "No extra credit goes to code, scene definitions, queue storage, DMA registers or a "
              "second copy of the same record in another mirror.", "",
              "| Game | Opening IDs | Closing IDs | Published map descriptors | Masked-in material bytes |",
              "| --- | ---: | ---: | ---: | ---: |"]
    for game, report in reports.items():
        sizes = [sum(r["length"] for r in report["ranges"] if r["kind"] == k) for k in KINDS]
        lines.append(f"| {game} | " + " | ".join(map(str, sizes)) + " |")
    lines += [
        "", "The table below lists only indirectly read ID records. In the X1 interval "
        "`86:D892..DD20`, these readers establish 330 of 1,167 bytes. Unselected rows and padding "
        "remain outside this measurement. In particular, the opening selector `14` hex would "
        "index `86:DA03..DA0E`, between two observed rows. No such opening was needed.", "",
        "| Game | Operation | Inclusive bus interval | First file offset | Bytes |",
        "| --- | --- | --- | --- | ---: |",
    ]
    for game, report in reports.items():
        for span in report["ranges"]:
            if span["kind"] not in ("opening", "closing"):
                continue
            end = asm.address(span["address"].replace(":", "")) + span["length"] - 1
            lines.append(f"| {game} | {span['kind']} | `{span['address']}..{end & 65535:04X}` | "
                         f"`{span['fileOffset']}` | {span['length']} |")
    lines += [
        "", "## CPU contract", "",
        "The call sites enter and return with M8/X8, decimal mode clear, DBR `86` and "
        "D=`1628` in X1 or DBR `06` and D=`1518` in X2 and X3. The JSR widens A only. "
        "An 8-bit ID read at `+0A` selects the second tables in the sequels. Opening masks "
        "`+0B` with `7F` (X3 `3F`) and forms 12 times that index as 8× plus 4×. Closing "
        "uses 6 times the stage byte as 4× plus 2×. Shifts leave C clear in these domains. "
        "CLC precedes the addition of each base. The slot pointer at `+27` advances two bytes "
        "at a time and ends on the last word. The loads are `LDA ($27)` with M16. The "
        "intervening calls can change flags. No caller predicate is inferred from the final flags.", "",
        "| Game and ID | Open / restore | Open base / close base | Write / queue | Material reader | DMA consumer |",
        "| --- | --- | --- | --- | --- | --- |",
    ]
    for game, report in reports.items():
        r = report["routines"]
        for f in report["families"]:
            lines.append(f"| {game} `{f['selector']}` | `{f['opening']}` / `{f['closing']}` | "
                         f"`{f['openBase']}` / `{f['closeBase']}` | `{r['write']}` / `{r['publish']}` | "
                         f"`{r['terrain']}` | `{r['dma']}` |")
    lines += [
        "", "For vertical doors, `+1A` anchors X and `+08` gives Y. For X2's horizontal "
        "hatch, `+05` gives X and `+1A` anchors Y. Treat the six positions as two strips of three. "
        "The first strip spans offsets −16, 0 and +16 on its long axis. The second is 16 pixels "
        "right or down. Opening consumes six words in strip order 0,1,2,3,4,5. Closing consumes three "
        "words and uses each twice in order 0,3,1,4,2,5. X1 ID `16` restores only cells 0,1,2 from "
        "a fixed triplet at `86:DBB6`. X1 ID `15` only calls the opening helper once.", "",
        "Each map number goes to `0008`, with coordinates in `0000` and `0002`. The foreground "
        "helper indexes the 32-column grid at `7E:E800`. Its scene byte chooses a 512-byte record "
        "at `7E:2000` (X2/X3 `7E:2800`). The word offset within the scene depends on the two "
        "16-pixel cell indices. The material query uses a separate point actor at D=`1000`, "
        "with zero offsets in `+29,+2A`. It loads a word at the material base plus the map ID "
        "and discards the adjacent high byte with `AND #$00FF`. Only the low byte counts.", "",
        "The queue routine runs after the WRAM write. It checks the unrounded pixel differences "
        "against `-16 ≤ x-cameraX < 272` and `-16 ≤ y-cameraY < 240`. An excluded point still "
        "changes collision. Each admitted point reads eight descriptor bytes via four word loads "
        "and emits two 8-byte entries at `7E:F000` plus cursor `A5` (X2/X3 `A6`). Each requests "
        "four payload bytes. For the top row the VRAM word address is "
        "`5000h + 400h*((x>>8)&1) + 40h*((y>>4)&15) + 2*((x>>4)&15)`. Add `20h` for the bottom row. "
        "The consumer executes from ROM on X1. X2 and X3 execute the WRAM copies made by the "
        "bounded reset loop at `00:801A`, from `08:8408` and `08:844E` respectively. The checker "
        "matches every VMAIN, VMADD and channel-zero register write through `420B` and verifies "
        "cursor reset. The PPU, DMA completion, NMI scheduling and queue contention are unmeasured.", "",
        "## Shared scenes and special branches", "",
        "Stage and event numbers here and in the case records are decimal. Selectors, parameters, "
        "addresses and explicit hexadecimal literals use base 16. The JSON reports the six cell "
        "indices that differ between the original foreground and the end of the local restore "
        "window. Alias materials are sampled before, after initial opening, after repeat and after "
        "restoration.", "",
        "- **X1 stage 1** events 60 and 64 touch scene `14` in grid positions (28,2) and (28,1). "
        "At (7176,423), above event 60, the same WRAM word `7E:4940` changes map 337 → 595 → 337. "
        "The native material changes `3D → 0D → 3D`. The queue adds no independent request per "
        "alias. The two world Y positions wrap to the same BG1 row.",
        "- **X1 stage 10** event 75 restores different right-column map IDs while preserving "
        "all six original materials. Stage 5 ID `16` opens both strips but closes only one. "
        "Stage 9 event 42, ID `15`, shares position and pattern with ID `07` event 41.",
        "- **X2** the hatch at (7304,759) uses horizontal strips. The two rows wrap from "
        "`53CE,53D0,53D2` to `500E,5010,5012` in BG1 word addresses. Eight ID `11` placements "
        "reach separate tables when their shared writer is called. Their admission checks "
        "remain outside this test.",
        "- **X3 stage 9** event 32 has parameter `11`. The five-bit test at `01:E219` "
        "bypasses closing, so no closed row is credited for this operation. Its six materials "
        "remain `00`. Stage 10 event 43 has parameter `43`. The bit-6 branch at `01:E13D` "
        "bypasses only the initial edit. The later call at `01:E18A` opens pattern 3. "
        "Its initially passable cells become `3D` on restoration.",
        "- **X3 stage 10** events 105, 107, 122 and 124 touch scene `1B` at (22,5), (21,6) "
        "and (21,7). Three cells of each edit have two other owners. Event 105 also "
        "replaces three left-side `3B` materials with `3D` at the end of the test.", "",
        "## XSharp comparison", "",
        "[The level exporter](../../levels/native-boss-doors.md) and "
        "`MegaEDXCore/MegaEDX/BossDoorMaps.cs` supply the patterns. The 89 ID `07` doors, "
        "the X2 hatch and 25 X3 ID `11` doors match their package at each actually executed "
        "edit. The skipped X3 close does not establish a match for its exported closed values. "
        "The X1 stage 9 alias matches one shared `boss_door`. The X1 stage 5 gate and eight X2 "
        "ID `11` placements have no `boss_door` at that position. Other script handling remains "
        "possible.", "",
        "`BossDoor.Panel` uses strip order, while the native restore requests interleave strips. "
        "`BossDoor.SetPanels` calls `SetMapLocal`, and `LayoutMapChanges.WriteLocalMap` copies "
        "the selected scene on first edit. `LayoutWorldGeometry.PlaceGeometry` tracks covers per "
        "world cell. The measured native aliases above are concrete comparison targets for that "
        "design. This study exercises the native routines and reads package metadata. It does not "
        "run the managed controller or assert visible-frame parity.", "",
        "Related notes are `x1-boss-door`, `x1-pool-f336-15`, `x1-pool-f336-16`, "
        "`x2-pool-f59a-07`, `x2-service-01de92`, `x3-service-01e317` and the X2 and X3 "
        "`service-7e219d` reviews.",
    ]
    return "\n".join(lines) + "\n"


def documents(images):
    reports = {game: describe(game, images[game]) for game in GAMES}
    return {"README.md": render(reports), **{
        f"{game.lower()}.json": json.dumps(report, indent=2) + "\n" for game, report in reports.items()
    }}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true", help="Regenerate the report and source receipts")
    args = parser.parse_args()
    asm.verify(documents({g: asm.load_game(g) for g in GAMES}), DEST, args.write)
    print("Checked native door edits, terrain and DMA requests for X1, X2 and X3.")
