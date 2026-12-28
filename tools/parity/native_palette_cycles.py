"""Trace small-effect palette clocks, pointer aliases and first writes on the three USA images."""
import argparse
from collections import defaultdict
from dataclasses import dataclass
from hashlib import sha1
import json
from zipfile import ZipFile

import annotated_routines as asm
import native_placements as placements
from native_object_programs import intervals, snes
from native_probe import C, M, N, V, X, Probe


DEST = asm.ROOT / "docs/parity/native-palette-cycles"


@dataclass(frozen=True)
class Profile:
    directory: int
    bounds: int
    count: int
    colors: int
    slot: int
    stage: int
    hp: int
    player: int
    pause: int
    admit: int
    scan: int
    handler: int
    tick: int
    init: int
    transfer: int
    # PCs of pointer, header fields, duration, source, next-frame test and jump operand.
    readers: tuple
    review: str

    @property
    def fixed(self):
        return self.directory == 0x858022

    @property
    def db(self):
        return self.bounds >> 16


PROFILES = {
    "X1": Profile(0x858022, 0x86E324, 30, 0x85, 0x1928, 0x1F7A, 0x0BCF, 0x0BAD, 0x1F1A,
                  0x80DD6E, 0x80D35B, 0x82F9DA, 0x848F52, 0x848F7D, 0x848FB4,
                  (0x848F89, 0x848F90, None, 0x848F9E, 0x848FA6, 0x848F6B, 0x848F77),
                  "x1-map-animation"),
    "X2": Profile(0x058000, 0x06EE5B, 75, 0x05, 0x1818, 0x1FAD, 0x09FF, 0x09DD, 0x1F2C,
                  0x00DD59, 0x00D008, 0x01F1BB, 0x08C92B, 0x08C956, 0x08C9A1,
                  (0x08C962, 0x08C969, 0x08C976, 0x08C983, 0x08C98B, 0x08C944, 0x08C950),
                  "x2-pool-f653-33"),
    "X3": Profile(0x058000, 0x06DBE1, 104, 0x0C, 0x1818, 0x1FAE, 0x09FF, 0x09DD, 0x1F2C,
                  0x00DF43, 0x00DB07, 0x02FE6C, 0x04BC02, 0x04BC2D, 0x04BC7E,
                  (0x04BC39, 0x04BC40, 0x04BC4D, 0x04BC5A, 0x04BC62, 0x04BC1B, 0x04BC27),
                  "x3-map-animation"),
}


def _require(value, message):
    if not value:
        raise ValueError(message)


def _u8(image, at):
    return asm.read(image, at, 1)[0]


def _word(image, at):
    return int.from_bytes(asm.read(image, at, 2), "little")


def _hex(value):
    return f"{value:02X}"


def _at(location):
    return dict(address=asm.label(location), fileOffset=f"{asm.offset(location):06X}")


def _program(image, p, selector):
    """Follow the native jump once per transition, stopping at the first repeated duration PC."""
    _require(0 <= selector < p.count, "Selector outside the reviewed directory")
    bank = p.directory & 0xFF0000
    pointer = p.directory + selector * 2
    header = bank | _word(image, pointer)
    _require(header >= p.directory + p.count * 2, "Program points back into the directory")
    dest = _u8(image, header) * (2 if p.fixed else 1)
    count = 16 if p.fixed else _u8(image, header + 1)
    _require(not dest & 1 and count and dest + 2 * count <= 256, "Invalid palette destination")
    cursor = header + (1 if p.fixed else 2)
    frames, visited = [], {}
    result = dict(pointer=_at(pointer), header=_at(header), firstColor=dest // 2, count=count, frames=frames)
    while cursor not in visited:
        _require(len(frames) < 256 and cursor >> 16 == bank >> 16 and cursor & 0x8000,
                 "Unbounded cursor or out-of-bank jump")
        ticks = _u8(image, cursor)
        source = p.colors << 16 | _word(image, cursor + 1)
        if not ticks:
            _require(not frames and p == PROFILES["X3"] and source == 0x0CFFFF,
                     "Unreviewed initial duration or second jump")
            result["boundary"] = dict(stopBefore=asm.label(p.transfer), cursor=asm.label(cursor),
                                      duration=0, source=asm.label(source))
            return result
        _require(source & 0x8000 and (source & 65535) + 2 * count <= 65536, "Invalid source span")
        visited[cursor] = len(frames)
        frame = dict(at=asm.label(cursor), duration=ticks, source=asm.label(source))
        frames.append(frame)
        cursor += 3
        if not _u8(image, cursor):
            operand = cursor + 1
            delta = int.from_bytes(asm.read(image, operand, 2), "little", signed=True)
            cursor = bank | ((operand + delta) & 65535)
            frame["jump"] = dict(at=asm.label(operand - 1), displacement=delta, target=asm.label(cursor))
    loop = visited[cursor]
    result.update(loopFrame=loop, firstRepeat=sum(f["duration"] for f in frames),
                  period=sum(f["duration"] for f in frames[loop:]))
    return result


def _limits(p, selector):
    if p.fixed:
        return [p.bounds + 2 * (selector + i * p.count) for i in range(2)]
    return [p.bounds + 8 * selector + 2 * i for i in range(4)]


def _box(image, p, selector):
    limits = [_word(image, a) for a in _limits(p, selector)]
    return limits + [0, 65536] if p.fixed else limits


class Reader(Probe):
    """Trace only the effective ROM operands of the clock and window checks."""

    def __init__(self, image, profile, **registers):
        super().__init__(image, **registers)
        self.clock = set(profile.readers) | {profile.transfer}
        self.bounds = range(profile.bounds, profile.bounds + (4 if profile.fixed else 8) * profile.count)
        self.reads = []
        self.limits = []

    def byte(self, addr):
        if self.trace and addr & 0x8000:
            pc = self.trace[-1]
            if pc in self.clock:
                self.reads.append((pc, addr))
            elif addr in self.bounds:
                self.limits.append(addr)
        return super().byte(addr)

    def visit(self, pc, *, stop=()):
        self.reads.clear()
        self.limits.clear()
        self.run(pc, stop=stop, limit=2500)


def _expected(p, program, index, previous=None):
    directory, first, size, duration, source, check, jump = p.readers
    result = []

    def read(pc, at, length=1):
        result.extend((pc, at + j) for j in range(length))

    if previous is None:
        header = snes(program["header"]["address"])
        read(directory, snes(program["pointer"]["address"]), 2)
        read(first, header)
        if size:
            read(size, header + 1)
    else:
        prior = program["frames"][previous]
        candidate = snes(prior["at"]) + 3
        read(check, candidate, 2)
        if "jump" in prior:
            read(jump, candidate + 1, 2)
    cursor = snes(program["boundary"]["cursor"] if "boundary" in program else program["frames"][index]["at"])
    read(duration, cursor)
    read(source, cursor + 1, 2)
    if "boundary" not in program:
        read(p.transfer, snes(program["frames"][index]["source"]), program["count"] * 2)
    return result


def _published(cpu, p, program, index, previous=None):
    expected = _expected(p, program, index, previous)
    _require(cpu.reads == expected, f"Wrong clock reads at {program['header']['address']}")
    _require((p.readers[3], M | X) in cpu.executed and (p.readers[4], X) in cpu.executed,
             "Expected an 8-bit duration and 16-bit source pointer")
    d = p.slot
    dest = program["firstColor"] * 2
    _require(cpu.byte(d + 15) == dest and (p.fixed or cpu.byte(d + 24) == program["count"]),
             "Wrong destination or word count")
    colors = [(a, v) for a, v in cpu.writes if 0x300 <= (a & 65535) < 0x500]
    if "boundary" in program:
        _require(cpu.pc == p.transfer and cpu.byte(d + 19) == 0 and cpu.word(16) == 65535
                 and cpu.byte(18) == 12 and cpu.word(2) == program["count"] and not colors,
                 "Unexpected initial zero-duration path")
        return
    frame = program["frames"][index]
    _require((p.transfer, X) in cpu.executed and cpu.word(d + 20) == (snes(frame["at"]) & 65535)
             and cpu.byte(d + 19) == frame["duration"], "Incorrect frame pointer, timer or transfer width")
    data = asm.read(cpu.image, snes(frame["source"]), 2 * program["count"])
    start = (p.directory & 0xFF0000) + 0x300 + dest
    _require(colors == [(start + j, v) for j, v in enumerate(data)], "Color write sequence mismatch")


def _clock(image, p, selector, program):
    """Execute the interpreter independently from the placement and inventory gates."""
    d = p.slot
    cpu = Reader(image, p, db=p.db, d=d, p=C | V | N, a=0xA500 | selector)
    cpu.put(0xA1, 0xA5FF, 2)
    status = cpu.p
    cpu.visit(p.init, stop=(p.transfer,) if "boundary" in program else ())
    _published(cpu, p, program, 0)
    if "boundary" in program:
        _require(cpu.word(0xA1) == 0xA5FF, "Unfinished copy raised a request")
        return
    _require(cpu.word(0xA1) == 0xA500, "Initial request did not wrap as a byte")
    _require((cpu.d, cpu.db, cpu.p, cpu.s) == (d, p.db, status, 0x1FF), "Initial state not restored")
    frames = program["frames"]
    for i, frame in enumerate(frames):
        cursor = snes(frame["at"]) & 65535
        cpu.put(p.pause, 1)
        cpu.visit(p.tick)
        _require(not cpu.reads and cpu.byte(d + 19) == frame["duration"] and cpu.word(d + 20) == cursor,
                 "Paused clock advanced")
        cpu.put(p.pause, 0)
        for remaining in reversed(range(frame["duration"])):
            cpu.visit(p.tick)
            _require((cpu.d, cpu.db, cpu.p, cpu.s) == (d, p.db, status, 0x1FF),
                     "Clock failed to restore page, data bank, status or stack")
            if remaining:
                _require(not cpu.reads and cpu.byte(d + 19) == remaining and cpu.word(d + 20) == cursor
                         and cpu.word(0xA1) == 0xA500 + i, "Non-expiring visit changed frame or request")
            else:
                index = i + 1 if i + 1 < len(frames) else program["loopFrame"]
                _published(cpu, p, program, index, i)
                _require(cpu.word(0xA1) == 0xA501 + i, "Wrong transfer request count")


def _actor(image, p, raw, stage=0, row=None):
    """Start at an empty first slot after free-space and duplicate checks, or seed a synthetic selector."""
    d = p.slot
    if row is None:
        cpu = Reader(image, p, db=p.db)
        cpu.put(d, 1)
        cpu.put(d + 10, 0x33 | raw << 8, 2)
    else:
        cpu = Reader(image, p, db=row.address >> 16, ix=16, x=d)
        marker = 0xFA02 + 5 * row.index
        cpu.put(0x14, marker, 2)
        cpu.put(0x18, row.address & 65535, 2)
        cpu.visit(p.admit, stop=(p.admit + 60,))
        _require((cpu.byte(d), cpu.word(d + 5), cpu.word(d + 8), cpu.byte(d + 10),
                  cpu.byte(d + 11), cpu.word(d + 12), cpu.byte(0x7E0000 | marker)) ==
                 (1, row.x, row.y, row.selector, row.parameter, marker, 1),
                 f"Event copy failed at {asm.label(row.address)}")
        cpu.db = p.db
    cpu.put(p.stage, stage)
    return cpu


def _dispatch(cpu, p, program=None):
    stops = (p.scan + 23,)
    if program and "boundary" in program:
        stops += (p.transfer,)
    cpu.visit(p.scan, stop=stops)
    _require(cpu.pc in stops and (p.handler, M | X) in cpu.executed, "Missed small-effect dispatch")


def _enter(cpu, p, program):
    """Use the raw selector to read the bounds, including any X1 remap."""
    raw = cpu.byte(p.slot + 11)
    left, right, top, bottom = _box(cpu.image, p, raw)
    _require(top < bottom and (p.fixed or left < right), "Unexpected empty rectangle")
    cpu.put(p.hp, 1)
    cpu.put(p.player, left, 2)
    cpu.put(p.player + 3, top, 2)
    _dispatch(cpu, p, program)
    expected = [a + j for a in _limits(p, raw) for j in range(2)]
    _require(cpu.limits == expected, "Incomplete bounds check")
    if p.fixed:
        remaining = program["frames"][0]["duration"] - int(left < right)
        if remaining:
            _require(not cpu.reads and cpu.byte(p.slot + 19) == remaining,
                     "X1 first decrement or empty interval mismatch")
        else:
            _published(cpu, p, program, 1 if len(program["frames"]) > 1 else program["loopFrame"], 0)
    else:
        _require(cpu.byte(p.slot + 1) == 4, "Wrong phase after the first player match")
        _published(cpu, p, program, 0)


def _synthetic(image, p, raw, program):
    """Reach both limits of each axis from a controlled small-effect record."""
    cpu = _actor(image, p, raw)
    _dispatch(cpu, p)
    _require(cpu.byte(p.slot) == 0x81, "Initial actor flags differ")
    if p.fixed:
        _published(cpu, p, program, 0)
    else:
        _require(not cpu.reads and cpu.byte(p.slot + 1) == 2, "Premature first write")
    _enter(cpu, p, program)
    return cpu


def _placement(image, p, stage, row, programs, gate=None, demo=False):
    d = p.slot
    raw = row.parameter
    effective = raw
    cpu = _actor(image, p, raw, stage, row)
    if gate:
        cpu.put(gate, 0x40)
    if demo:
        cpu.put(0xD2, 2)
    if p.fixed and gate and not demo:
        effective += 10 if stage == 4 else 14
    _dispatch(cpu, p)
    blocked = False
    if p == PROFILES["X3"] and stage == 2:
        blocked = raw < 0x11 if gate else 0x11 <= raw < 0x20 or raw >= 0x58
    if blocked:
        marker = 0x7EFA02 + 5 * row.index
        _require(not cpu.reads and cpu.word(d) == 0 and cpu.byte(marker) == 0x87,
                 "Wrong X3 inventory retirement")
        return None
    program = programs[_hex(effective)]
    _require("boundary" not in program and cpu.byte(d + 11) == raw and cpu.byte(d) == 0x81,
             "An admitted event did not reach a complete script")
    if p.fixed:
        _require(cpu.byte(d + 1) == 1, "X1 initialization latch missing")
        _published(cpu, p, program, 0)
    else:
        _require(cpu.byte(d + 1) == 2 and not cpu.reads and not cpu.limits,
                 "Expected a waiting state before the first write")
    _enter(cpu, p, program)
    return _hex(effective)


def _placement_paths(game, image, p, sections, programs):
    groups = defaultdict(list)
    used, raw_ids = set(), set()
    flags = {("X1", 4): 0x1F96, ("X1", 6): 0x1F90, ("X3", 2): 0x1FC0}
    for stage, (_, _, rows) in enumerate(sections):
        for row in rows:
            if (row.kind, row.selector) != (1, 0x33):
                continue
            raw = _hex(row.parameter)
            raw_ids.add(raw)
            default = _placement(image, p, stage, row, programs)
            alternate = None
            gate = flags.get((game, stage))
            if gate:
                alternate = _placement(image, p, stage, row, programs, gate)
                if p.fixed:
                    _require(_placement(image, p, stage, row, programs, gate, True) == raw,
                             "Mode $02 did not restore the raw X1 selector")
            _require(default is not None or alternate is not None, "Unexpected unreachable placement")
            used.update(v for v in (default, alternate) if v is not None)
            groups[stage, raw, default, gate, alternate].append(row.index)
    paths = []
    for (stage, raw, default, gate, alternate), indices in sorted(groups.items()):
        group = dict(stage=_hex(stage), raw=raw, events=indices, initial=default)
        if gate:
            group.update(bit6=f"{gate:04X}", acquired=alternate)
            if p.fixed:
                group["acquiredMode02"] = raw
        paths.append(group)
    return paths, used, raw_ids


def _file(code):
    return f"animations/palette-{code}.json"


def _match_package(image, program, item):
    _require("boundary" not in program, "A package references an incomplete program")
    _require((item["LoopFrame"], item["FirstColor"], len(item["Frames"])) ==
             (program["loopFrame"], program["firstColor"], len(program["frames"])),
             "Package header or loop changed")
    for ref, actual in zip(program["frames"], item["Frames"], strict=True):
        colors = asm.read(image, snes(ref["source"]), 2 * program["count"])
        _require(ref["duration"] == actual["Duration"] and len(actual["Colors"]) == program["count"]
                 and colors == b"".join(v.to_bytes(2, "little") for v in actual["Colors"]),
                 f"Package frame differs from source at {ref['at']}")


def _entity(program, path, props):
    """Compare the gate declaration with the native raw selector, preserving the exporter's Y cap."""
    left, right, top, bottom = program["bounds"]
    bounds = props["ActivationBounds"]
    for axis, start, end in (("x", left, right), ("y", top, min(32767, bottom))):
        origin = int(bounds["origin"][axis])
        _require((origin + int(bounds["mins"][axis]), origin + int(bounds["maxs"][axis])) ==
                 (start, end), "Activation bounds changed")
    fixed = bottom == 65536
    _require(not props["GateByCamera"] and props["InitializeImmediately"] == fixed
             and props["RetireBeforeLeftBoundary"] == fixed and props.get("HorizontalOnly", False) == fixed,
             "Player gate policy changed")
    alternate = required = excluded = weapon = None
    if "bit6" in path:
        if fixed:
            alternate = _file(path["acquired"])
            weapon = "shotgun_ice" if path["bit6"] == "1F96" else "storm_tornado"
        elif path["initial"] is None:
            required = "triad_thunder"
        elif path["acquired"] is None:
            excluded = "triad_thunder"
    _require((props.get("AlternateProgram"), props.get("AlternateWeapon"),
              props.get("RequiredWeapon"), props.get("ExcludedWeapon")) ==
             (alternate, weapon, required, excluded), "Weapon policy changed")


def _packages(game, image, sections, paths, programs):
    groups = defaultdict(list)
    for path in paths:
        groups[int(path["stage"], 16)].append(path)
    records = []
    for stage, entries in groups.items():
        alternate = game == "X3" and stage == 14
        path = placements.LEVELS / game / f"{11 if alternate else stage:02d}.xlevel"
        with ZipFile(path) as archive:
            if alternate:
                route = json.loads(archive.read("events/vile-alive.json"))
                entities = route["entities"]
                definitions = route["animations"]
            else:
                entities = json.loads(archive.read("entities/entities.json"))
                definitions = {n: json.loads(archive.read(n)) for n in archive.namelist()
                               if n.startswith("animations/palette-") and n.endswith(".json")}
        lookup = defaultdict(list)
        for entry in entities:
            if entry["ClassName"] == "env_palette_animation":
                props = entry["Properties"]
                pos = props["origin"]
                lookup[props["Program"], int(pos["x"]), int(pos["y"])].append(props)
        matched = 0
        codes = set()
        for group in entries:
            raw = group["raw"]
            codes.add(raw)
            if "acquiredMode02" in group:
                codes.add(group["acquired"])
            for index in group["events"]:
                row = sections[stage][2][index]
                actors = lookup[_file(raw), row.x, row.y]
                _require(actors, f"Missing animation for {game} {stage:02X}/{index}")
                _entity(programs[raw], group, actors.pop())
                matched += 1
        others = []
        for name in definitions:
            if not name.startswith("animations/palette-"):
                continue
            code = name[-7:-5]
            _require(name == _file(code) and code in programs, "Unexpected package program name")
            if code not in codes:
                others.append(code)
        _require(set(others) == {("X2", 1): {"1C", "1D"}, ("X2", 7): {"21"}}.get((game, stage), set()),
                 "Unreviewed palette owner in a level package")
        for code in sorted(codes | set(others)):
            _match_package(image, programs[code], definitions[_file(code)])
        records.append(dict(stage=_hex(stage), package=path.name, vileAlive=alternate, events=matched,
                            selectors=sorted(codes), otherOwners=sorted(others)))
    return records


def _ranges(image, p, programs, used, raw_ids):
    """Give placed selectors precedence over independent trials for shared data."""
    candidates = defaultdict(set)
    for code, program in programs.items():
        raw = int(code, 16)
        origin = "event" if code in used else "boundary" if "boundary" in program else "directory"
        for addr in _limits(p, raw):
            candidates["bounds", "event" if code in raw_ids else "boundary" if "boundary" in program else "directory"].add((addr, 2))
        candidates["pointer", origin].add((snes(program["pointer"]["address"]), 2))
        candidates["command", origin].add((snes(program["header"]["address"]), 1 if p.fixed else 2))
        if "boundary" in program:
            candidates["command", origin].add((snes(program["boundary"]["cursor"]), 3))
            continue
        for frame in program["frames"]:
            candidates["command", origin].add((snes(frame["at"]), 3))
            if "jump" in frame:
                candidates["command", origin].add((snes(frame["jump"]["at"]), 3))
            candidates["colors", origin].add((snes(frame["source"]), 2 * program["count"]))
    occupied, result = set(), []
    for origin in ("event", "directory", "boundary"):
        for kind in ("bounds", "pointer", "command", "colors"):
            addresses = {a for start, n in candidates[kind, origin] for a in range(start, start + n)}
            fresh = addresses - occupied
            occupied.update(addresses)
            for item in intervals(image, {(a, 1) for a in fresh}):
                result.append(dict(kind=kind, evidence=origin, **item))
    result.sort(key=lambda segment: segment["address"])
    _require(len(occupied) == sum(v["length"] for v in result), "Overlapping palette ranges")
    return result


def describe(game, image):
    _require(sha1(image).hexdigest() == asm.REVISIONS[game], "Wrong palette cycle revision")
    p = PROFILES[game]
    programs = {}
    for s in range(p.count):
        program = _program(image, p, s)
        _clock(image, p, s, program)
        _synthetic(image, p, s, program)
        programs[_hex(s)] = dict(**program, bounds=_box(image, p, s),
                                 limitWords=list(map(asm.label, _limits(p, s))))
    _require(min(snes(v["header"]["address"]) for v in programs.values()) == p.directory + 2 * p.count,
             "First command does not follow the last reviewed pointer")
    sections = placements.decode_directory(image, placements.DIRECTORIES[game])
    groups, used, raw_ids = _placement_paths(game, image, p, sections, programs)
    packages = _packages(game, image, sections, groups, programs)
    ranges = _ranges(image, p, programs, used, raw_ids)
    counts = dict(events=sum(len(g["events"]) for g in groups), raw=len(raw_ids), effective=len(used),
                  selectors=p.count, headers=len({v["header"]["address"] for v in programs.values()}),
                  frames=sum(len(v["frames"]) for v in programs.values()),
                  eligible=sum(v.get("firstRepeat", 0) for v in programs.values()),
                  packagePrograms=sum(len(r["selectors"]) + len(r["otherOwners"]) for r in packages),
                  bytes=sum(r["length"] for r in ranges),
                  byEvidence={k: sum(r["length"] for r in ranges if r["evidence"] == k)
                              for k in ("event", "directory", "boundary")})
    path = {name: _at(getattr(p, name))
            for name in ("scan", "admit", "handler", "init", "tick", "transfer", "bounds", "directory")}
    return dict(game=game, romSha1=asm.REVISIONS[game], path=path, counts=counts, placements=groups,
                packages=packages, programs=programs, ranges=ranges)


def render(reports):
    lines = [
        "# Palette cycles in small effect $33", "",
        "The original CPU runs every reviewed selector, with each first write and eligible tick "
        "checked against the instruction stream. A separate actor pass checks the initial gate "
        "for every [placed $33](../native-placements/README.md). The reports include source "
        "addresses, timing and range hashes. Color values stay in memory.", "",
        "| Game | Events | Raw selectors | Effective selectors | All slots | Distinct headers | Frames | Eligible ticks |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for game, report in reports.items():
        c = report["counts"]
        lines.append(f"| [{game}]({game.lower()}.json) | {c['events']} | {c['raw']} | {c['effective']} | "
                     f"{c['selectors']} | {c['headers']} | {c['frames']} | {c['eligible']:,} |")
    lines.extend([
        "",
        "Raw selectors come from stage events. Effective selectors include successful alternate "
        "weapon branches. Totals for frames and ticks include independent directory trials. "
        "The interpreter walks each selector until it re-enters a duration address, including "
        "shared tails once per selector. Eight X3 slots stop before any color read. Each "
        "nonzero-duration frame also has one paused visit outside these counts.", "",
        "## During READY",
        "",
        "The stage task keeps dispatching small effects while X is absent from the",
        "screen. The checkpoint record already has 16 HP and the coordinates used by",
        "the spatial tests. The allocation visit is numbered zero. The following",
        "164 visits include the final one that releases the banner.",
        "",
        "| Stage at checkpoint zero | Visits with at least one color write |",
        "| --- | --- |",
        "| X1/06 | 1 through 161 in steps of 4 |",
        "| X1/05 | Every visit from 1 through 164 |",
        "| X2/03 | 2, 65, 75, 85, 127, 137, 147 |",
        "| X2/05 | 2 through 164 in steps of 2 |",
        "| X3/01 | 2 through 162 in steps of 16 |",
        "| X3/02 | 2 through 162 in steps of 4 |",
        "",
        "X2 and X3 spend the first visit on initialization. In Crab, selector 08",
        "is in range and 09 stays outside. The Sandbox now consults the pending",
        "spawn for camera-placed small effects while the banner is active. This",
        "leaves X unspawned, and dead or zero-health players keep their usual gate.",
        "An imported X1 opening dispatches these effects separately from controllers.",
        "",
        "The [Flame Stag tile program](../native-code/x2/x2-actor-02.md) uses",
        "the enemy pool. Neither marker falls inside checkpoint zero's initial",
        "view. As a control, the CPU test reserves a vacant record for the real",
        "02/04 program after allocation. It stays pending across all READY visits.",
        "The first gameplay dispatch initializes it. The out-of-range camera then",
        "causes retirement over two visits. A separate engine case keeps the camera",
        "inside the band and verifies the queued first page with both slot policies.",
        "",
        "Run `tools/parity/test_ready_palette_dispatch.py` with the three approved",
        "local inputs and the managed `ReadyScenery` filter. The tests observe",
        "dispatches, transfers and gates. Exact display timing of the Sandbox fade",
        "and the banner in the Windows renderer remains a separate check.",
        "",
        "## Paths from the event to the color buffer", "",
        "| Game | D | DBR | Actor | Initialize | Advance | Copy | Directory | File offset |",
        "| --- | --- | --- | --- | --- | --- | --- | --- | --- |",
    ])
    for game, p in PROFILES.items():
        lines.append(f"| [{game}](../native-code/{game.lower()}/{p.review}.md) | `{p.slot:04X}` | "
                     f"`{p.db:02X}` | `{asm.label(p.handler)}` | `{asm.label(p.init)}` | "
                     f"`{asm.label(p.tick)}` | `{asm.label(p.transfer)}` | "
                     f"`{asm.label(p.directory)}` | `{asm.offset(p.directory):06X}` |")
    lines.extend([
        "",
        "Each event starts after allocation with the first slot clear. M8/X16, D zero and "
        "DBR set to the event bank permit the copy from ($18),Y. $14 holds the bank-$7E "
        "marker offset, $FA02 + 5 × event index. The actor pass uses the bank above, sets D, "
        "then dispatches ID $33 with M8/X8. The tests verify the slot coordinates, ID, raw "
        "selector, marker and backlink. For the first eligible update, HP is 1 and the player "
        "is at the lower bounds. The singleton directory trials use the same dispatch with a "
        "synthetic raw selector at stage zero. Camera admission, other slots, worker scheduling "
        "and display transfer timing are outside these fixtures.", "",
        "* **X1.** +$01 changes from zero to one and immediately publishes a frame. During "
        "initialization, $1F96 bit 6 adds $0A to the seven stage-$04 events and $1F90 bit 6 "
        "adds $0E to the three stage-$06 events. $00D2 = $02 suppresses both changes. "
        "The duplicate key and limits still use the original +$0B. Updates require nonzero "
        "HP low seven bits. Unsigned player X below the word in $86:E324 retires the slot, "
        "X at or above the word in $86:E360 holds it. Both tables use twice the raw selector. "
        "An equal ID/selector occupying another slot suppresses admission even with only its "
        "phase byte set. Equal program pointers alone do not.",
        "* **X2.** Admission leaves +$01 at 2. The first live player match in the rectangle "
        "at $06:EE5B + 8 × selector sets phase 4 and publishes. Each rectangle uses four "
        "unsigned words, left inclusive, right exclusive, top inclusive, bottom exclusive. "
        "On stage $08, $1F38 blocks the running path before the player check. The first write "
        "still occurs with $1F38 and the clock pause both set.",
        "* **X3.** The same phases use $06:DBE1 + 8 × selector. $1F5F bit 7 blocks both "
        "waiting and running before rectangle reads. On stage $02, $1FC0 bit 6 controls "
        "admission before duplicate suppression. Nine placements require the bit clear, "
        "eleven require it set, and three (selectors $54 and $55) pass either way. Rejection "
        "writes marker $87. An admitted duplicate would write zero.",
        "",
        "### Interpreter contract", "",
        "The directory word at twice the selected ID points to the header in the same bank. "
        "The last reviewed word abuts the lowest header. No local bounds check protects "
        "the directory. X1 doubles its single color index byte and copies 16 words. X2 and "
        "X3 read a byte offset and a word count. +$0F holds the destination offset from "
        "$0300. X2/X3 retain the count at +$18. The first frame loads +$13 from the duration "
        "and +$14..15 with the duration address. X1 reads its source in $85, X2 in $05. X3 "
        "builds a long pointer with bank $0C in scratch $10..12.", "",
        "The normal update checks $1F1A in X1 or $1F2C in X2/X3 before DEC +$13. Expiry "
        "advances the cursor by three. A 16-bit read masked to the low byte detects a zero "
        "command. The next word adds to its own address, modulo 65536. An ordinary frame "
        "or jump target is applied in this visit. The trace checks each ROM read in order, "
        "including the overlapping command and operand reads. It also checks the ordered "
        "word stores in M16/X8 with D temporarily zero, byte increment of $00A1 modulo 256 "
        "and return to the caller's D, DBR and P. The interpreter uses PEA and PLB to select "
        "the expected banks, so DBR on return is fixed to $86 or $06. These observations "
        "cover the shared buffer before any display consumer.", "",
        "## Selector exceptions and aliases", "",
        "* X1 $04 and $06 share $85:8174 while their X windows are [0,2032) and [4240,5496). "
        "X1 $00 and $01 have empty X windows for $33. Both can run under a different owner, "
        "[stage 01 ID $16](../native-code/x1/x1-pool-f3cf-16.md). Selectors $1C and $1D "
        "each advance through twelve 255-tick frames then repeat only the last one.",
        "* X2 $05 and $06 share $05:813D with different X limits. The "
        "[magnetic field](../native-code/x2/x2-shared-29d2f1.md) allocates $33 with "
        "$1C or $1D. The [stage 07 overlay](../native-code/x2/x2-pool-f653-32.md) calls "
        "$08:C956 with $21 itself. Those three exported programs have no direct $33 placement.",
        "* **X2 $4A crosses into $49.** With the cursor at $05:857B, the update at elapsed "
        "tick 24 reads zero at $05:857E. Adding −30 to $857F yields $8561, the first duration "
        "of $49. It keeps $4A's offset $6E and count 4, writing $036E..0375. Starting $49 "
        "itself would use offset $8E. At tick 48 the cursor returns to $8561. This is a "
        "controlled directory trial with no matching placed or packaged selector.",
        "* **X3 initial zeros.** $3F/$40/$41/$46/$47/$5A/$5B/$5C use six headers. The first "
        "duration is zero and the initial pointer is $0C:FFFF. The initialization path "
        "bypasses the jump check. Probes stop before $04:BC7E with D = 0, the pointer and count "
        "loaded, no color write and no request. No reachability from a placement or subsequent "
        "bank-crossing read is assumed.",
        "",
        "## Physical coverage", "",
        "| Game | Event-linked bytes | Other directory bytes | Stopped path bytes | Total |",
        "| --- | ---: | ---: | ---: | ---: |",
    ])
    for game, report in reports.items():
        c = report["counts"]
        e = c["byEvidence"]
        lines.append(f"| {game} | {e['event']:,} | {e['directory']:,} | {e['boundary']} | {c['bytes']:,} |")
    lines.extend([
        "",
        "The `ranges` array partitions each physical span by kind (pointer, command, bounds, "
        "colors) and evidence. An event links its raw bounds and its effective script. "
        "The independent clock probe supplies the extent of subsequent frame and source reads. "
        "This does not imply every frame plays during a route. Shared bytes first take event "
        "evidence, then independent directory evidence, finally boundary evidence. Boundary "
        "spans contain only bounds, pointer and command reads preceding the stop. Use physical "
        "union when combining with [stage palettes](../native-stage-palettes/README.md) and "
        "[object programs](../native-object-programs/README.md).", "",
        "## Export and managed checks", "",
        "| Game | Level program definitions | Distinct packaged IDs | Accepted IDs | Compared frames | Compared ticks |",
        "| --- | ---: | ---: | ---: | ---: | ---: |",
    ])
    for game, report in reports.items():
        packed = {code for r in report["packages"] for code in r["selectors"] + r["otherOwners"]}
        checked = [p for code, p in report["programs"].items()
                   if "boundary" not in p and (game, code) != ("X2", "4A")]
        lines.append(f"| {game} | {report['counts']['packagePrograms']} | {len(packed)} | "
                     f"{len(checked)} | {sum(len(p['frames']) for p in checked)} | "
                     f"{sum(p['firstRepeat'] for p in checked):,} |")
    lines.extend([
        "",
        "The package check joins all 340 placements by origin and program, including stage $0E "
        "inside X3 11.xlevel's Vile-alive branch. It checks declared gate policies, alternate "
        "programs, weapon conditions, activation rectangles and every packaged duration, loop, "
        "color count and word. X1 uses horizontal-only bounds, with the exporter's Y cap of "
        "32767. The two X3 routes contribute their own definitions. IDs in JSON and stage "
        "strings are hexadecimal. Counts, indices, color indices, bounds and timings are decimal.", "",
        "The .NET 9 comparison invokes [NativePalettePrograms.Read and Bounds]"
        "(../../../ROMExporter/NativePalettePrograms.cs) from the checkout. Bounds agree for "
        "all 209 selectors. The reader requires a jump to a previously visited frame and rejects "
        "the nine directory exceptions above. None is among the packaged definitions. For the "
        "other 200 IDs the comparison checks [PaletteSequenceControl.Advance]"
        "(../../../XSharpShared/Engine/Levels/PaletteAnimationData.cs) on first publication, "
        "a paused visit per frame and every eligible decrement through the first loop. "
        "It passes the running flag directly. [PaletteAnimation.cs]"
        "(../../../XSharp/Engine/Entities/Logical/PaletteAnimation.cs) also depends on scheduling, "
        "acquisition, camera entities, duplicate ordering and layer bindings. State outside the "
        "shared clock, including X1 mode $02 alternate suppression and X2 stage-$08 suspension, "
        "still needs live comparison.", "",
        "Run `python -B tools/parity/native_palette_cycles.py` to verify the files. Add `--write` "
        "to regenerate or `--compare-managed` to rebuild and exercise the C# sources in a temporary "
        "project. Run `python -B tools/parity/test_native_palette_cycles.py` for the gate and "
        "coverage regressions.", "",
    ])
    return "\n".join(lines)


def documents(images, *, compare_managed=False):
    reports = {g: describe(g, images[g]) for g in PROFILES}
    if compare_managed:
        from native_palette_cycle_comparison import compare
        compare(reports)
    files = {f"{g.lower()}.json": json.dumps(r, indent=2) + "\n" for g, r in reports.items()}
    files["README.md"] = render(reports)
    return files


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true", help="Regenerate the reports")
    parser.add_argument("--compare-managed", action="store_true", help="Run the .NET 9 reader and sequence control")
    args = parser.parse_args()
    files = documents({g: asm.load_game(g) for g in PROFILES}, compare_managed=args.compare_managed)
    asm.verify(files, DEST, args.write)
    print("Verified palette cycle reads, actor gates and exported definitions.")
