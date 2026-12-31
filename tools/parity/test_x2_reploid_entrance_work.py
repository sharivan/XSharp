"""X2 USA. Early $11 owner, linked $0F effect, empty slot scan and fall."""
from hashlib import sha256
import os
import struct
import unittest

from annotated_routines import load_game
from native_probe import M, Probe, X
from test_x2_airborne_buster_work import PlayerTrace
from test_x2_airborne_search import clocks
from test_x2_moth_approach import intervals
import test_x2_bank01_reploid as reploid

BODY, FIRST = 0x0D18, 0x1818


def spawn(image, occupied=1):
    p = Probe(image, db=6, d=BODY)
    p.trace = PlayerTrace(p)
    reploid.X2Bank01Reploid().opening_map(p)
    p.put(0x7EFA0C, 1)
    p.put(BODY, 1)
    p.put(BODY + 10, 0x11)
    p.put(BODY + 5, 373, 2)
    p.put(BODY + 8, 872, 2)
    p.put(BODY + 12, 0xFA0C, 2)
    p.put(0x7F8300 + p.byte(0x06A36E), 43)
    p.put(0x1E5D, 196, 2)
    p.put(0x1E60, 760, 2)
    p.put(0x9D8, 1)
    p.put(0x9DD, 228, 2)
    p.put(0x9E0, 806, 2)
    p.put(0x9E9, 0x62)
    p.put(0x9F8, 0xA153, 2)
    for i in range(occupied):
        p.put(FIRST + 32 * i, 1)
    return p


def handler(p, support=False):
    p.d = p.word(BODY + 0x36) if support else BODY
    p.p |= M | X
    p.trace = PlayerTrace(p)
    p.put(0xEB, 0)
    p.run(0xF726 if support else 0xD211, limit=5000)
    cost, = intervals(p, clocks(p), 0xF726 if support else 0xFCB3)
    return cost


def motion_receipt(image):
    p = spawn(image)
    report = bytearray()
    for i in range(1, 46):
        if i == 14:
            p.put(0x9DD, 330, 2)
        if i == 16:
            p.put(0x9DD, 365, 2)
        if i in (43, 44):
            p.put(0x1E5D, 407 if i == 43 else 439, 2)
        cost = handler(p)
        if i == 45:
            assert not p.byte(BODY) and not p.byte(0x7EFA0C)
            report.extend(struct.pack("<i", cost))
            break
        report.extend(struct.pack("<iHHBhB", cost, p.word(BODY + 5), p.word(BODY + 8),
                                  p.byte(BODY + 7), (p.word(BODY + 28) ^ 32768) - 32768, p.byte(0xEB)))
        report.extend(struct.pack("<BHBB", p.byte(BODY + 19), p.word(BODY + 20),
                                  p.byte(BODY + 15), p.byte(BODY + 23)))
        link = p.word(BODY + 54)
        report.extend(struct.pack("<H", link))
        if link:
            assert link == FIRST + 32
            child = handler(p, True)
            report.extend(struct.pack("<iBHHBBHBB", child, p.byte(0xEB), p.word(link + 5), p.word(link + 8),
                                      p.byte(link + 31), p.byte(link + 19), p.word(link + 20),
                                      p.byte(link + 15), p.byte(link + 23)))
        elif i >= 17:
            assert not p.byte(FIRST + 32)
    return sha256(report).hexdigest().upper()


def hop_receipt(image):
    report = bytearray()
    for player_x in (302, 373, 374, 467):
        p = spawn(image)
        for i in range(1, 115):
            if i == 14:
                p.put(0x9DD, 330, 2)
            if i == 16:
                p.put(0x9DD, 365, 2)
            if i == 40:
                p.put(0x9DD, player_x, 2)
            cost = handler(p)
            if p.word(BODY + 54):
                handler(p, True)
            if i < 97:
                continue
            if i == 97:
                assert (p.word(BODY + 2), p.word(BODY + 5), p.word(BODY + 8)) == (0x404, 374, 943)
                assert p.byte(BODY + 19) == 1 and p.word(BODY + 20) == 0xADC0
                continue
            assert p.byte(BODY + 2) == 4 and p.byte(0xEB) == 1
            report.extend(struct.pack('<iHHBBHHBHBB', cost, p.word(BODY + 5), p.word(BODY + 8),
                                      p.byte(BODY + 3), p.byte(BODY + 17) & 64, p.word(BODY + 26),
                                      p.word(BODY + 28), p.byte(BODY + 19), p.word(BODY + 20),
                                      p.byte(BODY + 15), p.byte(BODY + 23)))
    return sha256(report).hexdigest().upper()


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image.")
class ReploidEntranceWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_da97_first_free_pair_and_full_retry(self):
        for n, cost in ((0, 4688), (1, 4862), (2, 5036), (10, 6428), (39, 11474), (40, 9566)):
            with self.subTest(n=n):
                p = spawn(self.image, n)
                self.assertEqual(2732, handler(p))
                self.assertEqual(cost, handler(p))
                self.assertEqual(0 if n == 40 else FIRST + 32 * n, p.word(BODY + 54))
                if n == 40:
                    self.assertEqual(0, p.byte(BODY + 2))
                    p.put(FIRST + 32, 0)
                    self.assertEqual(4862, handler(p))
                    self.assertEqual(15, p.byte(BODY + 19))

    def test_c2f6_before_support_uses_the_weather_region_and_unsigned_endpoints(self):
        for offset, left, right in ((0, 928, 1728), (9, 3616, 4128),
                                    (18, 3424, 4224), (27, 3872, 4064)):
            for x, extra in ((left-1, 0), (left, 166), (right-1, 166), (right, 56)):
                for applied, gravity in enumerate((64, 32, 128)):
                    with self.subTest(offset=offset, x=x, weather=applied):
                        p = spawn(self.image, 2)
                        p.put(0x1E5D, x-160, 2)
                        p.put(BODY+5, x, 2)
                        p.put(0x1F53, applied)
                        p.put(0x1F54, offset)
                        self.assertEqual(2732, handler(p))
                        self.assertNotIn(0x01C2F6, p.trace)
                        self.assertEqual(5036+extra, handler(p))
                        self.assertLess(p.trace.index(0x01C2F6), p.trace.index(0x01BE4F))
                        self.assertEqual(gravity if left <= x < right else 64, p.byte(BODY+30))
                        self.assertEqual(FIRST+64, p.word(BODY+54))

    def test_bfae_marker_then_bfca_unsigned_turn_and_first_crouch(self):
        self.assertEqual("95413AD49C0CCFBD3D574D55BA2C6E5088EAF6FF5E28C5ECBDAC64BD9B5571FA",
                         hop_receipt(self.image))

    def test_be9a_before_ed28_then_bf8c_through_db4b(self):
        self.assertEqual("8F07C3D2142B88B6F033309D98CA9CCE93EE4E0ED620D7F735DABC0EE29A56CA",
                         motion_receipt(self.image))
