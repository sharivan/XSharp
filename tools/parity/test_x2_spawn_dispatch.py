"""CPU controls for the first X2 USA player call with empty queues.

The controller reads a prior mapped button word. No film, reference
timestamps, input archive or recorded callback is loaded by these tests.
"""

import os
import unittest

from annotated_routines import load_game
from native_probe import Probe
from test_x2_bank01_pickups import foreground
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

    def test_starting_equipment_creates_the_three_followers_separately(self):
        for equipment in (*range(16), 0x6B, 0xEB, 0xFF):
            with self.subTest(equipment=equipment):
                p = self.prepare(0xC100, 0x552, 0, 0, 0)
                p.put(0x1FD0, equipment)
                p.run(0xE52E, limit=700)
                p.trace = PlayerTrace(p)
                p.run(0x089428, limit=16000)
                flags = [(equipment >> i) & 1 for i in (1, 2, 3)]
                for slot, expected in zip((0xAE8, 0xB08, 0xB28), flags, strict=True):
                    self.assertEqual((expected, 0), (p.byte(slot), p.byte(slot + 1)))
                self.assertEqual(16152 + 40 * (equipment & 1) + 228 * sum(flags), p.trace.clocks())

    def test_dash_helmet_selection_changes_only_the_entry_visit(self):
        d = 0x9D8
        for equipment in (0, 1, 4, 8, 9):
            p = self.prepare(0x180, 0x552, 0x100, 0, 0)
            p.put(0x1FD0, equipment)
            for k, v in ((1, 2), (2, 4), (3, 2), (15, 3), (16, 255), (17, 0x62),
                         (19, 3), (23, 6), (43, 4), (46, 0x3B), (0x50, 255),
                         (0x52, 22), (0x5E, 4), (0x5F, 128), (0x69, 64),
                         (0x75, 2), (0x7F, 2), (0x80, 3), (0xA4, 6)):
                p.put(d + k, v)
            for k, v in ((0x31, 0x9609), (20, 0xA500), (26, 376), (32, 0xA153), (0x5C, 376)):
                p.put(d + k, v, 2)
            p.put(d + 4, 1376054, 3)
            p.put(d + 7, 110529, 3)
            p.put(0x09C2, 0x7EB000, 3)
            for slot in (0, 1, 2, 3, 7):
                p.put(0x1818 + slot * 32, 1)
            for i, total in enumerate((26120 if equipment & 1 else 26110, 23960)):
                for addr in (0xA1, 0xA2, 0xA4, 0x1F38):
                    p.put(addr, 0)
                p.put(0x09CC, 3 + i)
                p.db, p.d, p.p = 6, 0, 0x30
                p.run(0xE52E, limit=700)
                p.trace = PlayerTrace(p)
                p.run(0x089428, limit=16000)
                self.assertEqual(total, p.trace.clocks())
                self.assertEqual(0x18 if equipment & 1 else 0, p.byte(d + 0x16))

    def test_second_tap_accepts_the_last_count_and_preserves_vertical_low_byte(self):
        d = 0x09D8
        for sign, entry, second in ((1, 25954, 22344), (-1, 26052, 22380)):
            direction = 0x100 if sign > 0 else 0x200
            for tap in (1, 2, 12):
                p = self.prepare(0xC000 | direction, 0x552, 0xC000, 0, 0)
                for k, v in ((1, 2), (2, 6), (3, 2), (15, 2), (16, 255),
                             (17, 0x62 if sign > 0 else 0x22), (19, 3), (23, 5),
                             (30, 64), (0x4E, 3), (0x50, 255), (0x51, tap),
                             (0x53, direction >> 8), (0x54, 2), (0x57, 200),
                             (0x58, 10), (0x5A, 2), (0x5B, 1), (0x5E, 4),
                             (0x5F, 128), (0x69, 64 if sign > 0 else 0), (0x78, 4),
                             (0x82, 4), (0x8E, 2), (0x8F, 2), (0xA4, 5)):
                    p.put(d + k, v)
                for k, v in ((5, 580), (8, 927), (20, 0xA4FD), (28, 19),
                             (32, 0xA153), (0x31, 0x9609), (0x5C, 376)):
                    p.put(d + k, v, 2)
                p.put(0x09C2, 0x7EB000, 3)
                p.put(0x09CC, 99)
                for i in range(2):
                    p.db, p.d, p.p = 6, 0, 0x30
                    p.run(0xE52E, limit=700)
                    p.trace = PlayerTrace(p)
                    p.run(0x089428, limit=16000)
                    self.assertEqual(entry if not i else second + 24 * (tap == 1), p.trace.clocks())
                    self.assertEqual((0x154, (sign * 885) & 65535, 0xFF13, 0xB045, 885),
                                     tuple(p.word(d + k) for k in (2, 26, 28, 32, 0x5C)))
                    self.assertEqual((tap - i, 15 - i, 16), tuple(p.byte(d + k) for k in (0x51, 0x52, 0x55)))
                    self.assertEqual((580 << 8) + (i + 1) * sign * 885, p.word(d + 5) * 256 + p.byte(d + 4))
                    self.assertEqual(927 * 256, p.word(d + 8) * 256 + p.byte(d + 7))

                # $08:A7E7 jumps only on a new edge. Without it, $A7F6
                # clears both velocity bytes after calling the same routine.
                for pressed in (True, False):
                    for countdown, index, palette in ((2, 4, 0), (1, 4, 5502), (1, 6, 5500)):
                        q = Probe(self.image, db=6)
                        q._ram = p._ram.copy()
                        q._ports = p._ports.copy()
                        q.a, q.x, q.y, q.s = p.a, p.x, p.y, p.s
                        q.db, q.d, q.p = 6, 0, 0x30
                        q.put(0xA8, 0x8000 | direction, 2)
                        q.put(d + 0x36, direction | (0x4000 if pressed else 0xC000), 2)
                        q.put(d + 0x5A, countdown)
                        q.put(d + 0x82, index)
                        q.run(0xE52E, limit=700)
                        q.trace = PlayerTrace(q)
                        q.run(0x089428, limit=16000)
                        base = {1: 22634, 2: 22738, 12: 22714}[tap] + 10 * (sign < 0)
                        self.assertEqual(base + palette + 128 * (not pressed), q.trace.clocks())
                        self.assertEqual((0x004E, 0xA3F3, (sign * 885) & 65535,
                                          0x553 if pressed else 0, 376),
                                         tuple(q.word(d + k) for k in (2, 20, 26, 28, 0x5C)))
                        self.assertEqual((2, 0x52, 0, 3 - countdown, 1, 1,
                                          index ^ (2 if countdown == 1 else 0), 2, 2),
                                         tuple(q.byte(d + k) for k in
                                               (0x13, 0x17, 0x58, 0x5A, 0x5B, 0x7E, 0x82, 0x8E, 0x8F)))
                        for k in (4, 5, 6, 7, 8, 9):
                            self.assertEqual(p.byte(d + k), q.byte(d + k))
                        if pressed and tap == 1 and countdown == 2:
                            self.check_primary_flight(q, sign, direction)

    def check_primary_flight(self, q, sign, direction):
        # The dry air clocks include the palette handoff and the new dash
        # edge's first $4E visit. Simulate only the external actors' writes.
        d = 0x09D8
        expected = ((23790, 17204, 19094, 13592, 19092, 13592, 22706, 15694, 22400, 13288, 18790,
                     13288, 18788, 13288, 18790, 13096, 18602, 13126, 19192, 13152, 19226, 11904)
                    if sign > 0 else
                    (23786, 17200, 19090, 13588, 19088, 13588, 22702, 15690, 22396, 13284, 18786,
                     13284, 18784, 13284, 18786, 13106, 18612, 13136, 19212, 13172, 19246, 11902))
        cells = ([(0xA3A0, 0, 1, 0x5B)] + [(0xA3A3, 1, n, 0x5C) for n in range(5, 0, -1)]
                 + [(0xA3A6, 0x42, 1, 0x5D), (0xA3A9, 3, 1, 0xDD)]
                 + [(0xA3AC, 4, n, 0x5E) for n in range(12, 0, -1)]
                 + [(0xA3AF, 0x95, 255, 0xDE)] * 2)
        q.put(d + 0x5F, -1408 & 0xFFFF, 2)
        q.put(d + 0x82, 6)
        for t, cycles in enumerate(expected, 1):
            q.db, q.d, q.p = 6, 0, 0x30
            q.put(d + 0xA5, q.byte(d + 0xA5) & ~1)
            q.put(0x9CC, 109 + t)
            held = not (16 <= t < 22)
            q.put(0xA8, 0x8000 | (direction if held else 0), 2)
            before = tuple(q.word(d + i + 1) * 256 + q.byte(d + i) for i in (4, 7))
            if t == 8:
                self.check_primary_slots(q, cycles)
            q.run(0xE52E, limit=700)
            q.trace = PlayerTrace(q)
            q.run(0x089428, limit=16000)
            self.assertEqual(cycles, q.trace.clocks())
            self.assertEqual(cells[t - 1], (q.word(d + 20), q.byte(d + 15), q.byte(d + 19), q.byte(d + 23)))
            vx, vy = sign * 376 * held, 0x553 - 64 * min(t, 21)
            self.assertEqual((0x24E if t < 22 else 8, vx & 0xFFFF, vy, 376),
                             tuple(q.word(d + k) for k in (2, 26, 28, 0x5C)))
            self.assertEqual((before[0] + vx, before[1] - vy) if t < 22 else before,
                             tuple(q.word(d + i + 1) * 256 + q.byte(d + i) for i in (4, 7)))
            self.assertEqual((int(t >= 8), int(t < 22), 4 * (t == 22), 2 * (t < 8), 2),
                             tuple(q.byte(d + k) for k in (0x35, 0x7E, 0x87, 0x8E, 0x8F)))
            if t == 8:
                self.assertEqual((1, 3, 120), tuple(q.byte(0x10D8 + k) for k in (0, 10, 60)))
                q.put(d + 0x7D, 1)

    def check_primary_slots(self, state, cycles):
        # $08:B05F searches all nine slots. Denial keeps both stocks.
        for occupied in (1, 2, 8, 9):
            q = Probe(self.image, db=6)
            q._ram, q._ports = state._ram.copy(), state._ports.copy()
            q.a, q.x, q.y, q.s = state.a, state.x, state.y, state.s
            q.db, q.d, q.p = 6, 0, 0x30
            for slot in range(occupied):
                q.put(0x10D8 + slot * 64, 1)
            q.run(0xE52E, limit=700)
            q.trace = PlayerTrace(q)
            q.run(0x089428, limit=16000)
            self.assertEqual(cycles + (174 * occupied if occupied < 9 else 238), q.trace.clocks())
            self.assertEqual((1, 0, 2) if occupied < 9 else (0, 2, 2),
                             tuple(q.byte(0x09D8 + k) for k in (0x35, 0x8E, 0x8F)))
            if occupied < 9:
                self.assertEqual((1, 3, 120), tuple(q.byte(0x10D8 + occupied * 64 + k) for k in (0, 10, 60)))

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
                    self.assertEqual(10 if dash else 8, p.byte(0x09A2))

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


    def test_counter_hunter_three_side_of_the_beam_clears_the_pipe_at_the_probe(self):
        p = foreground(self.image, 11)
        p.run(0x82A7, stop={0x82B4})
        p.run(0xCE41, limit=1400)
        for a, v in ((0x7F5E, 0), (0x6620, 0), (0x1F18, 9), (0x1FAE, 2),
                     (0x1FB4, 1), (0x1FD1, 16), (0x09D8, 1), (0x09FF, 16)):
            p.put(a, v)
        for a, v in ((0x1E5D, 1280), (0x1E60, 2048), (0x1E66, 1280), (0x1E68, 1280), (0x1E6C, 3072)):
            p.put(a, v, 2)
        d = 0x09D8
        for step in range(-1, 24):
            for a in (0x09D3, 0xA4, *range(0xE8, 0xEE)):
                p.put(a, 0)
            p.p |= 0x30
            p.run(0xCE73, limit=23000)
            if step == -1:
                self.assertIn(0x00E65B, p.trace)
                self.assertEqual(p.byte(d + 0x64), 8)
                continue
            self.assertEqual((p.word(d + 5), p.word(d + 8)), (1344, min(2223, 2048 + step * 8)))
            self.assertEqual((p.word(d + 28), p.byte(d + 2), p.byte(d + 3)),
                             (0xF800, 0x22, 4 if step == 23 else 2))
            self.assertEqual(p.byte(d + 0x64), max(0, 8 - step))
            self.assertEqual(0x08CD5E in p.trace, step >= 8)
            self.assertEqual(bool(p.byte(d + 0x2B) & 4), step >= 22)
            self.assertEqual(bool(p.byte(d + 0x5E) & 4), step >= 23)
            if step == 8:
                self.assertLess(p.trace.index(0x08C61F), p.trace.index(0x08CD5E))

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
