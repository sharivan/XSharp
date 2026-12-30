"""X3 launched health, synthetic service inputs without a game image."""
from types import SimpleNamespace
import unittest

from x3_task_work import HealthItemTrace


class ItemIntervals(list):
    def __init__(self):
        super().__init__([0xF100, HealthItemTrace.ENTRY, 0x02D58A, 0x02D6F8, 0x02D636,
                          0x04C0F7, 0x04CC5C, 0xF104])
        self.visibility = SimpleNamespace(calls=[(2, 3), (4, 5)])
        self.motion = SimpleNamespace(calls=[(3, 4)])
        self.contacts = [(5, 6)]
        self.collisions = SimpleNamespace(calls=[(6, 7, "Pairs")])


class ItemWork(unittest.TestCase):
    def setUp(self):
        self.trace = ItemIntervals()
        self.sample = HealthItemTrace()
        self.probe = SimpleNamespace(d=0x1548, _ram={})
        self.probe.byte = lambda at: self.probe._ram.get(0x7E0000 + at, 0)
        for at, value in ((0, 1), (1, 2), (2, 2), (3, 1), (10, 2), (11, 2), (29, 255), (38, 255)):
            self.put(self.probe.d+at, value)
        for at, value in ((0x9FF, 19), (0x1FD2, 22), (0x1FB7, 0x80), (0xA42, 20)):
            self.put(at, value)
        checks = [dict(Inside=True, Entry=dict(Kind=k)) for k in (0, 4)]
        self.summary = dict(Visits=[], Motion={}, Visibility=dict(Checks=checks),
                            Terrain=dict(Contacts=[dict(Flags=4)]), Collisions=dict(Pairs=[dict(Result=dict(Hit=False))]))
        self.work = [62, 1820, 412, 1192, 842, 6300, 2232, 42]

    def put(self, at, value):
        self.probe._ram[0x7E0000 + at] = value

    def observe(self, index):
        self.sample.observe(self.probe, index, self.trace[index], self.trace[index-1])

    def project(self):
        return self.sample.project(self.trace, self.summary, self.work, 3000)

    def test_body_omits_nested_services_and_keeps_the_input_meters(self):
        self.observe(1)
        self.put(0x09FF, 20)
        self.observe(7)
        result = self.project()
        self.assertEqual((1180, [self.sample.ENTRY]), (result["Other"], result["DirectEntries"]))
        call, = result["Calls"]
        self.assertEqual((19, 20), (call["Meters"]["Health"], call["Health"]))
        self.assertEqual((0, 0, 1, 0, 0), tuple(call[k] for k in ("Lifetime", "Move", "Window", "Contact", "Pair")))

    def test_missing_probe_or_failed_window_cannot_bill_the_item(self):
        self.observe(1)
        self.observe(7)
        self.summary["Visibility"]["Checks"][0]["Inside"] = False
        self.assertIsNone(self.project())
        self.summary["Visibility"]["Checks"][0]["Inside"] = True
        self.trace.contacts.clear()
        self.assertIsNone(self.project())

    def test_require_return_to_own_caller(self):
        self.observe(1)
        self.sample.observe(self.probe, 5, 0xF234, 0x04C0F7)
        self.assertIsNone(self.project())
        self.observe(7)
        self.assertIsNotNone(self.project())
        self.summary["Wrappers"] = dict(Calls=[])
        self.assertIsNone(self.project())

    def test_hold_retains_the_saved_action_and_skips_terrain(self):
        for at, value in ((0, 129), (2, 6), (3, 4), (38, 4)):
            self.put(self.probe.d + at, value)
        self.observe(1)
        self.put(0xA42, 0)
        self.put(0xA7B, 0x94)
        self.trace[3] = 0xF104
        self.observe(3)
        self.work[1] = 1600
        result = self.project()
        call, = result["Calls"]
        self.assertEqual((1400, 20, 0x94), (result["Other"], call["Meters"]["SavedAction"], call["Request"]))
        self.assertNotIn("Contact", call)

    def test_unsupported_placed_item_and_stale_owner_do_not_establish_links(self):
        self.put(self.probe.d+11, 0x80)
        self.observe(1)
        self.observe(7)
        self.assertIsNone(self.project())
        self.sample = HealthItemTrace()
        self.probe.d += 1
        self.observe(1)
        self.observe(7)
        self.assertIsNone(self.project())


if __name__ == "__main__":
    unittest.main()
