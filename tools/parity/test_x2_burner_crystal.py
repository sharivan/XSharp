"""P01. Guard ordinary Crystal Hunter clocks, damage and support gates independently."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0,str(Path(__file__).resolve().parent))
import native_x2_burner_crystal as crystal


class BurnerCrystal(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = crystal.read()
        cls.rows = {r[0]:r for r in cls.data["rows"]}
        cls.c = cls.data["controls"]

    def test_receipt_and_markdown(self):
        self.assertEqual(self.data["observations"],[318,9284,24357])
        self.assertEqual([sum(r[k] for r in self.rows.values()) for k in range(1,6)],
                         [1760902,1193962,896590,2085140,89])
        self.assertEqual(crystal.DEST.with_suffix(".md").read_text(encoding="utf-8"),crystal.render(self.data))

    def test_ordered_passes_and_latched_target(self):
        a,b,c,shield,body = self.data["receivers"]
        self.assertEqual([r["response"][0] for r in (a,b,c)],[4568]*3)
        self.assertEqual([r["response"][6] for r in (a,b,c)],[0]*3)
        for row,k,target,offset in ((shield,"shield",0x0DD8,0x234),(body,"body",0x0D18,0x6D)):
            self.assertEqual(row["response"],self.c[k])
            self.assertEqual(row["response"][6],target)
            self.assertEqual(row["lookup"][0][:3],[offset,6,0x24])
            self.assertEqual([p for p,_ in row["steps"]].count(0x08D865),2)
        self.assertEqual(shield["response"][:6],[10334,255,128,6,0,0])
        self.assertEqual(body["response"][:6],[10528,1,143,8,0,1])

    def test_horizontal_edge_visibility_and_mask(self):
        self.assertEqual(self.c["edge"],self.c["shield"])
        self.assertEqual(self.c["hidden"],self.c["shield"])
        for key,cost in (("oneOutside",4568),("below",5346),("masked",2240),
                         ("bodyMasked",2240),("disabled",356),("zero",264)):
            self.assertEqual(self.c[key][:2],[cost,0])

    def test_survival_cost_is_separate_from_geometry(self):
        for low,high in (("shield","twoHp"),("bodyOne","body")):
            self.assertEqual(self.c[high][0]-self.c[low][0],1024)
            self.assertEqual(self.c[low][3:6],[6,0,0])
            self.assertEqual(self.c[high][3:6],[8,0,1])
        self.assertEqual(self.c["farBody"][0]-self.c["body"][0],18)

    def test_positioned_call_saves_and_restores_word_indexes(self):
        body = dict(self.data["receivers"][-1]["steps"])
        self.assertEqual([body[0x08DB0D],body[0x08DB11]],[4644,5486])
        widths = self.c["widths"]
        self.assertEqual([a[0] for _,a,_ in widths],[810,828,810,810,828,828,868])
        self.assertEqual(widths[0][2][0],body[0x08DB11]-body[0x08DB0D])
        for _,a,b in widths:
            self.assertEqual([y-x for x,y in zip(a,b)],[32,8,8,8,8])

    def test_slot_lifetime_and_counts(self):
        self.assertEqual(len(self.data["groups"]),17)
        self.assertEqual(sum(1 for r in self.rows.values() if r[3]),91)
        self.assertEqual([self.rows[t][3] for t in (401,402,403,404,418,419,420)],
                         [7000,3020,1586,0,0,7040,5250])
        self.assertEqual([self.rows[t][11:13] for t in (402,403,419,437,438,505,506)],
                         [[1,1],[0,0],[1,1],[1,1],[0,1],[0,1],[0,0]])
        self.assertEqual([self.rows[t][22] for t in (420,421,438,506)],[0,1,18,18])

    def test_apply_support_one_visit_after_formation(self):
        self.assertEqual(self.rows[438][20:22],[-2,0])
        self.assertEqual(self.rows[439][15:22],[732,857,856,147,147,-1,1])
        for t in range(439,444):
            self.assertEqual(self.rows[t][13:15],[196,129])
        self.assertEqual(self.rows[444][13:16],[0,128,743])
        self.assertEqual([self.rows[t][3] for t in (438,439,440,443,444)],
                         [10840,13974,15260,15206,10240])

    def test_retirement_preserves_only_a_residual_countdown_difference(self):
        self.assertEqual(self.rows[505][5:11],[1,8,8,0,40,40])
        self.assertEqual(self.rows[506][5:11],[0,0,0,0,39,40])
        self.assertEqual([self.rows[t][3] for t in (504,505,506)],[10240,9856,9924])

    def test_changed_evidence(self):
        for mutate in (lambda d:d.update(managed=""),lambda d:d.update(state=""),
                       lambda d:d["rows"][37].__setitem__(11,1),
                       lambda d:d["rows"][38].__setitem__(17,857),
                       lambda d:d["rows"][-1].__setitem__(9,40),
                       lambda d:d["receivers"][-1]["steps"].pop(),
                       lambda d:d["controls"]["widths"][0][2].__setitem__(0,810)):
            bad = deepcopy(self.data)
            mutate(bad)
            with self.assertRaises(ValueError):
                crystal.check(bad)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"),"requires the approved X2 revision")
    def test_cpu_controls(self):
        self.assertEqual(crystal.controls(crystal.asm.load_game("X2")),self.c)


if __name__=="__main__":
    unittest.main()
