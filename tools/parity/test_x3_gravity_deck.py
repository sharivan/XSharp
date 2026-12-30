"""P04. X3 Catfish's stationary Gravity Well platform and camera bounds."""
import os
import unittest

import annotated_routines as asm
import native_object_programs as objects
from native_probe import Probe
from test_x3_water_math import markers, place


SLOT = 0x0D18
FLAG = 0x7EFA34


def deck(image):
    """Supply the successful stage 05 placement and the original set 04 bookkeeping."""
    event = markers(image, 5)[10]
    if (event.kind, event.selector, event.parameter, event.x, event.y) != (3, 0x37, 0, 1080, 896):
        raise ValueError("Expected stage 05 placement 10")
    task, _ = objects.probe_set("X3", image, objects.catalogue("X3", image), 5, 4)
    p = Probe(image, db=6)
    for address, value in task.writes:
        if address in (0x7F8270, 0x7F8370):
            p.put(address, value)
    if (p.byte(0x7F8270), p.byte(0x7F8370)) != (0x30, 0x2B):
        raise ValueError("Expected the deck metadata from stage 05 set 04")
    place(p, SLOT, event)
    p.put(0x09FF, 22)
    p.put(0x09F8, 0xB404, 2)
    p.put(0x09DD, 1424, 2)
    p.put(0x09E0, 1167, 2)
    return p


def visit(p, x, y, gate):
    """Only the enemy pass, with no other live enemy or active field."""
    p.d = 0
    p.put(0x1E5D, x, 2)
    p.put(0x1E60, y, 2)
    p.put(0x1F27, gate)
    for address in (0x09D3, *range(0xE8, 0xEE)):
        p.put(address, 0)
    p.run(0x00D9CB, stop=(0x00D9D8,), limit=1600)
    if (p.pc, p.db, p.m, p.ix) != (0x00D9D8, 6, 8, 8):
        raise ValueError("Unexpected enemy pass exit")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA image")
class GravityDeck(unittest.TestCase):
    def test_initialization_range_edges_and_restricted_redraw(self):
        p = deck(asm.load_game("X3"))
        self.assertEqual((p.word(SLOT), p.word(SLOT + 12), p.byte(FLAG)), (1, 0xFA34, 1))
        visit(p, 1024, 641, 0)
        self.assertIn(0x01CBBB, p.trace)
        self.assertNotIn(0x01CC5A, p.trace)
        self.assertEqual((p.word(SLOT), p.word(SLOT + 2), p.word(SLOT + 0x20)), (0x0201, 0, 0xC5D4))
        self.assertEqual((p.byte(SLOT + 0x11), p.byte(SLOT + 0x18)), (0x2B, 0x30))
        self.assertEqual((p.word(SLOT + 0x36), p.word(SLOT + 0x14), p.byte(SLOT + 0x13)), (896, 0xA04B, 60))
        for x, y, admitted in (
            (1024, 641, True), (1024, 640, False), (1024, 928, True), (1024, 929, False),
            (1296, 1024, False), (1112, 896, True), (1113, 896, False), (792, 896, False), (793, 896, True),
        ):
            with self.subTest(camera=(x, y)):
                timer = p.byte(SLOT + 0x13)
                visit(p, x, y, 0)
                self.assertIn(0x02D65F if admitted else 0x02D658, p.trace)
                self.assertLess(p.trace.index(0x01CC5E), p.trace.index(0x01CCBF))
                self.assertEqual(p.byte(SLOT + 0x0E), 0x81 if admitted else 0)
                self.assertEqual(p.byte(SLOT + 0x13), timer - 1)
                self.assertEqual(p.byte(SLOT + 0x2C), 0x80)
                visit(p, x, y, 1)
                self.assertIn(0x00D9D0, p.trace)
                self.assertNotIn(0x01CBA9, p.trace)
                self.assertEqual(0x00DCF9 in p.trace, admitted)
                self.assertEqual(p.byte(SLOT + 0x13), timer - 1)
                self.assertEqual((p.word(SLOT), p.word(SLOT + 5), p.word(SLOT + 8), p.byte(FLAG)),
                                 (0x0201, 1080, 896, 1))


    def test_stationary_top_contact_sets_support_and_limits_the_correction(self):
        p = deck(asm.load_game("X3"))
        visit(p, 1024, 768, 0)
        for y, adjusted, supported in ((866, 866, False), (867, 867, True), (868, 867, True),
                                       (869, 867, True), (871, 869, True)):
            with self.subTest(y=y):
                p.put(0x09DD, 1094, 2)
                p.put(0x09DF, 115)
                p.put(0x09E0, y, 2)
                p.put(0x09DA, 0x0208, 2)
                p.put(0x0A04, 0)
                visit(p, 1024, 768, 0)
                self.assertEqual(0x04C021 in p.trace, supported)
                self.assertEqual(0x01CC7C in p.trace, supported)
                self.assertEqual((p.byte(0x0A04), p.byte(SLOT + 0x2C)), (4, 0x81) if supported else (0, 0x80))
                self.assertEqual((p.word(0x09DD), p.word(0x09E0), p.byte(0x09DF)), (1094, adjusted, 115))


if __name__ == "__main__":
    unittest.main()
