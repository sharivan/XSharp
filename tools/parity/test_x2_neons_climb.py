"""P01. The upper Moth ramps, signed speed lookup, charge and the final late gate."""
from collections import Counter
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0,str(Path(__file__).resolve().parent))
import native_x2_neons_climb as climb


class UpperRoute(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.d=climb.read()
        cls.v={row[0]:row for row in cls.d["visits"]}

    def test_report(self):
        self.assertEqual(climb.render(self.d),climb.DEST.with_suffix(".md").read_text(encoding="utf-8"))

    def test_speed_table_uses_previous_sign_then_requested_direction(self):
        self.assertEqual(len(self.d["controls"]),84)
        for slope,vx,right,index,speed,clocks in self.d["controls"]:
            group=next((i for i,limit in enumerate((3,5,9,13))if slope and slope<limit),4)
            positive=vx>0 or (vx==0 and right)
            expected=(4 if positive else 5)if group==4 else group^int(positive)
            self.assertEqual(index,2*expected)
            self.assertEqual(speed,(456,376,408,376,376,376)[expected]*(1 if right else -1))
            base=702 if slope==0 else 900 if slope>=13 else 770+group*52
            correction=(10 if group==4 else -40)if not positive else 0
            self.assertEqual(clocks,base+correction+32*(not right)+6*(vx==0))

    def test_landing_precedes_the_walk(self):
        self.assertEqual(self.v[616][5:12],[8,2,217598,174472,885,-640,0])
        self.assertEqual(self.v[616][15:20],[217598,173704,4,2,2])
        self.assertEqual(self.v[617][5:15],[4,2,217974,173704,376,0,4,2,2,0])
        for n in range(1,5):
            r=self.v[616+n]
            self.assertEqual(r[7],217598+376*n)
            self.assertEqual(r[8]&255,136)
            self.assertEqual(r[16]&255,136)
            self.assertEqual(r[3],16768)

    def test_repeated_classification_changes_timing_twice(self):
        for t,records in self.d["slopes"].items():
            count=2 if 617<=int(t)<=620 else 1
            self.assertEqual([r[2]for r in records],[count]*7)
            base=records[2]
            self.assertEqual([r[1]-base[1]for r in records],[count*n for n in (-68,0,0,52,104,156,130)])
            self.assertEqual([r[8:]for r in records],[[4,4],[1,1],[1,1],[0,0],[3,3],[2,2],[4,4]])
            if count==2:
                self.assertEqual([r[6]for r in records],[376,376,376,456,376,408,376])
                self.assertEqual([r[5]-r[3]for r in records],[702,770,770,822,874,926,900])
                self.assertEqual([r[7]-base[7]for r in records],[0,0,0,80,0,32,0])

    def test_flat_control_does_not_count_as_accepted_work(self):
        self.assertEqual([t for t,r in self.v.items()if r[2]is None],[617,618,619,620])
        self.assertEqual(sum(v[1]for v in self.v.values()),1497726)
        self.assertEqual(sum(v[2]or 0 for v in self.v.values()),1418604)
        self.assertEqual(sum(v[3]for v in self.v.values()),1624100)
        self.assertEqual([self.d["slopes"][str(t)][-1][1]for t in range(617,621)],[27478,16932,18820,16932])

    def test_six_dust_slots_and_spark_reuse(self):
        requests=self.d["requests"]
        dust=[r for r in requests if r[1]=="DustSlot"]
        self.assertEqual([r[0]for r in dust],list(range(623,644,4)))
        self.assertEqual([r[2]for r in dust],[2,4,5,6,7,3])
        self.assertEqual([r[3]for r in dust],[0x31]*6)
        self.assertEqual(requests[1][:5],[624,"SparkSlot",3,11,1])
        self.assertEqual(requests[-1],[664,"WallKick",2,16,14,999,631,100])

    def test_charge_changes_phase_inside_dash(self):
        self.assertEqual(Counter(r[4]for r in self.v.values()),{1140:42,6642:20,6640:20,6758:1})
        self.assertEqual(self.v[632][22:],[79,4,4,1,0])
        self.assertEqual(self.v[633][22:],[80,6,2,2,2])
        self.assertEqual(self.v[633][4],6758)

    def test_dash_jump_defers_integration(self):
        self.assertEqual(self.v[643][15:17],self.v[644][7:9])
        self.assertEqual(self.v[644][5:12],[6,0,239457,167816,0,1363,4])
        self.assertEqual(self.v[644][17],0)
        self.assertEqual(self.v[645][7:11],[240342,166517,885,1299])

    def test_late_wall_snap_preserves_fraction(self):
        self.assertEqual(self.v[660][7]-self.v[660][15],3*256)
        self.assertEqual(self.v[660][5:7],[18,0])
        self.assertEqual(self.v[663][5:7],[16,0])
        self.assertEqual(self.v[664][5:7],[16,2])

    def test_heart_writes_and_terrain_skip(self):
        gate=self.d["gate"]
        self.assertEqual([gate["cost"],gate["open_late"],gate["open_total"]],[188,23884,24060])
        self.assertEqual(gate["diff"],[0x29,0x2a])
        self.assertEqual([w[1:]for w in gate["writes"]],
            [[14,8,1],[106,8,8],[166,8,2],[110,8,1],[163,8,152],[165,8,11]])
        self.assertEqual([t for t,v in self.v.items()if not v[3]],[686])

    def test_mutations(self):
        for path in (("visits",0,2),("slopes","617",3,1),("gate","writes",3,3),("requests",4,3),
                     ("controls",0,4),("observations",3)):
            damaged=deepcopy(self.d)
            item=damaged
            for key in path[:-1]:item=item[key]
            item[path[-1]]=0
            with self.assertRaises(ValueError):
                climb.check(damaged)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"),"Requires approved X2 revision")
    def test_native_controls(self):
        self.assertEqual(climb.controls(climb.asm.load_game("X2")),self.d["controls"])


if __name__=="__main__":
    unittest.main()
