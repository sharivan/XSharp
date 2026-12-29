"""B167. Separate X3 scan rejection, zero debit, reflection and target lock."""

from functools import cache
import os
import unittest

from native_probe import M, X, V, Probe
from test_x3_b167_fang import BODY, W, pair, read_cells

SECOND = W + 0x40


@cache
def pre_scan(charged):
    p = pair(charged)
    p.d = 0
    p.run(0x00D992, stop=(0x00D9CB,), limit=22000)
    if p.pc != 0x00D9CB or p.word(W + 32) != (0xBAEE if charged else 0xBA32):
        raise ValueError("Missing live drill")
    return p


def fixture(charged=False):
    # The contact paths use bank 06 and low WRAM. Keep a fresh stack,
    # instruction history and port state for each independent run.
    base = pre_scan(charged)
    p = Probe(base.image, db=6, d=BODY)
    p._ram.update(base._ram)
    return p


def scan(p):
    p.d = BODY
    p._status(M | X)
    return read_cells(p, lambda: p.run(0x04CB74, limit=5000))


def duplicate(p):
    for i in range(64):
        p.put(SECOND + i, p.byte(W + i))


def result(p):
    return p.a & 255, bool(p.p & V)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class SharedScanner(unittest.TestCase):
    def test_receiver_gate_is_separate_from_the_display_of_the_weapon(self):
        for hp, display, hold in ((0, 1, 0), (12, 0, 0), (12, 1, 1), (12, 1, 0), (12, 0x80, 0)):
            with self.subTest(hp=hp, display=display, hold=hold):
                p = fixture()
                p.put(BODY + 39, 128 + hp)
                p.put(BODY + 14, display)
                p.put(BODY + 48, hold)
                p.put(W + 14, 0)
                entered = bool(hp and display and not hold)
                self.assertEqual(len(scan(p)), int(entered))
                self.assertEqual(0x04CB86 in p.trace, entered)
                self.assertEqual(p.byte(BODY + 39), 138 if entered else hp)
                self.assertEqual(result(p), (int(entered), False))
                self.assertEqual(p.byte(W + 1), 8 if entered else 2)

    def test_zero_response_uses_the_survival_path_despite_returning_zero(self):
        for charged, address in ((False, 0x06E64F), (True, 0x06E658)):
            p = fixture(charged)
            duplicate(p)
            p.put(BODY + 40, 1)
            cells = scan(p)
            self.assertEqual([(c.weapon, c.cell, c.response) for c in cells], [(W, address, 0)])
            self.assertEqual(result(p), (0, False))
            self.assertEqual((p.byte(BODY + 39), p.byte(BODY + 1), p.byte(BODY + 48)), (140, 10, 16))
            self.assertEqual((p.byte(W + 1), p.byte(W + 48), p.word(W + 56)), (8, 1, BODY))
            self.assertEqual((p.byte(SECOND + 1), p.byte(SECOND + 48)), (2, 0))
            points = (0x04CF24, 0x04CF3D, 0x04CF57, 0x04CF91, 0x04CFA1)
            self.assertEqual(tuple(pc for pc in p.trace if pc in points), points)
            self.assertEqual(scan(p), [])
            self.assertEqual((p.byte(BODY + 39), p.byte(BODY + 48)), (12, 16))

    def test_reflection_and_the_triad_exception(self):
        for column, charged in ((0x0E, False), (0x17, True), (0x12, False)):
            p = fixture(charged)
            duplicate(p)
            p.put(BODY + 40, 13)
            p.put(W + 10, column)
            cells = scan(p)
            self.assertEqual([(c.weapon, c.cell, c.response) for c in cells], [(W, 0x06E667 + column, 0x80)])
            self.assertEqual(result(p), (0, True))
            self.assertEqual((p.byte(BODY + 39), p.byte(BODY + 1), p.byte(BODY + 48)), (12, 2, 0))
            self.assertEqual((p.byte(W + 1), p.byte(W + 2), p.byte(W + 48)), (4, 0, int(column != 0x12)))
            self.assertEqual((p.byte(SECOND + 1), p.byte(SECOND + 48)), (2, 0))
            self.assertIn(0x04CFEC, p.trace)
            self.assertEqual(0x04CFFE in p.trace, column != 0x12)
            self.assertNotIn(0x04CF3D, p.trace)
            self.assertEqual([c.weapon for c in scan(p)], [W if column == 0x12 else SECOND])

    def test_reflected_drill_keeps_its_gate_through_the_sixteenth_update(self):
        for charged in (True, False):
            p = fixture(charged)
            p.put(BODY + 40, 13)
            self.assertEqual([c.response for c in scan(p)], [0x80])
            for t in range(17):
                p.d = 0
                p.put(0x09CB, t + 2)
                p.run(0x00DB9F, limit=6000)
                self.assertEqual((p.byte(W + 1), p.byte(W + 2)), (4, 1) if charged else (2, 4))
                self.assertEqual(p.byte(W + 48), 1)
                self.assertEqual(p.byte(W + 39), 255 if charged else 7)
                self.assertNotIn(0x01BEAE, p.trace)
                self.assertNotIn(0x01AC1D, p.trace)
                if t == 0:
                    self.assertIn(0x01BF1B if charged else 0x01AC4A, p.trace)
                    self.assertEqual((p.word(W + 5), p.word(W + 8)), (1981, 1166) if charged else (1948, 1160))
                if t == 16:
                    # Follow the reflected weapon to isolate its gate from distance.
                    p.put(BODY + 5, p.word(W + 5), 2)
                    p.put(BODY + 8, p.word(W + 8), 2)
                    self.assertEqual(scan(p), [])
                    self.assertNotIn(0x04CBAA, p.trace)
                    p.put(W + 48, 0)
                    self.assertEqual([c.response for c in scan(p)], [0x80])

    def test_global_stop_versus_skipping_one_slot(self):
        for first in (0x0C, 0x15, 0x12, 0x0E):
            for state in ("ready", "far", "gate", "empty", "mask"):
                with self.subTest(first=first, state=state):
                    p = fixture()
                    duplicate(p)
                    p.put(W + 10, first)
                    if state == "far":
                        p.put(W + 5, 1700, 2)
                    if state == "gate":
                        p.put(W + 48, 1)
                    if state == "empty":
                        p.put(W, 0)
                    if state == "mask":
                        p.put(BODY + 47, 1)
                    cells = scan(p)
                    if first in (0x0C, 0x15) and state not in ("gate", "empty"):
                        self.assertEqual(cells, [])
                        self.assertNotIn(0x04CBAA, p.trace)
                        self.assertEqual(p.byte(BODY + 39), 12)
                    else:
                        skip = state in ("gate", "empty", "far") or (first == 0x12 and state == "mask")
                        self.assertEqual([c.weapon for c in cells], [SECOND if skip else W])
                        self.assertEqual(p.trace.count(0x04CBAA), 1 + int(state == "far"))


if __name__ == "__main__":
    unittest.main()
