"""B97. Hold geometry fixed, then run a real blast record through both damage gates."""
import os
import unittest

import native_x2_pararoid_competition as case


class Reference(unittest.TestCase):
    def test_report_and_quoted_addresses(self):
        doc = case.PAGE.read_text(encoding="utf-8")
        self.assertIn(case.ENGINE, doc)
        self.assertIn(case.asm.REVISIONS["X2"], doc)
        self.assertEqual(len(case.STEPS), len({site[0] for site in case.STEPS}))
        for site, m, ix, _ in case.STEPS:
            self.assertIn(f"| `{case.asm.label(site)}` | `{case.asm.offset(site):06X}` | {m}/{ix} |", doc)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "X2 USA required")
class PararoidCompetition(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = case.asm.load_game("X2")
        cls.rows, cls.single, cls.pairs, cls.boundaries = case.describe(cls.image)

    def test_all_single_contacts_and_one_pixel_boundaries(self):
        for col in case.COLUMNS:
            def owners(x, y):
                return [hit[0] for hit in self.single[(x, y), col][0]]

            two = [case.TOP, case.CENTER] if col in (4, 15) else [case.TOP]
            self.assertEqual(owners(-4, -16), two)
            self.assertEqual(owners(0, -16), [case.BODY] + (two if col in (4, 15) else []))
            self.assertEqual(owners(-4, -15), [case.CENTER])
            self.assertEqual(owners(-4, 13), [case.CENTER])
            self.assertEqual(owners(-4, 14), [case.LOW])
        hit = [self.single[(-4, -15), c] for c in case.COLUMNS]
        self.assertEqual([i for i, (_, _, _, hp) in enumerate(hit) if hp == 128],
                         [4, 15, 18, 19, 26, 31, 32, 34, 37])
        self.assertEqual([i for i, (_, _, _, hp) in enumerate(hit) if hp == 30], [7])

    def test_second_slot_after_guard_and_first_slot_at_center(self):
        self.assertEqual(sum(self.pairs.values()), 38 * 38)
        self.assertEqual(self.pairs[True, "lethal"], 2 * 38)
        self.assertEqual(self.pairs[False, "survive"], 36 * 28)
        self.assertEqual(self.pairs[False, "reflect"], 36)
        self.assertEqual(self.pairs[False, "lethal"], 36 * 9)
        self.assertEqual([e[3:] for e in self.boundaries],
                         [(3, 155, False), (10, 148, False), (128, 30, False), (30, 128, False),
                          (3, 155, True), (10, 148, True), (128, 30, True), (30, 128, False)])

    def test_blast_against_continuing_and_reset_receivers(self):
        self.assertEqual([r["age"] for r in self.rows if r["live"]], [0])
        self.assertEqual([r["age"] for r in self.rows if r["fresh"]], list(range(0, 120, 2)))
        self.assertEqual([h[3] for h in self.rows[0]["live"]], [128, 128, 48])
        self.assertEqual([r["gate"] for r in self.rows], [0, 1] * 60 + [10, 10])
        self.assertEqual([r["remaining"] for r in self.rows], list(range(120, -1, -1)) + [0])
        changed = list(self.rows)
        changed[1] = dict(changed[1], gate=0)
        with self.assertRaisesRegex(ValueError, "clock at 1"):
            case.verify_blast(changed)

    def test_regenerated_page(self):
        self.assertEqual(case.render(self.image), case.PAGE.read_text(encoding="utf-8"))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_B97_ASSEMBLIES"), "Pinned assembly directory required")
    def test_compiled_blast_controller_has_opposite_eligibility(self):
        directory = os.environ["XSHARP_TEST_B97_ASSEMBLIES"]
        self.assertEqual(case.compiled(directory, self.rows), list(range(120)))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_FIELD_SOURCE"), "Full Git history required")
    def test_host_source(self):
        case.check_host(self.image)
