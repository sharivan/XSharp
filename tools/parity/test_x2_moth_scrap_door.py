"""B162. Morph Moth end-corridor contact controls with the native event stream."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_x2_moth_corridor import advance, approach, world
from native_x2_moth_scraps import CONTACT, DEBIT, FIRST, PLAYER, fork, observe, player, point, pose, source
from test_x2_croaker_hop import material


def scene(start, x, y, left):
    """Refill a band with the CP3 approach limits and a grounded player."""
    p = fork(start)
    for a in range(0x0D18, 0x1E18):
        p.put(a, 0)
    p.run(0xDB74, limit=4000)
    p.run(0xDB8B, limit=30000)
    player(p, x, y)
    for a, v in zip((0x1E5D, 0x1E60, 0x1E7A, 0x1E7C, 0xB5, 0xB7), (left, 1792)*3, strict=True):
        p.put(a, v, 2)
    p.put(PLAYER+4, 0)
    p.put(PLAYER+7, 0)
    phase = p.word(0xD2)
    p.run(0x97EB)
    for _ in range(8):
        p.run(0x9803, limit=3000)
    p.put(0xD2, phase, 2)
    if world(p) != (x, y, left, 1792) or material(p, x, y+17) != 0x3B:
        raise ValueError("Changed corridor placement or ground sample")
    return p


def health_writes(p):
    return [v for a, v in p.writes if a & 0xFFFF == PLAYER+39]


def trail(p):
    return tuple((d, point(p, d), pose(p, d)) for d in range(0x1818, 0x1D18, 32)
                 if p.byte(d) and p.byte(d+10) == 13)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class CorridorContact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.start = approach(load_game("X2"))

    def before_hit(self, origin, pad, tick):
        p = scene(self.start, *origin)
        launches = []
        for n in range(tick):
            events = observe(p)
            advance(p, pad)
            if 0x038F45 in p.trace or 0x038F59 in p.trace:
                launches.append((n, p.word(FIRST+55), point(p, FIRST), p.byte(FIRST+10)))
            self.assertEqual((p.byte(PLAYER+39), source(events)), (16, []), n)
            self.assertTrue(all(v & 127 == 16 for v in health_writes(p)), n)
            p.trace = []
        return p, launches

    def debit(self, before, pad, slot, target, amount, caller):
        for suppress in (True, False):
            p = fork(before)
            if suppress:
                p.put(slot, 0)
            events = observe(p)
            changes = []

            class Writes(list):
                def append(self, pair):
                    if pair[0] & 65535 == PLAYER+39:
                        changes.append((p.trace[-1], p.d, pair[1]))
                    super().append(pair)

            p.writes = Writes()
            advance(p, pad)
            self.assertEqual(trail(p), trail(before))
            if suppress:
                self.assertEqual((p.byte(PLAYER+39), source(events)), (16, []))
                self.assertEqual(health_writes(p), [144, 16, 16])
                continue
            after = 16-amount
            self.assertEqual(source(events), [(slot, target, 16, after)])
            self.assertEqual(changes, [(0x08D9E9, slot, after), (0x08D9FF, slot, after | 128),
                                       (0x00D4C7, 0, after | 128), (0x00D566, 0, after)])
            self.assertEqual([p.byte(PLAYER+39), p.byte(0x0A7B)], [after, 0x8E])
            self.assertEqual([(e.owner, e.m, e.ix, e.a & 255) for e in events if e.pc == DEBIT],
                             [(slot, 8, 16, after)])
            self.assertIn(caller, p.trace)
            self.assertIn((caller, CONTACT), zip(p.trace, p.trace[1:]))
        return p

    def test_ledge_descent_intercepts_first_heavy_round(self):
        p, shots = self.before_hit((4672, 1855, 4544), 256, 53)
        self.assertEqual(shots, [(38, 0x0DD8, (4770, 1936), 1)])
        self.assertEqual(world(p), (4743, 1918, 4608, 1792))
        self.assertEqual(trail(p), ((0x1818, (4770, 1936), (13, 11, 5)),))
        q = self.debit(p, 256, FIRST, (4737, 1936), 4, 0x02D684)
        self.assertEqual(world(q), (4745, 1924, 4608, 1792))
        self.assertEqual((pose(q, FIRST), q.word(FIRST+32)), ((1, 11, 17), 0xDDEC))

    def test_floor_misses_first_heavy_round_and_takes_the_second(self):
        p, shots = self.before_hit((4740, 1967, 4608), 0, 84)
        self.assertEqual(shots, [(38, 0x0D58, (4770, 1936), 1), (74, 0x0D58, (4770, 1948), 1)])
        self.assertEqual(trail(p), ((0x1838, (4770, 1948), (13, 11, 4)),))
        q = self.debit(p, 0, FIRST, (4750, 1948), 4, 0x02D684)
        self.assertEqual(world(q), (4740, 1967, 4608, 1792))
        self.assertEqual((pose(q, FIRST), q.word(FIRST+32)), ((1, 11, 17), 0xDDEC))

    def test_close_body_before_first_heavy_round(self):
        p, shots = self.before_hit((4800, 1967, 4608), 0, 2)
        self.assertFalse(shots)
        q = self.debit(p, 0, 0x0D58, (4800, 1957), 2, 0x038D6D)
        self.assertEqual((pose(q, 0x0D58), q.word(0x0D78)), ((12, 11, 0), 0xC2A6))

    def test_grounded_r5_contact_before_jump(self):
        p, shots = self.before_hit((4544, 1903, 4416), 0, 46)
        self.assertFalse(shots)
        self.assertEqual(p.byte(0x0E19), 8)
        q = self.debit(p, 0, 0x0E18, (4528, 1914), 2, 0x01B48B)
        self.assertEqual((pose(q, 0x0E18), q.word(0x0E38)), ((11, 12, 4), 0xC199))

    def test_upper_ledge_v1_while_r5_is_attached(self):
        p, shots = self.before_hit((4592, 1855, 4464), 0, 4)
        self.assertFalse(shots)
        self.assertEqual(p.byte(0x0D59), 14)
        q = self.debit(p, 0, 0x0D18, (4579, 1842), 2, 0x01BBE9)
        self.assertEqual((pose(q, 0x0D18), q.word(0x0D38)), ((16, 12, 42), 0xC2CE))
        self.assertEqual((pose(q, 0x0D58), q.byte(0x0D59)), ((11, 12, 23), 14))


if __name__ == "__main__":
    unittest.main()
