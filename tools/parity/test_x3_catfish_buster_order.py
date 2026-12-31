"""P04. OBJ allocation for the opening buster volley in Catfish."""
from hashlib import sha256
import json
import os
import sys
from pathlib import Path
import unittest

import annotated_routines as asm
from compare_movie_scene import compare
from movie_scene_actors import ActorComparison
from movie_scene_armor_x3 import include_followers
from native_x3_catfish_replay import vectors
from native_x3_catfish_scenes import BEGIN, SCENES, load_scene
from native_x3_catfish_scheduler import replay_tasks
from test_x3_arm_exit import CORE, D, launch
from test_x3_drill_live_order import ActiveLists
from test_x3_drill_submission import DebrisProbe


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
TRACE = os.environ.get("XSHARP_TEST_X3_CATFISH_BEGIN_TRACE")
MOVIES = os.environ.get("XSHARP_TEST_MOVIES")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class BusterLists(unittest.TestCase):
    def test_player_shot_request_selects_the_front_list_for_each_charge(self):
        image = asm.load_game("X3")
        for pilot, shots in ((0, (0, 1, 3, 3)), (2, (0, 1, 1, 3))):
            for request, shot in zip((0, 2, 4, 8), shots, strict=True):
                p = launch(image)
                for offset, value in ((0xB6, pilot), (0x59, request), (0xAC, 0), (0x67, 3), (0x8E, 0), (0x8F, 0)):
                    p.put(D + offset, value)
                p.a = 0x12
                p.put(CORE + 18, 0xFA)
                p.run(0x04A407)
                self.assertIn(0x04A450, p.trace)
                self.assertEqual((1, shot, pilot, 0), tuple(p.byte(CORE + k) for k in (0, 10, 11, 18)))

    def test_active_second_stock_uses_list_four_for_both_pilots(self):
        image = asm.load_game("X3")
        for pilot in (0, 2):
            for level in (1, 2):
                for second in (False, True):
                    p = launch(image)
                    p.put(D + 0xB6, pilot)
                    p.put(D + 0x8E, level)
                    p.put(D + 0x8F, level)
                    # The arm dispatcher already has its reserved record in X.
                    p.x = CORE
                    p.put(CORE + 11, pilot)
                    p.put(CORE + 18, 0)
                    p.run(0x049CA6 if second else 0x049C86)
                    self.assertEqual(second, 0x049CAD in p.trace)
                    first_id = (1 if level == 1 else 3) if pilot else 0x1D
                    second_id = 1 if not pilot and level == 1 else 3
                    expected = (second_id, 4, 0) if second else (first_id, 0, 8)
                    self.assertEqual(expected, tuple(p.byte(CORE + k) for k in (10, 18, 24)))

    @unittest.skipUnless(ROOT, "Requires the verified Catfish beginning")
    def test_half_dash_and_impact_live_submissions(self):
        scene = load_scene(ROOT, BEGIN)
        counts = []
        for t, p in replay_tasks(asm.load_game("X3"), scene, 313, 357, vectors(BEGIN), prepare=DebrisProbe):
            self.assertEqual(1, len(p.lists))
            first, shots, sparks, *_ = p.lists.pop()
            if t in (319, 335):
                self.assertEqual([0x10D8, 0x1118], shots[:2])
                self.assertEqual([1, 6], [p.byte(a + 10) for a in shots[:2]])
            if t == 335:
                self.assertEqual([0x1898], sparks)
            if 350 <= t <= 356:
                self.assertEqual([0x1898], first)
                self.assertEqual((9, 1, 255, 0x17), tuple(p.byte(0x1898 + k) for k in (10, 11, 18, 22)))
                counts.append(p.byte(0x1898 + 23) & 127)
            else:
                self.assertNotIn(0x1898, first)
        self.assertEqual([0, 0, 0, 0, 1, 1, 2], counts)


def opening_order():
    """Measure the unassisted trace without making the current inversions a golden result."""
    scene = load_scene(ROOT, BEGIN)
    movie = Path(MOVIES) / (BEGIN + ".bk2")
    states, digest, archive = SCENES[BEGIN]
    if sha256(movie.read_bytes()).hexdigest() != archive:
        raise ValueError("Expected the pinned Catfish opening")
    tasks = replay_tasks(asm.load_game("X3"), scene, 247, 537, vectors(BEGIN), prepare=DebrisProbe)
    audit = ActorComparison("x3")

    def observe(frame, row):
        if frame > 537:
            return
        if frame == 247:
            audit.order = ActiveLists(tasks)
        actors = include_followers(row["entities"], row["player"])
        player = row["player"] if row["other"]["timing"].get("dispatched") is not False else None
        audit.observe(frame, actors, scene.sample(frame), player)

    result = compare(movie, Path(TRACE), None, [Path(ROOT)], observer=observe)
    if (result["comparedStates"], result["sceneSha256"]) != (states, digest) or next(tasks, None) is not None:
        raise ValueError("Incomplete Catfish trace or CPU replay")
    return dict(entries=audit.order.entries, duplicates=audit.order.duplicates,
                order=audit.report()["sameLayerOrder"],
                firstPosition=result["metrics"]["position"].get("firstDifference"))


if __name__ == "__main__":
    if sys.argv[1:] == ["--trace"]:
        print(json.dumps(opening_order(), indent=2))
    else:
        unittest.main()
