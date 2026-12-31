"""P01. Disk Boy and shield timing, second hop, projection limits and paired cleanup."""
from collections import Counter
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0,str(Path(__file__).resolve().parent))
import native_x2_neons_second_hop as hop


class SecondHop(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.d=hop.read()
        cls.r={row[0]:row for row in cls.d["visits"]}

    def test_receipt_and_report(self):
        self.assertEqual(hop.render(self.d),hop.DEST.with_suffix(".md").read_text(encoding="utf-8"))

    def test_both_slots_probe_both_weapons(self):
        self.assertEqual(Counter((r[1]-r[3],r[2]-r[4])for r in self.r.values()),
                         {(4872,4872):21,(2436,2436):13,(0,0):46})
        self.assertEqual([sum(r[i]for r in self.r.values())for i in range(1,5)],
                         [759902,473314,625922,339334])

    def test_last_guard_visit_reenters_action_table(self):
        for t in range(528,572):
            self.assertEqual(self.r[t][5:10],[2,2,2,572-t,1])
        self.assertEqual(self.r[572][5:10],[2,6,2,0,0])
        self.assertEqual(self.r[572][11:14],[228662,228662,1287])

    def test_context_changes_one_decision(self):
        nearby=self.d["controls"]["selection"][:3]
        self.assertEqual([r[4:8]for r in nearby],[[2,6,2,0],[1,2,2,59],[3,4,2,0]])
        self.assertEqual([r[-1]for r in nearby],[0xea19]*3)

    def test_proximity_is_strict_and_left_side_costs_32(self):
        right_in,right_out,left_in,left_out=self.d["controls"]["selection"][3:]
        for right,left in ((right_in,left_in),(right_out,left_out)):
            self.assertEqual(right[0]-720,720-left[0])
            self.assertEqual(left[3]-right[3],32)
            self.assertEqual(left[4:],right[4:])
        self.assertEqual(right_in[4:6],[2,6])
        self.assertEqual(right_out[4:6],[0,2])
        self.assertEqual(right_out[-1],0x4e2f)

    def test_hop_keeps_fraction_and_hides_shield(self):
        for n in range(1,34):
            row=self.r[572+n]
            self.assertEqual(row[2],798)
            self.assertEqual(row[7:10],[2 if n<21 else 4,0,0])
            self.assertEqual(row[12:14],[228662-1287*n+32*n*(n+1),1287-64*n])
            self.assertEqual(row[16],0)

    def test_floor_check_lags_first_negative_velocity(self):
        self.assertEqual([self.r[t][13]for t in (592,593,594)],[7,-57,-121])
        self.assertEqual([self.r[t][1]for t in (592,593,594)],[7972,8052,20768])

    def test_draw_window_differs_from_active_window(self):
        for t in range(528,606):
            row=self.r[t]
            self.assertIn((row[11]>>8)-row[10],range(-64,288))
            self.assertEqual(bool(row[15]&1),(row[12]>>8)-row[10]in range(-16,240))
        self.assertEqual(self.r[569][14:],[1,0,0])
        self.assertEqual(self.r[584][14:],[0,129,0])
        self.assertEqual(self.r[597][14:],[1,0,0])

    def test_activation_uses_previous_whole_y(self):
        row=self.r[605]
        self.assertEqual([(y>>8)-row[10]for y in row[11:13]],[287,290])
        self.assertEqual((self.r[606][11]>>8)-self.r[606][10],293)
        for y,clocks,mode,raw,speed,draw in self.d["window"]:
            inside=-64<=867-y<=287
            self.assertEqual([clocks,mode,raw,speed,draw],
                             [15928,2,222984,-889,0]if inside else [788,4,222095,-825,0])

    def test_owner_and_shield_defer_release(self):
        self.assertEqual(self.r[606][1:6],[788,676,788,676,4])
        self.assertEqual(self.r[607][1:6],[666,414,666,414,0])
        for y,first,second in self.d["controls"]["retirement"]:
            self.assertEqual(first,[788,1,4,6,4,1,143,-825])
            self.assertEqual(second,[666,0,0,0,0,0,143,-825])

    def test_mutations(self):
        for path in (("visits",12,2),("window",0,2),("controls","selection",0,3),("dispatch","607",1)):
            damaged=deepcopy(self.d)
            item=damaged
            for key in path[:-1]:
                item=item[key]
            item[path[-1]]=0
            with self.assertRaises(ValueError):
                hop.check(damaged)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"),"Requires approved X2 revision")
    def test_native_controls(self):
        self.assertEqual(hop.controls(hop.asm.load_game("X2")),self.d["controls"])


if __name__=="__main__":
    unittest.main()
