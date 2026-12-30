"""P04. Slow, private X3 USA Tornado Fang task replay from observation zero."""
from collections import Counter
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_routes import Census
from native_x3_catfish_scenes import TORNADO, load_scene
from native_x3_catfish_tasks import WAIT, replay


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA and private Catfish scenes")
class TornadoRoute(unittest.TestCase):
    def test_initial_observation_to_end_across_both_charged_shots(self):
        scene = load_scene(ROOT, TORNADO)
        census = Census(scene.sample(0))
        polls = Counter()
        for t, p in replay(asm.load_game("X3"), scene, 1, len(scene) - 1):
            self.assertEqual(p.pc, WAIT)
            polls[p.word(0x02FD)] += 1
            census.visit(t, p)
            self.assertEqual((p.byte(0x0D22), p.byte(0x0D26)), (0x37, 0))
            if t == 869:
                self.assertEqual((p.word(0x09DA), p.byte(0x09EF) & 127, p.byte(0x09EB)), (0x0010, 0x29, 3))
                self.assertEqual(p.byte(0x10E2), 0x17)
        self.assertEqual(polls, {WAIT: 899, WAIT + 3: 1136})
        self.assertEqual(census.advances, {(1, 1): 2035})
        self.assertEqual(census.totals(), (4070, 249, 0, 3092, 1636, 1470, 0, 7803, 2446))
        self.assertEqual(census.requests, [869])
        self.assertEqual(census.weapons, {0x0E: 1152, 0x17: 484})
        self.assertEqual(census.launches, [
            (276, 0x10D8, 0x0E), (457, 0x10D8, 0x0E), (467, 0x1118, 0x0E),
            (467, 0x1158, 0x0E), (643, 0x10D8, 0x0E), (784, 0x10D8, 0x17),
            (1343, 0x10D8, 0x0E), (1420, 0x1118, 0x0E), (1508, 0x1158, 0x0E),
            (1679, 0x10D8, 0x0E), (1820, 0x10D8, 0x17),
        ])


if __name__ == "__main__":
    unittest.main()
