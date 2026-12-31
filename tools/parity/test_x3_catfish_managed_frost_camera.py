"""P02. Check the effect camera separately from the charged child's damage column."""
from collections import Counter, defaultdict
import unittest

from native_x3_catfish_replay import vectors
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_frost_detached_damage import FIRST, LAST
from native_x3_frost_fragment_probe import AVAILABLE, MOTION, OLD, ROOT, camera_run
from test_x3_catfish_managed_frost_charged import BEGIN, drops, occupancy, stock
from test_x3_catfish_managed_frost_earth import point
from test_x3_frost_fragment_camera import CAMERA


@unittest.skipUnless(AVAILABLE, "Requires X3 USA, private Frost Shield, initial WRAM and enemy metadata")
class FrostCamera(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = load_scene(ROOT, FROST)
        cls.current = camera_run(MOTION)
        cls.old = camera_run(OLD)

    def test_current_camera_retires_the_first_edge_piece_one_visit_earlier(self):
        # These two controls skip fragment visits during recovery. On this
        # path the first different retirement is at 782. The later edge at
        # 5106 belongs only to the CPU control with a changed damage column.
        slot = 0x1858
        for t in range(BEGIN, 782):
            self.assertEqual([(p[0], *p[3:]) for p in self.current[t].fragments],
                             [(p[0], *p[3:]) for p in self.old[t].fragments], t)
        for trial, offset in ((self.current, 0), (self.old, 1)):
            piece, = (p for p in trial[782].fragments if p[0] == slot)
            _, camera, y, active, left, top, remains, end_x, end_y = piece
            self.assertEqual((camera, y, active), (573 - 3 * offset, 128, 1))
            self.assertEqual((left, top), (129920, 72024))
            self.assertEqual((left >> 8) - camera, -66 + 3 * offset)
            self.assertEqual(remains, offset)
            self.assertEqual((end_x, end_y), (left - 640 * offset, top + 1296 * offset))
            self.assertEqual([p[6] for p in trial[783].fragments if p[0] == slot], [0] * offset)
            self.assertFalse(trial[5106].fragments)
            self.assertEqual(trial[5294].main[1][5], self.scene.sample(5294)[0x0A2F])

    def test_from_the_detached_hit_through_the_final_charge(self):
        base = self.scene.sample(0)
        player_delta = defaultdict(list)
        for t in range(FIRST, LAST + 1):
            r = self.scene.sample(t)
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
                (self.current, False, 4705, 1250, 1196, 202),
                (self.old, True, 4708, 1250, 1196, 202)):
            counts = Counter()
            changed, address, amount, active = [], [], [], {}
            n = 0
            for t, visit in trial.items():
                r = self.scene.sample(t)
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
                        expected = word(self.scene.sample(t - 1), 0x09DD) - 128 if before else word(r, CAMERA)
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
            self.assertEqual(counts, {(0, 1): 72, (1, 1): live, (1, 0): 72})
            self.assertEqual((n, len(changed), len(address), len(amount)), (visits, positions, slots, 66))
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
        self.assertEqual(changed, {})
