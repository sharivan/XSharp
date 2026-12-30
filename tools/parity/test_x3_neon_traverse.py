"""X3 USA. Follow the stage 08 marker from idle through both wall routes.

Use the ordinary actor pass with the original stage foreground. The player
position is supplied, the player and projectile passes are omitted, and the
first random draw of each choice is controlled via the state word. Visit t0
is marker setup. The low byte of t is the input to the CPU clocks.
"""
from copy import deepcopy
import os
import unittest

from annotated_routines import load_game
from native_probe import Probe
from test_x3_dispatch_boundaries import BODY, admission, tiger_step


CHILDREN = range(0x1318, 0x1518, 0x40)
READERS = (0x13E298, 0x13E29D, 0x13E2B5, 0x13E2D2, 0x13E30D, 0x13DFCF)


def position(p, slot=BODY):
    return p.word(slot + 5), p.word(slot + 8)


def local(p):
    return tuple(p.byte(BODY + off) for off in (2, 3, 59, 58, 47))


def visit(p, t, reads=None):
    def capture(a):
        value = read(a)
        if p.trace and p.trace[-1] in READERS and 0x06ECAB <= a < 0x06ECDB:
            reads.append((p.trace[-1], p.db, p.m, p.ix, p.x, a, value))
        return value

    read = p.byte
    if reads is not None:
        p.byte = capture
    try:
        tiger_step(p, t & 255)
    finally:
        if reads is not None:
            del p.byte
    if (p.m, p.ix, p.db, p.pc, p.trace.count(0x13DCA0)) != (8, 8, 6, 0x00D9D8, 1):
        raise ValueError(f"Unexpected stage 08 actor pass at {t}")


def select(parent, key):
    p = deepcopy(parent)
    p.put(0x09D6, 0x0100 + ((key + 1) & 3), 2)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class NeonTraverse(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")
        p = admission(cls.image, load_map=True)
        for t in range(255):
            visit(p, t)
        if (p.word(BODY + 2), p.byte(BODY + 57), position(p)) != (0x0200, 1, (7632, 1447)):
            raise ValueError("Expected the last idle countdown before a draw")
        cls.idle = p

    def wall_route(self):
        w = select(self.idle, 2)
        for t in range(255, 350):
            visit(w, t)
            if t == 319:
                turn = deepcopy(w)
            if 320 <= t < 350 and (w.byte(BODY + 2), w.byte(BODY + 57)) != (6, 350 - t):
                raise ValueError("Expected the initial timer and 29 unexpired wall visits")
        return turn, w

    def test_four_legs_move_after_flight_then_test_the_required_axis(self):
        p = select(self.idle, 0)
        reads, starts, airborne, flips, contacts, moves = [], [], [], [], [], []
        for t in range(255, 405):
            flags = p.byte(BODY + 15)
            visit(p, t, reads)
            if 0x13E291 in p.trace:
                starts.append((t, p.byte(BODY + 59), p.word(BODY + 26), p.word(BODY + 28)))
                self.assertEqual(0x13E2BA in p.trace, t != 328)
                self.assertEqual((p.byte(BODY + 58), p.byte(BODY + 47)), (2, 0))
            if 0x13E2C8 in p.trace:
                self.assertTrue(flags & 128)
                self.assertEqual((p.byte(BODY + 58), p.byte(BODY + 47)), (4, 1))
                airborne.append(t)
                self.assertNotIn(0x13E2DB, p.trace)
            if 0x13E2DB in p.trace:
                moves.append(t)
                self.assertLess(p.trace.index(0x02D78E), p.trace.index(0x04C0F7))
                self.assertLess(p.trace.index(0x04C0F7), p.trace.index(0x13E2E3))
            if 0x13E2FF in p.trace:
                contacts.append((t, p.byte(BODY + 43), position(p), local(p)))
                self.assertEqual(0x13E307 in p.trace, t == 394)
                self.assertEqual(0x13DF66 in p.trace, t in (327, 394))
            if 0x13E31C in p.trace:
                self.assertTrue(flags & 128)
                flips.append((t, p.byte(BODY + 17), position(p)))
            if t in (327, 328):
                self.assertEqual((p.word(BODY + 20), p.byte(BODY + 15)), (0xBD0D, 0x80))
        self.assertEqual(starts, [(256, 0, 0xFC00, 0x0200), (320, 1, 0x0200, 0x0400),
                                  (328, 2, 0x0400, 0xFE00), (388, 3, 0xFE00, 0xFC00)])
        self.assertEqual(airborne, [262, 321, 329, 389])
        self.assertEqual(moves, [t for a, b in ((263, 307), (322, 327), (330, 375), (390, 394))
                                 for t in range(a, b + 1)])
        self.assertEqual(contacts, [
            (307, 2, (7454, 1357), (2, 2, 0, 6, 0)), (327, 8, (7466, 1336), (2, 4, 1, 4, 0)),
            (375, 1, (7649, 1428), (2, 2, 2, 6, 0)), (394, 4, (7639, 1447), (2, 4, 3, 4, 0))])
        self.assertEqual(flips, [(319, 0x69, (7454, 1357)), (387, 0x29, (7649, 1428))])
        self.assertEqual((local(p), position(p), p.word(BODY + 20)), ((0, 0, 0, 0, 0), (7639, 1447), 0xBC90))
        self.assertEqual([r[5] for r in reads], [a for i in range(4) for a in
                         (*range(0x06ECAB + i * 4, 0x06ECAF + i * 4), 0x06ECBB + i, 0x06ECBF + i, 0x06ECC3 + i)])
        for pc, db, m, ix, x, address, value in reads:
            word = pc in READERS[:2]
            self.assertEqual((db, m, ix), (6, 16 if word else 8, 8))
            if word:
                self.assertEqual(x, (address - 0x06ECAB) & 12)
            else:
                self.assertEqual((x, value), ((address - 0x06ECBB) % 4,
                                 (3, 9, 0, 9, 5, 5, 6, 6, 7, 10, 7, 12)[address - 0x06ECBB]))

    def test_player_x_equality_reverses_the_first_wall_and_shortens_the_route(self):
        p = select(self.idle, 0)
        p.put(0x09DD, 7632, 2)
        contacts = []
        for t in range(255, 380):
            visit(p, t)
            if t == 256:
                self.assertEqual((p.byte(BODY + 17) & 64, p.word(BODY + 26)), (64, 1024))
            if 0x13E2FF in p.trace:
                contacts.append((t, p.byte(BODY + 43), position(p)))
        self.assertEqual(contacts, [(267, 1, (7649, 1437)), (307, 8, (7597, 1336)),
                                    (345, 2, (7454, 1408)), (369, 4, (7474, 1447))])
        self.assertEqual(p.word(BODY + 2), 0)

    def test_wall_terminal_and_four_draw_keys(self):
        turn, wall = self.wall_route()
        self.assertEqual((local(turn), position(turn)), ((4, 4, 0, 6, 0), (7454, 1357)))
        for flags in (0, 64, 127, 128, 255):
            p = deepcopy(turn)
            p.d = BODY
            p.put(BODY + 15, flags)
            p.run(0x13DF8F)
            expected = (6, 1, 30) if flags & 128 else (0x0404, 0, 0)
            self.assertEqual((p.word(BODY + 2), p.byte(BODY + 61), p.byte(BODY + 57)), expected)
        for key, action in enumerate((2, 10, 8, 10)):
            p = select(wall, key)
            reads = []
            visit(p, 350, reads)
            self.assertEqual(reads[0], (0x13DFCF, 6, 8, 8, key, 0x06ECD7 + key, action))
            self.assertEqual(p.trace.count(0x04BE35), 1)
            self.assertEqual(local(p), (action, 2, 1, 2, 0) if not key else (action, 0, 1, 6, 0))
            self.assertEqual(0x13E291 in p.trace, not key)
            self.assertNotIn(0x13DFF5, p.trace)
            if not key:
                visit(p, 351)
                self.assertEqual(local(p), (2, 2, 1, 4, 1))
        p = select(wall, 0)
        p.put(BODY + 57, 0)
        visit(p, 350)
        self.assertEqual((p.byte(BODY + 57), p.word(0x09D6)), (255, 0x0101))
        self.assertNotIn(0x04BE35, p.trace)

    def test_diving_uses_a_signed_word_then_floor_commits_even_if_the_pool_is_full(self):
        _, wall = self.wall_route()
        p = select(wall, 2)
        for t in range(350, 371):
            visit(p, t)
            if t == 351:
                self.assertEqual((p.word(BODY + 26), p.word(BODY + 28), p.byte(BODY + 30)), (784, 0xFE00, 64))
                self.assertNotIn(0x02D6F8, p.trace)
            if t >= 352:
                n = t - 351
                self.assertLess(p.trace.index(0x02D6F8), p.trace.index(0x04C0F7))
                self.assertEqual((p.word(BODY + 5) - 7454) * 256 + p.byte(BODY + 4), n * 784)
                self.assertEqual((p.word(BODY + 8) - 1357) * 256 + p.byte(BODY + 7), n * 512 + n * (n + 1) * 32)
                self.assertEqual(p.byte(BODY + 59), 1)
                self.assertNotIn(0x13E401, p.trace)
        for full in (False, True):
            q = deepcopy(p)
            if full:
                for slot in CHILDREN:
                    q.put(slot, 1)
            visit(q, 371)
            self.assertEqual((local(q), position(q), q.word(BODY + 28)), ((8, 4, 0, 6, 0), (7515, 1447), 0xF900))
            self.assertLess(q.trace.index(0x13E02C), q.trace.index(0x13E401))
            self.assertEqual(0x13E409 in q.trace, not full)
            self.assertEqual([q.byte(a + 10) for a in CHILDREN], [0 if full else 37] + [0] * 7)
            if not full:
                self.assertEqual((q.byte(0x1323), q.byte(0x1354), q.word(0x1350), position(q, 0x1318)),
                                 (0, 2, BODY, (7515, 1447)))
            for t in range(372, 408):
                visit(q, t)
                self.assertEqual(q.word(BODY + 2), 0x0408 if t < 407 else 0)
                self.assertNotIn(0x13E401, q.trace)

    def test_diving_discards_fractions_and_wraps_the_three_shifts(self):
        for delta in (-4097, -4096, -97, 0, 98, 4095, 4096):
            p = Probe(self.image, db=6, d=BODY)
            p.put(BODY + 22, 0x79)
            p.put(BODY + 4, 255)
            p.put(BODY + 5, 7632, 2)
            p.put(0x09DC, 1)
            p.put(0x09DD, 7632 + delta, 2)
            p.run(0x13DFEA)
            self.assertEqual((p.word(BODY + 26), p.word(BODY + 28), p.byte(BODY + 3)),
                             ((delta << 3) & 65535, 0xFE00, 2))


if __name__ == "__main__":
    unittest.main()
