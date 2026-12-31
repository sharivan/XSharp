"""X2 USA $11 death after release and the two small-object families."""
import os
import unittest

from annotated_routines import load_game
from native_probe import Probe
from test_x2_airborne_buster_work import PlayerTrace
from test_x2_airborne_search import clocks


def body(image, phase, free, delta=0, linked=True, queue=0):
    base = 0x0D58
    p = Probe(image, db=6, d=base)
    p.trace = PlayerTrace(p)
    for offset, value in ((0, 1), (1, 4), (2, phase), (3, 2), (10, 0x11),
                          (14, 0x81), (17, 0x2B), (39, 128), (53, 7 if phase else 0)):
        p.put(base + offset, value)
    p.put(base + 5, 662, 2)
    p.put(base + 8, 866, 2)
    p.put(base + 12, 0xFA11 if linked else 0, 2)
    p.put(0x09DD, (662 - delta) & 65535, 2)
    p.put(0x09D3, queue)
    p.put(0x09D6, 0x6D26 if phase else 0xD340, 2)
    for i in range(40):
        p.put(0x1818 + 32*i, int(i not in free), 2)
    p.run(0x01BDE2, limit=3500)
    # The registered handler also includes JSL and RTS in the trampoline.
    return p, 62 + sum(clocks(p)) + 42


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
class BurstClock(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_flash_and_positioned_request(self):
        for delta, work, pan in ((-255, 3506, 129), (-254, 3466, 129), (-1, 3466, 255),
                                 (0, 3448, 0), (253, 3448, 126), (254, 3466, 127)):
            for queue in (0, 30):
                p, clocks_used = body(self.image, 0, [0], delta, queue=queue)
                self.assertEqual(work, clocks_used)
                self.assertEqual((35, pan, (queue + 2) % 32),
                                 (p.byte(0x9A2 + queue), p.byte(0x9A3 + queue), p.byte(0x9D3)))
                self.assertEqual((0x79B9, 0, 2, 7), (p.word(0x09D6), p.word(0x1522),
                                                      p.byte(0xD5A), p.byte(0xD8D)))
                self.assertEqual(0x0502, p.word(0x1822))
        for free, expected in (([1], 3622), ([39], 10234), ([], 9878)):
            p, cost = body(self.image, 0, free)
            self.assertEqual(expected, cost)
            self.assertEqual(1, p.trace.count(0x00DA97))
            self.assertEqual((2, 7), (p.byte(0xD5A), p.byte(0xD8D)))

    def test_each_fragment_attempt_restarts_at_the_first_header(self):
        for free, expected in ((range(6), 8886), (range(2, 8), 10974), ([1, 3, 5, 7, 9, 11], 12540),
                               ([0], 37966), ([39], 44752), ([1, 3, 5], 26856), ([], 44304)):
            for linked in (True, False):
                p, cost = body(self.image, 2, free, linked=linked)
                self.assertEqual(expected - (0 if linked else 148), cost)
                self.assertEqual(6, p.trace.count(0x00DA97))
                self.assertEqual((0, 0, 0x6D26), (p.word(0xD58), p.byte(0xD8D), p.word(0x09D6)))
                for i, slot in enumerate(free):
                    self.assertEqual(0x2B, p.byte(0x1822 + slot*32))
                    self.assertEqual(0x99 - i, p.byte(0x1823 + slot*32))

    def test_unlinked_fragment_checks_the_old_position_before_moving(self):
        slot = 0x1898
        for dx, dy, work in ((-65, 0, 966), (-64, -65, 1114), (-64, -64, 2804),
                             (-64, 287, 2804), (319, 287, 2804), (320, -65, 966),
                             (0, 288, 1114), (320, 0, 966)):
            with self.subTest(dx=dx, dy=dy):
                p = Probe(self.image, db=6, d=slot)
                p.trace = PlayerTrace(p)
                # Running $2B, even slot, no parent. Test wrap on the negative edges.
                for off, value in ((0, 0x101), (2, 0x1234), (5, dx & 65535), (8, dy & 65535),
                                   (10, 0x2B), (14, 0x8000), (16, 0x2B2E), (18, 0x202),
                                   (20, 0xAE40), (22, 0x960D), (26, 0x80), (28, 0xF960), (30, 0x30)):
                    p.put(slot + off, value, 2)
                p.run(0x01F068, limit=500)
                self.assertEqual(work, 62 + sum(clocks(p)) + 42)
                self.assertEqual(47, p.byte(slot + 16))
                live = work == 2804
                self.assertEqual((0x101, 0x1234, 0x8000) if live else (0, 0, 0),
                                 tuple(p.word(slot + off) for off in (0, 2, 14)))
                self.assertEqual((128, 208, 0xF930) if live else (0, 0, 0xF960),
                                 (p.byte(slot + 4), p.byte(slot + 7), p.word(slot + 28)))
