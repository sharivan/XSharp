"""P04. X3 ground arm handoff and shoulder interlocks before, during and after the volley."""
from copy import deepcopy
import os
import unittest

import annotated_routines as asm
from native_probe import Probe
from x3_task_work import CameraTrace, cost


D, CORE = 0x09D8, 0x10D8
SLOTS = range(CORE, CORE + 4 * 64, 64)
END = {CORE: 1175, CORE + 64: 1205, CORE + 128: 1203, CORE + 192: 1204}


def launch(image):
    """Already selected action $4A/00. Flat support, empty slots and a stationary camera."""
    p = Probe(image, d=D, db=6)
    for a, v in ((0x1FAE, 5), (0x1FCA, 0x40), (0x1FC8, 0x40), (D, 1), (D + 1, 2), (D + 2, 0x4A),
                 (0x09E9, 0x62), (0x0A41, 64), (0x0A66, 2), (0x0A67, 2), (0x0A47, 80), (0x0A28, 255),
                 (0x0A36, 4), (0x1FB2, 1)):
        p.put(a, v)
    for a, v in ((0x09DD, 2249), (0x09E0, 1167), (0x1E5D, 2121), (0x1E60, 1024)):
        p.put(a, v, 2)
    return p


def gate(p, left, edge):
    p.d = D
    p.put(D + 0x36, 32 if left else 0)
    p.put(D + 0x3A, 32 if edge else 0)
    p.run(0x04AFBF, limit=3000)
    return p.byte(0x0A0B)


def tick(p, t):
    p.d = D
    p.put(0x09CC, t)
    p.put(0x1F1E, 0)
    for a in (0xA4, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC):
        p.put(a, 0)
    p.run(0x048213, stop=(0x048244,), limit=5000)
    player = p.trace[:]
    p.d = 0
    p.run(0x00DB9F, limit=16000)
    return player, p.trace[:]


def live(t):
    return [a for a, end in END.items() if 1127 <= t < end]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class GroundExit(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_first_reader_is_retained_when_the_second_search_skips_a_busy_slot(self):
        for right, busy, expected in (
                (True, (), (7300, 20040, 20736, 24632)),
                (False, (), (7286, 20040, 20736, 24632)),
                (True, (0, 1), (7300, 20736, 21432, 25328)),
                (True, (0, 2), (7300, 20562, 21432, 25328))):
            with self.subTest(right=right, busy=busy):
                p = launch(self.image)
                if not right:
                    p.put(D + 17, 0x22)
                    p.put(D + 0x69, 0)
                for i in range(7):
                    tick(p, i)
                for slot in busy:
                    p.put(0x1818 + slot * 32, 1)
                p.d = D
                p.run(0x048213, stop=(0x048244,), limit=5000)
                p.d = 0
                p.trace = t = CameraTrace(p)
                p.run(0x00DB9F, limit=18000)
                c = [cost(*op, dest) for op, dest in zip(t.operations, t[1:] + [p.pc])]
                self.assertEqual(expected, tuple(sum(c[j:t.index(t[j-1] + 4, j)])
                                                 for j, pc in enumerate(t) if pc == 0x01C0E8))
                slots = [i for i in range(8) if i not in busy][:6]
                self.assertEqual([(50, 1), (50, 0)] * 3, [(p.byte(0x1822 + i * 32), p.byte(0x1823 + i * 32))
                                                          for i in slots])

    def test_last_arm_marker_and_offscreen_readers_still_block_the_shoulders(self):
        p = launch(self.image)
        previous = False
        for t in range(1120, 1275):
            left = any(first <= t <= last for first, last in (
                (1153, 1160), (1177, 1184), (1198, 1206), (1219, 1227), (1255, 1262)))
            selected = gate(p, left, left and not previous)
            previous = left
            self.assertEqual(selected, 0 if t < 1219 else 16 if t < 1255 else 14, t)
            self.assertEqual(0x04AFEF in p.trace, t == 1120 or t >= 1206, t)
            self.assertEqual(0x04B003 in p.trace, t in (1219, 1255), t)
            player, weapons = tick(p, t)
            self.assertEqual((p.d, p.db, p.m, p.ix), (0x12D8, 6, 8, 8))
            self.assertEqual((p.byte(0x0A0D), p.byte(0x0A55)), (len(live(t)),) * 2, t)
            self.assertEqual([s for s in SLOTS if p.byte(s)], live(t), t)
            self.assertEqual(p.byte(D + 0x7E) & 1, int(t < 1136), t)
            self.assertEqual(0x049CD9 in player, t == 1127, t)
            self.assertEqual(weapons.count(0x01C26B), 3 if t == 1127 else 0, t)
            self.assertEqual(0x01C248 in weapons, t == 1175, t)
            self.assertEqual(0x01C3B4 in weapons, t in (1203, 1204, 1205), t)
            for a in live(t):
                if a != CORE:
                    drain = END[a] - 30
                    self.assertEqual(p.byte(a + 1), 10 if t >= drain - 1 else 2, (a, t))
                    if t >= drain:
                        self.assertEqual((p.byte(a + 2), p.byte(a + 56)), (1, END[a] - t), (a, t))
            if t in (1135, 1136, 1137):
                action, script, image, duration = {
                    1135: (0x024A, 0xCDEE, 85, 7), 1136: (0, 0xCDEE, 85, 7), 1137: (0x0200, 0xCEBD, 0, 80),
                }[t]
                self.assertEqual((p.word(0x09DA), p.word(0x09EC), p.byte(0x09EF) & 127, p.byte(0x09EB)),
                                 (action, script, image, duration))
                self.assertEqual(0x049477 in player, t == 1136)
                self.assertEqual(0x04A6F0 in player, t == 1136)
            self.assertEqual(p.byte(0x0A28), 255, t)
            if t >= 1127:
                self.assertEqual(p.byte(0x1F44), 96, t)

    def test_injected_fresh_edges_on_both_sides_of_the_two_gates(self):
        p = launch(self.image)
        for t in range(1120, 1207):
            if t in (1121, 1126, 1127, 1128, 1205, 1206):
                q = deepcopy(p)
                self.assertEqual(gate(q, True, True), 16 if t == 1206 else 0, t)
                self.assertEqual(0x04AFDE in q.trace, t <= 1127 or t == 1206, t)
                self.assertEqual(0x04B003 in q.trace, t == 1206, t)
                self.assertEqual((q.byte(0x0A0D), q.byte(0x0A56) & 1), (len(live(t - 1)), int(t <= 1128)))
            gate(p, False, False)
            tick(p, t)
