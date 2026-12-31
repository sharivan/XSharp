"""X3 USA $04:804B. Observe the three independent calls through their own return instructions."""
import os
import unittest

from native_probe import Probe
from x3_task_work import CameraTrace, asm, cost


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class PlayerShoulderChecks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def visit(self, fields):
        p = Probe(self.image, d=0x09D8, db=6)
        for offset, value in fields.items():
            p.put(0x09D8 + offset if offset < 0x100 else offset, value)
        p.trace = trace = CameraTrace(p)
        p.run(0x04804B, stop=(0x048056,), limit=6000)
        clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc])]
        indices = [trace.index(pc) for pc in (0x04804B, 0x04804E, 0x048051, 0x048054)]
        parts = tuple(sum(clocks[a:b]) for a, b in zip(indices, indices[1:]))
        row = trace.services(clocks, [(0, len(trace))], [])
        return trace, clocks, parts, row

    def test_first_gate_controls_delay_and_only_then_checks_the_edge(self):
        for field, value, expected in ((0xAB, 2, 178), (0xB6, 1, 192), (0x1F36, 1, 240),
                                       (0x6E, 1, 286), (0x35, 2, 332), (0xAA, 1, 378),
                                       (0x7E, 1, 438), (0x1F45, 1, 486), (2, 0x18, 548),
                                       (2, 0x42, 580), (0x3A, 0x08, 748)):
            with self.subTest(field=field, value=value):
                trace, clocks, costs, row = self.visit({0x33: 14, 0x3A: 0x20, field: value})
                self.assertEqual(costs, (expected, 220, 218))
                sample = row["Shoulders"]
                self.assertTrue(sample["Selector"])
                self.assertEqual(sample["DelayAfter"], int(field == 0xAB))
                self.assertEqual(sample["Other"], clocks[-1])
                self.assertEqual(row["Measured"], sample["Other"] + sum(costs))

    def test_charges_include_the_short_count_and_empty_meter_exits(self):
        for fields, expected in (
                ({2: 0x2C}, (158, 156)), ({0x33: 4}, (266, 218)),
                ({0x33: 4, 0x58: 1}, (328, 218)), ({0x33: 16, 0x35: 1}, (220, 264)),
                ({0x33: 16}, (220, 310)), ({0x33: 16, 0x58: 2}, (220, 372)),
                ({0x33: 4, 0x58: 1, 0x5B: 1, 0x37: 1, 0x1FBE: 0xC0}, (542, 218)),
                ({0x33: 16, 0x58: 10, 0x5B: 1, 0x37: 0x42, 0x1FCA: 0x80}, (220, 628))):
            with self.subTest(fields=fields):
                _, clocks, costs, row = self.visit(fields)
                self.assertEqual(costs[1:], expected)
                self.assertEqual(row["Shoulders"]["Other"], clocks[-1])

    def test_cut_or_unreviewed_calls_are_not_assigned_to_a_short_path(self):
        trace, clocks, _, _ = self.visit({0x33: 14})
        for windows in ([(0, 3)], [(0, 3), (3, len(trace))]):
            self.assertNotIn("Shoulders", trace.services(clocks, windows, []))
        _, _, costs, row = self.visit({0x33: 16, 0x58: 2, 0x5B: 1, 0x1F71: 1})
        self.assertGreater(costs[2], 6000)
        self.assertNotIn("Shoulders", row)
