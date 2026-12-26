"""X2 USA Magna Centipede capture probes."""

from copy import deepcopy
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import C, Probe
from test_x2_bank04_centipede import BODY, TAIL, body, tick


ROLE = TAIL + 64


def projection(p, vx, dy, distance):
    """Supply Cx4 result words. The CPU still lays out every command."""
    p.put(0x7F89, vx & 65535, 2)
    p.put(0x7F8C, dy & 65535, 2)
    p.put(0x7F80, distance, 2)


def commands(p):
    return tuple(v for addr, v in p.writes if addr & 65535 == 0x7F4F)


@lru_cache(maxsize=2)
def setup(image, earlier):
    p = body(image, 5)
    owner, role = (TAIL, BODY) if earlier else (BODY, ROLE)
    # Keep the first slot occupied until the actual tail allocation finishes.
    p.d = owner
    p.put(owner, 1)
    p.put(owner + 10, 0x34)
    p.put(owner + 5, 7616, 2)
    p.put(owner + 8, 1467, 2)
    p.run(0x04AC0B)
    p.put(owner + 1, 0x1002, 2)
    p.put(owner + 39, 32)
    if earlier:
        p.put(role, 0, 2)
    p.put(0x09DD, 7636, 2)
    p.put(0x09E0, 1424, 2)
    projection(p, 1024, 0, 0)
    return p, owner, role


def capture_samples(image, earlier=False, contact=0):
    """Yield the body and role after each type-three scan, starting at the first Grab visit.

    Tuple fields are t, phase, marker, flags, timer, drain count, pulse mirror,
    player integer X/Y and pending command, helper role, lifetime, countdown,
    X/Y in Q8, Cx4 requests, queued command IDs.
    No player tick or collision response occurs. Optionally set player contacts at throw.
    """
    base, d, slot = setup(image, earlier)
    p = deepcopy(base)
    for t in range(298):
        if t == 236:
            p.put(0x0A03, contact)
        tick(p, t)
        yield (t, p.byte(d + 3), p.byte(d + 15), p.byte(d + 54), p.byte(d + 52), p.byte(d + 57),
               p.byte(0x1FAC), p.word(0x09DD), p.word(0x09E0), p.byte(0x0A7B),
               p.byte(slot + 11), p.byte(slot + 1), p.byte(slot + 55 if t < 236 else slot + 51),
               256 * p.word(slot + 5) + p.byte(slot + 4), 256 * p.word(slot + 8) + p.byte(slot + 7),
               commands(p), tuple(v for a, v in p.writes if (a & 65535) in range(0x09A2, 0x09C2, 2)))


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank04Pull(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_capture_pairing_and_immediate_throw_only_with_a_later_slot(self):
        for earlier in (False, True):
            rows = list(capture_samples(self.image, earlier))
            self.assertEqual([r[0] for r in rows if 0x72 in r[16]], [56])
            self.assertEqual([r[0] for r in rows if 0x73 in r[16]], [158, 172, 186, 200])
            self.assertEqual([r[0] for r in rows if r[6] == 115], [158, 172, 186, 200])
            self.assertEqual(rows[89][1:5], (4, 0, 0, 120))
            start = 89 + int(earlier)
            self.assertEqual(rows[start][10:13], (2, 2, 120))
            self.assertEqual(rows[start + 1][10:13], (2, 4, 119))
            self.assertEqual(rows[start + 1][15], (0x0D, 0x15, 0x15))
            self.assertEqual(rows[90][3], 0 if earlier else 128)
            self.assertEqual(rows[91][1:10], (6, 0, 129, 60, 0, 0, 7640, 1424, 150))
            self.assertEqual(rows[92][7:9], (7642, 1424))
            self.assertEqual(rows[151][1:7], (8, 0, 129, 60, 1, 0))
            self.assertEqual(rows[152][6], 19)
            self.assertEqual(rows[211][1:7], (14, 2, 129, 0, 1, 0))
            self.assertEqual(rows[235][7:9], (7614, 1433))
            self.assertEqual(rows[235][2], 0x46)
            self.assertEqual(rows[236][2], 0x10)
            self.assertEqual(rows[236][7], 7614 if earlier else 7610)
            first = 236 + int(earlier)
            for n in range(1, 60):
                row = rows[first + n - 1]
                y = 1433 * 256 + 32 * n * (n + 1)
                self.assertEqual(row[7:15], (7614 - 4 * n, y >> 8, 150, 3, 2, 60 - n,
                                            (7614 - 4 * n) * 256, y))
            self.assertEqual(rows[first + 59][7:13], (7378, 1875, 136, 3, 4, 0))
            self.assertEqual(rows[first + 59][3], 128)
            self.assertEqual(rows[first + 60][11], 0)

    def test_stale_floor_contact_releases_before_any_throw_motion(self):
        for row in capture_samples(self.image, contact=4):
            if row[0] == 236:
                self.assertEqual(row[7:15], (7614, 1433, 136, 3, 4, 60, 7614 * 256, 1433 * 256))
                self.assertEqual(row[3], 128)
                break
        else:
            self.fail("Missing throw visit")

    def machine(self):
        p = self.probe(ROLE)
        p.run(0x00CE41, limit=1400)
        p.put(0x7F5E, 0)
        p.d = ROLE
        p.put(ROLE + 1, 2)
        p.put(ROLE + 12, BODY, 2)
        p.put(ROLE + 55, 120)
        p.put(BODY + 39, 0x81)
        p.put(0x09FF, 0x90)
        return p

    def test_pull_publishes_even_on_rejected_admission_and_before_both_distances(self):
        base = self.machine()
        for address, value, distance, count, mode in (
            (BODY + 39, 0x80, 0, 120, 1), (0x09FF, 0x80, 0, 120, 1),
            (0x0A60, 1, 0, 120, 1), (0x0A60, 0, 8, 120, 2),
            (0x0A60, 0, 0, 1, 2), (0x0A60, 0, 0, 2, 3),
        ):
            p = deepcopy(base)
            p.put(address, value)
            p.put(ROLE + 55, count)
            p.put(ROLE + 5, 80, 2)
            p.put(ROLE + 8, 110, 2)
            p.put(ROLE + 51, 84, 2)
            p.put(ROLE + 53, 110, 2)
            p.put(0x09DC, 37)
            p.put(0x09DF, 91)
            projection(p, 1024, 0, distance)
            p.run(0x04B224)
            self.assertEqual((p.word(0x09DD), p.word(0x09E0), p.byte(0x09DC), p.byte(0x09DF)),
                             (84, 110, 37, 91))
            self.assertEqual((p.byte(ROLE + 1), p.byte(ROLE + 55)), (4, count - (mode == 3 or count == 1)))
            self.assertEqual(p.byte(BODY + 54), 128 if mode == 3 else 0)
            self.assertEqual(commands(p), (13,) + (21,) * (mode - 1))
            self.assertLess(p.trace.index(0x04B538), p.trace.index(0x04B254))
            if mode >= 2:
                self.assertLess(p.trace.index(0x04B538), p.trace.index(0x04B5B9))
            operands = [v for a, v in p.writes if 0x7F80 <= a & 65535 <= 0x7F88]
            self.assertEqual(operands[:9], [4, 0, 0, 0, 0, 4, 0, 0, 0])
            self.assertEqual(operands[9:], [0] * (6 * (mode - 1)))

    def test_final_range_comparison_is_strict_and_the_distance_readers_are_distinct(self):
        for distance in (0, 7, 8, 65535):
            p = self.machine()
            p.put(ROLE + 5, 100, 2)
            p.put(ROLE + 8, 200, 2)
            p.put(ROLE + 51, 95, 2)
            p.put(ROLE + 53, 197, 2)
            p.put(0x09DD, 93, 2)
            p.put(0x09E0, 196, 2)
            p.put(BODY + 54, 3)
            projection(p, 0, 0, distance)
            for target, xy in ((0x04B5B9, [7, 0, 4, 0]), (0x04B547, [5, 0, 3, 0])):
                p.run(target)
                self.assertEqual([v for a, v in p.writes if 0x7F80 <= a & 65535 <= 0x7F85], xy + [0, 0])
                self.assertEqual((p.p & C, p.m, p.ix), (int(distance >= 8), 8, 8))
            p.run(0x04B276)
            self.assertEqual((p.byte(ROLE + 1), p.byte(BODY + 54)), (4, 131) if distance < 8 else (2, 3))

    def test_held_direction_priority_fractional_resistance_and_left_zero(self):
        for speed in (0, 0x178, 0x400):
            for keys in (0, 1, 2, 3):
                p = self.machine()
                p.put(ROLE + 5, 20, 2)
                p.put(ROLE + 8, 20, 2)
                p.put(ROLE + 51, 50, 2)
                p.put(ROLE + 53, 60, 2)
                p.put(0x0A0F, keys, 2)
                p.put(0x0A34, speed, 2)
                p.put(0x09DC, 0xC7)
                projection(p, 614, 819, 0)
                p.run(0x04B224, stop={0x04B254})
                add = speed if keys & 1 else -(speed or 65536) if keys & 2 else 0
                xq = (20 * 256 + 614 + add) & 0xFFFFFF
                self.assertEqual((p.word(ROLE + 5), p.byte(ROLE + 4)), (xq >> 8, xq & 255))
                self.assertEqual((p.word(ROLE + 8), p.byte(ROLE + 7)), (23, 51))
                self.assertEqual((p.word(ROLE + 26), p.word(ROLE + 28)), (614, 65535 - 818))
                self.assertEqual((p.word(0x09DD), p.byte(0x09DC)), (xq >> 8, 0xC7))

    def test_grip_offsets_use_byte_indices_and_sign_extension(self):
        for flags in (0, 64, 128, 192):
            for marker, offsets in ((0, (26, -43)), (1, (-43, 24)), (2, (24, -43)),
                                    (4, (13, -47)), (0x46, (-2, -34)), (0x10, None), (0x90, None)):
                p = self.probe(BODY)
                p.put(BODY + 15, marker)
                p.put(BODY + 5, 100, 2)
                p.put(BODY + 8, 80, 2)
                p.put(BODY + 51, flags)
                p.put(0x09DC, 0x11)
                p.put(0x09DF, 0x22)
                p.run(0x04B620)
                expected = ((100 + offsets[0] * (-1 if flags & 64 else 1),
                             80 + offsets[1] * (-1 if flags & 128 else 1)) if offsets else (0, 0))
                self.assertEqual((p.word(0x09DD), p.word(0x09E0)), expected)
                self.assertEqual((p.byte(0x09DC), p.byte(0x09DF)), (0x11, 0x22))
            p.run(0x04B5F4)
            self.assertEqual((p.word(0x09DD), p.word(0x09E0)),
                             (76 if flags & 64 else 124, 123 if flags & 128 else 37))
            self.assertEqual((p.byte(BODY + 54), p.byte(0x0A7B)), (1, 150))

    def test_grip_threshold_uses_masked_health_and_admits_early_escape_only_before_expiry(self):
        for hp in (1, 16, 32):
            p = self.probe(BODY)
            p.put(BODY + 12, TAIL, 2)
            p.put(BODY + 22, 0x3F)
            p.put(BODY + 39, hp | 128)
            p.put(BODY + 54, 128)
            p.put(BODY + 52, 1)
            p.run(0x04B00C)
            self.assertEqual((p.byte(BODY + 3), p.byte(BODY + 58), p.byte(BODY + 52)), (6, 33 - hp, 60))
            p.put(0x0A12, 0xFFFF, 2)
            for n in range(1, 34 - hp):
                p.run(0x04B668)
                self.assertEqual((p.byte(BODY + 55), p.p & C, p.byte(0x0A41)), (n, int(n == 33 - hp), (n & 1) * 64))
            # Disable a further edge. A preexisting sufficient count is enough to finish.
            p.put(0x0A12, 0, 2)
            p.a = 0x10
            p.run(0x04B352)
            for delay in (1, 2):
                q = deepcopy(p)
                q.put(BODY + 52, delay)
                q.put(BODY + 57, 4)
                q.run(0x04B039)
                if delay == 1:
                    self.assertNotIn(0x04B668, q.trace)
                    self.assertEqual((q.byte(BODY + 3), q.byte(BODY + 57)), (8, 4))
                else:
                    self.assertIn(0x04B70B, q.trace)
                    self.assertEqual((q.byte(BODY + 3), q.byte(BODY + 54), q.byte(0x0A7B)), (10, 128, 136))

    def test_role_allocation_reflection_retained_fractions_and_first_motion(self):
        for flags in (0, 64, 128, 192):
            p = self.probe(BODY)
            p.put(BODY, 1)
            p.put(TAIL, 1)
            p.put(BODY + 5, 100, 2)
            p.put(BODY + 8, 200, 2)
            p.put(BODY + 51, flags)
            p.put(0x09DD, 108, 2)
            p.put(0x09E0, 180, 2)
            p.put(ROLE + 4, 0xAB)
            p.put(ROLE + 7, 0xCC)
            p.run(0x04B317)
            p.d = ROLE
            p.run(0x00D211)
            self.assertEqual((p.word(ROLE + 51), p.word(ROLE + 53)),
                             (76 if flags & 64 else 124, 243 if flags & 128 else 157))
            self.assertEqual((p.word(ROLE + 5), p.word(ROLE + 8)), (108, 180))
            self.assertEqual((p.byte(ROLE + 4), p.byte(ROLE + 7)), (0xAB, 0xCC))
            p.run(0x00DB5C)
            p.d = BODY
            p.run(0x04B714)
            p.d = ROLE
            p.run(0x00D211)
            self.assertLess(p.trace.index(0x04B299), p.trace.index(0x04B2BB))
            self.assertEqual((p.word(ROLE + 5), p.word(ROLE + 8)), (112 if flags & 64 else 104, 181))
            self.assertEqual((p.byte(ROLE + 4), p.byte(ROLE + 7), p.byte(ROLE + 51)), (0xAB, 12, 59))

    def test_empty_grab_helper_budget_and_throw_failure(self):
        for role in (2, 3):
            p = self.probe(BODY)
            for slot in range(BODY, 0x10D8, 64):
                p.put(slot, 1)
            p.put(BODY + 22, 0x3F)
            p.put(BODY + 12, TAIL, 2)
            if role == 2:
                p.put(BODY + 3, 12)
                p.put(BODY + 15, 0x80)
                p.run(0x04AFD4)
                self.assertIn(0x04B317, p.trace)
                self.assertNotIn(0x04B31D, p.trace)
                for _ in range(119):
                    p.run(0x04AFD4)
                self.assertEqual((p.byte(BODY + 3), p.byte(BODY + 52)), (4, 1))
                p.run(0x04AFD4)
                self.assertEqual((p.byte(BODY + 3), p.byte(BODY + 52)), (10, 0))
                self.assertLess(p.trace.index(0x04B352), p.trace.index(0x04B394))
                for _ in range(56):
                    p.run(0x04AFD4)
                self.assertEqual(p.word(BODY + 2), 0)
            else:
                p.put(BODY + 3, 14)
                p.put(BODY + 54, 0x81)
                p.a = 20
                p.run(0x04B352)
                for _ in range(24):
                    p.run(0x04AFD4)
                self.assertEqual(p.byte(BODY + 15), 0x46)
                p.run(0x04AFD4)
                self.assertIn(0x04B714, p.trace)
                self.assertNotIn(0x04B71A, p.trace)
                self.assertEqual((p.byte(BODY + 15), p.byte(BODY + 54)), (0x10, 0x81))
                self.assertNotIn(0x08DC3C, p.trace)


if __name__ == "__main__":
    unittest.main()
