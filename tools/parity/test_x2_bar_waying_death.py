"""B288. Death countdown visits for each half of a Bar Waying, X2 USA."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
class BarWayingDeath(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def visits(self, extension=False, deployed=False, full=False):
        d = 0xD18
        p = Probe(self.image, d=d, db=6)
        for off, value in ((0, 1), (1, 8 if extension else 4), (10, 27),
                           (0x35, 60), (0x11, 0x80), (0x3A, 66), (0x3B, int(deployed))):
            p.put(d + off, value)
        p.put(d + 5, 4568, 2)
        p.put(d + 8, 592 if extension else 574, 2)
        p.put(0x9D6, 0xD37, 2)
        if full:
            for slot in range(0x1818, 0x1D18, 32):
                p.put(slot, 1)

        requests, sounds = [], []
        for t in range(1, 61):
            p.put(0x9CC, t)
            # Leave random draws and slot allocation live. Stub animation and audio only.
            p.run(0x049832 if extension else 0x0496FE,
                  hooks={0xD834: lambda c: None, 0x851E: lambda c: sounds.append((t, c.a & 255))},
                  limit=3000)
            self.assertEqual(p.byte(d), int(t < 60))
            if t < 60 and 0x08CB42 in p.trace:
                requests.append((t, p.word(0), p.word(2), p.word(0x9D6)))
        return requests, sounds, p.word(0x9D6)

    def test_bursts_consume_rolls_even_with_no_small_slots(self):
        body = [(4576, 590), (4568, 574), (4576, 574), (4576, 590),
                (4568, 590), (4576, 574), (4568, 574)]
        tip = [(4576, 623), (4568, 640), (4576, 639), (4576, 624),
               (4569, 655), (4576, 608), (4568, 640)]
        seeds = (30420, 34281, 46126, 64923, 59772, 40201, 34663)
        for extension, points in enumerate((body, tip)):
            expected = [(8 * i, *xy, seed) for i, (xy, seed) in enumerate(zip(points, seeds), 1)]
            for full in (False, True):
                with self.subTest(extension=extension, full=full):
                    requests, sounds, end = self.visits(extension, full=full)
                    self.assertEqual(requests, expected)
                    self.assertEqual(sounds, [(16, 35), (32, 35), (48, 35)])
                    self.assertEqual(end, 34663 if extension else 38653)

    def test_deployed_base_only_rolls_drop_at_expiry(self):
        self.assertEqual(self.visits(deployed=True), ([], [], 10078))
