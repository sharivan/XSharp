"""P04. Observe the capsule's action request, hologram pass and short dialogue record."""
from collections import Counter
from hashlib import sha256
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from compare_movie_scene import compare
from movie_scene_actors_x3 import CAPSULE_WINDOW
from native_x3_catfish_scenes import CLIMB, SCENES, load_scene, word
from native_x3_catfish_scheduler import TaskProbe

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
MOVIES = os.environ.get("XSHARP_TEST_MOVIES")
TRACE = os.environ.get("XSHARP_TEST_X3_CATFISH_CLIMB_TRACE")


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3 and Catfish captures")
class ClimbCapsuleWait(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = load_scene(ROOT, CLIMB)
        cls.image = asm.load_game("X3")

    def dispatch(self, n, change=None):
        p = TaskProbe(self.image, self.scene.sample(n - 1))
        pc = p.admit(self.scene.pad(n), word(self.scene.sample(n), 0x02FD))
        if change:
            p.put(*change)
        p.run(pc, stop=(0x9C54,), limit=60000)
        return p

    def test_idle_selection_retains_speed_and_the_release_changes_it_on_the_next_visit(self):
        for n, action, mode, speed, remaining in (
                (920, 0x14, 1, 885, 1), (921, 0x1E, 4, 885, 80), (922, 0x1E, 4, 885, 79),
                (1313, 0x1E, 4, 885, 32), (1314, 0, 2, 0, 80)):
            with self.subTest(display=n):
                p = self.dispatch(n)
                self.assertEqual((action, mode, speed, remaining),
                                 (p.byte(0x9DA), p.byte(0x9DB), p.word(0x9F2), p.byte(0x9EB)))
                self.assertEqual(n == 921, 0x04939F in p.trace)
                self.assertEqual(n == 1313, 0x05C9E6 in p.trace)
                self.assertEqual(n == 1314, 0x04AF7F in p.trace)

    def test_the_window_cannot_publish_its_new_status_to_the_same_hologram_pass(self):
        for n, address, value, old, new, branch in (
                (1057, 0x1F50, 1, 0, 2, 0x05C91D), (1274, 0x1F3F, 0, 2, 4, 0x05C934)):
            with self.subTest(display=n):
                current = self.dispatch(n)
                self.assertLess(current.trace.index(0x05C837), current.trace.index(0x02F9E3))
                self.assertEqual(old, current.byte(0xD9B))
                self.assertNotIn(branch, current.trace)
                for p in (self.dispatch(n, (address, value)), self.dispatch(n + 1)):
                    self.assertIn(branch, p.trace)
                    self.assertEqual(new, p.byte(0xD9B))

    def test_short_record_is_released_after_the_printing_flag(self):
        for n, active, stage, printing in ((965, 1, 2, 128), (1274, 1, 6, 0), (1275, 0, 0, 0)):
            p = self.dispatch(n)
            self.assertEqual((active, stage, printing), (p.byte(0x1858), p.byte(0x185A), p.byte(0x1F3F)))
            if active:
                self.assertEqual(0x2A, p.byte(0x1862))
            self.assertEqual(n == 965, 0x02FCCE in p.trace)
            self.assertEqual(n == 1274, 0x02FB52 in p.trace)
            self.assertEqual(n == 1275, 0x02D92A in p.trace)


@unittest.skipUnless(ROOT and TRACE and MOVIES, "Requires the private recording, scenes and unassisted climb trace")
class ClimbCapsuleWindow(unittest.TestCase):
    def test_the_unassisted_window_and_player_follow_the_recorded_visits(self):
        movie = Path(MOVIES) / (CLIMB + ".bk2")
        states, digest, archive = SCENES[CLIMB]
        self.assertEqual(sha256(movie.read_bytes()).hexdigest(), archive)
        matches = Counter()

        def observe(row):
            if row.get("type") != CAPSULE_WINDOW:
                return
            self.assertEqual("matched", row["outcome"])
            self.assertEqual(0x1858, row["address"])
            for name in ("windowPhase", "halfWidth", "halfHeight"):
                if name in row["fields"]:
                    self.assertEqual("equal", row["fields"][name]["status"], (row["frame"], name))
                    matches[name] += 1

        report = compare(movie, Path(TRACE), None, [Path(ROOT)], actor_observer=observe)
        self.assertEqual((states, digest), (report["comparedStates"], report["sceneSha256"]))
        self.assertEqual(dict(windowPhase=310, halfWidth=308, halfHeight=308), matches)
        for field in ("position", "velocity", "health", "camera", "rng", "image", "imageTimer", "logicCounter",
                      "taskCounter", "chargePhase", "chargeClock", "chargePaletteTimer"):
            self.assertEqual(states, report["metrics"][field]["equal"], field)
