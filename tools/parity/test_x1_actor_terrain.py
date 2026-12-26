"""X1 terrain records. Use --replay to observe the longer named controller scenarios."""
from collections import defaultdict
import os
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
from test_x1_bank81_effects import ITEM, flat, step
from test_x1_bank83_riders import ACTOR, actor, fixture, level, visit


# Each row binds a word source, final +$20 store, and one observed set of absolute Y reads.
# Side means the sign of the low byte of horizontal displacement. Zero means floor-only proof.
PROFILES = {
    0xC0BC: (0x81AECA, 0x81AECD, -1),
    0xC42D: (0x81B55B, 0x81B55E, 0),
    0xC701: (0x81CC25, 0x81CC28, 1),
    0xC945: (0x83B439, 0x83B43C, -1),
    0xC94F: (0x83B5AB, 0x83B5AE, 1),
    0xCC30: (0x82BDEB, 0x82BDEE, 1),
    0xCE79: (0x83BFC6, 0x83BFC9, 1),
    0xCF3B: (0x83CF9B, 0x83CF9E, 1),
    0xD01A: (0x88A3BA, 0x88A3BD, 1),
    0xD793: (0x88CDBD, 0x88CDC0, 0),
    0xD89B: (0x82E36B, 0x82E36E, 0),
    0xD8A5: (0x82E362, 0x82E36E, 0),
    0xD8BD: (0x81E4EC, 0x81E4EF, 0),
    0xDAA3: (0x81E9BB, 0x81E9BE, 0),
    0xDB4E: (0x87EF3B, 0x87EF3E, 0),
}
CASES = (
    "test_x1_armadillo.ArmadilloVisits.test_both_placements_agree_through_the_first_volley",
    "test_x1_bank81_actors.Bank81Actors.test_penguin_cleared_room_and_empty_descent_beyond_ten_pixels",
    "test_x1_bank81_effects.PickupTests.test_health_launch_places_and_exact_full_hp_storage",
    "test_x1_bank81_effects.PickupTests.test_previous_ceiling_and_speed_cap_after_the_displacement",
    "test_x1_bank82_successors.Bank82Tests.test_parameter_zero_from_stage_one_both_submerged_events_and_reentry",
    "test_x1_bank83_riders.Bank83RidersTests.test_rescue_weapon_then_armor_then_ally_to_boarding",
    "test_x1_mole_borer.MoleBorerVisits.test_breakup_in_air_falls_until_ground_or_stops_at_device_boundary",
    "test_x1_rt55j.RT55JTests.test_jump_commits_only_once_and_keeps_horizontal_rate_through_apex",
    "test_x1_rt55j.RT55JTests.test_room_six_pieces_real_foreground_claw_returns_and_delayed_capsule",
    "test_x1_sigma_handoff.SigmaHandoff.test_last_message_allocation_changes_the_victory_deadline",
)


def readers(side):
    if not side:
        return (0x849266, 0x84925D, 0x84928A, 0x849261)
    return (0x8492BB, 0x8492D5, 0x8492CA if side < 0 else 0x8492D0, 0x8492E5, 0x8492E9)


def terrain_witnesses(image, names=CASES):
    """Require each operand from one scenario and slot. Never use seeded or restored pointers."""
    import native_x1_contact_boxes as boxes

    result = boxes.ContactReceipts(image)
    original = Probe.byte
    counts = defaultdict(lambda: defaultdict(int))
    consumers = {pc: offset for side in (-1, 0, 1) for offset, pc in enumerate(readers(side), 5)}
    producers = {store: True for _, store, _ in PROFILES.values()}

    def byte(p, address):
        value = original(p, address)
        if address >> 16 != 0x86 or not getattr(p, "_record_contact", False) or not p.trace:
            return value
        pc = p.trace[-1]
        if pc not in consumers or p.y not in PROFILES:
            return value
        if (address != 0x860000 + p.y + consumers[pc] or (p.d, p.db, p.m, p.ix) != (0, 0x86, 8, 16)):
            raise ValueError("Unexpected terrain operand or caller widths")
        load, store, side = PROFILES[p.y]
        kind = "branch" if p.y == 0xD8A5 else "immediate"
        if p._contact_stores.get(p.x + 0x20) == (p.y, kind, load, store) and pc in readers(side):
            counts[p.y, result.case, p.x][pc] += 1
        return value

    # Reuse the same Probe lifecycle, invalidation on aliasing writes, and immutable image check.
    with patch.dict(boxes.ORIGINS, producers), patch.object(Probe, "byte", byte):
        result.execute(names)
    return {k: dict(v) for k, v in counts.items() if set(v) == set(readers(PROFILES[k[0]][2]))}


def replay():
    witnesses = terrain_witnesses(asm.load_game("X1"))
    seen = set()
    for (ptr, case, slot), visits in sorted(witnesses.items()):
        seen.add(ptr)
        print(f"86:{ptr:04X} slot ${slot:04X} " + " ".join(f"{pc:06X}={count}" for pc, count in sorted(visits.items()))
              + " " + case)
    if seen != set(PROFILES):
        raise ValueError(f"Missing actor terrain witnesses {sorted(set(PROFILES) - seen)}")
    print(f"Verified {len(seen)} descriptors from {len(CASES)} controller tests.")


def observe(p, slot, dispatch):
    """Record the offset pair actually submitted to each material read, before correction."""
    original = p.byte
    samples, presented = [], []

    def byte(address):
        value = original(address)
        if p.trace and p.trace[-1] == 0x8490BC and address & 65535 == slot + 0x29:
            samples.append(((value ^ 128) - 128, (original(slot + 0x2A) ^ 128) - 128))
        if p.trace and p.trace[-1] == 0x8280B7 and address & 65535 == slot + 5:
            presented.append(value + 256 * original(slot + 6))
        return value

    with patch.object(p, "byte", byte):
        dispatch()
    return samples, presented


ALLY = ACTOR + 128


def ally_walk(image, *, barrier=None, player_x=7314, count=48):
    """Walk the rescue actor on its own after initialization. Optional WRAM-only control wall."""
    p = level(image, 0)
    p.put(0x1E4D, 7203, 2)
    p.put(0x1E50, 256, 2)
    p.put(0x0BAD, player_x, 2)
    actor(p, ALLY, 0x33, 7155 * 256 + 64, 431 * 256 + 240)
    visit(p, 106, ALLY)
    if p.word(ALLY + 0x20) != 0xD01A or 0x88A3BD not in p.trace:
        raise ValueError("Missing intro actor descriptor")
    # Skip the charge and the weapon and armor exchanges. Restore the action and height
    # present just before frame 1627. The existing end-to-end test covers those exchanges.
    p.put(ALLY + 2, 2)
    p.put(ALLY + 8, 423, 2)
    if barrier is not None:
        # On this screen, cells y=416 and y=448 lie at +$140 and +$180.
        if barrier not in (7168, 7344):
            raise ValueError("Expected the early or late wall")
        target = 0x7E5B40 + (barrier - 7168) // 8
        p.put(target, p.word(target + 64), 2)
    rows = []
    for i in range(1, count + 1):
        samples, centers = observe(p, ALLY, lambda: visit(p, 157 + i, ALLY))
        if len(centers) != 1 or p.trace.index(0x88A3F2) >= p.trace.index(0x88A3F6):
            raise ValueError("Unexpected center or terrain submission")
        rows.append(dict(
            visit=i, step=p.byte(ALLY + 3), timer=p.byte(ALLY + 0x34), presented=centers[0],
            x=p.word(ALLY + 5) * 256 + p.byte(ALLY + 4), y=p.word(ALLY + 8) * 256 + p.byte(ALLY + 7),
            contact=p.byte(ALLY + 0x2B), side=p.byte(ALLY + 0x2D), probes=samples,
            camera=(p.word(0x1E5E), p.word(0x1E60))))
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the pinned X1 cartridge")
class ActorTerrain(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_selected_producers_and_operand_widths(self):
        covered = set()
        for ptr, (load, store, side) in PROFILES.items():
            with self.subTest(pointer=hex(ptr)):
                widths = (8, 16) if store == 0x82E36E else (16, 8)
                op = asm.decode(self.image, load, *widths)
                dest = asm.decode(self.image, store, *widths)
                self.assertIn((op.mnemonic, dest.mnemonic), (("LDA", "STA"), ("LDX", "STX")))
                self.assertEqual((op.operand, dest.operand), (f"#${ptr:04X}", "$20"))
                if ptr != 0xD8A5:
                    self.assertEqual(store - load, 3)
                else:
                    # The zero selector keeps the X preloaded at $82:E362.
                    self.assertEqual(asm.decode(self.image, 0x82E369, 8, 16).operand, "$82:E36E")
                for offset, pc in enumerate(readers(side), 5):
                    op = asm.decode(self.image, pc, 8, 16)
                    self.assertEqual(op.operand, f"${offset:04X},Y")
                    covered.add(asm.offset(0x860000 + ptr + offset))
        self.assertEqual(len(covered), 68)

    def test_signed_centers_previous_position_and_side_insets_on_empty_cells(self):
        # Synthetic displacement and empty foreground. Use +9 only on the eight
        # verified side profiles. No added intervals for these controls.
        for ptr, (_, _, side) in PROFILES.items():
            cx, cy, w, h = asm.read(self.image, 0x860000 + ptr + 5, 4)
            cx, cy = (cx ^ 128) - 128, (cy ^ 128) - 128
            for facing in (0, 64):
                center = -cx if facing else cx
                for dx in ((0, 1, -1, 128, 256) if side else (0,)):
                    for dy in (-1, 1):
                        with self.subTest(ptr=hex(ptr), face=facing, dx=dx, dy=dy):
                            p = Probe(self.image, db=0x86, d=ACTOR)
                            p.put(0x0B92, 0x7F4000, 3)
                            for offset, word in ((5, 256), (8, 256), (32, ptr), (34, 256 - dx), (36, 256 - dy)):
                                p.put(ACTOR + offset, word, 2)
                            p.put(ACTOR + 17, facing)
                            p.put(ACTOR + 47, 1)  # Airborne, so there is no floor reach padding.
                            samples, _ = observe(p, ACTOR, lambda: p.run(0x8491BE, limit=3000))
                            expected = []
                            if dx:
                                edge = center + (-w if dx & 128 else w)
                                inset = p.byte(0x860000 + ptr + 9)
                                expected = [(edge, v) for v in (cy, cy - h + inset, cy + h - inset)]
                            expected += [(u, cy + dy * h) for u in (center, center - w, center + w)]
                            self.assertEqual(samples, expected)
                            self.assertEqual((p.d, p.m, p.ix, p.byte(ACTOR + 43)), (ACTOR, 8, 8, 0))

    def test_heart_reset_prevents_side_probes_unless_rate_is_reintroduced(self):
        for forced in (False, True):
            p = flat(self.image, 11, 32)
            p.put(ITEM + 26, 768, 2)
            step(p)
            self.assertEqual((p.word(ITEM + 32), p.word(ITEM + 26)), (0xDAA3, 768))
            step(p)
            self.assertEqual(p.word(ITEM + 26), 0)
            step(p)
            if forced:
                p.put(ITEM + 26, 768, 2)
            for i in range(4, 13):
                samples, _ = observe(p, ITEM, lambda: step(p))
                self.assertEqual(0x8492E9 in p.trace, forced and i <= 10)
                if forced and i == 4:
                    self.assertEqual(samples[:3], [(6, 0), (6, -5), (6, 5)])
            self.assertEqual((p.word(ITEM + 5), p.word(ITEM + 8), p.byte(ITEM + 2)),
                             (149 if forced else 128, 119, 4))

    def test_ally_walk_on_original_highway_matches_every_center_and_camera_request(self):
        rows = ally_walk(self.image)
        captured = [r for r in fixture("rescue") if 1627 <= r[0] <= 1674]
        self.assertEqual(len(captured), 48)
        for row, expected in zip(rows, captured, strict=True):
            self.assertEqual((row["step"], row["x"], row["y"]), expected[14:17])
            self.assertEqual(row["probes"], [(4, 4), (4, -8), (4, 16), (-2, 28)])
            self.assertEqual((row["presented"], row["contact"]), (row["x"] >> 8, 4))
            self.assertEqual(row["camera"], (7251, 7251) if row["visit"] == 48 else (0, 0))
        self.assertEqual((rows[-1]["step"], rows[-1]["timer"]), (4, 60))

    def test_ally_wall_controls_separate_crossing_and_submission_from_retraction(self):
        early = ally_walk(self.image, barrier=7168)
        self.assertEqual(early[1]["x"], 7163 * 256 + 64)
        for row in early[2:]:
            self.assertEqual((row["presented"], row["x"], row["step"], row["camera"]),
                             (7167, 7163 * 256 + 64, 2, (0, 0)))
            self.assertEqual((row["contact"], row["side"], row["probes"]), (5, 0x35, [(4, 4), (-2, 28)]))
        for player, passes in ((7310, True), (7311, False)):
            late = ally_walk(self.image, barrier=7344, player_x=player)
            row = late[46]
            self.assertEqual((row["presented"], row["x"], row["side"]), (7343, 7339 * 256 + 64, 0x35))
            self.assertEqual((row["step"], row["timer"], row["camera"]),
                             (4, 60, (7247, 7247)) if passes else (2, 0, (0, 0)))
            self.assertEqual(late[47]["presented"], 7339 if passes else 7343)


if __name__ == "__main__":
    if sys.argv[1:] == ["--replay"]:
        replay()
    else:
        unittest.main()
