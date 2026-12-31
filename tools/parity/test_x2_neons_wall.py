"""P01. Keep the wall, weapon release and held-charge clocks separate."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_neons_wall as wall


class NeonsWall(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = wall.read()
        cls.rows = {r[0]:r for r in cls.data["rows"]}
        cls.controls = cls.data["controls"]

    def test_reference_and_report(self):
        self.assertEqual(self.data["observations"],[415,16210,31396])
        self.assertEqual(sum(r[1] for r in self.rows.values()),1118242)
        self.assertEqual(sum(r[2] for r in self.rows.values()),1426032)
        self.assertEqual(wall.DEST.with_suffix(".md").read_text(encoding="utf-8"),wall.render(self.data))

    def test_early_position_and_late_contact(self):
        for t,x,late in ((535,827,17652),(536,829,21042),(537,826,21140),(560,826,17652),(582,827,16054)):
            r = self.rows[t]
            self.assertEqual([r[7]>>8,r[14],r[12],r[2]],[x,825,1,late])
        self.assertEqual(self.rows[536][5:7],[18,0])
        self.assertEqual(self.rows[536][9:11],[885,-640])
        self.assertEqual(self.rows[537][9:11],[256,0])
        self.assertEqual([self.rows[t][18] for t in range(536,540)],[0,7,6,6])

    def test_direct_kick_with_retained_contact(self):
        r = self.rows[561]
        self.assertEqual(r[1:7],[21412,13652,286,614,16,0])
        self.assertEqual(r[11:16],[1,0,59,825,759])
        c = self.controls
        self.assertEqual(c["direct"][:10],c["clear"][:10])
        self.assertEqual(c["direct"][-3:],[1,0,1])
        self.assertEqual(c["direct"],c["noMarker"])
        self.assertEqual(c["actorKick"],c["clear"])
        self.assertEqual(c["noJump"][1:3],[18,0])
        self.assertEqual(c["clearNoJump"][1:3],[8,2])
        self.assertEqual(c["noJump"][0]-c["clearNoJump"][0],356)
        self.assertEqual(c["actorSide"][1:3],[18,0])

    def test_side_probe_rejection(self):
        self.assertEqual(self.controls["noWall"][-3:],[1,1,0])
        self.assertEqual(self.controls["kind36"][-3:],[1,0,0])
        self.assertEqual(self.controls["kind39"][-3:],[1,0,1])
        self.assertEqual(self.controls["slide"][:10],self.controls["slideClear"][:10])

    def test_kick_flash_origins(self):
        for (t,flash),y in zip(self.data["flashes"],(786,777,727),strict=True):
            self.assertEqual(flash,dict(Slot=2,X=839,Y=y,Flags11=0x64))
            origin = self.rows[t]
            self.assertEqual(y,origin[15]+(-16 if origin[19]==2 else 18))

    def test_launch_and_displacement_are_separate(self):
        for edge,vx in ((539,-376),(561,-376),(589,-885)):
            with self.subTest(edge=edge):
                self.assertEqual([self.rows[edge+k][16] for k in range(1,6)],[3,2,1,0,8])
                start = self.rows[edge]
                launch,step = self.rows[edge+5], self.rows[edge+6]
                self.assertEqual(start[7:9],launch[7:9])
                self.assertEqual(launch[9:11],[vx,1363])
                self.assertEqual(step[7:11],[launch[7]+vx,launch[8]-1299,vx,1299])
                self.assertEqual(self.rows[edge+13][5:7],[6,2])
        self.assertEqual([self.rows[t][21] for t in (587,588,589,590,594)],[10,9,8,16,12])

    def test_weapon_count_and_charge_gate_do_different_work(self):
        c = self.controls
        for name,delta,counter in (("noActive",454,9),("noCharged",466,10),("noParts",920,10)):
            self.assertEqual(c[name][0]-c["direct"][0],delta)
            self.assertEqual(c[name][9],counter)
        self.assertEqual(self.rows[549][22:25],[2,1,9])
        self.assertEqual(self.rows[562][22:25],[1,0,9])
        self.assertEqual(self.rows[563][22:25],[0,0,10])

    def test_charge_threshold_and_palette(self):
        self.assertEqual(self.rows[572][24:],[19,2,0,0,6])
        self.assertEqual(self.rows[573][24:],[20,4,4,4,0])
        self.assertEqual(self.rows[573][4],2346)
        self.assertEqual([self.rows[t][4] for t in range(574,580)],[1140,1140,1140,6642,1140,6640])
        self.assertEqual([self.rows[t][28] for t in range(575,581)],[0,0,2,2,0,0])

    def test_reject_invalid_receipt(self):
        for mutate in (lambda d:d.update(state=""),
                       lambda d:d.update(revision=""),
                       lambda d:d.update(managed=""),
                       lambda d:d["rows"][5].__setitem__(14,827),
                       lambda d:d["rows"][31].__setitem__(11,0),
                       lambda d:d["rows"][32].__setitem__(24,10),
                       lambda d:d["rows"][43].__setitem__(4,1140),
                       lambda d:d["rows"][64].__setitem__(9,-376),
                       lambda d:d["controls"]["direct"].__setitem__(0,22152)):
            bad = deepcopy(self.data)
            mutate(bad)
            with self.assertRaises(ValueError):
                wall.check(bad)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"),"requires the approved X2 revision")
    def test_synthetic_controls(self):
        self.assertEqual(wall.controls(wall.asm.load_game("X2")),self.controls)


if __name__ == "__main__":
    unittest.main()
