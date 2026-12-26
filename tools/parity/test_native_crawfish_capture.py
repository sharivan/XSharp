"""Historical X3 Crawfish handoff and independent managed controls."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_crawfish_capture as probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class CrawfishCaptureComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.native = probe.native()
        cls.rows, cls.hashes = probe.visits.recorded(probe.DEST, probe.CASES)
        cls.report = probe.analyze(cls.native, cls.rows)

    def test_reproduce_all_four_recorded_files(self):
        self.assertEqual(sum(map(len, self.native.values())), 126)
        self.assertEqual(sum(map(len, self.rows.values())), 126)
        probe.asm.verify(probe.documents(self.native, self.rows, self.hashes), probe.DEST)

    def test_boss_trajectory_and_weapon_clocks_match(self):
        for key, trial in self.report.items():
            with self.subTest(case=key):
                for field in ("boss", "trigger"):
                    self.assertEqual(trial["differentTicks"][field], [])
                shot = trial["shot"]
                for side in ("cpu", "managed"):
                    r = trial[side]
                    self.assertEqual((r["debit"], r["column"], r["finalBossHP"]),
                                     (shot + 8, 9, 29) if shot >= 0 else (None, None, 32))
                self.assertEqual(trial["differentTicks"]["leader"], [13] if key == "x6290s4" else [])

    def test_grab_reaches_the_closed_endpoint(self):
        for key, t in (("x6290s3", 11), ("x6291s3", 11), ("x6287s4", 12), ("x6288s4", 12)):
            a, b = (self.report[key][k] for k in ("cpu", "managed"))
            self.assertEqual((a["grab"], a["post"], a["capture"], a["release"]), (t, t, t + 1, None))
            self.assertEqual((b["grab"], b["release"], b["capture"], b["playerDebit"]), (t, t, None, t + 1))
            self.assertEqual((a["finalPlayerHP"], b["finalPlayerHP"]), (16, 15))
            self.assertEqual(self.report[key]["differentTicks"]["handoff"], [t])
        for key in ("x6289s3", "x6286s4", "x6290s2"):
            r = self.report[key]
            self.assertTrue(all(not ticks for ticks in r["differentTicks"].values()))
            self.assertIsNone(r["cpu"]["grab"])
            self.assertIsNone(r["managed"]["grab"])

    def test_late_or_absent_hit_changes_player_contact(self):
        for key in ("x6290s4", "x6290s-1"):
            a, b = (self.report[key][k] for k in ("cpu", "managed"))
            self.assertEqual((a["post"], a["override"], a["playerDebit"], a["hurt"]), (11, 11, 11, 12))
            self.assertEqual((b["capture"], b["playerDebit"]), (11, None))
            self.assertEqual((a["heldPosition"], b["heldPosition"]), (12, 12))
            self.assertEqual(b["release"], 12 if key == "x6290s4" else None)
            self.assertEqual((a["finalPlayerHP"], b["finalPlayerHP"]), (15, 16))

    def test_reject_misaligned_or_missing_inputs(self):
        for field, value in (("tick", 2), ("nodeX", 0), ("grab", 2)):
            copy = deepcopy(self.rows)
            copy["x6290s3"][3][probe.MANAGED.index(field)] = value
            with self.assertRaises(ValueError):
                probe.analyze(self.native, copy)
        copy = dict(self.native)
        del copy["x6290s-1"]
        with self.assertRaises(ValueError):
            probe.analyze(copy, self.rows)


if __name__ == "__main__":
    unittest.main()
