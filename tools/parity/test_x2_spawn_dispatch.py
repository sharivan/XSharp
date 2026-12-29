"""CPU controls for the first X2 USA player call with empty queues.

The controller reads a prior mapped button word. No film, reference
timestamps, input archive or recorded callback is loaded by these tests.
"""

import os
import unittest

from annotated_routines import load_game
from native_probe import Probe
from test_x2_airborne_buster_work import PlayerTrace, cost


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
class SpawnDispatch(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def prepare(self, button, inventory, previous, cooldown, stock):
        p = Probe(self.image, db=6)
        for i, mask in enumerate([64, 128, 32, 8, 4, 1]):
            p.put(0x7EFFC0 + i, mask)
        p.put(0xA8, button, 2)
        p.put(0xA0E, previous, 2)
        p.put(0x1FAD, 1)
        p.put(0x1FD0, 0x6B)
        p.put(0x1FD1, 26)
        p.put(0x9FF, 26)
        p.put(0x1F23, 4)
        p.put(0xA83, cooldown)
        p.put(0xA66, stock)
        for i in range(1, 11):
            if inventory >> i & 1:
                p.put(0x1FB9 + 2 * i, 0xDC)
        return p

    def dispatch(self, button, inventory=0x552, previous=0, cooldown=0, stock=0):
        p = self.prepare(button, inventory, previous, cooldown, stock)
        p.run(0xE52E, limit=700)
        p.trace = PlayerTrace(p)
        p.run(0x089428, limit=16000)
        ops = p.trace
        i, j = ops.index(0x08946D), ops.index(0x089470)
        work = [cost(*op, after) for op, after in zip(ops.operations, ops[1:] + [0])]
        self.assertEqual(4744, 62 + sum(work[:i]))  # includes JSL
        self.assertEqual(0x3C, p.byte(0x9EF))
        return (p.byte(0xA0B), sum(work[i:j]), sum(work[j:]),
                p.byte(0xA4) // 8, p.byte(0x1F38), p.byte(0xA2))

    def test_jump_and_dash_edges_during_a_stride_at_three_speeds(self):
        # $97DB runs after $BB8D. Without a new dash the stride velocity
        # selects the jump table and the first air step runs immediately.
        d = 0x09D8
        for sign in (1, -1):
            for speed, upward, right, left in ((376, 0x513, 34408, 34456),
                                               (408, 0x589, 34040, 34056),
                                               (456, 0x5E1, 34022, 34038)):
                for dash in (0, 128):
                    previous = 0x4100 if sign > 0 else 0x4200
                    p = self.prepare(previous | 0x8000 | dash, 0x552, previous, 0, 0)
                    for offset, value in ((0, 0), (1, 2), (2, 4), (3, 2), (15, 2), (16, 255),
                                          (17, 0x62 if sign > 0 else 0x22), (19, 3), (23, 5),
                                          (30, 64), (43, 4), (46, 0x3B), (0x4E, 3), (0x50, 255),
                                          (0x57, 200), (0x58, 10), (0x5A, 1), (0x5B, 1),
                                          (0x5E, 4), (0x5F, 128), (0x69, 64 if sign > 0 else 0),
                                          (0x78, 4), (0x82, 4), (0x8E, 2), (0x8F, 2), (0xA4, 5)):
                        p.put(d + offset, value)
                    for offset, value in ((5, 580), (8, 927), (20, 0xA4FD), (26, sign * speed),
                                          (28, 0), (32, 0xA153), (0x31, 0x9609), (0x5C, 0x178)):
                        p.put(d + offset, value & 65535, 2)
                    p.put(0x09C2, 0x7EB000, 3)
                    p.put(0x09CC, 99)
                    p.db, p.d, p.p = 6, 0, 0x30
                    p.run(0xE52E, limit=700)
                    p.trace = PlayerTrace(p)
                    p.run(0x089428, limit=16000)
                    self.assertEqual(((39502 if sign > 0 else 39674) if dash else
                                      (right if sign > 0 else left)), p.trace.clocks())
                    self.assertEqual((6 if dash else 0x206, 0 if dash else (sign * speed) & 65535,
                                      0x553 if dash else upward, 0x375 if dash else speed),
                                     tuple(p.word(d + k) for k in (2, 26, 28, 0x5C)))
                    self.assertEqual(16 if dash else 0, p.byte(d + 0x55))

    def test_release_enters_a_stride_before_the_manual_dash(self):
        # Compare two approaches to action $02 and a dash that interrupts
        # either the first or the following step. The supplied floor result
        # is independent of the weapon and animation clocks.
        for recent in (True, False):
            p = self.prepare(0x4100, 0x552, 0x4100, 0, 0)
            d = 0x09D8
            for offset, value in ((0, 0), (1, 2), (15, 128), (16, 255), (17, 0x62),
                                  (19, 255), (23, 0xBE), (30, 64), (43, 4), (46, 0x3B),
                                  (0x54, 2 if recent else 0), (0x53, int(recent)), (0x51, 7 if recent else 0),
                                  (0x57, 67), (0x58, 4), (0x5A, 1), (0x5B, 4),
                                  (0x7F, 2), (0x80, 15 if recent else 16), (0x5E, 4), (0x5F, 128), (0x60, 250), (0x78, 4), (0xA4, 62)):
                p.put(d + offset, value)
            for offset, value in ((5, 128), (8, 943), (20, 0xA4B5), (28, 0xF800), (32, 0xA153)):
                p.put(d + offset, value, 2)
            p.put(0x1818, 1)
            p.put(0x09C2, 0x7EB000, 3)  # zero tile flags on both sides
            p.put(d + 0x69, 0x40)  # facing right
            totals = []
            for i in range(27):
                for a in (0xA1, 0xA2, 0xA4, 0x1F38):
                    p.put(a, 0)
                p.put(0x09CC, 213 + i)
                p.put(0xA8, 0x4100 if i < (2 if recent else 1) else 0x4180, 2)
                p.db, p.d, p.p = 6, 0, 0x30
                p.run(0xE52E, limit=700)
                p.trace = PlayerTrace(p)
                p.run(0x089428, limit=16000)
                ops = p.trace
                cost_sum = 62 + sum(cost(*op, after) for op, after in zip(ops.operations, ops[1:] + [0]))
                totals.append(cost_sum)
                self.assertEqual(68 + i, p.byte(d + 0x57))
                self.assertEqual(4 if i < 12 else 6, p.byte(d + 0x58))
                self.assertEqual(1 - i % 2, p.byte(0xA2))
                self.assertEqual(4, p.byte(d + 0x2B))
                self.assertEqual(2 if i < (2 if recent else 1) else 0x14, p.byte(d + 2))
            self.assertEqual([30328, 17490, 48472] if recent else [30248, 42898, 22952], totals[:3])
            self.assertEqual(528056 if recent else 523530, sum(totals))
            # No small-slot worker runs between these isolated calls.
            # The startup spark still occupies the third slot.
            self.assertEqual([0x31, 0x10B, 0x31, 0x31, 0x31, 0x31, 0x31, 0],
                             [p.word(0x1822 + 32 * k) for k in range(1, 9)])


    def test_teleport_uses_prior_floor_and_charge_before_the_action(self):
        # Install a flat floor result between the early and late passes.
        # The original $08:9428 sees only the incoming result. Change the
        # steering edge separately from the actor's vertical displacement.
        for held, steer in ((0x4000, True), (0x4120, False)):
            p = self.prepare(held, 0x552, 0, 0, 0)
            d = 0x09D8
            p.put(d + 5, 128, 2)
            p.put(d + 8, 480, 2)
            p.put(d + 0x64, 18)
            total = 0
            for visit in range(1, 70):
                for a in (0xA1, 0xA2, 0xA4, 0x1F38):
                    p.put(a, 0)
                if steer:
                    pad = 0x4100 if visit >= 64 else 0x4000
                else:
                    pad = 0x4120 if visit <= 3 or 11 <= visit <= 14 else 0x4100
                p.put(0xA8, pad, 2)
                p.db, p.d, p.p = 6, 0, 0x30
                p.run(0xE52E, limit=700)
                p.trace = PlayerTrace(p)
                if visit == 61:
                    # Result of the preceding floor check, not an input
                    # to the descent before it crosses the contact line.
                    p.put(d + 43, 4)
                    p.put(d + 8, 943, 2)
                    p.put(d + 47, 0)
                    p.put(d + 46, 0x33)
                p.run(0x089428, limit=16000)
                if visit == 1:
                    continue
                ops = p.trace
                clocks = 62 + sum(cost(*op, after) for op, after in zip(ops.operations, ops[1:] + [0]))
                total += clocks
                self.assertEqual(2 if visit < 61 else 4 if visit < 69 else 0, p.byte(d + 3))
                self.assertEqual(480 + (visit - 2) * 8 if visit < 61 else 943, p.word(d + 8))
                self.assertEqual(max(0, 20 - visit), p.byte(d + 0x64))
                self.assertEqual(visit - 2, p.byte(d + 0x57))
                self.assertEqual(2 if visit < 22 else 4, p.byte(d + 0x58))
                if steer:
                    points = {2: 12614, 3: 11546, 21: 11508, 22: 12774, 26: 17070,
                              28: 17068, 61: 15300, 63: 15834, 64: 18374, 69: 11898}
                    if visit in points:
                        self.assertEqual(points[visit], clocks)
                elif visit == 11:
                    self.assertEqual((16, 32978), (p.byte(d + 0x33), clocks))
            self.assertEqual(925432 if steer else 943778, total)

    def test_held_button_is_not_necessarily_a_mapped_edge(self):
        normal = (0, 740, 11164, 2, 9, 0)
        switched = (20, 20782, 11164, 4, 41, 2)
        self.assertEqual(normal, self.dispatch(0x4000))
        self.assertEqual(switched, self.dispatch(0x4120))
        self.assertEqual(switched, self.dispatch(0x4020))
        self.assertEqual(normal, self.dispatch(0x4120, previous=0x20))
        self.assertEqual((0, 11404, 11164, 2, 9, 1), self.dispatch(0x4130))
        self.assertEqual((0, 178, 11164, 2, 9, 0), self.dispatch(0x4120, cooldown=1))
        self.assertEqual((20, 14734, 11164, 4, 41, 1), self.dispatch(0x4120, stock=2))

    def test_each_available_weapon_in_both_directions(self):
        forward = [13906, 23100, 21078, 21312, 21546, 21780, 22014, 24552, 23610, 24972, 22950]
        backward = [14158, 25432, 22910, 22644, 22378, 22112, 21846, 23884, 22442, 23304, 20782]
        counts = [0, 4, 2, 2, 2, 2, 2, 4, 3, 4, 2]
        for button, costs in ((0x4110, forward), (0x4120, backward)):
            for i, work in enumerate(costs):
                with self.subTest(button=button, index=i):
                    tail = {2: 11394, 3: 11210, 6: 11210}.get(i, 11164)
                    expected = (2 * i, work, tail, counts[i] + 2, 41 if i else 9, 2 if i else 1)
                    self.assertEqual(expected, self.dispatch(button, inventory=1 << i))


if __name__ == "__main__":
    unittest.main()
