"""Keep the two historical transitions separate from remaining CPU differences."""
from copy import deepcopy
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_contact_revisions as c


class ContactUpdates(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = c.read()

    def test_replay_reports_and_managed_sources(self):
        self.assertEqual(len(c.verify(self.data)), 7)
        for name, text in c.documents(self.data).items():
            self.assertEqual((c.DEST/name).read_text(encoding="utf-8"), text)
        bad = deepcopy(self.data)
        bad["x3_current_motors"]["later"]["motor_upper"][0][1] += 1
        with self.assertRaises(ValueError):
            c.verify(bad)

    def test_first_and_second_receivers_are_independent_of_damage(self):
        old, new = c.cases(self.data)["solar_chain"]
        self.assertTrue(all(r["differingFields"] for r in old.values()))
        self.assertEqual({k for k, r in new.items() if not r["differingFields"]},
                         {*c.chain.REFLECTIONS, "solar-chain-18-2-8-1", "solar-chain-24-2-8-1",
                          "solar-chain-24-0-8-1"})
        fields = ("firstHit", "openAfterFirst", "secondHit", "bodyLeft", "lastRoutine", "drops", "debit")
        pair = new["solar-chain-24-1-8-1"]
        self.assertEqual([tuple(pair[k][f] for f in fields) for k in ("cpu", "managed")],
                         [(1, 1, 1, 7, 8, 0, 16), (1, 0, 0, 8, 6, 1, 16)])

    def test_only_the_two_signal_fields_change_once_per_motor(self):
        old, new = c.cases(self.data)["x3_current_motors"]
        before = c.replay.load("x3_current_motors").recorded
        for k, rows in self.data["x3_current_motors"]["later"].items():
            n = new[k]["native"]
            a, b = old[k]["managed"], new[k]["managed"]
            self.assertEqual((a["damage"], a["signal"], b["signal"], b["marked"]),
                             (b["damage"], b["damage"], b["damage"]+1, b["damage"]+1))
            self.assertEqual(b["damage"]-n["damage"], 2 if n["dx"] == 25 else 1)
            differences = [(r[0], i, x, y) for r, s in zip(before[k], rows, strict=True)
                           for i, (x, y) in enumerate(zip(r, s, strict=True)) if x != y]
            self.assertEqual(differences, [(b["damage"], 8, 1, 0), (b["damage"], 9, 1, 0)])


if __name__ == "__main__":
    unittest.main()
