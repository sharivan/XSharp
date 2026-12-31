"""P01. Guard the old Hanged Reploid's landing, hop, draw cutoff and later release."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_neons_reploid as actor


class NeonsReploid(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = actor.read()
        cls.rows = {r[0]:r for r in cls.data["rows"]}

    def test_report_and_successive_landing_calls(self):
        self.assertEqual(actor.DEST.with_suffix(".md").read_text(encoding="utf-8"),actor.render(self.data))
        self.assertEqual(self.rows[514][1:8],[3774,816,1068,868,1022,2,4])
        self.assertEqual(self.rows[515][1:8],[3934,868,1068,976,1022,2,6])
        self.assertEqual(self.rows[516][1:8],[5252,2868,1068,294,1022,2,8])
        self.assertEqual(self.rows[514][8:15],self.rows[515][8:15])
        self.assertEqual(self.rows[516][10:15],[384,512,0xADC8,7,0])

    def test_advance_once_after_launch_command(self):
        self.assertEqual([self.rows[t][8:10] for t in range(515,532)],[[164864,237440]]*17)
        self.assertEqual(self.rows[531][17],8)
        self.assertEqual(self.rows[532][8:12],[165248,236992,384,448])
        self.assertEqual(self.rows[544][8:12],[169856,237376,384,-320])
        self.assertEqual(self.rows[544][17],9)
        self.assertEqual(self.rows[559][15],5)

    def test_cutoffs_and_delayed_unlink(self):
        cases = self.data["controls"]["lifetime"]
        visible = [(x,y) for x,y,cost,phase,step,flag in cases if flag]
        self.assertEqual(visible,[(630,688),(676,688)])
        self.assertEqual([(x,y) for x,y,cost,phase,step,flag in cases if phase==4],
                         [(709,682),(630,639),(630,636)])
        self.assertEqual(self.rows[573][6:8],[4,8])
        self.assertEqual(self.rows[574][1:8],[742,742,0,0,0,0,0])
        for release in self.data["controls"]["release"]:
            self.assertEqual((release[0],release[-1]),(742,0))

    def test_invalid_state_or_receipt(self):
        for change in (lambda d:d.update(motion=""),
                       lambda d:d.update(revision=""),
                       lambda d:d["rows"][1].__setitem__(7,8),
                       lambda d:d["rows"][17].__setitem__(8,165248),
                       lambda d:d["rows"][25].__setitem__(2,816),
                       lambda d:d["rows"][30].__setitem__(9,927*256),
                       lambda d:d["rows"][-2].__setitem__(6,0),
                       lambda d:d["controls"]["flags"][2].__setitem__(3,0)):
            bad = deepcopy(self.data)
            change(bad)
            with self.assertRaises(ValueError):
                actor.check(bad)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"),"requires the approved X2 revision")
    def test_synthetic_controls(self):
        cases = actor.controls(actor.asm.load_game("X2"))
        self.assertEqual(cases,self.data["controls"])
        self.assertEqual(cases["flags"][1][:6],[5062,2,8,0,65152,512])
        self.assertEqual(cases["flags"][2][:6],[5252,2,8,64,384,512])


if __name__ == "__main__":
    unittest.main()
