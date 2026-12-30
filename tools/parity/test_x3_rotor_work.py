"""X3 rotor and explosion service projection, independent of a game image."""
from types import SimpleNamespace
import unittest

from x3_task_work import RotorTrace


class RotorIntervals(list):
    def __init__(self, entry):
        super().__init__([0xF000, entry, 0x04B94A, 0x02D58A, 0x04CB74, 0x02D636, 0xF004])
        self.display = SimpleNamespace(calls=[(2, 3, "Ticks")])
        self.visibility = SimpleNamespace(calls=[(3, 4), (5, 6)])
        self.collisions = SimpleNamespace(calls=[(4, 5, "Scans")])


class RotorWork(unittest.TestCase):
    def setUp(self):
        self.sample = RotorTrace()
        self.trace = RotorIntervals(self.sample.ROTOR)
        self.probe = SimpleNamespace(d=0x1318, _ram={})
        self.probe.byte = lambda at: self.probe._ram.get(0x7E0000 + at, 0)
        self.probe.word = lambda at: self.probe.byte(at) + 256 * self.probe.byte(at + 1)
        for at, value in ((0, 1), (1, 2), (10, 3), (39, 12), (62, 0x58), (63, 0x0D)):
            self.put(self.probe.d + at, value)
        for at, value in ((0, 1), (1, 2), (10, 6)):
            self.put(0x0D58 + at, value)
        self.summary = dict(Visits=[], Display={}, Visibility=dict(Checks=[dict(Inside=True)]),
                            Collisions=dict(Scans=[dict(Slot=0)]))
        self.work = [62, 750, 232, 484, 1290, 338, 42]

    def put(self, at, value):
        self.probe._ram[0x7E0000 + at] = value

    def project(self):
        return self.sample.project(self.trace, self.summary, self.work, 3100)

    def test_select_owner_at_entry_and_keep_two_windows(self):
        self.sample.observe(self.probe, 1, self.sample.ROTOR)
        self.put(0x0D59, 4)
        self.sample.observe(self.probe, 6, self.trace[6])
        result = self.project()
        self.assertEqual((2350, [self.sample.ROTOR]), (result["Other"], result["DirectEntries"]))
        call, = result["Calls"]
        self.assertEqual((2, 0, 0, 0, 1), tuple(call[key] for key in ("Owner", "Ticks", "Lifetime", "Scan", "Window")))
        self.summary["Collisions"]["Scans"][0]["Slot"] = 0x10D8
        self.assertIsNone(self.project())

    def test_reused_parent_slot_and_missing_return_stay_measured(self):
        self.put(0x0D62, 7)
        self.sample.observe(self.probe, 1, self.sample.ROTOR)
        self.assertIsNone(self.project())
        self.sample.observe(self.probe, 6, self.trace[6])
        self.assertIsNone(self.project())

    def test_a_dying_parent_bypasses_the_receiver(self):
        self.put(0x0D59, 4)
        self.sample.observe(self.probe, 1, self.sample.ROTOR)
        self.sample.observe(self.probe, 4, 0xF004)
        self.work[1] = 634
        result = self.project()
        self.assertEqual(2466, result["Other"])
        self.assertNotIn("Scan", result["Calls"][0])
        self.assertNotIn("Window", result["Calls"][0])

    def test_terminal_explosion_uses_tick_before_release(self):
        self.probe.d = 0x1818
        for at, value in ((0, 1), (1, 1), (10, 2), (11, 5), (22, 8)):
            self.put(self.probe.d + at, value)
        self.trace[1] = self.sample.EXPLOSION
        self.sample.observe(self.probe, 1, self.sample.EXPLOSION)
        self.put(self.probe.d, 0)
        self.sample.observe(self.probe, 3, 0xF004)
        self.summary["Display"]["Ticks"] = [dict(After=dict(Flags=128))]
        self.work[1] = 446
        result = self.project()
        self.assertEqual(2654, result["Other"])
        self.assertNotIn("Window", result["Calls"][0])
        self.summary["Display"]["Ticks"][0]["After"]["Flags"] = 0
        self.assertIsNone(self.project())
