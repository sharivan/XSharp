"""Distinguish empty sweep services from dispatch, interrupted visits and nested work."""

import os
import unittest
from native_probe import Probe
from x3_task_work import CameraTrace, asm, cost


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class SweepCallProjection(unittest.TestCase):
    def run_sweep(self, vehicle=0, anchor=0, skip=()):
        cpu = Probe(asm.load_game("X3"), d=0, db=6)
        cpu.put(0xCC8, vehicle)
        cpu.put(0x9FF, 18)
        cpu.put(0x1F42, anchor, 2)
        cpu.put(0x1E5D, 1394, 2)
        cpu.put(0x1E60, 1024, 2)
        if anchor:
            cpu.put(anchor + 5, 1442, 2)
            cpu.put(anchor + 8, 1000, 2)
            cpu.put(anchor + 18, 3, 2)
            cpu.put(anchor + 20, 0xFFFF, 2)
        cpu.trace = trace = CameraTrace(cpu)
        # Preserve all call sites. Only the two selected services run.
        hooks = dict.fromkeys((0x048000, 0x04B58A, 0xDFC6, 0xE0C6, *skip), lambda _: None)
        cpu.run(0xD957, hooks=hooks, limit=8000)
        clocks = [cost(*op, dest) for op, dest in zip(trace.operations, trace[1:] + [cpu.pc])]
        return trace, clocks

    def test_both_short_calls_are_distinct_from_their_jsr(self):
        trace, clocks = self.run_sweep()
        sweep = trace.sweep(clocks)
        self.assertEqual(dict(Vehicle=0, Anchor=dict(Owner=0), Other=0), sweep["Services"])
        self.assertEqual(96 + 148, sweep["Measured"])
        self.assertGreater(sum(clocks), sweep["Measured"])
        # A split inside a call keeps just that work in the measured remainder.
        split = trace.index(0xDA3E)
        result = trace.services(clocks, [(0, split), (split, len(trace))], [])
        self.assertEqual(dict(Anchor=dict(Owner=0), Other=sum(clocks)-148), result["Services"])

    def test_omitted_or_occupied_vehicle_does_not_receive_the_empty_cost(self):
        for skip in ((0xDA3B,), (0xDD27,), (0xDA3B, 0xDD27)):
            trace, clocks = self.run_sweep(skip=skip)
            sweep = trace.sweep(clocks)
            if len(skip) == 2:
                self.assertNotIn("Services", sweep)
            else:
                only = dict(Vehicle=0) if 0xDD27 in skip else dict(Anchor=dict(Owner=0))
                self.assertEqual(dict(only, Other=0), sweep["Services"])
        for state in (1, 128):
            trace, clocks = self.run_sweep(vehicle=state)
            sweep = trace.sweep(clocks)
            self.assertNotIn("Vehicle", sweep["Services"])
            self.assertEqual(sweep["Measured"] - 148, sweep["Services"]["Other"])
            self.assertGreater(sweep["Services"]["Other"], 96)

    def test_active_anchor_records_the_values_before_the_pointer_is_consumed(self):
        trace, clocks = self.run_sweep(anchor=0x1098)
        sweep = trace.sweep(clocks)
        self.assertEqual(96 + 568, sweep["Measured"])
        self.assertEqual(dict(Vehicle=0, Other=0, Anchor=dict(
            Owner=0x1098, CameraX=1394, CameraY=1024, X=1442, Y=1000, ReferenceX=3,
            ReferenceY=0xFFFF, After=0, ScrollX=0xFFD3, ScrollY=23)), sweep["Services"])
