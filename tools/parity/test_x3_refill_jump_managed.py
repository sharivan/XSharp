"""B99. Keep state names, motion, jump age and displayed air cells independent."""
import os
from pathlib import Path
import unittest

import managed_x3_refill_jump as study


class ClockRecords(unittest.TestCase):
    def test_clock_schema(self):
        one = "2 hold 16 JUMP False False 6 0 -1983744 -234240 7 24 1"
        self.assertEqual(study.parse([one])[2, "hold", 16].pose, (24, 1))
        for rows in ([one, one], [one.replace("False", "yes")], [one[:-2]]):
            with self.assertRaises(ValueError):
                study.parse(rows)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3") and os.getenv("XSHARP_TEST_X3_REFILL_BUILD"),
                     "Requires private X3 USA, ce0f310a6 test build and .NET 9")
class RisingComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.runs, cls.rows, cls.differences = study.observe(Path(os.environ["XSHARP_TEST_X3_REFILL_BUILD"]))

    def test_controls_and_input_policies(self):
        self.assertEqual(sum(t >= 0 for _, _, t in self.rows), 328)
        self.assertEqual(sum(t > 0 for _, _, t in self.rows), 317)
        self.assertEqual(self.differences[0, "hold"], ())
        self.assertEqual(self.rows[0, "hold", 8].state, "GOING_UP")
        for (gain, policy), (_, release, _) in self.runs.items():
            expected = {"hold": 4, "fresh": 4, "early": 0, "release": 0, "later": 1}[policy]
            self.assertEqual(self.differences[gain, policy], tuple(range(release+1, release+1+expected)))
            free = self.rows[gain, policy, release+1]
            self.assertEqual((free.state, free.pose), ("FALL", (25, 3)) if not expected else
                             ("JUMP", (24, 1 if gain == 2 else 2)))
            if policy == "later":
                self.assertEqual(self.rows[gain, policy, release+2].pose, (25, 3))

    def test_holds_and_later_state_changes(self):
        for gain in (2, 8):
            contact, release, visits = self.runs[gain, "hold"]
            for t in range(contact+1, release+1):
                v = self.rows[gain, "hold", t]
                self.assertEqual((visits[t].move, v.state, v.age, v.blocked, v.frozen),
                                 (24, "JUMP", contact, True, t < release))
            for i in range(1, 5):
                t = release+i
                v = self.rows[gain, "hold", t]
                self.assertEqual((visits[t].move, v.age, v.state),
                                 (0x0206, contact+i, "JUMP" if contact+i < 8 else "GOING_UP"))
                self.assertEqual(v.pose, self.rows[0, "hold", contact+i].pose)

    def test_report(self):
        self.assertEqual(study.render(self.runs, self.rows, self.differences),
                         study.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
