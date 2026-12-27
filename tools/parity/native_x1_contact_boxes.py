"""Receipts for X1 contact descriptors observed from an executed store through the rectangle check."""
import argparse
from collections import defaultdict
from hashlib import sha1
import json
from pathlib import Path
import unittest
from unittest.mock import patch

import annotated_routines as asm
from native_probe import Probe


DEST = asm.ROOT / "docs/parity/native-x1-contact-boxes"
CASES = (
    "test_x1_anglerge_window.AnglergeWindow.test_middle_part_is_scanned_before_its_parent_and_can_cancel_the_window",
    "test_x1_bank81_actors.Bank81Actors.test_stun_inclusive_edges_before_device_boundary_and_previous_visibility",
    "test_x1_bank81_effects.PickupTests.test_inclusive_contact_and_heart_reward_begin_on_the_same_visit",
    "test_x1_bank82_successors.Bank82Tests.test_all_five_single_slabs_release_with_byte_indexes",
    "test_x1_bank83_riders.Bank83RidersTests.test_rescue_weapon_then_armor_then_ally_to_boarding",
    "test_x1_bank83_weapons.WeaponVisits.test_ordinary_overlap_on_17_only_reaches_catch_on_18",
    "test_x1_banks07_08.X1Banks07And08.test_8e4f_markers_select_actual_contact_shapes_and_third_attempt_skips_aim",
    "test_x1_banks07_08.X1Banks07And08.test_9e3f_conversion_skips_one_tick_only_and_requires_first_matching_contact",
    "test_x1_boss_victory.BossVictory.test_all_rematch_commands_and_distinct_releases",
    "test_x1_bosspider.BosspiderHit.test_color_expansion_publisher_and_terminal_player_order",
    "test_x1_bosspider.BosspiderRoute.test_each_child_moves_after_the_hold_before_owner_cleanup",
    "test_x1_carrier_readers.CarrierReaders.test_three_rectangle_stores_from_original_body_and_its_own_child",
    "test_x1_control_transfers.X1ControlTransfers.test_bccd_restores_hitbox_on_both_inclusive_boundary_paths",
    "test_x1_control_transfers.X1ControlTransfers.test_c533_old_position_contact_precedes_history_and_transport",
    "test_x1_fortress_69.Fortress69.test_actor_handoff_and_hud_release_without_a_stage_clear",
    "test_x1_fortress_victory.FortressVictory.test_drex_leading_child_advances_owner_on_the_hit_scan",
    "test_x1_fortress_victory.FortressVictory.test_wall_clamp_equality_and_independent_wide_contact",
    "test_x1_mandrill_rush.RunningPunch.test_punch_box_edges_with_mirrored_offsets",
    "test_x1_mole_borer.MoleBorerVisits.test_idle_drill_only_lethal_hit_selects_ordinary_fall",
    "test_x1_rt55j.RT55JTests.test_both_guard_and_body_sweeps_with_inclusive_descriptor_edges",
    "test_x1_sigma_handoff.SigmaHandoff.test_weapon_row_and_launch_contact_gate",
)
# Short indexed reads at $84:9C0E. Each tuple gives the object index register and bytes fetched.
READS = {
    0x849C4E: ("X", (2,)), 0x849C52: ("Y", (2,)),
    0x849C59: ("X", (3,)), 0x849C5D: ("Y", (3,)),
    0x849C80: ("X", (0, 1)), 0x849C66: ("Y", (0, 1)),
    0x849CCE: ("X", (1, 2)), 0x849CBC: ("Y", (1, 2)),
}
ORIGINS = {
    0x81A244: "x1-pool-f6a5-00",
    0x81A5E4: "x1-actor-scrap-robo",
    0x81A659: "x1-shared-81a60e",
    0x81B422: "x1-shared-81b3f9",
    0x81B654: "x1-chill-penguin",
    0x81CC17: "x1-shared-81cc0c",
    0x81CC28: "x1-shared-81cc0c",
    0x81E4EF: "x1-shared-81e4cd",
    0x81E9BE: "x1-shared-81e998",
    0x8283F4: "x1-boomerang-cutter",
    0x828C8D: "x1-actor-19",
    0x828D8A: "x1-actor-19",
    0x829FA7: "x1-actor-19",
    0x82AE2F: "x1-actor-21",
    0x82BCE3: "x1-shared-82bca9",
    0x82C3D7: "x1-shared-82c533",
    0x82DBC4: "x1-shared-82de86",
    0x82E36E: "x1-shared-82e3ff",
    0x82E765: "x1-pool-f336-09",
    0x82E79C: "x1-pool-f336-09",
    0x82E7A5: "x1-pool-f336-09",
    0x82EAE1: "x1-pool-f336-0a",
    0x8389EB: "x1-pool-f6a5-02",
    0x83BF8F: "x1-actor-mole-borer",
    0x83BFFD: "x1-actor-mole-borer",
    0x83CF9E: "x1-actor-scrap-robo",
    0x879C49: "x1-event-1c",
    0x879C53: "x1-event-1c",
    0x8881BC: "x1-bosspider",
    0x88872D: "x1-sting-chameleon",
    0x888E58: "x1-shared-888e4f",
    0x888E6B: "x1-shared-888e4f",
    0x888E7E: "x1-shared-888e4f",
    0x888E91: "x1-shared-888e4f",
    0x888EAD: "x1-shared-888ea4",
    0x889DA1: "x1-spark-mandrill",
    0x88A127: "x1-shared-88a068",
    0x88B5B1: "x1-rangda-bangda",
    0x88BF83: "x1-actor-62",
    0x88C33B: "x1-actor-62",
    0x88CBD6: "x1-actor-65",
    0x88DB05: "x1-pool-f793-2e",
}
ELIGIBLE = ("immediate", "sum", "branch")


def _key(addr):
    """Only the ordinary low-WRAM window can hold a tracked direct-page pointer."""
    lo = addr & 0xFFFF
    bank = addr >> 16
    return lo if lo < 0x2000 and (bank == 0x7E or bank & 127 < 64) else None


def _forget(p, addr, size):
    if not getattr(p, "_contact_stores", None):
        return
    for offset in range(size):
        key = _key(addr + offset)
        if key is not None:
            p._contact_stores.pop(key, None)
            p._contact_stores.pop(key - 1, None)


def _producer(p, target):
    """Accept a direct short-DP STA/STX at +$20 with an explicit ROM source.

    ADC is accepted only at a measured zero net displacement from its immediate base.
    The health item branch selects a preloaded X and is the one non-adjacent witness.
    A restored pointer is intentionally outside this test.
    """
    if len(p.trace) < 2:
        return "unresolved", 0, 0
    source, store = p.trace[-2:]
    if store not in ORIGINS:
        return "unresolved", 0, store
    # The producer PCs and widths are reviewed independently of the run-time pointer.
    if store == 0x82E36E and p.trace[-5:] == [0x82E362, 0x82E365, 0x82E367, 0x82E369, 0x82E36E]:
        if target == 0xD8A5 and p.ix == 16:
            return "branch", 0x82E362, store
    if source + 3 != store:
        return "unresolved", 0, store
    raw = asm.read(p.image, source, 5)
    if int.from_bytes(raw[1:3], "little") == target:
        if p.m == 16 and raw[3:] == b"\x85\x20" and raw[0] in (0xA9, 0x69):
            return ("immediate" if raw[0] == 0xA9 else "sum"), source, store
        if p.ix == 16 and raw[3:] == b"\x86\x20" and raw[0] == 0xA2:
            return "immediate", source, store
    return "unresolved", 0, store


class ContactReceipts(unittest.TestResult):
    """Record only CPU reads made inside named tests against the pinned immutable image."""
    def __init__(self, image):
        super().__init__()
        self.image = image
        self.case = None
        self.hits = defaultdict(lambda: defaultdict(int))

    def startTest(self, test):
        super().startTest(test)
        self.case = test.id()

    def stopTest(self, test):
        self.case = None
        super().stopTest(test)

    def begin(self, p):
        p._record_contact = bool(self.case and isinstance(p.image, bytes) and p.image == self.image)
        if not p._record_contact or getattr(p, "_contact_case", None) != self.case:
            p._contact_stores = {}
        p._contact_case = self.case
        p._contact_slots = {}

    def observe(self, p, addr):
        pc = p.trace[-1]
        if pc in (0x849C47, 0x849C44):
            # Before PHD / PLD, local D and the original X identify the records.
            role, slot = ("X", p.d) if pc == 0x849C47 else ("Y", p.x)
            if _key(addr) == slot + 0x20:
                p._contact_slots[role] = slot
            return
        if pc not in READS or p.db != 0x86 or p.ix != 16 or p.d != 0:
            return
        role, offsets = READS[pc]
        pointer = p.x if role == "X" else p.y
        slot = p._contact_slots.get(role)
        if slot is None or pointer < 0x8000:
            return
        offset = addr - (0x860000 + pointer)
        if offset not in offsets or p.m != 8 * len(offsets):
            raise ValueError("Unexpected rectangle operand or width")
        retained = p._contact_stores.get(slot + 0x20)
        if not retained or retained[0] != pointer:
            kind, source, store = "input", 0, 0
        else:
            _, kind, source, store = retained
        self.hits[self.case, role, slot, pointer, kind, source, store][pc, offset] += 1

    def execute(self, names=CASES):
        suite = unittest.defaultTestLoader.loadTestsFromNames(list(names))
        original_run, original_write, original_put, original_byte = Probe.run, Probe._write, Probe.put, Probe.byte

        def run(p, *args, **kwargs):
            self.begin(p)
            try:
                return original_run(p, *args, **kwargs)
            finally:
                p._record_contact = False

        def put(p, addr, value, size=1):
            result = original_put(p, addr, value, size)
            _forget(p, addr, size)
            return result

        def write(p, addr, value, bits):
            result = original_write(p, addr, value, bits)
            if addr & 0xFFFF < 0x2000:
                _forget(p, addr, bits // 8)
                if bits == 16 and value & 0x8000 and _key(addr) == p.d + 0x20 and getattr(p, "_record_contact", False):
                    target = value & 0xFFFF
                    p._contact_stores[p.d + 0x20] = (target, *_producer(p, target))
            return result

        def byte(p, addr):
            value = original_byte(p, addr)
            if getattr(p, "_record_contact", False) and p.trace and 0x849C44 <= p.trace[-1] <= 0x849CCE:
                self.observe(p, addr)
            return value

        with patch.object(Probe, "put", put), patch.object(Probe, "_write", write), \
                patch.object(Probe, "byte", byte), patch.object(Probe, "run", run):
            suite.run(self)
        if (not self.wasSuccessful() or self.skipped or self.expectedFailures or not self.testsRun
                or self.testsRun != len(names)):
            raise ValueError(f"Incomplete contact replay {self.errors} {self.failures} {self.skipped}")
        return self.rows()

    def rows(self):
        result = []
        for key, raw in sorted(self.hits.items()):
            case, role, slot, pointer, kind, source, store = key
            counts = {}
            for pc, (target, offsets) in READS.items():
                if target != role:
                    continue
                values = {raw[pc, i] for i in offsets}
                if len(values) != 1:
                    raise ValueError("Partial word fetch in a rectangle test")
                counts[f"{pc:06X}"] = values.pop()
            result.append(dict(test=case, index=role, slot=f"{slot:04X}", at=f"86{pointer:04X}", origin=kind,
                               source=f"{source:06X}" if source else None, store=f"{store:06X}" if store else None,
                               reads=counts))
        return result


def hashes():
    base = asm.ROOT / "tools/parity"
    names = {"native_probe", "test_x1_anglerge", *(case.split(".")[0] for case in CASES)}
    files = [base / f"{name}.py" for name in sorted(names)] + [Path(__file__)]
    return {p.name: asm.source_sha256(p) for p in files}


def _instructions(image, name, targets):
    note = asm.read_note(asm.ROOT / f"tools/parity/native_notes/{name}.json")
    found = {}
    for block in note["blocks"]:
        start = asm.address(block["at"])
        if start > max(targets) or start + 4 * block["count"] <= min(targets):
            continue
        for op in asm.walk(image, start, block["count"], block["m"], block["x"], block["notes"]):
            if op.bus in targets:
                found[op.bus] = op
    if found.keys() != targets or note["id"] != name or note["game"] != "X1":
        raise ValueError(f"Missing canonical producer or consumer instructions in {name}")
    return found


def _validate_store(image, entry):
    load, store = asm.address(entry["source"]), asm.address(entry["store"])
    if store not in ORIGINS:
        raise ValueError("Unreviewed pointer producer")
    label = ORIGINS[store]
    targets = {load, store}
    if entry["origin"] == "branch":
        targets |= {0x82E365, 0x82E367, 0x82E369}
    code = _instructions(image, label, targets)
    src, dest = code[load], code[store]
    if len(src.raw) != 3 or (int.from_bytes(src.raw[1:], "little") | 0x860000) != asm.address(entry["at"]):
        raise ValueError(f"Unexpected immediate descriptor base in {label}")
    if (not src.operand.startswith("#") or (src.mnemonic, dest.mnemonic) not in (("LDX", "STX"), ("LDA", "STA"), ("ADC", "STA"))
            or dest.operand != "$20" or (dest.x if dest.mnemonic == "STX" else dest.m) != 16):
        raise ValueError("Expected a word producer followed by a direct page pointer store")
    if entry["origin"] == "branch":
        if ((load, store) != (0x82E362, 0x82E36E)
                or [(code[k].mnemonic, code[k].operand) for k in (0x82E365, 0x82E367, 0x82E369)] !=
                [("LDA", "$0B"), ("AND", "#$7F"), ("BEQ", "$82:E36E")]):
            raise ValueError("Unrecognized branch carrying the preloaded health selector")
    elif load + 3 != store or (src.mnemonic == "ADC") != (entry["origin"] == "sum"):
        raise ValueError("Unmatched adjacent pointer producer")
    return label


def _counts(measurement):
    role = measurement["index"]
    fields = {f"{pc:06X}": indexes for pc, (r, indexes) in READS.items() if r == role}
    counts = measurement["reads"]
    if role not in ("X", "Y") or counts.keys() != fields.keys() or any(type(c) is not int for c in counts.values()):
        raise ValueError("Unexpected rectangle role, count type or instruction")
    x = counts["849C80" if role == "X" else "849C66"]
    y = counts["849CCE" if role == "X" else "849CBC"]
    if x <= 0 or not 0 <= y <= x or any(counts[k] != x for k, offsets in fields.items() if len(offsets) == 1):
        raise ValueError("Incomplete receipt at extent or offset operand")
    return x, y


def _receipt(image, role, base, instructions):
    pcs = ("849C80", "849C4E", "849C59") if role == "X" else ("849C66", "849C52", "849C5D")
    group = dict(at="860000", uses=list(pcs), firstIndex=base & 65535, count=1, stride=4)
    address, readers, span = asm.table_footprint(image, group, instructions)
    if address != base or [size for _, size in readers] != [2, 1, 1]:
        raise ValueError("Unexpected physical descriptor interval")
    return dict(span, fileOffset=f"{asm.offset(base):06X}", kind="contactBox")


def report(image, evidence):
    """Validate named runs and assemble unique physical spans. Never credit the synthetic controls."""
    if sha1(image).hexdigest() != asm.REVISIONS["X1"]:
        raise ValueError("Contact receipts require the reviewed X1 revision")
    if {row["test"] for row in evidence} != set(CASES):
        raise ValueError("Unexpected contact witness set")
    instructions = _instructions(image, "x1-drop-motion", set(READS))
    for pc, (role, offsets) in READS.items():
        op = instructions[pc]
        if (op.operand, op.m, op.x) != (f"${offsets[0]:04X},{role}", 8 * len(offsets), 16):
            raise ValueError("Rectangle addressing changed")
    groups, sources, controls = {}, set(), []
    seen = set()
    for row_id, entry in enumerate(evidence):
        slot = int(entry["slot"], 16)
        if not 0 <= slot <= 0x1FDE or slot & 63 != 0x28 or not 0x868000 <= asm.address(entry["at"]) <= 0x86FFFC:
            raise ValueError("Expected an aligned X1 slot and a full bank-$86 descriptor")
        x, y = _counts(entry)
        kind = entry["origin"]
        if kind not in (*ELIGIBLE, "input", "unresolved"):
            raise ValueError("Unknown provenance class")
        if kind not in ELIGIBLE:
            if entry["source"] is not None or (kind == "input" and entry["store"] is not None):
                raise ValueError("Unexpected source for a control")
            controls.append(row_id)
            continue
        tag = tuple(entry[k] for k in ("test", "slot", "index", "at", "store", "source"))
        if tag in seen:
            raise ValueError("Duplicate contact witness")
        seen.add(tag)
        owner = _validate_store(image, entry)
        sources.add(asm.address(entry["store"]))
        bus = asm.address(entry["at"])
        dx, dy, w, h = asm.read(image, bus, 4)
        sample = groups.setdefault(bus, dict(
            at=entry["at"], x=(dx ^ 128) - 128, y=(dy ^ 128) - 128, halfWidth=w, halfHeight=h,
            calls=0, vertical=0, owner=owner, witnesses=[]))
        if owner != sample["owner"]:
            raise ValueError("Inconsistent contact owner")
        sample["calls"] += x
        sample["vertical"] += y
        sample["witnesses"].append(row_id)
    if sources != set(ORIGINS):
        raise ValueError("Missing contact producer")
    boxes, ranges, offsets = [], [], set()
    for addr, sample in sorted(groups.items()):
        boxes.append(sample)
        role = evidence[sample["witnesses"][0]]["index"]
        receipt = _receipt(image, role, addr, instructions)
        start = asm.offset(addr)
        span = set(range(start, start + receipt["length"]))
        if not offsets.isdisjoint(span):
            raise ValueError("Overlapping data ranges must be reconciled before counting")
        offsets |= span
        ranges.append(receipt)
    return dict(game="X1", romSha1=asm.REVISIONS["X1"], tests=len(CASES), hashes=hashes(),
                distinctBytes=len(offsets),
                descriptorCount=len(boxes), producerCount=len(sources), controls=controls,
                ranges=ranges, boxes=boxes, witnesses=evidence)


def replay(image):
    """Run the selected controller tests and require a complete, successful suite."""
    return report(image, ContactReceipts(image).execute())


def recorded(image):
    previous = json.loads((DEST / "x1.json").read_text(encoding="utf-8"))
    if previous["hashes"] != hashes():
        raise ValueError("Probe or witness sources changed. Rerun the contact replay.")
    return report(image, previous["witnesses"])


def documents(data):
    rows = data["witnesses"]
    x = sum(b["calls"] for b in data["boxes"])
    y = sum(b["vertical"] for b in data["boxes"])
    partial = [b["at"] for b in data["boxes"] if not b["vertical"]]
    lines = [
        "# X1 contact descriptors with observed producers", "",
        f"{data['tests']} existing cartridge tests connect {data['producerCount']} store sites to "
        f"{data['descriptorCount']} distinct rectangles, covering {data['distinctBytes']} unique "
        "headerless file bytes in this catalog. Overlaps with other reports require a set union. "
        "A selected pointer alone gives no credit. The probe observes both its producer and the "
        "effective bank-$86 reads in the same test and slot.",
        "",
        "## Evidence and limits", "",
        "The ordinary caller enters [the rectangle comparator](../native-code/x1/x1-drop-motion.md) "
        "at `$84:9C0E` with byte A, word indices and the active object in D. Before switching to "
        "D=0, the routine reloads the peer pointer at `$84:9C44` and the local pointer at "
        "`$84:9C47`. In the table, X denotes the local object and Y the peer after those loads. "
        "A pair can therefore yield two observations. A game test supplies the initial state, "
        "including positions, marker bits or phase numbers. The observed instructions establish "
        "what each selected controller reads under those conditions.",
        "",
        "A credited pointer last came from an executed word STA or STX at +$20. Most use a word "
        "immediate. Four actor paths use ADC, with zero net displacement from the immediate base "
        "in these trials. This proves the selected record only. The health path at `$82:E362` "
        "preloads $D8A5 into X, then either branches directly to the store or replaces X with "
        "$D89B. An overlapping fixture write invalidates the producer, including writes through "
        "a WRAM mirror and writes of the same value. A PLX and store restoring a saved pointer "
        "does not qualify as an immediate origin.",
        "",
        f"All {x} credited object observations fetched offsets +2 and +3 as half extents, "
        "and +0 and +1 together as a word. Each horizontal check uses the low byte as a signed center offset, "
        "reflected when bit six of +$11 is set. The carry test includes the coincident edge. "
        f"The separate vertical center check executed {y} times. A horizontal miss skips it. "
        "The second byte still participates in the physical read, but the first word load masks "
        "it off. The following rows never reached that vertical check under their credited "
        f"producer in the selected trials — {', '.join(f'`${a[2:]}`' for a in partial)}. "
        "An independent axis sweep uses injected pointers to test both edges, with no additional "
        "byte credit. X2 and X3 controls are described in the comparator note.",
        "",
        "Each table row covers exactly four bytes. The producer column names the immediate load "
        "or addition followed by the final store. The center is shown with horizontal reflection "
        "clear. Calls and Y checks refer to this descriptor's role. The complete test IDs, slot "
        "addresses and per-instruction read counts are in [x1.json](x1.json).",
        "",
        "| Bus | File | Center | Half extents | Role | Producer → store | Calls | Y checks | Listing |",
        "|---|---|---|---|---|---|---:|---:|---|",
    ]
    for b, span in zip(data["boxes"], data["ranges"], strict=True):
        entries = [rows[i] for i in b["witnesses"]]
        owners = ", ".join(sorted({r["index"] for r in entries}))
        sites = ", ".join(sorted({f"`{asm.label(asm.address(r['source']))}` → "
                                  f"`{asm.label(asm.address(r['store']))}`" for r in entries}))
        note = b["owner"]
        lines.append(f"| `{span['address']}` | `{span['fileOffset']}` | ({b['x']}, {b['y']}) | "
                     f"({b['halfWidth']}, {b['halfHeight']}) | {owners} | {sites} | {b['calls']} | "
                     f"{b['vertical']} | [{note}](../native-code/x1/{note}.md) |")
    lines.extend([
        "", "## Controls excluded from coverage", "",
        "Only rows referenced by a credited descriptor contribute to `ranges`. A control may read "
        "the same physical address. Each control is listed by its own provenance, with zero credit. "
        "Inputs include explicit setup, records inherited before test entry and any pointer without "
        "a tracked qualifying writer. Unresolved stores include restorations from the stack. "
        "Counts are per role before the Y test.", "",
        "| Provenance | Witness rows | Object observations | Distinct addresses |",
        "|---|---:|---:|---:|",
    ])
    for kind in ("input", "unresolved"):
        controls = [rows[i] for i in data["controls"] if rows[i]["origin"] == kind]
        lines.append(f"| {kind} | {len(controls)} | {sum(_counts(c)[0] for c in controls)} | "
                     f"{len({c['at'] for c in controls})} |")
    lines.extend([
        "", "## Reproduce", "",
        "Use the pinned X1 image and parity environment. The first command checks the recorded "
        "witnesses against the cartridge, canonical listings and the hashes of the selected test "
        "modules, probe and observer. The second repeats the named tests with the observer. "
        "Use the third to replace both files from a fresh replay.",
        "", "```sh", "python -B tools/parity/native_x1_contact_boxes.py",
        "python -B tools/parity/native_x1_contact_boxes.py --replay",
        "python -B tools/parity/native_x1_contact_boxes.py --write", "```", "",
        "The probe leaves the engine and ROM untouched. There is no estimate here of live actor "
        "frequency, contact damage, response timing or managed behavior. The Windows engine can "
        "reuse the centers and extents after checking the role and facing. Additional bytes after "
        "each rectangle, including terrain fields or damage selectors, require separate readers.",
    ])
    return {"README.md": "\n".join(lines) + "\n",
            "x1.json": json.dumps(data, indent=2, ensure_ascii=False) + "\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--replay", action="store_true", help="Repeat all named tests with pointer observation")
    parser.add_argument("--write", action="store_true", help="Replay and replace the two generated files")
    args = parser.parse_args()
    image = asm.load_game("X1")
    data = replay(image) if args.replay or args.write else recorded(image)
    asm.verify(documents(data), DEST, args.write)
    print(f"Verified {data['descriptorCount']} X1 contact descriptors and {data['distinctBytes']} bytes.")


if __name__ == "__main__":
    main()
