"""B61. X2 USA Morgun tail publication and neighboring Gas Pipe contact.

Include the two actual marker 76 vents. In the jump and selector controls
only the vent position moves to probe individual edges. The priority
controls additionally supply a second overlapping actor.
"""

import os
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x2_beetron_contacts import SHOT
from test_x2_morgun_contacts import armed, bullet, edges
from test_x2_morgun_path import (
    Watch, approach, directory, facing, fork, load_game, origin, place, pose, stage, visit,
)


UPPER, LOWER = 0x0D58, 0x0D98
TAILS = ((-7, 26, 8, 9), (-32, 13, 13, 13), (-5, 14, 5, 9), (11, -28, 5, 9),
         (17, -19, 5, 13), (15, -5, 5, 12), (-29, -2, 11, 12), (-25, -7, 11, 9),
         (23, 15, 11, 13), (26, 1, 8, 9), (0, 14, 6, 9), (-27, 1, 9, 7),
         (-8, -37, 11, 11), (11, 0, 15, 0))


def vent(p, d):
    return p.byte(d + 51), p.byte(d + 2), p.byte(d + 52), p.word(d + 32)


def check(p, pipe, tick):
    """Run one pipe, preserving its ordinary slot dispatch and earlier publication state."""
    winners, comparisons = [], []

    def watch(pc):
        if pc == 0x08D8A5:
            comparisons.append((p.x, p.y))
        if pc == 0x08D80D:
            winners.append((p.word(0), p.a & 255))

    with patch.object(p, "trace", Watch(watch)):
        trace = visit(p, tick, pipe)
    return 0x02CB9D in trace, winners, comparisons, trace


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class MorgunVents(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = load_game("X2")
        cls.prefix = stage(image)
        cls.events = directory(image)
        p, cls.d = approach(cls.prefix, cls.events[76])
        for tick in range(37):
            visit(p, tick)
        cls.before = p
        cls.published = fork(p)
        visit(cls.published, 37, cls.d)

    def test_both_actual_vents_prior_gate_and_alternating_presentation(self):
        p, d = approach(self.prefix, self.events[76])
        checks, requests = [], []
        for tick in range(45):
            def watch(pc):
                if pc == 0x02CB9D:
                    requests.append((tick, p.d, p.word(0), p.word(d + 32), p.byte(d + 59), p.a & 255))
                if pc == 0x08D7E7:
                    checks.append((tick, p.d))

            with patch.object(p, "trace", Watch(watch)):
                visit(p, tick)
            for pipe, first in ((UPPER, 37), (LOWER, 43)):
                if tick < 30:
                    self.assertEqual(vent(p, pipe), (0, 0, 30 - tick, 0xCDD8))
                elif tick < first:
                    self.assertEqual(vent(p, pipe), (0, 2, 270 - tick, 0xCDD8))
                elif tick == first:
                    self.assertEqual(vent(p, pipe), (2, 0, 270 - tick, 0xCDD8))
                else:
                    self.assertEqual(vent(p, pipe), (2, 2, 91 + first - tick, 0xCDDD))
                if tick <= first:
                    gate = 0 if tick < 32 else 0x81 if tick % 4 == 0 else 1
                    self.assertEqual(p.byte(pipe + 14), gate)
        self.assertEqual(requests, [(37, UPPER, d, 0xC85A, 1, 0x5F), (43, LOWER, d, 0xC85A, 1, 0x5F)])
        self.assertEqual(checks, [(t, pipe) for t in range(33, 44) for pipe in (UPPER, LOWER)
                                  if pipe == LOWER or t <= 37])

    def test_lower_vent_vertical_equality_and_fraction_controls(self):
        p = fork(self.before)
        for tick in range(37, 43):
            visit(p, tick)
        self.assertEqual((origin(p, self.d), p.word(self.d + 32)), ((2653, 306), 0xC85A))
        visit(p, 43, self.d)
        self.assertEqual((origin(p, self.d), p.byte(self.d + 7)), ((2654, 308), 200))
        for y in (307, 308):
            for fraction in (0, 200, 255):
                q = fork(p)
                q.put(self.d + 7, fraction)
                q.put(self.d + 8, y, 2)
                fire, winners, comparisons, _ = check(q, LOWER, 43)
                self.assertEqual(comparisons[0], (0xCDD8, 0xC85A))
                self.assertEqual((fire, winners), (True, [(self.d, 0x1F)]) if y == 308 else (False, []))

    def test_all_tail_records_inclusive_edges_against_the_emitting_pipe(self):
        for selector, (dx, dy, rx, ry) in enumerate(TAILS):
            p = fork(self.published)
            p.d = self.d
            p.put(self.d + 15, selector)
            p.run(0x02BC85, limit=100)
            offset = 0xC850 + 5 * selector
            self.assertEqual((p.word(self.d + 32), p.byte(self.d + 59)), (offset, 1))
            self.assertEqual((facing(p, self.d), facing(p, UPPER)), (0, 64))
            for x, y, hit in edges(dx + 4, dy, rx + 19, ry + 12):
                with self.subTest(marker=selector, delta=(x, y)):
                    q = fork(p)
                    q.put(UPPER + 5, 2649 + x, 2)
                    q.put(UPPER + 8, 297 + y, 2)
                    fire, winners, comparisons, _ = check(q, UPPER, 37)
                    self.assertEqual(comparisons[0], (0xCDD8, offset))
                    self.assertEqual(fire, hit)
                    if hit:
                        self.assertEqual(winners, [(self.d, 0x1F)])

    def test_zero_height_tail_on_the_real_marker_71_jump(self):
        p, d = approach(self.prefix, self.events[71])
        for tick in range(127):
            trace = visit(p, tick)
            self.assertNotIn(0x02CB9D, trace)
            if tick == 125:
                self.assertEqual(p.word(d + 32), 0xC88C)
        self.assertEqual((origin(p, d), facing(p, d), pose(p, d)), ((2748, 784), 64, (40, 3, 13)))
        self.assertEqual((p.word(d + 32), p.byte(d + 59)), (0xC891, 1))
        self.assertEqual((origin(p, LOWER), vent(p, LOWER)), ((2646, 743), (0, 2, 144, 0xCDD8)))
        # The real vent is too far. Center only that vent on the published horizontal segment.
        for dy in (-13, -12, 0, 12, 13):
            q = fork(p)
            q.put(LOWER + 5, 2741, 2)
            q.put(LOWER + 8, 784 + dy, 2)
            fire, winners, comparisons, _ = check(q, LOWER, 127)
            self.assertIn((0xCDD8, 0xC891), comparisons)
            self.assertEqual((fire, winners), (True, [(d, 0x1F)]) if abs(dy) <= 12 else (False, []))

    def test_lethal_buster_withdraws_publication_before_ignition(self):
        for fatal in (False, True):
            p = fork(self.before)
            if fatal:
                armed(p, bullet(p.image, 0), 2649, 297)
            visit(p, 37, self.d)
            fire, winners, comparisons, trace = check(p, UPPER, 37)
            self.assertEqual(winners, [(self.d, 0x1F)])
            self.assertEqual(comparisons, [(0xCDD8, 0xC805 if fatal else 0xC85A)])
            self.assertIn(0x02CB94, trace)
            self.assertEqual((fire, p.byte(self.d + 59)), (not fatal, int(not fatal)))

    def test_first_geometric_winner_can_block_an_eligible_later_actor(self):
        other = 0x0DD8
        for identity, published, gate, winner, fire in (
                (0, 1, 0, self.d, False),
                (2, 1, 0, self.d, False),
                (0x1F, 0, 0, self.d, False),
                (2, 1, 1, other, True),
                (0x1F, 1, 0, self.d, True)):
            p = fork(self.published)
            for i in range(64):
                p.put(other + i, p.byte(self.d + i))
            p.put(self.d + 10, identity)
            p.put(self.d + 59, published)
            p.put(self.d + 48, gate)
            found, winners, _, _ = check(p, UPPER, 37)
            self.assertEqual((found, winners), (fire, [(winner, p.byte(winner + 10))]))

    def test_vent_does_not_offer_a_weapon_target_in_any_phase(self):
        for selector, age in ((0, 0), (1, 0), (3, 6)):
            for right in (False, True):
                p = fork(self.published)
                shot = bullet(p.image, selector, age, right)
                x, y = origin(p, UPPER)
                for tick in range(37, 145):
                    armed(p, shot, x + (-15, 0, 15)[tick % 3], y)
                    before = bytes(p.byte(SHOT + n) for n in range(64))
                    trace = visit(p, tick, UPPER)
                    self.assertNotIn(0x08D79A, trace)
                    self.assertEqual(0x08D752 in trace, 38 <= tick <= 142)
                    self.assertEqual(bytes(p.byte(SHOT + n) for n in range(64)), before)
                self.assertEqual(vent(p, UPPER)[0], 0)

    def test_destroyed_morgun_keeps_the_placement_consumed_only_camera_exit_releases_it(self):
        p, d = fork(self.before), self.d
        flag = 0x7E0000 + p.word(d + 12)
        self.assertEqual(p.byte(flag), 1)
        armed(p, bullet(p.image), 2649, 297)
        self.assertIn(0x08D79A, visit(p, 37, d))
        self.assertIn(0x00DB5C, visit(p, 38, d))
        self.assertEqual((p.byte(d), p.byte(flag)), (0, 1))

        p, d = approach(self.prefix, self.events[76])
        visit(p, 0, d)
        self.assertEqual(p.byte(flag), 1)
        p.put(0x1E5D, 0, 2)
        visit(p, 1, d)
        self.assertIn(0x00DB4B, visit(p, 2, d))
        self.assertEqual((p.byte(d), p.byte(flag)), (0, 0))

    def test_burn_player_edges_duration_and_closing(self):
        p = fork(self.published)
        for x, y, hit in edges(-1, 1, 26, 22):
            q = fork(p)
            place(q, 2662 + x, 295 + y)
            visit(q, 37, UPPER)
            self.assertEqual(q.byte(0x09FF), 16)
            visit(q, 38, UPPER)
            self.assertEqual(q.byte(0x09FF), 0x8E if hit else 16)
        requests = []
        for tick in range(37, 144):
            trace = visit(p, tick, UPPER)
            if 0x02CC7D in trace:
                requests.append(tick)
                self.assertEqual(p.byte(UPPER + 15), 0)
            self.assertEqual(0x08D752 in trace, 38 <= tick <= 142)
            if 38 <= tick < 128:
                self.assertEqual(vent(p, UPPER), (2, 2, 128 - tick, 0xCDDD))
            elif 128 <= tick < 143:
                self.assertEqual(vent(p, UPPER), (2, 4, 0, 0xCDDD))
            if tick == 143:
                self.assertIn(0x00D859, trace)
                self.assertEqual((vent(p, UPPER), p.byte(UPPER + 14)), ((0, 0, 120, 0xCDD8), 0x81))
        self.assertEqual(requests, [44, 60, 76, 92, 108, 124])

    def test_expiry_preempts_the_winner_and_camera_removal_preempts_expiry(self):
        for near in (False, True):
            p = fork(self.published)
            p.put(UPPER + 52, 1)
            if not near:
                p.put(0x1E5D, 0, 2)
            trace = visit(p, 37, UPPER)
            self.assertNotIn(0x08D7D5, trace)
            if near:
                self.assertEqual(vent(p, UPPER), (0, 0, 120, 0xCDD8))
            else:
                self.assertEqual((p.byte(UPPER + 1), p.byte(UPPER + 52)), (4, 1))
                self.assertIn(0x02CC19, visit(p, 38, UPPER))
                self.assertEqual(p.byte(UPPER), 0)


if __name__ == "__main__":
    unittest.main()
