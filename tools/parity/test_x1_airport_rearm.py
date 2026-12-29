"""A16. Independent stage 05 scanner, support, release and return.

Exercise rows 94, 95 and 96 separately so each can acquire the first free
record. Sample the camera, player and initial fraction. Keep the actual
marker claims, collision rectangles, previous position snapshots, support
dispatch and rearm stores. No full scheduler, display or device services.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X, Probe
from test_x1_eagle_scroll import entry, stage_rows


P, SLOT = 0x0BA8, 0x1628
ROWS = (
    (94, 5440, 288, 0xDC, 115),
    (95, 5504, 272, 0, 99),
    (96, 5584, 272, 0, 98),
)


class Support(Probe):
    def _call_stack(self):
        self.frames = []
        return self.frames

    def _pull(self, bits):
        # The rejection discards the local return. Keep the long return.
        if self.trace[-1] == 0x87EEBB:
            if ((bits, self.word(self.s+1)) != (16, 0xEE86)
                    or self.frames != [("RTL", self.s+2), ("RTS", self.s)]):
                raise ValueError("Unexpected state return")
            self.frames.pop()
        return super()._pull(bits)


def setup(image):
    p = Support(image, db=0x86)
    p.put(0x1F7A, 5)
    p.run(0x80DB70, limit=5000)
    p.run(0x80DB87, limit=30000)
    p.put(P+32, 0xA552, 2)
    p.put(P+39, 16)
    return p


def position(p, x, y):
    p.put(P+5, x, 2)
    p.put(P+8, y, 2)


def widths(p):
    p.p |= M | X
    p.x &= 255
    p.y &= 255


def dispatch(p, prior=0, current=0):
    widths(p)
    p.d = SLOT
    p.put(P+43, prior)
    p.put(P+44, current)
    p.put(0xE8, 0)
    p.run(0x80D344, limit=12000)


def ordinate(p):
    return 256 * p.word(SLOT+8) + p.byte(SLOT+7)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class AirportRearm(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X1")
        cls.rows = stage_rows(cls.image)
        cls.base = setup(cls.image)

    def _scan(self, p, index, x, y, fraction, top):
        widths(p)
        left = (x & ~31) - 256
        self.assertEqual(entry._right(p, self.rows, left, top, x-1), [(index, SLOT)])
        link = 0xFA02 + 5*index
        self.assertEqual((p.word(SLOT), p.word(SLOT+10), p.word(SLOT+12), p.byte(0x7E0000+link)),
                         (1, 16, link, 1))
        self.assertEqual((p.word(SLOT+5), ordinate(p)), (x, y*256 + fraction))

    def test_rider_fall_and_repeat_scans(self):
        for index, x, y, fraction, top in ROWS:
            with self.subTest(index=index):
                p = deepcopy(self.base)
                p.put(SLOT+7, fraction)
                self._scan(p, index, x, y, fraction, top)
                position(p, x-1, y-24)
                dispatch(p)
                self.assertEqual((p.byte(SLOT+1), p.byte(SLOT+44)), (2, 0))
                position(p, x-30, y-23)
                for t in range(48):
                    dispatch(p)
                    n = max(0, t-17)
                    fixed = y*256 + fraction + 32*n*(n+1)
                    self.assertEqual(ordinate(p), fixed, t)
                    self.assertEqual(p.word(P+8), fixed//256 - 23, t)
                    self.assertEqual(p.byte(SLOT+44), 1, t)
                    self.assertEqual((p.byte(SLOT+1), p.byte(SLOT+11)),
                                     (2, 0) if not t else (4, max(0, 17-t)) if t < 47 else (0, 0), t)
                    self.assertEqual(0x87EF06 in p.trace, t == 1, t)
                    self.assertEqual(0x87EF11 in p.trace, 2 <= t <= 17, t)
                    self.assertEqual(0x87EF14 in p.trace, n > 0, t)
                    self.assertEqual(0x84AB9F in p.trace, t != 0, t)
                    if t:
                        self.assertEqual(p.word(SLOT+28), (-64*n) & 65535, t)
                    self.assertEqual(0x828394 in p.trace, t == 47, t)
                    self.assertEqual(p.byte(0x7EFA02 + 5*index), int(t != 47), t)
                self.assertLess(p.trace.index(0x84AB9F), p.trace.index(0x87EEA3))
                self.assertLess(p.trace.index(0x828394), p.trace.index(0x82839A))
                self.assertEqual((p.word(SLOT), p.word(SLOT+2)), (0, 0))
                residue = fixed & 255
                self.assertEqual(residue, 0x1C if index == 94 else 0x40)
                self._scan(p, index, x, y, residue, top)
                position(p, x-1, y-24)
                dispatch(p)
                self.assertEqual((p.byte(SLOT+1), p.byte(SLOT+44)), (2, 0))

    def test_equal_and_right_approaches_rearm_the_marker(self):
        for index, x, y, fraction, top in ROWS:
            with self.subTest(index=index):
                p = deepcopy(self.base)
                p.put(SLOT+7, fraction)
                for dx in (0, 1, -1):
                    self._scan(p, index, x, y, fraction, top)
                    position(p, x+dx, y-23)
                    dispatch(p)
                    self.assertEqual((p.s, p.frames, p.db), (0x1FF, [], 0x86))
                    self.assertEqual(0x87EEBB in p.trace, dx >= 0)
                    self.assertEqual(0x87EE90 in p.trace, dx < 0)
                    self.assertEqual(p.byte(0x7EFA02 + 5*index), int(dx < 0))
                    self.assertEqual((p.word(SLOT), p.byte(SLOT+44)), (0x201, 1) if dx < 0 else (0, 0))

    def _waiting(self):
        index, x, y, fraction, top = ROWS[0]
        p = deepcopy(self.base)
        p.put(SLOT+7, fraction)
        self._scan(p, index, x, y, fraction, top)
        position(p, x-1, y-24)
        dispatch(p)
        return p, x, y

    def test_carry_depends_on_flags_before_overlap(self):
        p, x, y = self._waiting()
        position(p, x-1, y-23)
        for _ in range(18):
            dispatch(p)
        self.assertEqual((p.byte(SLOT+1), p.byte(SLOT+11), p.byte(SLOT+44)), (4, 0, 1))
        for upward, prior, current, state, carried in (
            (0x0513, 0, 0, 0, True), (0x0513, 4, 0, 0, False), (0x0513, 0, 4, 0, False),
            (0x0513, 0, 0, 64, True), (0xFFC0, 0, 0, 0, True), (0, 0, 0, 0, True),
        ):
            with self.subTest(upward=upward, prior=prior, current=current, state=state):
                q = deepcopy(p)
                position(q, x+11, y-28)
                q.put(P+4, 0x60)
                q.put(P+7, 0xBC)
                q.put(P+39, 13)
                q.put(P+28, upward, 2)
                q.put(0x0E22, state)
                dispatch(q, prior, current)
                self.assertEqual(0x84AB9F in q.trace, carried)
                self.assertEqual(0x84ABB2 in q.trace, state == 0)
                self.assertEqual((q.word(P+8), q.byte(SLOT+44)), (y-28 + int(carried), 0))
                self.assertEqual((q.word(P+5), q.byte(P+4), q.byte(P+7)), (5451, 0x60, 0xBC))
                self.assertEqual((q.word(SLOT+8), q.byte(SLOT+7)), (289, 0x1C))

    def test_previous_contact_suppresses_only_the_underface_flag(self):
        p, x, y = self._waiting()
        for dy, expected in ((-4, (y-12, 4, 1)), (-3, (y-3, 0, 0))):
            q = deepcopy(p)
            position(q, x, y+dy)
            dispatch(q, prior=4)
            self.assertEqual((q.word(P+8), q.byte(P+44), q.byte(SLOT+44)), expected)

    def test_rectangles_and_ties(self):
        p, x, y = self._waiting()
        for dx, dy, out_x, out_y, mask in (
            (-31, -23, -31, -23, 0), (-30, -23, -30, -23, 4),
            (-29, -22, -29, -23, 4), (-29, -21, -30, -21, 1),
            (-22, -4, -30, -4, 1), (-21, -4, -29, -4, 1),
            (21, -4, 29, -4, 2), (22, -4, 30, -4, 2),
            (29, -21, 30, -21, 2), (29, -22, 29, -23, 4),
            (30, -23, 30, -23, 4), (31, -23, 31, -23, 0),
            (0, -24, 0, -24, 0), (0, -23, 0, -23, 4),
            (0, -16, 0, -23, 4), (0, -15, 0, -23, 4), (0, -14, 0, -22, 4),
            (0, -6, 0, -14, 4), (0, -5, 0, -13, 4), (0, -4, 0, -12, 4), (0, -3, 0, -3, 8),
            (0, 12, 0, 12, 8), (0, 13, 0, 13, 8), (0, 14, 0, 14, 8), (0, 15, 0, 15, 8), (0, 16, 0, 16, 0),
        ):
            with self.subTest(dx=dx, dy=dy):
                q = deepcopy(p)
                position(q, x+dx, y+dy)
                dispatch(q)
                self.assertEqual((q.word(P+5)-x, q.word(P+8)-y, q.byte(P+44), q.byte(SLOT+44)),
                                 (out_x, out_y, mask, int(mask == 4)))


if __name__ == "__main__":
    unittest.main()
