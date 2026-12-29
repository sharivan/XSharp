"""P04. X3 USA Catfish opening and climb with paired interrupt positions."""
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_scenes import BEGIN, CLIMB, load_scene
from native_x3_catfish_tasks import INTERRUPTS, WAIT, replay


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA and private Catfish scenes")
class CatfishTasks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_opening_seven_interruptions(self):
        scene = load_scene(ROOT, BEGIN)
        held = []
        for first, last in ((527, 542), (860, 900)):
            for t, p in replay(self.image, scene, first, last):
                if p.pc != WAIT:
                    held.append(t + 1)
                if t == 537:
                    self.assertEqual((p.pc, p.a, p.word(0x0D5D)), (0x038F9C, 1224, 1224))
                if t == 880:
                    self.assertEqual((p.pc, p.s, p.x), (0x038F2C, 0x0133, 0x0D98))
        self.assertEqual(held, list(INTERRUPTS[BEGIN]))

    def test_climb_from_initial_observation_through_all_eight_holds(self):
        scene = load_scene(ROOT, CLIMB)
        held = []
        for t, p in replay(self.image, scene, 1, 257):
            if p.pc != WAIT:
                held.append(t + 1)
            if t == 111:
                self.assertEqual((p.byte(0x0DB0), p.byte(0x0DA9) & 0x3F), (0x90, 0x2D))
            elif t == 154:
                self.assertEqual(p.trace.count(0x018790), 6)
                for s in range(0x1858, 0x1918, 32):
                    self.assertEqual((p.byte(s), p.byte(s + 10)), (0x88, 0x32))
                    parent = p.word(s + 12)
                    self.assertEqual(p.byte(parent + 10), 0x1D)
                    self.assertEqual(p.word(s + 26), p.word(parent + 0x39))
                    delay = (16, 24)[p.byte(s + 11)]
                    offset = (p.byte(parent + 0x3D) - delay) & 255
                    entry = 0x7F0000 + p.word(s + 26) + offset
                    self.assertEqual((p.word(s + 5), p.word(s + 8), p.byte(s + 18)),
                                     (p.word(entry), p.word(entry + 2), p.byte(entry + 4)))
            elif t in (238, 241):
                self.assertEqual((p.s, p.byte(0x0AF6)), (0x0133, 1))
        self.assertEqual(held, list(INTERRUPTS[CLIMB]))

    def test_platform_admission_support_and_camera_in_one_run(self):
        scene = load_scene(ROOT, CLIMB)
        support, submitted = [], []
        for t, p in replay(self.image, scene, 645, 855):
            if t == 650:
                self.assertEqual((p.word(0x0D18), p.word(0x0D22), p.word(0x0D24)), (1, 0x37, 0xFA34))
            if t == 651:
                self.assertIn(0x01CBBB, p.trace)
                self.assertEqual((p.byte(0x0D29), p.byte(0x0D30)), (0x2B, 0x30))
            if 0x01CC7C in p.trace:
                support.append(t)
                self.assertEqual((p.byte(0x0D44), p.byte(0x0A04), p.word(0x09E0), p.byte(0x09DF)),
                                 (0x81, 4, 867, 115))
            if t == 780:
                self.assertEqual((p.byte(0x0A04), p.byte(0x0A36), p.word(0x09F4)), (0, 4, 1299))
            if t >= 650 and p.byte(0x0D26) & 0x80:
                submitted.append(t)
        self.assertEqual(support, list(range(769, 780)))
        self.assertEqual(submitted, list(range(652, 839)))


if __name__ == "__main__":
    unittest.main()
