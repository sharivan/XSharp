"""$04:AB61. Playable Zero stores an identity marker, independently of inventory."""

import os
import unittest

from annotated_routines import load_game
from native_probe import Probe
from test_x3_saber_motion import PLAYER


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the private X3 USA image")
class ZeroCharge(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def test_stored_charge_uses_the_active_character(self):
        for zero, arms, saber in ((True, False, False), (True, True, True), (False, False, False),
                                  (False, True, False), (False, True, True)):
            with self.subTest(zero=zero, arms=arms, saber=saber):
                self.charge(zero, arms, saber)

    def charge(self, zero, arms, saber):
        p = Probe(self.image, d=PLAYER, db=6)
        for address, value in ((PLAYER, 1), (PLAYER + 1, 2), (PLAYER + 0x27, 28),
                               (PLAYER + 0xB6, 2 if zero else 0),
                               (0x1FD1, 2 if arms else 0), (0x1FB2, 128 if saber else 0)):
            p.put(address, value)

        def cycle(held):
            p.d = PLAYER
            p.put(PLAYER + 0x37, 64 if held else 0)
            p.run(0x04AB61, limit=2000)
            return tuple(p.byte(PLAYER + x) for x in (0x57, 0x58, 0x8E, 0x8F, 0xB7))

        for tick in range(204):
            stock = (1 if tick < 200 else 2) if tick >= 140 and (zero or arms) else 0
            phase = 2 if tick < 20 else 4 if tick < 80 else 6 + 2 * stock
            marker = 2 if zero else 128 if saber else 0
            expected = marker if stock == 2 else 0
            counter = min(tick, 201) if stock == 2 else tick
            self.assertEqual(cycle(True), (counter, phase, stock, stock, expected), tick)
            if tick == 200 and stock == 2:
                self.assertEqual(0x04AD1B in p.trace, expected != 0)
                self.assertEqual(p.byte(PLAYER + 0x82), 8 if expected else 4)
        self.assertEqual(cycle(False), (counter, 12 if expected else 0, stock, stock, expected))


if __name__ == "__main__":
    unittest.main()
