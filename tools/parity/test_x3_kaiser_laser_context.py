"""Kaiser backdrop and effect selection. Private BSNES data and local X3 USA only."""
import os
from pathlib import Path
import unittest

import linux_x3_kaiser_live as live
from test_trilogy_effect_levels import effect_banks, load_game, upload, word


class KaiserLaserContext(unittest.TestCase):
    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Set XSHARP_TEST_ROM_X3")
    def test_the_stage_overlay_survives_both_battle_presets(self):
        # Check only the two big-endian SPC effect pointers. No song or
        # effect streams are read for playback, exported or synthesized.
        image = load_game("X3")
        stage, cap, kaiser = (effect_banks(image, command) for command in (0x1B, 0x2D, 0x2E))
        self.assertEqual(stage[-1], 0x61)

        def entries(banks):
            ram, directory = upload(image, banks)
            return tuple(word(ram, directory + 2 + 2 * cmd, "big") for cmd in (0x73, 0x72))

        self.assertEqual(entries(()), (0, 0))
        self.assertEqual(entries(cap + kaiser), (0, 0))
        for banks in ((0x61,), stage, stage + cap, stage + cap + kaiser):
            self.assertEqual(entries(banks), (0x35A2, 0x3568))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_KAISER_LIVE"), "Requires the paired B195 captures")
    def test_cgram_zero_is_already_set_before_the_first_window_attack(self):
        base = Path(os.environ["XSHARP_TEST_KAISER_LIVE"])
        histories = []
        for mode in live.MODES:
            raw, _, _, _ = live.receipt(base/mode, mode)
            histories.append([word(live.state(raw, i)[2], 0) for i in range(5710, 6549)])
        self.assertEqual(histories[0], histories[1])
        self.assertEqual(histories[0], [0] * (5967 - 5710) + [0x7210] * (6549 - 5967))


if __name__ == "__main__":
    unittest.main()
