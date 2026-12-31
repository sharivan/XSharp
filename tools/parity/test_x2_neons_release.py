"""P01. Reused actor fractions, old draw bit, late floor contact and paired retirements."""
from collections import Counter
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0,str(Path(__file__).resolve().parent))
import native_x2_neons_release as rel


class NeonsRelease(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.d=rel.read()
        cls.r={r[0]:r for r in cls.d["visits"]}

    def test_receipt_and_markdown(self):
        self.assertEqual(rel.render(self.d),rel.DEST.with_suffix(".md").read_text(encoding="utf-8"))

    def test_low_byte_survives_clear_and_replacement(self):
        writes=self.d["writes"]
        candidates=[w for w in writes if w[2]<=7<w[2]+w[3]//8]
        self.assertEqual([(w[0],w[1],w[5])for w in candidates],
            [(439,0xD9CC,64),(440,0xD9CC,192),(441,0xD9CC,128),(442,0xD9CC,128)])
        self.assertEqual([w[2:5]for w in writes if w[0]==527],
            [[8,8,80],[9,8,3],[0,8,1],[12,16,0xFA43]])
        self.assertEqual([w[5]for w in writes if w[0]>=444],[128]*7)
        self.assertEqual(self.r[528][11],848*256+128)

    def test_owner_velocity_reset_occurs_after_allocation(self):
        self.assertEqual([w[:5]for w in self.d["writes"]if w[0]>=442 and w[2]==28],
                         [[442,0xD99C,28,16,0xFF00],[528,0xDA4A,28,16,0]])
        self.assertEqual([w[:5]for w in self.d["writes"]if w[0]==444],[[444,0xDB5E,0,16,0]])

    def test_support_retained_for_one_pass(self):
        self.assertEqual(self.r[530][14:17],[0x80,0x1858,1])
        self.assertEqual(self.r[531][14:17],[8,0,0])
        self.assertEqual(self.r[530][11:13],self.r[531][11:13])
        self.assertEqual(self.r[532][11]-self.r[531][11],64)

    def test_one_miss_costs_more_than_the_full_hit(self):
        live=self.r[530]
        lone=self.d["exceptions"]["530"]
        self.assertEqual([live[1],lone[1],live[3]],[18278,28536,16148])
        self.assertEqual(lone[1]-live[1],10258)
        self.assertEqual(lone[7:9],[1,0x1858])

    def test_both_projectiles_leave_at_different_times(self):
        self.assertEqual(Counter(r[1]-r[3]for r in self.r.values()),{0:22,2130:1,6230:18,3142:6})
        self.assertEqual(sum(r[1]for r in self.r.values()),770970)
        for t,r in self.r.items():
            expected=0 if t<530 or t==574 else 13278 if t==530 else 8416 if t<549 else 5328 if t<555 else 356
            self.assertEqual(r[6],expected)

    def test_drawing_is_a_previous_pass_gate(self):
        self.assertEqual(self.r[554][9:11],[1,0])
        self.assertEqual(self.r[555][9:11],[0,0])
        self.assertEqual([self.r[t][6]for t in (554,555)],[5328,356])

    def test_fall_probes_before_acceleration(self):
        for n in range(1,26):
            row=self.r[531+n]
            self.assertEqual(row[11:14],[217216+32*n*(n+1),-64*n,0])
        self.assertEqual(self.r[557][11:14],[927*256+192,0,4])
        self.assertEqual(self.r[556][11]-self.r[557][11],512)

    def test_speed_boundary(self):
        self.assertEqual(self.r[555][2],17020)
        self.assertEqual([self.r[t][2]for t in (556,557)],[None,None])
        for speed,(first,second)in self.d["controls"]:
            self.assertEqual(first[2],923*256+128+speed+64)
            self.assertEqual(second[2],927*256+(first[2]&255))
            self.assertEqual([first[0],first[1],first[4]],[17186,2,0])
            self.assertEqual([second[0],second[1],second[4]],[10578,4,4])

    def test_shared_y_retirement_is_deferred(self):
        a,b=self.d["other"]
        self.assertEqual([self.r[t][7]for t in (572,573,574)],[2,4,0])
        self.assertEqual(a[:6],[573,3630,4,927,636,286])
        self.assertEqual(self.r[573][1]-a[1],166)
        self.assertEqual([b[1],self.r[574][1]],[742,742])
        self.assertEqual(self.d["exceptions"]["573"][5:7],[2,4])

    def test_imported_work_allows_only_the_known_gaps(self):
        self.assertEqual([t for t,r in self.r.items()if r[2]is None],[530,556,557,573])
        self.assertEqual(Counter(r[1]-r[2]for r in self.r.values()if r[2]),{0:2,166:41})
        for r in self.d["exceptions"].values():
            self.assertEqual(r[1]-r[2],166)

    def test_mutations(self):
        for path in (("visits",1,1),("writes",13,4),("exceptions","530",7),("dispatch","574",0)):
            damaged=deepcopy(self.d)
            item=damaged
            for key in path[:-1]:item=item[key]
            item[path[-1]]=0
            with self.assertRaises(ValueError):
                rel.check(damaged)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"),"Requires approved X2 revision")
    def test_native_controls(self):
        self.assertEqual(rel.controls(rel.asm.load_game("X2")),self.d["controls"])


if __name__=="__main__":
    unittest.main()
