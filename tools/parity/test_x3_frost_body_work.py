"""Test the ordinary shield outside the five nested service intervals."""
import os
import unittest

from native_probe import Probe
from test_x2_airborne_buster_work import cost
from test_x3_task_resume import asm
from x3_task_work import CameraTrace


def body(image, page, phase, *, right=False, speed=0, disabled=0, timer=4, flags=0, previous=0,
         outside=False, landing=False, routine=2):
    p = Probe(image, d=page, db=6)
    for offset, value in ((0, 1), (1, routine), (2, phase), (5, 80), (8, 100), (10, 0x0D),
                          (14, 1), (16, 255), (17, 64 if right else 0), (22, 16), (30, 32 if phase == 4 else 0),
                          (31, (240 if right else 16) if phase == 2 else 0), (48, disabled), (55, previous),
                          (56, 255), (58, timer), (59, 2)):
        p.put(page + offset, value)
    p.put(0x1E5D, 1024 if outside else 0, 2)
    p.put(page + (28 if phase == 4 else 26), speed & 0xFFFF, 2)
    limit = -1536 if phase == 4 else 1024 if right else -1024
    p.put(page + 60, limit & 0xFFFF, 2)
    floor = 4 if landing or phase in (6, 8, 10) else 0
    # The tests control terrain and script results. The production
    # projection has to reproduce both services on its own.
    hooks = {0x04C0F7: lambda q: q.put(q.d + 43, floor), 0x04B94A: lambda q: q.put(q.d + 15, flags)}
    p.trace = CameraTrace(p)
    p.run(0x01A672, hooks=hooks, limit=2000)
    clocks = [cost(*op, dest) for op, dest in zip(p.trace.operations, p.trace[1:] + [p.pc])]
    work = sum(clocks)
    for calls in (p.trace.display.calls, p.trace.motion.calls, p.trace.visibility.calls):
        for start, stop, *_ in calls:
            work -= sum(clocks[start:stop])
    return p.byte(page + 1), p.byte(page + 2), work


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3FrostBodyWork(unittest.TestCase):
    def test_contact_and_motion(self):
        image = asm.load_game("X3")
        for args, routine, phase, ordinary, aligned in (
                (dict(phase=2, right=True, speed=1008), 2, 2, 1046, 974),
                (dict(phase=2, right=True, speed=1024), 2, 2, 1078, 1000),
                (dict(phase=2, speed=-960), 2, 2, 1056, 984),
                (dict(phase=2, speed=-1008), 2, 2, 1078, 1000),
                (dict(phase=2, speed=-1024, outside=True), 10, 2, 1118, 1034),
                (dict(phase=4, speed=-1503), 2, 4, 854, 794),
                (dict(phase=4, speed=-1504), 2, 4, 886, 820),
                (dict(phase=4, speed=-1530, landing=True), 2, 6, 968, 890),
                (dict(phase=4, disabled=8), 2, 4, 892, 826),
                (dict(phase=6), 2, 6, 914, 854),
                (dict(phase=6, flags=1), 2, 6, 1574, 1508),
                (dict(phase=6, flags=2), 2, 6, 1052, 986),
                (dict(phase=6, flags=128), 2, 8, 2340, 2184),
                (dict(phase=8, flags=1, previous=1), 2, 8, 954, 888),
                (dict(phase=8, flags=129, previous=1), 2, 10, 1990, 1894),
                (dict(phase=10, timer=1), 2, 10, 734, 674),
                (dict(phase=12, timer=1), 10, 12, 406, 370),
                (dict(phase=12, timer=2), 2, 12, 846, 786),
                (dict(phase=2, routine=4), 10, 2, 438, 396),
                (dict(phase=2, routine=6), 10, 2, 438, 396),
                (dict(phase=2, routine=10), 0, 0, 394, 364),
                (dict(phase=4, routine=10, disabled=8), 0, 0, 394, 364),
                (dict(phase=8, routine=10, previous=1), 0, 0, 394, 364),
                (dict(phase=12, routine=10, disabled=1), 0, 0, 394, 364)):
            for page, clocks in ((0x10D8, ordinary), (0x1100, aligned)):
                with self.subTest(page=page, **args):
                    self.assertEqual((routine, phase, clocks), body(image, page, **args))
