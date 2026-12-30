"""P02/P04. Check interval accounting and the scheduler path at Begin 832–833."""
from collections import Counter
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_replay import ROUTES, vectors
from native_x3_catfish_routes import POOLS
from native_x3_catfish_scenes import BEGIN, SCENES, load_scene
from native_x3_catfish_scheduler import WAIT, replay_tasks


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
# Historical movie follow-up totals in POOLS order, including initial observations.
HISTORICAL = (22430, 2808, 0, 19044, 8397, 10636, 1350, 51377, 15500)


class Layout(unittest.TestCase):
    def test_only_the_external_interval_and_initial_rows_are_excluded(self):
        remaining = {name: set(range(1, count)) for name, (count, _, _) in SCENES.items()}
        for span in ROUTES.values():
            self.assertEqual(sum(span.clocks), span.last - span.first + 1)
            for t in range(span.first, span.last + 1):
                remaining[span.name].remove(t)
        self.assertEqual({n: ts for n, ts in remaining.items() if ts}, {BEGIN: set(range(38, 75))})
        self.assertEqual(sum(sum(span.clocks) for span in ROUTES.values()), 11412)
        self.assertEqual(sum(sum(span.pools) for span in ROUTES.values()), 131423)
        self.assertEqual(sum(HISTORICAL), 131542)


@unittest.skipUnless(ROOT, "Requires private Catfish scenes")
class Measurements(unittest.TestCase):
    def test_interval_counts_against_the_private_observations(self):
        counts = [0] * len(POOLS)
        initial = external = 0
        partitions = {key: Counter() for key in ROUTES}
        advances = {key: Counter() for key in ROUTES}
        for name in SCENES:
            scene = load_scene(ROOT, name)
            for t in range(len(scene)):
                row = scene.sample(t)
                current = [sum(bool(x) for x in row[start:end:stride]) for start, end, stride in POOLS]
                counts = [a + b for a, b in zip(counts, current, strict=True)]
                if t == 0:
                    initial += sum(current)
                elif name == BEGIN and 38 <= t <= 74:
                    external += sum(current)
                else:
                    key = next(key for key, span in ROUTES.items()
                               if name == span.name and span.first <= t <= span.last)
                    partitions[key].update(dict(enumerate(current)))
                    prior = scene.sample(t - 1)
                    advances[key][tuple((row[j] - prior[j]) & 255 for j in (0x09CB, 0x09CC))] += 1
        for key, span in ROUTES.items():
            self.assertEqual(tuple(partitions[key][i] for i in range(len(POOLS))), span.pools)
            self.assertEqual(advances[key], Counter(dict(zip(((1, 1), (1, 0), (0, 0)), span.clocks, strict=True))))
        self.assertEqual(tuple(counts), HISTORICAL)
        self.assertEqual((initial, external), (45, 74))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
    def test_begin_post_after_the_gate_clear_still_advances_logic(self):
        scene = load_scene(ROOT, BEGIN)
        for t, p in replay_tasks(asm.load_game("X3"), scene, 830, 835, vectors(BEGIN)):
            self.assertEqual((p.byte(0x09CB), p.byte(0x09CC)), (177 + t - 830, 108 + t - 830))
            if t == 832:
                self.assertEqual((p.pc, p.s, p.x, p.byte(0x09CE)), (0x00812E, 0x138, 0x60, 255))
            else:
                self.assertEqual((p.pc, p.s, p.byte(0x09CE)), (WAIT, 0x2FF, 0))
