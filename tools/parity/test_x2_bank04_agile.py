"""X2 USA roaming Agile attack probes."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import M, X, Probe
from test_x2_bank04_hunters import BODY, COMMANDS, SHOT, SMALL, active, fire, tick


PROJECTILE = 0x1318


def ready(initial, seed, *, dx=-160, dy=0, facing=0):
    p = deepcopy(initial)
    p.put(BODY + 52, facing)
    p.put(0x09DD, p.word(BODY + 5) + dx, 2)
    p.put(0x09E0, p.word(BODY + 8) + dy, 2)
    p.put(0x09D6, seed, 2)
    p.d = 0
    p.run(0x089428, limit=10000)  # Consume the player release, installing the standing descriptor.
    p.put(0x1E59, 4)  # Native $00:DE40 camera hold.
    return p


def visit(p, t):
    """Normal projectile, body and effect order with fixed player and drained output queues."""
    p.d = 0
    p.p |= M | X
    p.put(0x09CC, t & 255)
    for a in (0xE9, 0xEA, 0x09D3, 0xA4, 0x1F38):
        p.put(a, 0)
    p.run(0xCEAB, stop={0xCF3C}, hooks=COMMANDS, limit=30000)
    if [pc for pc in p.trace if pc in (0xD15A, 0xD1C1, 0xD008)] != [0xD15A, 0xD1C1, 0xD008]:
        raise ValueError("Unexpected scheduler gates")


def dash_collision(image, direction, dx, dy, *, weapon):
    """A front strike before movement and a normal hitbox five pixels further on.

    Use this small fixture for isolated equality tests. Positive dx/negative
    dx are in world coordinates. The room tests below run both complete scans.
    """
    p = Probe(image, db=6, d=BODY)
    p.put(BODY, 1)
    p.put(BODY + 1, 2)
    p.put(BODY + 2, 2)
    p.put(BODY + 3, 1)
    p.put(BODY + 10, 0x36)
    p.put(BODY + 14, 1)
    p.put(BODY + 19, 2)
    p.put(BODY + 5, 3968, 2)
    p.put(BODY + 8, 673, 2)
    p.put(BODY + 26, direction * 1280, 2)
    p.put(BODY + 32, 0xCF63, 2)
    p.put(BODY + 38, 3)
    p.put(BODY + 39, 1)
    p.put(BODY + 40, 7)
    p.put(BODY + 52, 64 if direction > 0 else 0)
    p.put(0x09CC, 2)
    p.put(0x09FF, 16)
    p.put(0x1E5D, 3840, 2)
    p.put(0x1E60, 512, 2)
    if weapon:
        fire(p, dx=dx)
        p.put(SHOT + 8, 673 + dy, 2)
        p.put(0x0A60, 1)
        p.d = BODY
    else:
        p.put(0x09DD, 3968 + dx, 2)
        p.put(0x09E0, 673 + dy, 2)
        p.put(0x09F8, 0xA153, 2)
    p.run(0x04B906, stop={0x04B934, 0x04B954}, hooks=COMMANDS, limit=5000)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank04Agile(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.initial = active(cls.image)

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_every_action_table_column_and_the_asymmetric_facing_boundaries(self):
        choices = ((6, 2, 6, 2, 6, 2, 4, 4), (4, 4, 4, 4, 4, 4, 6, 6),
                   (4, 4, 6, 6, 6, 6, 6, 6), (8,) * 8)
        self.assertEqual(read(self.image, 0x06CFE7, 32), bytes(sum(choices, ())))
        for facing in (0, 64):
            for dx in (-17, -16, -15, 15, 16, 17):
                for dy in (-32, -31):
                    if -16 < dx <= 16:
                        row = 2
                    elif (dx <= -16) == bool(facing):
                        row = 3
                    else:
                        row = int(dy <= -32)
                    for seed, action in enumerate(choices[row]):
                        p = self.probe(BODY)
                        p.put(BODY + 1, 2)
                        p.put(BODY + 3, 1)  # Skip the one-time pose selection in this isolated branch.
                        p.put(BODY + 5, 4000, 2)
                        p.put(BODY + 8, 673, 2)
                        p.put(BODY + 52, facing)
                        p.put(0x09FF, 144)
                        p.put(0x09DD, 4000 + dx, 2)
                        p.put(0x09E0, 673 + dy, 2)
                        p.put(0x09D6, seed, 2)
                        p.run(0x04B968)
                        self.assertEqual((p.trace.count(0x08CB42), p.word(0x09D6), p.x),
                                         (1, seed, row * 8 + seed))
                        self.assertEqual((p.word(BODY + 2), p.m, p.ix), (action, 8, 8))

    def test_turn_wait_and_zero_health_branch(self):
        for dx, expected in ((32, 64), (-32, 0), (0, 64)):
            p = ready(self.initial, 3, dx=dx, facing=0 if dx >= 0 else 64)
            if dx:
                visit(p, 0)
                self.assertEqual(p.word(BODY + 2), 8)
            else:
                p.put(BODY + 2, 8)
            visit(p, 1)
            self.assertEqual((p.word(BODY + 2), p.byte(BODY + 52)), (0, expected))
            self.assertNotIn(0x08CB42, p.trace)
        p = ready(self.initial, 0)
        for t in range(66):
            visit(p, t)
            if t == 0:
                self.assertEqual(p.word(BODY + 2), 6)
            elif t < 65:
                self.assertEqual((p.word(BODY + 2), p.byte(BODY + 51)), (0x0106, 65 - t))
            else:
                self.assertEqual((p.word(BODY + 2), p.byte(BODY + 51)), (0, 0))
                self.assertNotIn(0x08C673, p.trace)
        for hp in (0, 128):
            p = ready(self.initial, 1, dx=25)
            p.put(0x09FF, hp)
            for t in range(3):
                visit(p, t)
                self.assertNotIn(0x08CB42, p.trace)
                self.assertEqual((p.byte(BODY + 48), p.word(BODY + 2)), (1, 10 if t == 0 else 0x010A))
                if t:
                    self.assertEqual((0x04BCBA in p.trace, 0x08C673 in p.trace), (t == 1, t == 2))
                    self.assertEqual(p.byte(BODY + 52), 64)

    def test_dash_front_strike_precedes_motion_and_the_ordinary_receiver(self):
        p = ready(self.initial, 1)
        self.assertEqual((p.word(0x09DD), p.word(0x09E0), p.word(0x09F8)), (3888, 673, 0xA153))
        effects = []
        for t in range(40):
            visit(p, t)
            self.assertEqual(p.word(BODY + 2), 2 if t == 0 else 0 if t == 39 else 0x0102)
            self.assertEqual(p.word(BODY + 5), max(3866, 4048 - 5 * max(0, t - 1)))
            self.assertEqual((p.byte(BODY + 43), p.byte(0x09FF)), (6 if t == 38 else 4, 16 if t < 17 else 141))
            if t < 2:
                self.assertNotIn(0x04BD05, p.trace)
                continue
            self.assertEqual((p.word(BODY + 26), p.word(BODY + 32), p.byte(BODY + 40)), (0xFB00, 0xCF63, 7))
            self.assertEqual((p.trace.count(0x08D79A), p.trace.count(0x08D752)), (2, 2))
            path = (0x04B9C0, 0x04BD05, 0x04BD1C, 0x04BD20, 0x04BD29, 0x04BD2F,
                    0x04B9C6, 0x04B91B, 0x04B923, 0x04B950, 0x04B954)
            self.assertEqual(tuple(pc for pc in p.trace if pc in path), path)
            self.assertEqual(0x04B9BC in p.trace, t % 8 == 0)
            if 0x04BDDA in p.trace:
                effects.append(t)
                self.assertEqual(p.byte(BODY + 16), len(effects))
            self.assertEqual(0x04B9D1 in p.trace, t != 39)
            if t == 17:
                self.assertLess(p.trace.index(0x08D963), p.trace.index(0x04B9D1))
                self.assertEqual((p.byte(0x0A7B), p.byte(0x0A62)), (142, 1))
        self.assertEqual(effects, [4, 8, 12, 16, 20, 24])

    def test_right_dash_installs_speed_before_the_first_motion(self):
        p = ready(self.initial, 1, dx=32, facing=64)
        for t in range(3):
            visit(p, t)
            self.assertEqual(p.word(BODY + 5), 4048 if t < 2 else 4053)
            self.assertEqual(p.word(BODY + 26), 0 if not t else 1280)
            self.assertEqual(p.byte(BODY + 2), 2)

    def test_dash_player_and_buster_boundaries_on_both_descriptors(self):
        # Each interval is inclusive. X is a signed projection in the dash direction.
        for direction in (-1, 1):
            for weapon, front, x0, x1, y0, y1 in (
                (False, True, 43, 87, -35, 49), (False, False, -11, 21, -37, 45),
                (True, True, 45, 85, -26, 38), (True, False, -9, 19, -28, 34),
            ):
                for dx, dy, hit in ((x0 - 1, 0, False), (x0, 0, True), (x1, 0, True), (x1 + 1, 0, False),
                                    (x0, y0 - 1, False), (x0, y0, True), (x1, y1, True), (x1, y1 + 1, False)):
                    p = dash_collision(self.image, direction, direction * dx, dy, weapon=weapon)
                    self.assertEqual(p.word(BODY + 5), 3968 + direction * 5)
                    self.assertEqual((p.word(BODY + 32), p.byte(BODY + 40), p.byte(BODY + 54)), (0xCF63, 7, 7))
                    site = 0x08DA9B if weapon else 0x08D963
                    self.assertEqual(p.trace.count(site), int(hit), (direction, weapon, front, dx, dy))
                    if hit:
                        self.assertEqual(p.trace.index(site) < p.trace.index(0x04B9D1), front)
                    if weapon:
                        self.assertEqual((p.byte(SHOT + 1), p.byte(BODY + 39)),
                                         (2, 1) if not hit else (4, 1) if front else (6, 128))
                    else:
                        self.assertEqual(p.byte(0x09FF), 141 if hit else 16)

    def test_ground_check_uses_the_previous_sweep_then_advances_once_more(self):
        for seed, dy, subtype, local_y, marker in ((6, 0, 1, 106, 30), (0, -32, 0, 67, 35)):
            p = ready(self.initial, seed, dy=dy)
            h = PROJECTILE
            for t in range(93):
                visit(p, t)
                if t < 20:
                    self.assertEqual((p.word(BODY + 2), p.byte(h)), (4 if not t else 0x0204, 0))
                elif t == 20:
                    self.assertEqual((p.word(BODY + 2), p.byte(BODY + 51), p.word(BODY + 28)), (0x0404, 15, 2048))
                    self.assertLess(p.trace.index(0xD15A), p.trace.index(0x04BD32))
                    self.assertEqual((p.word(h + 10), p.byte(h + 1), p.word(h + 5), p.word(h + 8)),
                                     (24 | subtype << 8, 0, 4048, 673))
                elif t <= 34:
                    self.assertEqual((p.word(BODY + 8), p.byte(BODY + 51)), (673 - 8 * (t - 20), 35 - t))
                elif t == 35:
                    self.assertEqual((p.word(BODY + 2), p.word(BODY + 8), p.word(BODY + 28)), (0x0604, 559, 512))
                    self.assertIn(0x04BA23, p.trace)
                    self.assertNotIn(0x04BA37, p.trace)
                elif t in (42, 43):
                    self.assertEqual((p.word(BODY + 8), p.byte(BODY + 7), p.word(BODY + 28)),
                                     (552, 128, 64 if t == 42 else 0))
                elif t == 74:
                    self.assertEqual((p.word(BODY + 2), p.byte(BODY + 43), p.word(BODY + 8)), (0x0604, 4, 673))
                elif t == 75:
                    self.assertLess(p.trace.index(0x04BA30), p.trace.index(0x04BA37))
                    self.assertEqual((p.word(BODY + 2), p.word(BODY + 28)), (0x0804, 0xF800))
                elif t == 91:
                    self.assertEqual((p.word(BODY + 2), p.byte(BODY + 15)), (0x0804, 128))
                elif t == 92:
                    self.assertEqual(p.word(BODY + 2), 0)
                if t < 21:
                    continue
                self.assertEqual((p.word(h + 8) - 512, p.word(h + 26)), (local_y, 0xFC00))
                self.assertEqual(p.word(h + 5), 4006 - max(0, t - marker - 1) * 4)
                self.assertEqual(p.byte(h + 2), 0 if t <= marker else 2)
                if t == 21:
                    self.assertEqual((p.byte(h + 1), p.byte(h + 15), p.word(h + 32)), (2, subtype * 5, 0))
                    self.assertNotIn(0x04D603, p.trace)
                    continue
                frame = min(13, t - 21 + subtype * 5)
                self.assertEqual((p.byte(h + 15), p.word(h + 32)),
                                 (frame | (128 if t >= marker else 0), 0xE0CC + 4 * frame))
                self.assertLess(p.trace.index(0x04D603), p.trace.index(0x04D607))
                self.assertLess(p.trace.index(0x04D607), p.trace.index(0x04B906))
                self.assertEqual(0x04D611 in p.trace, bool(t & 1))
                self.assertEqual(p.byte(0x09FF), 16 if t < marker + 29 else 143)
                if t == marker + 29:
                    self.assertLess(p.trace.index(0x08D963), p.trace.index(0x04B906))
                    self.assertEqual(p.word(h + 5) - 3840, 54)

    def test_projectile_height_is_resampled_at_launch_and_failure_never_retries(self):
        p = ready(self.initial, 6)
        for t in range(20):
            visit(p, t)
        self.assertEqual((p.byte(BODY + 15), p.byte(BODY + 3)), (128, 2))
        for dy in (-33, -32, -31):
            q = deepcopy(p)
            q.put(0x09E0, q.word(BODY + 8) + dy, 2)
            q.put(BODY + 52, 64)
            visit(q, 20)
            self.assertEqual((q.byte(PROJECTILE + 11), q.byte(PROJECTILE + 17)), (int(dy > -32), 64))
            visit(q, 21)
            self.assertEqual((q.word(PROJECTILE + 5), q.word(PROJECTILE + 26)), (4090, 1024))
        # Occupancy supplied only for the body visit to avoid executing synthetic projectiles.
        for slot in range(PROJECTILE, 0x1518, 64):
            p.put(slot, 1)
        tick(p, 20)
        self.assertIn(0x04BD32, p.trace)
        self.assertNotIn(0x04BD38, p.trace)
        self.assertEqual((p.word(BODY + 2), p.byte(BODY + 51)), (0x0404, 15))
        p.put(PROJECTILE, 0)
        tick(p, 21)
        self.assertEqual((p.byte(PROJECTILE), p.byte(BODY + 51), p.word(BODY + 8)), (0, 14, 665))
        self.assertNotIn(0x04BD32, p.trace)

    def test_dash_effect_allocation_failure_does_not_spend_the_six_success_limit(self):
        p = ready(self.initial, 1)
        for t in range(4):
            visit(p, t)
        for slot in range(SMALL, 0x1D18, 32):
            p.put(slot, 0x0100, 2)
        tick(p, 4)
        self.assertIn(0x04BDD4, p.trace)
        self.assertEqual(p.byte(BODY + 16), 0)
        p.put(SMALL, 0, 2)
        for t in range(5, 9):
            old_x, old_y = p.word(BODY + 5), p.word(BODY + 8)
            tick(p, t)
            self.assertEqual(p.byte(BODY + 16), int(t == 8))
        self.assertEqual((p.word(SMALL + 10), p.word(SMALL + 5), p.word(SMALL + 8)), (49, old_x, old_y + 28))


if __name__ == "__main__":
    unittest.main()
