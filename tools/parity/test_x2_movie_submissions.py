"""P01. Additional CPU evidence does not supersede the pinned movie comparison."""
import unittest

from movie_scene_actors import SubmissionOrder
from x2_movie_submissions import CommandPairs


class CommandPairTests(unittest.TestCase):
    def test_cleared_counter_is_still_unknown_outside_the_cpu_report(self):
        paired = CommandPairs()
        paired.command(1, [0x1878, 0x1838])
        paired.command(2, [0x1838, 0x1878])
        general = SubmissionOrder("x2", paired.observe)
        memory = bytearray(8192)
        for frame in range(3):
            general.begin(frame, memory, None)
            general.add(frame, memory, 0x1838, {"draw": {"order": 1}}, (0, 0))
            general.add(frame, memory, 0x1878, {"draw": {"order": 2}}, (0, 0))
        self.assertEqual(3, general.counts["unavailable"])
        report = paired.report(general.counts)
        self.assertEqual(1, report["additionalEqual"])
        self.assertEqual(1, report["additionalDifferent"])
        self.assertEqual(2, report["firstDifference"]["frame"])
        self.assertEqual(1, report["stillUnavailable"])

    def test_missing_repeated_and_tied_images_do_not_pick_a_winner(self):
        paired = CommandPairs()
        paired.command(1, [1, 1, 2, 4])
        for a, b, order in [(1, 2, 1), (3, 4, 0), (2, 4, None)]:
            paired.observe(1, a, b, None, order)
        paired.observe(2, 2, 4, None, 1)
        self.assertEqual(4, paired.report({"unavailable": 4})["stillUnavailable"])

    def test_cross_check_does_not_count_existing_pairs_twice(self):
        paired = CommandPairs()
        paired.command(4, [4, 5])
        paired.observe(4, 5, 4, 0, 1)
        self.assertEqual(1, paired.report({"unavailable": 0})["confirmedNativeOrder"])
        with self.assertRaises(ValueError):
            paired.observe(4, 5, 4, 1, 1)
        with self.assertRaises(ValueError):
            paired.command(4, [4, 5])

    def test_incomplete_observation_is_rejected(self):
        with self.assertRaises(ValueError):
            CommandPairs().report({"unavailable": 1})


if __name__ == "__main__":
    unittest.main()
