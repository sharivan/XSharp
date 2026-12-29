"""X3 USA. Compare the active idle step with the pending request on an ordinary pickup."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x3_bank01_pickups import foreground, ITEM
from test_x3_player_actions import D, available, player


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class OrdinaryStance(unittest.TestCase):
    def test_ordinary_health_returns_to_a_fresh_idle_script(self):
        image = load_game("X3")
        p = player(image, x=6290, y=1711, stage=6, base=foreground(image, 6, 6))
        for address in (0x1E5D, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
            p.put(address, 6144, 2)
        for address in (0x1E60, 0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
            p.put(address, 1536, 2)
        for address, value in ((0x1F18, 6), (D + 43, 4), (D + 0x67, 3), (D + 39, 4)):
            p.put(address, value)

        # Use the native room grid with only the player and a small health
        # pickup, normal scheduler and no asynchronous display consumption.
        for t in range(-9, 21):
            if t == -3:
                self.assertFalse(p.byte(ITEM))
                p.put(ITEM, 1)
                p.put(ITEM + 10, 0x8102, 2)
                for off in (5, 8):
                    p.put(ITEM + off, p.word(D + off), 2)
            available(p)
            p.put(0x09CB, t + 9)
            p.put(0x09CC, t + 9)
            p.run(0x00D957, limit=21000)
            self.assertEqual(4 + int(t >= 4) + int(t >= 8), p.byte(D + 39) & 127)
            self.assertEqual(0x25 if t < 5 else 0, p.byte(D + 0x73))
            cell = p.word(D + 20), p.byte(D + 23) & 127, p.byte(D + 19)
            if 0 <= t <= 9:
                self.assertEqual((0xCF56, 30, 2), cell)
            if t >= 10:
                self.assertEqual((0xCEBD, 0, 80 - (t - 10)), cell)
            self.assertEqual(0x98 if t == 0 else 0x80 if t == 9 else 0, p.byte(D + 0xA3))


if __name__ == "__main__":
    unittest.main()
