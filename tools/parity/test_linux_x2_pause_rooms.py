"""Contract tests for the X2 rematch pause observer, including an optional pair of cold starts."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x2_pause_rooms as rooms
import linux_x2_rematch_work as work


def fixture():
    """Short artificial runs. Read the three decision boundaries from state, never the display number."""
    rows = []
    for point, actor in rooms.BODY_IDS.items():
        start = dict(room=point, branch=-1, visit=-1, pc=0x9932, point=8, phase=4)
        visits = [dict(start, point=point, visit=i, sample=100+i, frame=101+i, pc=0x9905,
                       life=16, route=0, edge=0, id=actor, xlock=128 if 1 <= i < 66 else 0,
                       meter=0 if i < 2 else min(32, i // 2)) for i in range(67)]
        rows.extend([start] + visits)
        rows.extend(dict(row, branch=-2) for row in [start] + visits)
        for key, i in enumerate((0, 1, 2, 66)):
            edge = dict(visits[i], branch=key, edge=4096)
            rows.extend([dict(edge, pc=0xE52E, frame=100+i), edge, dict(edge, pc=0x9F6C),
                         dict(edge, pc=0xC183, frame=133+i, route=1)])
    return rows


class PauseAcrossRooms(unittest.TestCase):
    def test_actor_and_poll_clocks_are_independent(self):
        result = rooms.check(fixture())
        self.assertEqual(len(result), 8)
        self.assertEqual(result[9], [(0, 100, 101, 133, 0, 0), (1, 101, 102, 134, 128, 0),
                                     (2, 102, 103, 135, 128, 1), (66, 166, 167, 199, 0, 32)])

    def test_a_missed_poll_or_a_changed_replay_cannot_pass(self):
        for branch, address, field, value in ((0, 0xE52E, "frame", 101), (1, 0x9905, "xlock", 0),
                                               (2, 0x9F6C, "edge", 0), (3, 0xC183, "route", 0),
                                               (-2, 0x9905, "meter", 7)):
            with self.subTest(branch=branch, field=field):
                rows = fixture()
                next(row for row in rows if row["room"] == 7 and row["branch"] == branch
                     and row["pc"] == address)[field] = value
                with self.assertRaises(ValueError):
                    rooms.check(rows)

    def test_gator_arena_cannot_supply_the_body_meter(self):
        rows = fixture()
        for row in rows:
            if row["room"] == 9 and row["pc"] != 0x9932:
                row["id"] = 0x45
        with self.assertRaisesRegex(ValueError, "Wrong actor"):
            rooms.check(rows)

    def test_all_forks_are_required_even_on_the_same_visit(self):
        with self.assertRaisesRegex(ValueError, "Missing branch"):
            rooms.check([r for r in fixture() if r["room"] != 9 or r["branch"] != 2])

    def test_require_two_separate_private_starts(self):
        with self.assertRaises(ValueError):
            rooms.compare(Path("."), Path("..") / Path.cwd().name)
        with self.assertRaises(ValueError):
            rooms.render(Path("unsafe]]"))
        with self.assertRaises(ValueError):
            rooms.private(Path(__file__).resolve().parent)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_PAUSE_ROOMS"), "Set XSHARP_TEST_X2_PAUSE_ROOMS")
    def test_recheck_original_polls(self):
        prefix = os.environ["XSHARP_TEST_X2_PAUSE_ROOMS"]
        count, digest, events, _ = rooms.compare(*(rooms.private(Path(prefix + suffix)) for suffix in ("A", "B")))
        self.assertEqual((count, digest), (5472, "de500354c84f758fcf6df5c599b3fe94c5f39a994a5e42b3037e16f00709b7ba"))
        self.assertEqual([(entry[1][0], entry[2][0], entry[3][0]) for entry in events.values()],
                         [(0, 100, 164), (0, 198, 262), (0, 248, 312), (64, 237, 301),
                          (0, 142, 206), (0, 642, 706), (32, 418, 482), (0, 115, 179)])
        self.assertEqual([entry[3][2] - entry[3][1] for entry in events.values()], [49] * 8)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_PAUSE_ROOMS") and os.environ.get("XSHARP_TEST_X2_REMATCH_WORK"),
                         "Set XSHARP_TEST_X2_PAUSE_ROOMS and XSHARP_TEST_X2_REMATCH_WORK")
    def test_live_handoffs_do_not_change_the_neutral_paths(self):
        prefix = os.environ["XSHARP_TEST_X2_REMATCH_WORK"]
        reference = rooms.private(Path(os.environ["XSHARP_TEST_X2_PAUSE_ROOMS"] + "A"))
        count, digest, *_ = work.compare(rooms.private(Path(prefix + "A")), rooms.private(Path(prefix + "B")), reference)
        self.assertEqual((count, digest), (1809, "a8ab75182f58c43a3b54602013402e492b133bff51283cb53edfa20925df43cb"))
