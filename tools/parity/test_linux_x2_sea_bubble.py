"""P04. Check the linked launcher and turret against private CPU callbacks and WRAM."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x2_sea_bubble as live

BODY, CHILD, TURRET, BEAM = 0x0D18, live.CHILD, 0x0E98, 0x0ED8
SHOTS = tuple(range(0x1318, 0x1518, 64))
TURN = [*range(661, 671), *range(671, 788, 2), *range(788, 805, 2)]
FINISH = [*range(661, 671), *range(672, 787, 2), 787, *range(789, 806, 2)]


def word(w, address):
    return int.from_bytes(w[address:address+2], "little")


def launch(w):
    return tuple(w[i] for i in (BODY+59, CHILD+3, CHILD+15, CHILD+19, CHILD+39, 0x1F59))


@unittest.skipUnless(os.getenv("XSHARP_TEST_SEA_BUBBLE") and os.getenv("XSHARP_TEST_SEA_TIMING"),
                     "Set XSHARP_TEST_SEA_BUBBLE and XSHARP_TEST_SEA_TIMING")
class SeaBubble(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.low, cls.calls, _ = live.receipt(Path(os.environ["XSHARP_TEST_SEA_BUBBLE"]),
                                             Path(os.environ["XSHARP_TEST_SEA_TIMING"]))

    def at(self, n):
        return live.block(self.low, n)

    def select(self, pc, n=None):
        return [r for r in self.calls if r[1] == pc and (n is None or r[0] == n)]

    def test_selected_calls_and_held_slots(self):
        self.assertEqual(len(self.calls), 793)
        self.assertEqual([r[0] for r in self.select(0x7E2000)], list(range(661, 806)))
        self.assertEqual([r[0] for r in self.select(0x00D2AA)], FINISH)
        self.assertEqual(len(TURN), 78)
        for pc, d in ((0x00CEA4, 0), (0x07D80E, BODY), (0x0393F8, CHILD), (0x0393FC, CHILD),
                      (0x03918C, CHILD), (0x039394, TURRET)):
            self.assertEqual([(r[0], r[5]) for r in self.select(pc)], [(n, d) for n in TURN], hex(pc))
        for n in range(661, 806):
            a, b = self.at(n-1), self.at(n)
            self.assertEqual((a[0x9CE], b[0x9CE]), (255*(n not in TURN), 255*(n not in FINISH)), n)
            self.assertEqual(b[0x9CC], a[0x9CC]+int(n in TURN))
            if n not in TURN:
                for s in (BODY, CHILD, TURRET, BEAM, *SHOTS):
                    self.assertEqual(a[s:s+64], b[s:s+64], (n, hex(s)))
            else:
                self.assertEqual(self.select(0x039394, n)[0][14:18], launch(b)[1:5])

    def test_marker_before_allocation_and_old_slot_fractions(self):
        self.assertEqual(launch(self.at(660)), (4, 2, 0, 26, 12, 1))
        self.assertEqual(launch(self.at(701)), (4, 2, 1, 1, 12, 1))
        self.assertEqual(launch(self.at(703)), (4, 2, 0, 48, 12, 1))
        self.assertEqual([self.select(0x03918C, n)[0][15:17] for n in (701, 703)], [(0, 1), (1, 1)])
        pcs = (0x039439, 0x03943D, 0x039442, 0x039468)
        hits = [r for r in self.calls if r[1] in pcs]
        self.assertEqual([(r[0], r[1], r[5], r[7]) for r in hits],
                         [(703, pc, CHILD, x) for pc, x in zip(pcs, (2, SHOTS[0], SHOTS[0], SHOTS[0]))])
        self.assertEqual([r[9] for r in hits[:2]], [0x24, 0x26])
        self.assertTrue(all(r[13:] == (4, 2, 1, 1, 12, 1) for r in hits))
        s = SHOTS[0]
        a, b = self.at(702), self.at(703)
        self.assertEqual((a[s], a[s+10]), (0, 0x13))
        self.assertEqual((b[s], b[s+1], b[s+10], b[s+11], word(b, s+55)), (1, 0, 0x12, 0, BODY))
        self.assertEqual((word(b, BODY+5), word(b, BODY+8)), (445, 1183))
        self.assertEqual((b[BODY+4], b[BODY+7]), (105, 236))
        self.assertEqual((b[CHILD+4], b[CHILD+7]), (168, 61))
        self.assertEqual((a[s+4], a[s+7]), (223, 179))
        self.assertEqual((b[s+4], b[s+7]), (a[s+4], a[s+7]))
        self.assertEqual((word(b, CHILD+5), word(b, CHILD+8)), (445, 1183))
        self.assertEqual((word(b, s+5), word(b, s+8)), (505, 1183))
        self.assertEqual([self.at(n)[s+1] for n in (703, 704, 705)], [0, 0, 2])
        # The projectile runs ahead of the body on its first active turn.
        self.assertEqual([word(b, BODY+i) for i in (26, 28)], [123, 31])
        self.assertEqual(self.at(705)[s+26:s+30], b[BODY+26:BODY+30])
        self.assertEqual([word(self.at(705), BODY+i) for i in (26, 28)], [125, 24])

    def test_beam_release_leaves_launcher_armed(self):
        release, = self.select(0x03934B)
        self.assertEqual((release[0], release[5], release[13:]), (711, BEAM, (4, 2, 0, 44, 12, 1)))
        self.assertEqual([self.at(n)[BEAM+3] for n in (710, 711)], [4, 2])
        self.assertEqual([launch(self.at(n))[:4] for n in (710, 711, 712, 713)],
                         [(4, 2, 0, 45), (0, 2, 0, 44), (0, 2, 0, 44), (4, 2, 0, 43)])
        self.assertEqual([r[0] for r in self.select(0x03941C)], TURN[:-2])
        self.assertEqual([r[0] for r in self.select(0x03941B)], [804])

    def test_reset_then_two_turret_claims_then_new_latch(self):
        self.assertEqual(launch(self.at(798)), (4, 2, 128, 32, 12, 1))
        self.assertEqual(self.select(0x03918C, 798)[0][15:17], (0, 1))
        self.assertEqual([(r[0], r[1], *r[13:17]) for r in self.calls if
                          r[1] in (0x039424, 0x03942B, 0x03942F) or r[1] == 0x03918C and r[0] == 800],
                         [(800, 0x039424, 4, 2, 128, 32), (800, 0x03942B, 0, 2, 128, 32),
                          (800, 0x03942F, 0, 2, 128, 16), (800, 0x03918C, 0, 0, 128, 16)])
        self.assertEqual(launch(self.at(800)), (0, 0, 128, 15, 12, 1))
        self.assertEqual([r[13:] for r in self.select(0x039394, 802)], [(2, 0, 128, 14, 12, 1)])
        self.assertEqual([(r[0], r[5], r[7], r[18]) for r in self.select(0x0393E5)],
                         [(802, TURRET, 0x1358, 1), (802, TURRET, 0x13D8, 2)])
        b = self.at(802)
        self.assertEqual([(s, b[s+1], b[s+10], b[s+11]) for s in SHOTS if b[s]],
                         [(0x1318, 2, 0x12, 0), (0x1358, 0, 0x13, 1),
                          (0x1398, 2, 0x13, 2), (0x13D8, 0, 0x13, 2)])
        self.assertEqual(launch(b), (0, 0, 128, 14, 12, 3))
        self.assertEqual(self.select(0x03941B, 804)[0][13:], (4, 2, 0, 32, 12, 3))
        self.assertEqual(launch(self.at(805)), (4, 2, 0, 31, 12, 3))


if __name__ == "__main__":
    unittest.main()
