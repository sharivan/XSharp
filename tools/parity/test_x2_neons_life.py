"""P01. Placed life boundaries, slot reuse, heart landing and contact gates."""
from collections import Counter
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0,str(Path(__file__).resolve().parent))
import native_x2_neons_life as life


class NeonsLife(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.d=life.read()
        cls.v={row[0]:row for row in cls.d["visits"]}
        cls.c=cls.d["controls"]
        cls.cases={tuple(args):(cost,first,last)for args,cost,first,last,_ in cls.d["projections"]}

    def test_report(self):
        self.assertEqual(life.render(self.d),life.DEST.with_suffix(".md").read_text(encoding="utf-8"))

    def test_active_life(self):
        costs=[self.v[t][1]for t in range(525,613)]
        self.assertEqual(Counter(costs),{11156:65,11838:11,11730:11,11124:1})
        self.assertEqual(sum(costs),995512)
        self.assertEqual(self.v[589][5],0x22)
        self.assertEqual(self.v[612][1:6],[11156,836,673,0xa153,0x62])

    def test_life_edges_and_mask(self):
        for x,y,lives,hp,cost,status,mode,action,step,raw,vy,floor,count,marker,cue in self.c["crossings"]:
            overlap=bool(hp&127)and abs(x-849)<=12 and abs(y-686)<=23
            self.assertEqual([mode,count,cue],[4 if overlap else 2,min(lives+1,9)if overlap else lives,
                                              int(overlap and lives<9)])
            self.assertEqual([status,action,step,raw,vy,floor,marker],[1,4,1,176092,-110,4,1])
        self.assertEqual([v[4]for v in self.c["crossings"]],
                         [11156,12360,12360,12414,11210,11916,12360,12414,11970,12360,11754,11818,8778,8778])

    def test_deferred_clear_skips_placement_release(self):
        self.assertEqual(self.v[613][6:15],[1,4,4,1,176092,-110,4,0,3])
        self.assertEqual(self.v[614][6:15],[0,0,0,0,176092,-110,4,0,3])
        self.assertEqual(self.c["cleanup"],[792,0,0,0,0,176092,-110,4,3,1,0])
        self.assertEqual(self.v[614][-2:],[1,0])
        self.assertEqual(self.v[624][-2:],[1,1])
        self.assertFalse(any(t in self.v for t in range(615,624)))

    def test_replication_uses_only_integer_y(self):
        writes=self.d["writes"]
        linked=[w[2:5]for w in writes if w[0]==623]
        self.assertEqual(linked,[[0x1520,8,85],[0x1521,8,2],[0x1522,8,11],[0x1523,8,1],
                                 [0x1518,8,1],[0x1524,16,0xfa4d]])
        self.assertTrue(all(w[5]==220 for w in writes if w[0]<626))
        self.assertEqual([w[5]for w in writes if w[1]==0xd9cc],[19,74])
        self.assertEqual(self.v[624][10:14],[597*256+220,-110,4,40])

    def test_floor_bit_consumed_before_replacement(self):
        self.assertEqual([self.v[t][8:14]for t in range(625,628)],[
            [0,1,153052,0,4,40],[2,1,153107,0,4,40],[4,1,153418,-55,4,0]])
        sites=[w[1]for w in self.d["writes"]if w[0]==627]
        self.assertLess(sites.index(0x01e400),sites.index(0x08cd73))
        self.assertLess(sites.index(0x08d261),sites.index(0x08d199))

    def test_clearing_fraction_changes_position_without_timing(self):
        actual=self.cases[220,4,-110]
        rounded=self.cases[0,4,-110]
        self.assertEqual(actual[:2],(675146,627))
        self.assertEqual(rounded[:2],actual[:2])
        self.assertEqual(rounded[2][5]-actual[2][5],36)
        self.assertEqual(self.cases[220,4,0],actual)

    def test_clearing_support_changes_clock_and_phase(self):
        self.assertEqual(self.cases[220,0,-110][:2],(701434,631))
        self.assertEqual(self.cases[0,0,0][:2],(709730,632))
        self.assertEqual(self.cases[220,0,-110][2][5:7],[153420,-275])
        self.assertEqual(self.cases[0,0,0][2][5:7],[153530,-330])
        for args,calls in self.c["transitions"]:
            self.assertEqual(self.cases[tuple(args)][1],624+next(i for i,v in enumerate(calls)if v[3]==4))

    def test_actor_reads_player_before_late_correction(self):
        self.assertEqual(self.v[660][2:4],[988,613])
        self.assertEqual(self.v[685][2:4],[992,589])
        self.assertEqual(self.v[686][2:4],[996,591])

    def test_heart_contact_eliminates_one_callback(self):
        self.assertEqual(self.d["observations"][-1],155*8+7)
        self.assertEqual(self.v[686][6:10],[129,2,6,2])
        self.assertEqual(self.v[686][15:],[0xb7,6,1,1])
        for x,y,hp,lock,cost,status,action,mask,mode,gate in self.d["heart"]:
            contact=not lock and bool(hp&127)and abs(1008-x)<=12 and abs(600-y)<=22
            self.assertEqual([status,action,mask,mode,gate],[129,6,0xb7,6,1]if contact else [1,4,0xb6,0,0])
        self.assertEqual([r[4]for r in self.d["heart"]],[11008,13426,11750,13426,13480,11804,8582,8630])

    def test_managed_boundaries(self):
        tests=self.d["trials"]
        self.assertTrue(tests["613"]["live"]["untouched"]and tests["614"]["live"]["untouched"])
        self.assertEqual([tests["613"][key]["cost"]for key in ("miss","dead")],[11156,8778])
        self.assertEqual(tests["623"]["control"],dict(cost=1770,frac=220,vy=-110,contact=4))

    def test_mutations(self):
        for path in (("visits",0,1),("writes",6,1),("heart",0,1),("dispatch","686",0),
                     ("trials","613","miss","cost"),("projections",0,1)):
            damaged=deepcopy(self.d)
            item=damaged
            for key in path[:-1]:
                item=item[key]
            item[path[-1]]=0
            with self.assertRaises(ValueError):
                life.check(damaged)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"),"Requires approved X2 revision")
    def test_native_controls(self):
        self.assertEqual(life.controls(life.asm.load_game("X2")),self.c)


if __name__=="__main__":
    unittest.main()
