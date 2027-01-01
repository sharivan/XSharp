"""X3 $04:8054..8241 before the sustained charge phase."""
import os
import unittest

import test_x3_player_action_work as actions
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_catfish_scheduler import TaskProbe
from x3_task_work import CameraTrace, cost


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3")
class TapChecks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = actions.asm.load_game("X3")

    def visit(self, fields):
        base = {2: 0, 0x37: 0, 0x57: 0, 0x58: 0, 0x6F: 0x50}
        trace, counts, restricted = actions.PlayerActionChecks.visit(self, base | fields)
        self.assertNotIn("Taps", restricted)
        return trace.services(counts, [(0, len(trace)-1)], [1])

    def prep(self, fields, expected):
        data = self.visit(fields)
        self.assertNotIn("Prepare", data["Action"])
        before = data.get("Idle", data["Action"])["Other"]
        row = data["Taps"]
        self.assertEqual(before - row["Other"], expected)
        return row

    def test_pickup_dispatch_reads_taps_without_replacing_the_saved_action(self):
        for edge, timer, mask, victory, expected in (
                (2, 0, 0, 0, (12, 2, 2)), (8, 0, 0, 0, (12, 8, 2)),
                (10, 0, 0, 0, (12, 2, 2)), (2, 12, 2, 0, (11, 2, 2)),
                (1, 12, 2, 0, (11, 2, 2)), (0, 1, 2, 0, (0, 2, 0)),
                (2, 12, 2, 1, (12, 2, 2))):
            with self.subTest(edge=edge, timer=timer, victory=victory):
                cpu = actions.Probe(self.image, d=0x09D8, db=6, s=0x130)
                for offset, value in ((1, 2), (2, 0x18), (3, 2), (0x37, edge), (0x3B, edge),
                                      (0x51, timer), (0x53, mask), (0x54, 2 if timer else 0)):
                    cpu.put(cpu.d + offset, value)
                cpu.put(0x1F36, victory)
                cpu.trace = trace = CameraTrace(cpu)
                cpu.run(0x04A8C8)
                self.assertEqual((0x18, 2), (cpu.byte(cpu.d + 2), cpu.byte(cpu.d + 3)))
                self.assertEqual(expected, tuple(cpu.byte(cpu.d + n) for n in (0x51, 0x53, 0x54)))
                self.assertEqual(not victory and bool(edge & mask), 0x04A93F in trace)

    def test_first_direction_expiry_and_lock(self):
        for edge, clocks, direction in ((1, 3264, 1), (8, 3254, 8), (9, 3264, 1)):
            row = self.prep({0x3B: edge}, clocks)
            self.assertEqual((row["After"]["Mask"], row["After"]["Window"], row["After"]["Phase"]),
                             (direction, 12, 2))
        for timer, clocks, phase in ((12, 3180, 2), (1, 3204, 0), (0, 3180, 2)):
            row = self.prep({0x54: 2, 0x53: 2, 0x51: timer}, clocks)
            self.assertEqual((row["After"]["Window"], row["After"]["Phase"]), ((timer - 1) & 255, phase))
        self.prep({0x6E: 1}, 2870)
        self.prep({0x6E: 1, 0x3B: 2}, 3034)

    def test_phase_two_hold_and_release_preserve_the_preparation_boundary(self):
        for fields, clocks, level, timer in (
                ({0x37: 64}, 3216, 2, 0), ({0x37: 64, 0x3B: 64}, 3262, 2, 0),
                ({0x37: 64, 0x58: 2, 0x57: 18}, 3242, 2, 19),
                ({0x37: 64, 0x58: 2, 0x57: 255}, 3242, 2, 0),
                ({0x58: 2, 0x57: 7}, 3094, 0, 7)):
            row = self.prep(fields, clocks)
            self.assertEqual((row["After"]["Level"], row["After"]["Timer"]), (level, timer))
            self.assertNotIn("Threshold", row)

    def test_first_charge_threshold_prices_command_wrap_and_allocation_failure(self):
        for first, gate, clocks in ((0, 0, 4538), (1, 0, 4712), (11, 0, 6452), (12, 0, 6468), (0, 1, 3530)):
            fields = {0x37: 64, 0x58: 2, 0x57: 19, 0x87: gate, 0x09D3: 30, 0xA5: 8, 0x82: 8}
            fields.update({0xB48 + 32*i: 1 for i in range(first)})
            row = self.prep(fields, clocks)
            self.assertEqual((row["After"]["Level"], row["After"]["Timer"]), (4, 20))
            event = row["Threshold"]
            self.assertEqual((event["Next"], event["LatchAfter"]), (30, 8) if gate else (0, 9))
            self.assertEqual(event["Command"], None if gate else 2)
            self.assertEqual(event["Slot"], None if gate or first == 12 else 0xFF)
            self.assertEqual(event["Family"], None if gate or first == 12 else 1)

    def test_other_owners_keep_their_work(self):
        for fields in ({}, {0x37: 64, 0x58: 4}, {0x37: 64, 0x8F: 1},
                       {0x3B: 1, 0x53: 1, 0x54: 2}, {0x54: 2, 0x3A: 128}):
            self.assertNotIn("Taps", self.visit(fields))

    @unittest.skipUnless(ROOT, "Requires Frost Shield")
    def test_live_prefix(self):
        scene = load_scene(ROOT, FROST)
        for n, expected in ((80, None), (81, 3264), (82, 3180), (93, 3204), (168, 3262),
                            (169, 3242), (176, 3094), (220, 3180), (351, 2870),
                            (358, 3034), (359, None), (609, 3342), (683, 4538), (733, None), (4214, 3406)):
            with self.subTest(sample=n):
                p = TaskProbe(self.image, scene.sample(n - 1))
                begin = p.admit(scene.pad(n), word(scene.sample(n), 0x02FD))
                p.run(begin, stop=(0x9987,), limit=20000)
                p.trace = trace = CameraTrace(p)
                p.run(0x9987, stop=(0x9C54,), limit=45000)
                counts = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc])]
                actor = trace.project_actors(counts)
                data = actor.get("Restricted") or actor["CameraVisit"]["Sweep"]
                if expected is None:
                    self.assertNotIn("Taps", data)
                    continue
                before = next(data[k]["Other"] for k in ("Recovery", "Idle", "Markers", "Sparks", "Dust", "Arcs", "Action")
                              if k in data)
                self.assertEqual(before - data["Taps"]["Other"], expected)
                if n == 220:
                    # The separate $01:A672 Frost projectile is still running.
                    self.assertEqual(data["Taps"]["Other"], 1154)
                if n == 683:
                    self.assertEqual(data["Taps"]["Other"], 0)

    def test_fresh_direction_starts_one_window_during_a_full_charge(self):
        for edge, extra, direction in ((0, 0, 0), (1, 164, 1), (2, 164, 2), (8, 154, 8), (10, 164, 2)):
            with self.subTest(edge=edge):
                fields = {0x37: 0x40 | edge, 0x3B: edge, 0x57: 201, 0x58: 10}
                trace, clocks, _ = actions.PlayerActionChecks.visit(self, fields)
                start, end, arm, resume = (trace.index(pc) for pc in
                                           (0x048054, 0x048241, 0x04AF13, 0x04AB6A))
                self.assertEqual(3192 + extra, sum(clocks[start:arm]) + sum(clocks[resume:end+1]))
                self.assertEqual((201, 10), (trace.cpu.byte(0x0A2F), trace.cpu.byte(0x0A30)))
                if edge:
                    self.assertEqual((12, direction, 2), tuple(trace.cpu.byte(0x09D8+n) for n in (0x51, 0x53, 0x54)))
