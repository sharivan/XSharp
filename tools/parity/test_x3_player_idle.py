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

    def test_fragment_wait_keeps_the_neutral_tick_with_one_or_two_slots(self):
        for slots in (1, 2):
            for fire in (0, 0x40):
                with self.subTest(slots=slots, fire=fire):
                    data = self.visit({0x7D: slots, 0x1F35: 1, 0x37: fire, 0x50: 255})
                    idle = data["Idle"]
                    # $AB6A returns early, but $A617 still sees the expired firing timer.
                    self.assertEqual(idle["Other"], 2498)
                    self.assertEqual(data["Action"]["Other"] - idle["Other"], 994)
                    self.assertEqual((idle["Tick"], idle["After"]["Fire"]), (0, 255))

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

    @unittest.skipUnless(ROOT, "Requires Frost Shield")
    def test_walk_release_retains_the_old_cell_and_speed_until_idle_setup(self):
        scene = load_scene(ROOT, FROST)
        for n, speed, pose, next_pose in (
                (286, 376, 9, 0), (322, -376, 6, 0), (4066, 376, 15, 49),
                (4086, -376, 17, 49), (5013, 376, 3, 0)):
            with self.subTest(sample=n):
                previous = scene.sample(n - 1)
                for task in (n, n + 1):
                    p = TaskProbe(self.image, scene.sample(task - 1))
                    begin = p.admit(scene.pad(task), word(scene.sample(task), 0x02FD))
                    p.run(begin, stop=(0x9987,), limit=20000)
                    p.trace = t = CameraTrace(p)
                    p.run(0x9987, stop=(0x9C54,), limit=45000)
                    counts = [cost(*op, pc) for op, pc in zip(t.operations, t[1:] + [p.pc])]
                    j = t.index(0x048241) + 1
                    end = t.index(0x048244, j)
                    self.assertEqual((0, 10), (p.byte(0x9DA), p.byte(0xA27)))
                    self.assertEqual(word(previous, 0x9DD), p.word(0x9DD))
                    if task == n:
                        self.assertEqual((0x0483E3, 888), (t[j], sum(counts[j:end])))
                        self.assertEqual((0, pose, previous[0x9EB], speed & 65535),
                                         (p.byte(0x9DB), p.byte(0x9EF) & 127, p.byte(0x9EB), p.word(0x9F2)))
                        self.assertNotIn(0x04B94A, t[j:end])
                    else:
                        self.assertEqual((0x0482C7, 3430 if speed > 0 else 3462), (t[j], sum(counts[j:end])))
                        self.assertEqual((2, next_pose, 0), (p.byte(0x9DB), p.byte(0x9EF) & 127, p.word(0x9F2)))
                        self.assertIn(0x04A680, t[j:end])

    def test_armed_idle_repeats_only_the_last_cell_and_restores_before_ticking(self):
        for pose, ticks, firing, work, next_pose, next_ticks in (
                (49, 2, 13, 1286, 49, 1), (49, 1, 12, 1860, 50, 2),
                (50, 2, 11, 1286, 50, 1), (50, 1, 2, 1968, 50, 2),
                (50, 1, 0, 2366, 0, 80)):
            with self.subTest(pose=pose, ticks=ticks, firing=firing):
                fields = {2: 0, 3: 2, 0x37: 0, 0x57: 0, 0x58: 0, 0x6F: 0, 0x11: 0x62,
                          0x50: firing, 0x0F: 0 if pose == 49 else 128, 0x13: ticks,
                          0x14: 0x4B if pose == 49 else 0x4E, 0x15: 0xCF, 0x17: pose}
                trace, clocks, _ = actions.PlayerActionChecks.visit(self, fields)
                begin, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                self.assertEqual(work, sum(clocks[begin+1:end]))
                self.assertEqual((next_pose, next_ticks, (firing-1) & 255),
                                 (trace.cpu.byte(0x09EF) & 127, trace.cpu.byte(0x09EB), trace.cpu.byte(0x0A28)))
                self.assertEqual(bool(firing), 0x04B94A in trace)

    def test_firing_lead_in_rebinds_image_49_only_on_entry(self):
        for right in (False, True):
            for count, work, remaining in ((0, 4454, 4), (3, 1734, 1), (1, 828, 2)):
                with self.subTest(right=right, count=count):
                    fields = {2: 2, 3: 2 if count else 0, 0x37: 1 if right else 2, 0x57: 0,
                              0x58: 0, 0x6F: 0, 0x69: 64 if right else 0, 0x11: 0x62 if right else 0x22,
                              0x50: 13, 0x4E: count, 0x13: 2, 0x14: 0x4B, 0x15: 0xCF, 0x17: 49,
                              0x1A: 0, 0x1B: (1 if right else 255) if count else 0}
                    trace, clocks, _ = actions.PlayerActionChecks.visit(self, fields)
                    begin, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                    extra = {0: 16, 3: 48, 1: 54}[count] if right else 0
                    self.assertEqual(work + extra, sum(clocks[begin+1:end]))
                    self.assertEqual((49, remaining, 13 if count == 1 else 12),
                                     (trace.cpu.byte(0x09EF) & 127, trace.cpu.byte(0x09EB), trace.cpu.byte(0x0A28)))
                    self.assertEqual(int(count == 0), trace.count(0x04B967))
