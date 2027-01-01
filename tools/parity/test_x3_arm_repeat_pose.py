"""P04. The arm controller can request the same image in two single-tick entries."""
from collections import Counter
from hashlib import sha256
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from compare_movie_scene import compare
from movie_scene_armor_x3 import FOLLOWER
from native_x3_catfish_replay import vectors
from native_x3_catfish_scenes import CLIMB, FROST, NEONS, SCENES, load_scene, word
from test_x3_drill_submission import DebrisProbe

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
MOVIES = os.environ.get("XSHARP_TEST_MOVIES")
CLIMB_TRACE = os.environ.get("XSHARP_TEST_X3_CATFISH_CLIMB_TRACE")
NEONS_TRACE = os.environ.get("XSHARP_TEST_X3_CATFISH_NEONS_TRACE")
FROST_TRACE = os.environ.get("XSHARP_TEST_X3_FROST_TRACE")


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires private captures and US X3")
class ArmRepeatPose(unittest.TestCase):
    def test_entry_installs_the_request_and_the_transfer_gate_can_leave_it_pending(self):
        image = asm.load_game("X3")
        for title, n, address, pose in (
                (NEONS, 388, 0xCD92, 93), (NEONS, 537, 0xCDBD, 97),
                (CLIMB, 107, 0xCD92, 93), (CLIMB, 214, 0xCDBD, 97), (CLIMB, 834, 0xCDBD, 97),
                (FROST, 1127, 0xCDE5, 84)):
            scene = load_scene(ROOT, title)
            before = scene.sample(n-1)
            self.assertEqual((address, 1, pose, pose),
                             (word(before, 0x09EC), before[0x09EB], before[0x09EF], before[0x0A7C]))
            for mode in ("natural", "delay", "change cached image"):
                with self.subTest(title=title, display=n, mode=mode):
                    p = DebrisProbe(image, before)
                    pc = p.admit(scene.pad(n), word(scene.sample(n), 0x02FD))
                    if mode == "delay":
                        p.put(0x09EB, 2)
                    elif mode == "change cached image":
                        p.put(0x0A7C, pose + 2)
                    p.step(pc, vectors(title).get(n+1))
                    gate = p.trace.index(0x048090)
                    self.assertEqual(mode != "delay", 0x04B9AD in p.trace[:gate])
                    self.assertEqual(mode == "change cached image", 0x04BCA2 in p.trace[gate:p.trace.index(0x0480AA)])
                    self.assertEqual(address + (0 if mode == "delay" else 3), p.word(0x09EC))
                    self.assertEqual((1, pose), (p.byte(0x09EB), p.byte(0x0A7C)))
                    self.assertEqual(2, p.trace.count(0x01836B))
                    for slot in (0x09D8, 0x0AE8, 0x0B28):
                        self.assertEqual(pose | (128 if mode == "natural" else 0), p.byte(slot+23))

    @unittest.skipUnless(MOVIES and NEONS_TRACE, "Requires an unassisted Catfish neons trace")
    def test_both_firing_actions_leave_two_pending_parts_at_the_repeated_entries(self):
        self.check_parts(NEONS, NEONS_TRACE, 0, 701)

    @unittest.skipUnless(MOVIES and CLIMB_TRACE, "Requires an unassisted Catfish climbing trace")
    def test_the_first_climb_shot_and_its_neighbors_match_before_the_first_hold(self):
        self.check_parts(CLIMB, CLIMB_TRACE, 104, 121)

    @unittest.skipUnless(MOVIES and FROST_TRACE, "Requires an unassisted Frost Shield trace")
    def test_the_grounded_first_shot_matches_on_frost(self):
        self.check_parts(FROST, FROST_TRACE, 1124, 1136)

    def check_parts(self, title, trace, start, end):
        movie = Path(MOVIES) / (title + ".bk2")
        states, digest, archive = SCENES[title]
        self.assertEqual(archive, sha256(movie.read_bytes()).hexdigest())
        observations = Counter()
        differences = []

        def record(row):
            if row.get("type") != FOLLOWER or not start <= row["frame"] <= end:
                return
            self.assertEqual("matched", row["outcome"])
            for field in ("pending", "image"):
                value = row["fields"][field]
                if value["status"] != "equal":
                    differences.append((row["frame"], row["address"], field, value))
                observations[field] += 1

        report = compare(movie, Path(trace), None, [Path(ROOT)], actor_observer=record)
        self.assertEqual((states, digest), (report["comparedStates"], report["sceneSha256"]))
        count = 2 * (end-start+1)
        self.assertEqual({"image": count, "pending": count}, observations)
        self.assertEqual([], differences[:5])
