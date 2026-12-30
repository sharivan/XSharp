"""A17. Real overlap on the stage 05 deck, including the first rise.

This is an independent regular-actor control. Use the placement coordinates
and the centered player from the XSharp test. Refresh the integer movement
snapshots through the native actor dispatcher. No injected rider latch,
collision hook, player movement, map task or hardware response.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


D, P = 0x0E68, 0x0BA8


class Passenger(Probe):
    def _write(self, address, value, bits):
        if self._address(address) == 0x7E0BB0:
            self.changes.append((self.trace[-1], bits, value & 65535))
        super()._write(address, value, bits)


def visit(p):
    p.put(0xE8, 0)
    p.changes = []
    p.run(0x80D546, limit=19000)


def initial(image, dx=0, dy=2, hp=16):
    p = Passenger(image, d=D, db=0x86)
    p.put(0x1F80, 5)
    for offset, value in ((0, 1), (10, 0x48), (5, 5632), (8, 208)):
        p.put(D+offset, value, 2)
    for offset, value in ((1, 2), (2, 4), (17, 0x20), (39, hp)):
        p.put(P+offset, value)
    for offset, value in ((5, 6208+dx), (8, 352+dy), (32, 0xA552), (34, 6208+dx), (36, 352+dy)):
        p.put(P+offset, value, 2)
    visit(p)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class BoardingOverlap(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X1")

    def test_capture_limits(self):
        for dx, dy, hp, accepted in (
            (-45, 2, 16, False), (-44, 2, 16, True), (54, 2, 16, True), (55, 2, 16, False),
            (0, 1, 16, False), (0, 2, 16, True), (0, 8, 16, True), (0, 9, 16, False),
            (0, 2, 128, False), (0, 2, 129, True),
            (-41, 9, 16, False), (50, 9, 16, False),
        ):
            with self.subTest(dx=dx, dy=dy, hp=hp):
                p = initial(self.image, dx, dy, hp)
                self.assertEqual((p.word(D+1), p.byte(D+44), p.word(D+32)), (2, 0, 0xD29C))
                visit(p)
                self.assertEqual(0x82D82E in p.trace, accepted)
                self.assertEqual(0x87C0E3 in p.trace, accepted)
                self.assertEqual((p.byte(D+2), p.byte(0x1F81), p.byte(P+2)),
                                 (2, 2, 0x46) if accepted else (0, 0, 4))
                if dy == 9 and dx:
                    self.assertIn(0x82D81A, p.trace)
                    self.assertEqual(p.word(P+5), 6208 + (-44 if dx < 0 else 54))

    def test_centered_from_real_contact(self):
        p = initial(self.image)
        self.assertEqual((p.word(D+5), p.word(D+8)), (6208, 352))
        for t in range(230):
            visit(p)
            self.assertIn(0x82D7D0, p.trace)
            self.assertEqual(0x87C0E3 in p.trace, t == 0)
            self.assertEqual((p.byte(P+2), p.byte(0x1F81), p.byte(P+39)), (0x46, 2, 16), t)
            x = 6208 - 2 * min(80, max(0, t-79))
            y = 352 - min(63, max(0, t-16)) - min(68, max(0, t-159))
            self.assertEqual((p.word(D+5), p.word(D+8)), (x, y), t)
            self.assertEqual(p.word(D+32), 0xD29C if t < 16 else 0xD2A0, t)
            offset = -2 if t == 0 else (0, 5, 9, 13)[min(t//4, 3)] if t <= 16 else 14
            self.assertEqual((p.word(P+5), p.word(P+8)), (x, y-offset), t)
            riding = t in (0, 1) or t >= 17
            self.assertEqual(p.byte(D+44), int(riding), t)
            self.assertEqual(p.trace.count(0x82C726), int(riding), t)
            if t == 16:
                self.assertIn(0x87C12E, p.trace)
                self.assertEqual(p.changes, [])
            if t == 17:
                self.assertLess(p.trace.index(0x82D86C), p.trace.index(0x87C16C))
                self.assertLess(p.trace.index(0x87C16C), p.trace.index(0x82C726))
                self.assertEqual(p.changes, [(0x82D86C, 16, 338), (0x82C726, 16, 337)])
            if t == 18:
                self.assertEqual(p.changes, [(0x82D86C, 16, 337), (0x82C726, 16, 336)])
            self.assertEqual((p.word(0x1E5E), p.word(0x1E60)), (5984, 5984) if t >= 16 else (0, 0), t)
        self.assertEqual((p.word(0x1E68), p.word(0x1E6E)), (47, 47))


if __name__ == "__main__":
    unittest.main()
