"""A04. One controlled approach through a live capture and four bolts.

Stage 06 from the READY probe. Align once on the upper corridor before
marker 39 and run the reset seed store. Only raw input and queue consumption
follow. The player, fall and overlap windows are those of the Sky Claw test.
No device response, interrupts, asset transfer or display is modeled.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from native_probe import M
from test_x1_chameleon_axemax import (
    JUMP, LEFT, P, RIGHT, begin, entry, fork, load_game, location, step,
)
from test_x1_sky_claw_capture import CaptureWindow, SHOT, tick


A, T, OTHER, W = 0x0E68, 0x14A8, 0x14E8, 0x1228
SLOTS = (0x1428, 0x1468, T, OTHER)
FALL = (223, 268, 313, 418, 514, 537, 758)
MAP = {596: 4, 604: 5, 612: 6, 731: 0, 739: 1, 747: 2}
SAMPLE = {622: (192, 0xC3FB), 686: (0, 0xA328), 750: (64, 0xBDB1)}
APPROACH = {
    # Player X, Y, camera left, top and action.
    217: (2849, 591, 2721, 512, 4), 239: (2880, 623, 2752, 512, 4),
    284: (2944, 655, 2816, 512, 4), 329: (3009, 687, 2816, 559, 4),
    335: (3015, 687, 2816, 559, 40), 345: (3016, 712, 2816, 567, 42),
    346: (3016, 713, 2816, 575, 42), 373: (3016, 753, 2816, 625, 42),
    383: (3016, 768, 2816, 640, 42), 417: (3016, 816, 2816, 688, 8),
    437: (2998, 863, 2816, 735, 4), 513: (2888, 863, 2816, 735, 8),
    549: (2909, 943, 2816, 768, 4), 595: (2977, 943, 2849, 768, 4),
    681: (3103, 943, 2975, 768, 4), 682: (3104, 943, 2976, 768, 30),
    730: (3104, 943, 3072, 768, 30),
}


def align(image):
    p = begin(image, stage=6)
    for _ in range(175, 216):
        step(p, RIGHT)
    q = fork(p, share=True)
    q.p &= ~M
    q.run(0x808077, stop=(0x80807D,), limit=4)
    entry.layers._camera(p, 2718, 512, 2846)
    for address, value in ((P+8, 591), (P+34, 2846), (P+36, 591),
                           (0x1E56, 0), (0x1E58, 2816), (0x1E5A, 512), (0x1E5C, 512),
                           (0x1E68, 512), (0x1E6E, 512)):
        p.put(address, value, 2)
    return CaptureWindow(p)


def controls(t):
    if t <= 333:
        return RIGHT
    if t <= 425:
        return 0x0400  # down
    if t <= 523:
        return LEFT
    if t <= 727:
        return RIGHT
    if t < 748:
        return 0
    if t == 768:
        return LEFT | JUMP
    return ((RIGHT if t % 2 == 0 else LEFT) | (JUMP if t >= 756 else 0)
            | (SHOT if t in (748, 756, 765) else 0))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class SlimerGoo(unittest.TestCase):
    def test_ladder_to_airborne_grab_two_releases_and_four_bolts(self):
        p = align(load_game("X1"))
        self.assertEqual((p.word(0xBA6), p.word(A)), (0x0D37, 0))
        for t in range(216, 793):
            self._visit(p, t)
        self._bolts(p)

    def _visit(self, p, t):
        if t == 748:
            rest = CaptureWindow(p)
            tick(rest, 0)
            self.assertEqual((rest.byte(T+16), rest.word(W)), (119, 0))
        if t == 756:
            self._ground_jump(CaptureWindow(p))
        if t == 767:
            self._ordinary_zero(CaptureWindow(p))
        pcs = tick(p, controls(t), fall=t in FALL, contact=(T, 0xC2FD, 0) if t == 741 else None)
        self.assertEqual(p.byte(P+39), 16)
        if t in APPROACH:
            self.assertEqual((*location(p, P), p.word(0x1E4D), p.word(0x1E50), p.byte(P+2)), APPROACH[t])
        if t <= 595:
            self._shaft(p, t, pcs)
        if t >= 595:
            self._parent(p, t, pcs)
        if 686 <= t <= 741:
            self._goo(p, t, pcs)
        if 741 <= t <= 747:
            self._attach(p, t, pcs)
        if t >= 748:
            self._hold(p, t, pcs)

    def _shaft(self, p, t, pcs):
        if t in (306, 525):
            self.assertEqual(pcs.count(0x81F708), 2)
            limits = [p.word(i) for i in (0x1E56, 0x1E58, 0x1E5A, 0x1E5C)]
            targets = [p.word(i) for i in (0x1E5E, 0x1E60, 0x1E68, 0x1E6E)]
            if t == 306:
                self.assertEqual((location(p, P), limits), ((2977, 655), [0, 2816, 512, 512]))
                self.assertEqual(targets, [2816, 2816, 512, 768])
            else:
                self.assertEqual((location(p, P), limits), ((2876, 882), [2816, 2816, 512, 768]))
                self.assertEqual(targets, [2816, 5376, 768, 768])
        for marker, when in ((39, 217), (40, 239), (36, 346), (34, 373), (35, 373), (41, 595)):
            self.assertEqual(p.byte(0x7EFA02 + 5 * marker), int(t >= when), marker)
        self.assertEqual((p.byte(0x1E89), p.byte(0x1F27)),
                         (2, 0) if t < 383 else (6, 6) if t < 417 else (12, 0))
        if t in (383, 384, 401, 417):
            self.assertEqual((p.word(0xB8), p.word(0xBA)),
                             {383: (1408, 704), 384: (0, 1280), 401: (256, 1280), 417: (256, 1024)}[t])
        if t == 595:
            self.assertEqual((p.word(A), location(p, A), p.word(A+10), p.word(A+12)),
                             (1, (3126, 929), 3, 0xFACF))
            self.assertEqual([p.word(i) for i in (0x1E56, 0x1E58, 0x1E5A, 0x1E5C)], [2816, 5376, 768, 768])

    def _parent(self, p, t, pcs):
        self.assertEqual(0x848000 in pcs, t in MAP)
        if t in MAP:
            self.assertEqual(p.byte(A+22), MAP[t])
        if t < 621:
            self.assertEqual(p.word(A+32), 0)
            return
        self.assertEqual((p.byte(A+39), p.word(A+32), location(p, A)), (48, 0xC4CB, (3200, 832)))
        self.assertLess(pcs.index(0x84B40E), pcs.index(0x80D56E))
        self.assertEqual((p.word(0xB8), p.word(0xBA), p.word(0x1F2E)),
                         ((p.word(0x1E4D) - 3128) & 65535, p.word(0x1E50) + 280, 0))
        self.assertEqual(0x84B630 in pcs, t in SAMPLE)
        if t in SAMPLE:
            self.assertEqual((p.byte(0xB9C), p.word(0xBA6)), SAMPLE[t])
            self.assertEqual(0x84B638 in pcs, t != 686)
            self.assertEqual((p.byte(A+54), pcs.count(0x84B665)), (48, 4 if t == 686 else 0))
        self.assertEqual(p.byte(A+55), 0 if t < 686 else 4 if t < 792 else 3)
        self.assertEqual(0x84B217 in pcs, t == 682)
        self.assertEqual(0x84B253 in pcs, t == 755)
        if 683 <= t < 755:
            self.assertEqual((p.word(P+2), p.word(A+2)), (0x41E, 0x200 if t < 731 else 0x400))

    def _goo(self, p, t, pcs):
        self.assertEqual(pcs.count(0x83A8BD), 0 if t == 686 else 4)
        if t == 686:
            self.assertIn(0x84B64D, pcs)
            self.assertNotIn(0x84B647, pcs)
        if t in (686, 687):
            for i, slot in enumerate(SLOTS):
                self.assertEqual((p.byte(slot+10), p.byte(slot+11), p.word(slot+12)), (25, 3-i, A))
                if t == 686:
                    self.assertEqual(p.word(slot), 1)
                    self.assertEqual(location(p, slot), ((3220, 812), (3229, 809), (3171, 809), (3180, 812))[i])
                else:
                    self.assertEqual((p.word(slot), p.word(slot+26), p.word(slot+28)),
                                     (0x201, (512, 256, 0xFF00, 0xFE00)[i], 693))
                    self.assertEqual(location(p, slot), ((3222, 809), (3230, 807), (3170, 807), (3178, 809))[i])
        if t == 740:
            self.assertEqual((p.word(T+2), location(p, T), p.byte(T+47)), (0x102, (3118, 921), 2))
            self.assertNotIn(0x83A945, pcs)
        if t == 741:
            self.assertLess(pcs.index(0x849D25), pcs.index(0x83A945))
            self.assertLess(pcs.index(0x83A94F), pcs.index(0x83A952, pcs.index(0x83A94F)))
            self.assertNotIn(0x849D29, pcs)
            self.assertEqual((location(p, T), p.byte(T+47), p.byte(T+52)), ((3117, 925), 2, 64))

    def _attach(self, p, t, pcs):
        self.assertEqual(location(p, P), (3104, 943))
        self.assertEqual((p.byte(P+4), p.byte(P+7), p.byte(P+44)), (200, 0, 8 if t >= 743 else 0))
        self.assertEqual((p.word(T+2), p.word(T+32)), (14 if t == 741 else 12 if t == 747 else 0x10E, 0xC2FD))
        if t >= 742:
            self.assertEqual((p.word(T+5), p.word(T+26)), (3104, 0))
            self.assertEqual((p.word(T+8), p.byte(T+7), p.word(T+28)),
                             (951 if t <= 744 else 952, (4, 68, 196, 132, 132, 132)[t-742],
                              (-64 * min(t - 742, 4)) & 65535))
            self.assertEqual(0x83AB44 in pcs, t != 747)
            self.assertEqual((p.byte(T+43) & 4, p.byte(T+47)), (4, 0) if t >= 746 else (0, 2))

    def _ground_jump(self, start):
        # Jump, hold or release it, then repeat with fresh edges. The slime
        # still owns both coordinates. The screen pose follows X's dispatch.
        for variant in ("hold", "release", "alternate"):
            p = CaptureWindow(start)
            for i in range(13):
                alternating = variant == "alternate"
                jump = i == 0 or variant == "hold" or alternating and i % 2 == 0
                tick(p, JUMP if jump else 0, fall=i == 2 or alternating and i > 2 and i % 2 == 0)
                self.assertEqual((location(p, P), p.byte(P+43) & 4, p.byte(P+44)), ((3104, 943), 4, 8))
                if alternating or i < 2:
                    self.assertEqual((p.word(P+2), p.word(P+28)), (6 if i % 2 == 0 else 8, 1363))
                else:
                    self.assertEqual((p.word(P+2), p.word(P+28)), (0x20A if i < 5 else 0 if i == 5 else 0x200, 0))
                    self.assertEqual(p.byte(P+23), 0x1C if i < 4 else 0x1D if i < 6 else 0)
                self.assertEqual(p.byte(T+16), 66 - i - (5 * (i // 2) if alternating else 0))

    def _hold(self, p, t, pcs):
        self.assertEqual(0x83AA91 in pcs, t <= 770)
        self.assertEqual(p.byte(P+44), 8 if t <= 770 else 0)
        if t < 770:
            self.assertEqual(p.word(T+2), 0x10C)
            self.assertEqual((p.word(T+32), location(p, T)), (0xC307, (3104, 952)))
            self.assertEqual(p.byte(T+16), 6 * (767 - t) if t <= 767 else 1023 - t)
            self.assertEqual(0x83AAAA in pcs, t <= 767)
            self.assertEqual(location(p, P), (3104, 943))
            self.assertEqual((p.byte(P+4), p.byte(P+7)), p.before_actor[1:3])
            # The goo places at 952 minus eight. Terrain realigns to 943.
            self.assertEqual([v for a, v in p.writes if a & 65535 == P+8], [176, 175])
            self.assertLess(pcs.index(0x83AB44), pcs.index(0x8496CA, pcs.index(0x83AB44)))
        if t <= 755:
            self.assertEqual(p.word(W), 0)
            if t == 748:
                self.assertEqual(p.word(P+58), 0x4100)
            if t == 755:
                self.assertLess(pcs.index(0x83AB44), pcs.index(0x84B253))
                self.assertEqual((p.word(P+2), p.word(A+2), p.byte(T+16)), (0, 6, 72))
        if t == 756:
            self.assertEqual((p.word(P+2), p.word(P+28)), (6, 1363))
            self.assertEqual((p.word(W), location(p, W), p.word(W+26)), (0x801, (3120, 940), 1024))
            self.assertEqual((p.byte(T+39), p.byte(OTHER+39)), (4, 0x83))
            self.assertLess(pcs.index(0x83AB44), pcs.index(0x849E7F))
        if t == 757:
            self.assertEqual((p.word(P+2), p.byte(P+94), p.word(W), p.byte(OTHER+39)), (8, 12, 0, 3))
        if 758 <= t <= 767:
            self.assertEqual(p.byte(P+94), 12)
            self.assertEqual((p.word(P+2), p.before_actor[:2]),
                             (0x204, ((3102, 943), 200) if t % 2 else ((3106, 943), 64)))
        if t == 765:
            self.assertEqual((p.word(W), location(p, W), p.word(W+26)), (0x201, (3075, 938), 0xFC00))
        if t == 770:
            self.assertEqual((p.byte(T+16), p.word(T+2), location(p, P)), (248, 16, (3106, 943)))
            self.assertIn(0x83AA9A, pcs)
            self.assertNotIn(0x83AB44, pcs)
        if 771 <= t <= 791:
            self.assertEqual(p.word(T), 0x401 if t == 791 else 0x201)
            self.assertEqual(0x83AB08 in pcs, t == 791)
        if t == 792:
            self.assertIn(0x83AB13, pcs)
            self.assertEqual(p.word(T), 0)

    def _bolts(self, p):
        # Two grid stops followed by two close passes. The previous bolt
        # is still active when the fourth is requested.
        origins = ((925, 0x1428, 3168), (987, 0x1428, 3136),
                   (1036, 0x1428, 3117), (1067, 0x1568, 3116))
        for t in range(793, 1102):
            pcs = tick(p, 0, contact=(0x1568, 0xC2E1, 4) if t == 1070 else None)
            self.assertEqual(p.byte(P+39), 16 if t < 1070 else 12, t)
            self.assertEqual(p.word(0xB8), (p.word(0x1E4D) + 72 - p.word(A+5)) & 65535)
            self.assertEqual(p.word(0xBA), p.word(0x1E50) + 1112 - p.word(A+8))
            self.assertEqual(0x84B1BE in pcs, t in (925, 987))
            self.assertEqual(0x84B1A8 in pcs, t in (1036, 1067))
            self.assertEqual(pcs.count(0x81B49C), sum(0 < t-start <= 34 for start, _, _ in origins))
            for start, slot, x in origins:
                age = t - start
                if age == 0:
                    self.assertEqual((p.word(slot), p.byte(slot+10), location(p, slot)), (1, 24, (x, 867)))
                    self.assertEqual((p.byte(A+3), p.byte(A+22)), (14 if start < 1000 else 12, 15))
                if 1 <= age <= 33:
                    flag = 4 * (age-1) if age <= 9 else 64
                    self.assertEqual((p.word(slot), location(p, slot), p.byte(slot+15)),
                                     (0x101, (x, 867), flag), t)
                    self.assertEqual((p.word(slot+32), p.byte(slot+38), p.byte(slot+48)),
                                     (0xC2D9 + (flag & 63), 4, flag & 64), t)
                if age == 34:
                    self.assertEqual(p.word(slot), 0)
            if t == 1006:
                self.assertEqual((p.byte(A+55), pcs.count(0x84B665)), (4, 4))
                self.assertEqual([p.word(i+10) for i in range(0x1468, 0x1568, 64)],
                                 [0x319, 0x219, 0x119, 0x19])
            if t == 1070:
                self.assertLess(pcs.index(0x81B4DB), pcs.index(0x849D54))
                self.assertEqual((p.word(P+2), location(p, P)), (14, (3106, 943)))
        self.assertEqual((p.word(P+2), location(p, P)), (0, (3095, 943)))

    def _ordinary_zero(self, p):
        # Same nineteen input events, then six visits with no new bit.
        for t in range(767, 773):
            pcs = tick(p, RIGHT | JUMP)
            self.assertEqual((p.word(P+58), p.byte(T+16)), (0, 772-t))
            self.assertNotIn(0x83AAAA, pcs)
            self.assertEqual(0x83AA9A in pcs, t == 772)
            self.assertEqual(0x83AB44 in pcs, t < 772)
        self.assertEqual((p.word(T+2), location(p, P)), (16, (3106, 943)))


if __name__ == "__main__":
    unittest.main()
