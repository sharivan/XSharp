"""Check the X3 effect $33 gate and the count-dependent palette copy."""
import os
import unittest

from native_probe import Probe
from test_x2_airborne_buster_work import cost
from test_x3_task_resume import asm
from x3_task_work import CameraTrace


def sample(image, page, program, cursor, x, y, health, timer):
    p = Probe(image, d=page, db=6)
    start = int.from_bytes(asm.read(image, 0x058000 + 2 * program, 2), "little")
    base, count = asm.read(image, 0x050000 + start, 2)
    for offset, value in ((0, 129), (1, 4), (10, 51), (11, program), (15, base), (19, timer), (24, count)):
        p.put(page + offset, value)
    p.put(page + 20, start + 2 + 3 * cursor, 2)
    p.put(0x09DD, x, 2)
    p.put(0x09E0, y, 2)
    p.put(0x09FF, health)
    p.trace = CameraTrace(p)
    p.run(0x02FE6C, limit=2000)
    clocks = sum(cost(*op, dest) for op, dest in zip(p.trace.operations, p.trace[1:] + [p.pc]))
    return p.byte(page + 19), p.word(page + 20) - (start + 2), clocks


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3PaletteProgramWork(unittest.TestCase):
    def test_effect_gate_and_loop(self):
        image = asm.load_game("X3")
        for args, next_timer, offset, normal, aligned in (
                ((3, 0, 255, 255, 128, 1), 1, 0, 366, 360),
                ((3, 1, 255, 255, 1, 1), 1, 3, 656, 644),
                ((3, 1, 2943, 255, 1, 1), 1, 3, 718, 706),
                ((3, 1, 256, 255, 1, 1), 1, 3, 820, 808),
                ((3, 1, 2942, 1535, 1, 1), 1, 3, 882, 870),
                ((3, 1, 2942, 1534, 1, 0), 255, 3, 1066, 1048),
                ((3, 0, 256, 256, 1, 1), 16, 3, 2992, 2926),
                ((4, 7, 256, 256, 1, 1), 16, 0, 5874, 5784),
                ((0x35, 1, 256, 512, 1, 1), 4, 6, 2750, 2684),
                ((0x35, 2, 256, 512, 1, 1), 4, 0, 2970, 2880),
                ((0x36, 2, 256, 1280, 1, 1), 63, 9, 5896, 5830),
                ((0x36, 3, 256, 1280, 1, 1), 4, 0, 6116, 6026)):
            for page, clocks in ((0x1818, normal), (0x1900, aligned)):
                with self.subTest(page=page, args=args):
                    self.assertEqual((next_timer, offset, clocks), sample(image, page, *args))
