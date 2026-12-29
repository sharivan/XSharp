"""P04. Sea Canthller wait entry, five skipped player visits and release."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from linux_x2_sea_timing import MOVIE, block, receipt

SKIPS = (249, 259, 266, 272, 279)


@unittest.skipUnless(os.getenv("XSHARP_TEST_SEA_TIMING"), "Set XSHARP_TEST_SEA_TIMING")
class SeaTiming(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.low, cls.calls, _ = receipt(Path(os.environ["XSHARP_TEST_SEA_TIMING"]))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X2_EMITTER"), "Set XSHARP_TEST_X2_EMITTER")
    def test_all_prior_emitter_low_wram(self):
        from linux_movie_audit import digest
        from linux_x2_water import private
        folder = private(Path(os.environ["XSHARP_TEST_X2_EMITTER"])/"normal")
        self.assertEqual(digest(folder/"recording.bk2"), MOVIE)
        for n in range(216, 606):
            self.assertEqual((folder/f"{n}-WRAM.bin").read_bytes(), block(self.low, n), n)

    def test_each_request_follows_the_player(self):
        calls = [r for r in self.calls if 238 <= r[0] <= 468]
        def where(pc):
            return [r[0] for r in calls if r[1] == pc]
        visits = [n for n in range(239, 468) if n not in SKIPS]
        self.assertEqual(len(visits), 224)
        for pc in (0xCEA4, 0x08962F, 0xCEA8):
            self.assertEqual(where(pc), [238, *visits, 468])
        self.assertEqual(where(0x08A73E), visits)
        self.assertEqual(where(0x08A76E), visits[1:43])
        self.assertEqual(where(0x08DCDD), [238])
        self.assertEqual(where(0x08DD02), [467])
        for n, post, issue, value in ((238, 0x07D93D, 0x08DCDD, 0x9E),
                                       (467, 0x07D9E1, 0x08DD02, 0x80)):
            sites = (0xCEA8, post, issue, 0xCF49, 0xCEA4, 0x08962F)
            actual = [(r[0], r[1], r[14]) for r in calls if
                      (r[0] == n and r[1] in sites[:4]) or (r[0] == n+1 and r[1] in sites[4:])]
            self.assertEqual(actual, list(zip([n]*4+[n+1]*2, sites, [0, 0, 0, value, value, 0])))
            self.assertEqual([block(self.low, t)[0xA7B] for t in (n, n+1)], [value, 0])

    def test_no_second_visit_during_cx4_completion(self):
        for n, polls, line in zip(SKIPS, (130, 148, 152, 152, 152), (227, 229, 233, 234, 239)):
            calls = [row for row in self.calls if row[0] == n]
            suffix = [0x7E26CD, 0x7E26D4, 0x7E2000, 0xD2AA, 0x817A]
            if n == 272:
                suffix.insert(0, 0x7E26C1)
            elif n == 279:
                suffix = [0x7E2000, 0x7E2680, 0x7E26A8, 0x7E26B4, 0x7E26C1,
                          0x7E26CD, 0x7E26D4, 0xD2AA, 0x817A]
            self.assertEqual([r[1] for r in calls], suffix, n)
            complete = calls[suffix.index(0x7E26CD)]
            self.assertEqual((complete[16], complete[3]), (polls, line), n)
            previous, current = (block(self.low, t) for t in (n-1, n))
            self.assertTrue(all(r[11:14] == (*previous[0x9CB:0x9CD], 255) for r in calls), n)
            self.assertEqual(previous[0x9CB:0x9CD], current[0x9CB:0x9CD], n)
            self.assertEqual(previous[0x9D8:0x9F6], current[0x9D8:0x9F6], n)


if __name__ == "__main__":
    unittest.main()
