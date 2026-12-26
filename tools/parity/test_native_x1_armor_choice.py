"""Replay bounded choice, motion and capture comparisons against the saved .NET observations."""
import json
import os
import unittest

import native_x1_armor_choice as armor


class RecordedDecisions(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = json.loads((armor.DEST / "comparison.json").read_text(encoding="utf-8"))

    def test_report_retains_the_measured_inputs_and_document(self):
        self.assertEqual(set(self.data["inputs"]), set(armor.FILES))
        signature = "internal bool Touches(Vector center, int halfWidth, int halfHeight"
        self.assertEqual(armor.source(signature+")"), armor.FIXTURE)
        self.assertIn("previouslyVisible: t > 694", armor.source(signature+", bool previouslyVisible)"))
        for other in ("", signature+", int other)", (signature+")")*2):
            with self.assertRaises(ValueError):
                armor.source(other)
        self.assertEqual(self.data["romSha1"], armor.asm.REVISIONS["X1"])
        armor.asm.verify(armor.documents(self.data), armor.DEST)

    def test_joint_boundary_matrix(self):
        observed = self.data["observed"]["choices"]
        self.assertEqual(len(observed), 192)
        self.assertEqual(len({tuple(row[:4]) for row in observed}), len(observed))
        self.assertEqual(armor._counts(self.data), dict(choices=21, jumps=[2, 2], captures=[0, 2, 0]))
        for row in self.data["choices"]:
            self.assertEqual(row["native"][:4], row["managed"][:4])
            self.assertEqual(row["native"][3:5], [1, 26])
            self.assertNotEqual(row["managed"][4], row["native"][4])

    def test_first_displacement_in_both_facings(self):
        for case, sign in zip(self.data["jumps"], (1, -1), strict=True):
            self.assertEqual([d["native"][0] for d in case["changes"]], [47, 48])
            for update, row in enumerate(case["changes"], 1):
                self.assertEqual(row["fields"], ["x", "vx"])
                self.assertEqual(row["native"][3]-row["managed"][3], sign * update * 8 * 256)

    def test_stun_order_shifts_only_one_launch(self):
        rows = self.data["captures"]
        self.assertEqual([(r["shift"], r["nativeHit"], r["managedHit"]) for r in rows],
                         [(0, 781, 781), (40, 761, 761), (38, 762, 762)])
        first, last = rows[1]["changes"]
        self.assertEqual(first["native"][:3], [792, 4, 0])
        self.assertEqual(first["managed"][:3], [792, 26, 0])
        self.assertEqual((last["native"][:3], last["managed"][:3]), ([793, 26, 0], [793, 26, 2]))
        self.assertEqual(last["fields"], ["step", "vx", "rng"])

    def test_rejects_unmatched_visit_keys_and_missing_rows(self):
        with self.assertRaisesRegex(ValueError, "Trace keys"):
            armor.differences([[1, 0]], [[2, 0]], 1, ["visit", "step"])
        with self.assertRaises(ValueError):
            armor.differences([[1, 0]], [], 1, ["visit", "step"])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Needs the pinned X1 image")
    def test_measured_matrix_regenerates_against_the_original_rom(self):
        image = armor.asm.load_game("X1")
        self.assertEqual(armor.recorded(image), self.data)


if __name__ == "__main__":
    unittest.main()
