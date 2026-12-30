"""P02. Check the effect camera separately from the charged child's damage column."""
from collections import Counter, defaultdict
import unittest

from native_x3_catfish_replay import vectors
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_frost_detached_damage import FIRST, LAST, outcome
from native_x3_frost_fragment_probe import AVAILABLE, MOTION, OLD, ROOT, camera_run
from test_x3_catfish_managed_frost_charged import drops, occupancy, stock
from test_x3_catfish_managed_frost_earth import point
from test_x3_frost_fragment_camera import CAMERA, EDGE, FRAGMENT


@unittest.skipUnless(AVAILABLE, "Requires X3 USA, private Frost Shield, initial WRAM and enemy metadata")
class FrostCamera(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = load_scene(ROOT, FROST)
        _, cls.shifted = outcome(ROOT, change_column=True)
        cls.current = camera_run(MOTION)
        cls.old = camera_run(OLD)

    def frame(self, t):
        return self.shifted[t - FIRST] if t >= FIRST else self.scene.sample(t)

    def test_current_camera_retires_the_edge_fragment_at_the_same_position(self):
        expected = point(self.frame(EDGE - 1), FRAGMENT)
        for trial, offset in ((self.current, 0), (self.old, 1)):
            (piece,) = trial[EDGE].fragments
            m, x, y, active, left, top, remains, moved_x, moved_y = piece
            self.assertEqual((m, x, y, active), (FRAGMENT, 431 + 3 * offset, 128, 1))
            self.assertEqual([left, top], expected)
            self.assertEqual(remains, offset)
            self.assertEqual([len(trial[t].main[3]) for t in range(EDGE, EDGE + 4)],
                             [2] * (2 + offset) + [0] * (2 - offset))
            self.assertEqual(trial[5294].main[1][5], 184 - offset)
        self.assertEqual(self.scene.sample(5294)[0x0A2F], 201)

    def test_from_the_column_change_through_the_final_charge(self):
        base = self.scene.sample(0)
        player_delta = defaultdict(list)
        for t, r in enumerate(self.shifted, FIRST):
            _, player, actors, shields, items, rng, _, _, _ = self.current[t].main
            self.assertEqual(rng, word(r, 0x09D6), t)
            self.assertEqual({m: fields[:2] for m, fields in actors.items()}, occupancy(r), t)
            self.assertEqual(items, drops(r), t)
            expected = stock(r, base)
            for i, (actual, native) in enumerate(zip(player, expected, strict=True)):
                if actual != native:
                    player_delta[i].append(t)
            self.assertEqual(len(shields), expected[14], t)
        # The original projection of the firing timer is still independent.
        self.assertEqual(player_delta, {0: list(range(5294, 5409))})
        self.assertEqual(LAST - FIRST + 1, 484)

    def test_camera_argument_movement_gate_and_retained_slots(self):
        scheduled = set(vectors(FROST)) - {828}
        for trial, before, live, visits, positions, slots in (
                (self.current, False, 4940, 1309, 1252, 202),
                (self.old, True, 4943, 1310, 1260, 203)):
            counts = Counter()
            changed, address, amount, active = [], [], [], {}
            n = 0
            for t, visit in trial.items():
                r = self.frame(t)
                if t in scheduled:
                    self.assertEqual(visit, trial[t - 1], t)
                elif visit.late.frozen:
                    self.assertFalse(visit.fragments, t)
                else:
                    active = {}
                    n += bool(visit.fragments)
                    for m, x, y, exists, left, top, remains, end_x, end_y in visit.fragments:
                        counts[exists, remains] += 1
                        self.assertIn(m, range(0x1818, 0x1D18, 32))
                        expected = word(self.frame(t - 1), 0x09DD) - 128 if before else word(r, CAMERA)
                        self.assertEqual((x, y), (expected - 1280, 128), t)
                        if exists:
                            inside = -64 <= (left >> 8) - x < 320 and -64 <= (top >> 8) - y < 288
                            self.assertEqual(remains, int(inside), t)
                        if remains:
                            self.assertNotIn(m, active, t)
                            active[m] = [end_x, end_y]
                expected = {m: point(r, m) for m in range(0x1818, 0x1D18, 32)
                            if r[m] and r[m + 10] in (54, 55)}
                if expected != active:
                    changed.append(t)
                if expected.keys() != active.keys():
                    address.append(t)
                if len(expected) != len(active):
                    amount.append(t)
            self.assertEqual(counts, {(0, 1): 76, (1, 1): live, (1, 0): 76})
            self.assertEqual((n, len(changed), len(address), len(amount)), (visits, positions, slots, 67))
            self.assertEqual((changed[0], address[0], amount[0]), (349, 351, 351))

    def test_main_outputs_and_pose_readings_are_separate_from_fragment_records(self):
        changed = defaultdict(list)
        for t, visit in self.current.items():
            previous = self.old[t]
            self.assertEqual((previous.held, previous.before, previous.player, previous.late),
                             (visit.held, visit.before, visit.player, visit.late), t)
            for i, (a, b) in enumerate(zip(previous.main, visit.main, strict=True)):
                if a != b:
                    changed[i].append(t)
        self.assertEqual(changed, {1: list(range(5108, LAST + 1)), 3: [5107, 5108]})
