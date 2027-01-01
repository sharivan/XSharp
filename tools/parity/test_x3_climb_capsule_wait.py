"""P04. Observe the capsule's action request, hologram pass and short dialogue record."""
from collections import Counter
from hashlib import sha256
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from compare_movie_scene import compare
from movie_scene_actors_x3 import CAPSULE, CAPSULE_WINDOW, HOLOGRAM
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

    def run_body(self, n, d, reserve=None):
        p = TaskProbe(self.image, self.scene.sample(n - 1))
        pc = p.admit(self.scene.pad(n), word(self.scene.sample(n), 0x02FD))
        # Both the camera dispatcher and the body overwrite only the
        # integer words left by the previous occupant.
        p.put(d + 4, 123)
        p.put(d + 7, 200)
        if reserve:
            reserve(p)
        p.step(pc, None)
        self.assertEqual((123, 200), (p.byte(d + 4), p.byte(d + 7)))
        return p

    def test_camera_record_precedes_the_capsule_pose_and_keeps_both_fractions(self):
        for n, x, y, mode, request in ((826, 1208, 656, 0, False), (827, 1240, 642, 2, False),
                                       (828, 1240, 642, 2, True)):
            with self.subTest(display=n):
                p = self.run_body(n, 0xD58)
                self.assertEqual((1, mode, x, y, 0x4D, request),
                                 (p.byte(0xD58), p.byte(0xD59), p.word(0xD5D), p.word(0xD60),
                                  p.byte(0xD62), bool(p.byte(0xD66) & 128)))
                self.assertEqual(n == 826, 0x00DF75 in p.trace)
                self.assertEqual(n == 827, 0x13C0A1 in p.trace)
                if mode:
                    self.assertEqual((0x3F, 2), (p.byte(0xD69), p.byte(0xD6A)))

    def test_a_hologram_allocated_before_the_body_waits_for_the_next_pass(self):
        for d, mode in ((0xD18, 0), (0xD98, 2)):
            with self.subTest(address=d):
                p = self.run_body(928, d, lambda q: q.put(d, 0, 2))
                self.assertIn(0x13C597, p.trace)
                self.assertEqual(bool(mode), 0x05C837 in p.trace)
                self.assertEqual((1, mode, 1240, 652, 0x5C),
                                 (p.byte(d), p.byte(d + 1), p.word(d + 5), p.word(d + 8), p.byte(d + 10)))
                if mode:
                    self.assertEqual((0x21, 4), (p.byte(d + 17), p.byte(d + 18)))

    def test_a_full_enemy_pool_refuses_the_speaker(self):
        def fill(p):
            for address in range(0xD18, 0x10D8, 64):
                p.put(address, 1)

        p = self.run_body(928, 0xD98, fill)
        self.assertIn(0x02D8A7, p.trace)
        self.assertNotIn(0x13C597, p.trace)
        self.assertNotIn(0x05C837, p.trace)

    def test_the_wait_lock_neither_clears_nor_freezes_the_recoil_timer(self):
        for n in (920, 921, 928, 1313):
            for initial in (0, 1, 47):
                with self.subTest(display=n, initial=initial):
                    p = self.dispatch(n, (0xA43, initial))
                    self.assertEqual(initial > 0, 0x0481F4 in p.trace)
                    self.assertEqual(initial - 1 if initial else 0, p.byte(0xA43))
                    self.assertEqual(0 if n == 1313 else 128, p.byte(0xA46))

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
            actor = row.get("type")
            if actor in (CAPSULE, HOLOGRAM):
                self.assertEqual("matched", row["outcome"])
                self.assertEqual(0xD58 if actor == CAPSULE else 0xD98, row["address"])
                matches[actor] += 1
                for name, field in row["fields"].items():
                    if name == "objPriority" and field["status"] == "unavailable":
                        continue
                    self.assertEqual("equal", field["status"], (row["frame"], name, field))
                    matches[name] += 1
                return
            if actor != CAPSULE_WINDOW:
                return
            self.assertEqual("matched", row["outcome"])
            self.assertEqual(0x1858, row["address"])
            for name in ("windowPhase", "halfWidth", "halfHeight"):
                if name in row["fields"]:
                    self.assertEqual("equal", row["fields"][name]["status"], (row["frame"], name))
                    matches[name] += 1

        report = compare(movie, Path(TRACE), None, [Path(ROOT)], actor_observer=observe)
        self.assertEqual((states, digest), (report["comparedStates"], report["sceneSha256"]))
        self.assertEqual((310, 308, 308), (matches["windowPhase"], matches["halfWidth"], matches["halfHeight"]))
        self.assertEqual((538, 386, 924), (matches[CAPSULE], matches[HOLOGRAM], matches["position"]))
        for name in ("capsulePhase", "queue", "drawRequested"):
            self.assertEqual(923, matches[name], name)
        for name in ("animationFrame", "animationRemaining", "animationFlags"):
            self.assertEqual(921, matches[name], name)
        for field in ("position", "velocity", "health", "camera", "rng", "image", "imageTimer", "logicCounter",
                      "taskCounter", "chargePhase", "chargeClock", "chargePaletteTimer",
                      "controllerFamily", "invincibilityTimer"):
            self.assertEqual(states, report["metrics"][field]["equal"], field)
