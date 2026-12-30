"""X2 USA. The plant uses a guarded moving solid in front of the visual stem."""

import os
import unittest

from annotated_routines import load_game
from native_probe import M, X, Probe


PLAYER = 0x09D8
BODY = 0x0D18


def probe(image, x, y, *, right=True, dash=False, health=16, blocked=0, motion=0):
    p = Probe(image, db=6, d=BODY)
    p.p |= M | X
    for base, column, row, descriptor in ((PLAYER, x, y, 0xB045 if dash else 0xA153), (BODY, 100, 36, 0xC525)):
        for offset, value in ((5, column), (8, row), (32, descriptor)):
            p.put(base + offset, value, 2)
        p.put(base + 4, 113)
        p.put(base + 7, 92)
    p.put(PLAYER + 39, health)
    p.put(PLAYER + 0x64, blocked)
    p.put(BODY + 17, 0x40 if right else 0)
    p.put(BODY + 0x26, 0xFF)
    p.put(BODY + 0x22, 100, 2)
    p.put(BODY + 0x24, 36, 2)
    p.run(0x07B3AE, limit=500)
    p.put(BODY + 8, 36 + motion, 2)
    p.run(0x07B3B7, limit=500)
    return (p.word(PLAYER + 5), p.word(PLAYER + 8), p.byte(PLAYER + 44), p.byte(BODY + 44),
            p.byte(PLAYER + 39), p.byte(PLAYER + 4), p.byte(PLAYER + 7))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class SoleSolarContact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_the_facing_bit_offsets_the_closed_top_interval(self):
        for right in (False, True):
            center = 99 if right else 101
            for dash in (False, True):
                for delta in (-18, -17, -16, 0, 16, 17, 18):
                    x = center + delta
                    with self.subTest(right=right, dash=dash, x=x):
                        claim = int(abs(delta) <= 17)
                        self.assertEqual((x, 10 - 2 * claim, 4 * claim, 128 + claim, 16, 113, 92),
                                         probe(self.image, x, 10, right=right, dash=dash))

    def test_vertical_correction_precedes_the_integer_rider_delta(self):
        for y, corrected in ((7, 7), (8, 7), (9, 7), (10, 8), (13, 11)):
            for motion in (-1, 0, 1):
                self.assertEqual((103, corrected + motion, 4, 129, 16, 113, 92),
                                 probe(self.image, 103, y, motion=motion))
        for x, y, a, b, bit in ((103, 6, 103, 6, 0), (103, 14, 109, 14, 2),
                                 (99, 36, 93, 36, 1), (83, 36, 82, 36, 1),
                                 (115, 36, 116, 36, 2), (115, 56, 115, 59, 8),
                                 (115, 68, 115, 68, 0)):
            self.assertEqual((a, b, bit, 128, 16, 113, 92), probe(self.image, x, y, motion=1))

    def test_the_actor_cannot_pick_up_a_dead_or_inhibited_player(self):
        for health, blocked in ((0, 0), (16, 1), (16, 128)):
            self.assertEqual((103, 10, 0, 128, health, 113, 92),
                             probe(self.image, 103, 10, health=health, blocked=blocked, motion=-1))

    def test_body_stem_and_charge_copy_only_whole_position_words(self):
        for claimed in range(3):
            p = Probe(self.image, db=6, d=BODY)
            for i in range(claimed):
                p.put(0x1818 + 32 * i, 1, 2)
            stem = 0x1818 + 32 * claimed
            charge = stem + 32
            for address, fx, fy in ((BODY, 17, 71), (stem, 80, 81), (charge, 121, 122)):
                p.put(address + 4, fx)
                p.put(address + 7, fy)
            p.put(BODY + 5, 1032, 2)
            p.put(BODY + 8, 904, 2)
            p.run(0x07AEAF, limit=1000)
            self.assertEqual((stem, 0x0910, 1032, 936),
                             (p.word(BODY + 51), p.word(stem + 10), p.word(stem + 5), p.word(stem + 8)))
            p.put(BODY + 17, 64)
            p.run(0x07AF8E, stop=(0x07AFCB,), limit=1000)
            self.assertEqual((charge, 0x0A10, 1032, 904, 0, 64),
                             (p.word(BODY + 53), p.word(charge + 10), p.word(charge + 5), p.word(charge + 8),
                              p.byte(stem + 17), p.byte(charge + 17)))
            p.put(BODY + 5, 1051, 2)
            p.put(BODY + 8, 840, 2)
            p.run(0x07B357, limit=100)
            for slot, y, fx, fy in ((stem, 872, 80, 81), (charge, 840, 121, 122)):
                self.assertEqual((1051, y, fx, fy),
                                 (p.word(slot + 5), p.word(slot + 8), p.byte(slot + 4), p.byte(slot + 7)))
            p.run(0x07B225, limit=100)
            self.assertEqual((0x1D10, 0, 4), (p.word(stem + 10), p.word(charge), p.word(BODY + 59)))

    def test_tracking_delays_a_reversal_and_only_carries_the_integer_delta(self):
        for y, up, new_y, next_up in ((840, 1, 840, 0), (840, 0, 841, 0), (841, 1, 840, 1),
                                       (904, 0, 905, 0), (905, 0, 905, 1), (905, 1, 904, 1)):
            p = Probe(self.image, db=6, d=BODY)
            p.put(BODY + 44, 129)
            p.put(BODY + 55, 904, 2)
            p.put(BODY + 26, up)
            p.put(BODY + 8, y, 2)
            p.put(BODY + 7, 123)
            p.put(BODY + 51, 0x1818, 2)
            p.run(0x07B2D2, limit=500)
            self.assertEqual((new_y, next_up, 123, new_y + 32),
                             (p.word(BODY + 8), p.byte(BODY + 26), p.byte(BODY + 7), p.word(0x1820)))


if __name__ == "__main__":
    unittest.main()
