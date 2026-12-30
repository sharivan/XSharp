"""B72. Compare the two stage 06 lock slots, the moving block and the opening door."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_snail_cliff as cliff


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class RightLedge(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.start = cliff.position(cliff.settled(cliff.asm.load_game("X2")))
        scene = deepcopy(cls.start)
        cls.rows = cliff.approach(scene)
        cls.commands = scene.commands

    def test_initial_slots_and_both_sides_of_every_edge(self):
        p = self.start
        for a, index, selector, arg in ((0xD18, 118, 0x44, 5), (0xD58, 119, 0x51, 3),
                                        (0x1518, 121, 7, 10), (0x1D18, 120, 0, 9), (0x1D28, 117, 0, 8)):
            self.assertEqual((p.word(a), p.byte(a+10), p.byte(a+11), p.word(a+12)),
                             (1, selector, arg, 0xFA02 + 5*index))
        for slot, pointer, left, top, right, bottom, dest in (
                (0x1D18, 0xF498, 4960, 608, 5024, 704, 512),
                (0x1D28, 0xF48E, 4864, 704, 4992, 736, 1280)):
            q = deepcopy(p)
            q.d = slot
            for x in (left-1, left, right-1, right):
                for y in (top-1, top, bottom-1, bottom):
                    q.put(0x9DD, x, 2)
                    q.put(0x9E0, y, 2)
                    q.put(0x9DC, 255)
                    q.put(0x9DF, 255)
                    q.stores.clear()
                    q.run(0x02EB1C)
                    hit = left <= x < right and top <= y < bottom
                    self.assertEqual(q.stores, [(0x02EB8F, 0x1E7E, dest)] if hit else [], (slot, x, y))
                    self.assertEqual((q.word(slot), q.word(slot+4)), (0x0201, pointer))

    def test_request_after_follow_and_limit_convergence(self):
        for row in self.rows:
            i = row.number
            self.assertEqual(row.player[1], 16)
            self.assertEqual(row.events.count(0x02EB8F), int(i <= 55))
            self.assertLess(row.events.index(0xE08F), row.events.index(0xE166))
            self.assertLess(row.events.index(0xE166), row.events.index(0xCF3C))
            self.assertLess(row.events.index(0xCF3C), row.events.index(0xDC50))
            self.assertEqual(row.requested[3], 512)
            self.assertEqual(row.effective[3], 1280 if i == 1 else max(512, 575-2*(i-1)))
            self.assertEqual(row.world[3], max(512, 575-2*max(0, i-2)))
            if i <= 55:
                self.assertLess(row.events.index(0xCF3C), row.events.index(0x02EB8F))
                self.assertLess(row.events.index(0x02EB8F), row.events.index(0xDC50))
        self.assertEqual([r.world[0] for r in self.rows[54:56]], [5023, 5024])

    def test_impact_follows_clamp_and_overlaps_door(self):
        self.assertEqual(self.commands, [(0x127, i*16) for i in range(49)])
        for row in self.rows:
            i = row.number
            age = i-49 if i < 99 else i-99
            active = 0 <= age < 30
            add = active and age % 2 == 1 and age < 29
            self.assertEqual(0x08DF87 in row.events, age == 0)
            self.assertEqual(0xE104 in row.events, active)
            self.assertEqual(0xE12B in row.events, add)
            if active:
                self.assertEqual(row.pulse[1], 29-age)
                self.assertEqual(row.world[2], 4867 if add else 4864)
            if add:
                self.assertLess(row.events.index(0xE08F), row.events.index(0xE12B))
                self.assertLess(row.events.index(0xE12B), row.events.index(0xE166))
            self.assertEqual(row.door[1], 2 if i < 103 else 4 if i < 155 else 6)
            if i == 155:
                self.assertLess(row.events.index(0x01E0C6), row.events.index(0xDDDE))
                self.assertEqual((row.world[2], row.effective[:2], row.requested[:2]),
                                 (4864, (4866, 4866), (5120, 5120)))
        self.assertEqual(self.rows[-1].world, (5105, 687, 4925, 512))

    def test_rebuild_and_optional_cx4_program(self):
        self.assertEqual(cliff.render(self.rows, self.commands), cliff.REPORT.read_text(encoding="utf-8"))
        if os.environ.get("XSHARP_TEST_CX4"):
            from native_cx4_segments import data_rom, SegmentProbe
            from native_cx4_polar import vector
            device = SegmentProbe(self.start.image, data_rom(os.environ["XSHARP_TEST_CX4"]))
            for angle, speed in self.commands:
                self.assertEqual(vector(device, 16, angle, speed)[2:4],
                                 [cliff.component(angle+128, speed), cliff.component(angle, speed)])


if __name__ == "__main__":
    unittest.main()
