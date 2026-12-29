"""B161. X2 USA factory and buster request timing without executing an audio driver."""
import os
import unittest

from annotated_routines import decode, load_game, offset
from native_probe import Probe
from test_x2_bank08_charge_switch import PLAYER, arm, empty_queues

BELT = 0x1518
REQUEST = 0x9A2
CURSOR = 0x9D3


def belt(image, member, clock, delta, *, ix=16, cursor=0):
    """Run after the child motion returns, through the actual ring write and contact check."""
    p = Probe(image, db=6, d=BELT, ix=ix)
    p.put(BELT+11, member)
    p.put(BELT+5, (3055+delta) & 0xFFFF, 2)
    p.put(PLAYER+5, 3055, 2)
    p.put(0x9CC, clock)
    p.put(CURSOR, cursor)
    p.run(0x07F283, stop={0x07F299})
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
class FactoryCue(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_caller_and_two_distinct_entry_points(self):
        for site, op, value in ((0x07F290, "LDA", "#$72"), (0x07F292, "JSL", "$00851E"),
                                (0x08BC4E, "JSL", "$008549"), (0x08BD4A, "JSL", "$008549")):
            inst = decode(self.image, site, 8, 8)
            self.assertEqual((inst.mnemonic, inst.operand), (op, value))
            self.assertEqual(offset(site), ((site >> 16) << 15) | (site & 0x7FFF))

    def test_all_members_and_clocks_through_the_writer(self):
        for member in range(5):
            clocks = []
            for tick in range(256):
                p = belt(self.image, member, tick, -55)
                enabled = member == 2 and tick % 8 == 0
                self.assertEqual((p.d, p.db, p.m, p.ix), (BELT, 6, 8, 16))
                self.assertEqual(0x07F50F in p.trace, member == 2)
                self.assertEqual(p.byte(CURSOR), 2*enabled)
                self.assertEqual(p.word(REQUEST), 0xE472 if enabled else 0)
                if enabled:
                    clocks.append(tick)
                    self.assertLess(p.trace.index(0x00851E), p.trace.index(0x07F50F))
                    self.assertLess(p.trace.index(0x008561), p.trace.index(0x07F50F))
            self.assertEqual(clocks, list(range(0, 256, 8)) if member == 2 else [])

    def test_clamped_displacement_is_not_a_volume_operand(self):
        for ix in (8, 16):
            for delta in (-32768, -257, -255, -254, -253, -55, -3, -1, 0, 1, 3, 253, 254, 255, 32767):
                p = belt(self.image, 2, 248, delta, ix=ix, cursor=30)
                signed = max(-127, min(127, delta//2))
                self.assertEqual((p.m, p.ix, p.byte(CURSOR)), (8, ix, 0))
                self.assertEqual((p.byte(REQUEST+30), p.byte(REQUEST+31)), (0x72, signed & 255))
                self.assertEqual([(a & 65535, x) for a, x in p.writes if REQUEST <= (a & 65535) <= CURSOR],
                                 [(REQUEST+30, 0x72), (REQUEST+31, signed & 255), (CURSOR, 0)])

    def test_held_charge_start_and_release_use_the_centered_entry(self):
        for arms in (0, 2):
            p = arm(self.image, 0)
            p.put(0x1FD0, arms)
            requests = []
            for visit in range(222):
                empty_queues(p)
                p.put(0x09CC, visit)
                p.put(PLAYER+0x37, 0x40 if visit < 220 else 0)
                p.put(CURSOR, 0)
                p.run(0x08BBD1, limit=4500)
                if p.byte(CURSOR):
                    self.assertEqual(p.byte(CURSOR), 2)
                    self.assertEqual(p.trace.count(0x8549), 1)
                    requests.append((visit, p.trace[p.trace.index(0x8549)-1], p.word(REQUEST)))
            self.assertEqual(requests, [(20, 0x08BC4E, 2), (220, 0x08BD4A, 3)])


if __name__ == "__main__":
    unittest.main()
