"""Isolate the X3 $01:84C1 charge effect from animation and visibility."""
import os
import unittest

from native_probe import Probe
from test_x2_airborne_buster_work import cost
from test_x3_task_resume import asm
from x3_task_work import CameraTrace


def sample(image, page, first, health, weapon, counter, phase, zero, arms, saber):
    p = Probe(image, d=page, db=6)
    for address, value in ((0x9FF, health), (0xA0B, weapon), (0xA2F, counter), (0xA30, phase),
                           (0xA8E, zero), (0xA8F, saber), (0x1FD1, 2 * arms)):
        p.put(address, value)
    for offset, value in ((0, 255), (1, 0 if first else 1), (10, 1), (18, 2), (19, 1),
                          (22, 0x6F), (23, 0x84), (30, 7), (31, 0)):
        p.put(page + offset, value)
    p.put(page + 20, 0xDA95, 2)
    p.put(0x9DD, 88, 2)
    p.put(0x9E0, 109, 2)
    p.trace = CameraTrace(p)
    p.run(0x0184C1, limit=2000)
    costs = [cost(*op, after) for op, after in zip(p.trace.operations, p.trace[1:] + [p.pc])]
    work = sum(costs)
    for calls in (p.trace.display.calls, p.trace.visibility.calls):
        for start, stop, *_ in calls:
            work -= sum(costs[start:stop])
    return p.byte(page + 30), bool(p.byte(page)), work


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3ChargeParticleWork(unittest.TestCase):
    def test_counter_and_branch_costs(self):
        image = asm.load_game("X3")
        for inputs, value, alive, ordinary, aligned in (
                ((128, 0, 42, 4, 0, 1, 0), 42, False, 480, 450),
                ((1, 0x12, 42, 4, 0, 1, 0), 42, False, 544, 514),
                ((1, 0, 42, 2, 0, 1, 0), 41, False, 730, 688),
                ((1, 0, 42, 12, 0, 1, 0), 41, False, 704, 662),
                ((1, 14, 140, 2, 0, 1, 0), 140, False, 856, 802),
                ((1, 0, 0, 4, 0, 0, 0), 255, True, 1100, 1040),
                ((1, 0, 81, 4, 0, 0, 0), 80, True, 1064, 992),
                ((1, 14, 80, 4, 0, 1, 0), 80, True, 1128, 1050),
                ((1, 14, 139, 4, 0, 1, 0), 139, True, 1280, 1208),
                ((1, 14, 140, 4, 0, 1, 0), 140, True, 1396, 1306),
                ((1, 14, 141, 4, 0, 0, 0), 140, True, 1226, 1154),
                ((1, 0, 141, 4, 0, 1, 0), 140, True, 1270, 1192),
                ((1, 0, 142, 4, 0, 1, 0), 141, True, 1216, 1150),
                ((1, 0, 201, 10, 0, 1, 0), 200, True, 1264, 1198),
                ((1, 0, 201, 10, 0, 1, 1), 200, True, 1310, 1238),
                ((1, 0, 201, 10, 1, 0, 1), 200, True, 1252, 1180)):
            for page, steady, setup in ((0xB48, ordinary, 1538), (0xC00, aligned, 1424)):
                for first in (False, True):
                    with self.subTest(page=page, first=first, inputs=inputs):
                        result = sample(image, page, first, *inputs)
                        self.assertEqual((value, alive, steady + (setup if first else 0)), result)

    def test_first_update_samples_the_vacant_slot_and_ticks_its_new_script(self):
        image = asm.load_game("X3")
        for page in (0x0B48, 0x0B68, 0x0CA8):
            for previous in (0, 14, 16):
                with self.subTest(page=page, previous=previous):
                    p = Probe(image, d=page, db=6)
                    for address, value in ((0x09FF, 21), (0x0A0B, 14), (0x0A2F, 20), (0x0A30, 4),
                                           (0x1FD1, 2), (page, 255), (page+10, 1), (page+31, previous)):
                        p.put(address, value)
                    p.put(0x09DD, 88, 2)
                    p.put(0x09E0, 109, 2)
                    p.trace = trace = CameraTrace(p)
                    p.run(0x0184C1, limit=2000)
                    clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc])]
                    (a, b, *_), = trace.display.calls
                    (u, v, *_), = trace.visibility.calls
                    self.assertEqual(806, sum(clocks[a:b]))
                    self.assertEqual(1538 + 1216 + (64 if previous != 14 else 0),
                                     sum(clocks) - sum(clocks[a:b]) - sum(clocks[u:v]))
                    self.assertEqual((14, 1, 1), (p.byte(page+31), p.byte(page+23) & 127, p.byte(page+19)))
