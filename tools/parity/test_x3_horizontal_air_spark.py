"""P04. The horizontal air dash reserves a spark before the enemy sweep."""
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
from native_x3_catfish_scenes import CLIMB, FROST, HEART, NEONS, SCENES, load_scene, word
from test_x3_drill_live_order import ActiveLists
from test_x3_drill_submission import DebrisProbe

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
MOVIES = os.environ.get("XSHARP_TEST_MOVIES")
NEONS_TRACE = os.environ.get("XSHARP_TEST_X3_CATFISH_NEONS_TRACE")
HEART_TRACE = os.environ.get("XSHARP_TEST_X3_CATFISH_HEART_TRACE")
FROST_TRACE = os.environ.get("XSHARP_TEST_X3_FROST_TRACE")


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the private routes and US X3")
class HorizontalAirSpark(unittest.TestCase):
    def test_clearing_the_dash_marker_shifts_all_four_shell_pieces_into_the_earlier_slots(self):
        image = asm.load_game("X3")
        scene = load_scene(ROOT, NEONS)
        for mode in ("control", "release", "no marker", "other pilot"):
            with self.subTest(mode=mode):
                p = DebrisProbe(image, scene.sample(192))
                pad = scene.pad(193)
                pc = p.admit(pad & ~0x80 if mode == "release" else pad, word(scene.sample(193), 0x02FD))
                if mode == "no marker":
                    p.put(0x09E7, p.byte(0x09E7) & ~0x40)
                if mode == "other pilot":
                    p.put(0x0A8E, 1)
                p.step(pc, vectors(NEONS).get(194))
                self.assertEqual(mode != "release", 0x048B22 in p.trace)
                self.assertEqual(mode in ("control", "other pilot"), 0x04B497 in p.trace)
                self.assertEqual(mode == "control", 0x04B4A4 in p.trace)
                self.assertIn(0x07B889, p.trace)
                if mode == "control":
                    self.assertLess(p.trace.index(0x04B4A4), p.trace.index(0x07B889))
                    self.assertLess(p.trace.index(0x07B889), p.trace.index(0x01F5D6))
                    self.assertEqual((0x0B, 2), (p.byte(0x1882), p.byte(0x1883)))
                start = 0x1898 if mode == "control" else 0x1878
                for i in range(4):
                    slot = start + 32*i
                    self.assertEqual((0x2B, 0x20, 13+i), (p.byte(slot+10), p.byte(slot+22), p.byte(slot+23) & 127))

    def test_six_horizontal_markers_sample_the_owner_once_then_stop_with_the_action(self):
        image = asm.load_game("X3")
        for title, start, end, slot in (
                (NEONS, 193, 206, 0x1878), (CLIMB, 199, 205, 0x1878),
                (HEART, 85, 93, 0x1878), (HEART, 243, 256, 0x1858),
                (FROST, 4102, 4115, 0x1858), (FROST, 5363, 5376, 0x1858)):
            with self.subTest(title=title, start=start):
                scene = load_scene(ROOT, title)
                before = scene.sample(start - 1)
                self.assertEqual((0x54, 0x40, 13), (before[0x9DA], before[0x9E7] & 0x40, before[0xA2A]))
                p = DebrisProbe(image, before)
                pc = p.admit(scene.pad(start), word(scene.sample(start), 0x02FD))
                p.step(pc, vectors(title).get(start+1))
                self.assertIn(0x048B22, p.trace)
                self.assertIn(0x04B4A4, p.trace)
                self.assertIn(0x01F5DE, p.trace)
                self.assertEqual((0x0B, 2, 12), (p.byte(slot+10), p.byte(slot+11), p.byte(0x0A2A)))
                anchor = (p.word(0x09DD), p.word(0x09E0))
                for n in range(start, end):
                    row = scene.sample(n)
                    self.assertEqual(anchor, (word(row, slot+5), word(row, slot+8)))
                    self.assertEqual((0x81, 1, 0x0B, 2, 2, 0x60), tuple(row[slot+k] for k in (0, 1, 10, 11, 18, 22)))
                    self.assertEqual(n != start, bool(row[slot+14] & 128))
                self.assertNotEqual(0x54, scene.sample(end)[0x09DA])
                self.assertEqual(0, scene.sample(end)[slot])

    def test_ammo_overwrites_a_stale_selector_behind_the_impact_for_both_sizes(self):
        image = asm.load_game("X3")
        scene = load_scene(ROOT, NEONS)
        for variant in (0, 1):
            p = DebrisProbe(image, scene.sample(196))
            pc = p.admit(scene.pad(197), word(scene.sample(197), 0x02FD))
            p.put(0x1518 + 18, 8)
            p.put(0x1518 + 11, variant)
            p.step(pc, vectors(NEONS).get(198))
            self.assertIn(0x01D3FF, p.trace)
            self.assertEqual((255, 0), (p.byte(0x1918 + 18), p.byte(0x1518 + 18)))
            front, items, *_ = p.lists.pop()
            self.assertIn(0x1918, front)
            self.assertIn(0x1518, items)

    @unittest.skipUnless(MOVIES and NEONS_TRACE, "Requires an unassisted Catfish neons trace")
    def test_every_neon_spark_and_crablaster_fragment_keeps_its_own_slot(self):
        self.check_scene(NEONS, NEONS_TRACE, 13, 12)

    @unittest.skipUnless(MOVIES and NEONS_TRACE, "Requires an unassisted Catfish neons trace")
    def test_the_spark_break_and_ammo_follow_the_live_lists_through_release(self):
        first, last = 190, 206
        scene = load_scene(ROOT, NEONS)
        movie = Path(MOVIES) / (NEONS + ".bk2")
        states, digest, archive = SCENES[NEONS]
        self.assertEqual(archive, sha256(movie.read_bytes()).hexdigest())
        tasks = replay_tasks(asm.load_game("X3"), scene, first, last, vectors(NEONS), prepare=DebrisProbe)
        audit = ActorComparison("x3")
        live = ActiveLists(tasks)

        def observe(frame, row):
            if frame > last:
                return
            if frame == first:
                audit.order = live
            actors = include_followers(row["entities"], row["player"])
            player = row["player"] if row["other"]["timing"].get("dispatched") is not False else None
            audit.observe(frame, actors, scene.sample(frame), player)

        report = compare(movie, Path(NEONS_TRACE), None, [Path(ROOT)], observer=observe)
        self.assertEqual((states, digest), (report["comparedStates"], report["sceneSha256"]))
        self.assertIsNone(next(tasks, None))
        self.assertEqual([], live.duplicates)
        self.assertEqual(0, live.counts["different"], live.counts.get("firstDifference"))
        self.assertEqual(0, live.counts["unavailable"])
        self.assertEqual(701, live.counts["equal"])

    @unittest.skipUnless(MOVIES and HEART_TRACE, "Requires an unassisted Catfish heart trace")
    def test_the_short_and_full_heart_dashes_preserve_their_slots(self):
        self.check_scene(HEART, HEART_TRACE, 21, 19)

    @unittest.skipUnless(MOVIES and FROST_TRACE, "Requires an unassisted Frost Shield trace")
    def test_both_frost_air_dashes_preserve_their_slots(self):
        self.check_scene(FROST, FROST_TRACE, 26, 24)

    def check_scene(self, title, trace, count, drawn):
        movie = Path(MOVIES) / (title + ".bk2")
        states, digest, archive = SCENES[title]
        self.assertEqual(archive, sha256(movie.read_bytes()).hexdigest())
        measurements = Counter()
        failures = []

        def record(row):
            kind = (row.get("type") or "").rsplit(".", 1)[-1]
            if kind != "X3AirDashSpark" and not (title == NEONS and kind == "CrablasterShellPiece"):
                return
            if row["outcome"] != "matched":
                failures.append((row["frame"], row["address"], row["outcome"]))
                return
            measurements[kind] += 1
            for field, value in row["fields"].items():
                if value["status"] == "different" and len(failures) < 5:
                    failures.append((row["frame"], row["address"], field, value))
                if value["status"] == "equal":
                    measurements[kind, field] += 1

        result = compare(movie, Path(trace), None, [Path(ROOT)], actor_observer=record)
        self.assertEqual((states, digest), (result["comparedStates"], result["sceneSha256"]))
        self.assertEqual(count, measurements["X3AirDashSpark"])
        for field in ("position", "sheet", "subtype", "animationRemaining", "animationScript", "animationFrame", "drawRequested"):
            self.assertEqual(count, measurements["X3AirDashSpark", field], field)
        self.assertEqual(drawn, measurements["X3AirDashSpark", "objPriority"])
        self.assertEqual([], failures[:5])
        if title == NEONS:
            order = result["actorComparison"]["sameLayerOrder"]
            self.assertEqual(0, order["different"], order.get("firstDifference"))
            self.assertEqual(524, measurements["CrablasterShellPiece"])
            for field in ("position", "velocity", "animationFrame", "drawRequested"):
                self.assertEqual(524, measurements["CrablasterShellPiece", field], field)
