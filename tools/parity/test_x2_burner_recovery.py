"""P01. Guard the boundary after the last carried Speed Burner visit."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_burner_recovery as burner


class BurnerRecovery(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = burner.read()
        cls.rows = {r[0]:r for r in cls.data["rows"]}
        cls.controls = cls.data["controls"]

    def test_receipt_and_generated_report(self):
        self.assertEqual(self.data["observations"],[213,5538,24357])
        self.assertEqual([sum(r[k] for r in self.rows.values()) for k in range(1,6)],
                         [911456,338744,1449450,86714,62296])
        self.assertEqual(burner.DEST.with_suffix(".md").read_text(encoding="utf-8"),burner.render(self.data))

    def test_flame_and_player_images_have_separate_owners(self):
        before,after = self.rows[341],self.rows[342]
        self.assertEqual(before[7:9],[6,2])
        self.assertEqual(before[19:27],[25,2,0xA51D,1,1,1,2,23])
        self.assertEqual(after[7:9],[94,1])
        self.assertEqual(after[19:22],[54,1,0xA614])
        self.assertEqual([before[2]-2862,after[2]-2862],[6802,2448])

    def test_last_dash_step_and_hidden_retirement(self):
        self.assertEqual(self.rows[366][9]-self.rows[341][9],25*1141)
        self.assertEqual(self.rows[366][18],255)
        self.assertEqual(self.rows[366][22:],[1,1,1,10,23,10])
        self.assertEqual(self.rows[367][22:],[0,0,0,0,23,10])
        self.assertEqual([self.rows[t][2] for t in (366,367,368)],[12470,3406,2462])

    def test_recovery_skips_velocity_reload(self):
        a,b = self.rows[367],self.rows[368]
        self.assertEqual(a[11:14],[0,0,1141])
        self.assertEqual(b[11:14],[1141,-64,1141])
        self.assertEqual([a[17],b[17]],[4,0])
        self.assertEqual([b[9]-a[9],b[10]-a[10]],[1141,64])
        self.assertEqual(b[1]-b[6],19320)
        self.assertEqual([self.rows[t][12] for t in (389,390,391,393)],[-1408,-1472,-1472,-1472])

    def test_idle_charge_requires_both_arm_and_selection(self):
        c = self.controls
        self.assertEqual(c["burner"],c["withoutMarker"])
        self.assertEqual([c[k][3] for k in ("plain","upgraded","noUpgrade","burner")],[900,968,758,968])
        self.assertEqual(c["burner"][0]-c["plain"][0],68)
        self.assertEqual(c["burner"][8:],c["plain"][8:])

    def test_selection_edges_and_held_paths(self):
        for name,t in (("previous",377),("keep",378),("reset",379),("heldPair",380),("next",395)):
            with self.subTest(name=name):
                r,c = self.rows[t],self.controls[name]
                self.assertEqual([r[4],r[14]],[c[1],c[4]])
                self.assertEqual(r[6],c[1]-740+c[2]-498+68)
        self.assertEqual(self.controls["previous"][4:8],[12,2,32,2])
        self.assertEqual(self.controls["keep"][4:8],[12,0,0,0])
        self.assertEqual(self.controls["reset"][4:8],[0,0,0,1])
        self.assertEqual(self.controls["next"][4:8],[2,4,32,2])

    def test_dash_high_byte_and_next_weapon_boundary(self):
        a,b = self.rows[393],self.rows[394]
        self.assertEqual((a[12]&255,b[12]&255),(64,64))
        self.assertEqual(b[11:14],[885,-192,885])
        self.assertEqual(b[10],a[10])
        self.assertEqual(self.rows[400][15:17],[150,0])
        self.assertEqual(self.rows[401][15:17],[0,2])
        self.assertEqual(self.rows[401][22:27],[1,0,1,2,7])
        self.assertIsNone(self.rows[401][6])

    def test_detect_changed_evidence(self):
        for mutate in (lambda d:d.update(state=""),
                       lambda d:d.update(revision=""),
                       lambda d:d.update(managed=""),
                       lambda d:d["rows"][0].__setitem__(19,54),
                       lambda d:d["rows"][25].__setitem__(9,130941),
                       lambda d:d["rows"][27].__setitem__(6,0),
                       lambda d:d["rows"][27].__setitem__(13,376),
                       lambda d:d["rows"][53].__setitem__(12,-256),
                       lambda d:d["rows"][-1].__setitem__(6,68),
                       lambda d:d["changes"][2][2].__setitem__(1,2)):
            bad = deepcopy(self.data)
            mutate(bad)
            with self.assertRaises(ValueError):
                burner.check(bad)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"),"requires the approved X2 revision")
    def test_control_inputs(self):
        self.assertEqual(burner.controls(burner.asm.load_game("X2")),self.controls)


if __name__ == "__main__":
    unittest.main()
