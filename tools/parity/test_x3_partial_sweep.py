"""Recover only complete X3 service bodies on an interrupted sweep."""
from types import SimpleNamespace
import unittest

from x3_task_work import CameraTrace, EnvironmentTrace


class Trace(list):
    def __init__(self, pcs):
        super().__init__(pcs)
        self.visibility = SimpleNamespace(calls=[(2, 3)])
        self.display = SimpleNamespace(calls=[(3, 4, "Ticks")])
        self.collisions = SimpleNamespace(calls=[(4, 5, "Pairs")])


class PartialSweep(unittest.TestCase):
    def setUp(self):
        self.sample = EnvironmentTrace()
        self.trace = Trace([0xF000, self.sample.PLATFORM, 0x02D636, 0x04B94A, 0x04CC5C, 0xF004,
                            0xF100, self.sample.PALETTE, 0xF104])
        self.costs = [46, 1130, 294, 232, 2286, 42, 46, 1066, 42]
        self.input = dict(Visits=[], Visibility={}, Display={}, Collisions={})
        player = dict(X=128, Y=128, Health=16)
        platform = bytearray(64)
        platform[1], platform[10] = 2, 0x37
        palette = bytearray(32)
        palette[1], palette[10] = 4, 0x33
        self.sample.calls = [(1, 5, self.sample.PLATFORM, 0x0D18, platform, platform, player),
                             (7, 8, self.sample.PALETTE, 0x1818, palette, palette, player)]

    def result(self):
        return self.sample.project(self.trace, self.input, self.costs, 2700)

    def test_partial_visit_retains_admission_and_nested_work(self):
        result = self.result()
        self.assertIsNotNone(result)
        self.assertEqual((504, 0), (result["Other"], result["Skipped"]))
        self.assertEqual([self.sample.PLATFORM, self.sample.PALETTE], result["DirectEntries"])
        self.assertEqual(2, len(result["Calls"]))
        self.assertEqual([0, 0, 0], [result["Calls"][0][k] for k in ("Window", "Ticks", "Pair")])
        self.assertNotIn("Pair", result["Calls"][1])

    def test_missing_return_or_actor_pair_keeps_the_original_interval(self):
        self.sample.active = object()
        self.assertIsNone(self.result())
        self.sample.active = None
        self.input.pop("Collisions")
        self.assertIsNone(self.result())

    def test_ordinary_masks_require_the_regular_wrappers(self):
        self.input["Visits"] = [0] * 8
        self.assertIsNone(self.result())

    def test_nested_or_unmatched_entry_keeps_the_original_interval(self):
        self.trace[0] = 0x018000
        self.assertIsNone(self.result())
        self.trace[0] = 0xF000
        self.sample.calls.pop()
        self.assertIsNone(self.result())


class PlayerPost(unittest.TestCase):
    def setUp(self):
        self.trace = Trace([0xDA01, 0x04B58A, 0x04C0F7, 0x04C116, 0x04B597, 0xDA05])
        self.trace.camera = {"X": 128, "Y": 96}
        self.trace.contacts = [(-2, 0, {"Page": 0x1118}), (2, 4, {"Page": 0x09D8})]
        self.result = {"Terrain": {"Contacts": [row[2] for row in self.trace.contacts]}}
        self.clocks = [62, 186, 5000, 48, 282, 38]

    def post(self):
        return CameraTrace.player_post(self.trace, self.result, self.clocks, 2000)

    def test_only_the_outer_interval_moves(self):
        # The two nested costs and both caller instructions stay separate.
        self.assertEqual({"Contact": 1, "Other": 1532}, self.post())
        self.clocks[2] += 1000
        self.assertEqual({"Contact": 1, "Other": 1532}, self.post())

    def test_camera_and_exactly_one_completed_player_contact_are_required(self):
        camera = self.trace.camera
        self.trace.camera = None
        self.assertIsNone(self.post())
        self.trace.camera = camera
        self.trace.contacts.append(self.trace.contacts[-1])
        self.assertIsNone(self.post())
        del self.trace.contacts[1:]
        self.assertIsNone(self.post())

    def test_another_caller_or_an_unmatched_return_stays_measured(self):
        self.trace[0] = 0xF000
        self.assertIsNone(self.post())
        self.trace[0] = 0xDA01
        self.trace.pop()
        self.assertIsNone(self.post())
