"""P04. Effect $10 separates positive wall requests and preinitialized trails."""
import os
import unittest

import annotated_routines as asm
from native_probe import Probe


SLOT, PLAYER, SHOT = 0x1818, 0x09D8, 0x1318


def dispatch(p):
    for a in range(0xE8, 0xEE):
        p.put(a, 0)
    p.run(0x80DB07, limit=4000)


def generate(image, pc, *, side=0, index=0, x=112, y=128):
    p = Probe(image, db=6, d=SHOT if pc == 0x04F768 else PLAYER)
    p.put(0x09D6, 0x53BB, 2)
    p.put(p.d + 5, x, 2)
    p.put(p.d + 8, y, 2)
    p.put(p.d + 17, 0x2E)
    p.put(SLOT + 4, 0x91)
    p.put(SLOT + 7, 0xB1)
    p.put(SLOT + 11, 0x20)
    if p.d == PLAYER:
        p.put(PLAYER + 0x69, side)
        p.put(PLAYER + 0x4E, side ^ 0x40)
        p.put(PLAYER + 0x81, index)
    p.run(pc)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class Dispatch(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_kick_uses_saved_height_and_side_with_retained_fractions(self):
        for index, dy in enumerate((18, 0, -16)):
            for side, dx in ((0, -14), (0x40, 14)):
                p = generate(self.image, 0x04B5FB, side=side, index=index, x=5, y=10)
                self.assertEqual((p.d, p.m, p.ix, p.s), (PLAYER, 8, 8, 0x1FF))
                self.assertEqual((p.word(SLOT), p.word(SLOT + 10)), (1, 0x0E10))
                self.assertEqual((p.byte(SLOT + 4), p.byte(SLOT + 7)), (0x91, 0xB1))
                self.assertEqual((p.word(SLOT + 5), p.word(SLOT + 8)), ((5 + dx) & 65535, (10 + dy) & 65535))
                self.assertEqual((p.byte(SLOT + 17), p.word(0x09D6)), (0x24, 0x53BB))
                self.assertEqual(0x04B639 in p.trace, dy < 0)
                for age in range(4):
                    dispatch(p)
                    if not age:
                        self.assertIn(0x02F26B, p.trace)
                        self.assertEqual((p.word(SLOT + 20), p.byte(SLOT + 22)), (0xAA1B, 0x17))
                    self.assertEqual(p.byte(SLOT + 11), 0)
                    self.assertEqual(p.word(SLOT), 0x101 if age < 3 else 0)
                    self.assertEqual(p.byte(SLOT + 14), 0x81 if age in (1, 2) else 0)
                    self.assertEqual(p.byte(SLOT + 15), 0x80 if age == 2 else 0)
        full = Probe(self.image, db=6, d=PLAYER)
        for slot in range(SLOT, 0x1D18, 32):
            full.put(slot, 0x0100, 2)
        full.run(0x04B5FB)
        self.assertNotIn(0x04B601, full.trace)
        self.assertEqual((full.m, full.ix, full.s), (8, 8, 0x1FF))

    def test_identical_group_and_cursor_different_first_motion_and_expiry(self):
        wall = generate(self.image, 0x04B3C4)
        shot = generate(self.image, 0x04F768)
        self.assertEqual((wall.word(SLOT), wall.word(SLOT + 10), wall.word(0x09D6)), (1, 0x0D10, 0xFBB6))
        self.assertEqual((wall.word(SLOT + 5), wall.word(SLOT + 8)), (126, 140))
        self.assertEqual((shot.word(SLOT), shot.word(SLOT + 10)), (0x101, 0x2010))
        self.assertEqual((shot.word(SLOT + 2), shot.word(SLOT + 28)), (0x10, 0x50))
        for age in range(26):
            dispatch(wall)
            if age <= 24:
                dispatch(shot)
            if not age:
                for p in (wall, shot):
                    self.assertEqual((p.word(SLOT + 20), p.byte(SLOT + 22), p.byte(SLOT + 23)),
                                     (0xA98E, 0x17, 0x83))
                self.assertIn(0x02F26B, wall.trace)
                self.assertNotIn(0x02F26B, shot.trace)
                self.assertIn(0x02F367, shot.trace)
            self.assertEqual((wall.byte(SLOT + 11), shot.byte(SLOT + 11)), (0, 0x20))
            self.assertEqual(wall.word(SLOT + 7), 0x8CB1)
            self.assertEqual(shot.word(SLOT + 7), 0x80B1 - 0x50 * min(age + 1, 24))
            self.assertEqual(wall.word(SLOT), 0x101 if age < 25 else 0)
            self.assertEqual(shot.word(SLOT), 0x101 if age < 24 else 0)
            self.assertEqual(wall.byte(SLOT + 15), 0x80 if age == 24 else 0)
            self.assertEqual(shot.byte(SLOT + 15), 0x80 if age == 23 else 0)

    def test_crossing_the_left_margin_does_not_release_wall_dust(self):
        p = generate(self.image, 0x04B3C4)
        dispatch(p)
        for offset, visible in ((-32, True), (-33, False), (-32, True)):
            p.put(0x1E5D, p.word(SLOT + 5) - offset, 2)
            dispatch(p)
            self.assertEqual(0x02D658 in p.trace, not visible)
            self.assertEqual((p.word(SLOT), p.byte(SLOT + 14)), (0x101, 0x81 if visible else 0))
            self.assertNotIn(0x02D928, p.trace)
        for _ in range(21):
            dispatch(p)
        self.assertEqual((p.word(SLOT), p.byte(SLOT + 15)), (0x101, 128))
        dispatch(p)
        self.assertIn(0x02F2D2, p.trace)
        self.assertEqual(p.word(SLOT), 0)


if __name__ == "__main__":
    unittest.main()
