"""B433. The X3 room rectangle and the moving lower screen share one visit."""
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_probe import Probe
from linux_x3_kaiser_rise import FIRST
from test_x3_camera_rectangles import SLOTS, visit
from test_x3_camera_follow import EFFECTIVE, REQUEST, words


class ObservedCamera(Probe):
    def _write(self, addr, value, bits):
        register = addr & 0xFFFF
        if register in EFFECTIVE[2:] + REQUEST[2:]:
            self.observed.append((self.pc, register, value, bits))
        elif register in EFFECTIVE[:2] + REQUEST[:2]:
            self.horizontal.append((self.pc, register, value, bits))
        super()._write(addr, value, bits)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3") and os.getenv("XSHARP_TEST_KAISER_RISE"),
                     "Requires X3 USA and the private Kaiser ascent recording")
class KaiserCameraOrder(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.ram = (Path(os.environ["XSHARP_TEST_KAISER_RISE"]) / "normal" / "rise.bin").read_bytes()

    def sample(self, n):
        start = (n - FIRST) * 8192
        ram = self.ram[start:start + 8192]
        self.assertEqual(len(ram), 8192)
        return ram

    def run_events(self, n, enabled=None, player=None, requested_right=None):
        ram = self.sample(n)
        p = ObservedCamera(self.image, db=6)
        p.observed, p.horizontal = [], []
        p._ram.update((0x7E0000 + i, value) for i, value in enumerate(ram))
        self.assertEqual((0, 6, 0x20), (p.byte(0x1D42), p.byte(0x1D43), p.byte(0x1D52)))
        if enabled is not None:
            for slot in SLOTS:
                if slot not in enabled:
                    p.put(slot, 0)
        if player:
            p.put(0x09DD, player[0], 2)
            p.put(0x09E0, player[1], 2)
        if requested_right is not None:
            p.put(REQUEST[1], requested_right, 2)
        visit(p)
        return p

    def test_rectangle_replaces_only_the_requested_edges(self):
        p = self.run_events(8467, {0x1D38})
        self.assertEqual((2559, 2559), words(p, EFFECTIVE)[2:])
        self.assertEqual((2560, 2560), words(p, REQUEST)[2:])
        self.assertEqual([(0x03DDEC, 0x1E7E, 2560, 16), (0x03DDEC, 0x1E78, 2560, 16)], p.observed)

    def test_event_20_leaves_the_pending_corridor_width_to_follow(self):
        # Isolate the ascent with the two widths seen at the upper opening.
        p = self.run_events(8467, {0x1D48}, requested_right=2560)
        self.assertEqual((1792, 1792, 2558, 2558), words(p, EFFECTIVE))
        self.assertEqual((1792, 2560, 2558, 2558), words(p, REQUEST))
        self.assertEqual([], p.horizontal)

    def test_event_20_decrements_the_effective_edges_after_the_room(self):
        def read_limits(n):
            ram = self.sample(n)
            addresses = (0x1E60,) + EFFECTIVE[2:] + REQUEST[2:]
            return tuple(int.from_bytes(ram[a:a + 2], "little") for a in addresses)

        # Two input samples repeat the five words before the next event
        # visit. Preserve the repeats when comparing the native capture.
        for n, following, top in ((8466, 8467, 2560), (8467, 8468, 2559),
                                  (8468, 8470, 2558), (8530, 8532, 2502)):
            wanted = top - 1
            for held in range(n + 1, following):
                self.assertEqual(read_limits(n), read_limits(held))
            self.assertEqual((top, wanted, wanted, wanted, wanted), read_limits(following))
            for player in (None, (1977, 2728)):
                with self.subTest(n=n, player=player):
                    p = self.run_events(n, player=player)
                    self.assertEqual((wanted, wanted), words(p, EFFECTIVE)[2:])
                    self.assertEqual((wanted, wanted), words(p, REQUEST)[2:])
                    self.assertEqual([
                        (0x03DDEC, 0x1E7E, 2560, 16), (0x03DDEC, 0x1E78, 2560, 16),
                        (0x39C15B, 0x1E6A, wanted, 16), (0x39C161, 0x1E78, wanted, 16),
                        (0x39C164, 0x1E6C, wanted, 16), (0x39C16A, 0x1E7E, wanted, 16),
                    ], p.observed)


if __name__ == "__main__":
    unittest.main()
