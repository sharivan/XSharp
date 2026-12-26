"""X2 USA Rideroid G boarding and attack probes."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import M, X, Probe
from test_x2_bank03_rabbit import ARMOR, PILOT, placed, step


def pilot_visit(p, tick):
    """The singleton precedes the type-three slots. Player controls stay fixed."""
    p.d = 0
    p.p |= M | X
    step(p, tick)
    for a in (0xE9, 0xEA, 0xA4, 0x09D3):
        p.put(a, 0)
    p.d = 0
    p.run(0xD1C1, limit=10000)


def position(p):
    return tuple(p.word(PILOT + i + 1) * 256 + p.byte(PILOT + i) for i in (4, 7))


def boarding_race_samples(image):
    """The competing player is placed at the settled armor only on the landing visit.

    Keys are (initial player X minus pilot X, claimed). Deltas are Q8, positive
    right/down. The split before $03:9850 separates movement from terrain.
    """
    result = {}
    for dx, landing in ((-32, 94), (32, 96)):
        base = placed(image, 8, 13, dx)
        for t in range(1, landing):
            pilot_visit(base, t)
        for claimed in (False, True):
            p = deepcopy(base)
            if claimed:
                p.put(0x09DD, p.word(ARMOR + 5), 2)
                p.put(0x09E0, p.word(ARMOR + 8), 2)
            step(p, landing)
            signal = p.byte(0x0A7B)
            p.d = PILOT
            p.p |= M | X
            before = position(p)
            if (p.word(PILOT + 2), p.byte(PILOT + 43) & 4) != (0x0102, 4):
                raise ValueError("Expected first landing poll")
            p.run(0x039935)
            delta = tuple(now - prior for now, prior in zip(position(p), before))
            advanced = 0x00D919 in p.trace
            p.run(0x039850, limit=5000)
            result[dx, claimed] = dict(
                tick=landing, before=before, delta=delta, after=position(p), advanced=advanced,
                action=p.byte(PILOT + 2), health=p.byte(PILOT + 39), occupied=bool(p.byte(0x0CD8) & 64),
                player=p.byte(0x09FF), request=signal, final_request=p.byte(0x0A7B),
            )
    return result


def mounted_action(image, action, dx=70, dy=0):
    """Controlled point (100,100), initialized type-three header and mounted receiver."""
    p = Probe(image, d=PILOT, db=6)
    p.put(PILOT, 0x0201, 2)
    p.put(PILOT + 10, 0x802F, 2)
    p.run(0xDA22)
    for offset, value in ((2, action), (14, 1), (16, 64), (17, 64), (18, 4), (30, 64),
                          (39, 48), (38, 2), (43, 4), (51, 64)):
        p.put(PILOT + offset, value)
    p.put(PILOT + 5, 100, 2)
    p.put(PILOT + 8, 100, 2)
    p.put(PILOT + 32, 0xCD9E, 2)
    p.put(0x09DD, 100 + dx, 2)
    p.put(0x09E0, 100 + dy, 2)
    p.put(0x09F8, 0xA153, 2)
    p.put(0x09FF, 16)
    return p


def action_tick(p, *, contact=4, clock=0):
    p.put(PILOT + 43, contact)
    p.put(0x09CC, clock)
    p.run(0x03984B, stop={0x039850}, limit=5000)


def wall_jump_samples(image):
    """Pause, Walk and the next action, with the same inputs as the C# motion probe.

    The pilot starts at (100,100) and the left-facing player is at (178,y).
    Return (tick, action, deltaX, deltaY, forceBit, draws, rngWord) per visit.
    Only visit two has the optional wall bit and weapon-allocation pulse.
    """
    samples = {}
    for seed in (0x013E, 0x023B):
        for y in (76, 77):
            for wall in (False, True):
                for shot in (False, True):
                    p = mounted_action(image, 6, 78, y - 100)
                    p.put(0x09D6, seed, 2)
                    path = []
                    for t in range(1, 4):
                        start = position(p)
                        p.put(0x1F1E, int(shot and t == 2))
                        action_tick(p, contact=5 if wall and t == 2 else 4, clock=t)
                        dx, dy = (now - old for now, old in zip(position(p), start))
                        path.append((t, p.byte(PILOT + 2), dx, dy, bool(p.byte(PILOT + 16) & 128),
                                     p.trace.count(0x08CB42), p.word(0x09D6)))
                    samples[seed, y, wall, shot] = path
    return samples


def fist_overlap_samples(image):
    """Sweep both axes through each fist center, including the four corners.

    Keys are (side, reach, dx, dy). The standing player's integer origin is
    (100 + dx, 100 + dy). Values are raw HP after the fist check alone.
    """
    samples = {}
    for flags, reach, rx in ((0x40, 6, 15), (0x50, 35, 15), (0x60, 37, 19)):
        for side in (-1, 1):
            cx = side * reach
            offsets = [(cx + x, 5) for x in range(-20, 21)]
            offsets += [(cx, 5 + y) for y in range(-22, 23) if y]
            offsets += [(cx + x, 5 + y) for x in (-rx, rx) for y in (-21, 21)]
            for dx, dy in offsets:
                p = mounted_action(image, 8, dx, dy)
                p.put(PILOT + 17, 0 if side < 0 else 64)
                p.put(PILOT + 15, flags)
                p.run(0x039D5C)
                if (p.word(PILOT + 32), p.byte(PILOT + 38)) != (0xCD9E, 3):
                    raise ValueError("Fist descriptor or contact power still active")
                samples[side, reach, dx, dy] = p.byte(0x09FF)
    return samples


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank03Rideroid(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_exact_landing_claim_adds_one_arc_step_before_contact_and_terrain(self):
        samples = boarding_race_samples(self.image)
        for dx, landing, x, y, fraction, delta in (
            (-32, 94, 624, 1870, 0, (256, 832)), (32, 96, 558, 1875, 192, (-256, 960)),
        ):
            before = (x * 256, y * 256 + fraction)
            self.assertEqual(samples[dx, False], dict(
                tick=landing, before=before, delta=(0, -2048), after=(before[0], before[1] - 2048),
                advanced=False, action=4, health=48, occupied=False, player=16, request=0, final_request=0,
            ))
            self.assertEqual(samples[dx, True], dict(
                tick=landing, before=before, delta=delta, after=(before[0] + delta[0], y * 256 + ((fraction + delta[1]) % 256)),
                advanced=True, action=20, health=3, occupied=True, player=0x8E, request=0xAC, final_request=0x8E,
            ))

    def test_fist_descriptors_and_marker_contact_write_order(self):
        self.assertEqual(tuple(read(self.image, 0x06A153, 4)), (0, 255, 6, 14))
        for i, (reach, radius) in enumerate(((6, 9), (35, 9), (37, 13))):
            self.assertEqual(tuple(read(self.image, 0x06CDA8 + 4 * i, 4)),
                             (256 - reach, 4, radius, 7))
        for marker, lock, dx, hit in ((0, 0, 6, False), (64, 1, 6, False),
                                      (64, 0, 21, True), (64, 0, 22, False)):
            p = mounted_action(self.image, 8, dx, 5)
            p.put(PILOT + 15, marker)
            p.put(0x0A62, lock)
            p.run(0x039D5C)
            self.assertEqual(0x08D865 in p.trace, bool(marker and not lock))
            self.assertEqual(0x039D7C in p.trace, hit)
            expected = [(0x0A7B, 0x8E), (0x09FF, 12), (0x09FF, 0x8C)] if hit else []
            self.assertEqual([(a & 65535, v) for a, v in p.writes if a & 65535 in (0x0A7B, 0x09FF)], expected)
            self.assertEqual(p.byte(PILOT + 38), 3 if marker else 2)

    def test_fist_sweep_keeps_both_equality_edges_on_each_axis(self):
        samples = fist_overlap_samples(self.image)
        self.assertEqual(len(samples), 534)
        for (side, reach, dx, dy), hp in samples.items():
            radius = 19 if reach == 37 else 15
            hit = abs(dx - side * reach) <= radius and abs(dy - 5) <= 21
            self.assertEqual(hp, 0x8C if hit else 16, (side, reach, dx, dy))

    def test_walk_incoming_shot_precedes_wall_force_but_follows_height_force(self):
        samples = wall_jump_samples(self.image)
        self.assertEqual(len(samples), 16)
        for (seed, y, wall, shot), (pause, walk, jump) in samples.items():
            first, second = (0x0341, 0x094A) if seed == 0x013E else (0x0641, 0x1253)
            self.assertEqual(pause, (1, 10, 0, 0, False, 1, first))
            choose = y == 76 or wall or shot
            forced = y == 76 or (wall and not shot)
            self.assertEqual(walk, (2, 12 if choose else 10, 376, 0, forced, 0, first))
            if not choose:
                self.assertEqual(jump, (3, 10, 376, 0, False, 0, first))
            else:
                dx = -376 if not forced and second % 2 == 0 else 376
                self.assertEqual(jump, (3, 12, dx, -1299, False, int(not forced), first if forced else second))

    def test_wait_asymmetry_damage_and_early_claim_order(self):
        for dx in (-97, -96, 95, 96):
            p = mounted_action(self.image, 0, dx)
            p.put(PILOT + 16, 0)
            p.put(PILOT + 39, 3)
            near = -96 <= dx < 96
            for t in range(1, 62):
                action_tick(p, clock=t)
                if t in (1, 2, 60, 61):
                    self.assertEqual((p.byte(PILOT + 2), p.byte(PILOT + 52)),
                                     (2 if near and t == 61 else 0, 61 - t if near else 0))
                    self.assertEqual(0x039916 in p.trace, near and t > 1)
            self.assertEqual(p.byte(PILOT + 3), 0 if near else 2)
        for occupied in (False, True):
            for action in (0, 4):
                p = mounted_action(self.image, 0, 96)
                p.put(PILOT + 16, 0)
                p.put(PILOT + 39, 0x82)
                p.put(PILOT + 3, action)
                p.put(PILOT + 52, 2)
                p.put(0x0CD8, 64 if occupied else 0)
                action_tick(p)
                self.assertLess(p.trace.index(0x039931), p.trace.index(0x039CE8))
                self.assertEqual((p.word(PILOT + 2), p.byte(PILOT + 52)),
                                 (20 if occupied else 2, 1 if action else 2))

    def test_player_takes_vehicle_on_first_idle_check_and_pilot_releases_on_visit_nineteen(self):
        for dx, muzzle, face in ((-32, 611, 64), (32, 573, 0)):
            p = placed(self.image, 8, 13, dx)
            p.put(0x09DD, p.word(ARMOR + 5), 2)
            p.put(0x09E0, p.word(ARMOR + 8), 2)
            for t in range(1, 50):
                pilot_visit(p, t)
                if t == 29:
                    self.assertEqual((p.byte(PILOT + 2), p.byte(0x0CD8)), (0, 0))
                if t == 30:
                    self.assertEqual((p.word(PILOT + 2), p.byte(0x0CD8), p.byte(0x0A7B)), (20, 64, 0xAC))
                if t == 31:
                    self.assertEqual((p.word(PILOT + 2), p.byte(PILOT + 51)), (0x0214, face))
                self.assertEqual(p.byte(0x1318), int(t == 49))
            self.assertEqual((p.byte(0x1322), p.word(0x131D), p.word(0x1320)), (0x21, muzzle, 1864))

    def test_pilot_mount_reverses_direction_and_requests_one_shared_effect(self):
        for facing in (0, 64):
            p = mounted_action(self.image, 4)
            p.put(PILOT + 51, facing)
            signals = []
            for t in range(1, 31):
                action_tick(p)
                if t == 1:
                    self.assertEqual((p.byte(PILOT + 51), p.word(PILOT + 20)), (facing ^ 64, 0xD2B1))
                if 0x038BFF in p.trace:
                    signals.append(t)
                self.assertEqual(p.byte(PILOT + 2), 4 if t < 30 else 6)
            self.assertEqual(signals, [29])
            self.assertEqual(p.word(0x1822), 0x1310)
            action_tick(p)
            self.assertEqual((p.word(PILOT + 2), p.byte(PILOT + 52)), (0x0106, 255))

    def test_walk_tests_distance_after_movement_with_fractional_asymmetry(self):
        for dx, expected in ((53, 8), (54, 10), (112, 10), (113, 16),
                             (-54, 8), (-55, 10), (-113, 10), (-114, 16)):
            p = mounted_action(self.image, 10)
            p.put(PILOT + 5, 500, 2)
            p.put(0x09DD, 500 + dx, 2)
            action_tick(p)
            self.assertEqual((p.byte(PILOT + 2), p.byte(PILOT + 51), position(p)[0]),
                             (expected, 64 if dx > 0 else 0, 500 * 256 + (376 if dx > 0 else -376)))
        for dx, high, contact, shot, next_state in (
            (113, True, 5, True, 16), (54, False, 5, False, 12), (53, False, 4, True, 12),
            (53, False, 0, True, 22), (70, False, 4, False, 10),
        ):
            p = mounted_action(self.image, 10, dx, -24 if high else 1)
            p.put(0x1F1E, int(shot))
            action_tick(p, contact=contact)
            self.assertEqual(p.byte(PILOT + 2), next_state)
        p = mounted_action(self.image, 10, 70, 1)
        p.put(0x1F1E, 1)
        p.put(0x09E9, 64)
        action_tick(p)
        self.assertEqual((p.byte(PILOT + 2), bool(0x039D53 in p.trace)), (10, True))
        p = mounted_action(self.image, 10, 100)
        for t in range(1, 13):
            action_tick(p)
            self.assertEqual(0x00851E in p.trace, t == 12)

    def test_ground_punch_active_markers_precede_the_pose_tick(self):
        p = mounted_action(self.image, 8, 0, 5)
        for t in range(1, 20):
            action_tick(p)
            installed = [v for a, v in p.writes if a == PILOT + 32]
            if t <= 12:
                self.assertEqual(installed, [0xA8 if t <= 3 else 0xAC if t <= 6 else 0xB0, 0x9E])
                self.assertLess(p.trace.index(0x039D74), p.trace.index(0x08C673))
            else:
                self.assertEqual(installed, [])
            self.assertEqual((p.word(PILOT + 32), p.byte(PILOT + 38)), (0xCD9E, 3))
            self.assertEqual(p.byte(PILOT + 2), 8 if t < 19 else 6)

    def test_air_punch_preserves_first_entry_flag_on_both_marker_paths(self):
        p = mounted_action(self.image, 10, 20, -24)
        for t in range(1, 21):
            action_tick(p, contact=4 if t <= 2 else 0)
            if t == 2:
                self.assertEqual((p.word(PILOT + 2), p.word(PILOT + 28)), (14, 0x553))
                self.assertNotIn(0x00D919, p.trace)
                self.assertIn(0x038BD1, p.trace)
        self.assertEqual((p.byte(PILOT + 15), p.word(PILOT + 20), p.word(PILOT + 28)), (128, 0xD282, 0xD3))
        for speed, contact, next_state in ((0xD3, 0, 0x0116), (0xFFC0, 0, 0x010C),
                                          (0xFFC0, 8, 0x0116), (0xD3, 12, 24)):
            q = deepcopy(p)
            q.put(PILOT + 28, speed, 2)
            action_tick(q, contact=contact)
            self.assertEqual(q.word(PILOT + 2), next_state)
            self.assertEqual(q.word(PILOT + 28), 0 if contact & 8 else speed)
            if contact:
                continue
            action_tick(q, contact=0)
            self.assertNotIn(0x08CB42, q.trace)
            self.assertNotIn(0x038BD1, q.trace)
            if speed == 0xD3:
                self.assertEqual((q.word(PILOT + 28), q.word(PILOT + 20)), (0x93, 0xD282))
            else:
                self.assertEqual((q.word(PILOT + 2), q.word(PILOT + 28)), (22, 0xFFC0))
        q = mounted_action(self.image, 12)
        q.put(PILOT + 16, 192)
        action_tick(q, contact=8)
        self.assertEqual(q.word(PILOT + 2), 22)

    def test_falling_cap_precedes_gravity_and_landing_has_three_effect_attempts(self):
        for speed in (0xFA81, 0xFA80, 0xFA00):
            p = mounted_action(self.image, 22)
            p.put(PILOT + 28, speed, 2)
            action_tick(p, contact=0)
            self.assertEqual(p.word(PILOT + 28), max(speed, 0xFA80) - 64)
            action_tick(p)
            self.assertEqual(p.word(PILOT + 2), 24)
        for free in (0, 1, 2, 3):
            p = mounted_action(self.image, 24)
            p.put(PILOT + 47, 8)
            for i in range(free, 40):
                p.put(0x1818 + 32 * i, 0x0100, 2)
            for t in range(1, 16):
                action_tick(p)
                if t == 1:
                    self.assertLess(p.trace.index(0x08DFB2), p.trace.index(0x00851E))
                    self.assertLess(p.trace.index(0x038BFF), p.trace.index(0x038C24))
                    self.assertEqual(p.trace.count(0x00DA97), 2 + int(free >= 2))
                    self.assertEqual(p.trace.count(0x08CB42), max(free - 1, 0))
                    self.assertEqual([p.word(0x1822 + 32 * i) for i in range(free)], [0x1310, 9, 9][:free])
                    self.assertEqual((p.byte(PILOT + 47), p.word(PILOT + 20)), (0, 0xD262))
                else:
                    self.assertNotIn(0x038C24, p.trace)
                self.assertEqual(p.byte(PILOT + 2), 24 if t < 15 else 10)

    def test_dash_shares_its_sixty_four_ticks_with_the_punch_then_brakes(self):
        for side in (-1, 1):
            p = mounted_action(self.image, 16)
            p.put(PILOT + 5, 500, 2)
            p.put(0x09DD, 500 + 120 * side, 2)
            p.put(PILOT + 51, 64 if side > 0 else 0)
            changes, trails = [], []
            for t in range(1, 86):
                prev = p.byte(PILOT + 2)
                action_tick(p, clock=t)
                if prev != p.byte(PILOT + 2):
                    changes.append((t, p.byte(PILOT + 2)))
                if 0x038C79 in p.trace:
                    trails.append(t)
                if t <= 64:
                    self.assertEqual(p.byte(PILOT + 52), 64 - t)
            self.assertEqual(changes, [(12, 18), (64, 26), (85, 10)])
            self.assertEqual(trails, [4, 8, 12])
            self.assertEqual(position(p)[0], 256 * (500 + side * 62 * 4))
            self.assertEqual(p.byte(PILOT + 38), 3)

    def test_dash_capacity_retry_and_clocks_before_expiry(self):
        p = mounted_action(self.image, 16, 500)
        p.put(PILOT + 49, 4)
        for i in range(40):
            p.put(0x1818 + 32 * i, 1)
        for t in range(1, 65):
            if t == 5:
                for i in range(4):
                    p.put(0x1818 + 32 * i, 0)
            action_tick(p, clock=t)
            self.assertEqual(0x00DA97 in p.trace, t in (4, 8, 12, 16, 20))
            self.assertEqual(p.byte(PILOT + 49), min(max((t - 4) // 4, 0), 4))
        self.assertEqual(p.byte(PILOT + 2), 26)
        for i in range(4):
            slot = 0x1818 + 32 * i
            self.assertEqual((p.word(slot + 10), p.word(slot + 5), p.word(slot + 8)),
                             (9, 128 + 16 * i, 128))
        q = mounted_action(self.image, 16, 500)
        q.put(PILOT + 3, 1)
        q.put(PILOT + 52, 1)
        action_tick(q, clock=4, contact=0)
        self.assertEqual((q.byte(PILOT + 2), q.byte(PILOT + 49)), (26, 1))
        self.assertLess(q.trace.index(0x038C79), q.trace.index(0x039B4B))

    def test_dash_wall_priority_differs_between_ordinary_and_punching_visits(self):
        for action in (16, 18):
            for contacts, count, state in ((0, 1, 26), (0, 2, 22), (1, 2, 22),
                                           (5, 2, 12 if action == 16 else 26), (4, 2, 18)):
                p = mounted_action(self.image, action, 79)
                p.put(PILOT + 3, 1)
                p.put(PILOT + 52, count)
                p.put(PILOT + 28, 0x123, 2)
                action_tick(p, contact=contacts, clock=4)
                self.assertEqual(p.byte(PILOT + 2), state)
                self.assertEqual(bool(p.byte(PILOT + 16) & 128), state == 12)
                self.assertEqual(p.word(PILOT + 28), 0 if state == 22 else 0x123)
                self.assertEqual(0x038C66 in p.trace, action == 16)


if __name__ == "__main__":
    unittest.main()
