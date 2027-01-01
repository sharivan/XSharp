"""Isolated X3 USA controls for the two player dispatches and the common return."""
import os
import unittest

from native_probe import Probe
from x3_player_action import PlayerActionTrace
from x3_task_work import CameraTrace, asm, cost


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class PlayerActionChecks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def visit(self, fields):
        p = Probe(self.image, d=0x9D8, db=6, s=0x130)
        # Ground walk, held fire, ordinary arms, no script transition.
        values = {1: 2, 2: 4, 3: 2, 0x13: 4, 0x1A: 0x78, 0x1B: 1, 0x27: 21, 0x2E: 0x3B,
                  0x33: 14, 0x37: 0x41, 0x50: 0xFF, 0x57: 69, 0x58: 4, 0x5A: 4, 0x5B: 4,
                  0x5E: 4, 0x69: 0x40, 0x7E: 0x40, 0x1FD1: 0xDA, 0x1FD2: 22}
        for offset, value in (values | fields).items():
            p.put(p.d+offset if offset < 0x100 else offset, value)
        p.trace = trace = CameraTrace(p)
        p.run(0x048054, stop=(0x048059,), limit=10000)
        # The observer needs $8059 to sample the result, but this call
        # ends before its execution and thus excludes the crossing check.
        p.executed[p.pc, p.p & 0x30] = asm.decode(p.image, p.pc, p.m, p.ix)
        trace.append(p.pc)
        clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [0x04B180])]
        return trace, clocks, trace.services(clocks, [(0, len(trace)-1)], [])

    def test_ordinary_walk_keeps_charged_and_idle_paths_separate(self):
        for fields, expected, timer, charge in (
                ({}, 5510, 70, 4), ({0x57: 79}, 5626, 80, 6), ({0x57: 255}, 5510, 0, 4),
                ({0x58: 6, 0x57: 139}, 5888, 140, 8), ({0x37: 1, 0x58: 0}, 5368, 0, 0)):
            with self.subTest(fields=fields):
                _, _, sweep = self.visit(fields)
                self.assertEqual(expected, sweep["Motion"]["Other"])
                action = sweep["Action"]
                self.assertEqual(0, action["Other"])
                self.assertEqual((timer, charge), (action["Prepare"]["TimerAfter"], action["Prepare"]["LevelAfter"]))
                self.assertEqual(0, action["AfterAC"])

    def test_full_charge_holds_rewrite_the_counter_only_on_the_ordinary_path(self):
        # The palette and the dash terrain reads have their own clocks.
        # Include both indexed JSRs in the preparation interval.
        for timer in (0, 1, 199, 200, 201, 202, 255):
            for start in (False, True):
                with self.subTest(timer=timer, start=start):
                    fields = {0x58: 10, 0x57: timer, 5: 20, 8: 40, 0x11: 0x62}
                    if start:
                        fields.update({0x36: 128, 0x3A: 128})
                    trace, clocks, _ = self.visit(fields)
                    self.assertIn(0x04AD32, trace)
                    self.assertEqual((10, 201), (trace.cpu.byte(0x0A30), trace.cpu.byte(0x0A2F)))
                    begin, select, palette, resume = (trace.index(pc) for pc in
                        (0x048054, 0x048241, 0x04AF13, 0x04AB6A))
                    terrain = PlayerActionTrace.terrain(trace, clocks, begin, select,
                                                         (0x04CA04, 0x04CA20) if start else ())
                    self.assertIsNotNone(terrain)
                    work = sum(clocks[begin:palette]) + sum(clocks[resume:select+1]) - terrain
                    self.assertEqual(4770 if start else 3192, work)
        for blocked in ({0x7D: 1}, {0x33: 0x12}):
            trace, _, _ = self.visit({0x58: 10, 0x57: 200} | blocked)
            self.assertNotIn(0x04AD32, trace)
            self.assertEqual(200, trace.cpu.byte(0x0A2F))
        released, _, _ = self.visit({0x58: 10, 0x57: 200, 0x37: 1})
        self.assertNotIn(0x04AD32, released)
        self.assertEqual(0, released.cpu.byte(0x0A30))

    def test_facing_velocity_and_terrain_thresholds_change_the_walk_body(self):
        for fields, expected in (({0x37: 0x42}, 5488), ({0x2E: 0}, 5312), ({0x2E: 3}, 5432),
                                 ({0x2E: 9}, 5536), ({0x1B: 0xFF}, 5520), ({0x1A: 0, 0x1B: 0}, 5526)):
            with self.subTest(fields=fields):
                _, _, sweep = self.visit(fields)
                self.assertEqual(expected, sweep["Motion"]["Other"])
                self.assertEqual(0, sweep["Action"]["Other"])

    def test_incomplete_or_alternate_paths_are_left_measured(self):
        _, _, alternate = self.visit({0x50: 0})
        self.assertNotIn("Walk", alternate["Action"])
        _, _, unpriced = self.visit({0x58: 2})
        self.assertNotIn("Prepare", unpriced["Action"])
        trace, clocks, _ = self.visit({})
        for begin, end in ((1, len(trace)-1), (0, len(trace)-2)):
            self.assertNotIn("Action", trace.services(clocks, [(begin, end)], []))
