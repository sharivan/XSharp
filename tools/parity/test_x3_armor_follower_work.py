"""X3 USA $01:836B timing for initialized, suppressed and rebound armor."""
import os
import unittest

from native_probe import Probe
from test_x2_airborne_buster_work import PlayerTrace, cost
from test_x3_task_resume import asm


def visit(image, page, ordinal, control, y):
    p = Probe(image, d=page, db=6)
    p.y = y
    p.put(0x9DD, 0x1234, 2)
    p.put(0x9E0, 0xFEDC, 2)
    for addr, value in ((14, 0x81), (17, 0xC9), (23, 0xD3), (25, 0x6F)):
        p.put(0x9D8 + addr, value)
    for addr, value in ((0, 0xFF), (1, control), (4, 0xAA), (7, 0xBB), (11, ordinal),
                        (14, 0xAB), (16, 0x5D), (17, 0xB7), (22, 0x75), (23, 0x91),
                        (24, 0x68), (25, 0xA2)):
        p.put(page + addr, value)
    p.trace = PlayerTrace(p)
    p.run(0x01836B)
    clocks = sum(cost(*op, dest) for op, dest in zip(p.trace.operations, p.trace[1:] + [p.pc]))
    fields = tuple(p.byte(page + i) for i in (1, 14, 17, 22, 23, 24, 25))
    return fields, p.word(page + 5), p.word(page + 8), p.byte(page + 4), p.byte(page + 7), clocks


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3ArmorFollowerWork(unittest.TestCase):
    def test_all_fixed_pages_and_both_sign_boundaries(self):
        image = asm.load_game("X3")
        for ordinal in range(3):
            natural = 0xAE8 + 32 * ordinal
            for control in (0, 1, 127, 128, 255):
                if control == 0:
                    fields = (1, 0x81, 0xC9, 0x5D + ordinal, 0xD3, 0, 0x6F)
                    aligned, ordinary = 644, 716
                elif control < 128:
                    fields = (control, 0x81, 0xC9, 0x75, 0xD3, 0x68, 0x6F)
                    aligned, ordinary = 502, 544
                else:
                    fields = (control, 0, 0xB7, 0x75, 0x91, 0x68, 0xA2)
                    aligned, ordinary = 108, 120
                x, y = (0x1234, 0xFEDC) if control < 128 else (0, 0)
                # The sheet index comes from +0B even if Y holds another value.
                for page, index, clocks in ((natural, ordinal, ordinary), (natural, 6, ordinary),
                                            (0xC00, ordinal, aligned)):
                    with self.subTest(page=page, index=index, control=control):
                        self.assertEqual((fields, x, y, 0xAA, 0xBB, clocks),
                                         visit(image, page, ordinal, control, index))
