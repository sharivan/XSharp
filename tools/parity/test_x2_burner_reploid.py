"""P01. Burner gravity windows, Reploid body visits and linked small objects."""
from collections import Counter
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0,str(Path(__file__).resolve().parent))
import native_x2_burner_reploid as reploid


class BurnerReploid(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data=reploid.read()
        cls.slots={k:{r[0]:r for r in v}for k,v in cls.data["slots"].items()}
        cls.rows=[r for visits in cls.slots.values()for r in visits.values()]
        cls.field=cls.slots["0E18"]

    def test_receipt_and_markdown(self):
        self.assertEqual(reploid.render(self.data),reploid.DEST.with_suffix(".md").read_text(encoding="utf-8"))

    def test_handler_totals(self):
        self.assertEqual(len(self.rows),335)
        self.assertEqual(sum(r[1]for r in self.rows),4071800)
        self.assertEqual(sum(r[18]for r in self.rows),214392)
        self.assertEqual(Counter(r[18]for r in self.rows),{0:237,1846:3,1886:48,2460:36,2706:11})

    def test_projection_does_not_bill_invisible_searches(self):
        self.assertEqual(Counter(r[1]-r[2]for r in self.rows),{0:190,54:100,216:41,2418:4})
        for k in ("0D58","0D98"):
            self.assertEqual([self.slots[k][t][1]-self.slots[k][t][2]for t in (401,402,419)],[2418,2418,54])
        self.assertEqual([self.field[t][1]-self.field[t][2]for t in (464,465,505,506)],[0,216,216,0])

    def test_link_stays_through_trigger(self):
        for k,start,end,slot in (("0D58",370,399,0x1838),("0D98",370,394,0x1858),("0E18",464,506,0x18f8)):
            a=self.slots[k]
            self.assertEqual([t for t,v in a.items()if v[17]],list(range(start,end+1)))
            for t in range(start,end+1):
                self.assertEqual([a[t][17],a[t][19]],[slot,8-(t-start)%8])
                self.assertEqual(a[t][18]in (1846,2706),(t-start)%8==0)
            if end!=506:
                self.assertEqual((a[end][8:10],a[end][12]),([4,0],1))
                self.assertEqual((a[end+1][8:10],a[end+1][12]),([4,2],8))

    def test_retirement_before_slot_reuse(self):
        a=self.slots["0D18"]
        self.assertEqual([a[t][7]for t in (380,381,382)],[2,4,0])
        self.assertEqual([a[t][1]for t in (381,382)],[2908,742])
        self.assertNotIn(383,a)

    def test_gravity_read_precedes_sway(self):
        for t in range(464,507):
            r=self.field[t]
            self.assertEqual(r[2]-r[3],166 if t<=496 else 0)
            self.assertEqual(r[6],32 if t<483 else 64)
            self.assertEqual(r[5],self.field[t-1][13]>>8)
        self.assertEqual([self.field[496][5],self.field[496][13]>>8],[928,927])
        self.assertEqual([self.field[t][4]for t in (482,483,496)],[1,0,0])

    def test_unsigned_upper_edge_takes_second_compare(self):
        for x,mode,selector,cost,gravity in self.data["controls"]["fields"]:
            self.assertEqual(selector,0)
            self.assertEqual(cost,286 if x<928 else 452 if x<1728 else 342)
            self.assertEqual(gravity,(64,32,128)[mode]if 928<=x<1728 else 64)

    def test_gravity_subtracts_before_translation(self):
        for mode,cost,gravity,y,vy,step in self.data["controls"]["fall"]:
            self.assertEqual((cost,step),(17592,2))
            self.assertEqual(gravity,(64,32,128)[mode])
            self.assertEqual((y,vy),(864*256+128+gravity,65536-gravity))
        self.assertEqual(self.data["managedFall"],[17426,221376,65472,0])

    def test_next_action_waits_for_prior_marker(self):
        for k,t in (("0D58",481),("0D98",473)):
            a=self.slots[k]
            self.assertEqual([a[u][9]for u in (t-1,t,t+1,t+15,t+16)],[4,6,8,8,10])
            self.assertEqual([a[u][10]for u in (t-1,t,t+1,t+14,t+15,t+16)],[128,128,0,0,128,128])
            self.assertEqual([a[u][16]for u in (t+15,t+16,t+17)],[0,8,0])
            self.assertEqual(a[t+16][13:15],a[t+1][13:15])
            self.assertEqual([a[t+16][15],a[t+17][15]],[512,448])

    def test_jump_exclusions_are_exact(self):
        skipped=[r for r in self.rows if r[3]is None]
        self.assertEqual((len(skipped),sum(r[1]for r in skipped)),(28,546630))
        self.assertEqual(Counter(r[9]for r in skipped),{10:23,12:5})
        self.assertEqual([r[0] for r in skipped if r[16]],[497,489,502])

    def test_launch_control_and_burner_share_kinematics(self):
        a=self.slots["0D98"]
        for i,r in enumerate(self.data["controls"]["launch"]):
            self.assertEqual(a[473+i][13:16],[r[5],r[6],r[8]])
        self.assertEqual([a[502][9],*a[502][13:17]],[12,169856,237376,65216,9])

    def test_omitted_support_or_clocks_fail(self):
        for i in (1,3,17,18):
            modified=deepcopy(self.data)
            modified["slots"]["0E18"][1][i]=0
            with self.assertRaises(ValueError):
                reploid.check(modified)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"),"Private X2 ROM only")
    def test_native_controls(self):
        self.assertEqual(reploid.controls(reploid.asm.load_game("X2")),self.data["controls"])


if __name__=="__main__":
    unittest.main()
