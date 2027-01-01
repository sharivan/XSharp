"""X3 USA $04:C0F7 over independent synthetic scene cells."""
import os
import unittest

from native_probe import Probe
from test_x2_airborne_buster_work import PlayerTrace, cost
from test_x3_task_resume import asm


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3TerrainContactWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def measure(self, dx=0, dy=0, *, speed=0, control=0, foot=0, flip=False, cells=(),
                box=(0, 0, 16, 16, 0), page=0xD18, fraction=0):
        p = Probe(self.image, d=page, db=6)
        for offset, value in ((5, 72), (8, 72), (0x1C, speed), (0x20, 0x1500 if box else 0),
                              (0x22, 72 - dx), (0x24, 72 - dy)):
            p.put(page + offset, value & 65535, 2)
        p.put(page + 7, fraction)
        p.put(page + 0x11, 0x40 if flip else 0)
        p.put(page + 0x2B, 0x55)
        p.put(page + 0x2F, foot)
        p.put(0x1F2E, control)
        for i, value in enumerate(box):
            p.put(0x1505 + i, value & 255)
        # Scene zero, map zero everywhere except for the solid cells.
        p.put(0x09C2, 0x7E8000, 3)
        p.put(0x7E8001, 0x3B)
        for x, y in cells:
            p.put(0x7E2800 + 2 * (16 * y + x), 1, 2)
        p.trace = PlayerTrace(p)
        p.run(0x04C0F7, limit=5000)
        self.assertEqual(fraction, p.byte(page + 7))
        self.assertEqual(speed & 65535, p.word(page + 0x1C))
        self.assertEqual(page, p.d)
        self.assertEqual(0x04C116, p.trace[-1])
        clocks = sum(cost(*op, after) for op, after in zip(p.trace.operations, p.trace[1:] + [p.pc]))
        return clocks, p.word(page+5), p.word(page+8), p.byte(page+0x2B), p.trace.count(0x04BE62)

    def test_center_and_corners_stop_at_the_first_tile_on_each_axis(self):
        for column, row, control, clocks in (
            (4, 3, 0, 4666), (3, 3, 1, 8218), (5, 3, 128, 11716),
            (4, 5, 0, 5654), (3, 5, 0, 9538), (5, 5, 0, 13304),
            (4, 5, 1, 5796), (4, 5, 128, 5854), (5, 5, 128, 13840),
        ):
            with self.subTest(vertical=(column, row, control)):
                expected = clocks, 72, 80 if row == 3 else 63, 8 if row == 3 else 4, (4, 3, 5).index(column) + 1
                self.assertEqual(expected, self.measure(dy=row-4, control=control, flip=True, cells=[(column, row)]))
        for column, row, control, clocks in (
            (3, 4, 0, 16712), (3, 3, 1, 20874), (3, 5, 128, 24270),
            (5, 4, 128, 17452), (5, 3, 0, 20148), (5, 5, 0, 23502),
        ):
            with self.subTest(horizontal=(column, row, control)):
                expected = clocks, 80 if column == 3 else 63, 72, 2 if column == 3 else 1, (4, 3, 5).index(row) + 4
                self.assertEqual(expected, self.measure(dx=column-4, control=control, flip=True, cells=[(column, row)]))
        self.assertEqual((17176, 63, 63, 5, 4), self.measure(2, 1, cells=[(5, 4), (4, 5)]))

    def test_vertical_player_response_preserves_fraction_and_velocity(self):
        for flip in (False, True):
            for fraction in (0, 137, 208, 255):
                for dy, speed, row, work, y, flags in ((-5, 1171, 3, 4642, 80, 8), (6, -1344, 5, 5848, 63, 4)):
                    with self.subTest(flip=flip, fraction=fraction, speed=speed):
                        result = self.measure(dy=dy, speed=speed, control=128, foot=8, flip=flip,
                                              cells=[(4, row)], box=(0, 0, 6, 16, 2), page=0x9D8, fraction=fraction)
                        self.assertEqual((work + 24 * flip, 72, y, flags, 1), result)

    def test_signs_lookahead_page_penalty_and_empty_descriptor(self):
        self.assertEqual((12700, 72, 72, 0, 3), self.measure())
        self.assertEqual((12696, 72, 72, 0, 3), self.measure(speed=-1, foot=1))
        self.assertEqual((21862, 72, 72, 0, 6), self.measure(1, speed=1, control=128))
        self.assertEqual((21292, 72, 72, 0, 6), self.measure(256, 32768))
        self.assertEqual((23150, 72, 72, 0, 6), self.measure(128, 1, box=(1, -19, 16, 16, 8), page=0xD00))
        for page, clocks in ((0xD00, 236), (0xD18, 242)):
            self.assertEqual((clocks, 72, 72, 0x55, 0), self.measure(0, 1, page=page, box=()))


if __name__ == "__main__":
    unittest.main()
