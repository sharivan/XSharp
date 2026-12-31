"""Controlled X2 USA sprite priority measurements for the Rabbit in B68."""
from dataclasses import replace
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_rabbit_cockpit as cockpit


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class RabbitCockpit(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = cockpit.asm.load_game("X2")
        cls.rows = cockpit.study(cls.image)

    def test_complete_report_and_both_directions(self):
        self.assertEqual(len(self.rows), 140)
        self.assertEqual(cockpit.render(self.image, self.rows), cockpit.DEST.read_text(encoding="utf-8"))
        for right in (False, True):
            seq = [self.rows[15, right, t] for t in cockpit.SAMPLES]
            self.assertEqual([a.image for a in seq], [26, 25, 24, 0, 0, 0, 1, 2, 3, 4, 5, 6, 7, 8])
            self.assertEqual([a.head[0] for a in seq[:4]], [-9, -6, -3, 0] if right else [9, 6, 3, 0])
            self.assertEqual([a.head[1] for a in seq], [-28, -34, -38, -37, -37, -37,
                                                        -40, -39, -38, -39, -40, -39, -38, -39])
            self.assertEqual([a.visible for a in seq[6:]], [256, 244, 232, 244]*2)
            self.assertEqual([a.overlap for a in seq[6:]], [118, 114, 112, 114]*2)
            self.assertEqual([a.origin for a in seq[4:7]],
                             [(97, 124), (97, 124), (98, 124)] if right else
                             [(160, 124), (160, 124), (158, 124)])
            for t, item in zip(cockpit.SAMPLES, seq, strict=True):
                base = self.rows[0, right, t]
                self.assertEqual(item.head, (base.head[0], base.head[1]-1))
                self.assertEqual(item.owners[1], 0)

    def test_idle_pilot_ownership_and_physical_slots(self):
        for mask, pilot, hull_mask, dark, dark_mask in (
            (0, 241, 125, 0, 0), (1, 248, 132, 5, 4), (2, 241, 125, 9, 1),
            (3, 248, 132, 14, 5), (15, 256, 138, 18, 6),
        ):
            for right in (False, True):
                item = self.rows[mask, right, 62]
                self.assertEqual((item.visible, item.masked, item.brown, item.masked_brown),
                                 (pilot, hull_mask, dark, dark_mask))
                self.assertEqual(item.different, pilot-hull_mask)
        full = self.rows[15, True, 62]
        self.assertEqual(full.example, (-28, -5, 21, 56, 0x9F, 0xD1))
        self.assertEqual(full.owners, (46, 0, 52, 158))
        self.assertEqual(self.rows[0, True, 62].example, (-28, -5, 16, 51, 0x9F, 0xD1))

    def test_misordered_slots_or_missing_facing_fail_validation(self):
        key = (15, True, 62)
        bad = self.rows.copy()
        row = bad.pop(key)
        with self.assertRaisesRegex(ValueError, "Incomplete"):
            cockpit.verify(bad)
        y, x, first, second, color, back = row.example
        bad[key] = replace(row, example=(y, x, second, first, color, back))
        with self.assertRaisesRegex(ValueError, "Ownership"):
            cockpit.verify(bad)


if __name__ == "__main__":
    unittest.main()
