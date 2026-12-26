"""Trace X1 stage 01's four-column effect, terrain writes and linked children."""
import argparse
from hashlib import sha1, sha256
import json
from zipfile import ZipFile

import annotated_routines as asm
import native_map_programs as maps
import native_placements as placements
from native_probe import Probe


DEST = asm.ROOT / "docs/parity/native-x1-stage01-columns"
D = 0x1928
SLOTS = range(D, 0x1D08, 0x20)
ENTRY = 0x81F483
SCAN = 0x80D35B
CAMERA = (4444, 432)
PLAYER = (4444, 512)
SEED = 0x1234


def _require(value, reason):
    if not value:
        raise ValueError(reason)


def _word(image, at):
    return int.from_bytes(asm.read(image, at, 2), "little")


def _hex(value):
    return f"{value:04X}"


def _at(pc):
    return dict(address=asm.label(pc), fileOffset=f"{asm.offset(pc):06X}")


class Columns(Probe):
    """Observe controller, overlap and palette addresses without retaining pixel values."""

    def __init__(self, image, **registers):
        super().__init__(image, db=0x86, **registers)
        self.geometry = set()
        self.contact_reads = set()
        self.fixed = []
        self.sources = []

    def byte(self, addr):
        if self.trace:
            pc = self.trace[-1]
            if 0x86DE03 <= addr <= 0x86DE2A and (0x849C0E <= pc < 0x849D07 or 0x81F483 <= pc < 0x81F69B):
                self.geometry.add(addr)
                if (pc, self.m, self.ix) in ((0x849C4E, 8, 16), (0x849C59, 8, 16), (0x849C80, 16, 16)):
                    self.contact_reads.add(addr)
            elif pc == 0x81F5ED:
                self.fixed.append(addr)
            elif pc == 0x848FB4 and addr >> 16 == 0x85:
                self.sources.append(addr)
        return super().byte(addr)


def _columns(image):
    records = []
    for i in range(4):
        at = 0x86DE03 + 4 * i
        dx, dy, width, height = asm.read(image, at, 4)
        center = at + 16
        x, y = _word(image, center), _word(image, center + 2)
        origin = 0x86DE23 + 2 * i
        map_y = _word(image, origin)
        _require((dx, dy, width, map_y) == (0, 0, 16, y + height - 32), "Unexpected column geometry")
        records.append(dict(index=i, contact=_at(at), center=_at(center), mapWord=_at(origin),
                            x=x, y=y, halfWidth=width, halfHeight=height, mapY=map_y))
    return records


def active_dispatch(image, *, parent=D, player=PLAYER, camera=CAMERA, hp=1, previous=None, speed=0xFE20,
                    descriptor=0xA552, occupied=(), adjacent=0, timer=1, quota=8, seed=SEED, phase_time=255, displacement=0):
    """One active call with a chosen integer displacement, skipping earlier phases."""
    _require(parent in SLOTS and all(s in SLOTS and s != parent for s in occupied), "Invalid slot address")
    cpu = Columns(image, d=parent)
    initial = {0: 1, 1: 1, 2: 4, 3: timer, 10: 0x16, 11: phase_time, 12: quota,
               15: 0xA0, 19: 6, 0x16: 30}
    for off, value in initial.items():
        cpu.put(parent + off, value)
    cpu.put(parent + 20, 0x8148, 2)
    cpu.put(parent + 8, displacement, 2)
    x, y = player
    for at, value in ((0x0BAD, x), (0x0BB0, y), (0x0BCA, x if previous is None else previous),
                      (0x0BC8, descriptor), (0x1E4D, camera[0]), (0x1E50, camera[1]),
                      (0x0BA6, seed), (0x0BC4, speed), (parent + 32, adjacent)):
        cpu.put(at, value, 2)
    cpu.put(0x0BCF, hp)
    cpu.put(0x1F7A, 1)
    cpu.put(0x0B9C, 1)
    for at in occupied:
        cpu.put(at, 1)
    before = cpu.word(parent + 32)
    cpu.run(ENTRY, limit=20000)
    _require(cpu.word(parent + 32) == before, "Controller failed to restore the borrowed word")
    return cpu


def _adjacent(cpu):
    pair = [b for a, b in cpu.writes if (a & 65535) in (cpu.d + 32, cpu.d + 33)]
    return [_hex(pair[i] | pair[i + 1] << 8) for i in range(0, len(pair), 2)]


def _pressure(image):
    rows = []
    for name, parent, occupied, adjacent in (
            ("empty", D, (), 0), ("nextOnly", D, tuple(SLOTS[2:]), 0),
            ("occupiedNext", D, (), 0x12AB), ("lastParent", SLOTS[-1], (), 0x5501)):
        cpu = active_dispatch(image, parent=parent, occupied=occupied, adjacent=adjacent)
        created = [s for s in SLOTS if cpu.word(s + 10) == 0x801B]
        expected = {"empty": [0x1968], "occupiedNext": [0x1968],
                    "nextOnly": [], "lastParent": [D]}[name]
        _require(created == expected and cpu.byte(parent + 3) == 15 and cpu.byte(parent + 12) == 8 - len(created),
                 "Unanticipated child allocation or retry")
        entry = dict(case=name, parent=_hex(parent), adjacentWrites=_adjacent(cpu),
                     remaining=cpu.byte(parent + 12), retry=cpu.byte(parent + 3), seed=_hex(cpu.word(0x0BA6)))
        if created:
            slot, = created
            _require(cpu.word(slot + 12) == parent, "Unlinked child")
            entry.update(slot=_hex(slot), x=cpu.word(slot + 5), y=cpu.word(slot + 8))
        rows.append(entry)
    return rows


def _hp80(image):
    cpu = active_dispatch(image, hp=0x80)
    addresses = [0x85D8E0 + i + j for i in reversed(range(0, 32, 2)) for j in (0, 1)]
    writes = [(a, b) for a, b in cpu.writes if 0x3A0 <= a & 65535 < 0x3C0]
    expected = [(0x8603A0 + a - 0x85D8E0, asm.read(image, a, 1)[0]) for a in addresses]
    _require(cpu.fixed == addresses and writes == expected and cpu.word(0xA1) == 1
             and cpu.byte(D + 11) == 255 and cpu.byte(D + 19) == 6 and not cpu.geometry,
             "HP $80 did not follow the fixed transfer path")
    return dict(reader=_at(0x81F5ED), source=_at(0x85D8E0), words=len(writes) // 2, increment=cpu.byte(0xA1))


def _samples(image, columns, descriptor):
    """Test both sides of every closed edge and the four-pixel no-move band."""
    ox, oy, w, h = asm.read(image, 0x860000 | descriptor, 4)
    _require(ox == 0, "Unexpected player X offset")
    oy = oy - 256 if oy >= 128 else oy
    results = []
    read = set()
    for row in columns:
        x, y = row["x"], row["y"] - oy
        horizontal, vertical = w + row["halfWidth"], h + row["halfHeight"]
        left, right, top, bottom = x - horizontal, x + horizontal, y - vertical, y + vertical
        points = [(i, y) for i in (left - 1, left, right, right + 1)]
        points.extend((x, i) for i in (top - 1, top, top + 3, top + 4, bottom - 4, bottom - 3, bottom, bottom + 1))
        for px, py in points:
            cpu = active_dispatch(image, player=(px, py), descriptor=descriptor, previous=px - 3)
            hit = left <= px <= right and top <= py <= bottom
            move = hit and top + 4 <= py <= bottom - 4
            _require((cpu.byte(0xBE4), cpu.byte(0xBD7), cpu.word(0x0BC4), cpu.word(0x0BAD), cpu.word(0x0BB0)) ==
                     (int(hit), 8 if hit else 0, 0 if hit else 0xFE20, px - 2 * hit, py - move),
                     "Contact edge, motion or speed mismatch")
            _require(cpu.trace.count(0x849C0E) == (4 - row["index"] if hit else 4),
                     "Wrong descending contact order")
            read.update(cpu.geometry)
        results.append(dict(column=row["index"], x=[left, right], y=[top, bottom],
                            liftY=[top + 4, bottom - 4], probes=len(points)))
    return results, read


def _setup(image):
    row = placements.decode_directory(image, placements.DIRECTORIES["X1"])[1][2][35]
    _require((row.address, row.kind, row.selector, row.parameter, row.x, row.y) ==
             (0x8586BD, 1, 0x16, 0, 4544, 656), "Unexpected column event")
    cpu = Columns(image, ix=16)
    cpu.put(0x1F7A, 1)
    cpu.run(0x80BAD7, limit=300000)
    _require((cpu.db, cpu.m, cpu.ix, cpu.d, cpu.s) == (0x86, 8, 16, 0, 0x1FF),
             "Map setup changed the entry context")
    cpu.db, cpu.x = row.address >> 16, D
    cpu.put(0x14, 0xFA02 + 5 * row.index, 2)
    cpu.put(0x18, row.address & 65535, 2)
    cpu.run(0x80DD6E, stop=(0x80DDAA,))
    _require((cpu.word(D), cpu.word(D + 5), cpu.word(D + 8), cpu.word(D + 10),
              cpu.word(D + 12), cpu.byte(0x7EFAB1)) == (1, 4544, 656, 0x16, 0xFAB1, 1),
             "Placement copy or marker changed")
    cpu.db = 0x86
    cpu.put(0x0BCF, 1)
    for at, value in ((0x0BAD, PLAYER[0]), (0x0BB0, PLAYER[1]), (0x0BCA, PLAYER[0]),
                      (0x0BC8, 0xA552), (0x1E4D, CAMERA[0]), (0x1E50, CAMERA[1]), (0x0BA6, SEED)):
        cpu.put(at, value, 2)
    return cpu


def _map_visit(cpu, columns, age):
    """Project map calls with the measured origins and compare the entire visible queue."""
    image = cpu.image
    _, _, targets = maps.directory(image, "X1")[1][1]
    idx, grid = maps.fixture(image, "X1", 1, 1)
    if age == 240:
        calls = [(11, (r["x"], r["mapY"])) for r in reversed(columns)]
        origins = bytes(v for a, v in cpu.writes if 0x86002C <= a <= 0x86002F)
        _require(origins == b"".join(k.to_bytes(2, "little") for _, point in calls for k in point),
                 "Changed relative map origins at age 240")
    else:
        first = 16 if age == 300 else 12
        calls = [(s, (0, 0)) for s in range(first, first + 4)]
    expected, queue, alternative = [], bytearray(), []
    for selector, origin in calls:
        layer, _, segments = maps.program(image, targets[selector])
        _require(layer == 1, "Unexpected program layer")
        expected += maps.project(image, "X1", 1, segments, grid, origin)
        if age == 240:
            wrong = (origin[0], origin[1] + 32)
            alternative += maps.project(image, "X1", 1, segments, grid, wrong)
        data, _ = maps.predicted_queue(image, 1, segments, idx[3], origin, CAMERA)
        queue.extend(data)
    observed = [(a, v) for a, v in cpu.writes if 0x7E2000 <= a < 0x7EE800]
    _require(observed == expected and cpu.word(0xA5) == len(queue)
             and bytes(cpu.byte(0x7EF000 + i) for i in range(len(queue))) == queue,
             "Program geometry, clipping or queue differs from the measured map writes")
    result = dict(age=age, selectors=[f"{k:02X}" for k, _ in calls], mapWords=len(observed) // 2,
                  queueBytes=len(queue))
    if age == 240:
        _require(len(expected) == len(alternative) == 16 and
                 all(b - a == 64 for (a, _), (b, _) in zip(expected, alternative, strict=True)),
                 "The old center plus half-height interpretation no longer differs by two rows")
        result.update(firstBytes=[asm.label(a) for a, _ in expected[::4]],
                      unadjustedFirstBytes=[asm.label(a) for a, _ in alternative[::4]])
    result["dmaStarts"] = 0
    if queue:
        cpu.d = 0
        maps.drain(cpu, "X1", bytes(queue))
        result["dmaStarts"] = sum((a & 65535) == 0x420B for a, _ in cpu.writes)
    return result


def _palette(cpu, age, before):
    sources = cpu.sources
    starts = sources[::32]
    expected = [start + j for start in starts for j in range(32)]
    writes = [(a, v) for a, v in cpu.writes if 0x8503A0 <= a <= 0x8503BF]
    actual = [(0x8503A0 + j % 32, asm.read(cpu.image, addr, 1)[0]) for j, addr in enumerate(expected)]
    _require(sources == expected and actual == writes and cpu.byte(0xA1) == (before + len(starts)) & 255,
             f"Unexpected publication at {age}")
    return [asm.label(address) for address in starts]


def _record_children(cpu, age, active, children):
    occupied = {s for s in SLOTS[1:] if cpu.byte(s)}
    for s in sorted(occupied - active):
        _require(s not in children and cpu.word(s) == 0x0201 and cpu.word(s + 10) == 0x801B
                 and cpu.word(s + 12) == D and cpu.word(s + 26) == 0x42D and cpu.word(s + 28) == 0x100
                 and cpu.trace.index(0x81F64A) < cpu.trace.index(0x82F196), "Delayed or different child")
        children[s] = dict(slot=_hex(s), born=age, x=cpu.word(s + 5), y=cpu.word(s + 8),
                           seed=_hex(cpu.word(0x0BA6)))
    for s in sorted(occupied):
        child = children[s]
        if cpu.byte(s + 1) == 4:
            _require("retire" not in child, "Repeated state 4")
            child.update(retire=age, retireY=cpu.word(s + 8))
        if age == 555:
            _require(cpu.byte(s + 31) == 8,
                     "Linked child missed the parent's reset")
            child.update(tailTimer=cpu.byte(s + 16), tailRate=_hex(cpu.word(s + 26)))
    for s in sorted(active - occupied):
        _require(children[s].get("retire") == age - 1, "Retirement timing changed")
        children[s]["free"] = age
    return occupied


def trace(image, columns=None):
    """Exercise the native scan, then drain each generated transfer queue."""
    columns = _columns(image) if columns is None else columns
    cpu = _setup(image)
    samples, children, active, terrain, commands = [], {}, set(), [], []
    totals = dict(scans=0, contacts=0, ticks=0, publications=0, setups=0)
    for age in range(559):
        cpu.put(0x0B9C, age)
        cpu.sources.clear()
        before = cpu.byte(0xA1)
        cpu.run(SCAN, limit=50000)
        _require((cpu.pc, cpu.m, cpu.ix, cpu.d, cpu.db, cpu.s) == (0x80D37F, 8, 8, SLOTS[-1], 0x86, 0x1FF),
                 "Unbalanced ordinary pool scan")
        _require(cpu.byte(0x7EFAB1) == 1 and cpu.byte(D) == 1 and cpu.trace.count(ENTRY) == 1,
                 "Controller or placement marker lost")
        palette = _palette(cpu, age, before)
        active = _record_children(cpu, age, active, children)
        ticks, contacts = cpu.trace.count(0x848F52), cpu.trace.count(0x849C0E)
        _require((ticks, contacts) == (int(age > 0) + int(301 <= age <= 555), 4 * int(301 <= age < 555)),
                 "Palette or contact schedule changed")
        _require(cpu.trace.count(0x82F204) == (len(active) if 555 <= age <= 557 else 0),
                 "Backlink threshold changed")
        totals["scans"] += int(contacts > 0)
        totals["contacts"] += contacts
        totals["ticks"] += ticks
        totals["publications"] += len(palette)
        totals["setups"] += cpu.trace.count(0x848F7D)
        if 0x81F54C in cpu.trace:
            commands.append(age)
        if age in (0, 1, 6, 239, 240, 299, 300, 301, 302, 303, 406, 554, 555, 556, 557, 558):
            samples.append(dict(age=age, phase=cpu.byte(D + 2), time=cpu.byte(D + 11), clock=cpu.byte(D + 19),
                                cursor=_hex(cpu.word(D + 20)), writes=palette, increments=cpu.byte(0xA1),
                                ticks=ticks, contacts=contacts, live=len(active),
                                resets=cpu.trace.count(0x82F204)))
        if age in (240, 300, 555):
            terrain.append(_map_visit(cpu, columns, age))
    _require(cpu.geometry == set(range(0x86DE03, 0x86DE2B)), "Missing geometry reads")
    _require(cpu.contact_reads == set(range(0x86DE03, 0x86DE13)), "Incomplete descriptor reads")
    return dict(visits=559, totals=totals, samples=samples, children=list(children.values()), mapVisits=terrain,
                periodicCommands=commands, geometryBytes=len(cpu.geometry))


def _package(image):
    row = placements.decode_directory(image, placements.DIRECTORIES["X1"])[1][2][35]
    with ZipFile(placements.LEVELS / "X1" / "01.xlevel") as archive:
        event = json.loads(archive.read("events/native.json"))[35]
        _require(event == row.exported(), "Package event differs from the ROM")
        matches = []
        for entity in json.loads(archive.read("entities/entities.json")):
            origin = entity["Properties"].get("origin")
            if isinstance(origin, dict) and (str(origin.get("x")), str(origin.get("y"))) == (str(row.x), str(row.y)):
                matches.append(entity["ClassName"])
        programs = [n for n in ("animations/palette-00.json", "animations/palette-01.json")
                    if n in archive.namelist()]
    return dict(event=event, source=_at(row.address), entitiesAtOrigin=matches, cycleFiles=programs)


def describe(image):
    columns = _columns(image)
    standing, first = _samples(image, columns, 0xA552)
    dash, second = _samples(image, columns, 0xBB38)
    _require(first == second == set(range(0x86DE03, 0x86DE23)), "Missing contact rows")
    receipt = dict(kind="contact", evidence="event", **_at(0x86DE03), length=16,
                   sha256=sha256(asm.read(image, 0x86DE03, 16)).hexdigest())
    return dict(game="X1", romSha1=sha1(image).hexdigest(), entry=_at(ENTRY), scan=_at(SCAN),
                stage=1, package=_package(image), camera=list(CAMERA), player=list(PLAYER),
                seed=_hex(SEED), slot=_hex(D), marker="7E:FAB1", columns=columns,
                activeSamples=dict(standing=standing, dash=dash), pressure=_pressure(image),
                hp80=_hp80(image), replay=trace(image, columns), ranges=[receipt])


def render(report):
    replay = report["replay"]
    totals = replay["totals"]
    samples = {s["age"]: s for s in replay["samples"]}
    first, start, end = replay["mapVisits"]
    lines = [
        "# X1 stage 01 four-column cycle", "",
        "The four map origins sit **32 pixels above the lower edges** of the undisplaced contact regions. "
        "At age 240 the controller writes eight map words, even though none of those writes needs an "
        "immediate screen transfer in the fixed-camera replay. Using the contact edges as the origins "
        "moves every destination two map rows later.", "",
        "[Measured states, package checks and address receipts](x1.json) · "
        "[Controller and pool dispatch](../native-code/x1/x1-pool-f3cf-16.md) · "
        "[Linked child](../native-code/x1/x1-pool-f3cf-1b.md) · "
        "[Map consumer](../native-code/x1/x1-service-848000.md)", "",
        "## Map origin regression", "",
        "The loop reads center X from $86:DE13 in four-byte steps and map Y from $86:DE23 in two-byte "
        "steps. It uses indices 3, 2, 1, 0. At $81:F505 the JSL to $84:8011 retains $002C and $002E. "
        "The table compares the first WRAM destination per $0B request with the alternative that uses "
        "center Y plus half-height. The actual reads and full ordered writes agree only with the map Y "
        "column below.", "",
        "| Index | Center | Half-height | Map Y | First byte written | Using lower edge |",
        "| ---: | --- | ---: | ---: | --- | --- |",
    ]
    for row, actual, other in zip(reversed(report["columns"]), first["firstBytes"], first["unadjustedFirstBytes"],
                                   strict=True):
        lines.append(f"| {row['index']} | ({row['x']}, {row['y']}) | {row['halfHeight']} | {row['mapY']} | "
                     f"`{actual}` | `{other}` |")
    lines.extend([
        "", "The later $84:8000 calls clear the offsets. The test uses the "
        "[stage map projection and queue model](../native-map-programs/README.md) for every command "
        "and compares the result with the writes from the original CPU. The separate $80:BA09 consumer "
        "checks the source, length, mode and VRAM address at each $420B request. It leaves the PPU and "
        "transfer timing unmodeled.", "",
        "| Age | Selectors in order | Map words | Inline queue bytes | DMA starts |",
        "| ---: | --- | ---: | ---: | ---: |",
    ])
    for record in (first, start, end):
        lines.append(f"| {record['age']} | {' '.join(record['selectors'])} | {record['mapWords']} | "
                     f"{record['queueBytes']} | {record['dmaStarts']} |")
    lines.extend([
        "", "## Reproduction", "",
        f"Use the X1 USA image with SHA-1 `{report['romSha1']}`. Load stage 01 through $80:BAD7. "
        "The fixture supplies an empty pool and copies event 35 from $85:86BD (file $0286BD) at $80:DD6E "
        "with M8/X16, DBR $85, D zero and X=$1928. That writes the activation marker $7E:FAB1. "
        "At age 240 the quota replaces the low byte of the slot's +$0C marker pointer. The marker in WRAM "
        "stays set throughout.", "",
        "Set DBR $86, camera (4444,432), player and previous X at 4444, player Y at 512, descriptor $A552, "
        "HP 1, seed $1234 and counter $0B9C to the low byte of the age. Issue 559 ordinary pool scans "
        "at $80:D35B. The scan sets M8/X8 before each occupied slot, calls $81:F483 (file $00F483) for "
        "ID $16 and returns at $80:D37F with D=$1CE8. Age zero includes initialization. This isolated "
        "schedule leaves out player movement, other object families, NMI and scheduler skips.", "",
        "## Delay, palette and contact order", "",
        "Outside X in [4444,6144) or Y in [0,848), the initialized controller returns at $81:F49D with "
        "M16/X8. Inside the window HP zero freezes the clock. Exact HP $80 executes a descending copy "
        "of 16 words from $85:D8E0 into $03A0, increments $A1 and returns at $81:F4C1 with M8/X8. "
        "HP $81 follows the ordinary route. On an admitted visit $81:F4CC ticks the palette before phase "
        "work. Phase 4 also calls $81:F550 before testing expiry.", "",
        "| Age | Phase after | Remaining | Ticks | Clock | Cursor | Sources written to $03A0 in order |",
        "| ---: | ---: | ---: | ---: | ---: | --- | --- |",
    ])
    for age in (0, 239, 240, 299, 300, 301, 302, 303, 554, 555, 556):
        r = samples[age]
        lines.append(f"| {age} | {r['phase']} | {r['time']} | {r['ticks']} | {r['clock']} | "
                     f"{r['cursor']} | {', '.join(r['writes']) or 'none'} |")
    lines.extend([
        "", f"The replay includes {totals['ticks']} ticks and {totals['publications']} publications. "
        "At ages 240 and 300 the outgoing program writes once before the incoming initialization "
        "overwrites it. The test compares all 32 bytes per publication in memory. The $81:F54C "
        "control call runs at ages 304 through 544 in steps of 16. At age 555 expiry clears only the "
        "low byte at $0BC4. A separate test supplies $FE20 and obtains $FE00.", "",
        f"With the player outside all four columns, {totals['scans']} active visits issue "
        f"{totals['contacts']} contact checks. $84:9C4E and $84:9C59 read byte extents, while "
        "$84:9C80 reads the offset word with M16/X16. The 16-byte contact table at $86:DE03 is "
        "accounted for separately from the 24 bytes of indexed centers and origins in the controller note.", "",
        "The isolated active fixtures cover 96 edge cases at zero displacement. With $86:A552, "
        "column zero accepts player X 4570 through 4614 and Y 435 through 735 inclusive. Changing "
        "to $86:BB38 lowers the maximum Y to 723. A four-pixel strip at each vertical edge marks "
        "contact without lifting. A deeper overlap decrements Y by one. The first hit sets $0BE4 "
        "and $0BD7 to 1 and 8, clears negative stored vertical speed, preserves positive speed and "
        "halves the wrapped 16-bit sum of X and $0BCA. Displacement moves both the collision center "
        "and the child origin. It leaves the table of map origins unchanged.", "",
        "## Allocation and child lifetime", "",
        "For each candidate the parent offers the child before checking contact. Only a nonempty "
        "quota and relative center inside X [−64,320), Y [−64,288) consume the delay. With camera "
        "(4992,432) two columns qualify. An initial delay of 1 spawns at (5282,573) and ends at 14. "
        "A delay of 2 spawns at (5058,589) and ends at 15. Hitting the first eligible column prevents "
        "the second offer. Contact is still possible outside the camera gate.", "",
        "The controller saves the word at +$20, briefly writes descriptors there and restores it at "
        "$81:F5E0. For a parent in $1928 this transiently occupies $1948. When all later records are "
        "busy, that sole vacancy cannot satisfy the request. Failure reloads 15, keeps quota 8 and "
        "leaves the seed at $1234. An empty pool yields $1968. At the last parent slot $1CE8 the "
        "borrowed word falls at $1D08 and is also restored.", "",
        "A successful request writes local ID $1B, parameter $80 and backlink $1928. Later slots "
        "run before the same scan returns. The positions below include that first movement, with "
        "stored rates $042D and $0100. Retiring children enter state 4 at Y 431 and free on the next "
        "scan. The survivors see parent +$0B equal to $F0, $EF and $EE on ages 555 to 557. All three "
        "execute $82:F204 on these visits. At $ED the reset path stops.", "",
        "| Born | Slot | X | Y | State 4 | Free | X rate after age 555 |",
        "| ---: | --- | ---: | ---: | ---: | ---: | --- |",
    ])
    for child in replay["children"]:
        lines.append(f"| {child['born']} | {child['slot']} | {child['x']} | {child['y']} | "
                     f"{child.get('retire', '—')} | {child.get('free', '—')} | {child.get('tailRate', '—')} |")
    lines.extend([
        "", "## XSharp and other titles", "",
        "X1/01.xlevel retains the original event in events/native.json. The package check found no "
        "entity at (4544,656) and neither palette-00 nor palette-01. "
        "[MMXCoreLoader](../../../ROMExporter/MegaEDX/MMXCoreLoader.cs) handles different type 1 "
        "placements. [LevelWriter](../../../ROMExporter/LevelWriter.Animations.cs) selects the common "
        "palette branch on $33. The $16 HoverPlatform route in "
        "[BaseEngine](../../../XSharp/Engine/BaseEngine.cs) belongs to type 3. These checks found "
        "no implementation using the old map formula. A port can use these tests to distinguish "
        "map origins, contact centers and displacement, then verify the borrowed header against "
        "[FindFreeX1SmallEffectSlot](../../../XSharp/Engine/X1SmallEffectSlots.cs). A managed runtime "
        "comparison and live frame capture remain open.", "",
        "The same local number identifies [Pararoid S-38 effects in X2](../native-code/x2/x2-pool-f653-16.md) "
        "and [Vile lift projectiles in X3](../native-code/x3/x3-pool-f8d8-16.md). The timing and "
        "coordinates above apply to the X1 event only.", "",
        "Run `python -B tools/parity/native_x1_stage01_columns.py` to check this report. Add `--write` "
        "to regenerate. Run `python -B tools/parity/test_native_x1_stage01_columns.py` for the "
        "boundary regressions.", "",
    ])
    return "\n".join(lines)


def documents(image):
    report = describe(image)
    return {"README.md": render(report), "x1.json": json.dumps(report, indent=2) + "\n"}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true", help="Regenerate the report")
    args = parser.parse_args()
    asm.verify(documents(asm.load_game("X1")), DEST, args.write)
    print("Verified stage 01 map writes, palette order, contact gates and child timing.")
