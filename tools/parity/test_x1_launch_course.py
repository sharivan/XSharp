"""A11–A12. From the Launch Octopus checkpoint to the shell slope.

Keep the original player, placement stream, scheduler, foreground, camera,
drops, actors and control words. The first ordinary input follows READY.
Use the bounded player, fall, hit and allocation suffixes from the cave
approach. External counters, interrupts, concurrent tasks, graphics,
sound and presentation remain outside the CPU observation.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from native_probe import M
from test_x1_cave_path import Passage
from test_x1_sky_claw_capture import (
    CaptureWindow, P, LEFT, RIGHT, JUMP, SHOT, begin, fork, load_game, location, tick,
)


A, I, COLUMN = 0x0E68, 0x1628, 0x1988
LIMITS = (0x1E5E, 0x1E60, 0x1E68, 0x1E6E)
MAP = tuple(0x7E62C2 + 32*r + 2*c for r, end in enumerate((6, 8, 8, 6)) for c in range(int(r == 0), end))
IMPACTS = (
    386, 387, 402, 410, 420, 432, 439, 450, 460, 472, 479, 490, 500, 512,
    520, 530, 541, 551, 562, 570, 580, 590, 599, 610, 620, 630, 639, 650,
    660, 672, 681, 691, 701, 711, 721, 731, 741, 751, 761, 771, 781, 791,
)
ABSORBED = (387, 410, 439, 479, 520, 570, 599, 639, 681)
FALL = (326, 968, 1177, 1259, 1325, 1377, 1663, 1745, 2024)
CONTACT = {1792: (0x0F28, 0xD2FD, 0), 1795: (0x1068, 0xD2F5, 3), 1887: (0x0EE8, 0xD2FD, 0)}
JUMPS = ((926, 967), (1136, 1183), (1218, 1265), (1284, 1331), (1355, 1403),
         (1622, 1665), (1727, 1744), (1781, 1812), (1854, 1901), (1976, 2023))


class DeathBoundary(ValueError):
    pass


class Ocean(Passage):
    def run(self, start, *, stop=(), hooks=None, limit=1000):
        stop = (*stop, 0x809AD6)
        super().run(start, stop=stop, hooks=hooks, limit=limit)
        if self.pc == 0x809AD6:
            raise DeathBoundary("Player reached zero")
        if start == 0x849D23 and self.pc == 0x849D07:
            # The same bomb can test both the proximity record and body.
            # Check the second edge before opening its independent suffix.
            if ((self.trace[-1], self.s, self.frames[-1], self.d, self.x, self.m, self.ix)
                    != (0x849B25, 0x01F0, ("RTL", 0x01F0), 0x0EE8, P, 8, 16)
                    or (self.word(self.d+32), self.byte(self.d+38)) != (0xD2F9, 3)):
                raise ValueError("Unexpected second contact")
            prefix = self.trace.copy()
            super().run(0x849D23, stop=stop, hooks=hooks, limit=limit)
            self.trace = prefix + self.trace

    def byte(self, address):
        if address & 65535 == 0x1F9D and self._address(address) == 0x7E1F9D:
            # The drops only test the sign. An increment, or a decrement
            # clamped at zero, cannot set it over this bounded interval.
            if self.trace[-1] != 0x82E416 or self.allocations >= 128:
                raise ValueError("Unexpected reader of omitted effect counter")
            return CaptureWindow.byte(self, address)
        return super().byte(address)


def buttons(p, t):
    if t <= 375:
        held = RIGHT if t <= 329 else 0
        if 288 <= t <= 325:
            held |= JUMP
        return held | (SHOT if t in (357, 364, 371) else 0)
    if t <= 925:
        held = RIGHT if p.word(P+5) < 4322 else 0
        return held | (SHOT if t % 10 == 2 else 0)
    if 1826 <= t <= 1853 or t > 2310:
        return 0
    if t == 2308:
        return LEFT
    return RIGHT | (JUMP if any(start <= t <= end for start, end in JUMPS) else 0)


def initialize():
    p = Ocean(begin(load_game("X1"), stage=1, point=1))
    p.allocations = 0
    q = fork(p, share=True)
    q.p &= ~M
    q.run(0x808077, stop=(0x80807D,), limit=4)
    return p


def camera(p):
    return p.word(0x1E4D), p.word(0x1E50)


def background(p):
    return p.word(0x1E8D), p.word(0x1E90)


def cells(p):
    return tuple(p.word(a) for a in MAP)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class LaunchCourse(unittest.TestCase):
    def test_from_checkpoint_one(self):
        p = initialize()
        self.assertEqual((location(p, P), camera(p), background(p), p.word(0x0BA6)),
                         ((4160, 256), (4032, 287), (2016, 591), 0x0D37))
        self.assertEqual((p.byte(0x1E89), p.word(0x1E92), p.word(0x1E94)), (14, 0, 304))
        self.original = cells(p)
        self.assertEqual(len(set(self.original)), 27)
        for t in range(175, 2420):
            if t == 1355:
                self._without_jump(p)
            self._visit(p, t)

    def _visit(self, p, t):
        p.effect = None
        pcs = tick(p, buttons(p, t), fall=t in FALL, contact=CONTACT.get(t))
        p.allocations += int(p.effect is not None)
        self.assertEqual(pcs.count(0x849D23), int(t in CONTACT) + int(t == 1887), t)
        self.assertEqual(p.byte(P+39), 16 if t < 1795 else 13 if t < 1887 else 10, t)
        if t < 1532 or t >= 2234:
            self.assertEqual(background(p), (p.word(0x1E4D) // 2, p.word(0x1E50) + 304), t)
        if t <= 385:
            self._arrival(p, t, pcs)
        if 286 <= t <= 912:
            self.assertEqual(tuple(p.word(i) for i in LIMITS), (4222, 4238, 425, 505)
                             if 307 <= t <= 911 else (4032, 6912, 287, 543), t)
        if 386 <= t <= 791:
            self._battle(p, t, pcs)
        if 791 <= t <= 925:
            self._defeat(p, t, pcs)
        if 926 <= t:
            self._depart(p, t, pcs)
        if 1232 <= t:
            self._ship(p, t, pcs)
        if 1532 <= t <= 1568:
            self._boarding(p, t, pcs, True)
        if 1792 <= t <= 1890:
            self._bombs(p, t, pcs)

    def _arrival(self, p, t, pcs):
        if t == 250:
            self.assertEqual((location(p, P), camera(p)), ((4172, 681), (4044, 543)))
        if t == 285:
            self.assertEqual((location(p, P), camera(p)), ((4224, 655), (4096, 543)))
            self.assertEqual((p.word(A), p.word(A+10), p.word(A+12), location(p, A)),
                             (1, 0x8221, 0xFAA7, (4382, 633)))
        if t == 286:
            self.assertIn(0x82AE5D, pcs)
            self.assertEqual((p.byte(A+39), p.byte(A+40), p.byte(A+41)), (64, 7, 64))
        if t == 306:
            self.assertEqual((camera(p), p.word(A+1)), ((4127, 484), 0x200))
        if t == 307:
            self.assertIn(0x82AF0B, pcs)
            self.assertEqual((camera(p), p.word(A+1)), ((4128, 482), 0x400))
        if t in (325, 375):
            self.assertEqual((location(p, P), camera(p)), ((4282, 552), (4164, 456)) if t == 325
                             else ((4288, 655), (4222, 505)))
        if t in (384, 385):
            self.assertEqual(p.word(A+1), 0x400 if t == 384 else 2)
            self.assertEqual((p.byte(A+39), p.byte(I+39)), (64, 6))

    def _battle(self, p, t, pcs):
        self.assertEqual((location(p, A), p.byte(I+39)), ((4382, 633), 6))
        self.assertEqual(pcs.count(0x849E6E), int(t in IMPACTS), t)
        hits = sum(k <= t and k not in ABSORBED for k in IMPACTS)
        self.assertEqual(p.byte(A+39) & 127, max(65 - 2*hits, 0), t)
        self.assertEqual(pcs.count(0x82B027), int(t in (406, 548, 690)), t)
        if t in (406, 548, 690):
            self.assertEqual((p.word(A+1), p.byte(A+3), p.word(0xBA6)), {
                406: (0x602, 0, 0xEC5A), 548: (0x602, 0, 0x6082), 690: (0x202, 0, 0x964B),
            }[t])
            self.assertEqual(0x82B046 in pcs, t == 690)
        for start, mode in ((407, 2), (549, 3)):
            if start <= t < start + 120:
                self.assertEqual((p.byte(A+22), p.byte(A+31)), (start + 120 - t, mode))
                self.assertEqual(0x82B114 in pcs, t != start)
                if t > start:
                    before, fraction = p.before_actor[:2]
                    self.assertEqual(p.word(P+5)*256 + p.byte(P+4), before[0]*256 + fraction - 320)
        self.assertEqual(p.byte(0x1F2C), 64 if 690 <= t < 784 else 0, t)
        self.assertEqual(p.word(0x300), 0x231D if 691 <= t < 784 else 0x2800, t)
        if t == 691:
            self.assertLess(pcs.index(0x82B1F2), pcs.index(0x849E6E))
            self.assertNotIn(0x82B1F7, pcs)
        if t == 692:
            self.assertLess(pcs.index(0x82B1F7), pcs.index(0x82AFA5))
        if t == 784:
            self.assertIn(0x82B3E3, pcs)
        if t == 790:
            self.assertEqual((p.byte(A+39), p.byte(A+40), p.byte(A+61)), (1, 1, 0))
        if t == 791:
            self.assertEqual((p.word(A+1), p.byte(A+39), p.word(0x1228)), (4, 0, 0x601))

    def _defeat(self, p, t, pcs):
        self.assertEqual(pcs.count(0x848011), int(793 <= t <= 912), t)
        if t == 792:
            self.assertEqual((p.byte(A+22), p.word(I)), (120, 0x401))
        if 793 <= t <= 912:
            self.assertEqual((p.byte(A+22), p.word(0xA5)), (912-t, 248), t)
            restored = p.byte(0xB9C) & 2 and t < 912
            self.assertEqual(cells(p), self.original if restored else (1,)*27, t)
            self.assertEqual(p.effect[0] if p.effect else 0,
                             I if t == 793 else A if t in range(798, 911, 8) else 0, t)
        if t == 912:
            self.assertEqual(pcs.count(0x84A37F), 3)
            self.assertLess(pcs.index(0x82B388), pcs.index(0x82B38F))
            self.assertLess(pcs.index(0x82B38F), pcs.index(0x82B393))
            self.assertLess(pcs.index(0x82B393), pcs.index(0x82B396))
            self.assertEqual((p.word(A), location(p, A), p.byte(0x7EFAA7)), (0, (4448, 575), 1))
            self.assertEqual([(p.word(s), p.word(s+10), location(p, s)) for s in (I, I+48)],
                             [(1, 0x202, (4428, 575)), (1, 0x202, (4448, 575))])
            self.assertEqual(p.allocations, 16)
        if t == 913:
            self.assertEqual(camera(p), (4220, 507))

    def _depart(self, p, t, pcs):
        if t == 990:
            self.assertEqual((location(p, P), camera(p)), ((4416, 585), (4288, 457)))
            self.assertEqual((p.word(COLUMN), p.word(COLUMN+10), location(p, COLUMN)),
                             (1, 22, (4544, 656)))
        if t == 1125:
            self.assertEqual((location(p, P), camera(p)), ((4626, 678), (4498, 543)))
        if t < 991:
            return
        self.assertIn(0x81F483, pcs)
        age = max(0, t-1008) % 555
        phase, remaining = (0, 240-age) if age < 240 else (2, 300-age) if age < 300 else (4, 555-age)
        self.assertEqual((p.byte(COLUMN+2), p.byte(COLUMN+11)), (phase, remaining), t)
        if t == 1009:
            self.assertEqual(location(p, P), (4444, 640))
        if age in (240, 300) or age == 0 and t > 1008:
            writes = [a for a, v in p.writes if 0x7E2000 <= a < 0x7EA800 and a % 2 == 0]
            self.assertEqual(len(writes), 8 if age == 240 else 116, t)
        if 1308 <= t <= 1420:
            n = min(8, (t-1294)//15)
            self.assertEqual(p.byte(COLUMN+12), 8-n, t)
            self.assertEqual(0x81F64A in pcs, t in range(1309, 1415, 15))
        if 1309 <= t <= 1563:
            self.assertEqual(0x81F5BD in pcs, 1420 <= t <= 1514, t)
        if 1420 <= t <= 1514:
            self.assertEqual((p.word(COLUMN+5), p.word(P+28)), (5072, 0), t)
            before, fx, fy, _ = p.before_actor
            self.assertEqual((location(p, P), p.byte(P+4), p.byte(P+7)),
                             ((before[0]-1, before[1]-1), fx, fy), t)
        if t == 1420:
            self.assertEqual(location(p, P), (5049, 547))
            children = [d for d in range(0x1928, 0x1D08, 32) if p.byte(d) and p.word(d+10) == 0x801B]
            self.assertEqual(children, [0x1968, *range(0x19E8, 0x1AC8, 32)])
        if t in (1514, 1515):
            self.assertEqual(location(p, P), (5093, 465) if t == 1514 else (5095, 466))

    def _ship(self, p, t, pcs):
        if t == 1232:
            self.assertEqual((p.word(I), p.word(I+10), p.word(I+12), location(p, I)),
                             (1, 12, 0xFAC0, (4912, 464)))
        if t in (1233, 1234):
            self.assertEqual((p.word(A+1), p.word(A+10), location(p, A)), (2, 40, (5472, 392 if t == 1233 else 391)))
            for i, slot in enumerate(range(0x0EA8, 0x1028, 64)):
                if t == 1233:
                    self.assertEqual(p.word(slot), 0)
                    continue
                self.assertEqual((p.byte(slot+10), p.byte(slot+11)), (75, 5-i))
                self.assertEqual(location(p, slot), (5546 - 16*i, 423) if i < 3 else (5562 - 16*(i-3), 403))
        if t >= 1531:
            hidden = 1532 <= t <= 1568 or 2218 <= t <= 2235
            self.assertEqual(p.byte(0xC0), 0x15 if hidden else 0x17, t)
            self.assertLess(pcs.index(0x80D55D), pcs.index(0x80DEF1))
            self.assertLess(pcs.index(0x80DEF1), pcs.index(0x81F483))
        if 1569 <= t < 2218:
            self.assertEqual((p.byte(I+2), p.byte(0x1E89)), (0, 12), t)
            self._anchor(p)
        if t in (2217, 2218):
            self.assertEqual(location(p, P), (5903, 639) if t == 2217 else (5904, 639))
        if 2218 <= t <= 2235:
            self.assertEqual((p.byte(I+2), p.byte(0x1E89)), (6, 14), t)
            if t < 2234:
                n = 16*(t-2218)
                self.assertEqual(background(p), (3144-n, 559+n))
        if t == 2236:
            self.assertEqual((p.byte(I+2), location(p, P), background(p)), (0, (5931, 636), (2901, 815)))
        if 2310 <= t:
            self.assertEqual((location(p, P), camera(p), background(p)), ((6040, 635), (5912, 511), (2956, 815)))

    def _anchor(self, p):
        x, y = camera(p)
        a, b = location(p, A)
        self.assertEqual(background(p), (2925+x-a, 32+y-b))

    def _without_jump(self, source):
        p = Ocean(source)
        p.allocations = source.allocations
        for t in range(1355, 1568):
            pcs = tick(p, RIGHT, fall=t == 1364)
            if t >= 1532:
                self._boarding(p, t, pcs, False)
        with self.assertRaises(DeathBoundary):
            tick(p, RIGHT)
        self._boarding(p, 1568, p.trace, False)
        self.assertEqual((p.byte(P+39), location(p, P)), (0, (5173, 705)))

    def _boarding(self, p, t, pcs, jump):
        base = 17 if jump else 131
        self.assertEqual((p.word(I+1), p.byte(0xC0)), (0x402, 0x15))
        self.assertIn(0x82EC05, pcs)
        if t == 1532:
            self.assertEqual((location(p, P), camera(p)), ((5120, 487), (4992, 370)) if jump
                             else ((5120, 602), (4992, 484)))
            self.assertEqual(background(p), (2445, base))
            self._anchor(p)
        if 1533 <= t <= 1566:
            page, step = divmod(t-1533, 17)
            self.assertEqual(p.byte(I+3), 4+2*page)
            self.assertEqual(background(p), (2445+256*page, base+256-16*step), t)
            self.assertEqual((p.byte(0x1E89), p.byte(0x1F27)), (6, 6) if step < 16 else (12, 0))
            self.assertEqual(0x80E047 in pcs, step == 0)
        if t == 1567:
            self.assertEqual((p.byte(I+3), background(p)), (8, (2445, base)))
        if t == 1568:
            self.assertIn(0x82EC81, pcs)
            self.assertEqual((p.byte(I+3), background(p)), (10, (2498, 108 if jump else 189)))
            self._anchor(p)

    def _bombs(self, p, t, pcs):
        bomb = 0x0F28 if t < 1887 else 0x0EE8
        start = 1792 if t < 1887 else 1887
        if start <= t <= start+3:
            self.assertEqual((p.byte(bomb), p.byte(bomb+1), p.byte(bomb+2)),
                             ((1, 2, 8), (1, 4, 8), (0, 0, 0), (1, 2, 2))[t-start])
        if t in (1792, 1887):
            self.assertEqual(location(p, bomb), (5514, 604) if t == 1792 else (5530, 582))
        if 1793 <= t <= 1795:
            self.assertEqual((p.word(0x1068+10), location(p, 0x1068)), (0x814A, (5514, 604)))
        if t == 1795:
            self.assertEqual(location(p, P), (5506, 624))
        if t == 1887:
            self.assertEqual(location(p, P), (5539, 583))


if __name__ == "__main__":
    unittest.main()
