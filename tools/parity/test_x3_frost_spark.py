"""Cadence, branch controls and earlier allocation for the $0B/$00 recoil spark."""
import os
from pathlib import Path
import unittest

import native_x3_frost_spark as study


class Stored(unittest.TestCase):
    def test_page(self):
        study.fp.asm.verify({study.DEST.name+".md": study.render()}, study.DEST.parent)
        self.assertEqual(len(study.GATES)+4*len(study.BIRTHS), 11)

    def test_terminal_age_keeps_the_countdown(self):
        self.assertEqual([study.clock(i)[1] for i in range(18)], [4, 3, 2, 1]*4+[4, 4])
        self.assertEqual(study.clock(16), (0xDA21, 4, 128, 4))
        self.assertEqual(study.clock(17), (0xDA21, 4, 0, 4))
        for age in (-1, 18):
            with self.assertRaises(ValueError):
                study.clock(age)

    def test_missing_spark_changes_second_claim(self):
        for active, expected in ((False, study.ALTERNATE), (True, study.ORIGINAL)):
            r = bytearray(8192)
            for m in study.SLOTS:
                r[m] = int(m not in set(study.ORIGINAL) | {0x18F8})
            r[0x18F8] = 0x81 if active else 0
            r[0x1902] = 11
            self.assertEqual(study.effects(r, 11, 0), (0x18F8,) if active else ())
            self.assertEqual(tuple(m for m in study.SLOTS if not study.word(r, m))[:4], expected)
            self.assertEqual(study.effects(r, 11, 1), ())

    def test_do_not_admit_a_partial_recoil_cohort(self):
        with self.assertRaises(ValueError):
            study.cohort([(3187, [(0x048054, 0), (0x048613, 100), (0x048059, 900)])])


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Private X3 USA revision")
class Original(unittest.TestCase):
    def test_rom_clock_and_selector(self):
        study.verify_rom(study.fp.asm.load_game("X3"))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_CAPTURES"), "Private P02 recording")
    def test_both_occurrences_and_controlled_branches(self):
        image = study.fp.asm.load_game("X3")
        scene = study.load_scene(Path(os.environ["XSHARP_TEST_X3_CAPTURES"]), study.FROST)
        for event in study.BIRTHS:
            with self.subTest(event=event):
                study.check_window(image, scene, event)
        study.trials(image, scene)


if __name__ == "__main__":
    unittest.main()
