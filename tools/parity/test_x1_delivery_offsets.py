"""X1 USA 1.0 road delivery and the common hit pass.

Initialize a linked chassis through its real allocator. Control the carrier,
camera and player. Only the chassis and explicit pellet births execute, with
no ordinary player input, shell scheduling or effects updates.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import M, X, Probe
from test_x1_bank83_weapons import WEAPON as W, visit
from test_x1_road_readers import A, B, C, D, P, Reads, _select
from test_x1_stage_admission import _clear_lists


def _car(p):
    _select(p, B)
    _clear_lists(p)
    p.run(0x81D541, limit=2000)
    if (p.pc, p.s, p.d, p.db, p.m, p.ix) != (0x82815E, 0x1FF, B, 0x86, 8, 8):
        raise ValueError("Unexpected display exit or register return")


def _linked(image):
    p = Probe(image, d=B, db=0x86)
    for address, value in ((A, 1), (A + 10, 0x1A), (B, 1), (B + 10, 0x11), (B + 11, 0x80),
                           (B + 4, 0x72), (B + 7, 0xC4), (P, 1)):
        p.put(address, value)
    for address, value in ((A + 5, 7000), (A + 8, 320), (B + 5, 7000), (B + 8, 277),
                           (B + 12, A), (P + 5, 7011), (P + 8, 431), (0x1E4D, 6860), (0x1E50, 256)):
        p.put(address, value, 2)
    _car(p)
    if (p.word(B), p.word(B + 51), p.byte(C + 10), p.byte(D + 10), p.word(D + 12),
            p.word(B + 56), p.byte(B + 39), p.byte(B + 40)) != (0xC01, C, 0x12, 0x1B, A, 0xC8DF, 5, 3):
        raise ValueError("Missing shell, clamp or weapon receiver")
    return p


def _shot(p, x, y):
    # A new ordinary pellet in the first slot on each trial. For two hits
    # in adjacent visits the test replaces the previous impact record.
    for i in range(64):
        p.put(W + i, 0)
    p.put(W, 1)
    p.put(P + 5, x - 16, 2)
    p.put(P + 8, y + 3, 2)
    p.put(P + 17, 64)
    p.put(P + 39, 16)
    p.put(P + 53, 1)
    visit(p)
    if (p.word(W), p.word(W + 5), p.word(W + 8), p.word(W + 32)) != (0x201, x, y, 0xBE1D):
        raise ValueError("Unexpected pellet launch")
    _car(p)


def _phase(p):
    return tuple(p.byte(B + offset) for offset in (1, 53, 39, 49, 59, 60))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class DeliveryOffsets(unittest.TestCase):

    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_two_word_tables_on_a_moving_anchor_and_distinct_fractions(self):
        p = _linked(self.image)
        launch = []
        with Reads(p, 0x8581F6, 0x8582C2) as reads:
            for t in range(102):
                # Include reversals and different fractions on each coordinate.
                x, y = 7000 + (7 * t % 51), 320 + (3 * t % 17)
                p.put(A + 4, (5 * t) & 255)
                p.put(A + 7, (7 * t) & 255)
                p.put(A + 5, x, 2)
                p.put(A + 8, y, 2)
                _car(p)
                pc = 0x81DA8C if t < 68 else 0x81DABE
                at = 0x8581F6 + 2 * t
                self.assertIn((pc, 0), p.executed, t)  # M16/X16 for the table read.
                self.assertEqual(reads[2*t:], [(pc, at), (pc, at + 1)], t)
                value = int.from_bytes(asm.read(self.image, at, 2), "little", signed=True)
                if t < 68:
                    expected = t - 23 if t < 47 else 24 + 4 * ((t - 47) // 4) if t < 63 else 40
                    self.assertEqual(value, expected, t)
                    y += value - 20
                else:
                    launch.append(value)
                    x += value
                    y += 20
                self.assertEqual((p.word(B + 5), p.word(B + 8), p.byte(B + 4), p.byte(B + 7)),
                                 (x, y, 0x72, 0xC4), t)
                self.assertIn((0x81D54A, M | X if t < 68 else M), p.executed, t)
                self.assertEqual(0x81DAED in p.trace, t >= 68)
                self.assertEqual((p.byte(B + 1), p.byte(B + 53), p.word(B + 26)),
                                 (12 if t < 67 else 14 if t < 101 else 2,
                                  t + 1 if t < 67 else t - 67, 0 if t < 101 else 0xFDC6), t)
        self.assertEqual(p.word(B + 2), 0)
        self.assertEqual((len(reads), launch[0], launch[-1], sum(launch)), (204, -1, -32, -429))
        self.assertTrue(all(0 <= a - b <= 2 for a, b in zip(launch, launch[1:])))

    def test_hits_save_the_post_motion_phase_at_both_handovers(self):
        # Visit zero here is the first lowering read, after initialization.
        controls = {0: (7000, 275, 12, 1), 66: (7000, 338, 12, 67), 67: (7000, 338, 14, 0),
                    68: (6999, 338, 14, 1), 100: (6970, 338, 14, 33), 101: (6968, 338, 2, 34)}
        base = _linked(self.image)
        for t in range(102):
            if t in controls:
                p = deepcopy(base)
                x, y, phase, tick = controls[t]
                _shot(p, x, y)
                self.assertEqual(_phase(p), (10, tick, 0x84, 1, 4, phase), t)
                self.assertEqual(p.byte(W + 1), 8)
                self.assertEqual((p.word(B + 5), p.word(B + 8)), (x, y + 2))
                self.assertLess(p.trace.index(0x81D54A), p.trace.index(0x849E10))
                self.assertLess(p.trace.index(0x849E10), p.trace.index(0x81D57B))
                p.put(W, 0, 2)
                for i, dx in enumerate((-2, 0, -2, -1)):
                    with Reads(p, 0x86C913, 0x86C917) as reads:
                        _car(p)
                    self.assertEqual(reads, [(0x81DC4F, 0x86C916 - i)])
                    self.assertEqual(_phase(p), (phase if i == 3 else 10, tick, 4, 0, 3 - i, phase))
                    self.assertEqual((p.word(B + 5), p.word(B + 8)), (x + dx, y + 2))
                    self.assertTrue({0x81DA8C, 0x81DABE}.isdisjoint(p.trace))
                if phase in (12, 14):
                    # Return uses the next offset against the new anchor.
                    p.put(A + 5, 7037, 2)
                    p.put(A + 8, 317, 2)
                    _car(p)
                    offset = int.from_bytes(asm.read(self.image, 0x8581F6 + 2 * (t + 1), 2),
                                            "little", signed=True)
                    self.assertEqual((p.word(B + 5), p.word(B + 8)),
                                     (7037, 297 + offset) if phase == 12 else (7037 + offset, 337))
            _car(base)

    def test_inclusive_pellet_edges_and_one_pixel_misses(self):
        base = _linked(self.image)
        for dx, dy in ((28, 0), (29, 0), (0, 16), (0, 17), (-28, -16), (-29, -16), (-28, -17)):
            p = deepcopy(base)
            _shot(p, 7000 + dx, 275 + dy)
            hit = abs(dx) <= 28 and abs(dy) <= 16
            self.assertEqual(0x849E10 in p.trace, hit, (dx, dy))
            self.assertEqual(_phase(p), (10, 1, 0x84, 1, 4, 12) if hit else (12, 1, 5, 0, 0, 0))

    def test_lethal_hit_restores_stun_immediately_and_refresh_keeps_the_saved_phase(self):
        for hp in (1, 2, 3):
            p = _linked(self.image)
            p.put(B + 39, hp)
            _shot(p, 7000, 275)
            if hp == 1:
                self.assertEqual(_phase(p), (12, 1, 0x80, 1, 0, 0))
                self.assertNotIn(0x81D585, p.trace)
                continue
            _shot(p, 6998, 275)
            self.assertEqual(_phase(p), (12, 1, 0x80, 1, 0, 12) if hp == 2 else (10, 1, 0x81, 1, 4, 12))
            self.assertEqual(0x81D585 in p.trace, hp == 2)
            self.assertNotIn(0x81D577, p.trace)
            self.assertEqual(p.byte(W + 1), 6 if hp == 2 else 8)


if __name__ == "__main__":
    unittest.main()
