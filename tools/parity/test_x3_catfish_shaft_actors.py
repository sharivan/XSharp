"""P04. Live same-plane pairs after the first Catfish interruption."""
from collections import Counter
from hashlib import sha256
import json
import os
from pathlib import Path
import sys
import unittest

import annotated_routines as asm
from compare_movie_scene import compare
from movie_scene_actors import ActorComparison, SubmissionOrder
from movie_scene_armor_x3 import FOLLOWER, include_followers
from native_x3_catfish_replay import vectors
from native_x3_catfish_scenes import BEGIN, SCENES, load_scene, word
from native_x3_catfish_scheduler import replay_tasks
from test_x3_drill_live_order import ActiveLists
from test_x3_drill_submission import DebrisProbe

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
TRACE = os.environ.get("XSHARP_TEST_X3_CATFISH_BEGIN_TRACE")
MOVIES = os.environ.get("XSHARP_TEST_MOVIES")


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA and the opening")
class ShaftActors(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, BEGIN)

    @unittest.skipUnless(TRACE and MOVIES, "Requires a private unassisted Catfish opening trace")
    def test_interrupted_wall_kicks_hold_the_actor_walk_and_advance_the_clear_post(self):
        movie = Path(MOVIES) / (BEGIN + ".bk2")
        states, digest, archive = SCENES[BEGIN]
        self.assertEqual(archive, sha256(movie.read_bytes()).hexdigest())
        held = []
        previous = None

        def observe(frame, row):
            nonlocal previous
            current = row["other"]["globals"]
            if frame >= 247:
                step = tuple((current[k] - previous[k]) & 255 for k in ("logicCounter", "taskCounter"))
                self.assertIn(step, ((0, 0), (1, 1)), frame)
                if step == (0, 0):
                    held.append(frame)
            previous = current

        result = compare(movie, Path(TRACE), None, [Path(ROOT)], observer=observe)
        self.assertEqual((states, digest), (result["comparedStates"], result["sceneSha256"]))
        self.assertEqual([538, 878, 881, 884, 887, 891, 895], held)
        for key in ("position", "velocity", "camera", "health", "rng", "logicCounter", "taskCounter",
                    "image", "imageTimer", "chargePhase", "chargeClock", "chargePaletteTimer"):
            metric = result["metrics"][key]
            self.assertEqual(0, metric["different"], (key, metric.get("firstDifference")))
            full = key in ("camera", "rng", "logicCounter", "taskCounter")
            self.assertEqual(states if full else 1115, metric["equal"], key)

    def test_a_reused_record_cannot_change_the_item_missile_smoke_or_impact_queue(self):
        for n, slot, expected, writer in (
                (734, 0x1518, 0, 0x01D6D0), (807, 0x1318, 4, 0x04F641),
                (808, 0x1548, 0, 0x01D6D0), (812, 0x1858, 2, 0x04F795),
                (817, 0x1898, 2, 0x04F795), (835, 0x18F8, 0, 0x01F336)):
            with self.subTest(frame=n, address=slot):
                p = DebrisProbe(self.image, self.scene.sample(n-1))
                pc = p.admit(self.scene.pad(n), word(self.scene.sample(n), 0x02FD))
                p.put(slot+18, 8)
                p.step(pc, vectors(BEGIN).get(n+1))
                self.assertIn(writer, p.trace)
                self.assertEqual(expected, p.byte(slot+18))
                if n == 835:
                    self.assertEqual((2, 5, 8), tuple(p.byte(slot+i) for i in (10, 11, 22)))
                    self.assertEqual([0x1518, 0x1548, 0x18F8], p.lists.pop()[1])

    def test_idle_reselects_the_arrival_image_without_uploading_it_again(self):
        for n, p in replay_tasks(self.image, self.scene, 269, 276, vectors(BEGIN), prepare=DebrisProbe):
            pending = 271 <= n <= 275
            for slot in (0x9D8, 0xAE8, 0xB28):
                self.assertEqual(pending, bool(p.byte(slot + 23) & 128))
            if n == 271:
                self.assertEqual((0xCEBD, 0, 0x80), (p.word(0x9EC), p.byte(0xA7C), p.byte(0x9EF)))
                self.assertIn(0x04B9AD, p.trace)
                self.assertIn(0x018387, p.trace)

    @unittest.skipUnless(TRACE and MOVIES, "Requires a private unassisted Catfish opening trace")
    def test_actors_through_the_shaft_before_the_next_hold(self):
        report = shaft()
        self.assertEqual([538], report["held"])
        self.assertEqual([], report["duplicates"])
        self.assertEqual(4058, report["entries"])
        self.assertEqual({"matched": 8056}, report["actors"])
        self.assertEqual([], report["issues"])
        self.assertEqual(1262, report["pending"])
        self.assertEqual(22, report["explosions"])
        self.assertEqual(0, report["order"]["different"])
        self.assertEqual(0, report["order"]["unavailable"])
        self.assertEqual(18726, report["order"]["equal"])

    @unittest.skipUnless(TRACE and MOVIES, "Requires a private unassisted Catfish opening trace")
    def test_every_submitted_same_plane_pair_from_arrival_onward(self):
        report = shaft(SCENES[BEGIN][0] - 1)
        self.assertEqual([538, 878, 881, 884, 887, 891, 895], report["held"])
        self.assertEqual([], report["duplicates"])
        self.assertEqual(6231, report["entries"])
        self.assertEqual({"matched": 13470}, report["actors"])
        self.assertEqual([], report["issues"])
        self.assertEqual(2216, report["pending"])
        self.assertEqual({"equal": 27288, "different": 0, "unavailable": 0}, report["order"])


def shaft(last=877):
    movie = Path(MOVIES) / (BEGIN + ".bk2")
    states, digest, archive = SCENES[BEGIN]
    if sha256(movie.read_bytes()).hexdigest() != archive:
        raise ValueError("Expected the pinned opening")
    scene = load_scene(ROOT, BEGIN)
    held, issues = [], []
    outcomes, fields = Counter(), Counter()

    def admitted():
        for frame, cpu in replay_tasks(asm.load_game("X3"), scene, 247, last, vectors(BEGIN), prepare=DebrisProbe):
            if not cpu.lists:
                held.append(frame)
                continue
            yield frame, cpu

    def record(row):
        if row["frame"] < 247:
            return
        outcomes[row["outcome"]] += 1
        kind = row.get("type")
        if kind == FOLLOWER:
            fields["pending"] += row["fields"]["pending"]["status"] == "equal"
        if kind and kind.endswith(".X3SmallExplosionEffect") and row["address"] == 0x18F8:
            fields["explosions"] += 1
        for key, measurement in row.get("fields", {}).items():
            if measurement["status"] == "different" and len(issues) < 5:
                issues.append((row["frame"], row["address"], key, measurement))

    tasks = admitted()
    live = ActiveLists(tasks)
    audit = ActorComparison("x3", observer=record)

    def observe(frame, row):
        if frame > last:
            return
        # Keep the actor records on the held display. An interrupted pack
        # continues its own list instead of producing a second submission.
        if frame in (538, 878, 881, 884, 887, 891, 895):
            audit.order = SubmissionOrder("x3")
        elif frame >= 247:
            audit.order = live
        actors = include_followers(row["entities"], row["player"])
        player = row["player"] if row["other"]["timing"].get("dispatched") is not False else None
        audit.observe(frame, actors, scene.sample(frame), player)

    result = compare(movie, Path(TRACE), None, [Path(ROOT)], observer=observe)
    if (result["comparedStates"], result["sceneSha256"]) != (states, digest) or next(tasks, None) is not None:
        raise ValueError("Incomplete scene observation or CPU replay")
    return dict(held=held, duplicates=live.duplicates, entries=live.entries, order=audit.report()["sameLayerOrder"],
                actors=outcomes, issues=issues, **fields)


if __name__ == "__main__":
    if sys.argv[1:] == ["--trace"]:
        print(json.dumps(shaft(), indent=2))
    else:
        unittest.main()
