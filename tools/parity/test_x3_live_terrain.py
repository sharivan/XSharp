"""Frost Shield. CPU entry order behind the live Catfish terrain projection."""
from base64 import b64decode
import os
import unittest

from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_catfish_scheduler import TaskProbe
from x3_task_work import CameraTrace, asm, cost

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3 and Frost Shield")
class FrostTerrainCalls(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = load_scene(ROOT, FROST)
        cls.image = asm.load_game("X3")

    def task(self, n):
        p = TaskProbe(self.image, self.scene.sample(n - 1))
        start = p.admit(self.scene.pad(n), word(self.scene.sample(n), 0x02FD))
        p.run(start, stop=(0x9987,), limit=20000)
        p.trace = CameraTrace(p)
        p.run(0x9987, stop=(0x9C54,), limit=45000)
        return p

    def test_direct_callers_and_signed_offsets(self):
        common = [(0x04B5B3, 0, y) for y in (8, 8, -8)]
        right = [(0x04CA04, 7, 8), (0x04CA20, 7, -10)]
        left = [(0x04CA04, -7, 8), (0x04CA20, -7, -10)]
        jump = [(0x04C99D, 0, -20), (0x04C9B1, 6, -20), (0x04C9C5, -6, -20)]
        dust = [(0x04B484, 0, 34), (0x04B490, 0, 16)]
        start = [(0x01A6B6, 0, 0)]
        ready = [(0x01A72E, 0, 0)]
        active = [(0x01A72E, 5, 5)]
        sparks = [(0x04F104, 0, 0)] * 2
        for n, expected in ((80, right + jump), (115, right + dust), (139, []),
                            (168, start), (169, ready), (170, active), (326, left + sparks),
                            (349, sparks), (350, []), (358, []), (359, dust + sparks),
                            (495, dust + jump), (583, active + start), (585, active * 2)):
            with self.subTest(sample=n):
                t = self.task(n).trace
                actual = []
                for i, direct, x, y in t.terrain:
                    if direct:
                        wrapped = t[i - 1] == 0x04BE4F
                        self.assertEqual(t.operations[i][0].x, 8 if wrapped else 16)
                        actual.append((t[i - 2 if wrapped else i - 1], x, y))
                self.assertEqual(actual, common + expected)

    def test_pre_adjustment_height_and_hold_boundaries(self):
        def heights(n):
            return {q["Page"]: (word(b64decode(q["Actor"]), 8), q["Y"], q["Flags"])
                    for _, _, q in self.task(n).trace.contacts}

        for n, page, before, after, flags in ((104, 0x09D8, 1168, 1167, 4),
                                              (324, 0x1518, 1182, 1179, 4),
                                              (325, 0x1518, 1183, 1179, 4),
                                              (326, 0x1518, 1179, 1179, 4),
                                              (342, 0x10D8, 1175, 1178, 4),
                                              (498, 0x09D8, 1152, 1154, 8),
                                              (499, 0x09D8, 1154, 1154, 0)):
            with self.subTest(sample=n):
                self.assertEqual(heights(n)[page], (before, after, flags))
        self.assertNotIn(0x1518, heights(307))
        self.assertEqual(list(heights(349)), [0x10D8, 0x1518])
        self.assertEqual(heights(350), {})
        self.assertEqual(list(heights(358)), [0x09D8])
        self.assertEqual(list(heights(359)), [0x10D8, 0x09D8])

    def test_last_complete_task_before_the_extra_display(self):
        p = self.task(733)
        t = p.trace
        clocks = [cost(*op, dest) for op, dest in zip(t.operations, t[1:] + [p.pc])]
        sweep = t.sweep(clocks)
        terrain = sweep["Terrain"]
        self.assertEqual([q["Page"] for q in terrain["Contacts"]], [0x10D8, 0x1118, 0x1518, 0x09D8])
        self.assertEqual([direct for _, direct, _, _ in t.terrain], [True] * 3 + [False] * 19)
        self.assertEqual(sweep["Measured"] - terrain["Residual"], 78714)


if __name__ == "__main__":
    unittest.main()
