"""Native X3 USA lifetime, display admission and six sprite list controls."""
import os
import unittest

from native_probe import Probe
from test_x2_airborne_buster_work import PlayerTrace, cost
from test_x3_task_resume import asm
from x3_task_work import WindowTrace


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3ActorWindowWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def exercise(self, kind, x, y, page, priority=2, count=0):
        p = Probe(self.image, d=page, db=6)
        p.a = 0xFF0D
        p.put(page+5, (30+x) & 65535, 2)
        p.put(page+8, (7+y) & 65535, 2)
        p.put(page+14, 3)
        p.put(page+18, priority)
        p.put(0x1E5D, 30, 2)
        p.put(0x1E60, 7, 2)
        for group in range(6):
            p.put(0xE8 + group, count)
        p.trace = PlayerTrace(p)
        trace = WindowTrace()
        pc = trace.entries[kind]
        trace.observe(p, 0, pc)
        p.run(pc, limit=80)
        trace.observe(p, len(p.trace)-1, p.trace[-1])
        clocks = [cost(*op, dest) for op, dest in zip(p.trace.operations, p.trace[1:] + [p.pc])]
        window = [(0, len(clocks))]
        project = trace.project(p, window, clocks, sum(clocks)+3)
        inside = not (p.p & 1) if kind < 2 else bool(p.byte(page+14))
        if count:
            self.assertIsNone(project)
        else:
            self.assertEqual(3, project["Other"])
            check, = project["Checks"]
            self.assertEqual(inside, check["Inside"])
            self.assertEqual(dict(Page=page, Kind=kind, Margin=13 if kind in (1, 2) else 0,
                                  CameraX=30, CameraY=7, X=(30+x) & 65535, Y=(7+y) & 65535,
                                  Priority=priority), check["Entry"])
            self.assertIsNone(trace.project(p, [(0, len(clocks)-1)], clocks, sum(clocks)))
            p.put(0xE8, 2)
            self.assertIsNone(trace.project(p, window, clocks, sum(clocks)))
            p.put(0xE8, 0)
        return p, inside, sum(clocks)

    def test_the_variable_square_uses_the_width_for_both_axes(self):
        for kind, mx, my, bottom, outside_x, outside_y, accepted in (
            (0, 64, 64, 288, 264, 412, 412), (1, 13, 64, 288, 452, 600, 600),
            (2, 13, 13, 269, 560, 778, 1140), (3, 96, 80, 304, 294, 458, 842),
            (4, 32, 32, 256, 294, 458, 842),
        ):
            for x, y, inside, work, accesses in (
                (-mx, -my, True, accepted, 4), (255+mx, bottom-1, True, accepted, 4),
                (-mx-1, 0, False, outside_x, 2), (256+mx, 0, False, outside_x, 2),
                (0, -my-1, False, outside_y, 3), (0, bottom, False, outside_y, 3),
            ):
                for page in (0x1118, 0x1100):
                    with self.subTest(kind=kind, page=page, x=x, y=y):
                        p, actual, clocks = self.exercise(kind, x, y, page)
                        n = accesses if kind >= 2 else 1 if accesses == 2 else 2
                        self.assertEqual((inside, work - (0 if page & 255 else 6*n)), (actual, clocks))
                        self.assertEqual(3 if kind < 2 else 0x81 if inside else 0, p.byte(page+14))
                        self.assertEqual(int(kind >= 2 and inside), p.byte(0xEA))

    def test_saturated_lists_and_return_only_selector_still_show_the_actor(self):
        for priority, group in ((0, 1), (2, 2), (4, 3), (6, 4), (8, 5), (10, 0), (12, None), (128, 0), (255, 0)):
            for count in (31, 32):
                with self.subTest(priority=priority, count=count):
                    p, visible, clocks = self.exercise(4, 0, 0, 0x1118, priority, count)
                    expected = 600 if group is None else 670 if count == 32 else 842
                    self.assertEqual((True, expected + (10 if priority >= 128 else 0)), (visible, clocks))
                    for slot in range(6):
                        queued = slot == group and count == 31
                        self.assertEqual(count + queued, p.byte(0xE8 + slot))
                        self.assertEqual(0x1118 if queued else 0, p.word(0x700 + slot*64 + 62))


if __name__ == "__main__":
    unittest.main()
