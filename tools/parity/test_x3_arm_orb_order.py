"""P04. Follow the live X3 arm selector through an orbit, including same-list ties."""
from collections import Counter
from hashlib import sha256
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from compare_movie_scene import compare
from movie_scene_actors import ActorComparison
from movie_scene_arm_orb_x3 import ORB, WEAPONS
from movie_scene_armor_x3 import include_followers
from native_x3_catfish_replay import vectors
from native_x3_catfish_scenes import CLIMB, FROST, NEONS, SCENES, load_scene, word
from native_x3_catfish_scheduler import replay_tasks
from test_x3_drill_live_order import ActiveLists
from test_x3_drill_submission import DebrisProbe

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
MOVIES = os.environ.get("XSHARP_TEST_MOVIES")
CLIMB_TRACE = os.environ.get("XSHARP_TEST_X3_CATFISH_CLIMB_TRACE")
FROST_TRACE = os.environ.get("XSHARP_TEST_X3_FROST_TRACE")
NEONS_TRACE = os.environ.get("XSHARP_TEST_X3_CATFISH_NEONS_TRACE")


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the verified X3 scenes and US X3")
class ArmOrbOrder(unittest.TestCase):
    def test_the_core_skips_packing_while_each_orbiter_moves_between_both_lists(self):
        image = asm.load_game("X3")
        for title, start, end, expected in ((CLIMB, 107, 154, 144), (FROST, 1127, 1204, 135), (NEONS, 388, 475, 171)):
            with self.subTest(title=title):
                scene = load_scene(ROOT, title)
                submitted = Counter()
                for n, p in replay_tasks(image, scene, start, end, vectors(title), prepare=DebrisProbe):
                    self.assertEqual(1, len(p.lists), n)
                    lists = p.lists.pop()
                    if n == start:
                        self.assertIn(0x01C119, p.trace)
                        self.assertEqual(3, p.trace.count(0x01C3D2))
                        self.assertEqual([0x1158, 0x1198], [d for d in lists[2] if d in WEAPONS])
                        self.assertEqual([0x1118], [d for d in lists[4] if d in WEAPONS])
                    for queue in lists:
                        shots = [d for d in queue if d in WEAPONS]
                        self.assertEqual(sorted(shots), shots)
                    for d in WEAPONS:
                        if not p.byte(d) or p.byte(d+10) != 0x1D:
                            continue
                        part, selector = p.byte(d+11), p.byte(d+18)
                        indices = [i for i, queue in enumerate(lists) for address in queue if address == d]
                        if part == 0:
                            self.assertEqual(12, selector)
                            self.assertEqual([], indices)
                        elif p.byte(d+14) & 128:
                            self.assertEqual([{2: 2, 6: 4}[selector]], indices)
                            submitted[part, selector] += 1
                        else:
                            self.assertEqual([], indices)
                self.assertEqual({(part, q) for part in (1, 2, 3) for q in (2, 6)}, set(submitted))
                self.assertEqual(expected, sum(submitted.values()))

    def test_enemy_and_projectile_setup_overwrite_the_previous_occupants_selector(self):
        image = asm.load_game("X3")
        scene = load_scene(ROOT, CLIMB)
        for n, slot, writer, expected in (
                (63, 0x0D18, 0x07C457, 6), (72, 0x0D58, 0x07C084, 6),
                (111, 0x0D98, 0x07C084, 6), (116, 0x1318, 0x04F268, 4),
                (120, 0x0DD8, 0x07C457, 6), (151, 0x0E18, 0x07A2BD, 6)):
            with self.subTest(display=n):
                p = DebrisProbe(image, scene.sample(n - 1))
                pc = p.admit(scene.pad(n), word(scene.sample(n), 0x02FD))
                p.put(slot + 18, 8)
                p.step(pc, vectors(CLIMB).get(n + 1))
                self.assertIn(writer, p.trace)
                self.assertEqual(expected, p.byte(slot + 18))

    @unittest.skipUnless(MOVIES and CLIMB_TRACE, "Requires an unassisted Catfish climbing trace")
    def test_climbing_matches_the_first_orbit_before_the_first_hold(self):
        self.check_orbit(CLIMB, CLIMB_TRACE, 107, 154, 144)

    @unittest.skipUnless(MOVIES and FROST_TRACE, "Requires an unassisted Frost Shield trace")
    def test_frost_matches_the_whole_first_orbit_and_its_retirement(self):
        self.check_orbit(FROST, FROST_TRACE, 1127, 1204, 135)

    @unittest.skipUnless(MOVIES and NEONS_TRACE, "Requires an unassisted Catfish neons trace")
    def test_neons_matches_the_orbit_until_the_history_drains(self):
        self.check_orbit(NEONS, NEONS_TRACE, 388, 475, 171)

    def check_orbit(self, title, trace, first, last, submitted):
        scene = load_scene(ROOT, title)
        movie = Path(MOVIES) / (title + ".bk2")
        states, digest, archive = SCENES[title]
        self.assertEqual(archive, sha256(movie.read_bytes()).hexdigest())
        tasks = replay_tasks(asm.load_game("X3"), scene, first, last, vectors(title), prepare=DebrisProbe)
        counts, outcomes = Counter(), Counter()
        failures = []

        def record(row):
            if row["frame"] < first or row.get("type") != ORB:
                return
            self.assertEqual("matched", row["outcome"])
            fields = row["fields"]
            self.assertEqual("equal", fields["renderClass"]["status"])
            if fields["objPriority"]["status"] == "equal":
                counts["submitted"] += 1

        def pair(frame, left, right, native, managed):
            memory = scene.sample(frame)
            if not any(d in WEAPONS and memory[d+10] == 0x1D for d in (left, right)):
                return
            status = "unavailable" if None in (native, managed) else "equal" if native == managed else "different"
            outcomes[status] += 1
            if any(0x1818 <= d < 0x1D18 and memory[d+10] == 0x32 for d in (left, right)):
                counts["trails"] += 1
            if status != "equal" and len(failures) < 5:
                failures.append((frame, left, right, native, managed))
            if any(0x1818 <= d < 0x1D18 and memory[d+10:d+12] == bytes((0x0B, 3)) for d in (left, right)):
                counts["upward"] += 1
            if 0x9D8 in (left, right):
                counts["player"] += 1

        audit = ActorComparison("x3", observer=record)
        live = ActiveLists(tasks)
        live.observer = pair

        def observe(frame, row):
            if frame > last:
                return
            if frame == first:
                audit.order = live
            actors = include_followers(row["entities"], row["player"])
            player = row["player"] if row["other"]["timing"].get("dispatched") is not False else None
            audit.observe(frame, actors, scene.sample(frame), player)

        report = compare(movie, Path(trace), None, [Path(ROOT)], observer=observe)
        self.assertEqual((states, digest), (report["comparedStates"], report["sceneSha256"]))
        self.assertIsNone(next(tasks, None))
        self.assertEqual([], live.duplicates)
        self.assertEqual(submitted, counts["submitted"])
        self.assertEqual(submitted, counts["player"])
        if title == CLIMB:
            self.assertEqual({"equal": 4567, "different": 0, "unavailable": 0}, live.counts)
        total = {CLIMB: 930, FROST: 403, NEONS: 339}[title]
        # Two ten-visit upward sparks overlap all three submitted parts.
        self.assertEqual(60 if title == NEONS else 0, counts["upward"])
        self.assertEqual({CLIMB: 819, FROST: 765, NEONS: 981}[title], counts["trails"])
        self.assertEqual({"equal": total + counts["upward"] + counts["trails"]}, outcomes, failures)
