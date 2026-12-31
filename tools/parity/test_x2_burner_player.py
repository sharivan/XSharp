"""P01. Recheck Burner shooting, support, and the two clock projections."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0,str(Path(__file__).resolve().parent))
import native_x2_burner_player as player


class BurnerPlayer(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = player.read()
        cls.rows = {r[0]:r for r in cls.data["rows"]}
        cls.cases = cls.data["controls"]
        cls.changes = cls.data["changes"]

    def test_paired_reference_and_report(self):
        self.assertEqual(self.data["observations"],[257,6682,24357])
        self.assertEqual([sum(r[k] for r in self.rows.values()) for k in range(1,8)],
                         [738326,838310,21344,60812,7992,11840,58148])
        self.assertEqual(player.DEST.with_suffix(".md").read_text(encoding="utf-8"),player.render(self.data))

    def test_equal_emission_costs_and_separate_pose_keys(self):
        air,ground = (self.cases["launch"][k] for k in ("air","ground"))
        self.assertEqual(air,[5920,0xDB00,1,0,8,16,1,187,0xA633,0x10D8,44])
        self.assertEqual(ground,[5920,0xDA00,1,0,8,16,1,186,0xA62D,0x10D8,40])
        marks = dict(self.data["emission"])
        self.assertEqual(len(marks),17)
        self.assertEqual([marks[k] for k in (0x08B711,0x08B715,0x08B85C,0x08B8BB,0x08B923,0x08B735)],
                         [378,620,796,1700,2198,3518])

    def test_outgoing_and_total_are_independent(self):
        c = self.cases["launch"]
        self.assertEqual(c["total2"][:3],[5920,0xDB00,1])
        for key,cost in (("active",254),("busy",302),("locked",410),("total3",1038),("full",2244)):
            self.assertEqual(c[key][:2],[cost,0x5C00])
            self.assertEqual(c[key][9],0)
        for key,skipped in (("firstFree",1),("lastFree",8)):
            self.assertEqual(c[key][0],5920+174*skipped)
            self.assertEqual(c[key][9],0x10D8+64*skipped)

    def test_energy_cutoff_and_late_gate(self):
        c = self.cases["launch"]
        self.assertEqual(c["empty"][:3],[1824,0x4000,0])
        self.assertEqual(c["nearlyEmpty"][:3],[1824,0x40FF,0])
        self.assertEqual(c["one"][:3],[5920,0xC000,1])
        self.assertEqual(c["enhanced"][:3],[5976,0xDB80,1])
        self.assertEqual(c["lateGate"][:6],[3618,0xDB00,0,0,8,255])
        self.assertEqual(c["lateGate"][9],0)

    def test_whole_call_cost_does_not_price_a_shot(self):
        for t,delta in ((401,10204),(419,364)):
            r,without = self.rows[t],self.changes["noFire"+str(t)]
            self.assertEqual(r[1]-without[0],delta)
            self.assertEqual(r[4]-without[1],116)
            self.assertEqual(delta,5920+10+116+r[5]-without[2]+r[7]-without[3])
        self.assertEqual([self.rows[t][11:13] for t in (401,418,419,420)],[[255,15],[1,0],[0,15],[15,15]])

    def test_dash_release_and_recovery(self):
        release,held,supported = (self.changes[k+"406"] for k in ("recorded","dash","floor"))
        self.assertEqual(release[:3],[11288,86,0])
        self.assertEqual(held[:3],[12224,84,1])
        self.assertEqual(supported[:3],[11340,32,0])
        self.assertEqual(held[3]-release[3],885)
        self.assertEqual([held[7:9],release[7:9]],[[10,3],[11,4]])
        right,neutral = self.changes["recorded407"],self.changes["noDirection407"]
        self.assertEqual(right[:3],[16876,8,0])
        self.assertEqual(neutral[:3],[18336,86,1])
        self.assertEqual(neutral[4]-right[4],64)
        self.assertEqual([right[10],neutral[10]],[4,0])
        self.assertEqual([self.rows[t][24] for t in (406,407)],[None,None])

    def test_timer_expiry_and_threshold(self):
        self.assertEqual([[v[0],v[2]] for v in self.cases["timer"]],[[108,255],[168,15],[168,0],[1752,255]])
        self.assertEqual(self.rows[436][11:15],[0,255,17,2])
        self.assertEqual(self.rows[436][21:23],[25,0xA51D])
        self.assertEqual(self.rows[436][24],-454+180+1644+4098)
        self.assertEqual(self.rows[438][13:18],[19,2,1,1,1])
        self.assertEqual(self.rows[439][13:18],[20,4,0,1,1])
        self.assertEqual(self.rows[439][24],-346+2346-900)

    def test_selector_shortcuts_and_charge_projection(self):
        self.assertEqual(self.cases["select"],[740,740,286,286,394,394])
        for t,cost,selector in self.changes["unretained"]:
            self.assertEqual(cost-self.rows[t][1],selector-self.rows[t][3])
            self.assertEqual(selector,286 if t==438 else 740)
        self.assertEqual([self.rows[t][25] for t in range(440,446)],[7318]+[-346]*5)
        self.assertEqual([self.rows[t][4] for t in range(440,446)],[1140,1140,1140,6642,1140,6640])

    def test_actor_floor_changes_release_landing(self):
        f = self.data["support"][0]
        self.assertEqual(f["none"],[17088,8,2,735,856,885,-64])
        self.assertEqual(f["body"],[24752,4,2,733,856,376,0])
        self.assertEqual(f["hold"],[14096,6,2,735,856,885,83])
        self.assertEqual(self.rows[440][24],7664-346+240)
        for k in self.data["support"]:
            self.assertEqual(k["tile"],k["body"])
            self.assertEqual(k["floor"],k["body"])
            self.assertEqual(k["upper"],k["none"])

    def test_jump_precedes_loss_of_support(self):
        g = self.cases["support"]
        for key in ("jump","leave","tile"):
            self.assertEqual(g[key][2:],[8286,0x08B9C8,0xA153,0,1])
        for key,cost,pc in (("noEdge",136,0x089CDB),("fall",130,0x089CD5),
                            ("blocked",3042,0x089CDB),("blockedFall",3036,0x089CD5)):
            self.assertEqual(g[key][2:6],[cost,pc,0xB045,1])
        edge = self.data["support"][-1]
        self.assertEqual(edge["none"],[31532,6,0,743,856,0,1363])
        self.assertEqual(edge["body"],edge["none"])
        self.assertEqual(edge["fall"][:4],[22892,8,0,743])
        self.assertEqual(edge["dash"][:4],[24536,20,1,747])

    def test_admitted_dispatch_and_projected_animation(self):
        self.assertEqual([t for t,r in self.rows.items() if r[23]],[415,416,417,418])
        self.assertEqual([self.rows[t][24] for t in range(415,419)],[152,128,128,128])
        changes = dict(self.data["fields"])
        self.assertEqual(list(changes),[401,410,417,421,436,440])
        self.assertEqual(changes[417],[[14,54,57],[15,0xA614,0xA62A],[16,54,57]])
        self.assertEqual([i for i,_,_ in changes[440]],[0,2,3,4,5,6,7,8,12,14,15,16])

    def test_changed_receipt(self):
        for mutation in (lambda d:d.update(managed=""),lambda d:d.update(revision=""),
                         lambda d:d["rows"][0].__setitem__(6,10204),
                         lambda d:d["rows"][39].__setitem__(20,0),
                         lambda d:d["rows"][-1].__setitem__(25,0),
                         lambda d:d["support"][-1]["none"].__setitem__(0,22892),
                         lambda d:d["changes"]["unretained"].pop()):
            bad = deepcopy(self.data)
            mutation(bad)
            with self.assertRaises(ValueError):
                player.check(bad)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"),"requires the approved X2 revision")
    def test_cpu_cases(self):
        self.assertEqual(player.controls(player.asm.load_game("X2")),self.cases)


if __name__=="__main__":
    unittest.main()
