"""X2 USA Rabbit dispatch, terrain and simultaneous receiver checks."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x2_bank03_rabbit import ARMOR as V, boarding_samples, hit, mounted, step
from test_x2_rabbit_impact import FIRST, FIST


def visit(p, t, held, pressed):
    """Run the ordinary vehicle and active player in one pass, stopping before the weapons."""
    p.put(0x09CC, t & 255)
    for address in (0xE9, 0xEA, 0xA4, 0x09D3, 0x1F1E):
        p.put(address, 0)
    p.put(0x0A0E, held, 2)
    p.put(0x0A12, pressed, 2)
    p.run(0x00CE92, stop={0x00CEA8}, limit=20000)


def position(p, actor):
    return tuple(p.word(actor + n) * 256 + p.byte(actor + n - 1) for n in (5, 8))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class RabbitDispatchTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.stage_six = mounted(cls.image)
        cls.stage_eight = next(p for t, p in boarding_samples(cls.image, 8, 24, -1) if t == 64)

    def test_chord_queues_then_player_consumes_launch_on_same_vehicle_exit_visit(self):
        for dash, held, vx, vy in (
            (False, 0x8000, 0, -0x513), (False, 0x8100, 0x178, -0x513),
            (False, 0x0200, -0x178, 0x40), (False, 0, 0, 0x40),
            (True, 0x8200, -0x375, -0x513), (True, 0x0100, 0x375, 0x40)
        ):
            p = deepcopy(self.stage_six)
            p.put(0x09DC, 128)
            p.put(0x09DF, 64)
            if dash:
                visit(p, 65, 128, 128)
            visit(p, 66, 0x8800, 0x8800)
            self.assertEqual((p.word(V + 2), p.word(0x09DA)), (0x16, 0x12C))
            x, y = position(p, 0x09D8)
            self.assertEqual((x & 255, y & 255), (128, 64))
            visit(p, 67, held, held & 0x300)
            self.assertLess(p.trace.index(0x0387B4), p.trace.index(0x089428))
            self.assertEqual((p.byte(0x0A7B), p.word(0x09DA)), (0, 0x206 if vy < 0 else 0x208))
            self.assertEqual(position(p, 0x09D8), (x + vx, y + vy))
            self.assertEqual((p.word(0x09F2), p.word(0x09F4)), (vx & 65535, -vy & 65535))
            self.assertEqual(p.word(0x0A34), 0x375 if dash else 0x178)

    def test_both_right_foot_probes_and_stage_eight_ledge(self):
        for action, shape, minimum in ((0, 0xB2BA, 815), (2, 0xB2B0, 817)):
            for x in (minimum - 1, minimum):
                p = deepcopy(self.stage_eight)
                for offset, value in ((5, x), (32, shape), (2, action)):
                    p.put(V + offset, value, 2)
                p.put(V + 16, 64 if action else 0)
                step(p, 65)
                self.assertEqual(bool(p.byte(V + 43) & 4), x == minimum)

        p = deepcopy(self.stage_eight)
        for t in range(26):
            step(p, t + 65, 0x200, 0x200 if t == 0 else 0)
            moves = t - (t >= 12) - (t >= 24)
            fall = min(11, max(0, t - 12))
            y = 1684 * 256 + 128 + 32 * fall * (fall + 1) if t < 23 else 1700 * 256
            self.assertEqual(position(p, V), (832 * 256 - moves * 0x178, y))
            self.assertEqual(p.word(V + 28), -max(1, fall) * 64 & 65535)
            self.assertEqual(bool(p.byte(V + 43) & 4), t < 11 or t >= 23)
            self.assertEqual(p.byte(V + 2), 4 if t < 12 else 24 if t < 24 else 10)

    def test_integer_floor_and_retained_fractions_through_every_ramp_join(self):
        # Use a private material table in scratch WRAM. The shape, movement,
        # collision dispatch and three probes still come from the loaded game.
        left = 1120
        for tiles in ((1, 2), (4, 3), (5, 6, 7, 8), (12, 11, 10, 9)):
            ascending = tiles[0] in (1, 5)
            right = left + len(tiles) * 16
            terrain = deepcopy(self.stage_six)
            terrain.put(0x9C2, 0x7FE000, 3)
            for material in range(64):
                terrain.put(0x7FE000 + material, material)
            terrain.put(0x7EE800 + 3 * 32 + 4, 0)
            for row in range(16):
                for column in range(16):
                    x = 1024 + 16 * column
                    value = 0x3B if row >= 8 else 0
                    if row == 7:
                        if left <= x < right:
                            value = tiles[(x - left) // 16]
                        elif (x >= right) == ascending:
                            value = 0x3B
                    if row == 8 and left <= x < right and (x < (left + right) // 2) == ascending:
                        value = 0x39 if ascending else 0x3A
                    terrain.put(0x7E2800 + 32 * row + 2 * column, value, 2)

            for direction in (1, -1):
                for dash in (False, True):
                    with self.subTest(tiles=tiles, direction=direction, dash=dash):
                        p = deepcopy(terrain)
                        start = (left - 16 if direction > 0 else right + 15) * 256 + 24
                        p.put(V + 4, start, 3)
                        p.put(V + 7, (868 if (direction > 0) == ascending else 852) * 256 + 128, 3)
                        speed = direction * (0x400 if dash else 0x178)
                        previous = 0
                        count = len(tiles) * 8 + 7 if dash else len(tiles) * 13 + 20
                        for tick in range(count):
                            keys = 0x100 if direction > 0 else 0x200
                            if dash and tick:
                                keys |= 0x80
                            step(p, tick + 65, keys, keys & ~previous)
                            previous = keys
                            x = start + speed * tick
                            rise = max(0, min(x // 256 + 1 - left, right - left)) // len(tiles)
                            y = 868 - rise if ascending else 852 + rise
                            self.assertEqual(position(p, V), (x, y * 256 + 128), tick)
                            self.assertEqual(p.byte(V + 43), 4, tick)

    def test_horizontal_and_ceiling_flags_last_only_through_resolution(self):
        p = deepcopy(self.stage_eight)
        for t in range(17):
            held = 0x100 if t < 13 else 128 if t >= 15 else 0
            step(p, 65 + t, held, held if t in (0, 15) else 0)
            if t >= 11:
                self.assertEqual(position(p, V), (848 * 256 + (40 if t == 11 else 160), 1684 * 256 + 128))
                self.assertEqual(p.byte(V + 43), 5 if t in (12, 15) else 4)
            if t >= 15:
                self.assertEqual((p.byte(V + 2), p.byte(V + 44)), (14 if t == 15 else 16, 63))

        p = deepcopy(self.stage_six)
        for t in range(93):
            step(p, 65 + t, 0x8000, 0x8000 if t == 0 else 0)
            if 53 <= t <= 63:
                self.assertEqual(position(p, V), (1057 * 256, 791 * 256 + ((158 + 64 * (t - 53)) & 255)))
                self.assertEqual(bool(p.byte(V + 43) & 8), t != 53 and t % 4 != 3)
                self.assertEqual(p.byte(V + 74), 63 - t)
        self.assertEqual((p.byte(V + 2), p.word(V + 8), p.byte(V + 7), p.word(V + 28)), (10, 868, 222, 0xFA40))

    def test_airborne_adjacency_precedes_first_floor_correction(self):
        p = next(p for t, p in boarding_samples(self.image) if t == 0)
        p.put(V + 8, 863, 2)
        for t in range(1, 11):
            step(p, t)
            if t >= 8:
                self.assertEqual((p.word(V + 8), p.byte(V + 7), p.word(V + 28),
                                  p.byte(V + 43) & 4, p.byte(V + 2)), {
                    8: (868, 64, 0xFE80, 0, 24),
                    9: (868, 0, 0xFE40, 4, 24),
                    10: (868, 0, 0xFE40, 4, 22),
                }[t])

    def test_held_fire_counts_while_the_vehicle_is_still_empty(self):
        p = next(p for t, p in boarding_samples(self.image) if t == 0)
        for t in range(1, 65):
            step(p, t, 0x4000, 0x4000 if t == 1 else 0)
            self.assertEqual(p.byte(V + 72), max(0, 61 - t))
            self.assertEqual(p.byte(V + 73), 2 if t < 61 else 4)
            self.assertEqual(bool(p.byte(V + 16) & 64), t >= 32)
            self.assertEqual(p.byte(V + 2) == 26, t >= 63)
            self.assertEqual(p.byte(FIST + 10), 25 if t == 64 else 0)

    def test_forced_exit_mirrors_the_last_step_before_steering(self):
        p = deepcopy(self.stage_six)
        hit(p, 32, 32, 1)
        for t in range(1, 494):
            step(p, 65 + t, 0x100 if t >= 492 else 0, 0x100 if t == 492 else 0)
        before = position(p, V)
        visit(p, 559, 0x100, 0)
        self.assertLess(p.trace.index(0x03888E), p.trace.index(0x0387B4))
        self.assertLess(p.trace.index(0x0387B4), p.trace.index(0x089428))
        self.assertEqual(position(p, V), (before[0] + 0x178, before[1]))
        self.assertEqual(position(p, 0x09D8), (p.word(V + 5) * 256 + 0x178, p.word(V + 8) * 256 + 64))
        self.assertEqual(p.word(0x09DA), 0x208)

    def test_dash_fist_copies_no_coordinates_on_release(self):
        p = deepcopy(self.stage_six)
        p.put(FIST + 4, 0x86)
        p.put(FIST + 7, 0x53)
        for t in range(15):
            pressed = 128 if t == 0 else 0x4000 if t == 2 else 0
            step(p, t + 65, 128 | pressed, pressed)
            p.run(0x00D0A0, limit=4000)
            self.assertEqual(bool(p.word(FIST)), 3 <= t <= 13)
            if 3 <= t <= 13:
                self.assertEqual((p.word(FIST + 5), p.word(FIST + 8)), (1057 + 4 * t, 868))
        self.assertEqual((p.word(V + 5), p.word(FIST + 5), p.word(FIST + 8)), (1113, 1109, 868))
        self.assertEqual((p.byte(FIST + 4), p.byte(FIST + 7), p.word(FIST + 14)), (0x86, 0x53, 0))

    def test_turning_during_charge_rewrites_live_fist_facing(self):
        p = deepcopy(self.stage_six)
        for t in range(69):
            left = t in (63, 64, 67)
            held = 0x4000 | (0x200 if left else 0x100 if t >= 65 else 0)
            step(p, t + 65, held, 0x4000 if t == 0 else 0)
            p.run(0x00D0A0, limit=4000)
            if t >= 61:
                self.assertEqual((p.byte(FIST + 14), p.byte(FIST + 17) & 64, p.word(FIST + 32)),
                                 (1, 0 if left else 64, 0xBA49))

    def test_surviving_rideroid_runs_body_contact_after_the_punch(self):
        for hp, dx, expected in ((48, 20, 28), (48, 30, 28), (48, 31, 32), (16, 20, 32), (16, 30, 32)):
            p = deepcopy(self.stage_six)
            p.put(FIST, 1)
            p.put(FIST + 10, 25)
            p.put(V + 17, 64)
            p.put(V + 15, 64)
            p.d = FIST
            p.p |= M | X
            p.run(0x01A8DE)
            # Seed a mounted receiver at its post-action position. Rejoin
            # the actual eligibility, weapon, reaction and body-contact tail.
            for offset, value in ((0, 0x0201), (5, p.word(V + 5) + dx), (8, p.word(V + 8)),
                                  (10, 0x802F), (14, 0x81), (16, 0x40), (32, 0xCD9E),
                                  (38, 4 | hp << 8), (40, 3)):
                p.put(FIRST + offset, value, 2)
            p.put(0x1F1E, 0)
            p.d = FIRST
            p.p |= M | X
            p.run(0x039850, limit=6000)
            self.assertEqual(p.byte(FIRST + 39) & 127, hp - 16)
            self.assertEqual(0x08D752 in p.trace, hp > 16)
            self.assertEqual((p.byte(V + 39) & 127, p.byte(V + 38)), (expected, 121 if expected == 28 else 0))


if __name__ == "__main__":
    unittest.main()
