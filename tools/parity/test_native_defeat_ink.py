"""B52. Which opaque points can actually distinguish the ordinary and defeat rows?"""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
import native_defeat_ink as effects


BURST = {5: (208, 208), 6: (812, 244), 7: (454, 258), 8: (620, 336),
         9: (622, 318), 10: (606, 178), 11: (312, 0), 13: (144, 0)}
SMOKE = {3: 49, 4: 83, 5: 119, 6: 116, 7: 74, 31: 6}


class EffectInk(unittest.TestCase):
    def check_indices(self, game):
        image = load_game(game)
        changes = effects.changed_indices(image, game)
        self.assertEqual(changes, {2, 3, 4, 5, 6} | ({12} if game == "X3" else set()))
        self.assertEqual(effects.pose_ids(image, game, 8), (5, 6, 5, 7, 8, 9, 10, 11, 13))
        self.assertEqual(effects.pose_ids(image, game, 23), tuple(SMOKE))
        for pose, counts in BURST.items():
            pixels = effects.ink_profile(image, game, 8, pose)
            self.assertNotIn(12, pixels)
            self.assertEqual((pixels.total(), sum(pixels[i] for i in changes)), counts, (game, pose))
        for pose, total in SMOKE.items():
            pixels = effects.ink_profile(image, game, 23, pose)
            self.assertEqual(pixels.total(), total)
            self.assertLessEqual(set(pixels), {1, 13, 14})
        with self.assertRaises(ValueError):
            effects.ink_profile(image, game, 8, 12)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2")
    def test_x2_colors(self):
        self.check_indices("X2")

    @unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Set XSHARP_TEST_ROM_X3")
    def test_x3_colors(self):
        self.check_indices("X3")

    @unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2") and os.getenv("XSHARP_TEST_X2_REFILL"),
                         "Set XSHARP_TEST_ROM_X2 and XSHARP_TEST_X2_REFILL")
    def test_moth_miniboss_uses_the_common_page_but_not_the_defeat_row(self):
        from linux_x2_moth_refill import collect, first, END, room
        game = "X2"
        image = load_game(game)
        memory = effects.common_page(image, game)
        base = Path(os.environ["XSHARP_TEST_X2_REFILL"])/"b99walk"
        _, domains, _, _ = collect(base, False)
        ordinary, defeat = (read(image, a+2, 30) for a in effects.ROWS[game])
        self.assertNotEqual(ordinary, defeat)
        keys = set()
        for n in range(first(False), END+1):
            fields = domains[n+room.START]
            _, cgram, vram = room.decode(base/"normal", n, fields)
            self.assertEqual(cgram[0x142:0x160], ordinary, n)
            self.assertEqual(vram[0xD000:0xE000], memory[0xD000:0xE000], n)
            keys.add(fields[2])
        self.assertEqual(len(keys), 38)


if __name__ == "__main__":
    unittest.main()
