"""B429. Follow Sigma's window to actual BG3 character writes after a retry.

Use controlled scene seeds on each arrival, with the preceding stage globals,
real reserve-life selection, forced worker grants and simulated lethal contacts.
No path through the lower shaft, menu, PPU or sound device is implied.
"""
import os
import unittest
from unittest.mock import patch

import annotated_routines as asm
from test_x3_doppler_hatch import CAP_SLOT, hatch_entry, scene_visit
from test_x3_maoh_exit import MaohText
from test_x3_sigma_defeat import sigma_timeline
from test_x3_sigma_opening import sigma_opening


def messages(p, held):
    """Observe the script consumer, not just the boss's unconditional call."""
    observed = []

    class Witness(MaohText):
        def byte(self, addr):
            admission = self.pc == 0x008106 and addr & 0xFFFF == 0x09CE
            result = super().byte(addr)
            if admission:
                self.put(0x0A0E, held, 2)
            return result

        def run(self, *args, **kwargs):
            result = super().run(*args, **kwargs)
            if self.isolated == 0x30:
                observed.append((self.byte(0x1F46), self.admissions,
                                 self.trace.count(0x00E6A1), self.trace.count(0x00E72F),
                                 self.trace.count(0x00E792)))
            return result

    for t in range(193):
        scene_visit(p, t)
    links = tuple(CAP_SLOT + n * 0x40 for n in (1, 2, 3))
    with patch("test_x3_sigma_opening.MaohText", Witness):
        first = sigma_opening(p, body=CAP_SLOT, links=links)
        sigma_timeline(p, body=CAP_SLOT, links=links)
        second = sigma_opening(p, body=CAP_SLOT, links=links)
    return observed, first["request"] + second["request"]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class SigmaRetryMessages(unittest.TestCase):
    def test_retry_with_other_intro_bits_set_and_start_held_still_emits_every_glyph(self):
        image = asm.load_game("X3")
        p = hatch_entry(image)
        p.put(0x1FB4, 2)
        ordinary = [(0x32, 326, 192, 0, 4), (0x33, 187, 107, 0, 2)]
        fast = [(0x32, 160, 192, 26, 4), (0x33, 94, 107, 14, 2)]
        requests = [(32, 0x1818, 0x32, 128), (128, 0x1818, 0x33, 128)]
        self.assertEqual(messages(p, 0x80), (ordinary, requests))
        self.assertEqual(p.byte(0x1FB2), 1)  # Only the probe's audio gate.
        # Supply the other dialogue bits as a positive adversarial case.
        p.put(0x1FB2, 0x1D)
        for lives, held in ((2, 0x80), (1, 0x1000), (0, 0x80)):
            with self.subTest(reserves=lives, held=held):
                p.d = 0
                p.put(0x1F1C, 2)
                self.assertEqual(p.byte(0x1FB4), lives)
                # Supply the return from the asynchronous screen fade.
                p.run(0x009D02, stop=(0x009D40,), hooks={0x008641: lambda q: None})
                self.assertEqual((p.byte(0xD1), p.byte(0x1FB2), p.byte(0x1FB4)),
                                 (4 if lives else 10, 0x1D, max(0, lives - 1)))
                if not lives:
                    p.run(0x00A17C, stop=(0x00A188,), hooks={0x008641: lambda q: None})
                    self.assertEqual(p.byte(0x1FB2), 0x1D)
                    # Observe the common fresh initialization separately
                    # from the game-over selector and its display reset.
                    p.run(0x0099A1, stop=(0x0099D3,))
                    self.assertEqual((p.byte(0x1FB2), p.byte(0x1FB4)), (0, 2))
                    p.put(0x1FB2, 1)
                seed = hatch_entry(image)
                for addr in range(0x1FAE, 0x2000):
                    seed.put(addr, p.byte(addr))
                p = seed
                self.assertEqual(messages(p, held), (fast if held == 0x1000 else ordinary, requests))
