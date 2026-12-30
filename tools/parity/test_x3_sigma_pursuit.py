"""X3 USA. Drive the $60 pursuit subroutine after the type 2 event request.

The camera, player, protection and clock are inputs. This fixture never
substitutes an answer for the pair test, the wait request or the cue queue.
No display, damage source or subsequent player visit is simulated here.
"""
import hashlib
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe

D = 0x0D18


def pursuit(image, phase=2, x=128, y=72, scale=112, camera=0x780, previous=(1920, 1992)):
    p = Probe(image, d=D, db=6)
    for a, v in ((D, 1), (D+1, 2), (D+2, 2), (D+3, phase), (D+10, 0x60),
                 (D+60, 1), (0x880, scale), (0x09FF, 16)):
        p.put(a, v)
    for a, v in ((0x884, x), (0x886, y), (0x1E5D, 1792), (0x1E60, camera),
                 (0x09F8, 0xB404), (D+32, 0xEDAF), (D+5, previous[0]), (D+8, previous[1])):
        p.put(a, v, 2)
    return p


def visit(p, clock, player, blocked=0):
    p.put(0x09CC, clock & 255)
    p.put(0x09DD, player[0], 2)
    p.put(0x09E0, player[1], 2)
    p.put(0x0A62, blocked)
    p.put(0x09D3, 0)
    p.run(0x05A0DC, limit=600)
    return (p.byte(D+1), p.byte(D+3), p.byte(0x884), p.byte(0x886), p.byte(0x880),
            p.byte(D+60), p.byte(0x09D3) >> 1)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class VirusPursuit(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_contact_uses_the_previous_world_center_and_the_active_player_box(self):
        self.assertEqual(list(asm.read(self.image, 0x06EDAF, 4)), [0, 0, 24, 24])
        for box, top, bottom in ((0xB404, -37, 39), (0xB418, -37, 27), (0xB40E, -45, 39)):
            for dx, dy in ((-30, 0), (-31, 0), (30, 0), (31, 0), (0, top), (0, top-1),
                           (0, bottom), (0, bottom+1), (30, bottom), (0, 0)):
                with self.subTest(box=box, dx=dx, dy=dy):
                    p = pursuit(self.image, previous=(1840, 2000))
                    p.put(0x09F8, box, 2)
                    hit = abs(dx) <= 30 and top <= dy <= bottom
                    result = visit(p, 16, (1840+dx, 2000+dy))
                    self.assertEqual(result[1], 4 if hit else 2)
                    self.assertEqual(result[-1], int(hit))
                    self.assertEqual(p.byte(0x09FF), 16)
                    self.assertIn(0x04CC5C, p.trace)
                    self.assertEqual(0x04D1CA in p.trace, hit)
                    self.assertEqual((p.word(D+5), p.word(D+8)), (1792 + result[2], 1920 + result[3]))
                    if hit:
                        self.assertEqual(result[2:5], (128, 72, 111))
                        self.assertEqual((p.byte(0x0A7B), p.byte(0x0A46), p.byte(0x09A2)), (0x9E, 128, 13))

    def test_protection_skips_motion_but_not_the_scale_tick(self):
        for block in (1, 2, 128):
            p = pursuit(self.image)
            self.assertEqual(visit(p, 16, (1920, 1992), block), (2, 2, 128, 72, 111, 1, 0))
            self.assertNotIn(0x04CC5C, p.trace)
        for hp, state, after in ((0, 0, 0), (16, 16, 48)):
            p = pursuit(self.image)
            p.put(0x09FF, hp)
            p.put(0x0A7D, state)
            self.assertEqual(visit(p, 15, (1920, 1992)), (2, 4, 128, 72, 112, 1, 1))
            self.assertEqual((p.byte(0x0A7B), p.byte(0x0A7D)), (0, after))

    def test_byte_targets_rebound_and_the_early_return_while_retreating(self):
        for phase, x, y, expected in (
                (2, 0, 127, (2, 255, 128, 111)), (2, 128, 128, (2, 127, 128, 111)),
                (4, 128, 34, (4, 128, 32, 111)), (4, 128, 33, (2, 128, 31, 111)),
                (6, 17, 33, (6, 16, 32, 112)), (6, 16, 32, (6, 16, 32, 111)),
                (6, 15, 31, (6, 16, 32, 111))):
            p = pursuit(self.image, phase, x, y)
            self.assertEqual(visit(p, 16, (1792, 1968))[1:5], expected)

    def test_negative_scale_exits_both_slow_paths_without_waiting_for_the_clock(self):
        for phase in (2, 4):
            p = pursuit(self.image, phase=phase, scale=128)
            row = visit(p, 1, (1792, 1968))
            self.assertEqual((row[1], row[4]), (6, 0))
            p = pursuit(self.image, phase=phase, scale=0)
            row = visit(p, 16, (1792, 1968))
            self.assertEqual((row[1], row[4]), (phase, 0))

    def test_synthetic_ascent_contains_protection_contact_and_retreat(self):
        p = pursuit(self.image, phase=0, camera=2048)
        data = bytearray()
        for i in range(513):
            p.put(0x1E60, 2048-i, 2)
            row = visit(p, i, (1920, 2100-i), int(2 <= i < 8))
            self.assertEqual(row[0], 4 if i == 512 else 2)
            data.extend(row)
        self.assertEqual(hashlib.sha256(data).hexdigest(), "a8ceeae72e5fd5f0f594fde71b3aa088ea56daf860b54c810a292e46dc9eac44")


if __name__ == "__main__":
    unittest.main()
