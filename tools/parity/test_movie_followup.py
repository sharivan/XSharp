"""Protect the December comparison boundaries independently of private movies."""
from copy import deepcopy
import unittest

import movie_followup as followup


class MovieFollowupTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.metrics = followup.read("metrics")
        cls.actors = followup.read("actors")

    def test_windows_and_actor_links_stay_separate(self):
        records = followup.review(self.metrics, self.actors)
        self.assertEqual((1848, 276), (len(self.metrics), len(self.actors)))
        self.assertNotIn("Chop Register Floor Travel With CSG.bk2", records)
        for game, movies, states, complete, occupied, matched in (
                ("X1", 22, 31247, 14, 195500, 145138),
                ("X2", 10, 32723, 1, 386132, 282135),
                ("X3", 6, 11455, 3, 131542, 67240)):
            group = [s for s in records.values() if s.stage.startswith(game)]
            self.assertEqual((movies, states, complete, occupied, matched),
                             (len(group), sum(s.states for s in group), sum(s.six for s in group),
                              sum(s.occupied for s in group), sum(s.matched for s in group)))
        self.assertEqual((75425, 83026), (sum(r.states for r in records.values()),
                                        sum(r.states for r in records.values()) + followup.RESET_STATES))
        self.assertEqual(followup.OUTPUT.read_text(encoding="utf-8"), followup.render(records))

    def test_first_mismatch_preserves_ties_and_independent_gaps(self):
        records = followup.review(self.metrics, self.actors)
        neon = records["Moth Stage (begin with neons).bk2"]
        self.assertEqual((484, ("camera", "image", "imageTimer", "logicCounter", "position", "rng", "velocity")),
                         neon.difference)
        self.assertEqual(0, neon.gap[0])
        self.assertEqual(734, records["Frost Shield.bk2"].difference[0])
        self.assertEqual(286, records["Penguin Stage (ending).bk2"].difference[0])
        heart = records["Catfish Stage (heart tank).bk2"]
        self.assertTrue(heart.six)
        self.assertEqual((209, ("rawStateFamily",)), heart.difference)
        self.assertGreater(heart.occupied, heart.matched)

    def test_six_field_prefix_stops_at_a_missing_observation_or_a_difference(self):
        records = followup.review(self.metrics, self.actors)
        for name, limit in (("Moth Stage (begin with neons)", 0),
                            ("Frost Shield", 350), ("Penguin Stage (ending)", 286),
                            ("Gap Jumps", 2185), ("Catfish Stage (climbing to body armor)", 155)):
            with self.subTest(name=name):
                self.assertEqual(limit, records[name + ".bk2"].prefix)
        for scene in records.values():
            self.assertEqual(scene.six, scene.prefix == scene.states)
        # A raw controller state outside the six fields can differ independently.
        heart = records["Catfish Stage (heart tank).bk2"]
        self.assertEqual(heart.prefix, heart.states)

    def test_inconsistent_tables_cannot_publish(self):
        for kind in ("count", "empty", "out_of_range", "duplicate", "checkpoint",
                     "missing_field", "pool_count", "duplicate_pool", "absent_pool", "bad_hidden",
                     "overlap", "late_first"):
            with self.subTest(kind=kind):
                metrics, actors = deepcopy(self.metrics), deepcopy(self.actors)
                if kind == "count":
                    metrics[0]["equal"] = "1"
                elif kind == "empty":
                    metrics[0]["first_difference"] = ""
                elif kind == "out_of_range":
                    metrics[0]["first_difference"] = metrics[0]["states"]
                elif kind == "duplicate":
                    metrics.append(metrics[0])
                elif kind == "checkpoint":
                    actors[0]["checkpoint"] = "7"
                elif kind == "missing_field":
                    metrics.pop()
                elif kind == "pool_count":
                    actors[0]["unlinked"] = "9"
                elif kind == "duplicate_pool":
                    actors.append(actors[0])
                elif kind == "absent_pool":
                    actors.pop()
                elif kind in ("overlap", "late_first"):
                    metrics[0].update(equal="0", different="1", unavailable=str(int(metrics[0]["states"]) - 1),
                                      first_difference="2" if kind == "late_first" else "0",
                                      first_unavailable="1" if kind == "late_first" else "0")
                else:
                    actors[0]["matchedHidden"] = "1"
                with self.assertRaises(ValueError):
                    followup.review(metrics, actors)
