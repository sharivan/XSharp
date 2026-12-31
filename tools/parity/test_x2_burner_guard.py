"""P01. Guard costs and slot ownership across the two ordinary Crystal Hunter hits."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0,str(Path(__file__).resolve().parent))
import native_x2_burner_guard as guard


class BurnerGuard(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = guard.read()
        cls.rows = {r[0]:r for r in cls.data["rows"]}
        cls.owner = cls.data["controls"]["owner"]
        cls.capture = cls.data["controls"]["capture"]

    def test_receipt_and_markdown(self):
        self.assertEqual(self.data["observations"],[318,9284,24357])
        self.assertEqual([sum(r[k] for r in self.rows.values()) for k in (1,5)],[476824,206160])
        self.assertEqual(sum(bool(r[5]) for r in self.rows.values()),39)
        self.assertEqual(guard.DEST.with_suffix(".md").read_text(encoding="utf-8"),guard.render(self.data))

    def test_enter_and_submit(self):
        self.assertEqual(self.rows[383][1:9],[4560,4560,0,0,1966,1966,0,0])
        self.assertEqual(self.rows[384][1:9],[4728,4728,264,356,2916,2916,264,356])
        self.assertEqual(self.rows[385][1:9],[6954,6954,2760,2186,7242,7242,2760,2186])
        self.assertEqual([self.rows[t][14] for t in (384,400,401,402,403,419,505)],[59,43,42,41,41,41,41])

    def test_receiver_delta_counts_post_hit_work_once(self):
        for t,k,delta in ((401,1,0),(401,5,0),(402,1,0),(402,5,1016),(419,1,70)):
            r = self.rows[t]
            self.assertEqual(r[k]-r[k+1]-(r[k+3]-2186),delta)
        self.assertEqual(self.rows[402][5:9],[16406,7242,2760,10334])
        self.assertEqual(self.rows[419][1:5],[15306,6894,2760,10528])
        self.assertEqual(self.rows[419][5:9],[3202,3202,0,0])

    def test_owner_condition_precedes_body_reaction(self):
        self.assertEqual(self.rows[401][13:16],[2,42,1])
        self.assertEqual(self.rows[402][13:16],[2,41,0])
        self.assertEqual(self.rows[402][22:27],[2,2,0,129,128])
        self.assertEqual(self.rows[403][13:16],[4,41,0])
        self.assertEqual(self.rows[403][22:27],[2,2,2,129,128])
        self.assertEqual(self.rows[409][13:16],[6,41,0])
        self.assertEqual([self.rows[t][9] for t in (403,404,409,410)],[1178,806,1984,0])

    def test_shield_integrates_after_gravity(self):
        r = self.rows[403]
        self.assertEqual(r[27:30],[708*256,896*256,1152])
        for t in range(404,420):
            before,after = self.rows[t-1],self.rows[t]
            self.assertEqual(after[29],before[29]-24)
            self.assertEqual(after[28],before[28]-after[29])
            self.assertEqual(after[27],before[27])
        self.assertEqual(self.rows[419][28:30],[214208,768])
        self.assertEqual([self.rows[t][10] for t in (404,406,417)],[232,806,914])

    def test_owner_validation_queues_clear(self):
        self.assertEqual([self.owner[k][0] for k in ("absent","other","retired","frozen")],[536,606,676,702])
        self.assertEqual(self.owner["disabled"][:6],[798,1,2,2,2,1])
        self.assertEqual(self.owner["frozen"][:6],[702,1,4,2,2,1])
        self.assertEqual(self.owner["resume"][8:10],[213464,744])
        self.assertEqual(self.owner["cleanup"][:6],[414,0,0,0,0,0])
        self.assertEqual(self.rows[420][22:26],[4,2,2,1])
        self.assertEqual(self.rows[421][22:26],[0,0,0,0])
        self.assertEqual(self.rows[420][27:],self.rows[419][27:])
        self.assertEqual([self.rows[t][5] for t in (420,421,422)],[702,414,0])

    def test_frozen_body_outlives_submission(self):
        self.assertEqual([self.rows[t][1] for t in (420,502,503,505)],[2384,2384,2000,2000])
        self.assertEqual([self.rows[t][16] for t in (502,503,504,505)],[129,0,0,0])
        self.assertEqual([self.capture[k][0] for k in ("normal","zero","top","above","bottom","below","left")],
                         [2384,2384,2384,2000,2384,2000,1836])
        self.assertEqual(self.capture["normal"][5:],[47,1,0xF30E,140,41])

    def test_mutation_guards(self):
        for mutate in (lambda d:d.update(state=""),lambda d:d.update(marks=""),
                       lambda d:d["rows"][19].__setitem__(15,1),
                       lambda d:d["rows"][20].__setitem__(28,0),
                       lambda d:d["rows"][36].__setitem__(1,10528),
                       lambda d:d["rows"][37].__setitem__(5,414),
                       lambda d:d["rows"][-1].__setitem__(16,129)):
            bad = deepcopy(self.data)
            mutate(bad)
            with self.assertRaises(ValueError):
                guard.check(bad)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"),"requires the approved X2 revision")
    def test_cpu_cases(self):
        self.assertEqual(guard.controls(guard.asm.load_game("X2")),self.data["controls"])


if __name__=="__main__":
    unittest.main()
