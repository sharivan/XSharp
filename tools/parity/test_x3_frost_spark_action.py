"""P02. A restricted $0B visit and a matching $14 are independent conditions."""
import os
import unittest

from native_x3_catfish_scenes import word
from native_x3_frost_spark_probe import DUST, FULL, PIECE, RESTRICTED, SPARK, dash_slots, spark_run


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
SITE, LATER = 0x1978, 0x19F8


def occupied(r, m):
    return r[m + 10] if r[m] else None


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA and Frost Shield")
class SparkAction(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.trials = {(visit, owner): spark_run(ROOT, visit=visit, owner=owner)
                      for visit in (True, False) for owner in (True, False)}

    def test_restricted_dispatch_and_owner_are_separate_tests(self):
        for (visit, owner), rows in self.trials.items():
            for first, resumed, m in ((349, 358, SITE), (763, 768, SITE), (3962, 3971, 0x1918)):
                self.assertEqual(rows[first].visits, ((RESTRICTED, m),))
                self.assertEqual(rows[first + 1].visits, ((RESTRICTED, m),))
                self.assertEqual(rows[first].owners, ((m, 20, 20, 20),) if visit else ())
                self.assertEqual(rows[first + 1].owners, ((m, 24, 24 if owner else 20, 20),) if visit else ())
                self.assertEqual(rows[first].ram[0x09DA], 20)
                self.assertEqual(rows[first + 1].ram[0x09DA], 24)
                self.assertEqual((rows[resumed].ram[0x1F29], rows[resumed].ram[0x09DA]), (0, 24))
                if not visit:
                    self.assertEqual(rows[resumed].visits, ((FULL, m),))
                    self.assertEqual(rows[resumed].owners, ((m, 24, 24 if owner else 20, 20),))
            self.assertEqual(rows[763].ram[SITE + 19], 2 if visit else 3)

    def test_lifetime_and_first_free_slot_are_distinct(self):
        for switches, first, second, on_770, on_787 in (
                ((True, True), 350, 764, DUST, DUST),
                ((True, False), 350, 776, SPARK, DUST),
                ((False, True), 358, 768, DUST, DUST),
                ((False, False), 359, 783, SPARK, PIECE)):
            rows = self.trials[switches]
            for start, end in ((349, first), (763, second)):
                self.assertEqual(next(t for t in range(start, end + 1)
                                      if occupied(rows[t].ram, SITE) != SPARK), end)
            self.assertEqual(occupied(rows[770].ram, SITE), on_770)
            self.assertEqual(occupied(rows[787].ram, SITE), on_787)
            self.assertEqual(occupied(rows[787].ram, LATER), DUST if on_787 == PIECE else PIECE)
            for t in range(763, 789):
                self.assertEqual(rows[t].ram[0x09D6:0x1818], self.trials[True, True][t].ram[0x09D6:0x1818], t)

    def test_same_actor_marker_after_the_extra_spark_entry(self):
        for (visit, owner), rows in self.trials.items():
            shifted = not visit and not owner
            r = rows[777].ram
            self.assertEqual(rows[777].cursor, 0xD0 if shifted else 0xC0)
            self.assertEqual([word(r, 0x780 + 2 * i) for i in range(r[0xEA])],
                             [0x0B48, SITE] if shifted else [0x0B48])
            self.assertEqual([word(r, 0x800 + 2 * i) for i in range(r[0xEC])],
                             [0x1318, 0x1358, 0x18F8, 0x1938])
            self.assertEqual(dash_slots(rows[777].ram).get(SITE), DUST if owner else SPARK if shifted else None)
