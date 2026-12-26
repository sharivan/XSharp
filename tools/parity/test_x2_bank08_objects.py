"""X2 USA banks 07 and 08 object and player interface probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import C, N, V, Z, Probe


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank08Objects(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_snail_end_marker_updates_unsigned_facing_before_land_or_fall(self):
        for body, player in ((0x1234, 0x1233), (0x1234, 0x1234), (0x1234, 0x1235),
                             (0xFFFF, 0), (0, 0xFFFF), (0x8000, 0x7FFF)):
            p = self.probe(0x0D18, y=0x23, p=V)
            p.put(p.d + 5, body, 2)
            p.put(0x09DD, player, 2)
            p.put(p.d + 0x39, 0x95)
            p.put(p.d + 0x0F, 0x80)
            p.run(0x07BA1E, stop={0x07BA25})
            right = player >= body
            self.assertEqual((p.byte(p.d + 0x39), p.x, p.y), (64 if right else 0, 64 if right else 0, 0x23))
            self.assertEqual((p.a, p.m, p.ix), (player, 8, 8))
            self.assertEqual(p.p & (C | N | Z | V), V | (C if right else (N if (player - body) & 0x8000 else 0)))
            p.run(0x07BA25)
            self.assertEqual((p.word(p.d + 2), p.byte(p.d + 0x39)), (12, 64 if right else 0))

    def pararoid(self, dx=0, dy=0, upward=0, terrain=0x33, descriptor=0xC199):
        p = self.probe(0x0D18, p=V | C)
        # All layout cells and tile words default to zero. Entry 0 of the
        # synthetic collision table therefore supplies every sampled type.
        p.put(0x09C2, 0x7EB000, 3)
        p.put(0x7EB000, terrain)
        p.put(p.d + 0x20, descriptor, 2)
        p.put(p.d + 4, 0x023487, 3)
        p.put(p.d + 7, 0x014B69, 3)
        p.put(p.d + 0x22, 0x234 - dx, 2)
        p.put(p.d + 0x24, 0x14B - dy, 2)
        p.put(p.d + 0x1C, upward, 2)
        p.put(p.d + 0x2F, 1)
        p.put(p.d + 0x2B, 0x22FF, 2)
        return p

    def test_pararoid_probe_preserves_coordinates_and_records_side_bits(self):
        for dx, dy, speed, contacts in ((0, 0, 0, 0), (1, 0, 0, 1), (-1, 0, 0, 2),
                                        (0, -1, 0, 8), (0, 1, 0, 4), (0, 0, -1, 4), (0, 0, 1, 8)):
            p = self.pararoid(dx, dy, speed)
            before = span(p, p.d + 4, 6)
            status = p.p
            p.run(0x08CD4D, limit=3000)
            self.assertEqual((p.d, p.db, p.p, p.word(0x14)), (0x0D18, 6, status, 1))
            self.assertEqual(span(p, p.d + 4, 6), before)
            self.assertEqual(p.word(p.d + 0x2B), 0x2200 | contacts)
            self.assertEqual(p.trace.count(0x08CB6F), int(contacts != 0))
        ordinary = self.pararoid()
        ordinary.run(0x08CD5E)
        self.assertEqual((ordinary.word(0x14), ordinary.word(ordinary.d + 8)), (0, 0x14A))
        self.assertEqual(ordinary.word(ordinary.d + 0x2B), 0x2204)

    def test_pararoid_conditional_suppression_and_descriptor_guard_difference(self):
        for kind, phase, next_phase, returned in ((0x33, 0, 0, 4), (0, 0, 1, 0),
                                                  (0x33, 1, 1, 0), (0, 0xFF, 0, 0)):
            p = self.pararoid(dy=1, terrain=kind, descriptor=0xC1A3)
            p.put(p.d + 0x3A, phase)
            p.run(0x01B85E, limit=3000)
            self.assertEqual((p.byte(p.d + 0x3A), p.a & 255), (next_phase, returned))
            self.assertEqual(0x08CD4D in p.trace, phase != 1)
        for entry, expected in ((0x08CD4D, 0x2200), (0x08CD5E, 0x22FF)):
            p = self.pararoid(descriptor=0)
            p.run(entry)
            self.assertEqual(p.word(p.d + 0x2B), expected)

    def test_camera_clamp_activates_damage_at_256_only_for_positive_health(self):
        for delta, candidate, hp, armor, hit in ((255, 1, 32, 0, False), (256, 0, 32, 0, False),
                                                 (256, 1, 128, 0, False), (256, 1, 32, 0, True),
                                                 (257, 1, 32, 4, True)):
            p = self.probe(0x1E58, m=16)
            p.put(p.d + 0x14, 0x0300, 2)
            p.put(p.d + 8, 0x0300 + candidate, 2)
            p.put(0x09E0, 0x0300 + delta, 2)
            p.put(0x09FF, hp)
            p.put(0x1FD0, armor)
            p.put(0x0A7D, 0xB1)
            p.run(0x00E0CF)
            self.assertEqual((p.word(p.d + 8), p.d, p.db, p.m, p.ix), (0x0300, 0x1E58, 6, 16, 8))
            self.assertEqual(0x08DBDF in p.trace, hit)
            self.assertEqual((p.byte(0x09FE), p.byte(0x09FF)), (127, 128) if hit else (0, hp))
            if hit:
                self.assertEqual((p.byte(0x0A7B), p.byte(0x0A7D)), (0x8C, 0x31))
                self.assertEqual((p.byte(0x0A08), p.byte(0x0A07)), (1, 8))
                self.assertEqual([v for a, v in p.writes if a & 65535 == 0x0A7B], [0x8E, 0x8C])
                self.assertEqual(0x08DA15 in p.trace, bool(armor))

    def test_camera_damage_preserves_status_and_reuses_the_armor_gate(self):
        for hp, armor, result, request in ((125, 4, 0, 0x8C), (126, 4, 1, 0x8E),
                                           (127, 4, 2, 0x8E), (127, 0, 0, 0x8C)):
            # The 125..127 values are synthetic arithmetic boundaries.
            p = self.probe(0x1E58, m=16, p=V | Z | C)
            status = p.p
            p.put(0x09FE, 127)
            p.put(0x09FF, hp)
            p.put(0x1FD0, armor)
            events = []
            p.run(0x08DBDF, hooks={0x008549: lambda c: events.append(c.a & 255)})
            self.assertEqual((p.p, p.byte(0x09FF), p.byte(0x0A7B)), (status, result | 128, request))
            self.assertEqual(events, [13] if result else [])


    def test_door_save_and_reissue_respect_context_and_current_action(self):
        for current in (0, 0x1C, 0x2A):
            p = self.probe(0x1518)
            p.put(0x09DA, current)
            p.put(0x0A42, 0x04)
            p.put(0x0A45, 0x571A, 2)
            p.put(0x0A60, 0x7E)
            p.put(0x0A7D, 0x32)
            p.run(0x01E0A6, stop={0x01E0AE})
            if current == 0x1C:
                self.assertEqual((p.word(0x0A45), p.byte(0x0A60)), (0x001A, 0x7E))
                self.assertEqual((p.byte(0x0A7B), p.byte(0x0A7D)), (0x84, 0xB2))
            else:
                self.assertEqual((p.word(0x0A45), p.byte(0x0A60)), (current * 257, 0))
                self.assertEqual((p.byte(0x0A7B), p.byte(0x0A7D)), (0x9C, 0x32))
            p.run(0x01E10C, stop={0x01E110})
            self.assertEqual((p.byte(0x0A7B), p.byte(0x0A7D), p.byte(0x0A46)),
                             (0x80 | (0x1A if current == 0x1C else current), 0x32, 0))

    def test_door_release_competes_with_the_following_request(self):
        for hp, flags, final_action, final_flags, marker in (
            (0, 0, 0x8A, 0, 0), (0x80, 0x10, 0x8A, 0x10, 0),
            (1, 0, 0x9E, 0, 128), (1, 0x10, 0x8A, 0x30, 0),
        ):
            p = self.probe(0x1518)
            p.put(0x09FF, hp)
            p.put(0x0A45, 10)
            p.put(0x0A7D, flags | 128)
            p.run(0x01E10C, stop={0x01E114})
            self.assertEqual((p.byte(0x0A7B), p.byte(0x0A7D), p.byte(0x0A46)),
                             (final_action, final_flags, marker))
            self.assertEqual([v for a, v in p.writes if a & 65535 == 0x0A7B],
                             [0x8A, 0x9E] if marker else [0x8A])

    def test_door_action_waits_or_runs_animation(self):
        for lock in (0, 1):
            p = self.probe(0x09D8)
            p.put(p.d + 0x2F, lock)
            p.put(0x0A7B, 0x9C)
            p.put(0x0A7D, 0)
            p.put(0x09DA, 0x5508, 2)
            called = []
            p.run(0x089611, hooks={0x08C673: lambda c: called.append(c.d)})
            self.assertEqual((p.word(0x09DA), p.byte(0x0A7B)), (0x001C, 0))
            self.assertEqual(called, [] if lock else [0x09D8])

    def test_capsule_celebration_queues_then_dispatches_after_gate(self):
        p = self.probe(0x0D18)
        p.put(p.d + 0x33, 2)
        p.put(0x0A7D, 0xAD)
        p.run(0x299623)
        self.assertEqual((p.byte(p.d + 0x33), p.byte(0x0A7B)), (1, 0))
        p.run(0x299623)
        self.assertEqual((p.byte(p.d + 3), p.byte(p.d + 0x33)), (12, 60))
        self.assertEqual((p.byte(0x0A7B), p.byte(0x0A7D)), (0xB8, 0x2D))
        p.d = 0x09D8
        for inhibited in (0x0C, 0x58):
            p.put(p.d + 2, inhibited)
            p.run(0x089611, stop={0x08962F})
            self.assertEqual((p.byte(p.d + 2), p.byte(p.d + 0xA3)), (inhibited, 0xB8))
        p.put(p.d + 2, 0x331C, 2)
        p.run(0x089611, stop={0x08C65A})
        self.assertEqual((p.word(p.d + 2), p.byte(0x0A7B), p.a & 255), (0x0138, 0, 0x76))

    def test_celebration_end_marker_precedes_event_bit(self):
        for flags, end, events in ((0, 0x08C65F, []), (1, 0x08C65F, [29]), (0x81, 0x08B9B4, [])):
            p = self.probe(0x09D8)
            p.put(p.d + 3, 1)
            p.put(p.d + 0x0F, flags)
            observed = []
            p.run(0x08B613, stop={0x08C65F, 0x08B9B4},
                  hooks={0x008549: lambda c: observed.append(c.a & 255)})
            self.assertEqual((p.pc, observed), (end, events))
            self.assertEqual(0x08BFD0 in p.trace, bool(events))


    def test_drop_column_six_has_zero_weight_for_all_ten_complete_rows(self):
        p = self.probe(0x0D18)
        stops = (0x08E035, 0x08E02A, 0x08E026, 0x08E021, 0x08E01D, 0x08E02F, 0x08E032)
        for row in range(10):
            weights = read(self.image, 0x06B096 + 8 * row, 8)
            self.assertEqual((sum(weights), weights[6:]), (256, bytes(2)))
            counts = [0] * 8
            for draw in range(256):
                p.a = row
                p.run(0x08DFF5, stop=stops, hooks={0x08CB42: lambda c: setattr(c, "a", draw)})
                counts[p.x // 2] += 1
                self.assertEqual(p.pc, stops[p.x // 2])
            self.assertEqual(counts, list(weights))

    def test_forced_sub_tank_column_scans_words_and_retains_fractional_bytes(self):
        p = self.probe(0x0D18)
        p.put(p.d + 4, 0x1456A3, 3)
        p.put(p.d + 7, 0x0321B4, 3)
        final = 0x17E8
        for at in range(0x1518, final, 48):
            p.put(at, 0x0100, 2)
        p.put(final + 4, 0x23)
        p.put(final + 7, 0x45)
        p.put(final + 11, 0xEE)
        p.run(0x08E032)
        self.assertEqual((p.word(final), p.word(final + 10)), (1, 5))
        self.assertEqual((p.word(final + 5), p.word(final + 8)), (0x1456, 0x0321))
        self.assertEqual((p.byte(final + 4), p.byte(final + 7)), (0x23, 0x45))
        self.assertEqual((p.x, p.m, p.ix), (0xE8, 8, 8))
        p.run(0x08E032)
        self.assertEqual((p.a & 255, p.x, p.p & Z), (1, 0x18, 0))
        self.assertFalse(any(0x1518 <= a & 65535 < 0x1818 for a, _ in p.writes))

    def contact_pair(self, enemy, shot):
        p = self.probe(0x0D18, x=0x10D8, ix=16, p=V | Z | C)
        for base, desc, box in ((p.d, 0x0800, enemy), (p.x, 0x0840, shot)):
            x, y, dx, dy, half_x, half_y, flip = box
            p.put(base + 4, (x << 8) | 0xA1, 3)
            p.put(base + 7, (y << 8) | 0xB2, 3)
            p.put(base + 0x11, 0x40 if flip else 0)
            p.put(base + 0x20, desc, 2)
            for i, value in enumerate((dx, dy, half_x, half_y)):
                p.put(desc + i, value)
        return p

    def test_shot_feedback_replays_charged_case_and_writes_only_two_words(self):
        # Inputs in X2BusterControlTests.ChargedImpactUsesTheNativeHalfOverlapPositionAndPreservesSlotFractions.
        p = self.contact_pair((5783, 115, 0, 0, 20, 13, False), (5812, 118, -3, 0, 13, 9, False))
        p.put(p.d + 4, 123)
        p.put(p.d + 7, 227)
        p.put(p.x + 4, 128)
        p.put(p.x + 7, 0)
        p.put(4, 0x34, 2)
        shot = p.x
        before = span(p, shot, 0x40)
        p.run(0x08DB54)
        self.assertEqual((p.word(shot + 0x33), p.word(shot + 0x35)), (5799, 118))
        self.assertEqual(span(p, shot, 0x33), before[:0x33])
        self.assertEqual(span(p, shot + 0x37, 9), before[0x37:])
        self.assertEqual((p.a & 255, p.m, p.ix), (0x34, 8, 8))

    def test_shot_feedback_axes_both_orientations_and_strict_fallback(self):
        for dx, dy in ((-3, -5), (4, 6)):
            for flip in (False, True):
                ex = 256 + (-dx if flip else dx)
                ey = 288 + dy
                for sx in (-1, 1):
                    for sy in (-1, 1):
                        for overlap in (1, 2, 3, 4, 5, 6, 7, 8):
                            # Width 5 and height 7 make fallback independent.
                            ox = ex + sx * (10 + 5 + 1 - overlap) - 3
                            oy = ey + sy * (12 + 7 + 1 - overlap) + 2
                            p = self.contact_pair((256, 288, dx, dy, 10, 12, flip),
                                                  (ox, oy, 3, -2, 5, 7, False))
                            status = p.p
                            p.run(0x08E191)
                            self.assertEqual((p.d, p.db, p.p, p.x), (0x0D18, 6, status, 0x0800))
                            self.assertEqual(p.word(0x10), 0x10D8)
                            self.assertEqual(p.word(0), ox if overlap > 5 else ex + sx * (10 - overlap // 2))
                            self.assertEqual(p.word(2), oy if overlap > 7 else ey + sy * (12 - overlap // 2))
                            self.assertEqual(p.y, 0x10D8 if overlap > 7 else 0x0840)

    def test_shot_feedback_width_boundaries_are_not_generic_box_arithmetic(self):
        # An overlap of exactly 256 compares as zero in byte mode and
        # halves as a word. The host's full-width comparison would use 100.
        p = self.contact_pair((100, 20, 0, 0, 127, 4, False), (100, 20, 0, 0, 128, 4, False))
        p.run(0x08E191)
        self.assertEqual((p.word(4), p.word(0)), (128, 101))
        # Mirroring -128 gives +128 during the overlap test, then -128 in
        # the byte-negation path that reconstructs the receiver center.
        p = self.contact_pair((300, 20, -128, 0, 10, 4, True), (443, 20, 0, 0, 5, 4, False))
        p.run(0x08E191)
        self.assertEqual((p.word(4), p.word(0)), (0, 182))


    def test_celebration_real_control_clock_and_resource_request_before_allocation(self):
        for sheet, exhausted in ((0, False), (0, True), (0x18, False), (0x18, True)):
            p = self.probe(0x09D8)
            p.put(p.d + 0x16, sheet)
            if exhausted:
                for at in range(0x1818, 0x1D18, 32):
                    p.put(at, 0x0100, 2)
            p.put(p.d + 2, 0x38)
            p.put(p.d + 0x11, 0xEC)
            p.put(p.d + 5, 0x0345, 2)
            p.put(p.d + 8, 0x0678, 2)
            requests = []
            for step in range(1, 60):
                self.assertEqual(p.byte(p.d + 2), 0x38)
                p.run(0x08B613, hooks={0x008549: lambda c: requests.append((step, c.a & 255))})
                if step == 10:
                    self.assertLess(p.trace.index(0x008707), p.trace.index(0x00DA97))
                else:
                    self.assertNotIn(0x00DA97, p.trace)
            self.assertEqual((requests, p.word(p.d + 2)), ([(10, 29)], 0))
            self.assertEqual((p.word(0x1822), p.byte(0x1829)), (0, 0) if exhausted else (0x2210, 0x60))
            self.assertEqual((p.word(0x181D), p.word(0x1820)), (0, 0) if exhausted else (0x0345, 0x0678))
            self.assertEqual((p.byte(0x7F839B), p.byte(0x7F829B)), (0, 0) if exhausted else (48, 16))


if __name__ == "__main__":
    unittest.main()
