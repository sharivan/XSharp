"""P04. X3 player effect $0B, three short calls and the $04:86F4 tail jump."""
import os
import unittest

import annotated_routines as asm
from native_probe import Probe


PLAYER, FX = 0x09D8, 0x1818
ACTIONS = (0x0E, 0x14, 0x54, 0x68)
SLOTS = range(FX, 0x1D18, 32)


def issue(p, sub):
    """The upward path starts after its bit-six check."""
    p.d = PLAYER
    start = (0x0486E6, 0x048AA8, 0x048B22, 0x048C6B)[sub]
    p.run(start, stop=(0x048AB1, 0x048B2B, 0x048C70))


def sweep(p, restricted=False):
    p.d = 0
    for address in range(0xE8, 0xEE):
        p.put(address, 0)
    p.run(0x80DB2C if restricted else 0x80DB07, limit=4000)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class Sparks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def prepare(self, sub):
        p = Probe(self.image, db=6, d=PLAYER)
        p.put(0x09DA, ACTIONS[sub])
        p.put(0x09E7, 0x45)
        p.put(0x0A7A, 0x23)
        p.put(0x0A41, 0xC1)
        p.put(FX + 4, 0x65)
        p.put(FX + 7, 0xF3)
        p.put(0x09DD, 70, 2)
        p.put(0x09E0, 104, 2)
        return p

    def test_marker_body_and_character_checks_precede_allocation(self):
        for sub, where, value in ((0, 0x09E7, 0x40), (0, 0x1FD1, 4), (1, 0x09E7, 1), (2, 0x09E7, 1)):
            p = self.prepare(sub)
            p.put(where, value)
            issue(p, sub)
            self.assertNotIn(0x04B497, p.trace)
            self.assertEqual(p.word(FX), 0)
        for sub in range(4):
            p = self.prepare(sub)
            p.put(0x0A8E, 1)
            issue(p, sub)
            self.assertIn(0x04B497, p.trace)
            self.assertNotIn(0x02D859, p.trace)
            self.assertEqual(p.word(FX), 0)
            p.put(0x0A8E, 0)
            for slot in SLOTS:
                p.put(slot, 0x0100, 2)
            issue(p, sub)
            self.assertIn(0x02D859, p.trace)
            self.assertNotIn(0x04B4A4, p.trace)
            self.assertEqual((p.d, p.m, p.ix, p.s), (PLAYER, 8, 8, 0x1FF))

    def test_all_four_lifetimes_and_position_sampling(self):
        for sub, lifetime in enumerate((17, 15, 15, 10)):
            p = self.prepare(sub)
            issue(p, sub)
            self.assertEqual((p.word(FX), p.word(FX + 10), p.byte(FX + 17)), (1, 11 + 256 * sub, 0xE3))
            self.assertEqual((p.word(FX + 5), p.word(FX + 8)), (0, 0))
            self.assertEqual((p.d, p.m, p.ix), (PLAYER, 8, 8))
            for age in range(lifetime + 1):
                p.put(0x09DD, 72 + age, 2)
                p.put(0x09E0, 111 + age, 2)
                sweep(p, age % 2 == 1)
                self.assertEqual((p.byte(FX + 4), p.byte(FX + 7)), (0x65, 0xF3))
                delta = age if sub == 0 else 0
                self.assertEqual((p.word(FX + 5), p.word(FX + 8)), (72 + delta, 111 + delta))
                self.assertEqual(0x01F613 in p.trace, age > 0 or sub == 3)
                if age == lifetime:
                    self.assertIn(0x01F61F, p.trace)
                    self.assertEqual((p.word(FX), p.byte(FX + 14)), (0, 0))
                    continue
                self.assertEqual((p.word(FX), p.byte(FX + 17)), (0x0181, 0x62))
                self.assertEqual(p.byte(FX + 14), 129 if age or sub == 3 else 0)
                self.assertEqual(p.byte(FX + 15), 128 if age == lifetime - 1 else 0)
                if not age:
                    self.assertEqual(p.byte(FX + 22), 0x39 if sub == 3 else 0x60)
                    self.assertEqual(p.word(FX + 20), (0xDA15, 0xDA26, 0xDA26, 0xDDA4)[sub])

    def test_action_mismatch_and_the_positive_header_before_first_scan(self):
        for sub in range(4):
            p = self.prepare(sub)
            issue(p, sub)
            p.put(0x09DA, 0x20)
            sweep(p, True)
            self.assertNotIn(0x01F5BC, p.trace)
            self.assertEqual(p.word(FX), 1)
            sweep(p)
            if sub != 3:
                self.assertEqual(p.word(FX), 0x0181)
                sweep(p, True)
            self.assertIn(0x01F61F, p.trace)
            self.assertNotIn(0x01F623, p.trace)
            self.assertEqual(p.word(FX), 0)
