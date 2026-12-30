"""Ostrich's two impact requests address the same SPC effect voice."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x2_bank08_ostrich_hop import _dispatch, _impact, load_game


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the supplied X2 USA revision")
class OstrichImpact(unittest.TestCase):
    def test_weapon_then_body_contend_for_voice_six(self):
        image = load_game("X2")
        p = _impact(image, 0x4567)
        for t in range(45):
            _dispatch(p, t)
        self.assertEqual([0x08db0b, 0x00851e, 0x08e9ef, 0x00851e],
                         [pc for pc in p.trace if pc in (0x08db0b, 0x08e9ef, 0x00851e)])
        self.assertEqual([0x20, 0x21], [p.byte(0x09a2 + i) for i in range(0, p.byte(0x09d3), 2)])

        # Bank 1 in the $09:8000 directory. Each effect has a priority and
        # eight big-endian pointers. A track starting with $17 exits immediately.
        offset = 0x48000 + (int.from_bytes(image[0x48003:0x48005], "little") & 0x7fff)
        size = int.from_bytes(image[offset:offset+2], "little")
        base = int.from_bytes(image[offset+2:offset+4], "little")
        self.assertEqual((0x1870, 0x1b8e), (base, size))
        bank = image[offset+4:offset+4+size]

        def address(i):
            pointer = int.from_bytes(bank[i:i+2], "big") - base
            self.assertIn(pointer, range(size))
            return pointer

        for command, priority in ((0x20, 0x24), (0x21, 0x28)):
            header = address(2 + command * 2)
            self.assertEqual(priority, bank[header])
            self.assertEqual([6], [v for v in range(8) if bank[address(header+1+2*v)] != 0x17])


if __name__ == "__main__":
    unittest.main()
