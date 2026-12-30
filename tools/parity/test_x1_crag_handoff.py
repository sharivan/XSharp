"""X1 USA. Crag Man's two landing rows and the incoming rock handshake."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import M, X, Probe
from test_x1_bank81_actors import B, P, SHOT, W, put_fields
from test_x1_shared_queue import terrain


def arena(rom):
    p = Probe(rom, db=0x86, d=B)
    for x in range(0, 256, 16):
        terrain(p, x, 192, 1, 0x34)
    put_fields(p, B, {0: 1, 10: 0x34, 14: 129})
    put_fields(p, B, {5: 100, 8: 100}, 2)
    put_fields(p, P, {0: 1, 1: 2, 39: 16})
    put_fields(p, P, {5: 150, 8: 100}, 2)
    p.put(0x1E50, 16, 2)
    p.put(0x1F9A, 16)
    p.put(0xBA6, 0x0109, 2)
    p.put(0x7F8300 + p.byte(0x86A5E5 + 0x66), 42)
    # Saturate only the small-effect bank. The landing consumes no
    # successful body-fragment draws. Projectile and enemy pools are free.
    for slot in range(0x1928, 0x1D08, 32):
        p.put(slot, 1)
    return p


def parent(p):
    p.d, p.p = B, M | X
    p.put(B + 34, p.word(B + 5), 2)
    p.put(B + 36, p.word(B + 8), 2)
    p.run(0x83D860, stop=(0x83D865,), hooks={0x8088A2: lambda _: None}, limit=8000)


def rock(p):
    if p.byte(SHOT):
        p.d, p.p = SHOT, M | X
        p.run(0x83A73E, hooks={0x849B03: lambda _: None}, limit=6000)


def clock(p):
    return p.byte(B + 1), p.word(B + 20), p.byte(B + 19)


@unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'), 'Requires X1 USA')
class CragHandoff(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game('X1')

    def test_covered_fall_and_buster_row_at_the_end_of_the_rise(self):
        p = arena(self.rom)
        for n in range(277):
            parent(p)
            if n < 26:
                self.assertEqual(clock(p), (2 if n == 0 else 4, 0xA94E, 2))
                self.assertEqual(p.byte(B + 23), 0x80)
            if n == 26:
                self.assertEqual(p.byte(B + 23), 0x81)
            self.assertEqual(p.word(B + 39), 0x007F if n < 123 else 0x0308, n)
            if n in (25, 26, 35, 122, 123, 152, 153, 200, 275):
                self.hit(p, 0, n)
                self.hit(p, 6, n)
            rock(p)

    def hit(self, parent_state, column, visit):
        p = deepcopy(parent_state)
        p.d, p.p = B, M | X
        put_fields(p, W, {0: 1, 1: 2, 10: column, 14: 129, 17: 64, 19: 2, 22: 8, 23: 12,
                          31: 0 if column else 64})
        put_fields(p, W, {5: p.word(B + 5), 8: p.word(B + 8), 20: 0xA855,
                          26: 1536 if column else 1152, 32: 0xBE1D}, 2)
        p.run(0x849B43, hooks={0x8088A2: lambda _: None}, limit=3000)
        expected = (127, 4, True) if visit < 123 else (134 if column else 135, 8, False)
        self.assertEqual((p.byte(B + 39), p.byte(W + 1), 0x849EE9 in p.trace), expected, (visit, column))

    def through_reload(self):
        p = arena(self.rom)
        checkpoints = {
            26: (6, 0xA984, 34), 35: (6, 0xA984, 25),
            76: (6, 0xA993, 1), 77: (8, 0xA967, 20),
            122: (8, 0xA97C, 1), 123: (10, 0xA9DE, 255),
        }
        for n in range(124):
            parent(p)
            if n in checkpoints:
                self.assertEqual(clock(p), checkpoints[n], n)
            self.assertEqual(p.byte(B + 2), int(35 <= n < 77), n)
            self.assertEqual(p.byte(B + 53), 30 if n == 123 else 0, n)
        return p

    def test_landing_and_timer_are_distinct_even_when_the_projectile_bank_is_full(self):
        for full in (False, True):
            p = self.through_reload()
            if full:
                for slot in range(SHOT, 0x1628, 64):
                    p.put(slot, 0x0100, 2)
            for _ in range(29):
                parent(p)
            self.assertEqual((p.word(0xBA6), p.byte(B + 53)), (0x109, 1))
            parent(p)
            self.assertEqual((p.word(0xBA6), p.byte(B + 53)), (0x30C, 30))
            self.assertEqual(clock(p), (10, 0xA9DE, 255) if full else (12, 0xA99B, 1))

    def test_both_requests_copy_only_the_integer_words_and_full_throws_do_not_retry(self):
        for free in (0, 1, 2, 8):
            p = self.through_reload()
            slot = 0x1628 - 64 * free
            for earlier in range(SHOT, slot, 64):
                p.put(earlier, 0x0100, 2)
            if free:
                put_fields(p, slot, {4: 123, 7: 45})
            for _ in range(30):
                parent(p)
            self.assertEqual((p.word(0xBA6), p.byte(B + 53)), (0x30C, 30))
            if free:
                self.assertEqual((p.word(slot), p.word(slot + 10), p.word(slot + 12)), (1, 23, B))
                self.assertEqual((p.byte(slot + 4), p.word(slot + 5), p.byte(slot + 7), p.word(slot + 8)),
                                 (123, 100, 45, 24))
            else:
                self.assertEqual(clock(p), (10, 0xA9DE, 255))
                continue

            # Force the reply at the caller boundary. The controller test
            # below covers a real fall and contact in both scheduler orders.
            p.put(B + 11, 1)
            p.put(slot, 0, 2)
            for _ in range(61):
                parent(p)
            self.assertEqual(p.word(slot), 0)
            put_fields(p, slot, {4: 99, 7: 147})
            if free == 1:
                p.put(slot, 0x0100, 2)
            parent(p)
            self.assertEqual((p.byte(B + 2), clock(p)), (1, (14, 0xA9AD, 1)))
            if free == 1:
                self.assertEqual(p.word(slot), 0x100)
                p.put(slot, 0, 2)
                for _ in range(25):
                    parent(p)
                    self.assertEqual(p.word(slot), 0)
                self.assertEqual(clock(p), (10, 0xA9DE, 255))
            else:
                self.assertEqual((p.word(slot), p.word(slot + 10)), (1, 0x1717))
                self.assertEqual((p.byte(slot + 4), p.word(slot + 5), p.byte(slot + 7), p.word(slot + 8)),
                                 (99, 122, 147, 167))

    def test_collision_order_preserves_the_cursor_until_the_parent_uses_it(self):
        for child_first in (True, False):
            p = self.through_reload()
            caught = False
            for _ in range(70):
                if child_first:
                    rock(p)
                parent(p)
                if not child_first:
                    rock(p)
                if p.byte(B + 11):
                    caught = True
                    break
            self.assertTrue(caught)
            self.assertEqual((p.word(SHOT), p.byte(B + 11)), (0, 1))
            expected = (14, 0xA99E, 4) if child_first else (12, 0xA99B, 1)
            self.assertEqual(clock(p), expected)
            for _ in range(60 if child_first else 61):
                parent(p)
                self.assertEqual(p.word(SHOT), 0)
            parent(p)
            self.assertEqual(clock(p), (14, 0xA9AD, 1))
            self.assertEqual((p.byte(SHOT), p.byte(SHOT + 10), p.byte(SHOT + 11)), (1, 23, 23))
            self.assertEqual((p.word(SHOT + 5), p.word(SHOT + 8)), (122, 167))
            for _ in range(24):
                parent(p)
            self.assertEqual(clock(p), (14, 0xA9B3, 1))
            parent(p)
            self.assertEqual(clock(p), (10, 0xA9DE, 255))


if __name__ == '__main__':
    unittest.main()
