"""X2 USA. Separate the collision receivers and the three falling groups."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x2_pararoid_release import ARMOR, JUNK, _formation, release_visits

GUARD, SIDE, ARM, FAR_SIDE, FAR_ARM, FEET = 0xD98, 0xDD8, 0xE18, 0xE98, 0xED8, 0xF18


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class PararoidBreakup(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_five_receivers_reflect_ignore_or_take_damage_for_both_facings(self):
        base = _formation(self.image)
        for d, dx, dy in ((GUARD, -5, -28), (ARM, 22, 6), (ARMOR, -1, -13),
                          (FAR_ARM, -5, 14), (FEET, 5, 25)):
            for right in (True, False):
                for column, box in ((0, 0xB5DA), (2, 0xB5EA)):
                    with self.subTest(slot=hex(d), right=right, column=column):
                        p = deepcopy(base)
                        p.put(JUNK + 1, 0x602, 2)
                        p.put(JUNK + 3, 6)
                        p.put(JUNK + 17, 64 if right else 0)
                        # Isolate one slot with the same position history.
                        for origin, other in ((JUNK + 5, JUNK + 8), *((a, a + 2) for a in range(0x7FCD91, 0x7FCDA1, 4))):
                            p.put(origin, 3000, 2)
                            p.put(other, 400, 2)
                        p.put(0x10D8, 0x201, 2)
                        p.put(0x10E2, column)
                        p.put(0x10DD, 3000 + (-dx if right else dx), 2)
                        p.put(0x10E0, 400 + dy, 2)
                        p.put(0x10F8, box, 2)
                        p.d = d
                        p.p |= M | X
                        p.x = p.y = 0
                        for address in (0xE9, 0xEA, 0xA4, 0xA5, 0x1F38, 0x09D3):
                            p.put(address, 0)
                        p.run(0xD211, limit=9000)
                        guard = d in (GUARD, FEET)
                        hp = (27 if column == 0 else 20) if d == ARMOR else 127
                        self.assertEqual(hp, p.byte(d + 39) & 127)
                        self.assertEqual(4 if guard else 8 if d == ARMOR else 2, p.byte(0x10D9))
                        self.assertEqual(int(guard or d == ARMOR), p.trace.count(0x08D79A))
                        self.assertEqual(int(guard), p.trace.count(0x08DB7D))

    def test_arms_sides_guard_and_two_survivors_have_independent_lifetimes(self):
        for action, gate, x, fraction in ((14, 1, 3024, 128), (4, 122, 3001, 160), (6, 138, 2914, 232)):
            with self.subTest(action=action):
                # On a long jump, the reaction draw already releases the arms.
                arm_start = -65 if action == 6 else 1
                first_drop = {ARM: arm_start, FAR_ARM: arm_start, SIDE: 60, FAR_SIDE: 60, GUARD: 90}
                for turn, p, _ in release_visits(self.image, action, 10, gate + 259):
                    age = turn - gate
                    if age == 0:
                        self.assertEqual((x, 406, fraction), (p.word(JUNK + 5), p.word(JUNK + 8), p.byte(JUNK + 7)))
                    for d, first in first_drop.items():
                        n = age - first + 1
                        if n < 1:
                            continue
                        early = first < 0
                        last = 34 if early else 33
                        self.assertEqual(0x401 if n < last else 0, p.word(d), (turn, hex(d)))
                        if n <= last:
                            y = 256 * (398 if early else 406) + 32 * n * (n + 1)
                            self.assertEqual(2928 if early else x, p.word(d + 5))
                            self.assertEqual(y, (p.word(d + 8) << 8) | p.byte(d + 7))
                            self.assertEqual(-64 * n & 0xFFFF, p.word(d + 28))
                            self.assertEqual((191 + turn) % 2 == 0 and (y >> 8) < 496, bool(p.byte(d + 14) & 128))
                    if age < 90:
                        continue
                    for d in (ARMOR, FEET):
                        self.assertEqual(0x201 if age < 258 else 0x401 if age == 258 else 0, p.word(d))
                        self.assertEqual((x, p.word(JUNK + 8)), (p.word(d + 5), p.word(d + 8)))
                        self.assertEqual(0x81, p.byte(d + 14))
                    self.assertEqual(12 if age < 259 else 0, p.byte(FEET + 2))


if __name__ == "__main__":
    unittest.main()
