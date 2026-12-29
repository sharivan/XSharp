"""P04. Explicit landing entries across all six private X3 Catfish scenes."""
from collections import Counter
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_replay import vectors
from native_x3_catfish_scenes import FROST, SCENES, TORNADO, load_scene, word
from native_x3_catfish_scheduler import TaskProbe, replay_tasks


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
D = 0x09D8
# First landing sample, integer Y correction on the prior pass, final Y
# fraction, speed (+down), first landing image and retained firing timer.
LANDINGS = {
    FROST: (
        (3023, 3, 242, 1344, 37, 21),
        (3144, 4, 174, 1344, 37, 23),
        (3531, 1, 156, 768, 37, 17),
        (3593, 4, 122, 1408, 28, 255),
        (4130, 3, 161, 832, 37, 20),
        (4156, 4, 2, 896, 28, 255),
        (5399, 4, 126, 1344, 37, 7),
    ),
    TORNADO: (
        (276, 1, 131, 1216, 37, 15),
        (1326, 1, 139, 576, 28, 255),
        (1553, 4, 64, 1344, 28, 255),
        (1905, 5, 155, 1344, 28, 255),
    ),
}


def entries(scene):
    return tuple(t for t in range(1, len(scene))
                 if word(scene.sample(t - 1), D + 2) == 0x0208 and word(scene.sample(t), D + 2) == 0x020A)


class LandingProbe(TaskProbe):
    def __init__(self, image, initial):
        super().__init__(image, initial)
        self.floor = []
        self.selectors = []
        p = self

        class Trace(list):
            def append(self, pc):
                if pc in (0x04B597, 0x04B59B):
                    p.floor.append((pc, p.word(D + 8), p.byte(D + 7), p.word(D + 28), p.byte(D + 43)))
                if pc == 0x04B8F4 and p.d == D:
                    p.selectors.append(p.a & 255)
                super().append(pc)

        self.trace = Trace()


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires private X3 scenes and US ROM")
class LandingVisits(unittest.TestCase):
    def test_floor_correction_entry_and_requests(self):
        image = asm.load_game("X3")
        transitions, rebinds = Counter(), []
        for name in SCENES:
            scene = load_scene(ROOT, name)
            wanted = LANDINGS.get(name, ())
            self.assertEqual(entries(scene), tuple(case[0] for case in wanted), name)
            for first, correction, fraction, speed, image_id, timer in wanted:
                with self.subTest(name=name, landing=first):
                    prior = scene.sample(first - 2)
                    self.assertEqual(word(prior, D + 28), (64 - speed) & 65535)
                    self.assertEqual(prior[D + 30], 64)
                    self.assertEqual((prior[D + 43] & 4, prior[D + 47]), (0, 8))
                    # Check the fractional carry before any integer floor correction.
                    self.assertEqual(divmod(256 * word(prior, D + 8) + prior[D + 7] + speed, 256),
                                     (1167 + correction, fraction))
                    for t, p in replay_tasks(image, scene, first - 1, first + 4, vectors(name), prepare=LandingProbe):
                        tag = name, t
                        if t == first - 1:
                            self.assertLess(p.trace.index(0x048599), p.trace.index(0x04B597), tag)
                            self.assertEqual(p.floor, [
                                (0x04B597, 1167 + correction, fraction, -speed & 65535, 0),
                                (0x04B59B, 1167, fraction, -speed & 65535, 4),
                            ], tag)
                            self.assertEqual((p.word(D + 2), p.byte(D + 0x5E)), (0x0208, 0), tag)
                            self.assertNotIn(0x04851D, p.trace, tag)
                            self.assertEqual(p.byte(D + 47), 0, tag)
                            self.assertIn(0x04C18C, p.trace, tag)
                            self.assertIn(0x04C622, p.trace, tag)
                        elif t == first:
                            self.assertLess(p.trace.index(0x048012), p.trace.index(0x04851D), tag)
                            self.assertLess(p.trace.index(0x0485D1), p.trace.index(0x0485F0), tag)
                            self.assertEqual((p.byte(D + 0x5E), p.word(D + 2), p.byte(D + 0x4E)), (4, 0x020A, 3), tag)
                            self.assertEqual((p.word(D + 8), p.byte(D + 7), p.word(D + 28)),
                                             (1167, fraction, -speed & 65535), tag)
                            self.assertEqual((p.byte(D + 23) & 127, p.byte(D + 19), p.byte(D + 80)),
                                             (image_id, 2, timer), tag)
                            if len(p.selectors) > 1:
                                rebinds.append((name, t, tuple(p.selectors)))
                            if name == TORNADO and first == 276:
                                self.assertEqual((p.byte(0x10D8), p.byte(0x10E2)), (0x41, 0x0E))
                                self.assertEqual(p.trace.count(0x04A39D), 1)
                                self.assertLess(p.trace.index(0x048514), p.trace.index(0x04A39D))
                                self.assertLess(p.trace.index(0x04A39D), p.trace.index(0x04851D))
                                self.assertIn(0x0485ED, p.trace)
                            if name == FROST and first == 3593:
                                self.assertIn(0x04A5E6, p.trace)
                                self.assertEqual(scene.sample(first - 1)[D + 80], 0)
                        if 0x04860B in p.trace:
                            transitions["walk", t - first] += 1
                        if 0x0485F6 in p.trace:
                            transitions["idle", t - first] += 1
                            self.assertEqual((p.word(D + 2), p.word(D + 28)), (0, -speed & 65535), tag)
                            self.assertNotIn(0x04A5E0, p.trace)
                        p.floor.clear()
                        p.selectors.clear()
        self.assertEqual(transitions, {("walk", 1): 1, ("walk", 2): 2, ("idle", 3): 8})
        self.assertEqual(rebinds, [(FROST, 3593, (0x0A, 0x5A)), (TORNADO, 276, (0x07, 0x0A))])


if __name__ == "__main__":
    unittest.main()
