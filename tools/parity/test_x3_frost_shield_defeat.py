"""Carried Frost Shield feedback and the later projectile scan, US X3."""
from copy import deepcopy
import os
import unittest

from test_x3_frost_receiver_order import BODY, receiver, visit
from test_x3_frost_scan import ARM, SHOT, _point, _slot, arm_ready
from x3_task_work import CameraTrace, asm, cost


def measured(cpu, page, entry):
    cpu.trace = trace = CameraTrace(cpu)
    visit(cpu, page, entry)
    clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [cpu.pc])]
    return trace, clocks


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class ShieldDefeat(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.ready = arm_ready(asm.load_game("X3"))

    def test_feedback_reads_the_retained_speed_and_repeats_the_pair(self):
        for facing in (43, 107):
            for side, dx in ((38, 12), (102, 18)):
                for dy in (-8, 0, 8):
                    for vx, expected in ((-200, 3330), (0, 3356), (200, 3266)):
                        with self.subTest(facing=facing, side=side, dy=dy, vx=vx):
                            p = deepcopy(self.ready)
                            p.put(ARM+1, 6)
                            p.put(ARM+17, side)
                            p.put(ARM+26, vx & 65535, 2)
                            receiver(p, BODY, 5, 4, dx=dx, dy=dy)
                            p.put(BODY+2, 4)
                            p.put(BODY+10, 6)
                            p.put(BODY+17, facing)
                            p.put(BODY+32, 0xBCD3, 2)
                            trace, clocks = measured(p, BODY, 0x04CB74)
                            begin = trace.index(0x04CEDC)
                            pair = trace.index(0x04CC5C, begin)
                            end = trace.index(0x04D788, pair)
                            self.assertEqual(2, trace.count(0x04CC5C))
                            self.assertEqual(128, p.byte(BODY+39))
                            self.assertEqual(expected + (24 if facing == 107 else 0),
                                             sum(clocks[begin:pair]) + sum(clocks[end:]))

    def test_late_clear_returns_before_any_subsequent_candidate(self):
        for position in (0, 1, 3, 5, 7):
            for previous in range(position+1):
                with self.subTest(position=position, previous=previous):
                    p = deepcopy(self.ready)
                    p.put(ARM+17, 102)
                    x, y = _point(p, ARM)
                    for i in range(previous):
                        _slot(p, SHOT+64*i, x-120, y, 0xD17D, actor=4)
                    target = SHOT+64*position
                    for i in range(position, 8):
                        page = SHOT+64*i
                        _slot(p, page, x+18, y-7, 0xD173, actor=4)
                        p.put(page+17, 235)
                    trace, clocks = measured(p, ARM, 0x04CC0E)
                    pairs = sum(sum(clocks[i:trace.index(0x04CC28, i)])
                                for i, pc in enumerate(trace) if pc == 0x04CC5C)
                    self.assertEqual(previous+1, trace.count(0x04CC5C))
                    self.assertEqual(0, p.word(target))
                    if position < 7:
                        self.assertEqual(1, p.word(target+64))
                    self.assertEqual(676 + 202*position + 110*previous, sum(clocks) - pairs)

    def test_crablaster_feedback_uses_the_second_pair_for_either_form(self):
        for family, box, side, speed, dx, dy, work, turn in (
                (13, 0xB9F4, 38, -200, -42, 5, 3258, 24),
                (13, 0xB9F4, 102, 200, 44, 5, 3266, 24),
                (22, 0xBACA, 38, -200, -34, 0, 3258, 24),
                (22, 0xBACA, 38, -200, -20, 28, 3328, 0),
                (22, 0xBACA, 38, 0, -20, -28, 3368, 0),
                (22, 0xBACA, 38, 0, -6, 0, 2928, 0),
                (22, 0xBACA, 38, 0, 0, 0, 2928, 0),
                (22, 0xBACA, 38, 0, 6, 0, 2842, 0),
                (22, 0xBACA, 102, 200, 34, 0, 3266, 24)):
            for facing in (45, 109):
                with self.subTest(family=family, speed=speed, dx=dx, dy=dy, facing=facing):
                    p = deepcopy(self.ready)
                    p.put(ARM+10, family)
                    p.put(ARM+17, side)
                    p.put(ARM+26, speed & 65535, 2)
                    p.put(ARM+32, box, 2)
                    receiver(p, BODY, 12, dx=dx, dy=dy)
                    p.put(BODY+17, facing)
                    trace, clocks = measured(p, BODY, 0x04CB74)
                    begin = trace.index(0x04CEDC)
                    pair = trace.index(0x04CC5C, begin)
                    end = trace.index(0x04D788, pair)
                    self.assertEqual((2, 128, 6), (trace.count(0x04CC5C), p.byte(BODY+39), p.byte(ARM+1)))
                    self.assertEqual(work + (turn if facing == 109 else 0),
                                     sum(clocks[begin:pair]) + sum(clocks[end:]))
