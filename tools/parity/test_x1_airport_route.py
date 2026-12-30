"""A16–A17. Stage 05 from checkpoint one to contact and Storm Eagle.

Use the player, retained records, terrain, input and camera windows of
the cave and Sky Claw controls. After READY only supply controller words
and consume the work lists. The last branch varies only the job status.
Interrupts and presentation remain outside these CPU windows. Run this
file with --replay to check the optional long route.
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


DECK, OTHER = 0x0E68, 0x0EA8
FIRST, MIDDLE, LAST = 0x1628, 0x1658, 0x1688
POINT = 0x7E1F81
DOWN = 0x0400
FALLS = (
    340, 362, 384, 406, 428, 450, 472, 493, 536, 686, 921, 1259, 1306, 1328, 1350,
    1385, 1904, 1967, 2021, 2074, 2625,
)
DAMAGE = {
    688: (OTHER, 0xD2E8, 2), 1057: (0x0F28, 0xCD52, 1),
    2330: (0x1428, 0xD3ED, 2), 2442: (0x1428, 0xD3ED, 2),
}
JUMPS = (
    (514, 540), (664, 694), (1237, 1269), (1882, 1914), (1945, 1977),
    (1999, 2031), (2052, 2084),
)


def buttons(t):
    held = RIGHT | (SHOT if 501 <= t < 2582 and t % 12 == 2 else 0)
    if (321 <= t <= 492 and (t-321) % 22 < 19
            or 1287 <= t <= 1384 and (t-1287) % 22 < 19
            or any(a <= t <= b for a, b in JUMPS)):
        held |= JUMP
    return held


def camera(p):
    return p.word(0x1E4D), p.word(0x1E50)


class Unresolved(dict):
    """Require a fresh checkpoint write before any read through any alias."""

    def get(self, key, default=None):
        if key == POINT and key not in self:
            raise ValueError("Unresolved checkpoint read")
        return super().get(key, default)

    def copy(self):
        return dict(self) if POINT in self else Unresolved(self)


class Airport(Passage):
    allocations = 0

    def byte(self, address):
        if address & 65535 == 0x1F9D and self._address(address) == 0x7E1F9D:
            # Drop landing reads only the sign. At most one new request
            # in this window plus the earlier ones leaves it clear.
            if self.trace[-1] != 0x82E416 or self.allocations >= 127:
                raise ValueError("Unexpected effect counter reader")
            return CaptureWindow.byte(self, address)
        return super().byte(address)

    def _pull(self, bits):
        # The CPU itself pulls the local return before the tail release.
        # Match the discarded return only in the probe's call bookkeeping.
        site = self.trace[-1]
        if site in (0x80D77B, 0x80D77C):
            # On a full output list the CPU removes two local return
            # addresses. Verify each PLX before forgetting its JSR.
            caller = 0x800000 | ((self.word(self.s+1)-2) & 65535)
            if ((bits, self.m, self.ix) != (16, 8, 16) or self.frames[-1] != ("RTS", self.s)
                    or caller not in self.trace or caller not in (
                        (0x80D605, 0x80D61C, 0x80D633, 0x80D64B, 0x80D662, 0x80D679,
                         0x80D68E, 0x80D69E, 0x80D6AE, 0x80D6B9) if site == 0x80D77B else
                        (0x80D598, 0x80D59B, 0x80D59E, 0x80D5A1))):
                raise ValueError("Unexpected output pass return")
            self.frames.pop()
        if site in (0x87EEBB, 0x81EDB9, 0x81EC91):
            expected = (16, 0xEE86) if site == 0x87EEBB else (8, 0xEC44)
            if ((bits, self.word(self.s+1)) != expected
                    or self.frames[-2:] != [("RTL", self.s+2), ("RTS", self.s)]):
                raise ValueError("Unexpected platform or gate return")
            self.frames.pop()
        return super()._pull(bits)

    def run(self, start, *, stop=(), hooks=None, limit=1000):
        def release(owner):
            # Stop the restore prefix at its external read. The separate
            # caller segment gets no answer and cannot use a checkpoint
            # value until the boarding actor publishes its own selection.
            site = owner.trace[-1]
            if (site, owner.d, owner.m, owner.ix, owner.s) != (0x81ED2A, LAST, 8, 8, 0x1F1):
                raise ValueError("Unexpected release caller")
            q = CaptureWindow(owner, share=True)
            q.run(0x849FAD, stop=(0x849FBF,), limit=80)
            if q.pc != 0x849FBF or q.s != owner.s or q.frames:
                raise ValueError("Unexpected release prefix")
            self.restore = site, q.word(0xBA6), q.byte(P+2)
            owner._ram = Unresolved(owner._ram)
            owner._ram.pop(POINT, None)

        def request(owner):
            # Observe just these request callers. No device readback.
            if owner.d != OTHER or (owner.m, owner.ix) != (8, 8):
                raise ValueError("Unexpected request source")
            self.requests.append(owner.trace[-1])

        if start == 0x809976:
            self.effect = self.restore = None
            self.requests = []
        calls = {**(hooks or {}), 0x849FAD: release, 0x8087A2: request}
        super().run(start, stop=stop, hooks=calls, limit=limit)
        self.allocations += self.trace.count(0x84A484)


def backward(t):
    if t <= 1928:
        return RIGHT | (SHOT if t % 12 == 2 else 0) | (JUMP if t <= 1908 else 0)
    if t <= 2045:
        return LEFT | (JUMP if t <= 1961 or 1969 <= t <= 2020 and (t-1969) % 22 < 19 else 0)
    return RIGHT | (JUMP if 2094 <= t <= 2126 or 2157 <= t <= 2189 else 0)


def upper(p, t):
    if t < 2680:
        return RIGHT if p.word(P+5) < 6362 else 0
    if t <= 2909 or 3051 <= t <= 3064:
        return LEFT
    if 3065 <= t <= 3112:
        return DOWN
    return RIGHT if 3113 <= t <= 3270 else 0


def lower(t):
    if t <= 2684:
        return RIGHT
    held = LEFT if 2706 <= t <= 2829 else 0
    if 2701 <= t <= 2727 or 2796 <= t <= 2829:
        held |= JUMP
    return held


# slot, placement, X, Y, retained Y subpixel, claim, top, takeoff, release
SUPPORTS = (
    (FIRST, 94, 5440, 288, 0xDC, 1858, 1934, 1945, 1981),
    (MIDDLE, 95, 5504, 272, 0, 1901, 1983, 1999, 2030),
    (LAST, 96, 5584, 272, 0, 1945, 2041, 2052, 2088),
)


def marker(index):
    return 0x7EFA02 + 5*index


def check_marker(test, p, slot, index, selector, param, x, y):
    test.assertEqual((p.word(slot), p.word(slot+10), p.word(slot+12), location(p, slot), p.byte(marker(index))),
                     (1, selector + param*256, marker(index) & 65535, (x, y), 1), index)


class RouteChecks(unittest.TestCase):
    def _support(self, p, pcs, t, slot, index, x, y, fraction, claim, contact, takeoff, release):
        if t == claim:
            check_marker(self, p, slot, index, 16, 0, x, y)
        active = claim <= t < release
        self.assertEqual(p.byte(marker(index)), int(active), (t, index))
        if not active and t != release:
            return
        phase = 0 if t == claim else 2 if t <= contact else 4
        self.assertEqual(p.word(slot), 1 + 256*phase if active else 0, (t, index))
        self.assertEqual(p.byte(slot+44), int(contact <= t < takeoff), (t, index))
        n = max(0, t-contact-17)
        fixed = y*256 + fraction + 32*n*(n+1)
        self.assertEqual((p.word(slot+5), p.word(slot+8), p.byte(slot+7)), (x, fixed//256, fixed % 256), t)
        if t > contact:
            self.assertEqual((p.byte(slot+11), p.word(slot+28)), (max(0, contact+17-t), (-64*n) & 65535), t)
        if t == contact:
            self.assertEqual((p.word(P+8), p.byte(P+44) & 4), (y-23, 4))
            self.assertIn(0x84ABF0, pcs)
        if t == contact+1:
            self.assertIn(0x87EF06, pcs)
        if t == release:
            self.assertEqual((n, fixed//256-camera(p)[1]), (30, 289 if index == 95 else 290))
            self.assertLess(pcs.index(0x87EEA3), pcs.index(0x828394, pcs.index(0x87EEA3)))

    def _approach(self, p, pcs, t):
        if t in (300, 500, 1200, 1500, 1875, 2650):
            self.assertEqual((location(p, P), camera(p)), {
                300: ((3485, 655), (3357, 527)), 500: ((3520, 311), (3392, 206)),
                1200: ((4452, 303), (4324, 175)), 1500: ((4787, 207), (4659, 79)),
                1875: ((5338, 207), (5210, 79)), 2650: ((6349, 239), (6221, 111)),
            }[t])
        if t == 500:
            check_marker(self, p, FIRST, 63, 4, 0x80, 3663, 195)
        if t == 600:
            self.assertEqual((location(p, FIRST), p.byte(FIRST+7)), ((3663, 184), 0xDC))
        if 800 <= t <= 1857:
            self.assertEqual((p.word(FIRST), p.byte(FIRST+7)), (0, 0xDC), t)
        if 1857 <= t <= 2139:
            for support in SUPPORTS:
                self._support(p, pcs, t, *support)
        if t == 1988:
            check_marker(self, p, DECK, 97, 0x48, 0, 5632, 208)
        if t >= 1989:
            self.assertEqual((p.word(DECK+1), location(p, DECK)), (2, (6208, 352)), t)
        if t >= 1858:
            self.assertEqual(p.byte(0x1F45), 0 if t <= 2130 else 2, t)
            self.assertEqual(0x83FCEB in pcs, t == 2131, t)
        if t == 2130:
            self.assertEqual(p.word(P+5), 5712)
        if t == 2140:
            check_marker(self, p, FIRST, 96, 16, 0, 5584, 272)
            self.assertEqual(p.byte(FIRST+7), 0x1C)
        if t == 2141:
            self.assertLess(pcs.index(0x87EEBB), pcs.index(0x828394, pcs.index(0x87EEBB)))
            self.assertEqual((p.word(FIRST), p.byte(marker(96))), (0, 0))
        if t == 2291:
            check_marker(self, p, OTHER, 98, 0x50, 0, 6086, 178)
        if t == 2313:
            check_marker(self, p, FIRST, 99, 0x16, 0x16, 6120, 231)
            self.assertEqual(p.byte(FIRST+7), 0x1C)
        if t == 2401:
            check_marker(self, p, OTHER, 100, 0x50, 0, 6190, 178)
        if t == 2642:
            check_marker(self, p, FIRST, 101, 2, 0x80, 6384, 359)
            check_marker(self, p, MIDDLE, 102, 1, 0x80, 6368, 359)

    def _delayed(self, p):
        for t in range(1945, 1952):
            tick(p, buttons(t) & ~JUMP)
        self.assertEqual((p.byte(FIRST+44), p.byte(FIRST+11), p.word(FIRST+8), p.byte(FIRST+7)),
                         (1, 0, 288, 0xDC))
        for jumping in (False, True):
            q = fork(p)
            pcs = tick(q, RIGHT | (JUMP if jumping else 0))
            self.assertEqual(q.before_actor[:3],
                             ((5451, 260), 0x60, 0xBC) if jumping else ((5451, 265), 0x60, 0xCF))
            self.assertEqual(q.word(P+28), 0x0513 if jumping else 0)
            self.assertEqual((q.word(FIRST+8), q.byte(FIRST+7)), (289, 0x1C))
            self.assertEqual(pcs.count(0x84AB9F), 1)
            self.assertLess(pcs.index(0x84AB9F), pcs.index(0x84ABA4))
            self.assertEqual((location(q, P), q.byte(FIRST+44), q.byte(P+44)),
                             ((5451, 261), 0, 0) if jumping else ((5451, 266), 1, 4))
            pcs = tick(q, RIGHT | (JUMP if jumping else 0))
            self.assertEqual((q.word(P+8), pcs.count(0x84AB9F)), (256, 0) if jumping else (266, 1))

    def _gate(self, p, t, pcs):
        if t == 2745:
            check_marker(self, p, LAST, 99, 0x16, 0x16, 6120, 231)
        if t == 2834:
            self.assertEqual((p.word(P+5), p.word(LAST)), (6140, 0x201))
        if t == 2835:
            self.assertEqual((p.word(LAST+28), p.word(P+26)), (0xFE88, 0xFE88))
            self.assertLess(pcs.index(0x81ECB7), pcs.index(0x81ECE9))
            self.assertLess(pcs.index(0x81ECF1), pcs.index(0x81ECFB))
            self.assertIn(0x81ED01, pcs)
        if 2835 <= t <= 2886:
            self.assertEqual((p.word(LAST), p.byte(P+2), location(p, P)), (0x4FF, 0x18, (6138, 239)), t)
        if t == 2887:
            self.assertIn(0x81ED32, pcs)
        if 2887 <= t <= 2962:
            x = 6138*256 + 0xBC - 116*(t-2887)
            self.assertEqual((p.word(P+5), p.byte(P+4), p.word(P+26)), (*divmod(x, 256), 0xFF8C), t)
            self.assertEqual((p.word(LAST), p.byte(P+2)), (0x6FF, 0x1C) if t < 2962 else (0x8FF, 0x1E))
            self.assertEqual(0x81ED49 in pcs, t != 2887)
        if t == 2962:
            self.assertIn(0x81ED6D, pcs)
        if t in (3050, 3070, 3100, 3110, 3200):
            self.assertEqual((location(p, P), p.word(P+2)), {
                3050: ((6104, 239), 0x0200), 3070: ((6088, 239), 0x0128),
                3100: ((6088, 300), 0x012A), 3110: ((6088, 303), 0x0200),
                3200: ((6210, 351), 0x0208),
            }[t])
        if 2962 <= t < 3046:
            self.assertEqual((p.word(LAST), p.byte(P+2), location(p, P)), (0x8FF, 0x1E, (6104, 239)))
        if t == 3046:
            self.assertLess(pcs.index(0x81ED93), pcs.index(0x81EDB9))
            self.assertEqual((p.word(LAST), p.byte(P+2), p.word(P+26)), (0, 0, 0xFE88))
            self.assertEqual(p.byte(marker(99)), 1)
        if t in (2835, 2887, 3046):
            self.assertEqual(pcs.count(0x849111), 3 if t == 3046 else 6, t)

    def _board(self, p, pcs, t, gate):
        if t == 0:
            self.assertEqual(p.before_actor[:3], ((6212, 356), 0x70, 9) if gate else ((6249, 354), 0x8C, 0x10))
            self.assertEqual(p.word(P+8), 354)
            self.assertLess(pcs.index(0x82D82E), pcs.index(0x87C0E3))
            self.assertLess(pcs.index(0x87C0E3), pcs.index(0x87C0ED))
        self.assertEqual((p.byte(P+2), p.byte(0x1F81), p.byte(0x1F41)), (0x46, 2, 1), t)
        self.assertEqual(p.word(DECK+1), 0x202 if t < 228 else 0x402)
        self.assertEqual(p.byte(DECK+44), int(t <= 1 or t >= 17))
        self.assertEqual(p.word(DECK+32), 0xD29C if t < 16 else 0xD2A0)
        self.assertEqual(p.byte(P+17) & 16, 16 if t == 0 or t >= 350 else 0)
        x = 6208 - 2*min(80, max(0, t-79))
        y = 352 - min(63, max(0, t-16)) - min(68, max(0, t-159))
        self.assertEqual(location(p, DECK), (x, y))
        dx = 4 if gate else 41 - 2*min(3, max(0, t-76))
        dy = -2 if t == 0 else (0, 5, 9, 13)[min(3, t//4)] if t <= 16 else 14
        self.assertEqual(location(p, P), (x+dx, y-dy), t)
        if t == 17:
            self.assertLess(pcs.index(0x82D86C), pcs.index(0x87C16C))
            self.assertLess(pcs.index(0x87C16C), pcs.index(0x82C726))
        if t == 16:
            self.assertEqual(camera(p)[0], 6084 if gate else 6121)
        if not gate and 77 <= t <= 79:
            self.assertLess(pcs.index(0x82C71A), pcs.index(0x80E115))
            self.assertEqual((camera(p)[0], p.word(P+5), p.byte(P+4)),
                             (5999-2*(t-77), 6247-2*(t-77), 0x8C))
        if t >= 16:
            self.assertEqual((p.word(0x1E5E), p.word(0x1E60)), (5984, 5984))
        if t >= 229:
            self.assertEqual((p.word(0x1E68), p.word(0x1E6E)), (47, 47))
        command = t in range(290, 351, 6)
        self.assertEqual(pcs.count(0x87C1C8), int(command))
        if command:
            self.assertLess(pcs.index(0x87C1C8), pcs.index(0x848000))
            self.assertEqual(p.byte(DECK+52), 11+(t-290)//6)
        self.assertEqual(pcs.count(0x87C1F2), int(t == 410))
        if t >= 410:
            self.assertEqual((p.byte(DECK+3), p.byte(0x1F08), p.word(0x40), p.word(0x42)), (8, 7, 0x101, 0xB0A7))
        if t > 410:
            self.assertIn(0x87C1FA, pcs)
            self.assertNotIn(0x87C200, pcs)
            self.assertEqual(p.word(OTHER), 0)

    def _west(self, p):
        # Leave the first support westward and climb the original wall.
        for t in range(1876, 2197):
            pcs = tick(p, backward(t), fall=t in (1898, 1952, 1988, 2021, 2116, 2179))
            with self.subTest(west=t):
                self.assertEqual(p.byte(P+39), 13)
                self.assertEqual((p.byte(0x1F45), p.byte(0x1F81)), (0, 1))
                if t == 1928:
                    self.assertEqual((p.byte(FIRST+44), p.word(P+8)), (1, 265))
                if t == 1929:
                    self.assertEqual((p.word(P+2), p.byte(FIRST+44), p.word(P+8)), (6, 1, 265))
                if t == 1930:
                    self.assertEqual((p.word(P+2), p.byte(FIRST+44), p.word(P+8)), (0x206, 0, 260))
                if t == 1976:
                    self.assertIn(0x87EEA3, pcs)
                    self.assertEqual((p.word(FIRST), p.byte(FIRST+7), p.byte(marker(94))), (0, 0xDC, 0))
                if t == 2021:
                    self.assertEqual((camera(p)[0], p.word(MIDDLE), p.byte(marker(95))), (5183, 0x201, 1))
                if t == 2022:
                    self.assertIn(0x87EEA3, pcs)
                    self.assertEqual((p.word(MIDDLE), p.byte(marker(95))), (0, 0))
                if t == 2045:
                    self.assertEqual((location(p, P), camera(p)), ((5276, 207), (5148, 79)))
                if t == 2070:
                    check_marker(self, p, FIRST, 94, 16, 0, 5440, 288)
                    self.assertEqual(p.byte(FIRST+7), 0xDC)
                if t == 2113:
                    check_marker(self, p, MIDDLE, 95, 16, 0, 5504, 272)
                if t == 2114:
                    self.assertEqual((p.word(FIRST), p.word(MIDDLE)), (0x201, 0x201))
                if t == 2146:
                    self.assertEqual((p.word(FIRST), p.byte(FIRST+44), p.word(P+8)), (0x201, 1, 265))
                if t == 2147:
                    self.assertEqual((p.word(FIRST), p.byte(FIRST+11)), (0x401, 16))
                if t == 2157:
                    check_marker(self, p, LAST, 96, 16, 0, 5584, 272)
                if t == 2195:
                    self.assertEqual((p.word(MIDDLE), p.byte(MIDDLE+44), p.word(P+8)), (0x201, 1, 249))
                if t == 2196:
                    self.assertEqual((p.word(MIDDLE), p.byte(MIDDLE+11)), (0x401, 16))


    def _idle(self, p, gate):
        # An independent availability condition. No task body or data.
        p.put(0x40, 0, 2)
        for t in range(411, 763):
            pcs = tick(p, 0)
            with self.subTest(gate=gate, idle=t):
                self.assertEqual(p.requests, {411: [0x87D884], 731: [0x87D989]}.get(t, []))
                self.assertEqual((p.byte(OTHER+10), p.byte(P+39)), (0x52, 9))
                self.assertIn(0x87D85C, pcs)
                self.assertEqual(0x87C211 in pcs, t == 412)
                self.assertEqual(0x87D88D in pcs, t == 470)
                self.assertEqual(0x87D8EA in pcs, t == 471)
                self.assertEqual(0x87D95C in pcs, t in range(669, 732, 2))
                self.assertEqual(0x849FFE in pcs, t == 761)
                self.assertEqual(0x87D9B7 in pcs, t == 762)
                if t == 411:
                    self.assertLess(pcs.index(0x87C200), pcs.index(0x87C20B))
                    self.assertLess(pcs.index(0x87C20B), pcs.index(0x87D85C))
                    self.assertEqual(p.word(DECK), 0x401)
                else:
                    self.assertEqual(p.word(DECK), 0)
                if t < 470:
                    self.assertEqual((p.word(OTHER), p.byte(OTHER+52), location(p, OTHER)),
                                     (1, 470-t, (6190, 178)))
                if 471 <= t <= 761:
                    self.assertEqual(location(p, OTHER), (6192, min(196, t-424)))
                if 669 <= t <= 761:
                    self.assertEqual(p.byte(OTHER+39) & 127, min(32, (t-667)//2))
                if t < 761:
                    self.assertEqual((location(p, P), p.byte(P+2)), ((6052 if gate else 6083, 207), 0x46))
                if 731 <= t <= 761:
                    self.assertEqual((p.word(0x1E5E), p.word(0x1E60), p.byte(OTHER+52)), (5632, 6144, 761-t))
                if t == 761:
                    self.assertEqual((p.word(P+2), p.byte(P+110), p.word(OTHER+1)), (0, 0, 4))

    def _side(self, p, gate):
        boarded = 3201 if gate else 2828
        falls = (3182,) if gate else (2670, 2724, 2743, 2810)
        for t in range(2651, boarded+411):
            pcs = tick(p, upper(p, t) if gate else lower(t), fall=t in falls)
            with self.subTest(gate=gate, visit=t):
                self.assertEqual(p.byte(P+39), 9)
                self.assertEqual(p.restore, (0x81ED2A, 0x875B, 4) if gate and t == 2887 else None)
                self.assertFalse(p.requests)
                if gate and 2887 <= t < boarded:
                    self.assertNotIn(POINT, p._ram)
                else:
                    self.assertEqual(p.byte(0x1F81), 1 if t < boarded else 2)
                self.assertEqual(0x87C0E3 in pcs, t == boarded)
                if t < boarded:
                    self.assertEqual(p.word(DECK+1), 2)
                else:
                    self._board(p, pcs, t-boarded, gate)
                if gate:
                    self._gate(p, t, pcs)
                else:
                    self.assertNotIn(0x81ECB7, pcs)
                    self.assertNotIn(0x81ED49, pcs)
                    if t in (2700, 2790):
                        self.assertEqual(location(p, P), (6398, 351) if t == 2700 else (6303, 351))
                        self.assertEqual((p.byte(FIRST), p.byte(MIDDLE)), (1, 1))
        # Leave the job pending in one branch. Use the independent
        # completed-job condition of the READY harness in the other.
        q = fork(p)
        for v in range(411, 414):
            pcs = tick(q, 0)
            self._board(q, pcs, v, gate)
        self._idle(p, gate)


REPLAY = __name__ == "__main__" and sys.argv[1:] == ["--replay"]


@unittest.skipUnless(REPLAY, "Optional long stage 05 check, run this file with --replay")
@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class AirportRoute(RouteChecks):
    def test_both_approaches_from_checkpoint_one(self):
        p = Airport(begin(load_game("X1"), stage=5, point=1))
        q = fork(p, share=True)
        q.p &= ~M
        q.run(0x808077, stop=(0x80807D,), limit=4)
        self.assertEqual((location(p, P), camera(p), p.word(0xBA6)), ((3440, 0), (3312, 0), 0x0D37))
        hp = 16
        print("Checking the approach from checkpoint one", flush=True)
        for t in range(175, 2651):
            pcs = tick(p, buttons(t), fall=t in FALLS, contact=DAMAGE.get(t))
            if t in DAMAGE:
                hp -= DAMAGE[t][2]
            with self.subTest(visit=t):
                self.assertEqual(p.byte(P+39) & 127, hp)
                self.assertEqual(p.byte(0x1F81), 1)
                self.assertIsNone(p.restore)
                self.assertFalse(p.requests)
                self.assertLess(p.allocations, 127)
                self._approach(p, pcs, t)
            if t == 1875:
                west = fork(p)
            if t == 1944:
                self._delayed(fork(p))
        print("Checking the return to the supports", flush=True)
        self._west(west)
        print("Checking the lower approach and encounter", flush=True)
        self._side(fork(p), False)
        print("Checking the gate approach and encounter", flush=True)
        self._side(p, True)


if __name__ == "__main__":
    unittest.main(argv=[sys.argv[0]] if REPLAY else None)
