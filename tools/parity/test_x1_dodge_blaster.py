"""B326. Use the original strip claims, foreground and enemy dispatch for X1."""
import os
import unittest

from annotated_routines import load_game
import native_placements as placements
from test_x1_bank82_successors import select
from test_x1_bank83_riders import level
from test_x1_cave_path import Passage
import test_x1_stage_admission as entry


def admit(image, stage, index):
    rows = placements.decode_directory(image, placements.DIRECTORIES["X1"])[stage][2]
    p = level(image, stage)
    p.put(0x1F80, stage)
    p.put(0xBC8, 0xA552, 2)
    p.put(0xBA6, 0x0D37, 2)
    p.run(0x80DB70, limit=5000)
    p.run(0x80DB87, limit=30000)
    p.run(0x80E60D, limit=2000)
    p = Passage(p)
    select(p, 0)
    row = rows[index]
    left = 32 * (row.column - 8)
    claims = entry._right(p, rows, left, row.y - 80, left + 128)
    slot = next(s for i, s in claims if i == index)
    if p.byte(slot + 10) != 0x13:
        raise ValueError("Wrong Dodge Blaster placement")
    return p, slot


def step(p, slot, y, fire=0, clock=0):
    entry._clear_lists(p)
    select(p, slot)
    p.put(0xBAD, 1420, 2)
    p.put(0xBB0, y, 2)
    p.put(0x1F0D, fire)
    p.put(0xB9C, clock & 255)
    p.effect = None
    p.run(0x80D546, stop=(*entry.STOP, 0x849D07, 0x8087A2, 0x80FA2A), limit=40000)
    if p.pc != 0x80FA2A or p.s != 0x1FF or p.frames:
        raise ValueError(f"Unexpected actor boundary {p.pc:06X}")
    return p.word(slot + 8) + p.byte(slot + 7) / 256


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class DodgeBlasterTests(unittest.TestCase):
    def test_all_thirteen_wall_attachments(self):
        image = load_game("X1")
        for stage, expected in (
            (7, {0: 45, 5: 114, 7: 210, 32: 1325, 51: 1490}),
            (9, {72: 3917, 73: 3917, 84: 4018, 85: 4018, 87: 4018}),
            (10, {48: 3485, 49: 3485, 53: 3538}),
        ):
            for index, x in expected.items():
                with self.subTest(stage=stage, index=index):
                    p, slot = admit(image, stage, index)
                    y = p.word(slot + 8)
                    self.assertEqual(y, step(p, slot, y + 80))
                    self.assertEqual(x, p.word(slot + 5))
                    self.assertEqual(2, p.byte(slot + 1))
                    self.assertTrue(p.byte(slot + 43) & 3)

    def test_right_ladder_tracking_and_terrain_limits(self):
        p, slot = admit(load_game("X1"), 7, 51)
        rows = [step(p, slot, 530 if t < 110 else 350, clock=t) for t in range(260)]
        self.assertEqual([416, 416, 416.5, 417], rows[:4])
        self.assertEqual([465, 465.5, 465, 465.5], rows[99:103])
        self.assertEqual([465, 464.5, 464], rows[109:112])
        self.assertEqual([398.5, 398, 398.5, 398], rows[-4:])

    def test_actual_fire_signal_dodges_for_sixteen_visits(self):
        p, slot = admit(load_game("X1"), 7, 51)
        rows = [step(p, slot, 480 if t < 30 else 446, int(t == 31), t) for t in range(49)]
        self.assertEqual([430, 430.5, 430.5], rows[29:32])
        self.assertEqual([430.5 - 2 * i for i in range(1, 17)], rows[32:48])
        self.assertEqual(399, rows[48])


if __name__ == "__main__":
    unittest.main()
