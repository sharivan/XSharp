"""X1 ordinary Rolling Shield start, marker, contact and motion on the last stage."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x1_bank81_effects import foreground
from test_x1_bank83_weapons import WEAPON, snapshot, visit


def _launch(image, right):
    p = foreground(image, 12)
    for a, v in ((WEAPON, 1), (WEAPON + 10, 9), (0xBB9, 64 if right else 0), (0xBCF, 16), (0xBDD, 1)):
        p.put(a, v)
    for a, v in ((0xBAD, 112 if right else 144), (0xBB0, 42), (0xBC8, 0xA552)):
        p.put(a, v, 2)
    return p


def rolling_start_trace(image, right):
    """One ordinary weapon pass per row. Age zero is the initialization pass itself."""
    p = _launch(image, right)
    rows = []
    for age in range(9):
        visit(p)
        rows.append(dict(snapshot(p, age), substate=p.byte(WEAPON + 3), marker=p.byte(WEAPON + 15),
                         cursor=p.word(WEAPON + 20), remaining=p.byte(WEAPON + 19),
                         image=p.byte(WEAPON + 23), gate=p.byte(WEAPON + 48),
                         checked=0x849BD2 in p.trace, startup=0x839387 in p.trace))
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class RollingStart(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_both_directions_step_only_after_the_contact_pass(self):
        for right in (False, True):
            rows = rolling_start_trace(self.image, right)
            sign = 1 if right else -1
            self.assertEqual([r["phase"] for r in rows], [0] * 4 + [2] * 5)
            self.assertEqual([r["substate"] for r in rows], [0, 1, 1, 1, 0, 2, 2, 2, 2])
            self.assertEqual([r["startup"] for r in rows], [False] + [True] * 4 + [False] * 4)
            self.assertEqual([r["gate"] for r in rows], [2] * 5 + [0] * 4)
            self.assertEqual([r["checked"] for r in rows], [False] * 5 + [True] * 4)
            self.assertEqual([r["marker"] for r in rows], [0, 0, 0, 128, 128, 0, 0, 0, 128])
            self.assertEqual([r["cursor"] for r in rows],
                             [0, 0xC28D, 0xC28D, 0xC290, 0xC290, 0xC295, 0xC298, 0xC29B, 0xC29E])
            self.assertEqual([r["remaining"] for r in rows], [0, 2, 1, 255, 254, 1, 1, 1, 1])
            for i, r in enumerate(rows):
                moves = max(0, i - 5)
                self.assertEqual((r["x"], r["y"], r["vx"], r["vy"]),
                                 (128 * 256 + sign * 1024 * moves, 39 * 256 + 32 * moves * (moves + 1),
                                  sign * 1024, 64 * moves))

    def test_animation_group_and_startup_marker_sign_before_timer(self):
        base = int.from_bytes(asm.read(self.image, 0xAFA0D8, 3), "little")
        self.assertEqual(base, 0xAFC289)
        self.assertEqual([base + int.from_bytes(asm.read(self.image, base + i, 2), "little")
                          for i in (0, 2)], [0xAFC28D, 0xAFC295])
        for marker in (0, 1, 127, 128, 255):
            p = _launch(self.image, True)
            visit(p)
            visit(p)
            p.put(WEAPON + 15, marker)
            p.d = WEAPON
            p.run(0x839387)
            self.assertEqual((p.byte(WEAPON + 2), p.byte(WEAPON + 3)),
                             (2, 0) if marker & 128 else (0, 1))
            self.assertEqual(p.byte(WEAPON + 19), 1)
            self.assertEqual((p.m, p.ix, p.db, p.d, p.s), (8, 8, 0x86, WEAPON, 0x1FF))
            self.assertIn(0x848EEA, p.trace)

    def test_first_possible_opposing_clear_precedes_the_first_motion(self):
        for clearable in (False, True):
            p = _launch(self.image, True)
            # A stationary synthetic opposing record with a matching box.
            for off, value in ((0, 0x201), (40, int(clearable)), (5, 128), (8, 39), (32, 0xBF0C), (14, 129)):
                p.put(0x1428 + off, value, 2)
            for age in range(6):
                visit(p)
                self.assertEqual(p.word(0x1428), 0 if clearable and age == 5 else 0x201)
                self.assertEqual(p.word(WEAPON + 5), 128)
                self.assertEqual(0x849BDA in p.trace, age == 5)
            self.assertIn(0x849BE7 if clearable else 0x849BF8, p.trace)
            self.assertEqual(p.word(WEAPON + 32), 0xBF02)


if __name__ == "__main__":
    unittest.main()
