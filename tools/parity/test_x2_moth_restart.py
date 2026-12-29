"""ENG-20261229-05. Crossing event 18 can replace the suspended slot-one continuation."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_placements import DIRECTORIES, decode_directory
from native_probe import M, X, Probe

SLOT = 0x1D18
HIGH, LOW = 0x01FD4F, 0x01FD64


def trigger(p, y):
    p.d, p.db, p.s = SLOT, 6, 0x13B
    p._status(p.p & ~M | X)
    p.put(0x09E0, y, 2)
    p.run(LOW if p.byte(SLOT+2) else HIGH, limit=300)


def schedule(p, stop):
    p.d, p.db, p.s, p.x = 0, 6, 0x2FF, 0x10
    p._status(p.p | M | X)
    p.run(0x810A, stop=stop, limit=300)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
class Retarget(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.marker = decode_directory(cls.image, DIRECTORIES["X2"])[1][2][8]

    def actor(self, side, selector, suspended=True):
        event = self.marker
        self.assertEqual((event.address, event.kind, event.selector, event.parameter, event.x, event.y),
                         (0x29D664, 2, 0x18, 0xC0, 816, 784))
        p = Probe(self.image, db=6)
        p.put(0x1FAD, 1)
        p.put(0x1F18, selector)
        p.put(0x09DD, 735, 2)
        p.put(SLOT, 1)
        p.put(SLOT+2, side)
        p.put(SLOT+5, event.x, 2)
        p.put(SLOT+8, event.y, 2)
        p.put(SLOT+10, event.selector)
        p.put(SLOT+11, event.parameter)
        p.put(SLOT+12, 0xFA2A, 2)
        p.put(0x46, 0x17F, 2)
        p.put(0x96, 0x2BF, 2)
        if suspended:
            p.put(0x40, 0x0102, 2)
            p.put(0x42, 0xAD38, 2)
            p.put(0x44, 0x174, 2)
        return p

    def test_equality_changes_only_the_negative_side(self):
        for side in (0, 2):
            for y in (783, 784, 785):
                with self.subTest(side=side, y=y):
                    p = self.actor(side, 12 if side else 0)
                    trigger(p, y)
                    changed = bool(side) != (y < 784)
                    self.assertEqual(p.word(SLOT+2), 2 if y < 784 else 0)
                    self.assertEqual(p.byte(0x1F18), 12 if y < 784 else 0)
                    self.assertEqual((p.m, p.ix, p.d, p.s), (8 if changed else 16, 8, SLOT, 0x13B))
                    writes = [(a, b) for a, b in p.writes if 0x40 <= (a & 65535) <= 0x41]
                    self.assertEqual(writes, [(0x060040, 16), (0x40, 1), (0x41, 1)] if changed else [])
                    self.assertEqual(p.word(0x40), 0x0101 if changed else 0x0102)
                    self.assertEqual(0x01FDC2 in p.trace, changed)
                    schedule(p, (0xAD38, 0x8153))
                    self.assertEqual((p.pc, p.s), (0xAD38, 0x17F) if changed else (0x8153, 0x174))
                    self.assertEqual((p.byte(0xA0), p.word(0x44)), (16, 0x174))
                    self.assertEqual(p.word(0x40), 0x0103 if changed else 3)
                    self.assertEqual(0x8145 in p.trace, changed)
                    self.assertEqual(0x8152 in p.trace, not changed)

    def test_match_of_the_resulting_selector_does_not_suppress_a_crossing(self):
        for side, y, selector in ((0, 783, 12), (2, 784, 0)):
            p = self.actor(side, selector)
            trigger(p, y)
            self.assertEqual((p.byte(0x1F18), p.word(0x40), p.word(0x42)), (selector, 0x101, 0xAD38))
            self.assertIn(0x01FDC5, p.trace)
            self.assertIn(0x0081A8, p.trace)

    def test_new_start_replaces_a_real_yield_after_the_decoder_finished(self):
        p = self.actor(0, 0, suspended=False)
        trigger(p, 783)
        self.first_yield(p, 12)
        # Complete the first request without interrupting the decoder. The
        # producer's pending stack remains in WRAM until its next dispatch.
        p.run(0x817E, stop=(0x8100,), limit=12000)
        self.assertEqual((p.pc, p.s, p.word(0x40), p.word(0x90), p.byte(0xF5)),
                         (0x8100, 0x2FF, 0x0102, 0x0100, 0))
        self.assertIn(0x00B25E, p.trace)
        self.assertEqual(p.trace.count(0x00B28B), 29)
        self.assertNotIn(0x819D, p.trace)
        trigger(p, 784)
        self.assertEqual((p.word(0x40), p.word(0x44)), (0x101, 0x174))
        self.first_yield(p, 0)

    def first_yield(self, p, selector):
        schedule(p, (0x817E,))
        self.assertEqual((p.pc, p.s, p.byte(0x1F18)), (0x817E, 0x174, selector))
        self.assertEqual((p.word(0x40), p.word(0x44), p.word(0x90), p.word(0x92), p.byte(0xF5)),
                         (0x0102, 0x174, 0x0101, 0xB25E, 1))
        self.assertEqual((p.word(0x17A), p.word(0x17D)), (0xADD0, 0xAD74))
        self.assertNotIn(0x8156, p.trace)
        self.assertEqual([pc for pc in p.trace if pc in (0x8145, 0xAD38, 0xB23F, 0xAD72, 0xADCE)],
                         [0x8145, 0xAD38, 0xB23F, 0xAD72, 0xADCE])


if __name__ == "__main__":
    unittest.main()
