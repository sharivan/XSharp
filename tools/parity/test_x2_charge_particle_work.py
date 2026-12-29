"""X2 USA. Charge particle in the $0B48 pass, including the $FA05 bridge."""
import os
import unittest

from annotated_routines import load_game
from native_probe import M, X
from test_x2_airborne_buster_work import PLAYER, PlayerTrace, cost, player
from test_x2_arm_flight_work import EFFECT


def step(p):
    p.d = 0
    p.p |= M | X
    p.trace.clear()
    for i in range(6):
        p.put(0xE8 + i, 0)
    p.run(0xCEAB, stop={0xCECA}, limit=10000)
    assert p.pc == 0xCECA
    active = None
    for (item, direct, carry), pc, following in zip(p.trace.operations, p.trace, p.trace[1:] + [0]):
        if pc == 0xFA05:
            active = 0
        if active is not None:
            active += cost(item, direct, carry, following)
        if pc == 0xFA09:
            return active
    raise AssertionError("the particle was not called")


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "requires the X2 USA image")
class ChargeParticle(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def start(self, arms=True):
        p = player(self.image)
        p.put(EFFECT, 255)
        p.put(EFFECT + 10, 1)
        p.put(EFFECT + 4, 217)
        p.put(EFFECT + 7, 63)
        p.put(PLAYER + 0x27, 16)
        p.put(PLAYER + 0x58, 4)
        p.put(PLAYER + 0xA5, 0x8D)
        p.put(PLAYER + 5, 128, 2)
        p.put(PLAYER + 8, 127, 2)
        p.put(0x1E5D, 0, 2)
        p.put(0x1E60, 0, 2)
        p.put(0x1FD0, 2 if arms else 0)
        p.trace = PlayerTrace(p)
        return p

    def test_exact_promotions_and_script_loop(self):
        for arms in (True, False):
            p = self.start(arms)
            for tick, counter in enumerate(range(20, 201)):
                p.put(PLAYER + 0x57, counter)
                p.put(PLAYER + 0x11, 0xCF if tick % 2 else 0xA1)
                clocks = 2570 if arms else 2490
                if counter == 80:
                    clocks = 2516
                elif arms and counter == 140:
                    clocks = 2676
                frame = (tick + 1) % 22
                self.assertEqual(clocks + 1476 * (tick == 0) + 108 * (frame == 0), step(p))
                flags = 6 if arms and counter >= 140 else 4 if counter >= 80 else 0
                self.assertEqual((0x1FF, 217, 128, 63, 127),
                                 (p.word(EFFECT), p.byte(EFFECT + 4), p.word(EFFECT + 5),
                                  p.byte(EFFECT + 7), p.word(EFFECT + 8)))
                self.assertEqual((flags, flags | (0x40 if tick % 2 else 0x20), 2, 1),
                                 tuple(p.byte(EFFECT + i) for i in range(0x10, 0x14)))
                self.assertEqual(0xD3A5 + 3 * frame, p.word(EFFECT + 20))
                self.assertEqual(0x71 if flags == 6 else 0x70 if flags else 0x6F, p.byte(EFFECT + 22))
                self.assertEqual(128 | frame, p.byte(EFFECT + 23))
                self.assertEqual(128 if frame == 21 else 0, p.byte(EFFECT + 15))

    def test_retirement_clears_one_owner_bit(self):
        for warm in (False, True):
            for hp, phase, expected in ((0, 4, 522), (128, 10, 522), (16, 3, 580), (16, 0, 580)):
                p = self.start()
                if warm:
                    step(p)
                p.put(PLAYER + 0x27, hp)
                p.put(PLAYER + 0x58, phase)
                self.assertEqual(expected + (0 if warm else 1476), step(p))
                self.assertEqual((0, 0x8C, 0), (p.word(EFFECT), p.byte(PLAYER + 0xA5), p.byte(0xEA)))

    def test_camera_rejection_keeps_the_owner(self):
        for axis, lo, hi, withheld in ((5, -32, 287, 2022), (8, -16, 239, 2186)):
            for pos in (lo - 1, lo, hi, hi + 1):
                p = self.start()
                step(p)
                p.put(PLAYER + axis, pos & 65535, 2)
                shown = lo <= pos <= hi
                self.assertEqual(2570 if shown else withheld, step(p))
                self.assertEqual((0x1FF, 0x8D, int(shown)),
                                 (p.word(EFFECT), p.byte(PLAYER + 0xA5), p.byte(0xEA)))
