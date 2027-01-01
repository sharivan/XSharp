"""Check $01:A80E and all four effect searches before the fragment dispatch."""
import os
import unittest

from native_probe import Probe
from test_x2_airborne_buster_work import cost
from test_x3_task_resume import asm
from x3_task_work import CameraTrace


def impact(image, page, routine, mask):
    p = Probe(image, d=page, db=6)
    for offset, value in ((0, 1), (1, routine), (2, 2), (5, 88), (8, 81),
                          (10, 13), (14, 1), (16, 255), (17, 0x66), (22, 16), (27, 4), (56, 255)):
        p.put(page + offset, value)
    p.put(0xA82, 255)
    p.put(0x9D6, 0xFF55, 2)
    for slot in range(40):
        p.put(0x1818 + 32 * slot, (mask >> slot) & 1)
    p.trace = CameraTrace(p)
    p.run(0x01A672, limit=3000)
    clocks = [cost(*op, dest) for op, dest in zip(p.trace.operations, p.trace[1:] + [p.pc])]
    (start, stop, _), = p.trace.visibility.calls
    used = tuple(i for i in range(40) if p.byte(0x1818 + 32 * i) and not (mask >> i) & 1)
    return (p.trace.count(0x02D859), used, p.byte(0xA82), p.word(0x9D6),
            p.byte(page + 1), p.byte(page + 2), sum(clocks) - sum(clocks[start:stop]))


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3FrostBurstWork(unittest.TestCase):
    def test_charged_parent_waits_for_fragments_before_releasing_the_arm(self):
        image = asm.load_game("X3")
        for page in (0x10D8, 0x1100, 0x1118):
            for fragments, phase, aligned, unaligned in ((4, 0, 208, 220), (1, 0, 208, 220), (0, 1, 240, 258)):
                with self.subTest(page=page, fragments=fragments):
                    p = Probe(image, d=page, db=6)
                    for offset, value in ((0, 1), (1, 10), (10, 22), (14, 1), (17, 38),
                                          (22, 16), (23, 53), (32, 202), (33, 186), (39, 255)):
                        p.put(page+offset, value)
                    p.put(0x0A82, fragments)
                    p.put(0x1F35, 1)
                    p.trace = trace = CameraTrace(p)
                    p.run(0x01BAC8, limit=1200)
                    cycles = sum(cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc]))
                    self.assertEqual(unaligned if page & 255 else aligned, cycles)
                    self.assertEqual((10, phase, 1), (p.byte(page+1), p.byte(page+2), p.byte(0x1F35)))
                    self.assertNotIn(0x04CC0E, trace)

    def test_vacancies_and_saturation(self):
        image = asm.load_game("X3")
        for mask, added, ordinary, aligned in (
                (0, (0, 1, 2, 3), 10372, 10042),
                (3, (2, 3, 4, 5), 11764, 11434),
                (0x5555555555, (1, 3, 5, 7), 12112, 11782),
                ((1 << 36) - 1, (36, 37, 38, 39), 35428, 35098),
                ((1 << 37) - 1, (37, 38, 39), 35164, 34864),
                ((1 << 38) - 1, (38, 39), 34726, 34456),
                ((1 << 39) - 1, (39,), 34114, 33874),
                ((1 << 40) - 1, (), 33328, 33118)):
            for page, work in ((0x10D8, ordinary), (0x1100, aligned)):
                for routine in (4, 6):
                    with self.subTest(page=page, mask=mask, routine=routine):
                        actual = impact(image, page, routine, mask)
                        self.assertEqual((4, added, (255 + len(added)) & 255, 0xFF55, 2, 4, work), actual)
