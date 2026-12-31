"""P04. X2 USA linked-part setup, volley capacity and the delayed bubble request."""
from pathlib import Path
import os
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe, Z


BODY, BUBBLE, VOLLEY = 0x0D18, 0x0D98, 0x0E98
ATTACK = BODY+0x3B
LIVE = 0x1F59
SHOTS = tuple(range(0x1318, 0x1518, 64))
PART = 0x0390C5


def child(image, slot, subtype):
    """Two linked slots with known fractions. The body is stationary in this control."""
    p = Probe(image, db=6, d=slot)
    for addr, value in ((BODY, 513), (BODY+5, 390), (BODY+8, 1196), (BODY+10, 41),
                        (slot, 1), (slot+10, 42+256*subtype), (slot+51, BODY),
                        (slot+5, 128), (slot+8, 1200), (0x1E5D, 270), (0x1E60, 1040)):
        p.put(addr, value, 2)
    p.put(slot+4, 168)
    p.put(slot+7, 61)
    p.put(0x9FF, 16)
    for k, base in enumerate(SHOTS):
        p.put(base+4, 31+k)
        p.put(base+7, 90-k)
    return p


def shot(p, index):
    base = SHOTS[index]
    return (p.word(base), p.word(base+2), p.byte(base+4), p.word(base+5), p.byte(base+7),
            p.word(base+8), p.byte(base+10), p.byte(base+11))


def snapshot(p, base):
    return bytes(p.byte(base+i) for i in range(64))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2")
class SeaAttacks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_setup_wait_preserves_the_reserved_slot_then_spends_one_turn_initializing(self):
        for d, kind, action, hp in ((BUBBLE, 6, 4, 12), (VOLLEY, 2, 2, 30)):
            p = child(self.image, d, kind)
            p.put(d+39, 3)
            initial = snapshot(p, d)
            for busy in (2, 1, 128):
                p.put(0x40, busy)
                p.run(PART)
                self.assertEqual(p.trace[-2:], [0x0390D3, 0x0390D5])
                self.assertFalse(p.p & Z)
                self.assertEqual(snapshot(p, d), initial)
                self.assertFalse(p.writes)
            p.put(0x40, 0)
            p.run(PART)
            self.assertIn(0x0390D6, p.trace)
            self.assertNotIn(0x039160, p.trace)
            self.assertEqual((p.byte(d+1), p.byte(d+2), p.byte(d+3), p.byte(d+39)), (2, action, 0, hp))
            self.assertEqual((p.word(d+5), p.word(d+8), p.byte(d+19)), (128, 1200, 16))
            p.run(PART)
            self.assertLess(p.trace.index(0x039487), p.trace.index(0x039169))
            self.assertEqual((p.word(d+5), p.word(d+8), p.byte(d+19)), (390, 1196, 15))
            self.assertEqual((p.byte(d+4), p.byte(d+7)), (168, 61))
            self.assertIn(0x039410 if kind == 6 else 0x039396, p.trace)
            self.assertEqual((p.m, p.ix, p.db, p.d), (8, 8, 6, d))

    def test_inactive_hp_or_distinct_body_command_does_not_consume_an_order(self):
        for d, kind, entry, command in ((BUBBLE, 6, 0x0393F8, 4), (VOLLEY, 2, 0x039384, 2)):
            for hp, order in ((0, command), (1, 6-command), (1, 128)):
                p = child(self.image, d, kind)
                p.run(PART)
                p.put(d+39, hp)
                p.put(ATTACK, order)
                p.run(entry)
                self.assertEqual((p.byte(ATTACK), p.byte(d+3), p.byte(LIVE)), (order, 0, 0))
                self.assertFalse(any(p.word(k) for k in SHOTS))
                self.assertEqual(p.ix, 16 if d == VOLLEY and hp else 8)
                self.assertEqual(0x03938D in p.trace or 0x039405 in p.trace, bool(hp))

    def test_volley_only_counts_claims_and_keeps_prior_successes(self):
        # Reserve with a nonzero high byte. The allocator checks the whole leading word.
        for live, space, parameters in ((0, 8, [0, 1, 2]), (128, 2, [0, 1]), (255, 0, []),
                                         (1, 1, [1]), (2, 8, [2]), (3, 8, []), (4, 8, [])):
            p = child(self.image, VOLLEY, 2)
            p.run(PART)
            p.put(ATTACK, 2)
            p.put(LIVE, live)
            for slot in SHOTS[space:]:
                p.put(slot+1, 1)
            saved = [snapshot(p, s) for s in SHOTS]
            requests = []
            # Stub the request boundary. Count and order of allocator commits are CPU results.
            def observe(q):
                requests.append((q.a & 255, q.byte(LIVE), q.byte(ATTACK)))
            p.run(PART, hooks={0x851E: observe})
            self.assertEqual(requests, [(19, k, 2) for k in parameters])
            self.assertEqual((p.byte(ATTACK), p.byte(LIVE)), (0, (0 if live >= 128 else live)+len(parameters)))
            self.assertIn(0x039397, p.trace)
            self.assertEqual(p.trace.count(0x0393E9), len(parameters))
            for idx, k in enumerate(parameters):
                self.assertEqual(shot(p, idx), (1, 0, 31+idx, (380, 386, 393)[k], 90-idx, 1181, 19, k))
            for idx in range(len(parameters), len(SHOTS)):
                self.assertEqual(snapshot(p, SHOTS[idx]), saved[idx])
            self.assertEqual((p.m, p.ix, p.d), (8, 8, VOLLEY))

    def test_bubble_reads_the_previous_marker_before_advancing_the_sequence(self):
        p = child(self.image, BUBBLE, 6)
        p.run(PART)
        p.put(ATTACK, 4)
        shots, release = [], []
        for age in range(162):  # Age zero is the turn that sees the request.
            incoming = p.byte(BUBBLE+15)
            p.run(PART)
            self.assertEqual(0x039411 in p.trace, age == 0)
            self.assertEqual(0x03941C in p.trace, age > 0)
            self.assertEqual(p.byte(ATTACK), 4 if age < 161 else 0)
            self.assertEqual(p.byte(BUBBLE+3), 2 if age < 161 else 0)
            if 0x039439 in p.trace:
                self.assertLess(p.trace.index(0x039439), p.trace.index(0x03918C))
                shots.append((age, incoming))
            if 0x03942B in p.trace:
                release.append((age, incoming))
            if age in (0, 31, 63, 85, 111, 112, 160, 161):
                self.assertEqual((p.byte(BUBBLE+15), p.byte(BUBBLE+19)),
                                 {0: (0, 31), 31: (0, 32), 63: (0, 48), 85: (0, 26),
                                  111: (1, 1), 112: (0, 48), 160: (128, 32), 161: (128, 15)}[age])
        self.assertEqual(shots, [(112, 1)])
        self.assertEqual(release, [(161, 128)])
        self.assertEqual(shot(p, 0), (1, 0, 31, 450, 90, 1196, 18, 0))
        self.assertEqual(p.word(SHOTS[0]+55), BODY)
        self.assertFalse(any(p.word(k) for k in SHOTS[1:]))

    def test_both_requests_preserve_speed_words_until_the_projectile_visit(self):
        # Reuse actual slot values from 703 and 802 and include opposite signs.
        for parent, kind, order, shot_id in ((BUBBLE, 6, 4, 0x12), (VOLLEY, 2, 2, 0x13)):
            with self.subTest(parent=parent):
                p = child(self.image, parent, kind)
                p.run(PART)
                p.put(ATTACK, order)
                speeds = ((-173, 479), (166, 482), (-111, -452))
                for s, (vx, up) in zip(SHOTS, speeds):
                    p.put(s + 26, vx & 0xffff, 2)
                    p.put(s + 28, up & 0xffff, 2)
                if parent == BUBBLE:
                    for _ in range(112):
                        p.run(PART)
                    self.assertEqual(p.byte(parent + 15), 1)
                p.run(PART, hooks={0x851E: lambda _: None})
                self.assertIn(0x039439 if parent == BUBBLE else 0x039397, p.trace)
                writes = {addr & 0xffff for addr, *_ in p.writes}
                for s, (vx, up) in zip(SHOTS[:1 if parent == BUBBLE else 3], speeds):
                    self.assertEqual((p.word(s), p.byte(s + 10)), (1, shot_id))
                    self.assertEqual((p.word(s + 26), p.word(s + 28)), (vx & 0xffff, up & 0xffff))
                    self.assertTrue(writes.isdisjoint(range(s + 26, s + 30)))

    def test_armed_bubble_keeps_its_low_flag_until_the_sequence_tick(self):
        p = child(self.image, BUBBLE, 6)
        p.run(PART)
        p.put(ATTACK, 4)
        p.run(PART)
        # Isolate the attack helper. No sequence tick between these synthetic requests.
        p.put(BUBBLE+39, 0)
        p.put(ATTACK, 6)
        p.put(BUBBLE+15, 3)
        for slot in SHOTS:
            p.put(slot, 1)
        p.run(0x0393F8)
        self.assertIn(0x03943F, p.trace)
        self.assertNotIn(0x039403, p.trace)
        self.assertEqual((p.byte(BUBBLE+3), p.byte(ATTACK), p.ix), (2, 6, 8))
        for k in (7, 1):
            p.put(SHOTS[k], 0)
            p.run(0x0393F8)
            self.assertEqual(shot(p, k), (1, 0, 31+k, 450, 90-k, 1196, 18, 0))
            self.assertEqual(p.word(SHOTS[k]+55), BODY)
        p.put(BUBBLE+15, 0x81)
        p.run(0x0393F8)
        self.assertNotIn(0x039439, p.trace)
        self.assertEqual((p.byte(BUBBLE+3), p.byte(ATTACK), p.ix), (0, 0, 8))


if __name__ == "__main__":
    unittest.main()
