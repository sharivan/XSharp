"""P04. X3 action changes at the three first historical raw-state differences."""
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_scenes import HEART, NEONS, SCENES, TORNADO, load_scene, word
from native_x3_frost_post import FrostPost, Trace, WAIT
from test_x3_wall_requests import coordinates


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


@unittest.skipUnless(ROOT, "Requires private Catfish scenes and input archives")
class MovieInputs(unittest.TestCase):
    def test_all_six_registered_sources_agree_with_the_controller_latch(self):
        inputs = 0
        for name in SCENES:
            with self.subTest(name=name):
                scene = load_scene(ROOT, name)
                for t in range(1, len(scene)):
                    self.assertEqual(scene.pad(t), word(scene.sample(t), 0xA8), t)
                    inputs += 1
        self.assertEqual(inputs, 11449)


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA and private Catfish scenes")
class WallPosts(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_request_then_preparation_from_the_previous_slide(self):
        for name, first, last, requests in (
            (TORNADO, 867, 885, (869,)),
            (HEART, 207, 225, (209,)),
            (NEONS, 47, 75, (49, 58)),
        ):
            with self.subTest(name=name):
                scene = load_scene(ROOT, name)
                p = FrostPost(self.image, scene.sample(first - 1))
                accepted = []
                for t in range(first, last + 1):
                    position = coordinates(p)
                    old_action = p.word(0x09DA)
                    # The previous poll PC survives near the top of the scheduler stack.
                    # Supply only that phase and the independently decoded P1 word.
                    poll = word(scene.sample(t), 0x02FD)
                    p.trace = Trace(p)
                    p.resume(scene.pad(t), poll)
                    p.trace = []
                    p.run(0x9987, stop=(WAIT,), limit=70000)
                    self.assertEqual(p.pc, WAIT)
                    scene.check(p, t)
                    if 0x04A78A in p.trace:
                        accepted.append(t)
                        self.assertEqual(old_action, 0x0410 if t == 58 else 0x0212)
                        self.assertEqual(p.word(0x09DA), 0x0010)
                        self.assertEqual(coordinates(p), position)
                        self.assertNotIn(0x048844, p.trace)
                    if t - 1 in requests:
                        self.assertIn(0x048873, p.trace)
                        self.assertEqual((p.word(0x09DA), p.byte(0x0A26)), (0x0210, 3))
                    if t - 5 in requests:
                        self.assertIn(0x048898, p.trace)
                        self.assertEqual((p.word(0x09DA), p.byte(0x0A26)), (0x0410, 8))
                        self.assertEqual(coordinates(p), position)
                        vx = (-376 if name != NEONS else 885 if t == 63 else 376)
                        self.assertEqual((p.word(0x09F2), p.word(0x09F4)), (vx & 65535, 1363))
                    if name == TORNADO and t in (869, 870, 874, 875, 881, 882, 883):
                        expected = {
                            869: (416017, 287777, 0x29, 3), 870: (416017, 287777, 0x2F, 3),
                            874: (416017, 287777, 0x30, 255), 875: (415641, 286478, 0x30, 254),
                            881: (413385, 280028, 0x30, 248), 882: (413385, 280028, 0x22, 4),
                            883: (413761, 279177, 0x22, 3),
                        }
                        self.assertEqual((*coordinates(p), p.byte(0x09EF) & 127, p.byte(0x09EB)), expected[t])
                self.assertEqual(tuple(accepted), requests)


if __name__ == "__main__":
    unittest.main()
