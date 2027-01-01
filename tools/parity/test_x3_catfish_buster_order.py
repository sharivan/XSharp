"""P04. OBJ allocation for the opening buster volley in Catfish."""
from collections import Counter
from hashlib import sha256
import json
import os
import sys
from pathlib import Path
import unittest

import annotated_routines as asm
from compare_movie_scene import compare
from movie_scene_actors import ActorComparison, claims
from movie_scene_actors_x3 import BUSTER, IMPACT, LIFT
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
                self.assertIn(0x04A54C, p.trace)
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
        counts, remaining = [], []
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
                self.assertEqual(t == 350, 0x01F4F5 in p.trace)
                counts.append(p.byte(0x1898 + 23) & 127)
                remaining.append(p.byte(0x1898 + 19))
            else:
                self.assertNotIn(0x1898, first)
        self.assertEqual([0, 0, 0, 0, 1, 1, 2], counts)
        self.assertEqual([4, 3, 2, 1, 2, 1, 2], remaining)
        self.assertEqual((0, 0, 255, 1), tuple(p.byte(0x1898 + k) for k in (0, 14, 18, 19)))

    @unittest.skipUnless(ROOT, "Requires the verified Catfish beginning")
    def test_lift_and_motor_first_submissions_straddle_the_hold(self):
        scene = load_scene(ROOT, BEGIN)
        for t, p in replay_tasks(asm.load_game("X3"), scene, 494, 543, vectors(BEGIN), prepare=DebrisProbe):
            self.assertEqual(t == 496, 0x07E3F6 in p.trace)
            self.assertEqual(t == 541, 0x07E62D in p.trace)
            self.assertEqual(t != 538, 0x009987 in p.trace)
            if t == 538:
                self.assertEqual([], p.lists)
                continue
            self.assertEqual(1, len(p.lists))
            _, _, _, back, rear, _ = p.lists.pop()
            self.assertEqual(t >= 497, 0x0D58 in rear)
            if t == 497:
                self.assertEqual(([0x1318, 0x1358], [0x0D18, 0x0D58]), (back, rear))
            if t == 537:
                self.assertEqual((0x038F9C, 0x0D58, 0x26), (p.pc, p.x, p.byte(p.x + 10)))
            if t >= 541:
                self.assertEqual((0x1E, 4), (p.byte(0x1862), p.byte(0x186A)))
                self.assertEqual([0x1358] if t == 541 else [0x1358, 0x1858], back)

    @unittest.skipUnless(ROOT, "Requires the verified Catfish beginning")
    def test_previous_post_by_itself_cannot_distinguish_a_resume_from_an_advance(self):
        scene = load_scene(ROOT, BEGIN)
        for display in (538, 833):
            calls = []
            for t, p in replay_tasks(asm.load_game("X3"), scene, display - 2, display + 1, vectors(BEGIN)):
                calls.append(p.trace.count(0x009987))
                if t == display - 1:
                    self.assertEqual(255, p.byte(0x09CE))
                    self.assertEqual(0x038F9C if display == 538 else 0x00812E, p.pc)
            self.assertEqual([1, 1, int(display == 833), 1], calls)

    @unittest.skipUnless(ROOT and MOVIES and TRACE, "Requires an unassisted Catfish opening trace")
    def test_opening_live_lists_and_impact_lifecycle_before_the_first_hold(self):
        measured = opening_order()
        self.assertEqual(2031, measured["entries"])
        self.assertEqual([], measured["duplicates"])
        self.assertEqual({"equal": 10701 + 119, "different": 0, "unavailable": 0}, measured["order"])
        self.assertEqual(119, measured["impactPairs"])
        self.assertEqual([357], measured["releasedImpacts"])
        self.assertEqual([], measured["failures"])
        for kind, count in ((BUSTER, 77), (IMPACT, 7)):
            fields = measured["equalFields"][kind]
            for key in ("position", "drawRequested", "animationFrame", "objPriority", "queue"):
                self.assertEqual(count, fields[key], (kind, key))
        for key in ("velocity", "routine", "state", "substate", "animationRemaining", "animationScript", "animationFlags"):
            self.assertEqual(77, measured["equalFields"][BUSTER][key], key)
        for key in ("subtype", "sheet"):
            self.assertEqual(7, measured["equalFields"][IMPACT][key], key)
        deck = measured["equalFields"][LIFT]
        self.assertEqual(43, deck["position"])
        for key in ("queue", "animationFrame", "inTransit", "returning", "delay"):
            self.assertEqual(42, deck[key], key)
        self.assertEqual(41, deck["objPriority"])
        self.assertEqual((0, 0), measured["advances"][538])
        self.assertEqual((1, 1), measured["advances"][833])
        if measured["firstPosition"]:
            self.assertGreater(measured["firstPosition"]["frame"], 877)


def opening_order():
    """Compare the unassisted trace with each live list before OBJ packing."""
    scene = load_scene(ROOT, BEGIN)
    movie = Path(MOVIES) / (BEGIN + ".bk2")
    states, digest, archive = SCENES[BEGIN]
    if sha256(movie.read_bytes()).hexdigest() != archive:
        raise ValueError("Expected the pinned Catfish opening")
    tasks = replay_tasks(asm.load_game("X3"), scene, 247, 537, vectors(BEGIN), prepare=DebrisProbe)
    equal = {kind: Counter() for kind in (BUSTER, IMPACT, LIFT)}
    released, failures, advances = [], [], {}
    impact_slots = set()
    impact_pairs = 0
    previous = None

    def record(row):
        kind = row.get("type")
        if kind not in equal:
            return
        if row["outcome"] != "matched":
            failures.append((row["frame"], kind, row["outcome"]))
        for key, field in row["fields"].items():
            if field["status"] == "equal":
                equal[kind][key] += 1
            elif kind == LIFT and key == "objPriority" and row["frame"] in (495, 496):
                # The deck is allocated and initialized before its first submission.
                if field["status"] != "unavailable":
                    failures.append((row["frame"], kind, key, field))
            elif len(failures) < 5:
                failures.append((row["frame"], kind, key, field))

    def count_impact(frame, slot, peer, native, managed):
        nonlocal impact_pairs
        if slot in impact_slots or peer in impact_slots:
            impact_pairs += 1

    audit = ActorComparison("x3", observer=record)

    def observe(frame, row):
        nonlocal previous
        current = row["other"]["globals"]
        if frame in (538, 833):
            advances[frame] = tuple((current[k] - previous[k]) & 255 for k in ("logicCounter", "taskCounter"))
        previous = current
        if frame > 537:
            return
        if frame == 247:
            audit.order = ActiveLists(tasks)
            audit.order.observer = count_impact
        impact_slots.clear()
        for actor in row["entities"].values():
            if actor["type"] != IMPACT:
                continue
            if actor["state"]["removing"] and not claims(actor):
                released.append(frame)
            else:
                impact_slots.update(claims(actor))
        actors = include_followers(row["entities"], row["player"])
        player = row["player"] if row["other"]["timing"].get("dispatched") is not False else None
        audit.observe(frame, actors, scene.sample(frame), player)

    result = compare(movie, Path(TRACE), None, [Path(ROOT)], observer=observe)
    if (result["comparedStates"], result["sceneSha256"]) != (states, digest) or next(tasks, None) is not None:
        raise ValueError("Incomplete Catfish trace or CPU replay")
    return dict(entries=audit.order.entries, duplicates=audit.order.duplicates,
                order=audit.report()["sameLayerOrder"], impactPairs=impact_pairs, releasedImpacts=released,
                equalFields=equal, failures=failures, advances=advances,
                firstPosition=result["metrics"]["position"].get("firstDifference"))


if __name__ == "__main__":
    if sys.argv[1:] == ["--trace"]:
        print(json.dumps(opening_order(), indent=2))
    else:
        unittest.main()
