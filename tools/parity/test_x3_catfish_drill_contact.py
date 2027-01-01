"""P04. X3 receiver contact saved for the next Tornado Fang dispatch."""
from collections import Counter
from hashlib import sha256
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from compare_movie_scene import compare
from native_x3_catfish_replay import vectors
from native_x3_catfish_scenes import BEGIN, SCENES, TORNADO, load_scene, word
from native_x3_catfish_scheduler import TaskProbe

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
TRACE = os.environ.get("XSHARP_TEST_X3_CATFISH_BEGIN_TRACE")
TORNADO_TRACE = os.environ.get("XSHARP_TEST_X3_TORNADO_TRACE")
MOVIES = os.environ.get("XSHARP_TEST_MOVIES")


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the private opening and US X3")
class DrillContact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, BEGIN)

    def task(self, n):
        p = TaskProbe(self.image, self.scene.sample(n-1))
        return p, p.admit(self.scene.pad(n), word(self.scene.sample(n), 0x02FD))

    def test_the_receiver_writes_both_words_even_when_only_one_axis_overlaps_deeply(self):
        cases = ((553, 0x10D8, 0x1878, 1282, 2676),
                 (1014, 0x10D8, 0x1878, 1666, 2141),
                 (1095, 0x1118, 0x18D8, 1445, 2208),
                 (1155, 0x1118, 0x1858, 1439, 2201))
        for n, weapon, effect, x, y in cases:
            with self.subTest(sample=n):
                p, pc = self.task(n)
                p.step(pc, vectors(BEGIN).get(n+1))
                self.assertIn(0x04CFD2, p.trace)
                self.assertIn(0x04CFD8, p.trace)
                self.assertEqual((x, y), (p.word(weapon+51), p.word(weapon+53)))
                self.assertEqual(8, p.byte(weapon+1))
                for dx, dy in ((0, 0), (3, -2)):
                    p, pc = self.task(n+1)
                    p.put(weapon+51, x+dx, 2)
                    p.put(weapon+53, y+dy, 2)
                    p.step(pc, vectors(BEGIN).get(n+2))
                    self.assertIn(0x01ABDC, p.trace)
                    self.assertEqual((x+dx, y+dy), (p.word(effect+5), p.word(effect+8)))
                    self.assertEqual((16, 0x13), (p.byte(effect+10), p.byte(effect+22)))

    @unittest.skipUnless(TRACE and MOVIES, "Requires the private unassisted Catfish opening")
    def test_each_drill_fragment_keeps_its_receiver_contact_for_its_whole_lifetime(self):
        self.check_fragments(BEGIN, TRACE, 195)

    @unittest.skipUnless(TORNADO_TRACE and MOVIES, "Requires the private unassisted Tornado Fang recording")
    def test_the_standalone_tornado_recording_preserves_all_its_fragments(self):
        self.check_fragments(TORNADO, TORNADO_TRACE, 360)

    def check_fragments(self, title, trace, expected):
        positions, failures = Counter(), []

        def record(row):
            if not (row.get("type") or "").endswith(".X3DrillDebris"):
                return
            point = row["fields"]["position"]
            positions[point["status"]] += 1
            if point["status"] != "equal" and len(failures) < 4:
                failures.append((row["frame"], row["address"], point))

        movie = Path(MOVIES) / (title + ".bk2")
        states, digest, archive = SCENES[title]
        self.assertEqual(archive, sha256(movie.read_bytes()).hexdigest())
        report = compare(movie, Path(trace), None, [Path(ROOT)], actor_observer=record)
        self.assertEqual((states, digest), (report["comparedStates"], report["sceneSha256"]))
        self.assertEqual({"equal": expected}, positions, failures)
