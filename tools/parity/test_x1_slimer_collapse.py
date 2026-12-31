"""B320. Keep shell, linked body, small children and exit on distinct clocks."""
from collections import Counter
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_slimer_collapse as check


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class SlimerCollapse(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = check.asm.load_game("X1")
        cls.routes = check.describe(cls.image)

    def test_lethal_before_first_sentinel(self):
        for t, route in self.routes.items():
            rows = route["timeline"]
            self.assertEqual((rows[0]["active"], rows[0]["hp"], rows[0]["linked"]), (0x401, 128, 0x201))
            self.assertIn(0x84AF30, rows[0]["calls"])
            self.assertIn(0x84B40E, rows[0]["calls"])
            self.assertEqual((rows[1]["hp"], rows[1]["linked"]), (255, 0x401))
            self.assertIn(0x82F99B, rows[1]["calls"])
            self.assertEqual(rows[1]["timer"], 2-(t & 1))
            self.assertEqual(route["cues"][0], (1, 0x84B31E, check.A, 0x21))

    def test_held_body_only_uses_odd_clocks_after_transition(self):
        for t, route in self.routes.items():
            end = route["released"]
            for u, r in route["timeline"].items():
                self.assertEqual(r["body"], 47 if u < 2 or u < end and (t+u) & 1 else 0, (t, u))
                if 1 <= u < end:
                    self.assertIn(0x84B791, r["calls"])
                    self.assertNotIn(0x84B40E, r["calls"])
                    self.assertEqual((r["motion"], r["flags"]), ((3200, 832), (12, 1, 0)))

    def test_staging_and_collapse_by_interleaved_rows(self):
        for t, route in self.routes.items():
            profiles = route["profiles"]
            shift = t & 1
            self.assertEqual(profiles[0], (224, 74, 4680))
            if shift:
                self.assertIsNone(profiles[1])
            self.assertEqual(profiles[1+shift], (113, 143, 9262))
            self.assertEqual(profiles[27+shift], (16, 224, 17454))
            self.assertEqual([profiles[29+shift+i][1] for i in range(8)], list(range(196, -1, -28)))
            self.assertEqual([profiles[29+shift+i][2] for i in range(8)],
                             [15274, 13092, 10910, 8728, 6546, 4364, 2182, 0])
            self.assertEqual(profiles[route["released"]-1], (1, 0, 0))

    def test_ordinary_allocation_and_command_ledger(self):
        for t, route in self.routes.items():
            rows, effects = route["timeline"], route["effects"]
            self.assertEqual(Counter(e["kind"] for e in effects), {2: 38, 43: 69})
            self.assertEqual(sum(v["boundaries"] for v in rows.values()), 38)
            self.assertEqual(max(v["peak"] for v in rows.values()), 29)
            self.assertEqual(Counter(c for _, _, _, c in route["cues"]),
                             {0x21: 1, 0x93: 7, 0x94: 8, 0x95: 9, 0x96: 11})
            self.assertEqual([(u+t, pc, slot) for u, pc, slot, _ in route["cues"][1:]],
                             [(n, 0x84A4DA, check.A) for n in range(200, 473, 8)])

    def test_individual_lifetimes(self):
        for t, route in self.routes.items():
            effects = route["effects"]
            fragments = [e for e in effects if e["kind"] == 43]
            self.assertEqual([e["birth"] + t for e in fragments], list(range(200, 473, 4)))
            self.assertEqual(max(e["end"] + t for e in fragments), 569)
            ages = [e["end"]-e["birth"] for e in fragments]
            self.assertEqual((min(ages), max(ages)), (59, 101))
            self.assertTrue(all(e["birth"] < e["bounce"] < e["end"] for e in fragments))
            for e in effects:
                if e["kind"] == 2:
                    self.assertEqual((e["first"], e["last"], e["end"], e["submitted"], e["bounce"]),
                                     (e["birth"], e["birth"]+21, e["birth"]+22, 22, None))
        first = self.routes[198]["effects"][1]
        self.assertEqual((first["slot"], first["birth"], first["first"], first["bounce"], first["last"],
                          first["end"]), (0x1988, 2, 4, 50, 56, 87))

    def test_exit_does_not_clear_the_effect_pool(self):
        for t, route in self.routes.items():
            rows, end = route["timeline"], route["released"]
            self.assertEqual(end, 276+(t & 1))
            self.assertEqual(route["camera"], (2816, 5376, 768, 768))
            self.assertEqual(route["maps"], ((0x7E493E, 132), (0x7E495E, 138), (0x7E497E, 138)))
            self.assertEqual(rows[end-239]["timer"], 239)
            self.assertEqual(rows[end-1]["timer"], 1)
            self.assertEqual((rows[end]["active"], rows[end]["linked"], rows[end]["flags"]), (0, 0, (2, 0, 0)))
            self.assertIn(0x84B39D, rows[end]["calls"])
            self.assertIn(0x84B3EF, rows[end]["calls"])
            self.assertEqual([(e["kind"], e["x"], e["y"]) for e in route["effects"] if e["birth"] == end],
                             [(2, 3320, y) for y in (912, 928, 944)])

    def test_outputs_are_current(self):
        self.assertEqual(check.DEST.read_text(encoding="utf-8"), check.render(self.image, self.routes))
        self.assertEqual(check.LEDGER.read_text(encoding="utf-8"), check.ledger(self.routes))


if __name__ == "__main__":
    unittest.main()
