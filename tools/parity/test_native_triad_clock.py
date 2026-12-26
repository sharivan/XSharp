"""Charged Triad launch, contact thresholds and independently aligned clock checks."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_triad_clock as probe
from test_x3_bank01_pickups import foreground


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class TriadClockTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.native = probe.native()
        cls.rows, cls.hashes = probe.visits.recorded(probe.DEST, probe.CASES)

    def test_regenerate_evidence(self):
        probe.asm.verify(probe.documents(self.native, self.rows, self.hashes), probe.DEST)

    def test_ground_and_long_fall_meet_at_the_same_contact_clock(self):
        data = probe.analyze(self.native, self.rows)
        self.assertEqual(sum(map(len, self.native.values())), 882)
        self.assertEqual(sum(map(len, self.rows.values())), 893)
        for key, contact, energy in (("ground", 0, 6400), ("air", 28, 6656)):
            case = data[key]
            for host in ("cpu", "managed"):
                trial = case[host]
                self.assertEqual((trial["contact"], trial["energy"]), (contact, energy))
            self.assertEqual({k: v for k, v in case["managedMinusCpu"].items() if v}, {"firstPose": -1})
        self.assertIsNone(data["ground"]["movement"]["firstUnequalY"])
        self.assertEqual(data["air"]["movement"], dict(firstUnequalY=1, launchDeltaY=0,
                                                     maxAbsDeltaY=1472, atCpuContact=-64))

    def test_adjacent_gap_controls_preserve_script_intervals(self):
        data = probe.analyze(self.native, self.rows)
        for name, cpu, managed in (("edge5", 0, 6), ("edge6", 2, 7)):
            case = data[name]
            self.assertEqual((case["cpu"]["contact"], case["managed"]["contact"]), (cpu, managed))
            self.assertEqual(case["managedMinusCpu"]["marker20"], managed - cpu)
            self.assertEqual(case["managedMinusCpu"]["removed"], managed - cpu)
        for case in data.values():
            for host in ("cpu", "managed"):
                row = case[host]
                self.assertEqual(row["enabled"], 186)
                self.assertEqual(row["relative"], dict(firstPose=int(host == "cpu"), marker20=24,
                                                       active=25, marker40=84, left=84, right=84,
                                                       terminal=210, exit=211, removed=212))
            self.assertEqual(case["differentAfterContact"], {"pose": [], "marker": [], "damage": []})

    def test_separate_floor_read_extends_from_four_to_six_or_zero(self):
        p = foreground(probe.asm.load_game("X3"), 1, 1)
        p.d = 0x09D8
        for address, value in ((0x09D8, 0x0201), (0x09DA, 0x72), (0x09DD, 2495), (0x09FA, 2495),
                               (0x09F4, 0xFF80), (0x09F8, 0xB404)):
            p.put(address, value, 2)
        p.put(0x09DF, 192)
        for flag, suppress, reach in ((0x80, 0, 6), (0, 0, 4), (0x80, 8, 0)):
            for gap in range(8):
                p.put(0x1F2E, flag)
                p.put(0x0A07, suppress)
                p.put(0x09E0, 1439 - gap, 2)
                p.put(0x09FC, 1439 - gap, 2)
                p.run(0x04C0F7, limit=3000)
                self.assertEqual(0x04C185 in p.trace, bool(flag))
                self.assertEqual(0x04C18C in p.trace, bool(suppress))
                self.assertEqual((p.word(0x09E0), p.byte(0x09DF), p.byte(0x0A03)),
                                 (1439, 192, 4) if gap < reach else (1439 - gap, 192, 0))

    def test_bad_sequence_and_changed_field_events_are_detected(self):
        changed = deepcopy(self.rows)
        changed["edge6"][1][0] = 0
        with self.assertRaisesRegex(ValueError, "visit 1"):
            probe.analyze(self.native, changed)
        changed = deepcopy(self.rows)
        changed["air"][9][probe.MANAGED.index("energy")] += 1
        with self.assertRaisesRegex(ValueError, "energy"):
            probe.analyze(self.native, changed)
        changed = deepcopy(self.rows)
        changed["ground"][25][probe.MANAGED.index("damage")] = 0
        case = probe.analyze(self.native, changed)["ground"]
        self.assertEqual(case["differentAfterContact"]["damage"], [25])
        self.assertEqual(case["managedMinusCpu"]["active"], 1)


if __name__ == "__main__":
    unittest.main()
