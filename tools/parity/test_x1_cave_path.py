"""A08. Follow the first marker pair from checkpoint zero with raw input.

Keep every actor, terrain edit, controller decision and foreground cell.
The six actual hits and five effect requests use independent CPU suffixes.
Only the scheduler sign test can read the omitted contact counter. Six
increments from zero would leave that bit clear. No device, cartridge,
interrupt or display emulation.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from native_probe import M
from native_x1_cave import _cell, _map_writes
from test_x1_sky_claw_capture import (
    CaptureWindow, JUMP, P, RIGHT, SHOT, begin, entry, fork, load_game, location, placements, tick,
)


A, B, C, W, I = 0x0E68, 0x0EA8, 0x0EE8, 0x1228, 0x1628
ROCK1, ROCK2 = 0x7E63A0, 0x7E6398
JUMPS = ((346, 389), (412, 464), (493, 548), (568, 638), (672, 720),
         (753, 809), (854, 906), (936, 977), (1001, 1044), (1094, 1135),
         (1207, 1249), (1260, 1299), (1335, 1357), (1360, 1407), (1475, 1518))
FALL = (323, 434, 515, 663, 847, 877, 959, 969, 1023, 1117, 1229, 1282, 1358, 1389, 1500, 1563)
HITS = {362: (B, 0xCB6A, 2), 454: (0x14A8, 0xC0D6, 2), 546: (C, 0xC82F, 3),
        751: (A, 0xCB6A, 2), 842: (0x1428, 0xC0B2, 1), 1128: (B, 0xC82F, 3)}
EFFECTS = {454: (0x14A8, 0x19C8), 486: (0x1468, 0x1988), 1058: (0x1528, 0x19A8),
           1081: (0x1568, 0x1968), 1254: (A, 0x1968)}


class Passage(CaptureWindow):
    def byte(self, address):
        if address & 65535 == 0x1F9D and self._address(address) == 0x7E1F9D:
            raise ValueError("Omitted effect counter consulted")
        return super().byte(address)

    def run(self, start, *, stop=(), hooks=None, limit=1000):
        super().run(start, stop=stop, hooks=hooks, limit=limit)
        if self.pc == 0x84A46D:
            if (self.trace[-1], self.m, self.ix, self.byte(self.x)) != (0x84A46B, 8, 16, 0):
                raise ValueError("Unexpected effect boundary")
            self.effect = (self.d, self.x)
            prefix = self.trace.copy()
            # Both branches feed this activation. No local counter or
            # external readback is supplied. Keep the caller stack.
            super().run(0x84A484, stop=(*stop, 0x809B04), hooks=hooks, limit=limit)
            self.trace = prefix + self.trace


def buttons(t):
    held = RIGHT if t <= 1711 else 0
    if any(start <= t <= end for start, end in JUMPS):
        held |= JUMP
    if (1001 <= t < 1300 and t % 12 == 1) or t == 1720:
        held |= SHOT
    return held


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class CavePath(unittest.TestCase):
    def test_no_armor_falling_rocks_and_live_buster(self):
        image = load_game("X1")
        rows = placements.decode_directory(image, placements.DIRECTORIES["X1"])[2][2]
        p = Passage(begin(image))
        q = fork(p, share=True)
        q.p &= ~M
        q.run(0x808077, stop=(0x80807D,), limit=4)
        self.assertEqual(p.word(0x0BA6), 0x0D37)
        hp = 16
        for t in range(175, 1733):
            p.effect = None
            pcs = tick(p, buttons(t), fall=t in FALL, contact=HITS.get(t))
            self.assertEqual(p.effect, EFFECTS.get(t), t)
            self.assertEqual((p.byte(0x1F3F), p.byte(0x1F99)), (0, 0))
            if t in HITS:
                hp -= HITS[t][2]
                self.assertIn(0x849D23, pcs)
            self.assertEqual(p.byte(P+39) & 127, hp, t)
            if t in (1000, 1325, 1360, 1440):
                self.assertEqual((location(p, P), p.word(P+2)), {
                    1000: ((870, 655), 0x204), 1325: ((1176, 687), 0x200),
                    1360: ((1176, 634), 0x10), 1440: ((1264, 591), 0x204),
                }[t])
            if t >= 1490:
                self._rocks(t, p, pcs, rows)
            if t >= 1719:
                self._shot(t, p, pcs)

    def _rocks(self, t, p, pcs, rows):
        if t in (1490, 1491):
            self.assertEqual((p.word(A), p.word(I), p.word(0x1E4D)),
                             (0, 0, 1214) if t == 1490 else (1, 1, 1216))
            if t == 1491:
                self.assertEqual(entry.preload.claims(p, rows), [(19, A), (20, I)])
                self.assertEqual((location(p, P), location(p, A), location(p, I)),
                                 ((1344, 526), (1472, 608), (1472, 616)))
            return
        self.assertEqual((p.byte(0x7EFA61), p.byte(0x7EFA66), p.word(A), p.word(I)), (1, 1, 0x601, 0x201))
        self.assertEqual(p.byte(I+26), 30 - (t-1491) % 30)
        attempts, index = divmod(t-1491, 30)
        self.assertEqual(p.byte(I+11), (112, 240, 16, 128, 160, 224, 112, 0, 144)[attempts])
        for site in (0x83EFB6, 0x83EFD6, 0x83BC26):
            self.assertEqual(pcs.count(site), int(index == 0), t)
        if index == 0:
            self.assertLess(pcs.index(0x83EFD6), pcs.index(0x83BC26))
            slot = C if t == 1671 else B
            x = (1384, 1464, 1368, 1432, 1544, 1736, 1672, 1576)[attempts-1]
            self.assertEqual((p.word(slot+10), location(p, slot)), (24, (x, 616)))
            self.assertEqual(p.word(slot), 0x201 if t in (1641, 1671, 1731) else 0)
        if t in (1657, 1687):
            slot = B if t == 1657 else C
            self.assertIn(0x83BCB7, pcs)
            self.assertEqual((p.byte(slot+1), p.word(slot+8), p.word(slot+28), p.byte(slot+54)), (4, 616, 0xFE00, 0))
        if t in (1680, 1708):
            slot = B if t == 1680 else C
            self.assertIn(0x83BCE4, pcs)
            self.assertEqual((p.word(slot+8), p.word(slot+28), p.byte(slot+54)),
                             (728, 496, 1) if slot == B else (712, 464, 1))
        if t == 1701:
            self.assertLess(pcs.index(0x83BC60), pcs.index(0x83BC49))
            self.assertEqual((location(p, P), p.word(0xBA6)), ((1667, 719), 0x5867))
        self.assertEqual(pcs.count(0x849111), int(t in (1693, 1719, 1726)))
        if t in (1693, 1719):
            slot, address, final = (B, ROCK1, (1544, 728)) if t == 1693 else (C, ROCK2, (1736, 712))
            self.assertLess(pcs.index(0x849111), pcs.index(0x828398, pcs.index(0x849111)))
            self.assertEqual((p.word(slot), location(p, slot), _map_writes(p)), (0, final, [f"{address:06X}"]))
        air, block = dict(index="0287", collision="00"), dict(index="0227", collision="34")
        self.assertEqual(_cell(p, ROCK1), air if t < 1693 else block)
        self.assertEqual(_cell(p, ROCK2), air if t < 1719 else block if t < 1726 else dict(index="0226", collision="00"))

    def _shot(self, t, p, pcs):
        self.assertEqual((location(p, P), p.byte(P+39)), ((1682, 719), 3))
        self.assertEqual(pcs.count(0x83BE4B), 9 if 1720 <= t <= 1726 else 0)
        self.assertEqual(pcs.count(0x83BEC3), int(t == 1726))
        self.assertEqual(p.word(W), 0x201 if 1720 <= t <= 1725 else 0x601 if t == 1726 else 0)
        if 1720 <= t <= 1726:
            self.assertEqual(location(p, W), ((1696, 1701, 1705, 1710, 1715, 1720, 1726)[t-1720], 716))
        slots = range(0x1968, 0x19E8, 32)
        if t == 1726:
            self.assertEqual(pcs[:pcs.index(0x849111)].count(0x83BE4B), 4)
            self.assertLess(pcs.index(0x849111), pcs.index(0x83BEC3))
            self.assertLess(pcs.index(0x83BEC3), pcs.index(0x83F945))
            self.assertEqual(pcs.count(0x83F945), 4)
            self.assertEqual((_map_writes(p), p.word(W+51), p.word(W+53)), (["7E6398"], 1729, 716))
            self.assertEqual([location(p, s) for s in slots], [(1729, 716)]*4)
            self.assertEqual([p.word(s+10) for s in slots], [43, 0x202B]*2)
            self.assertEqual((p.byte(A+51), pcs.count(0x83BEE6), pcs.count(0x83BF04)), (8, 4, 4))
            self.assertEqual([p.word(s+26) for s in slots], [65136, 384, 65056, 560])
            self.assertEqual([p.word(s+28) for s in slots], [424, 547, 869, 1383])
            self.assertEqual([p.word(s+30) for s in slots], [64]*4)
        if t == 1727:
            self.assertEqual([location(p, s) for s in slots], [(1727, 715), (1730, 715), (1727, 713), (1731, 711)])


if __name__ == "__main__":
    unittest.main()
