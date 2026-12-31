"""P01. Air dash exit, delayed fall, spark retirement and exact Neons task boundaries."""
from copy import deepcopy
import os
from pathlib import Path
from struct import pack
import sys
import unittest

sys.path.insert(0,str(Path(__file__).resolve().parent))
import native_x2_neons_exit as ex


class NeonsExit(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data=ex.read()
        cls.m=cls.data["moves"]
        cls.rows=cls.data["visits"]
        cls.c={(k,right):r for k,right,r in cls.data["controls"]}

    def test_receipt_and_markdown(self):
        self.assertEqual(ex.render(self.data),ex.DEST.with_suffix(".md").read_text(encoding="utf-8"))

    def test_write_state_size_and_byte_order(self):
        b=bytearray(8192)
        b[ex.P+4:ex.P+7]=bytes((1,2,3))
        b[ex.P+7:ex.P+10]=bytes((4,5,6))
        b[0x1818]=1
        b[0x1818+39*32]=2
        b[0x9cc]=123
        v=ex.state(b)
        self.assertEqual((len(v),v[2:10]),(54,bytes((1,2,3,0,4,5,6,0))))
        self.assertEqual(v[-9:],pack("<BQ",123,1+(1<<39)))

    def test_rolling_prefixes_are_pinned(self):
        self.assertEqual(self.data["dispatch"]["524"],[
            "166b7f7756c797cfef395d5b29a8fd363ed39b487c71d67ab54910df2d0bbe0a",
            "b71588c2e092f6a5cef35fb28cd9ef96b2feb63f4548db434f77ecdc91c98554"])
        self.assertEqual(self.data["dispatch"]["530"],[
            "22bcbb207093d249b5b36a81756c4b005715b4b6e0299542c4a29d39deac05ef",
            "50ba29dd55ad87447aca61ed771471e21762fc640217d117796efc4e8e23b73b"])

    def test_recorded_phases_charge_refresh_only_once(self):
        for t,row in self.rows.items():
            stamps=row["clocks"]
            w=row["work"]
            length=262*1364
            within=(stamps[0]-225*1364)%(2*length-4)
            phase=ex.dash.vblank_phase(int(t),stamps[0]-within+length*(within>=length))
            # CE75..D25A has no DMA. Recover intrinsic time by subtracting refresh.
            ticks=[ex.route.game.elapsed(phase,stamp) for stamp in stamps[:-1]]
            for i,(a,b) in enumerate(((0,2),(2,9),(9,12),(12,14),(14,15),(15,16))):
                self.assertEqual(ticks[i+1]-ticks[i],sum(w[a:b]))

    def test_terminal_move_freezes_animation(self):
        last,normal=self.m["525"],self.m["525_timer1"]
        self.assertEqual((last[0],normal[0]),(10964,11244))
        self.assertEqual(last[1:3],normal[1:3])
        self.assertEqual(last[3]-normal[3],-280)
        self.assertEqual(last[6:11],normal[6:11])
        self.assertEqual((last[4:6],normal[4:6]),([86,0],[84,1]))
        self.assertEqual((last[11],normal[11]),(255,0))
        self.assertEqual((last[-3],normal[-3]),(2,1))

    def test_button_hold_and_reversal(self):
        self.assertEqual(self.m["525_none"],self.m["525"])
        self.assertEqual(self.m["525"][0]-self.m["525_tap"][0],68)
        self.assertEqual([self.m["525_"+k][0]for k in ("left","release")],[10460,10368])
        for k in ("525_release","525_left"):
            self.assertEqual(self.m[k][6:12],[203100,201882,885,-45,0xB045,0])

    def test_steering_finishes_recovery_without_gravity(self):
        r=self.m["526"]
        self.assertEqual(r[4:11],[8,0,203985,201882,0,0,0xA153])
        self.assertEqual(r[15:19],[4,7,885,16])
        self.assertEqual(r,self.m["526_release"])
        self.assertEqual(r[4:],self.m["526_left"][4:])
        self.assertEqual(self.m["526_none"],self.m["526_free"])
        self.assertEqual(self.m["526_free"][4:10],[86,1,203985,201946,0,-64])

    def test_gradual_fall_restores_dash_speed(self):
        for i in range(1,5):
            r=self.m[str(526+i)]
            self.assertEqual(r[4:10],[8,2,203985+885*i,201882+32*i*(i+1),885,-64*i])

    def test_terminal_spark_and_slot_reuse(self):
        self.assertEqual([r["mask"]for r in self.rows.values()],[7,3,3,3,3,7,7])
        self.assertEqual(self.rows["525"]["actors"]["1858"],[0xF712,11,528])
        for t in ("526","527","528"):
            self.assertNotIn("1858",self.rows[t]["actors"])
        self.assertEqual(self.rows["529"]["actors"]["1858"],[0xF726,15,1846])
        self.assertEqual(self.rows["529"]["actors"]["0D58"],[0xFCB3,17,5036+166])

    def test_lethal_visit_keeps_old_link(self):
        v=self.rows["530"]
        self.assertEqual([v["actors"][k][-1]for k in ("0D58","1858","0D98")],[18278,1886,3610])
        self.assertEqual((self.data["contact"]["X"],self.data["contact"]["Y"]),(934,814))
        self.assertEqual(self.data["contact"]["Dormant"],self.data["contact"]["Forced"])

    def test_neutral_advances_seven_times_then_exits(self):
        for right in (True,False):
            rows=self.c["neutral",right]
            self.assertEqual(len(rows),9)
            for i,v in enumerate(rows[1:],1):
                n=min(7,i)
                self.assertEqual(v[3:7],[885 if right else -885,32*n*(n+1),0,-64*n])
                self.assertEqual(v[8:],[8-i,4 if i==8 else 0])
            self.assertEqual(self.c["release",right][0][3],0)
            self.assertEqual(self.c["reverse",right][0][3],0)

    def test_changed_callback_or_state_fails(self):
        for path in (("dispatch","525",0),("visits","527","mask"),("tasks",1)):
            damaged=deepcopy(self.data)
            target=damaged
            for name in path[:-1]:target=target[name]
            target[path[-1]]=0
            with self.assertRaises(ValueError):
                ex.check(damaged)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"),"Requires the approved X2 revision")
    def test_cpu_cases(self):
        self.assertEqual(self.data["controls"],ex.controls(ex.asm.load_game("X2")))


if __name__=="__main__":
    unittest.main()
