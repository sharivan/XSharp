"""P01. The second Speed Burner release, the gated aura and camera ownership."""
from collections import Counter
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0,str(Path(__file__).resolve().parent))
import native_x2_burner_aura as aura


class BurnerAura(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.d=aura.read()
        cls.v={row[0]:row for row in cls.d["visits"]}

    def test_render(self):
        self.assertEqual(aura.render(self.d),aura.DEST.with_suffix(".md").read_text(encoding="utf-8"))

    def test_callbacks(self):
        proof=self.d["observations"]
        self.assertEqual(proof[:3],[718-189+1,16000,24357])
        self.assertEqual(proof[4],len(self.v)*9+25)
        self.assertEqual(len(proof[5]),64)

    def test_clock_totals(self):
        self.assertEqual([sum(v[i]for v in self.v.values())for i in range(1,7)],
                         [1141524,509204,132338,410320,139826,657228])
        self.assertEqual([sum(v[i]!=0 for v in self.v.values())for i in (3,4,5,7)],[22,25,25,20])

    def test_release(self):
        self.assertEqual(self.v[607][8:12],[16,4,20,0])
        self.assertEqual(self.v[607][19:26],[1,1,0,0,222,0,0])
        self.assertEqual(self.v[607][26:34],[1,2,129,2,1,0,983,599])
        self.assertEqual(self.v[608][8:12],[94,1,23,0])
        self.assertEqual(self.v[608][15]-self.v[608][17],8*256)
        self.assertEqual(self.v[608][33],599)
        self.assertEqual(self.v[609][33],591)

    def test_one_call_offset(self):
        self.assertEqual([t for t,v in self.v.items() if v[34]],list(range(611,700)))
        self.assertEqual([t for t,v in self.v.items() if v[35]],list(range(610,699)))
        self.assertEqual([t for t,v in self.v.items() if v[6]==188],list(range(610,699)))
        self.assertEqual([t for t,v in self.v.items() if v[2]==3444],list(range(611,700)))

    def test_hold(self):
        self.assertEqual(self.v[610][21:26],[94,1,152,0,1])
        self.assertEqual(self.v[699][21:26],[94,0,222,128,1])
        self.assertEqual(self.v[700][21:26],[94,0,0,0,1])
        self.assertEqual(self.d["controls"]["hold"],
            [[0x08DC64,488,94,1,21,94,1,152,0,1],[0x08DC9C,290,24,0,21,94,0,222,128,1]])
        for t in range(611,700):
            v=self.v[t]
            self.assertEqual(v[8:12],[24,0,21,4])
            self.assertEqual(v[14:18],[255304,151499]*2)
            self.assertEqual(v[26:34],self.v[610][26:34])

    def test_running_input_timer(self):
        for t in range(610,700):
            self.assertEqual(self.v[t][12:14],[2 if t<630 else 0,max(630-t,0)])
        self.assertEqual(Counter(self.v[t][1]for t in range(611,700)),
                         Counter({9460:1,8986:18,9010:1,9036:69}))

    def test_resuming_with_the_wrong_step(self):
        resume=self.v[700]
        self.assertEqual(resume[8:11],[94,1,20])
        for k,extra in (("noRestore",1460),("stepZero",1574)):
            r=self.d["variants"][k]
            self.assertEqual(r[:5],[resume[1]+extra,94,1,23,resume[14]])
            self.assertEqual(r[8],1)

    def test_weapon_scan(self):
        visits=[v for v in self.v.values()if v[3]]
        self.assertEqual([v[0]for v in visits],[*range(607,611),*range(700,718)])
        for i,v in enumerate(visits):
            self.assertEqual(v[2]-v[3],2862)
            if i<20:
                self.assertEqual(v[31],i&1)
                self.assertEqual(v[32:34],[p//256 for p in v[14:16]])
                self.assertEqual(v[28],129)
        self.assertEqual(self.v[716][26:29],[1,10,1])
        self.assertEqual(self.v[717][26:29],[0,0,0])
        self.assertEqual(self.v[716][19:21],[1,1])
        self.assertEqual(self.v[717][19:21],[0,0])

    def test_frozen_scan_control(self):
        cases=self.d["controls"]["frozen"]
        self.assertEqual([r[-1]for r in cases],[12470,12470,2546,3444])
        self.assertEqual([r[6:8]for r in cases],[[1,0],[1,0],[0,0],[0,1]])
        self.assertEqual(self.d["variants"]["hidden"][0],2546)
        self.assertEqual(self.d["variants"]["open"][5:8],[10,1,10])
        self.assertEqual(self.d["variants"]["next"][5:8],[0,0,10])
        self.assertEqual(self.d["ungatedHandler"],[9608,544])

    def test_camera_after_the_integer_copy(self):
        self.assertEqual([t for t,v in self.v.items()if v[14]!=v[16]],list(range(704,716)))
        for t in range(704,716):
            v=self.v[t]
            self.assertEqual(v[16]//256,1016)
            self.assertEqual(v[14]&255,v[16]&255)
            self.assertEqual(v[11],4)
            self.assertEqual(v[32],v[14]//256)
            self.assertIn(v[32]-1016,(3,4,5))
        self.assertEqual(self.v[704][32],1019)
        self.assertEqual(self.d["variants"]["max776"][-2:],[0,776])
        self.assertEqual(self.d["variants"]["max776"][4],self.v[704][14])
        self.assertEqual([v[0]for v in self.v.values()if v[5]==5644],list(range(704,718)))

    def test_camera_boundaries(self):
        self.assertEqual(len(self.d["controls"]["camera"]),12)
        for requested,x,result,new,fraction,written,elapsed in self.d["controls"]["camera"]:
            clipped=requested>768 and x>=1016
            self.assertEqual((result,new,fraction,written),(768,1016 if clipped else x,145,int(clipped)))
            self.assertEqual(elapsed,196 if requested==768 else 556 if clipped else 446)

    def test_fraction_bit(self):
        self.assertEqual([t for t,v in self.v.items()if v[7]==340],[609,701,703,704,706,709,711,712,714])
        for t in (*range(608,611),*range(700,716)):
            v=self.v[t]
            self.assertEqual(v[14]-self.v[t-1][16],1141)
            self.assertEqual(v[7],316+(24 if v[11]&self.v[t-1][16]&255 else 0))

    def test_exit_controls(self):
        self.assertEqual(len(self.d["controls"]["blocked"]),16)
        for flags,opposite,fraction,mode,step,state,lock,timer,_,cost in self.d["controls"]["blocked"]:
            blocked=bool(flags&1 or opposite)
            expected=(32 if flags&4 else 86)if blocked else 94
            self.assertEqual((mode,step,lock,timer),(expected,0 if blocked else 1,0 if blocked else 128,5))
            self.assertEqual(state,0 if flags&fraction else 5)
            base=(482 if flags&1 else 590 if opposite else 316)
            self.assertEqual(cost,base+28*int(blocked and flags&4!=0)+24*int(bool(flags&fraction)))
        self.assertEqual(self.d["variants"]["noOpposite"][1:4],[94,1,4])
        self.assertEqual(self.d["variants"]["noSupport"][1:4],[86,0,5])
        self.assertEqual(self.d["variants"]["side"][1:4],[32,0,5])
        self.assertEqual(self.v[716][8:11],[32,0,5])

    def test_writer_sites(self):
        def values(site):
            return [(t,k,n,v)for t,pc,k,n,v in self.d["writes"] if pc==site]
        self.assertEqual(values(0xE0B0),[(t,0x09dd,16,1016)for t in range(704,718)])
        self.assertEqual(values(0x08962B),[(700,0x09db,8,1)])
        self.assertEqual(values(0x02B102),[(717,0x0a0d,8,0)])
        self.assertEqual(values(0x02B105),[(717,0x0a55,8,0)])

    def test_mutations(self):
        for path in (("visits",3,14),("variants","next",0),("controls","hold",1,2),
                     ("writes",0,1),("observations",4),("ungatedHandler",1)):
            damaged=deepcopy(self.d)
            item=damaged
            for key in path[:-1]:item=item[key]
            item[path[-1]]+=1
            with self.assertRaises(ValueError):
                aura.check(damaged)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"),"Requires approved X2 revision")
    def test_native_controls(self):
        self.assertEqual(aura.controls(aura.asm.load_game("X2")),self.d["controls"])


if __name__=="__main__":
    unittest.main()
