"""X2 USA Sole Solar camera admission, fatal response, linked debris and release."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_solar_flight import (
    BODY, PLAYER, SCENE, WEAPON, Watch, clear, counterfire, fork, point, solar, stage,
)
from test_x2_solar_light import advance, aim
from test_x2_solar_slots import EFFECTS


def table(image):
    p = stage(image)
    p.put(0x1FAD, 2)
    p.run(0x00DB74, limit=4000)
    p.run(0x00DB8B, limit=30000)
    return p


def cross(p, event):
    """Move the camera into the marker's column. No vertical strip."""
    x, y = (event.column << 5) - 256, event.y - 112
    for address, value in ((0x1E7A, x-1), (0x1E5D, x), (0x1E7C, y), (0x1E60, y)):
        p.put(address, value, 2)
    p.run(0x00DC50, limit=5000)


def center(p, event, dy):
    """Hold a stationary player at X + 64 and center the camera for the actor visits."""
    x, y = event.x+64, event.y+dy
    aim(p, event.x, event.y, x, y, 0x0D37)
    for address, value in ((0x09F8, 0xA153), (0x09D8, 0x0201), (0x09FA, x), (0x09FC, y)):
        p.put(address, value, 2)
    p.put(0x09FF, 16)
    p.put(0x09E9, 64)

STEM, CHARGE = EFFECTS[:2]


def enter(prefix, event, dy=-64):
    p = fork(prefix)
    cross(p, event)
    center(p, event, dy)
    return p


def charged(p):
    for t in range(143):
        advance(p, t)
    return p


def fire(p, image):
    counterfire(p, image, 0, 4)
    p.d = PLAYER
    p.run(0x08B711, limit=5000)
    if 0x08B737 not in p.trace or p.byte(WEAPON+10) != 3:
        raise AssertionError("Expected a charged buster")


def early(p, t):
    clear(p, t)
    p.run(0x00CEAB, stop={0x00CF10}, limit=17000)


def late(p):
    p.run(0x00D008, limit=18000)


def pressure(p, vacancies):
    for a in EFFECTS[1+vacancies:]:
        if p.word(a):
            raise AssertionError("Expected an available effect slot")
        p.put(a+1, 2)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SolarDescentTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_each_real_column_claims_its_row_once(self):
        events = solar(self.image)
        prefix = table(self.image)
        self.assertEqual([e.index for e in events], [10, 11, 14, 19, 84, 86, 88])
        for e in events:
            with self.subTest(event=e.address):
                p = fork(prefix)
                ptr = 0x7EFA02 + 5*e.index
                self.assertEqual((p.byte(ptr), p.word(ptr+1), p.word(ptr+3)), (0, e.y, e.address & 65535))
                cross(p, e)
                self.assertEqual((p.trace.count(0x00DCE9), p.byte(ptr)), (1, 1))
                self.assertLess(p.trace.index(0x00DD60), p.trace.index(0x00DD92))
                # The stage column at X=4736 also places $21 first, at (4752,296).
                s = BODY + (64 if e.index == 86 else 0)
                self.assertEqual((p.word(s), p.byte(s+10), p.byte(s+11), *point(p, s), p.word(s+12)),
                                 (1, 26, e.parameter, e.x, e.y, ptr & 65535))
                if e.index == 86:
                    self.assertEqual((p.word(BODY+10), *point(p, BODY)), (0x121, 4752, 296))
                cross(p, e)
                self.assertNotIn(0x00DD51, p.trace)

    def test_first_charge_hit_without_placement_or_hp_injection(self):
        prefix = table(self.image)
        seeker, beam = solar(self.image)[:2]
        for e in (seeker, beam):
            with self.subTest(event=e.address):
                p = charged(enter(prefix, e))
                y = e.y-64
                self.assertEqual((p.word(BODY+2), p.word(BODY+8), p.word(BODY+51), p.word(BODY+53)),
                                 (0x0204, y, STEM, CHARGE))
                if e is seeker:
                    self._camera(p, e)
                    self._underneath(p, e)
                    self._alternate(p)
                fire(p, self.image)
                calls = []

                def observe(pc):
                    if pc == 0x08DAD4:
                        calls.append((t, p.d, p.x, (p.db << 16) + 0xF3A4 + p.y,
                                      p.byte(p.d+39), p.m, p.ix, point(p, p.x)))
                p.trace = Watch(observe)
                for t in range(143, 155):
                    early(p, t)
                    if t == 154:
                        self.assertIn(0x07AE94, p.trace)
                    late(p)
                p.trace = list(p.trace)
                self.assertEqual(calls, [(154, BODY, WEAPON, 0x06F4CB, 8, 8, 16, (e.x+24, y+6))])
                self.assertEqual((p.byte(0x06F4CB), p.word(BODY), p.word(BODY+2), p.byte(BODY+39)),
                                 (8, 0x0401, 0x0200, 128))
                base = 0xAF if e.parameter else 0xAE
                self.assertEqual((p.byte(BODY+30), p.byte(CHARGE+10), p.word(0x09D6)), (base, 16, 0x0D37))
                if e is seeker:
                    self._width(p, e, beam)
                early(p, 155)
                self.assertEqual((p.word(STEM+10), p.word(CHARGE), p.word(CHARGE+2), p.word(BODY+53),
                                  p.word(BODY+59), p.word(BODY+2)), (0x1D10, 0, 0, CHARGE, 4, 2))
                self.assertIn(0x07B239, p.trace)
                late(p)
                self.assertEqual(p.word(STEM+10), 16)
                self.assertLess(p.trace.index(0x03EB9E), p.trace.index(0x03EBA2))
                if e is seeker:
                    for space in range(7):
                        q = fork(p)
                        pressure(q, space)
                        self._burst(q, base, space)
                self._burst(p, base, 39)
                self._descent(p, e)

    def _burst(self, p, base, space):
        calls = []

        def observe(pc):
            if pc == 0x00851E:
                calls.append((p.d, p.a & 255))
        p.trace = Watch(observe)
        early(p, 156)
        p.trace = list(p.trace)
        self.assertEqual(calls, [(BODY, 35)])
        count = min(5, space)
        self.assertEqual((p.trace.count(0x00DA97), p.trace.count(0x07B251), p.trace.count(0x08E0C9)),
                         (6, count, int(space >= 6)))
        self.assertEqual((p.word(BODY+28), p.word(BODY+59), p.word(BODY+2)), (0xFF00, 64, 4))
        self.assertEqual(p.word(0x09D6), 0x0D37)
        active = [s for s in EFFECTS[1:] if p.byte(s)]
        self.assertEqual(active, list(EFFECTS[1:1+min(6, space)]))
        for i, s in enumerate(active):
            self.assertEqual((p.word(s), p.word(s+10), point(p, s)),
                             (1, (base+4-i)*256+43 if i < 5 else 0x0502, point(p, BODY)))
            if i < 5:
                self.assertEqual((p.word(s+12), p.byte(s+17), p.byte(s+24)),
                                 (0, p.byte(BODY+17) & 241, p.byte(BODY+24)))
        late(p)
        self.assertEqual([pc for pc in p.trace if pc in (0x01F0C5, 0x01F0D2)], [0x01F0C5, 0x01F0D2]*count)
        self.assertEqual(p.word(0x09D6), (0x0D37, 0x76D4, 0x2C64, 0x917A, 0x1C4A, 0xFD9B)[count])
        self.assertEqual([(p.word(s+26), p.word(s+28)) for s in active[:5]],
                         [(512, 1408), (0xFD80, 1408), (0xFD80, 1152), (512, 1152), (512, 1152)][:count])

    def _descent(self, p, e):
        ptr = 0x7EFA02+5*e.index
        for step in range(1, 65):
            saved = point(p, CHARGE)
            fractions = p.byte(CHARGE+4), p.byte(CHARGE+7)
            early(p, 156+step)
            y = e.y-64+step
            self.assertEqual((p.word(BODY+8), p.byte(BODY+59)), (y, 64-step))
            self.assertEqual((p.byte(CHARGE+4), p.byte(CHARGE+7)), fractions)
            if step == 64:
                self.assertNotIn(0x07B357, p.trace)
                self.assertEqual((point(p, CHARGE), p.word(CHARGE), p.word(STEM), p.word(BODY)),
                                 (saved, 0, 0, 0))
                self.assertEqual([p.word(s) for s in EFFECTS[2:6]], [0x0101]*4)
                order = (0x07B2B6, 0x08DFF5, 0x08CB42, 0x08E035, 0x07B2CE, 0x00DB5C)
                self.assertEqual([pc for pc in p.trace if pc in order], list(order))
                self.assertEqual((p.word(0x09D6), p.byte(ptr)), (0xF893, 1))
                cross(p, e)
                self.assertNotIn(0x00DD51, p.trace)
                # A full table rebuild reopens a normal occupied marker.
                p.run(0x00DB8B, limit=30000)
                self.assertEqual(p.byte(ptr), 0)
                cross(p, e)
                self.assertEqual((p.word(BODY), p.word(BODY+12)), (1, ptr & 65535))
                return
            self.assertEqual((point(p, STEM), point(p, CHARGE)), ((e.x, y+32), (e.x, y)))
            self.assertEqual((p.byte(CHARGE+10), p.word(BODY+53)), (43, CHARGE))
            self.assertIn(0x07B374, p.trace)
            late(p)
            if step in (1, 2, 63):
                self.assertEqual((*point(p, CHARGE), p.byte(CHARGE+7)),
                                 (e.x+2, e.y+{1: -69, 2: -67, 63: 5}[step], {1: 176, 2: 144, 63: 128}[step]))

    def _camera(self, prefix, e):
        ptr = 0x7EFA02+5*e.index
        x, y = point(prefix, BODY)
        for dx, dy in [(a, 0) for a in (-65, -64, 319, 320)] + [(0, b) for b in (-65, -64, 287, 288)]:
            p = fork(prefix)
            p.put(0x1E5D, x-dx, 2)
            p.put(0x1E60, y-dy, 2)
            advance(p, 143)
            inside = -64 <= dx < 320 and -64 <= dy < 288
            self.assertEqual((p.word(BODY), p.word(BODY+2), p.byte(ptr)),
                             (0x0201, 0x0204, 1) if inside else (0x0401, 0x0208, 1))
            if inside:
                continue
            self.assertEqual(p.byte(BODY+39), 8)
            if dx == -65:
                self._range_drop(p, e)
            early(p, 144)
            self.assertEqual([p.word(s) for s in (BODY, STEM, CHARGE)], [0, 0, 0])
            order = (0x07B225, 0x07B247, 0x07B29C, 0x07B2A8, 0x08DFF5, 0x08CB42, 0x08E035,
                     0x07B2CA, 0x00DB4B, 0x00DB58, 0x00DB5C)
            self.assertEqual([pc for pc in p.trace if pc in order], list(order[3:]))
            self.assertEqual((p.byte(ptr), p.word(0x09D6)), (0, 0x275E))
            cross(p, e)
            self.assertIn(0x00DD60, p.trace)
            self.assertEqual((p.word(BODY), p.word(BODY+12), p.byte(ptr)), (1, ptr & 65535, 1))

    def _range_drop(self, prefix, e):
        self.assertEqual(tuple(prefix.byte(0x06B0AE+i) for i in range(8)), (220, 0, 0, 24, 12, 0, 0, 0))
        # An unlinked copy can leave without reopening this marker.
        q = fork(prefix)
        q.put(BODY+12, 0, 2)
        early(q, 144)
        self.assertIn(0x00DB51, q.trace)
        self.assertNotIn(0x00DB58, q.trace)
        self.assertEqual((q.word(BODY), q.byte(0x7EFA02+5*e.index)), (0, 1))
        for roll, result in ((219, 0), (220, 0x0101), (243, 0x0101), (244, 1), (255, 1)):
            p = fork(prefix)
            p.put(0x09D6, roll-2, 2)
            early(p, 144)
            self.assertEqual((p.word(0x09D6), p.word(0x1522)), (512+roll, result))
            if result:
                self.assertEqual((p.word(0x1518), point(p, 0x1518)), (1, (e.x, e.y-64)))
                self.assertLess(p.trace.index(0x08DFCB), p.trace.index(0x00DB58))
            self.assertEqual(p.byte(0x7EFA02+5*e.index), 0)

    def _alternate(self, prefix):
        # Force the scheduler flag. Positive, hidden, and negative active headers are independent controls.
        for flag, visible in ((1, 1), (1, 0), (129, 1)):
            p = fork(prefix)
            p.put(0x1F27, 1)
            p.put(BODY, flag)
            p.put(BODY+14, 128*visible+1)
            p.put(BODY+34, 123, 2)
            early(p, 143)
            self.assertIn(0x00D1E3, p.trace)
            self.assertNotIn(0x00D211, p.trace)
            self.assertEqual(p.word(BODY+34), 123)
            self.assertEqual(0x00D1FA in p.trace, flag == 1 and visible)
            self.assertEqual(0x00D1F1 in p.trace, flag == 129)
            self.assertEqual(p.byte(BODY+60), 6 if flag == 129 else 0)

    def _width(self, prefix, first, second):
        for other in (0, 1):
            p = fork(prefix)
            cross(p, second)
            self.assertEqual(p.word(BODY+64), 1)
            center(p, first, -64)
            p.put(0x1F28, other)
            reads = []

            def watch(pc):
                if pc in (0x00D1D0, 0x00D1FE) and p.d <= BODY+64:
                    reads.append((pc, p.d, p.m, p.ix))

            p.trace = Watch(watch)
            early(p, 155)
            self.assertEqual(reads, [(0x00D1D0, BODY, 16, 16)]
                             + ([(0x00D1FE, BODY, 16, 16), (0x00D1FE, BODY+64, 8, 8)] if other else [])
                             + [(0x00D1D0, BODY+64, 8, 8)])
            self.assertEqual(p.word(BODY+64), 1 if other else 0x0201)

    def _underneath(self, prefix, e):
        # The plant sets +$2C bit 7 before calling. Test a clear bit separately at the shared helper.
        for normal, floor in ((True, 4), (False, 0), (False, 4)):
            p = fork(prefix)
            y = e.y-64+19
            for a in (0x09DD, 0x09FA):
                p.put(a, e.x, 2)
            for a in (0x09E0, 0x09FC):
                p.put(a, y, 2)
            p.d = BODY
            p.put(BODY+44, 0)
            p.put(PLAYER+43, floor)
            p.run(0x07B3AE if normal else 0x08CC7F, limit=4000)
            self.assertEqual((p.word(PLAYER+8), p.byte(PLAYER+44)), (y+3, 8))
            self.assertEqual(0x08CD04 in p.trace, not normal)
            lethal = not normal and floor == 4
            self.assertEqual(0x08DBE4 in p.trace, lethal)
            self.assertEqual(p.word(PLAYER+38), 0x807F if lethal else 0x1000)

    def test_missing_stem_under_a_full_effect_pool(self):
        e = solar(self.image)[0]
        p = enter(table(self.image), e, 0)
        for slot in EFFECTS:
            p.put(slot+1, 2)
        for t in range(2):
            advance(p, t)
        self.assertEqual((p.word(BODY+51), p.word(BODY+53), p.word(BODY+2)), (0, 0, 0))
        q = fork(p)
        q.put(0x1E5D, 0, 2)
        advance(q, 2)
        early(q, 3)
        self.assertEqual([(a, b) for a, b in q.writes if 0x060000 <= a < 0x060004],
                         [(0x060000+i, 0) for i in range(4)])
        self.assertEqual(q.byte(0x7EFA02+5*e.index), 0)
        fire(p, self.image)
        for t in range(2, 18):
            early(p, t)
            if 0x07B225 in p.trace:
                self.assertEqual((p.word(BODY+51), p.word(BODY+53), p.byte(BODY+39)), (0, 0, 128))
                self.assertIn((0x06000B, 29), p.writes)
                self.assertNotIn(0x07B236, p.trace)
                return
            late(p)
        self.fail("Missing unlinked retirement")

    def test_follow_lower_guard_and_alignment_in_both_modes(self):
        prefix = table(self.image)
        for e in solar(self.image)[:2]:
            p = enter(prefix, e, 32)
            # Hold light 0 through latching. Reduce the seeker's live charge rate after that.
            wait, turn, ready = (399, 400, 433) if e.parameter else (285, 292, 309)
            branch = 0x07B0F2 if e.parameter else 0x07B042
            stalled = 273 if e.parameter else 265
            for t in range(ready+1):
                if t == 143 and e.parameter:
                    p.put(SCENE, 2)
                if t == turn:
                    p.put(0x09E0, e.y-64, 2)
                clear(p, t)
                p.run(0x00D1C1, limit=4000)
                self.assertEqual(branch in p.trace, wait <= t < ready, t)
                if t == stalled-1:
                    self.assertEqual(p.word(BODY+8), e.y+1)
                    self.assertNotIn(0x07B386, p.trace)
                if stalled <= t < turn:
                    self.assertEqual((p.word(BODY+8), p.word(BODY+28)), (e.y+1, 0))
                    self.assertEqual(0x07B386 in p.trace, t != wait-1)
                if t == ready-1:
                    self.assertEqual(p.word(BODY+8), e.y-16)
            self.assertEqual((p.word(BODY+2), p.word(BODY+8), p.byte(BODY+7)),
                             (0x0208, e.y-16, 128) if e.parameter else (0x0206, e.y-16, 0))


if __name__ == "__main__":
    unittest.main()
