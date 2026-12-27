"""Measure X1 terrain descriptor reads after original stores into the actor slot."""
import argparse
from hashlib import sha1
import json
from pathlib import Path

import annotated_routines as asm
import native_contact_watch as watch


DEST = asm.ROOT / "docs/parity/native-x1-terrain-boxes"
READER_NOTE = "x1-pool-f793-28"
# The key is LDY $20,X. Each tuple describes one absolute-indexed byte read.
# The middle wall probe selects either SBC or ADC for its horizontal extent.
GROUPS = {
    0x8491F7: ((0x8491F9, 6, "LDA"), (0x8491FD, 8, "SBC"), (0x849202, 5, "LDA")),
    0x849213: ((0x849215, 5, "LDA"), (0x849220, 7, "SBC")),
    0x84922A: ((0x84922C, 5, "LDA"), (0x849237, 7, "ADC")),
    0x84925B: ((0x84925D, 6, "LDA"), (0x849261, 8, "ADC"), (0x849266, 5, "LDA")),
    0x84927D: ((0x84927F, 5, "LDA"), (0x84928A, 7, "SBC")),
    0x849294: ((0x849296, 5, "LDA"), (0x8492A1, 7, "ADC")),
    0x8492B9: ((0x8492BB, 5, "LDA"), (0x8492CA, 7, "SBC"), (0x8492D0, 7, "ADC"), (0x8492D5, 6, "LDA")),
    0x8492DF: ((0x8492E1, 6, "LDA"), (0x8492E5, 8, "SBC"), (0x8492E9, 9, "ADC")),
    0x8492F3: ((0x8492F5, 6, "LDA"), (0x8492F9, 8, "ADC"), (0x8492FD, 9, "SBC")),
}
ACCESS = {pc: (load, offset, op) for load, group in GROUPS.items() for pc, offset, op in group}
READER = watch.Reader("X1", 0x86, min(GROUPS), max(GROUPS),
                      {pc: ("Y", (offset,)) for pc, (_, offset, _) in ACCESS.items()})
CASES = (
    "test_x1_bee_capacity.BeeCapacity.test_reserved_slots_change_the_floor_hit_before_retirement",
    "test_x1_bosspider.BosspiderRoute.test_each_child_moves_after_the_hold_before_owner_cleanup",
    "test_x1_carrier_readers.CarrierReaders.test_salvo_reads_projectile_speed_terrain_offsets_and_both_fuse_paths",
    "test_x1_mandrill_rush.RunningPunch.test_natural_room_first_punch_and_same_x_stationary_control",
    "test_x1_slimer_anchor.SlimerAnchor.test_actor_store_and_anchor_after_background_transition",
    "test_x1_terrain_rounds.BeeRounds.test_burst_word_to_terrain_on_the_first_movement_pass",
)
# Restrict each producer to its own reviewed instruction, base, slot class
# and scenario. A second observer of the same bytes is not another span.
ORIGINS = {
    0x828C8D: (0xC111, 2, "x1-actor-19", "Bomb Been"),
    0x828EAA: (0xC141, 5, "x1-pool-f793-0d", "Bee Blader round"),
    0x82B92D: (0xCC18, 0, "x1-shared-82bbd1", "Bee Blader approach"),
    0x82BAAF: (0xCC22, 0, "x1-shared-82bbd1", "Bee Blader wreck"),
    0x82E60F: (0xDA27, 0, "x1-event-1b", "Deck"),
    0x84AEF3: (0xC4CB, 4, "x1-actor-03", "Thunder Slimer"),
    0x8881BC: (0xC3D7, 1, "x1-bosspider", "Bosspider child"),
    0x889C41: (0xCFB8, 3, "x1-shared-889bee", "Spark Mandrill landing"),
    0x88A0DF: (0xCFD1, 3, "x1-shared-88a068", "Spark Mandrill dash"),
}


def _producer(p, target):
    """Credit only adjacent literal loads and direct-page word stores."""
    if len(p.trace) < 2:
        return "unresolved", 0, 0
    source, store = p.trace[-2:]
    if source + 3 == store:
        raw = asm.read(p.image, source, 5)
        if int.from_bytes(raw[1:3], "little") == target:
            if ((raw[0] == 0xA9 and p.m == 16 and raw[3:] == b"\x85\x20") or
                    (raw[0] == 0xA2 and p.ix == 16 and raw[3:] == b"\x86\x20")):
                return "immediate", source, store
    return "unresolved", 0, store


class TerrainReads(watch.Observation):
    def __init__(self, image):
        super().__init__(image, READER, _producer, CASES)

    def observe(self, p, addr):
        pc = p.trace[-1]
        if pc not in GROUPS and pc not in ACCESS:
            return
        if pc in GROUPS:
            p._contact_slots.pop("Y", None)
        if (p.db, p.d, p.m, p.ix) != (0x86, 0, 8, 16) or p.x > 0x1FDE:
            return
        slot = p.x
        key = slot + 0x20
        if pc in GROUPS:
            byte = watch._key(addr)
            if byte == key:
                p._contact_slots.clear()
                p._contact_slots["low"] = (slot, pc)
            elif byte == key+1 and p._contact_slots.pop("low", None) == (slot, pc):
                p._contact_slots["Y"] = (slot, pc)
            return
        load, offset, _ = ACCESS[pc]
        if p._contact_slots.get("Y") != (slot, load) or p.y < 0x8000:
            return
        if addr != 0x860000 + p.y + offset:
            raise ValueError("Unexpected terrain operand address")
        retained = p._contact_stores.get(key)
        if retained and retained[0] == p.y:
            _, kind, source, store = retained
        else:
            kind, source, store = "input", 0, 0
        self.hits[self.case, slot, p.y, kind, source, store][pc] += 1

    def rows(self):
        rows = []
        for key, counts in sorted(self.hits.items()):
            case, slot, base, origin, source, store = key
            rows.append(dict(test=case, slot=f"{slot:04X}", at=f"86{base:04X}", origin=origin,
                             source=f"{source:06X}" if source else None, store=f"{store:06X}" if store else None,
                             reads={f"{pc:06X}": n for pc, n in sorted(counts.items())}))
        return rows


def replay_witnesses(image):
    """Cached entrance probes must be rebuilt inside their first named test."""
    import test_x1_bee_capacity as bee
    import test_x1_boss_victory as bosses
    import test_x1_bosspider as spider

    bee._opening.cache_clear()
    bosses._opening.cache_clear()
    spider._path.cache_clear()
    return TerrainReads(image).execute()


def _instructions(image):
    code = watch.instructions(image, "X1", READER_NOTE, set(GROUPS) | set(ACCESS))
    for pc, op in code.items():
        if (op.m, op.x) != (8, 16):
            raise ValueError("Unexpected terrain reader width")
        if pc in GROUPS:
            valid = op.mnemonic == "LDY" and op.operand == "$20,X"
        else:
            _, field, operation = ACCESS[pc]
            valid = op.mnemonic == operation and op.operand == f"${field:04X},Y"
        if not valid:
            raise ValueError("Unexpected terrain reader addressing")
    return code


def _validate_store(image, row):
    pc = asm.address(row["store"])
    if pc not in ORIGINS:
        raise ValueError("Unreviewed terrain producer")
    base, case, owner, _ = ORIGINS[pc]
    slot = int(row["slot"], 16)
    if row["test"] != CASES[case] or row["at"] != f"86{base:04X}" or row["source"] != f"{pc-3:06X}":
        raise ValueError("Unexpected terrain producer context")
    if base in (0xC111, 0xC141, 0xC3D7):
        valid = slot in range(0x1428, 0x1628, 64)
    else:
        valid = slot == (0x1628 if base == 0xDA27 else 0x0E68)
    if not valid:
        raise ValueError("Unexpected terrain slot")
    code = watch.instructions(image, "X1", owner, {pc-3, pc})
    load, store = code[pc-3], code[pc]
    if ((load.mnemonic, load.operand, load.m) != ("LDA", f"#${base:04X}", 16)
            or (store.mnemonic, store.operand, store.m) != ("STA", "$20", 16)):
        raise ValueError("Missing literal and word store")
    return pc, base


def _counts(reads):
    """Check that every reported path is complete, including its secondary probes."""
    if (not reads or not set(reads) <= {f"{pc:06X}" for pc in ACCESS}
            or any(type(n) is not int or n < 1 for n in reads.values())):
        raise ValueError("Unexpected terrain reader or count")
    n = {int(pc, 16): count for pc, count in reads.items()}
    totals = []
    for load, group in GROUPS.items():
        seq = [n.get(pc, 0) for pc, _, _ in group]
        if load == 0x8492B9:
            seq = [seq[0], seq[1]+seq[2], seq[3]]
        if len(set(seq)) != 1:
            raise ValueError("Incomplete terrain operand group")
        totals.append(seq[0])
    for i in range(0, len(totals), 3):
        a, b, c = totals[i:i+3]
        if not a >= b >= c:
            raise ValueError("Secondary terrain probe precedes its primary")
    return dict(ceiling=totals[:3], floor=totals[3:6], side=totals[6:])


def _spans(image, base, row, code):
    """Use only fields of one observed slot. A missing width can split the receipt."""
    fields = {}
    for key in sorted(row["reads"]):
        pc = int(key, 16)
        fields.setdefault(ACCESS[pc][1], key)
    spans = []
    for field in sorted(fields):
        if not spans or spans[-1][-1] + 1 != field:
            spans.append([])
        spans[-1].append(field)
    result = []
    for run in spans:
        uses = [fields[k] for k in run]
        table = dict(at=f"86{run[0]:04X}", firstIndex=base, count=1, stride=len(run))
        if len(run) == 1:
            table["use"] = uses[0]
        else:
            table["uses"] = uses
        bus, readers, receipt = asm.table_footprint(image, table, code)
        if bus != 0x860000 + base + run[0] or [size for _, size in readers] != [1]*len(run):
            raise ValueError("Unexpected terrain byte interval")
        result.append(dict(receipt, fileOffset=f"{asm.offset(bus):06X}", kind="terrainBox", uses=uses))
    return result


def hashes():
    from importlib.util import find_spec
    names = {case.split(".")[0] for case in CASES}
    names.update(("native_probe", "native_contact_watch", "annotated_routines", "test_x1_boss_victory",
                  "test_x1_bomb_slot_order", "test_x1_plant_pages", "test_x1_pool_transfers",
                  "test_x1_stage_admission", "test_x1_bank82_successors", "test_x1_bank83_riders",
                  "test_x1_bank83_weapons", "native_checkpoints", "native_object_programs", "native_placements"))
    paths = [Path(find_spec(name).origin) for name in sorted(names)] + [Path(__file__)]
    return {file.name: asm.source_sha256(file) for file in paths}


def report(image, evidence):
    if sha1(image).hexdigest() != asm.REVISIONS["X1"]:
        raise ValueError("Unexpected X1 revision")
    if {r["test"] for r in evidence} != set(CASES):
        raise ValueError("Unexpected terrain replay test set")
    code = _instructions(image)
    groups, seen, controls = {}, set(), []
    for i, row in enumerate(evidence):
        paths = _counts(row["reads"])
        key = tuple(row[k] for k in ("test", "slot", "at", "origin", "source", "store"))
        if key in seen:
            raise ValueError("Duplicate terrain witness")
        seen.add(key)
        if row["slot"] == "0BA8":
            if key != (CASES[4], "0BA8", "86A552", "immediate", "8182FD", "818300"):
                raise ValueError("Unexpected player control")
            controls.append(i)
            continue
        if row["origin"] != "immediate":
            raise ValueError("Untraced terrain input cannot support the recorded span")
        pc, base = _validate_store(image, row)
        _, _, owner, role = ORIGINS[pc]
        item = groups.setdefault(pc, dict(base=f"86{base:04X}", role=role, owner=owner, store=row["store"],
                                         witnesses=[], ceiling=[0]*3, floor=[0]*3, side=[0]*3))
        item["witnesses"].append(i)
        for family, values in paths.items():
            for j, n in enumerate(values):
                item[family][j] += n
    if groups.keys() != ORIGINS.keys() or len(controls) != 1:
        raise ValueError("Missing terrain producer")
    intervals, offsets, boxes = [], set(), []
    for item in sorted(groups.values(), key=lambda r: r["base"]):
        ids = item["witnesses"]
        by_row = {i: {ACCESS[int(k, 16)][1] for k in evidence[i]["reads"]} for i in ids}
        fields = set().union(*by_row.values())
        full = next((i for i in ids if by_row[i] == fields), None)
        if full is None:
            raise ValueError("No single slot proves the full terrain span")
        base = int(item["base"][2:], 16)
        item.update(fields=sorted(fields), example=full)
        spans = _spans(image, base, evidence[full], code)
        for span in spans:
            start = int(span["fileOffset"], 16)
            covered = set(range(start, start+span["length"]))
            if not offsets.isdisjoint(covered):
                raise ValueError("Unexpected overlap within terrain receipts")
            offsets |= covered
            intervals.append(span)
        boxes.append(item)
    return dict(game="X1", romSha1=asm.REVISIONS["X1"], tests=len(CASES), hashes=hashes(),
                reader=READER_NOTE, distinctBytes=len(offsets), descriptorCount=len(boxes),
                controls=controls, ranges=intervals, boxes=boxes, witnesses=evidence)


def recorded(image):
    previous = json.loads((DEST / "x1.json").read_text(encoding="utf-8"))
    if previous["hashes"] != hashes():
        raise ValueError("Terrain replay sources changed. Rerun with --replay.")
    return report(image, previous["witnesses"])


def documents(data):
    lines = [
        "# X1 terrain shapes behind actor contact pointers", "",
        f"{data['tests']} controller tests link {data['descriptorCount']} literal stores to "
        f"{data['distinctBytes']} distinct physical bytes used by the terrain service. The "
        "separate [contact comparison](../native-x1-contact-boxes/README.md) follows the "
        "rectangle at the same pointer. The two uses can overlap other records. Count the "
        "union of physical offsets across reports.", "",
        "Every reported range requires the original word store to slot +$20, both bytes "
        "of a subsequent LDY $20,X and a matching field fetch in the same test with "
        "D zero, DBR $86, M8 and X16. One slot must witness every credited field. "
        "A fixture overwrite of either pointer byte discards the original store, even "
        "when the new value is identical. The player control and untraced inputs receive "
        "no byte credit. No terrain instruction in these groups reads descriptor +4.", "",
        "| Case | Pointer | Producer | Terrain bytes | Ceiling | Floor | Side |",
        "| --- | --- | --- | --- | --- | --- | --- |",
    ]

    def visits(item, kind):
        return " / ".join(str(n) for n in item[kind])

    for box in data["boxes"]:
        label = f"[{box['role']}](../native-code/x1/{box['owner']}.md)"
        start = int(box["base"], 16)
        fields = box["fields"]
        spans = f"{asm.label(start+fields[0])}–{(start+fields[-1]) & 65535:04X}"
        lines.append(f"| {label} | {asm.label(start)} | {asm.label(int(box['store'], 16))} | "
                     f"{spans} | {visits(box, 'ceiling')} | {visits(box, 'floor')} | {visits(box, 'side')} |")
    lines.extend([
        "", "Each triple counts the center, first edge and second edge. An earlier solid "
        "sample can suppress later calls. Counts include controlled variations of a test "
        "and cannot be interpreted as elapsed game frames.", "",
        "## Operand order", "",
        "The [reviewed readers](../native-code/x1/x1-pool-f793-28.md) use +5 and +6 "
        "as center offsets, +7 and +8 as half-extents, and +9 as a vertical inset. "
        "Bit 6 of slot +$11 negates the horizontal center in byte arithmetic. "
        "The ceiling reads center Y minus height at $84:91F9 and $84:91FD. The floor "
        "adds height at $84:9261. Both test the center X before subtracting and adding "
        "width. A side probe at $84:92B9 picks the width operation by the sign of "
        "the low displacement byte. It tries center Y, then Y − height + inset, then "
        "Y + height − inset. The catalog credits the inset only if that read occurred.", "",
        "The [Spark Mandrill dash](../native-code/x1/x1-shared-88a068.md) illustrates "
        "the overlap. $88:A0DF stores $CFD1, so the side samples read $86:CFD6..CFDA. "
        "Then $88:A104 installs $CFD6 for the fist. Its first four bytes coincide with "
        "the first four terrain bytes from the preceding descriptor. The fifth is an "
        "inset in the terrain pass. The regular contact comparison does not read it.", "",
        "The [Bee Blader round](../native-code/x1/x1-pool-f793-0d.md) initializes "
        "one pass after allocation. Its first move checks player contact at the "
        "uncorrected position, then the wall and floor. A distinct missile control "
        "runs all twelve acceleration steps without the terrain service. The missile "
        "descriptor adds no terrain bytes.", "",
        "## Reproduction", "",
        "The ordinary check redecodes the instructions and verifies recorded counts "
        "and source hashes. Replay uses the named tests and immutable X1 USA image. "
        "The initial poses, stage and synthetic controls are documented in each test. "
        "Use XSHARP_TEST_ROM_X1 for the approved cartridge.", "",
        "~~~sh",
        "python -B tools/parity/native_x1_terrain_boxes.py",
        "python -B tools/parity/native_x1_terrain_boxes.py --replay",
        "python -B -m unittest discover -s tools/parity -p test_native_x1_terrain_boxes.py",
        "~~~", "",
    ])
    return {"README.md": "\n".join(lines), "x1.json": json.dumps(data, indent=2)+"\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--replay", action="store_true", help="Repeat the six observed tests")
    parser.add_argument("--write", action="store_true", help="Replay and replace the two generated files")
    args = parser.parse_args()
    image = asm.load_game("X1")
    data = report(image, replay_witnesses(image)) if args.replay or args.write else recorded(image)
    asm.verify(documents(data), DEST, args.write)
    print(f"Verified {data['descriptorCount']} X1 terrain descriptors and {data['distinctBytes']} bytes.")


if __name__ == "__main__":
    main()
