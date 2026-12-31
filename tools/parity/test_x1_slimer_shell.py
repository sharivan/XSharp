"""B318. Controlled BG2, foreground, object and collision checks on X1."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_slimer_shell as check


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class SlimerShell(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = check.asm.load_game("X1")
        cls.result = check.describe(cls.image)
        cls.bounds, cls.inks, cls.powered, cls.outage = cls.result

    def test_held_page_and_packaged_terrain(self):
        self.assertEqual(self.bounds, (-39, 38, -37, 36))
        self.assertEqual(sum(self.inks.values()), 4680)
        self.assertEqual([self.inks[i] for i in range(1, 13)],
                         [255, 249, 128, 409, 117, 255, 137, 280, 367, 456, 695, 1332])

    def test_projectile_pair_is_separate_from_the_shell(self):
        visits = self.powered["visits"]
        self.assertEqual((visits[164]["alone"], visits[164]["overlap"]), (2254, 2426))
        self.assertEqual((visits[192]["goo"], visits[193]["goo"]), (0, 4))
        self.assertEqual((visits[217]["parts"], visits[217]["goo"], visits[217]["spark"]), (47, 4, 6))
        self.assertEqual((visits[217]["alone"], visits[217]["overlap"], visits[217]["above"]),
                         (2266, 2296, 118))
        for route in (self.powered, self.outage):
            for r in route["visits"].values():
                self.assertEqual(r["alone"] + r["overlap"] + r["above"], 4680)
                self.assertLess(r["limits"][0], 32)
                self.assertLess(r["limits"][1], 34)

    def test_power_toggles_the_half_bit(self):
        self.assertEqual(self.powered["full"], list(range(198, 257, 2)))
        self.assertEqual(self.powered["sparks"], list(range(200, 257, 8)))
        self.assertEqual((self.outage["full"], self.outage["sparks"]), ([], []))
        active, outage = (r["visits"][198] for r in (self.powered, self.outage))
        self.assertEqual((active["math"], outage["math"]), (2, 66))
        self.assertEqual(active["sample"], outage["sample"])
        self.assertEqual(active["sample"], (106, 31, 8524, 5285, 6376, 13809))
        self.assertEqual(self.outage["visits"][217]["spark"], 0)

    def test_body_starts_accepting_a_pellet_with_the_shell_visible(self):
        self.assertEqual(self.powered["hits"], self.outage["hits"])
        hits = self.powered["hits"][0]
        self.assertEqual(hits[163], (48, 10, 2, 0, False))
        for t in (164, 165, 198, 199):
            self.assertEqual(hits[t], (47, 5, 0, 7, True))

    def test_rim_extends_beyond_the_contact_box(self):
        edges = self.powered["hits"][1]
        self.assertEqual(len(edges), 8)
        for (x, y), response in edges.items():
            inside = abs(x) <= 32 and abs(y) <= 28
            self.assertEqual((response[0], response[-1]), (48-int(inside), inside))

    def test_last_inhibited_visit_then_retry(self):
        retries = self.powered["hits"][2]
        for t in range(165, 172):
            self.assertEqual(retries[t], (47, 5 if t < 171 else 3, 0, 171-t, True))
        for t in (172, 173):
            self.assertEqual(retries[t], (46, 5, 0, 7, True))

    def test_report_is_current(self):
        self.assertEqual(check.DEST.read_text(encoding="utf-8"), check.render(self.image, self.result))


if __name__ == "__main__":
    unittest.main()
