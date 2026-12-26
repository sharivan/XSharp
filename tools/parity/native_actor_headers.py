"""Observe type-three initializer reads through the three native actor dispatchers."""
import argparse
from collections import Counter, defaultdict
from dataclasses import dataclass
from hashlib import sha1
import json

import annotated_routines as asm
import native_dispatch as dispatch
import native_object_programs as programs
import native_placements as placements
from native_probe import M, X, Probe


DEST = asm.ROOT / "docs/parity/native-actor-headers"


@dataclass(frozen=True)
class Profile:
    table: int
    slot: int
    stage: int
    admit: int
    scan: int
    entry: int
    rtl: int
    # Ordered (PC, field offset) pairs, followed by the two metadata readers.
    readers: tuple
    metadata: tuple
    barriers: tuple

    @property
    def width(self):
        return len(self.readers)


PROFILES = {
    "X1": Profile(0x86A5E4, 0xE68, 0x1F7A, 0x80DD6E, 0x80D500, 0x82827D, 0x8282AB,
                  ((0x82828A, 0), (0x82828F, 1)), (0x828293, 0x828299), (0x808701,)),
    "X2": Profile(0x06A34D, 0xD18, 0x1FAD, 0x00DD59, 0x00D1C1, 0x00DA22, 0x00DA50,
                  ((0x00DA2F, 0), (0x00DA34, 1)), (0x00DA38, 0x00DA3E),
                  (0x0083B6, 0x0587D9, 0x7E2683, 0x7E2689)),
    "X3": Profile(0x06E28E, 0xD18, 0x1FAE, 0x00DF43, 0x00DCC0, 0x02E15C, 0x02E1AB,
                  ((0x02E17F, 2), (0x02E184, 3), (0x02E189, 4), (0x02E18E, 0), (0x02E193, 1)),
                  (0x02E19B, 0x02E1A1), (0x008410,)),
}
EXPLICIT = 0x02E158
RESTORE = 0x02DEA3


def _require(condition, reason):
    if not condition:
        raise ValueError(reason)


def _hex(n):
    return f"{n:02X}"


def _at(address):
    return dict(address=asm.label(address), fileOffset=f"{asm.offset(address):06X}")


class Reads(Probe):
    """Capture effective byte addresses only at the reviewed data instructions."""

    def __init__(self, image, profile, **registers):
        super().__init__(image, **registers)
        self.observed = set(profile.metadata) | {pc for pc, _ in profile.readers}
        if profile.width == 5:
            self.observed.update((0x02DEC7, 0x02DECB))
        self.accesses = []

    def byte(self, addr):
        if self.trace and self.trace[-1] in self.observed:
            self.accesses.append((self.trace[-1], addr, self.d, self.db, self.m, self.ix))
        return super().byte(addr)


def _admit(image, p, selector, stage, row):
    """Enter after the camera, allocation and duplicate checks with an empty first slot."""
    d = p.slot
    if row is None:
        cpu = Reads(image, p, db=p.table >> 16)
        cpu.put(d, 1)
        cpu.put(d + 5, 128, 2)
        cpu.put(d + 8, 96, 2)
        cpu.put(d + 10, selector)
        return cpu

    _require(row.kind == 3 and row.selector == selector, "Wrong placement family or selector")
    cpu = Reads(image, p, db=row.address >> 16, ix=16, x=d)
    marker = 0xFA02 + 5 * row.index
    cpu.put(0x14, marker, 2)
    cpu.put(0x18, row.address & 0xFFFF, 2)
    cpu.put(p.stage, stage)
    cpu.run(p.admit, stop=(p.admit + 60,))
    _require((cpu.pc, cpu.d, cpu.db, cpu.m, cpu.ix, cpu.x, cpu.s)
             == (p.admit + 60, 0, row.address >> 16, 16, 16, d, 0x1FF),
             "Admission did not finish at the marker store")
    _require((cpu.byte(d), cpu.word(d + 5), cpu.word(d + 8), cpu.byte(d + 10),
              cpu.byte(d + 11), cpu.word(d + 12), cpu.byte(0x7E0000 | marker))
             == (1, row.x, row.y, selector, row.parameter, marker, 1),
             f"Mismatch admitting {asm.label(row.address)}")
    # The later actor loop runs in a different data bank.
    cpu.db = p.table >> 16
    return cpu


def _initialize(cpu, p, selector):
    """Check the exact record and WRAM addresses, plus the state just before the RTL."""
    entry = EXPLICIT if EXPLICIT in cpu.trace else p.entry
    _require((entry, M | X) in cpu.executed, "Initializer entry does not use byte registers")
    caller = cpu.trace[cpu.trace.index(entry) - 1]
    _require(asm.read(cpu.image, caller, 4) == b"\x22" + entry.to_bytes(3, "little"),
             "Expected a direct initializer call")
    d = p.slot
    _require((cpu.d, cpu.db, cpu.m, cpu.ix, cpu.byte(d + 10))
             == (d, p.table >> 16, 8, 8, selector), "Unexpected actor slot or return widths")
    effective = 0x13 if entry == EXPLICIT else selector
    if entry == EXPLICIT:
        _require((selector, caller) == (0x4B, 0x05C399), "New explicit ID path needs review")
    address = p.table + (effective - 1) * p.width
    fields = asm.read(cpu.image, address, p.width)
    key = fields[1]
    widths = (d, cpu.db, 8, 16 if p.width == 5 else 8)
    expected = [(pc, address + k, *widths) for pc, k in p.readers]
    expected.extend((pc, base + key, *widths) for pc, base in zip(p.metadata, (0x7F8200, 0x7F8300)))
    # Some controllers can invoke the flag helper before the initializer.
    reads = [r for r in cpu.accesses if entry <= r[0] < p.rtl]
    _require(reads == expected, f"Wrong header or metadata reads at {asm.label(caller)}")
    target = (cpu.byte(0x7F8200 + key), cpu.byte(0x7F8300 + key))
    _require((cpu.byte(d + 1), cpu.byte(d + 0x16), cpu.byte(d + 0x18), cpu.byte(d + 0x11), cpu.x)
             == (2, fields[0], *target, key), "Incorrect metadata binding")
    _require(all(cpu.word(d + k) == 0 for k in (0x1A, 0x1C, 0x1E)), "Motion not reset")
    if p.width == 5:
        _require((cpu.word(0), cpu.byte(d + 0x10)) == (address - p.table, 0),
                 "Unexpected X3 word offset or flags")
        _require(bytes(cpu.byte(d + k) for k in (0x26, 0x27, 0x28)) == fields[2:],
                 "Unexpected X3 contact defaults")
        _require(entry == EXPLICIT or not cpu.word(d + 0x30), "Expected X3 timer word reset")
    else:
        _require((cpu.byte(d + 0x28), cpu.byte(d + 0x30)) == (3, 0), "Unexpected timer or state")
    return dict(header=_hex(effective), call=asm.label(caller), entry=asm.label(entry))


def _first(image, game, slots, selector, stage=0, row=None, metadata=None):
    p = PROFILES[game]
    cpu = _admit(image, p, selector, stage, row)
    if metadata is not None:
        for address, value in metadata:
            cpu.put(address, value)
    end = p.scan + 15
    cpu.run(p.scan, stop=(end, p.rtl, *p.barriers), limit=3500)
    # JMP (table,X) resolves in the program bank, even when DBR is $06.
    bank = p.scan & 0xFF0000
    slot = slots[selector]
    caller = bank | (dispatch.DISPATCH[game][3].callers[0] & 0xFFFF)
    at = cpu.trace.index(caller) + 1
    _require(cpu.trace[at] == bank | (slot.bridge & 0xFFFF)
             and (slot.target is None or cpu.trace[at + 1] == slot.target),
             f"Wrong {game} actor dispatch for {_hex(selector)}")
    if cpu.pc == p.rtl:
        return cpu, _initialize(cpu, p, selector)
    _require(not any(p.entry <= r[0] < p.rtl for r in cpu.accesses), "Partial initializer")
    if cpu.pc == end:
        return cpu, dict(returned=True)
    _require(cpu.pc in p.barriers, "Unhandled stop")
    return cpu, dict(boundary=asm.label(cpu.pc))


def recovery(image, selector, *, slot=0x0D18, attribute=0x0E, flags=0x41, backup=0x83):
    """Exercise X3's later flag helper independently, without asserting that a hit occurred."""
    p = PROFILES["X3"]
    _require(1 <= selector <= 0x6D, "Invalid X3 selector")
    cpu = Reads(image, p, db=6, d=slot)
    cpu.put(slot + 10, selector)
    cpu.put(slot + 0x10, backup)
    cpu.put(slot + 0x11, flags)
    address = p.table + 1 + (5 * (selector - 1) & 255)
    key = asm.read(image, address, 1)[0]
    cpu.put(0x7F8300 + key, attribute)
    status = cpu.p
    cpu.run(RESTORE)
    _require((cpu.p, cpu.d, cpu.db) == (status, slot, 6), "Flag helper clobbered status or bank")
    if slot >= 0x1318:
        _require(not cpu.accesses and cpu.byte(slot + 0x11) == backup, "Unexpected backup copy")
        return cpu, None
    _require(cpu.accesses == [(0x02DEC7, address, slot, 6, 8, 8),
                              (0x02DECB, 0x7F8300 + key, slot, 6, 8, 8)],
             "Unexpected flag recovery address")
    _require(cpu.byte(slot + 0x11) == flags | (attribute & 14), "Unexpected recovered flags")
    return cpu, dict(**_at(address), key=_hex(key))


def _contexts(data, stage):
    """Index last writers per task. $7F830A is forced even if $7F820A is untouched."""
    by_address = {item["address"]: item for item in data["loadSets"]}
    result = []
    for address in data["stages"][stage]["selectors"]:
        words = {}
        for record in by_address[address]["records"]:
            key = int(record["resource"], 16)
            tile = int(record["destinationWord"], 16) >> 4
            words[0x7F8200 + key] = tile & 255
            words[0x7F8300 + key] = tile >> 8 | record["adjustment"] >> 3 | 0x20
        words[0x7F830A] = 4
        result.append(words)
    return result


def _loaded(game, image, data, stage, index, expected):
    task, _ = programs.probe_set(game, image, data, stage, index)
    actual = {a: v for a, v in task.writes if 0x7F8200 <= a < 0x7F8400}
    _require(actual == expected, "Object task metadata differs from the selected records")
    return actual


def _unmatched(image, p, stage, row, key):
    """Follow the five unpaired X3 first visits with conspicuous synthetic metadata."""
    _require(p == PROFILES["X3"], "New unmatched actor requires an independent follow-up")
    cpu = _admit(image, p, row.selector, stage, row)
    cpu.put(0x7F8200 + key, 0x59)
    cpu.put(0x7F8300 + key, 0x69)
    d = p.slot
    visits = []
    for step in range(2 if row.selector == 0x5A else 1):
        cpu.run(p.scan, stop=(p.scan + 15, *p.barriers), limit=8000)
        _require((cpu.pc, cpu.d, cpu.m, cpu.ix, cpu.s) == (p.scan + 15, d, 8, 8, 0x1FF),
                 "Unmatched actor failed to return from its dispatch")
        if not step:
            _require(p.entry in cpu.trace and cpu.byte(d + 0x18) == 0x59
                     and cpu.byte(d + 0x11) == (0x79 if row.selector == 0x2A else 0x69),
                     "Missing initial metadata binding")
        visits.append({f"+{_hex(k)}": _hex(cpu.byte(d + k))
                       for k in (1, 2, 0x11, 0x12, 0x18, 0x26, 0x27, 0x28)})
    # An independent test of the final submission class. This does not schedule an output pass.
    _require(cpu.byte(d + 0x12) == 0x0C, "Unmatched actor reached a different submission class")
    cpu.run(0x02D663)
    _require(cpu.trace == [0x02D663, 0x02D665, 0x02D669, 0x02D68E] and not cpu.writes,
             "Expected class $0C to return without publishing")
    return dict(source=_at(row.address), visits=visits, submissionReturn=asm.label(cpu.pc))


def _child(image, data, rows):
    """Check both placed X1 creators through the first dispatch of an allocated child."""
    p = PROFILES["X1"]
    stage = 12
    loaded = _loaded("X1", image, data, stage, 0, _contexts(data, stage)[0])
    result = []
    for index, camera in ((0, 960), (4, 1280)):
        row = rows[index]
        cpu = _admit(image, p, 0x68, stage, row)
        cpu.put(0x1E50, camera, 2)
        for address, byte in loaded.items():
            cpu.put(address, byte)
        d = p.slot
        child = d + 64
        for age in range(101):
            endpoint = 0x88D940 if age == 100 else p.scan + 15
            cpu.run(p.scan, stop=(endpoint, *p.barriers), limit=3000)
            _require(cpu.pc == endpoint and (p.entry in cpu.trace) == (age == 0),
                     "Unexpected initializer on the X1 creator path")
            _require((cpu.byte(d + 0x33), cpu.byte(child)) ==
                     (100 - age % 100, int(age == 100)), "Unexpected creator timer or allocation")
        _require(cpu.d == child and 0x88D8DC in cpu.trace and 0x88D93B in cpu.trace
                 and 0x848F07 in cpu.trace, "No same-pass child dispatch")
        _require((cpu.byte(child + 10), cpu.byte(child + 1), cpu.word(child + 0x20))
                 == (0x6A, 2, 0xD802), "Unexpected X1 child state")
        _require(all(cpu.byte(d + k) == cpu.byte(child + k) for k in (5, 6, 8, 9, 0x11, 0x16, 0x18)),
                 "Child did not inherit its creator's position, assembly and metadata")
        result.append(dict(event=index, source=_at(row.address), cameraY=camera, phaseTwoVisits=age,
                           childSlot=f"{child:04X}", x=cpu.word(child + 5), y=cpu.word(child + 8),
                           fields={f"+{_hex(k)}": _hex(cpu.byte(child + k))
                                   for k in (0x0A, 0x11, 0x16, 0x18, 0x26, 0x27, 0x28)}))
    return result


def _explicit(image, rows):
    """Decide the stage-01 marker branch and sample the post-initializer overrides."""
    p = PROFILES["X3"]
    d = p.slot
    result = []
    for index in (107, 108, 110, 112):
        row = rows[index]
        cpu = _admit(image, p, 0x4B, 1, row)
        cpu.put(0x7FCD90, 0xFF)
        cpu.put(d + 0x30, 0xABCD, 2)
        cpu.run(p.scan, stop=(0x05C3AD, p.scan + 15, *p.barriers), limit=3000)
        active = index != 107
        _require(cpu.pc == (0x05C3AD if active else p.scan + 15)
                 and (EXPLICIT in cpu.trace) == active, "Unexpected explicit header branch")
        _require(cpu.byte(0x7FCD90) == (0xFF if active else 0) and cpu.byte(d) == int(active),
                 "X3 marker did not clear stage state and retire")
        sample = dict(event=index, source=_at(row.address), subtype=_hex(row.parameter),
                      stopBefore=asm.label(cpu.pc), shared=_hex(cpu.byte(0x7FCD90)))
        if active:
            _require((cpu.byte(d + 0x12), cpu.byte(d + 0x26), cpu.byte(d + 0x27),
                      cpu.byte(d + 0x28), cpu.word(d + 0x30)) == (6, 8, 8, 15, 0xAB00),
                     "Unexpected X3 overrides")
            sample["fields"] = {f"+{_hex(k)}": _hex(cpu.byte(d + k))
                                for k in (0x12, 0x26, 0x27, 0x28, 0x30, 0x31)}
        result.append(sample)
    return result


def _header(image, p, effective):
    address = p.table + (int(effective, 16) - 1) * p.width
    fields = asm.read(image, address, p.width)
    result = dict(**_at(address), assembly=_hex(fields[0]), key=_hex(fields[1]))
    if p.width == 5:
        result.update(contact=fields[2], health=fields[3], damageTable=_hex(fields[4]))
    return result


def _count(paths):
    counts = Counter()
    for path in paths:
        if "header" in path:
            counts["initialized"] += 1
        elif "returned" in path:
            counts["returned"] += 1
        else:
            counts[path["boundary"]] += 1
    return dict(sorted(counts.items()))


def _actor(slots, selector, p, zero):
    slot = slots[selector]
    bank = p.scan & 0xFF0000
    record = dict(pointer=asm.label(bank | (slot.address & 0xFFFF)),
                  bridge=asm.label(bank | (slot.bridge & 0xFFFF)),
                  target=None if slot.target is None else asm.label(slot.target),
                  subtypeZero=zero, placements=[])
    if 1 <= selector <= 106:
        # The .NET reader uses bank $86 in all games.
        record["extractorAddress"] = asm.label((p.table | 0x800000) + p.width * (selector - 1))
    return record


def describe(game, image, *, execute_all=False):
    """Classify each dispatch trial, bind proved field reads and group identical placement paths."""
    p = PROFILES[game]
    _require(sha1(image).hexdigest() == asm.REVISIONS[game], "Wrong actor header revision")
    spec = dispatch.DISPATCH[game][3]
    slots = dispatch.decode(image, spec)
    data = programs.catalogue(game, image)
    sections = placements.decode_directory(image, placements.DIRECTORIES[game])
    zero, placed, aliases = [], [], []
    actors, records = {}, {}
    placed_headers = set()
    disjoint, absent = [], []
    candidates = joins = covered = 0
    for selector in range(len(slots)):
        _, path = _first(image, game, slots, selector)
        zero.append(path)
        actors[_hex(selector)] = _actor(slots, selector, p, path)
        if "header" in path:
            key = path["header"]
            records[key] = _header(image, p, key)

    for stage, (_, _, events) in enumerate(sections):
        grouped = defaultdict(list)
        for row in events:
            if row.kind != 3:
                continue
            _, path = _first(image, game, slots, row.selector, stage, row)
            placed.append(path)
            grouped[row.selector, tuple(path.items())].append(row)
        if not grouped:
            continue
        contexts = _contexts(data, stage)
        tasks = {}
        for (selector, signature), rows in sorted(grouped.items()):
            path = dict(signature)
            actor = actors[_hex(selector)]
            group = dict(stage=_hex(stage), events=[row.index for row in rows], **path)
            actor["placements"].append(group)
            if "header" not in path:
                continue
            header = path["header"]
            records[header] = fields = _header(image, p, header)
            placed_headers.add(header)
            key = int(fields["key"], 16)
            witness = dict(stage=group["stage"], actor=_hex(selector), events=group["events"])
            if header != _hex(selector):
                aliases.append(dict(**witness, header=header))
            valid = [i for i, words in enumerate(contexts) if 0x7F8200 + key in words]
            group["sets"] = list(map(_hex, valid))
            if not valid:
                _require(len(rows) == 1, "An unmatched group needs per-event review")
                absent.append(dict(**witness, key=fields["key"],
                                   **_unmatched(image, p, stage, rows[0], key)))
            else:
                covered += len(rows)
            candidates += len(rows) * len(valid)
            if game == "X3":
                if "restore" not in actor:
                    _, actor["restore"] = recovery(image, selector)
                restore_key = int(actor["restore"]["key"], 16)
                recovery_sets = [i for i, words in enumerate(contexts) if 0x7F8300 + restore_key in words]
                if key != restore_key:
                    group["restoreSets"] = list(map(_hex, recovery_sets))
                else:
                    _require(recovery_sets == valid, "Unexpected metadata-only recovery set")
                if valid and recovery_sets and set(valid).isdisjoint(recovery_sets):
                    disjoint.append(dict(**witness, initializerKey=fields["key"],
                                         restoreKey=_hex(restore_key)))
            if not execute_all:
                continue
            for index in valid:
                if index not in tasks:
                    tasks[index] = _loaded(game, image, data, stage, index, contexts[index])
                metadata = tasks[index]
                for row in rows:
                    cpu, check = _first(image, game, slots, selector, stage, row, metadata.items())
                    _require(check == path and cpu.byte(p.slot + 0x18) == metadata[0x7F8200 + key]
                             and cpu.byte(p.slot + 0x11) == metadata[0x7F8300 + key],
                             "Metadata changed the first path or failed to reach the actor")
                    joins += 1
    _require(not execute_all or joins == candidates, "Missing object context replays")

    # The coverage layer can admit the two evidence classes separately.
    # In particular it must never fill the gaps between records by multiplication.
    spans = []
    for kind, ids in (("placement", placed_headers), ("subtypeZero", set(records) - placed_headers)):
        occupied = {(programs.snes(records[i]["address"]), p.width) for i in ids}
        spans.extend(dict(kind=kind, **s) for s in programs.intervals(image, occupied))
    spans.sort(key=lambda v: v["address"])
    _require(sum(s["length"] for s in spans) == len(records) * p.width, "Overlapping header rows")
    rows = sum("header" in path for path in placed)
    _require(covered + sum(len(w["events"]) for w in absent) == rows, "Missing stage joins")
    counts = dict(subtypeZero=_count(zero), placements=_count(placed),
                  distinctHeaders=len(records), fromPlacement=len(placed_headers),
                  placementMatches=covered, placementSetPairs=candidates,
                  headerBytes=len(records) * p.width, placementBytes=len(placed_headers) * p.width)
    route = dict(table=_at(p.table), width=p.width, slot=f"{p.slot:04X}", stage=f"{p.stage:04X}",
                 admit=_at(p.admit), scan=_at(p.scan), initializer=_at(p.entry),
                 reads=[dict(pc=asm.label(pc), field=field) for pc, field in p.readers],
                 metadata=list(map(asm.label, p.metadata)), stopBefore=asm.label(p.rtl))
    examples = {}
    if game == "X1":
        examples["child"] = _child(image, data, sections[12][2])
    if game == "X3":
        examples["explicit"] = _explicit(image, sections[1][2])
        route.update(explicit=_at(EXPLICIT), restore=_at(RESTORE))
    return dict(game=game, romSha1=asm.REVISIONS[game], path=route, counts=counts,
                unmatched=absent, overrides=aliases, disjoint=disjoint, examples=examples,
                headers=dict(sorted(records.items())), actors=actors, ranges=spans)


def render(reports):
    lines = [
        "# Which actor headers does the CPU actually read?", "",
        "Each [type 3 placement](../native-placements/README.md) enters a controlled first visit. "
        "A second series tries every [dispatch word](../native-dispatch/README.md) with subtype zero. "
        "The two series share the same byte accounting. Only the field reads observed inside a "
        "completed initializer qualify. The JSON records name the game, revision, stage, event "
        "indices, bridge, handler, exact JSL, effective header and matching resource sets.", "",
        "| Game | Placed events | Initializer | Returned earlier | Stopped | With a matching set | Event/set pairs |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for game, report in reports.items():
        counts = report["counts"]
        outcomes = counts["placements"]
        barriers = sum(n for k, n in outcomes.items() if ":" in k)
        lines.append(f"| [{game}]({game.lower()}.json) | {sum(outcomes.values())} | "
                     f"{outcomes['initialized']} | {outcomes['returned']} | {barriers} | "
                     f"{counts['placementMatches']} | {counts['placementSetPairs']:,} |")
    lines.extend([
        "",
        "| Game | Subtype-zero visits | Initializer | Distinct rows from placements | Extra rows | Placed bytes | Total bytes |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: |",
    ])
    for game, report in reports.items():
        counts = report["counts"]
        cold = counts["subtypeZero"]
        n = counts["fromPlacement"]
        lines.append(f"| {game} | {sum(cold.values())} | {cold['initialized']} | {n} | "
                     f"{counts['distinctHeaders'] - n} | {counts['placementBytes']} | {counts['headerBytes']} |")
    lines.extend([
        "",
        "The ranges tagged `placement` have at least one source event. `subtypeZero` ranges "
        "have only the synthetic witness. Both report bus address, unheadered file offset, length "
        "and SHA-256. Neither grants bytes for absent rows, extraction candidates or later flag "
        "lookups. Merge physical overlaps before adding these figures to any other coverage.", "",
        "## Calling convention and evidence boundary", "",
        "| Game | Event copy | Actor loop | D | DBR | Initializer | Table | File | Bytes/row |",
        "| --- | --- | --- | --- | --- | --- | --- | --- | ---: |",
    ])
    for game, p in PROFILES.items():
        lines.append(f"| {game} | `{asm.label(p.admit)}` | `{asm.label(p.scan)}` | `{p.slot:04X}` | "
                     f"`{p.table >> 16:02X}` | `{asm.label(p.entry)}` | `{asm.label(p.table)}` | "
                     f"`{asm.offset(p.table):06X}` | {p.width} |")
    lines.extend([
        "",
        "The event copy starts after selection, duplicate and free-slot checks. With D zero, M8, "
        "X16, DBR set to the event bank and X set to the empty first slot, it takes the event word "
        "at $18 and a marker at $14 ($FA02 + 5 × event index). It installs activity, integer "
        "X/Y, ID, subtype, backlink and the live marker. The test sets the numeric stage byte and "
        "selects the actor bank separately before the loop. The subtype-zero control skips this "
        "copy and starts at (128,96), stage zero. Unspecified WRAM starts clear.", "",
        "The loop selects D and dispatches with M8/X8. We check the indirect bridge through PBR "
        "and the actual handler before classifying a result. A return reaches the next slot check "
        "without a completed initializer. Probes stop before the initializer RTL, or earlier at "
        "the $2142 polls (X1 $80:8701, X2 $00:83B6, X3 $00:8410), the X2 $6B00,X wave sample "
        "at $05:87D9 or the unloaded X2 WRAM entries $7E:2683/$7E:2689. Those cases and later "
        "visits may reach additional headers.", "",
        "### What the caller receives", "",
        "* [X1](../native-code/x1/x1-actor-4b.md) and [X2](../native-code/x2/x2-service-00da22.md) "
        "double the decremented ID byte in +$0A. +$01 becomes 2, +$28 becomes 3 and only the low "
        "byte at +$30 clears. +$26 and +$27 survive. ASL sets C from bit 7 of ID minus one. "
        "V survives in the isolated calls.",
        "* [X3](../native-code/x3/x3-actor-hangerter.md) clears the whole +$30 word at $02:E15C. "
        "Entry $02:E158 takes A low instead of the ID and skips that clear. Both mask the high "
        "byte, compute 5 × (ID − 1) in 16 bits, save that word at $0000 and read the header with "
        "M8/X16. Offsets 2,3,4 supply contact, HP and receiver at +$26..28 before offsets 0,1. "
        "+$01 becomes 2 and +$10 clears. The tested offsets leave ADC carry and overflow clear.",
        "* All three clear words +$1A, +$1C, +$1E and copy offset 0 to assembly group +$16. "
        "Offset 1 is a resource key. The two long reads at $7F8200 + key and $7F8300 + key "
        "supply +$18 and +$11. The helper returns M8/X8 with X = key, A low = attribute, "
        "N/Z from the attribute and Y preserved. Callers can immediately overwrite these fields.",
        "",
        "## Linking headers to resource tasks", "",
        "For each reached row, `sets` lists the same-numbered stage's "
        "[object selectors](../native-object-programs/README.md) that write both runtime bytes "
        "for the key. The last record for each key wins. Tile = destination word shifted right "
        "four. Its low byte goes to $7F82xx, its high byte OR (adjustment >> 3) OR $20 to "
        "$7F83xx. The task forces $7F830A = 4 at the end, even on an empty list. A forced "
        "attribute alone cannot establish both bytes. X3 stage $0E follows the physical directory, "
        "the Vile-alive variant of 11.xlevel. JSON stage, ID, subtype, key, field and selector "
        "strings are hexadecimal. Event indices, coordinates, HP, contact and counts are decimal.", "",
        "Full replay runs the real task once per selected stage and set with the resource worker "
        "and wait boundary hooks from the object-program tests. It transfers only that task's "
        "final metadata into fresh actor memory and repeats every matching placement. Matching "
        "shows the set can supply the read. Establishing the live set, stale values from earlier "
        "tasks, camera chronology, visibility and pixel output still requires a scene trace.", "",
        "### X3 placements without a matching set", "",
        "| Stage | Event | Source | ID | Key | +$12 after each dispatch |",
        "| --- | ---: | --- | --- | --- | --- |",
    ])
    owners = {"3A": "3a", "2A": "2a", "3C": "3c", "40": "trapper", "5A": "5a"}
    for case in reports["X3"]["unmatched"]:
        actor = case["actor"]
        priority = " → ".join(f"`{v['+12']}`" for v in case["visits"])
        lines.append(f"| {case['stage']} | {case['events'][0]} | `{case['source']['address']}` | "
                     f"[{actor}](../native-code/x3/x3-actor-{owners[actor]}.md) | {case['key']} | {priority} |")
    lines.extend([
        "",
        "The five tests seed tile $59 and attribute $69 to expose writes even for key zero. "
        "The first four end the first dispatch at class $0C. Press Disposer ($5A) first ends "
        "with +$02 = 2 and class zero. Its second visit advances +$02 to 4, replaces the tile "
        "and attribute with $00 and $09, sets +$26/27 to $06/$00 and reaches class $0C. "
        "A separate [submission selector](../native-code/x3/x3-shared-02d5da.md) probe from "
        "$02:D663 at that class follows the pointer at $02:D678 to RTL $02:D68E with no writes. "
        "This checks the class in isolation. It does not establish which visits invoke the output "
        "pass or what a linked actor draws.", "",
        "## Cases where indexing by actor ID loses information", "",
        "[EnemyExtractorService.cs](../../../EnemyExtractor/EnemyExtractorService.cs) accepts "
        "IDs 1..106 and computes a row per ID from [RomImage.cs](../../../EnemyExtractor/RomImage.cs). "
        "Its nominal address appears as `extractorAddress`, with the $86 mirror for X2/X3. "
        "The following cases need caller context before those fields can describe a live slot.", "",
        "* **X1 $6A.** The nominal address $86:A6B6 begins the "
        "[board cursor X table](../native-code/x1/x1-shared-818000.md) read by $81:8050. "
        "The last X1 row proved here is $69 at $86:A6B4. The [two $68 creators]"
        "(../native-code/x1/x1-actor-6a.md) in stage $0C, events 0 and 4, run separately with "
        "set zero and cameras (0,960) and (0,1280). After setup and 100 phase-two visits each, "
        "the actor loop reaches child $0EA8 in the same pass. +$16 = $2C, +$18 = $00 and "
        "+$11 = $69/$29 come from the corresponding parent. The child reaches $88:D940 with "
        "descriptor $D802, contact 2, HP 2 and receiver 3 without calling $82:827D. This fixture "
        "runs one actor at a time until the spawn and omits display consumers. In X2, synthetic "
        "ID $6A calls $00:DA22 at $02:CC58 and reads $06:A41F.",
        "* **X3 $4B.** [Stage 01](../native-code/x3/x3-actor-4b.md) event 107 ($80) clears "
        "$7F:CD90 and retires. Events 108, 110 and 112 ($01,$02,$04) load A = $13 and call "
        "$02:E158 at $05:C399. The effective row is $06:E2E8, group $2C, key $2B. The nominal "
        "row $86:E400 contributes no observed read. The caller changes +$26/27/28 from "
        "$00/$0A/$0E to $08/$08/$0F before $05:C3AD. Its byte STZ changes a seeded +$30 "
        "word from $ABCD to $AB00.",
        "",
        "### X3 uses a shorter index when recovering flags", "",
        "A separate [reaction probe](../native-code/x3/x3-shared-02ddfe.md) runs $02:DEA3 for "
        "each placed ID with a completed header path. D below $1318 selects the slot ID and "
        "computes 5 × (ID − 1) modulo 256. It reads $06:E28F plus this byte and ORs "
        "$7F8300[key] AND $0E into +$11. D at or above $1318 copies +$10 to +$11 directly. "
        "PHP/PLP restores status. ID $34 still addresses $06:E38E. At $35 the offset wraps "
        "to four. The lookup now takes $67 from $06:E293 instead of the initializer's key $8A. "
        "For $4B recovery uses the slot ID even though initialization used $13.", "",
        "When keys differ, `restoreSets` gives selectors writing that attribute. `disjoint` "
        "lists cases in which both lists have entries but no shared selector. For example, "
        "[Hangerter](../native-code/x3/x3-actor-hangerter.md) at $3C:D32C, stage 01 event 61, "
        "takes key $49 from set $06. Recovery would read key $02, written by $00/$02/$05/$0B. "
        "This is a conditional helper result. A live hit reaching that path and any prior value "
        "of $7F8302 remain open. [Hangerter.cs](../../../XSharp.Enemies.X3/Enemies/Functional/Hangerter.cs) "
        "specifies HP 5, damage 1 and receiver 02, consistent with the initial fields. Its own "
        "collision pass still needs a separate behavioral comparison.", "",
        "## Reproduce", "",
        "Run `python -B tools/parity/native_actor_headers.py` to verify or add `--write` to regenerate. "
        "Use `--execute-all` to replay every matching event/set pair through the native metadata "
        "producer and actor. The files must be identical. "
        "`python -B tools/parity/test_native_actor_headers.py` checks the boundaries and regressions. "
        "No art, palette values or audio are exported.", "",
    ])
    return "\n".join(lines)


def documents(images, *, execute_all=False):
    reports = {g: describe(g, images[g], execute_all=execute_all) for g in PROFILES}
    files = {f"{g.lower()}.json": json.dumps(r, indent=2) + "\n" for g, r in reports.items()}
    files["README.md"] = render(reports)
    return files


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true", help="Regenerate the reports")
    parser.add_argument("--execute-all", action="store_true", help="Run every matching event/set pair")
    args = parser.parse_args()
    files = documents({g: asm.load_game(g) for g in PROFILES}, execute_all=args.execute_all)
    asm.verify(files, DEST, args.write)
    print("Verified type 3 actor headers, metadata joins and recovery probes.")
