"""P01. Neons hidden charged satellites, contact order and delayed retirement."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_neons_impact as impact


class NeonsImpact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = impact.read()
        cls.cases = cls.data["controls"]["cases"]

    def test_report_and_cost_offsets(self):
        self.assertEqual(impact.DEST.with_suffix(".md").read_text(encoding="utf-8"), impact.render(self.data))
        sites = self.data["marks"]
        self.assertEqual(sites[0],["01C2A5",0,0])
        self.assertEqual(sites[-1][1],self.cases["contact"][0])
        self.assertEqual([x for pc,_,x in sites if pc=="08D865"], [0x1118,0x1158,0x1158])
        self.assertEqual([clock for pc,clock,_ in sites if pc in ("08DB31","08DB67","08DB6D")],
                         [8084,13002,13088])

    def test_newer_player_guard_boundaries(self):
        calls = {r["t"]:r for r in self.data["dash"]}
        self.assertNotEqual(self.data["revision"],impact.dash.REVISION)
        self.assertEqual((calls[509]["reads"],calls[509]["IntrinsicMasterCycles"]),(9,41410))
        self.assertEqual([t for t,r in calls.items() if "Message" in r],[525,526])
        self.assertTrue(calls[525]["SecondArmInFlight"])
        self.assertEqual([calls[t]["Mode"] for t in (524,527)],[84,8])

    def test_mask_visibility_order_and_hit_boundaries(self):
        self.assertEqual(self.cases["draw"],self.cases["contact"])
        self.assertEqual(self.cases["both"][3:5],[6,10])
        self.assertEqual(self.cases["contact"][0]-self.cases["omit"][0],3106)
        for case in ("mask","hidden","x944","y838"):
            self.assertEqual(self.cases[case][2:5],[1,10,10])
        for case in ("x943","y837","hp9","hp10"):
            self.assertEqual(self.cases[case][2:5],[128,10,6])
        self.assertEqual(self.cases["hp11"][2:6],[129,10,8,1])

    def test_last_child_outlives_the_no_contact_control_by_eight_visits(self):
        ends = []
        for key in ("miss","live"):
            frames=self.data["controls"][key]
            ends.append(next(row[0] for row in frames if row[3]==0))
            self.assertEqual(next(row[0] for row in frames if row[2]==0),549)
        self.assertEqual(ends,[554,562])
        live = self.data["controls"]["live"]
        self.assertEqual([r[4:8] for r in live[:3]], [[10,0,24,88],[10,1,30,88],[10,1,29,96]])

    def test_rejects_bad_fields_and_mismatched_controls(self):
        for change in (lambda d:d.update(revision=""),
                       lambda d:d.update(managed=""),
                       lambda d:d["dash"][1].update(XRaw=189316),
                       lambda d:d["dash"][17].update(reads=1),
                       lambda d:d["contact"].update(X=942),
                       lambda d:d["marks"][2].__setitem__(2,0x1158),
                       lambda d:d["controls"]["live"][1].__setitem__(6,24),
                       lambda d:d["controls"]["cases"]["draw"].__setitem__(2,1),
                       lambda d:d["rows"][3].__setitem__(2,10172),
                       lambda d:d["observations"].__setitem__(0,374)):
            changed = deepcopy(self.data)
            change(changed)
            with self.assertRaises(ValueError):
                impact.check(changed)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"),"requires the approved X2 revision")
    def test_synthetic_cpu(self):
        image = impact.asm.load_game("X2")
        self.assertEqual(impact.independent(image),self.data["controls"])
        for x,y,hit in ((915,791,True),(914,791,False),(915,790,False),(943,837,True),(944,837,False)):
            p = impact.attack(image,x=x,y=y)
            self.assertEqual(p.byte(impact.B+1),6 if hit else 10)
        for mask in (1,2,4,128,255):
            p = impact.attack(image,mask=mask)
            self.assertEqual((p.byte(impact.D+39),p.byte(impact.B+1)),(1,10))


if __name__ == "__main__":
    unittest.main()
