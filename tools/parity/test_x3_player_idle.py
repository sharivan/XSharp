"""Grounded X3 idle dispatch around the independently timed display tick."""
import os
import unittest

import test_x3_player_action_work as actions
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_catfish_scheduler import TaskProbe
from x3_task_work import CameraTrace, cost


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3")
class IdleChecks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = actions.asm.load_game("X3")

    def visit(self, fields):
        base = {2: 0, 0x37: 0, 0x57: 0, 0x58: 0, 0x6F: 0x50}
        trace, counts, restricted = actions.PlayerActionChecks.visit(self, base | fields)
        self.assertNotIn("Idle", restricted)
        return trace.services(counts, [(0, len(trace)-1)], [1])

    def test_resume_and_firing_counters_are_independent(self):
        for resume, firing, clocks, next_fire in (
                (0, 255, 994, 255), (1, 128, 1032, 128), (0, 9, 1054, 8), (1, 1, 1092, 0),
                (255, 127, 1092, 126), (0, 0, 2366, 255), (1, 0, 2404, 255)):
            with self.subTest(resume=resume, firing=firing):
                data = self.visit({0x4F: resume, 0x50: firing})
                self.assertEqual(data["Action"]["Other"], clocks)
                row = data["Idle"]
                self.assertEqual(row["Other"], 0)
                self.assertEqual((row["After"]["Resume"], row["After"]["Fire"]),
                                 (max(0, resume-1), next_fire))
                if firing:
                    self.assertEqual(row["Tick"], 0)
                    self.assertEqual(row["After"]["Frame"], data["Display"]["Ticks"][0]["After"])
                else:
                    self.assertIsNone(row["Tick"])
                    self.assertEqual(row["After"]["Selector"], 0x50)

    def test_setup_skips_both_decrements_and_applies_facing_to_zero(self):
        for facing, clocks in ((0x40, 3430), (0, 3462)):
            data = self.visit({3: 0, 0x4F: 10, 0x50: 1, 0x69: facing})
            self.assertEqual(data["Action"]["Other"], clocks)
            row = data["Idle"]
            self.assertEqual(row["Other"], 0)
            self.assertIsNone(row["Tick"])
            self.assertEqual((row["After"]["Resume"], row["After"]["Fire"],
                              row["After"]["Phase"], row["After"]["Velocity"]), (10, 1, 2, 0))

    def test_unreviewed_decisions_keep_their_charge(self):
        for fields in ({0x37: 1}, {0x5E: 0}, {0x59: 1}, {3: 0, 0x1FD1: 0xDB}):
            data = self.visit(fields)
            self.assertNotIn("Idle", data)
            self.assertGreater(data["Action"]["Other"], 0)

    @unittest.skipUnless(ROOT, "Requires Frost Shield")
    def test_live_player_visits(self):
        scene = load_scene(ROOT, FROST)
        for n, expected in ((14, 994), (79, 994), (177, 1054), (186, 2366),
                            (287, 3430), (288, 1032), (323, 3462)):
            with self.subTest(sample=n):
                p = TaskProbe(self.image, scene.sample(n - 1))
                begin = p.admit(scene.pad(n), word(scene.sample(n), 0x02FD))
                p.run(begin, stop=(0x9987,), limit=20000)
                p.trace = trace = CameraTrace(p)
                p.run(0x9987, stop=(0x9C54,), limit=45000)
                counts = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc])]
                data = trace.sweep(counts)
                before = next(data[k]["Other"] for k in ("Markers", "Sparks", "Dust", "Arcs", "Action") if k in data)
                self.assertEqual(before - data["Idle"]["Other"], expected)
                if n in (14, 79):
                    self.assertEqual(data["Idle"]["Other"], 0)
