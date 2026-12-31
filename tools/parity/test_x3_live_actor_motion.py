"""Frost Shield. Motion and camera timing for the live actor pass."""
import os
import unittest

from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_catfish_scheduler import TaskProbe
from x3_task_work import CameraTrace, asm, cost

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3 and Frost Shield")
class FrostMotionAndVisibility(unittest.TestCase):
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

    def test_acceleration_and_post_integration_clamps(self):
        for n, page, caller, service, axis, start, end in (
            (89, 0x09D8, 0x04B86C, 0x02D6F8, "Vy", 0, -64),
            (307, 0x1518, 0x01D74E, 0x02D6F8, "Vy", 42, -13),
            (323, 0x0D98, 0x079A0C, 0x02D78E, "Vy", 208, 208),
            (498, 0x09D8, 0x04B86C, 0x02D6F8, "Vy", 1235, 1171),
            (500, 0x09D8, 0x04B86C, 0x02D6F8, "Vy", 0, -64),
            (707, 0x10D8, 0x01A7E2, 0x02D7C2, "Vx", 1024, 1040),
            (733, 0x1118, 0x01A7E2, 0x02D7C2, "Vx", 1024, 1040),
        ):
            with self.subTest(sample=n):
                t = self.task(n).trace
                (i, _, record), = [row for row in t.motion.calls if row[2]["Entry"]["Page"] == page]
                self.assertEqual(t[i - 1:i + 1], [caller, service])
                self.assertEqual((record["Before"][axis], record["After"][axis]), (start, end))
        self.assertNotIn(0x09D8, [q["Entry"]["Page"] for _, _, q in self.task(499).trace.motion.calls])

    def test_camera_switches_after_the_enemy_pool(self):
        for n, before, after, early, late in ((81, 1394, 1397, 0x0D18, 0x1D18),
                                              (116, 1495, 1498, 0x0D18, 0x1858),
                                              (733, 1759, 1760, 0x10D8, 0x1878)):
            with self.subTest(sample=n):
                t = self.task(n).trace
                checks = [q["Entry"] for _, _, q in t.visibility.calls]
                boundary = next(i for i, q in enumerate(checks) if q["Page"] >= 0x1818)
                self.assertIn(early, [q["Page"] for q in checks[:boundary]])
                self.assertIn(late, [q["Page"] for q in checks[boundary:]])
                self.assertEqual([q["CameraX"] for q in checks], [before] * boundary + [after] * (len(checks) - boundary))
                self.assertEqual({q["CameraY"] for q in checks}, {1024})

    def test_rotor_hold_and_spark_impacts(self):
        def callers(n, page):
            t = self.task(n).trace
            return [t[i - 1] for i, _, q in t.visibility.calls if q["Entry"]["Page"] == page]

        self.assertEqual(callers(349, 0x1318), [0x04EB9D, 0x04EBBC])
        self.assertEqual(callers(350, 0x1318), [0x00DC92])
        self.assertEqual(callers(358, 0x1318), [0x00DC92])
        self.assertEqual(callers(369, 0x1358), [])
        self.assertEqual(callers(369, 0x1398), [0x04F114])
        self.assertEqual(callers(396, 0x1398), [])

    def test_work_before_the_acknowledgement_boundary(self):
        p = self.task(733)
        t = p.trace
        clocks = [cost(*op, dest) for op, dest in zip(t.operations, t[1:] + [p.pc])]
        for trace, count, work in ((t.motion, 13, 13924), (t.visibility, 22, 13676)):
            self.assertEqual(len(trace.calls), count)
            self.assertEqual(sum(sum(clocks[a:b]) for a, b, _ in trace.calls), work)


if __name__ == "__main__":
    unittest.main()
