"""X3 Earth Commander, synthetic owner and projectile headers."""
from types import SimpleNamespace
import unittest

from x3_task_work import EarthCommanderTrace


class CommanderIntervals(list):
    def __init__(self):
        super().__init__([0xF100, EarthCommanderTrace.ENTRY, 0x02D78E, 0x04B94A,
                          0x04CB74, 0x04CC5C, 0x02D636, 0xF104])
        self.motion = SimpleNamespace(calls=[(2, 3)])
        self.display = SimpleNamespace(calls=[(3, 4, "Ticks")])
        self.collisions = SimpleNamespace(calls=[(4, 5, "Scans"), (5, 6, "Pairs")])
        self.visibility = SimpleNamespace(calls=[(6, 7)])


class CommanderWork(unittest.TestCase):
    def setUp(self):
        self.trace = CommanderIntervals()
        self.sample = EarthCommanderTrace()
        self.probe = SimpleNamespace(d=0x0D58, _ram={})
        self.probe.byte = lambda at: self.probe._ram.get(0x7E0000 + at, 0)
        self.probe.word = lambda at: self.probe.byte(at) + 256 * self.probe.byte(at+1)
        for at, value in ((0, 1), (1, 2), (10, 6), (14, 1), (39, 5), (57, 7), (60, 24), (61, 19)):
            self.put(self.probe.d+at, value)
        self.child(0, 3)
        self.put(0x1319, 2)
        self.summary = dict(Visits=[], Motion={}, Visibility={}, Display={},
                            Collisions=dict(Scans=[dict(Slot=0)], Pairs=[dict(Result=dict(Hit=False))]))
        self.work = [62, 2550, 724, 232, 1000, 2232, 842, 42]

    def put(self, at, value):
        self.probe._ram[0x7E0000 + at] = value

    def child(self, index, kind):
        base = self.sample.SLOTS[index]
        for at, value in ((0, 1), (10, kind), (62, 0x58), (63, 0x0D)):
            self.put(base+at, value)

    def observe(self, index):
        self.sample.observe(self.probe, index, self.trace[index], self.trace[index-1])

    def project(self):
        return self.sample.project(self.trace, self.summary, self.work, 12000)

    def test_owner_is_read_after_the_projectile_pass_before_the_body(self):
        self.observe(1)
        self.put(0x1319, 4)
        self.observe(7)
        result = self.project()
        call, = result["Calls"]
        self.assertEqual((9450, 2, None, None),
                         (result["Other"], call["Rotor"], call["Occupied"], call["Allocated"]))
        self.assertEqual([self.sample.ENTRY], result["DirectEntries"])
        self.summary["Collisions"]["Pairs"][0]["Result"]["Hit"] = True
        self.assertIsNone(self.project())

    def test_nonzero_second_byte_blocks_the_slot(self):
        self.put(self.probe.d+57, 0)
        self.put(0x1399, 2)
        self.observe(1)
        self.child(1, 4)
        self.child(3, 4)
        self.observe(7)
        self.work[1] = 6924
        result = self.project()
        call, = result["Calls"]
        self.assertEqual((5076, 5, 10), (result["Other"], call["Occupied"], call["Allocated"]))

    def test_reused_slot_or_unrelated_child_invalidates_owner_link(self):
        self.put(0x1318+62, 0x98)
        self.observe(1)
        self.observe(7)
        self.assertIsNone(self.project())
        self.sample = EarthCommanderTrace()
        self.put(0x1318+62, 0x58)
        self.put(0x1319, 4)
        self.observe(1)
        self.child(1, 4)
        self.child(2, 9)
        self.observe(7)
        self.assertIsNone(self.project())

    def test_missing_or_reordered_services_remain_measured(self):
        self.observe(1)
        self.assertIsNone(self.project())
        self.observe(7)
        self.trace.motion.calls = [(4, 5)]
        self.assertIsNone(self.project())
        self.trace.motion.calls = []
        self.assertIsNone(self.project())

    def test_setup_can_fail_to_reserve_a_rotor(self):
        for i in range(8):
            self.child(i, 4)
        self.put(self.probe.d+1, 0)
        self.observe(1)
        self.trace[2] = 0xF104
        self.observe(2)
        self.work[1] = 5414
        result = self.project()
        call, = result["Calls"]
        self.assertEqual((6586, 255, 0), (result["Other"], call["Occupied"], call["Allocated"]))


if __name__ == "__main__":
    unittest.main()
