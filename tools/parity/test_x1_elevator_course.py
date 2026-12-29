"""B72, optional uninterrupted X1 stage 07 elevator comparison.

Run explicitly with --replay and the approved X1 image. The ordinary
test queue uses the separate threshold controls in test_x1_elevator_follow.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x1_elevator_follow import LAST, boarding, check_entry, check_visit


REPLAY = __name__ == "__main__" and sys.argv[1:] == ["--replay"]


@unittest.skipUnless(REPLAY and os.environ.get("XSHARP_TEST_ROM_X1"), "Requires --replay and the approved X1 image")
class ElevatorCourse(unittest.TestCase):
    def test_all_player_actor_and_foreground_visits(self):
        p = boarding(load_game("X1"))
        check_entry(self, p)
        for t in range(LAST + 1):
            with self.subTest(visit=t):
                check_visit(self, p, t)


if __name__ == "__main__":
    unittest.main(argv=[sys.argv[0]] if REPLAY else None)
