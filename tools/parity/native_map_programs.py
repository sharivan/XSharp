"""Inventory the SNES map writers and compare every directory entry with 65C816 writes."""
import argparse
from collections import Counter
from dataclasses import dataclass
from hashlib import sha1, sha256
import json
from struct import pack, unpack

import annotated_routines as asm
import native_layouts as layouts
from native_object_programs import intervals, snes, word
from native_probe import C, I, N, Probe


DEST = asm.ROOT / "docs/parity/native-map-programs"


@dataclass(frozen=True)
class Profile:
    start: int
    directory: int
    width: int
    stage: int
    camera: int
    layer: int
    set_maps: int
    resolve: int
    clip: int


PROFILES = {
    "X1": Profile(0x848000, 0x84B8A2, 1, 0x1F7A, 0x1E4D, 0x1FA1, 0x0B95, 0x84916A, 0x848107),
    "X2": Profile(0x2AA800, 0x04DE24, 2, 0x1FAD, 0x1E5D, 0x1FDE, 0x09C5, 0x08CC28, 0x2AA909),
    "X3": Profile(0x02C400, 0x05E739, 2, 0x1FAE, 0x1E5D, 0x1FE2, 0x09C5, 0x04BF1B, 0x02C509),
}


def directory(image, game):
    """Bound the packed pointer lists using stage displacements and the earliest script."""
    p, stages = PROFILES[game], layouts.GAMES[game].stages
    base, width = p.directory, p.width
    bank = base & 0xFF0000
    header = width * stages
    starts = [int.from_bytes(asm.read(image, base + i * width, width), "little")
              for i in range(stages)]
    if min(starts) != header or any((s - header) % 2 for s in starts):
        raise ValueError("Displacements must select aligned entries after the stage table")
    # At least the first pointer in each non-empty list must fit. X3 has a
    # shared displacement for stages 0B and 0C, and a gap before the first script.
    first = min(bank | word(image, base + s) for s in starts)
    extent = first - base
    extent -= (extent - header) % 2
    if extent <= max(starts) or (width == 1 and extent > 256):
        raise ValueError("Lists overlap the first program or exceed the index width")
    edges = sorted(set(starts) | {extent})
    stops = dict(zip(edges, edges[1:]))
    tables = []
    for stage, start in enumerate(starts):
        targets = []
        for entry in range(base + start, base + stops[start], 2):
            addr = bank | word(image, entry)
            if addr < first or len(targets) >= 128:
                raise ValueError(f"Invalid program entry at {asm.label(entry)}")
            targets.append(addr)
        tables.append((stage, base + start, targets))
    return base + extent, tables


def program(image, start):
    """Read control fields only. Map words can be shared or appear before the script."""
    layer = asm.read(image, start, 1)[0]
    if layer not in (1, 2):
        raise ValueError(f"Review new layer selector at {asm.label(start)}")
    ptr, segments = start + 1, []
    for _ in range(256):
        flags = asm.read(image, ptr, 1)[0]
        if not flags & 127:
            break
        count = (flags & 127) >> 1
        if not count:
            raise ValueError("A zero counter would wrap before the next record")
        dx, dy, relative = unpack("<3H", asm.read(image, ptr + 1, 6))
        words = (start & 0xFF0000) | ((start + relative) & 0xFFFF)
        asm.read(image, words, 2 * count)
        segments.append((ptr, flags, dx, dy, words, count))
        ptr += 7
    else:
        raise ValueError("Map program exceeds the bounded review")
    if ptr >> 16 != start >> 16:
        raise ValueError("Map program crosses a bank")
    return layer, ptr, segments


def decode(image, game):
    p = PROFILES[game]
    end, stages = directory(image, game)
    refs = Counter(addr for _, _, targets in stages for addr in targets)
    control = set(range(p.directory, end))
    data = Counter()
    rows = {}
    occupied = [(p.directory, end - p.directory)]
    for start in sorted(refs):
        layer, last, segments = program(image, start)
        block = range(start, last + 1)
        if not control.isdisjoint(block):
            raise ValueError(f"Overlapping map programs at {asm.label(start)}")
        control.update(block)
        occupied.append((start, len(block)))
        rows[start] = (layer, last, segments)
        for _, _, _, _, words, count in segments:
            occupied.append((words, 2 * count))
            data.update(range(words, words + 2 * count))
    if not control.isdisjoint(data):
        raise ValueError("Map word also claimed as control data")
    spans = intervals(image, occupied)
    if len(control) + len(data) != sum(r["length"] for r in spans):
        raise ValueError("Map program coverage mismatch")
    return stages, rows, spans, data



def fixture(image, game, stage, layer):
    idx = layouts.pointer_rows(image, layouts.GAMES[game])[stage]
    layout = layouts.decode(image, idx[0 if layer == 1 else 5])
    grid = bytearray(32 * 32)
    for i, value in enumerate(layout.grid):
        y, x = divmod(i, layout.width)
        grid[32 * y + x] = value
    return idx, grid


def project(image, game, layer, segments, grid, origin):
    base = layouts.GAMES[game].map_base if layer == 1 else 0x7EA600
    limit = 0x7EA600 if layer == 1 else 0x7EE800
    writes = []
    for _, flags, dx, dy, words, count in segments:
        for i in range(count):
            x = (origin[0] + dx + (0 if flags & 1 else 16 * i)) & 0xFFFF
            y = (origin[1] + dy + (16 * i if flags & 1 else 0)) & 0xFFFF
            page = grid[((y >> 8) & 31) * 32 + ((x >> 8) & 31)]
            cell = ((y >> 4) & 15) * 16 + ((x >> 4) & 15)
            target = base + page * 512 + cell * 2
            if target + 2 > limit:
                raise ValueError("Map write outside layer")
            for j, value in enumerate(asm.read(image, words + 2 * i, 2)):
                writes.append((target + j, value))
    return writes


def exercise(image, game, stage, selector, addr, record, context, relative):
    """Call the complete map worker out of camera range, including the page resolver."""
    p = PROFILES[game]
    layer, last, segments = record
    idx, grid = context
    # Set an unrelated nonzero direct page, high accumulator and saved flags.
    # The origin form retains both seeded words. The full entry clears them.
    m, x = (8, 16) if relative else (16, 8)
    cpu = Probe(image, db=0x86, d=0x0D28, m=m, ix=x, a=0xA500 | selector, p=C | N | I)
    saved = cpu.s, cpu.db, cpu.d, cpu.p
    origin = 0x0137, 0x00F9
    cpu.put(0x2C, origin[0], 2)
    cpu.put(0x2E, origin[1], 2)
    if not relative:
        origin = 0, 0
    cpu.put(p.stage, stage)
    for off in (0, 3, 64, 67):
        cpu.put(p.camera + off, 0x4000, 2)
    for off, k in ((0, 3), (3, 8)):
        cpu.put(p.set_maps + off, idx[k], 3)
    for i, value in enumerate(grid):
        if value:
            cpu.put((0x7EE800 if layer == 1 else 0x7EEC00) + i, value)
    expected = project(image, game, layer, segments, grid, origin)
    cpu.run(p.start + (17 if relative else 0), limit=100000)
    writes = [(a, v) for a, v in cpu.writes if 0x7E2000 <= a < 0x7EE800]
    result = (cpu.s, cpu.db, cpu.d, cpu.p)
    if (result != saved or (cpu.word(0x2C), cpu.word(0x2E)) != origin
            or cpu.word(0x20) != addr & 0xFFFF or cpu.word(p.layer) != (0x5000 if layer == 1 else 0x5800)
            or cpu.word(p.layer + 12) != idx[3 if layer == 1 else 8] & 0xFFFF
            or cpu.trace.count(p.resolve + (0 if layer == 1 else (-12 if game == "X1" else 4))) != len(expected) // 2
            or cpu.trace.count(p.clip) != len(expected) // 2 or cpu.word(p.layer + 2)
            or writes != expected):
        raise ValueError(f"Map write or return mismatch at {game} {stage:02X}/{selector:02X}, "
                         f"relative={relative}, {len(writes)} vs {len(expected)} bytes")
    return writes


def validate_entries(image, game, stages, rows):
    profiles = {}
    digest = sha256()
    n = 0
    for stage, base, targets in stages:
        for selector, addr in enumerate(targets):
            key = stage, rows[addr][0]
            if key not in profiles:
                profiles[key] = fixture(image, game, *key)
            for relative in (False, True):
                writes = exercise(image, game, stage, selector, addr, rows[addr], profiles[key], relative)
                digest.update(pack("<BB?H", stage, selector, relative, len(writes)))
                for dest, value in writes:
                    digest.update(pack("<IB", dest, value))
                n += len(writes) // 2
    return dict(entries=sum(len(row) for stage, base, row in stages), wordWrites=n, sha256=digest.hexdigest())



# Queue offsets are in bytes. The terminal instructions are RTS even when
# the entry point is a relocated worker in WRAM.
DRAIN = {
    "X1": (0xA5, 0x80BA09, 0x80BA68),
    "X2": (0xA6, 0x7E2408, 0x7E2467),
    "X3": (0xA6, 0x7E244E, 0x7E24AD),
}


def accepted(x, y, camera):
    """BEQ precedes BCS. Exactly 304 bypasses the Y test entirely."""
    h = ((x & 0xFFF0) - camera[0] + 32) & 0xFFFF
    v = ((y & 0xFFF0) - camera[1] + 16) & 0xFFFF
    return h == 304 or (h < 304 and v <= 240)


def predicted_queue(image, layer, segments, definitions, origin, camera):
    """Return the inline queue including payload, for local comparison only."""
    result = bytearray()
    pairs = []
    for _, flags, dx, dy, words, count in segments:
        vertical = bool(flags & 1)
        stride = 1 if vertical else 32
        x0, y0 = (dx + origin[0]) & 0xFFFF, (dy + origin[1]) & 0xFFFF
        selected = []
        for i in range(count):
            x = (x0 + (0 if vertical else 16 * i)) & 0xFFFF
            y = (y0 + (16 * i if vertical else 0)) & 0xFFFF
            if accepted(x, y, camera):
                selected.append((i, x, y))
        if not selected:
            continue
        # The writer retains the first accepted source and a count, not a
        # separate source for every cell. A boundary can split the run once.
        i, x, y = selected[0]
        base = 0x5000 if layer == 1 else 0x5800
        page = (x >> 8) & 1
        dest = base + 1024 * page + (y & 240) * 4 + (x & 240) // 8
        head = min(16 - (((y if vertical else x) >> 4) & 15), len(selected))
        chunks = [(dest, i, head)]
        if head < len(selected):
            wrapped = dest & 0xFC1F if vertical else base + 1024 * (1 - page) + (y & 240) * 4
            chunks.insert(0, (wrapped, i + head, len(selected) - head))
        for addr, index, cells in chunks:
            pairs.append((flags & 129, addr, cells))
            lines = (bytearray(), bytearray())
            for j in range(index, index + cells):
                map_id = word(image, words + 2 * j)
                source = (definitions & 0xFF0000) | ((definitions + 8 * map_id) & 0xFFFF)
                data = asm.read(image, source, 8)
                if vertical:
                    lines[0].extend(data[:2] + data[4:6])
                    lines[1].extend(data[2:4] + data[6:8])
                else:
                    lines[0].extend(data[:4])
                    lines[1].extend(data[4:])
            for line, payload in enumerate(lines):
                result.extend(pack("<BHB", flags & 129, addr + stride * line, len(payload)))
                result.extend(payload)
    return result, pairs



def consumer(image, game):
    cpu = Probe(image, db=0x80 if game == "X1" else 0)
    if game != "X1":
        cpu.run(0x008016, stop=(0x008047,), limit=6000)
        _, begin, end = DRAIN[game]
        if cpu.db != 6 or bytes(cpu.byte(a) for a in range(begin, end + 1)) != asm.read(
                image, begin - 0x7E2000 + 0x088000, end - begin + 1):
            raise ValueError("Reset did not install the inline queue reader")
    return cpu


def drain(cpu, game, queue):
    """Compare device requests. No transfer or PPU effects are simulated."""
    cursor, begin, end = DRAIN[game]
    if len(queue) >= 2048 or cpu.word(cursor) != len(queue):
        raise ValueError("Inline queue at or beyond the NMI limit or wrong cursor")
    expected, actual, pos = [], [], 0
    while pos < len(queue):
        mode, addr, size = unpack("<BHB", queue[pos:pos+4])
        if not size or size % 4 or mode not in (128, 129):
            raise ValueError("Unexpected inline record")
        expected.append((1, 24, mode, addr, size, 0x7EF004 + pos))
        pos += 4 + size
    if pos != len(queue):
        raise ValueError("Packet extends beyond the published end")
    cpu.run(begin, limit=30000)
    ports = {}
    for dest, value in cpu.writes:
        port = dest & 0xFFFF
        ports[port] = value
        if port == 0x420B:
            if value != 1:
                raise ValueError("Expected only DMA channel zero")
            actual.append((ports[0x4300], ports[0x4301], ports[0x2115],
                           ports[0x2116] | ports[0x2117] << 8,
                           ports[0x4305] | ports[0x4306] << 8,
                           ports[0x4302] | ports[0x4303] << 8 | ports[0x4304] << 16))
    if cpu.pc != end or cpu.word(cursor) or expected != actual:
        raise ValueError(f"Unexpected {game} DMA request or cursor")


def visible(cpu, game, stage, selector, addr, record, context, camera=(0x00E0, 0x00E0)):
    p = PROFILES[game]
    layer, _, segments = record
    idx, grid = context
    # Place the first strip on the last row/column of a 256-pixel page.
    origin = tuple((240 - v) & 0xFFFF for v in segments[0][2:4]) if segments else (0, 0)
    cpu.put(p.stage, stage)
    cpu.put(0x2C, origin[0], 2)
    cpu.put(0x2E, origin[1], 2)
    for k, off in enumerate((0, 3, 64, 67)):
        cpu.put(p.camera + off, camera[k % 2] if k // 2 + 1 == layer else 0x4000, 2)
    for off, col in ((0, 3), (3, 8)):
        cpu.put(p.set_maps + off, idx[col], 3)
    for i, value in enumerate(grid):
        cpu.put((0x7EE800 if layer == 1 else 0x7EEC00) + i, value)
    cpu.a = selector
    cursor = DRAIN[game][0]
    cpu.put(cursor, 0, 2)
    cpu.run(p.start + 17, limit=100000)
    queue, pairs = predicted_queue(cpu.image, layer, segments, idx[3 if layer == 1 else 8], origin, camera)
    length = cpu.word(cursor)
    observed = bytes(cpu.byte(0x7EF000 + i) for i in range(length))
    if observed != queue:
        delta = next((i for i, pair in enumerate(zip(observed, queue)) if pair[0] != pair[1]), None)
        raise ValueError(f"Queue mismatch {game} {stage:02X}/{selector:02X} {asm.label(addr)}, "
                         f"{length} vs {len(queue)} bytes, first difference {delta}")
    drain(cpu, game, queue)
    return pairs, queue


def verify_queue(image, game, stages, rows):
    cpu = consumer(image, game)
    profiles, digest, stats = {}, sha256(), Counter()
    peak = 0
    for stage, _, targets in stages:
        for selector, addr in enumerate(targets):
            key = stage, rows[addr][0]
            if key not in profiles:
                profiles[key] = fixture(image, game, *key)
            pairs, queue = visible(cpu, game, stage, selector, addr, rows[addr], profiles[key])
            stats["empty"] += int(not pairs)
            stats["horizontal"] += sum(mode == 128 for mode, dest, size in pairs)
            stats["vertical"] += sum(mode == 129 for mode, dest, size in pairs)
            stats["packets"] += 2 * len(pairs)
            stats["payloadBytes"] += len(queue) - 8 * len(pairs)
            digest.update(pack("<BBH", stage, selector, len(queue)))
            digest.update(queue)
            peak = max(peak, len(queue))
    return dict(**stats, peakBytes=peak, sha256=digest.hexdigest())


def catalogue(image, game):
    if sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError(f"Expected the reviewed {game} USA revision")
    p = PROFILES[game]
    stages, rows, spans, data = decode(image, game)
    scripts, names = [], {addr: [] for addr in rows}
    tables, pointers = [], set()
    for stage, start, targets in stages:
        for selector, addr in enumerate(targets):
            pointers.add(start + 2 * selector)
            names[addr].append(f"{stage:02X}/{selector:02X}")
        tables.append(dict(stage=f"{stage:02X}", displacement=asm.label(p.directory + p.width * stage),
                           table=asm.label(start), entries=len(targets), scripts=list(map(asm.label, targets))))
    for addr, (layer, end, segments) in rows.items():
        scripts.append(dict(address=asm.label(addr), fileOffset=f"{asm.offset(addr):06X}", layer=layer,
                            selectors=names[addr], endFlag=asm.label(end),
                            strips=[dict(record=asm.label(ptr), flags=f"{flags:02X}", dx=f"{dx:04X}", dy=f"{dy:04X}",
                                         source=asm.label(source), cells=count)
                                    for ptr, flags, dx, dy, source, count in segments]))
    holes = []
    for a, b in zip(spans, spans[1:]):
        next_addr = snes(a["address"]) + a["length"]
        holes.append(dict(address=asm.label(next_addr), length=snes(b["address"]) - next_addr))
    return dict(game=game, romSha1=asm.REVISIONS[game], resolver=asm.label(p.resolve),
                directory=asm.label(p.directory), directoryFile=f"{asm.offset(p.directory):06X}",
                stageWidth=p.width, physicalPointers=len(pointers), stages=tables, programs=scripts,
                strips=sum(len(s["strips"]) for s in scripts),
                backwards=sum(snes(s["source"]) < snes(r["address"]) for r in scripts for s in r["strips"]),
                sourceBytes=len(data), sharedSourceBytes=sum(v > 1 for v in data.values()),
                uniqueBytes=sum(s["length"] for s in spans), unclaimed=holes, spans=spans,
                mapCalls=validate_entries(image, game, stages, rows), cameraCalls=verify_queue(image, game, stages, rows))


def locate(report, addr):
    """Return all structural references. Several strips may use a single source byte."""
    target = asm.offset(addr)
    matches = []

    def match(start, size, kind, **fields):
        pos = target - asm.offset(snes(start))
        if 0 <= pos < size:
            matches.append(dict(role=kind, address=start, offset=pos, **fields))

    for stage in report["stages"]:
        k = stage["stage"]
        match(stage["displacement"], report["stageWidth"], "displacement", stage=k)
        for i, script in enumerate(stage["scripts"]):
            match(asm.label(snes(stage["table"]) + 2 * i), 2, "pointer", selector=f"{k}/{i:02X}", program=script)
    for row in report["programs"]:
        tags = dict(program=row["address"], selectors=row["selectors"])
        match(row["address"], 1, "layer", **tags)
        match(row["endFlag"], 1, "stop", **tags)
        for i, strip in enumerate(row["strips"]):
            match(strip["record"], 7, "strip", index=i, **tags)
            match(strip["source"], 2 * strip["cells"], "source", index=i, **tags)
    return matches


NOTES = {
    "X1": ("x1-service-848000", "x1-service-8082c8"),
    "X2": ("x2-actor-51", "x2-service-7e219d"),
    "X3": ("x3-service-04be4f", "x3-service-7e219d"),
}


def documents(reports):
    lines = [
        "# Map changes from stage selectors to DMA requests", "",
        "The [layout reader](../native-layouts/README.md) describes the initial scene grids. "
        "These programs change their 16-bit map entries during play. The reports inventory the "
        "directory, strip controls and source ranges without distributing the map words or tiles.", "",
        "| Game | Directory | File offset | Stage rows | Pointer words | Stage/command pairs | Programs | Strips | Unique bytes |",
        "| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |"]
    for game, d in reports.items():
        lines.append(f"| [{game}]({game.lower()}.json) | `{d['directory']}` | `{d['directoryFile']}` | "
                     f"{len(d['stages'])} | {d['physicalPointers']} | {d['mapCalls']['entries']} | "
                     f"{len(d['programs'])} | {d['strips']} | {d['uniqueBytes']:,} |")
    lines.extend([
        "", "## What an entry proves", "",
        "Stage and selector numbers are hexadecimal. The table extent is inferred from the next "
        "distinct displacement in address order, with the earliest first program bounding the last "
        "list. The code itself does not check this limit. The tests inject every selector in those "
        "intervals. A successful execution does not establish a caller or a reachable state for each. "
        "In X3 stages 0B and 0C share two pointer words. One byte between the last list and the first "
        "program remains outside the coverage. The zero-strip program at `05:EE89` returns without "
        "adding a packet.", "",
        "The first entry clears `$002C` and `$002E`. The entry 17 bytes later retains these "
        "translation words. Use binary mode and a data bank with a low WRAM mirror. Both save "
        "P, D and DBR and set M and X to eight bits before doubling the selector. X1 adds the "
        "carry from that shift to a byte displacement. X2 and X3 clear it with `REP #$31`, "
        "then operate on word displacements. The program pointer is a near word within the "
        "directory bank. The tests stop a synthetic high-bit selector before dereferencing it.", "",
        "All observed layer bytes are 1 or 2. The first strip starts at +1. Bits 1 through 6 "
        "of each flag give the number of 16-pixel cells, bit 0 switches the axis to Y and bit "
        "7 is set in every nonterminal strip here. A zero low seven bits exits. The next three "
        "words are X, Y and the map-list displacement relative to the program. Addition wraps "
        "within the bank. A list may precede its program or serve several records. Only controls "
        "and selected source intervals count as byte evidence. The reports list interior gaps.", "",
        "## Controlled executions", "",
        "| Game | Off-camera calls | Map words written | Camera calls | Horizontal pairs | Vertical pairs | DMA starts | Largest queue in bytes |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |"])
    for game, d in reports.items():
        a, b = d["mapCalls"], d["cameraCalls"]
        lines.append(f"| {game} | {2*a['entries']} | {a['wordWrites']:,} | {a['entries']} | "
                     f"{b['horizontal']} | {b['vertical']} | {b['packets']:,} | {b['peakBytes']} |")
    lines.extend([
        "", "Each off-camera case uses the base stage layout for the selected layer, zero outside "
        "its grid and both cameras at `$4000,$4000`. The two calls use M16/X8 and M8/X16 respectively. "
        "The second adds `$0137,$00F9`. Tests compare every write in order, the page resolver, "
        "layer base, definition base, restored flags, stack, direct page and data bank. A grid byte "
        "selects a 512-byte scene. Repeated scene indexes share their storage. No variant map or "
        "event history is assumed.", "",
        "The third call translates the first strip to (240,240) with camera (224,224) on the active "
        "layer. The other camera stays away. The cell center is aligned down to 16 and offset by 8. "
        "With unsigned word arithmetic, let h be center X minus camera X plus 24 and v be center Y "
        "minus camera Y plus 8. Exactly h=304 accepts regardless of Y. Otherwise h must be below "
        "304 and v at most 240. A strip saves the first accepted source and counts accepted cells.", "",
        "The independent packet model predicts the entire `$7E:F000` queue. A row or column can "
        "split once at a page boundary. The tail is emitted first. Each portion produces two records, "
        "with four bytes per cell per record. The NMI reader then supplies their masked flag to "
        "`$2115`. Values `$80` and `$81` advance the VRAM word address by 1 and 32 respectively "
        "on the high-byte write. For each `$420B` start the check compares channel, mode, port, "
        "VMAIN, destination, source and byte count. In X2 and X3 the loader installs the actual "
        "reader in WRAM before execution. These tests use an empty queue per call and schedule the "
        "reader immediately afterwards. They cannot establish vblank capacity, timing, actual "
        "pixel output or parity of a complete scene.", ""])
    for game, d in reports.items():
        writer, reader = NOTES[game]
        p = PROFILES[game]
        low = game.lower()
        lines.extend([f"## {game}", "",
                      f"See the [writer](../native-code/{low}/{writer}.md) at `{asm.label(p.start)}` "
                      f"and [NMI reader](../native-code/{low}/{reader}.md) at `{asm.label(DRAIN[game][1])}`. "
                      f"{d['backwards']} strips point backwards. Of {d['sourceBytes']:,} source bytes, "
                      f"{d['sharedSourceBytes']:,} are selected by multiple strips in distinct program scans.", "",
                      "| Stage | Displacement at | Pointer list | Entries | Layer 1 | Layer 2 |",
                      "| --- | --- | --- | ---: | ---: | ---: |"])
        layers = {r["address"]: r["layer"] for r in d["programs"]}
        for s in d["stages"]:
            counts = Counter(layers[a] for a in s["scripts"])
            lines.append(f"| {s['stage']} | `{s['displacement']}` | `{s['table']}` | "
                         f"{s['entries']} | {counts[1]} | {counts[2]} |")
        lines.append("")
    lines.extend([
        "## Reproduce", "",
        "Run from the XSharp root with the [pinned revisions](../native-code/README.md). "
        "Lookup accepts a mapped SNES address and returns all references to the same file byte.", "",
        "```sh", "python -B tools/parity/native_map_programs.py",
        "python -B tools/parity/native_map_programs.py --lookup X1 84:C1B0",
        "python -B tools/parity/native_map_programs.py --write", "```", "",
        "The writing command regenerates structural metadata and digests only. Each report contains "
        "SHA-256 receipts for the exact union of the selected directory, program and source ranges. "
        "The execution digests bind writes to their stage, selector and entry type.", ""])
    return {"README.md": "\n".join(lines), **{g.lower()+".json": json.dumps(d, indent=2)+"\n"
                                                for g, d in reports.items()}}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    mode = parser.add_mutually_exclusive_group()
    mode.add_argument("--write", action="store_true")
    mode.add_argument("--lookup", nargs=2, metavar=("GAME", "SNES"))
    args = parser.parse_args()
    if args.lookup:
        game, address = args.lookup
        if game not in PROFILES:
            parser.error("Choose X1, X2 or X3")
        report = json.loads((DEST / (game.lower()+".json")).read_text(encoding="utf-8"))
        print(json.dumps(locate(report, snes(address)), indent=2))
        return
    reports = {g: catalogue(asm.load_game(g), g) for g in PROFILES}
    asm.verify(documents(reports), DEST, args.write)
    for g, d in reports.items():
        print(g, len(d["programs"]), "programs,", d["cameraCalls"]["packets"], "DMA requests")


if __name__ == "__main__":
    main()
