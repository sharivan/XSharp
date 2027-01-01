"""P04. The upward marker makes two stationary $0B/03 effects on consecutive visits."""
from collections import Counter
from hashlib import sha256
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from compare_movie_scene import compare
from movie_scene_actors import ActorComparison
from movie_scene_armor_x3 import include_followers
from native_x3_catfish_replay import vectors
from native_x3_catfish_scheduler import replay_tasks
from native_x3_catfish_scenes import CLIMB, NEONS, SCENES, load_scene, word
from test_x3_drill_live_order import ActiveLists
from test_x3_drill_submission import DebrisProbe

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
MOVIES = os.environ.get("XSHARP_TEST_MOVIES")
NEONS_TRACE = os.environ.get("XSHARP_TEST_X3_CATFISH_NEONS_TRACE")
PAIRS = ((NEONS, 365, 0x1858), (NEONS, 423, 0x1918), (NEONS, 521, 0x1858), (NEONS, 579, 0x1858),
         (CLIMB, 819, 0x1858), (CLIMB, 877, 0x1858))


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires both private Catfish routes and US X3")
class UpwardDashSpark(unittest.TestCase):
    def test_both_bit_six_visits_take_the_current_integers_and_enter_the_same_list_immediately(self):
        image = asm.load_game("X3")
        for title, start, base in PAIRS:
            scene = load_scene(ROOT, title)
            for i in range(2):
                n = start + i
                slot = base + 32*i
                with self.subTest(title=title, display=n):
                    previous = scene.sample(n - 1)
                    self.assertEqual((0x68, 0x44, 2-i), tuple(previous[a] for a in (0x09DA, 0x09E7, 0x09EB)))
                    p = DebrisProbe(image, previous)
                    pc = p.admit(scene.pad(n), word(scene.sample(n), 0x02FD))
                    p.step(pc, vectors(title).get(n + 1))
                    self.assertLess(p.trace.index(0x048C6B), p.trace.index(0x04B4A4))
                    self.assertIn(0x01F623, p.trace)
                    self.assertEqual([base, slot] if i else [base], [d for d in p.lists.pop()[2] if base <= d <= slot])
                    anchor = (p.word(0x09DD), p.word(0x09E0))
                    self.assertEqual(anchor, (p.word(slot+5), p.word(slot+8)))
                    for age in range(10):
                        row = scene.sample(n + age)
                        self.assertEqual((0x81, 1, 0x0B, 3, 0x81, 2, 0x39),
                                         tuple(row[slot+a] for a in (0, 1, 10, 11, 14, 18, 22)))
                        self.assertEqual(anchor, (word(row, slot+5), word(row, slot+8)))
                        frame = (age + 1) // 2
                        self.assertEqual((frame, 0xDDA4 + 3*frame, 1 + age % 2, age == 9),
                                         (row[slot+23] & 127, word(row, slot+20), row[slot+19], bool(row[slot+15] & 128)))
                    self.assertEqual(0, scene.sample(n + 10)[slot])

    def test_each_request_depends_on_the_incoming_marker(self):
        image = asm.load_game("X3")
        scene = load_scene(ROOT, NEONS)
        for n in (365, 366):
            p = DebrisProbe(image, scene.sample(n - 1))
            pc = p.admit(scene.pad(n), word(scene.sample(n), 0x02FD))
            p.put(0x09E7, p.byte(0x09E7) & ~0x40)
            p.step(pc, vectors(NEONS).get(n + 1))
            self.assertNotIn(0x048C6B, p.trace)
            self.assertNotIn(0x04B497, p.trace)
            self.assertEqual(0, p.byte(0x1858 if n == 365 else 0x1878))
            if n == 366:
                self.assertIn(0x1858, p.lists.pop()[2])

    @unittest.skipUnless(MOVIES and NEONS_TRACE, "Requires an unassisted Catfish neons trace")
    def test_all_eighty_submissions_including_the_pair_among_the_orbiters(self):
        movie = Path(MOVIES) / (NEONS + ".bk2")
        states, digest, archive = SCENES[NEONS]
        self.assertEqual(archive, sha256(movie.read_bytes()).hexdigest())
        seen, measures = Counter(), Counter()
        failures = []

        def record(row):
            if (row.get("type") or "").rsplit(".", 1)[-1] != "X3UpwardDashSpark":
                return
            seen[row["frame"], row["address"]] += 1
            if row["outcome"] != "matched":
                failures.append((row["frame"], row["address"], row["outcome"]))
                return
            for field, value in row["fields"].items():
                if value["status"] == "different":
                    failures.append((row["frame"], row["address"], field, value))
                if value["status"] == "equal":
                    measures[field] += 1

        report = compare(movie, Path(NEONS_TRACE), None, [Path(ROOT)], actor_observer=record)
        self.assertEqual((states, digest), (report["comparedStates"], report["sceneSha256"]))
        expected = Counter((start + i + age, base + 32*i)
                           for title, start, base in PAIRS if title == NEONS for i in range(2) for age in range(10))
        self.assertEqual(80, sum(seen.values()))
        self.assertEqual(expected, seen)
        self.assertEqual([], failures[:5])
        for field in ("position", "sheet", "subtype", "animationRemaining", "animationScript", "animationFrame",
                      "drawRequested", "objPriority"):
            self.assertEqual(80, measures[field], field)
        order = report["actorComparison"]["sameLayerOrder"]
        self.assertEqual(0, order["different"], order.get("firstDifference"))

    @unittest.skipUnless(MOVIES and NEONS_TRACE, "Requires an unassisted Catfish neons trace")
    def test_the_full_neon_route_has_no_missing_or_inverted_pairs_in_the_active_lists(self):
        scene = load_scene(ROOT, NEONS)
        movie = Path(MOVIES) / (NEONS + ".bk2")
        states, digest, archive = SCENES[NEONS]
        self.assertEqual(archive, sha256(movie.read_bytes()).hexdigest())
        tasks = replay_tasks(asm.load_game("X3"), scene, 1, states - 1, vectors(NEONS), prepare=DebrisProbe)
        audit = ActorComparison("x3")
        live = ActiveLists(tasks)
        initial = audit.order

        def observe(frame, row):
            # The loaded state has no CPU sweep. Keep its pair separate.
            if frame == 1:
                audit.order = live
            actors = include_followers(row["entities"], row["player"])
            player = row["player"] if row["other"]["timing"].get("dispatched") is not False else None
            audit.observe(frame, actors, scene.sample(frame), player)

        report = compare(movie, Path(NEONS_TRACE), None, [Path(ROOT)], observer=observe)
        self.assertEqual((states, digest), (report["comparedStates"], report["sceneSha256"]))
        self.assertIsNone(next(tasks, None))
        self.assertEqual([], live.duplicates)
        self.assertEqual({"equal": 1, "different": 0, "unavailable": 0}, initial.counts)
        self.assertEqual({"equal": 3104, "different": 0, "unavailable": 0}, live.counts)
        occupied = 0
        for pool in report["actorComparison"]["pools"].values():
            self.assertEqual(pool["occupied"], pool["matched"])
            self.assertEqual(0, pool["emptyLinked"])
            occupied += pool["occupied"]
        self.assertEqual(8236, occupied)
