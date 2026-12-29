"""Small effects use OBJ 2 in both games. X3 can override the burst's priority."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


SLOT = 0x1818
BODY = 0x0D18


class DefeatEffectPriorityTests(unittest.TestCase):
    def check_effect(self, game, entry, initialized, continuation, force_front):
        image = load_game(game)
        for flags in (0, 1, 2, 0x20, 0xFE, 0xFF):
            for priority in (0x20, 0x30):
                with self.subTest(game=game, entry=entry, flags=flags, priority=priority):
                    p = Probe(image, db=6, d=SLOT)
                    p.put(SLOT, 1)
                    p.put(0x1F5D, flags)
                    p.put(0x09E9, priority | 0xCF)
                    p.run(entry, stop=(initialized,))
                    expected = 0x34 if force_front and flags & 1 else priority | 4
                    self.assertEqual((1, expected), (p.byte(SLOT + 1), p.byte(SLOT + 17)))
                    self.assertEqual(2, p.byte(SLOT + 17) >> 1 & 7)

                    # Once action 1 owns the record, neither input is sampled again.
                    p.put(0x1F5D, flags ^ 1)
                    p.put(0x09E9, priority ^ 0x10)
                    p.run(entry, stop=(continuation,))
                    self.assertEqual(expected, p.byte(SLOT + 17))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
    def test_x2_burst_and_smoke_always_sample_the_player(self):
        self.check_effect("X2", 0x01E68F, 0x01E69E, 0x01E6AA, False)
        self.check_effect("X2", 0x01EA2F, 0x01EA40, 0x01EA79, False)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
    def test_x3_only_the_burst_honors_the_transition(self):
        self.check_effect("X3", 0x01F31C, 0x01F336, 0x01F342, True)
        self.check_effect("X3", 0x01F4DE, 0x01F4EF, 0x01F528, False)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
    def test_x3_transition_preserves_unrelated_flags_and_clears_on_expiration(self):
        image = load_game("X3")
        for start, end in ((0x059DE9, 0x059DEE), (0x03B59F, 0x03B5A4)):
            p = Probe(image, db=6, d=BODY)
            p.put(0x1F5D, 0xA2)
            p.run(start, stop=(end,))
            self.assertEqual(0xA3, p.byte(0x1F5D))
        p = Probe(image, db=6, d=BODY)
        p.put(0x1F5D, 0xA3)
        p.put(BODY + 57, 2)
        for flags in (0xA3, 0xA2):
            p.run(0x059E10, stop=(0x059E0F, 0x059E19))
            self.assertEqual(flags, p.byte(0x1F5D))
