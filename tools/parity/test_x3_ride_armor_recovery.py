"""X3 USA occupied and empty vehicle recovery on the stage 7 foreground.

Supply mapped words and the admitted pilot, then run the fixed-slot and player
passes through $00:D957. The contact and shot-count cases explicitly inject
those fields. No display, interrupts, controller mapper or earlier stage play.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x3_frog_motion import foreground, wet_frog
from test_x3_vehicle_controls import DASH, JUMP, LEFT, RIGHT, SHOT, UP, VEHICLE, boarded, position
from test_x3_vehicle_exit import PLAYER, pilot, pilot_position, pose, velocity, visit


def advance(p, keys):
    for held in keys:
        visit(p, held, p.word(0x0A0E))


def images(p):
    return pose(p, VEHICLE)[0], pose(p, PLAYER)[0]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3RideArmorRecoveryTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.actors = [pilot(boarded(cls.image, model)) for model in range(4)]

    def test_landing_accepts_steering_but_waits_for_the_next_idle_jump(self):
        for model, touchdown, fraction, stored in ((0, 54, 222, 1344), (1, 54, 222, 1344),
                                                    (2, 14, 128, 192), (3, 52, 34, 1325)):
            with self.subTest(model=model):
                p = deepcopy(self.actors[model])
                x, y = position(p)
                visit(p, JUMP)
                self.assertEqual(velocity(p, VEHICLE)[1], 0)
                visit(p, 0, JUMP)
                self.assertEqual(velocity(p, VEHICLE)[1], -1363)
                advance(p, [0] * (touchdown - 2))
                x += 12768 if model == 3 else 0
                self.assertEqual((p.word(0x0CCA), position(p), images(p)), (10, (x, y + fraction), (18, 18)))
                for age in range(1, 18):
                    held = JUMP if age in (1, 5, 13, 16) else 0
                    if age <= 4:
                        held |= RIGHT
                        x += 64 if model == 3 else 304
                    advance(p, [held])
                    action = 10 if age <= 14 else 2 if age == 15 else 34 if model == 3 else 8
                    image = 0 if age < 3 or age >= 14 else 17 if 6 <= age < 10 else 16
                    self.assertEqual((p.byte(0x0CCA), position(p), images(p), velocity(p, VEHICLE)[1]),
                                     (action, (x, y + fraction), (image, image), stored if age < 17 else -1363))

    def test_ground_and_air_direction_checks(self):
        for model, base in enumerate(self.actors):
            with self.subTest(model=model):
                p = deepcopy(base)
                x, y = position(p)
                stride = 64 if model == 3 else 304
                walk = 30 if model == 3 else 4
                for keys, action, dx in ((LEFT | JUMP, walk, 0), (LEFT, walk, -stride), (RIGHT, 2, -stride),
                                         (RIGHT, walk, -stride), (RIGHT | JUMP, 34 if model == 3 else 8, -stride)):
                    advance(p, [keys])
                    self.assertEqual((p.byte(0x0CCA), position(p)), (action, (x + dx, y)))
                if model == 3:
                    continue
                p = deepcopy(base)
                advance(p, [JUMP] * 10)
                for key, dx, dy, vx in ((RIGHT, 304, -2534, 304), (LEFT, 0, -3705, -304),
                                        (RIGHT, 0, -4812, 0), (RIGHT, 304, -5855, 304)):
                    advance(p, [JUMP | key])
                    self.assertEqual((position(p), velocity(p, VEHICLE)[0]), ((x + dx, y + dy), vx))

    def test_dash_marker_integrates_the_previous_stride_before_the_exit(self):
        for model in range(3):
            with self.subTest(model=model):
                p = deepcopy(self.actors[model])
                x, y = position(p)
                advance(p, [DASH] * 3 + [JUMP] + [0] * 8)
                self.assertEqual(position(p), (x + 10240, y))
                advance(p, [UP | JUMP])
                self.assertLess(p.trace.index(0x0399F0), p.trace.index(0x03A25C))
                self.assertNotIn(0x039A59, p.trace)
                self.assertEqual((p.word(0x0CCA), position(p), velocity(p, VEHICLE), images(p)),
                                 (22, (x + 11264, y), (1024, -1363), (18, 18)))
                advance(p, [JUMP | LEFT])
                self.assertEqual((p.word(0x0CCA), position(p), velocity(p, VEHICLE)), (24, (x + 11264, y), (0, 0)))
                self.assertEqual((pilot_position(p), velocity(p, PLAYER), pose(p, PLAYER)),
                                 ((x + 11264 + 19 - 885, y + 35 - 1299), (-885, -1299), (23, 3)))

    def test_platform_contact_is_authoritative_during_handoff(self):
        p = deepcopy(self.actors[0])
        advance(p, [JUMP] * 11 + [0, UP | JUMP])
        self.assertLess(velocity(p, VEHICLE)[1], 0)
        for side, other in ((0, 0), (1, 0), (2, 0), (0, 8), (4, 0), (0, 4), (2, 4)):
            with self.subTest(side=side, other=other):
                q = deepcopy(p)
                q.put(VEHICLE + 0x2B, side)
                q.put(VEHICLE + 0x2C, other)
                advance(q, [JUMP | RIGHT])
                supported = (side | other) & 4
                self.assertEqual((q.word(0x0CCA), pose(q, VEHICLE)),
                                 (0x0116, (0, 7)) if supported else (24, (18, 48)))
                self.assertEqual(velocity(q, PLAYER), (376, -1299))

    def test_shot_priority_on_takeoff_and_ranged_exit(self):
        for model, base in enumerate(self.actors):
            p = deepcopy(base)
            advance(p, [JUMP] + [0] * 8)
            for count in (0, 6) if model >= 2 else (0,):
                with self.subTest(model=model, count=count):
                    q = deepcopy(p)
                    q.put(VEHICLE + 0x4D, count)
                    advance(q, [UP | JUMP | SHOT])
                    self.assertNotIn(0x03A25C, q.trace)
                    self.assertEqual(q.word(0x0CCA), (12, 12, 0x408, 0x422)[model])
                    admitted = model >= 2 and count == 0
                    self.assertEqual((position(q), pose(q, VEHICLE)[0], q.byte(VEHICLE + 0x4D)),
                                     (position(p), 39 if admitted else 18, 2 if admitted else count))
            if model < 2:
                continue
            advance(p, [SHOT | JUMP, 0])
            origin = position(p)
            advance(p, [UP | JUMP])
            image = 39 if model == 2 else 40
            self.assertEqual((p.word(0x0CCA), pose(p, VEHICLE)[0], position(p)), (22, image, origin))
            advance(p, [JUMP])
            self.assertEqual((p.word(0x0CCA), pose(p, VEHICLE)[0], position(p)), (24, image, origin))
            advance(p, [JUMP])
            self.assertEqual((pose(p, VEHICLE)[0], velocity(p, VEHICLE)), (18, (0, 64)))

    def test_empty_slot_opens_reboards_and_can_jump_again(self):
        p = deepcopy(self.actors[0])
        x, y = position(p)
        advance(p, [JUMP] * 11 + [0] * 3 + [UP | JUMP] + [0] * 16)
        self.assertEqual((p.word(0x0CCA), position(p), velocity(p, VEHICLE)), (22, (x, y + 97), (0, 896)))
        for age in range(17, 44):
            advance(p, [0])
            fraction = (97 + min(25, age - 16) * 64) & 255
            action = 22 if age < 41 else 0 if age < 43 else 20
            self.assertEqual((p.byte(0x0CCA), position(p), velocity(p, VEHICLE)),
                             (action, (x, y + fraction), (0, 64)))
            self.assertEqual(pose(p, VEHICLE)[0], (0, 3, 2, 1)[(age - 16) // 8])
        self.assertEqual(pilot_position(p), (x + 19, y + 227))
        advance(p, [0] * 20 + [JUMP, 0])
        self.assertEqual((p.word(0x0CCA), position(p), velocity(p, VEHICLE)), (0x208, (x, y + 161), (0, -1363)))

    def test_air_shot_holds_the_terminal_image_and_frog_tests_ceiling_first(self):
        for model in (2, 3):
            p = deepcopy(self.actors[model])
            advance(p, [JUMP] * 9 + [SHOT | JUMP])
            for age in range(1, 21):
                advance(p, [JUMP])
                image = 39 if age < 2 or age >= 17 else 41 if 5 <= age < 15 else 40
                self.assertEqual(pose(p, VEHICLE)[0], image)
                if age >= 17:
                    self.assertEqual(pose(p, PLAYER)[0], 39)
            advance(p, [0, UP | JUMP, JUMP])
            self.assertEqual((p.word(0x0CCA), pose(p, VEHICLE)[0]), (24, 39))
            advance(p, [JUMP])
            self.assertEqual(pose(p, VEHICLE), (18, 48))

        p = deepcopy(self.actors[3])
        advance(p, [JUMP] + [0] * 31)
        self.assertEqual(velocity(p, VEHICLE), (304, 109))
        for floor, ceiling in ((4, 0), (0, 8), (4, 8)):
            q = deepcopy(p)
            q.put(VEHICLE + 0x2B, floor)
            q.put(VEHICLE + 0x2C, ceiling)
            advance(q, [0])
            self.assertEqual((q.byte(0x0CCA), velocity(q, VEHICLE)),
                             (34, (304, 64)) if ceiling else (10, (304, 109)))

    def test_platform_disappearing_before_opening(self):
        for wet, gravity in ((False, 64), (True, 32)):
            if wet:
                p = pilot(wet_frog(foreground(self.image, 4, 4), 384, 1759))
                advance(p, [DASH, 0, 0, 0, UP | JUMP] + [0] * 15)
            else:
                p = deepcopy(self.actors[0])
                advance(p, [JUMP] * 11 + [0] * 3 + [UP | JUMP] + [0] * 16)
            self.assertEqual(p.word(0x0CCA), 0x0016)
            p.put(0x0CD0, 1720 if wet else 1300, 2)
            p.put(0x0CF3, 0, 2)
            for model in range(4):
                with self.subTest(wet=wet, model=model):
                    # At this common empty state vary just the armor selector.
                    q = deepcopy(p)
                    q.put(VEHICLE + 0x4B, model)
                    origin = position(q)
                    advance(q, [0])
                    self.assertEqual((q.word(0x0CCA), pose(q, VEHICLE)[0], position(q)), (24, 18, origin))
                    self.assertEqual(velocity(q, VEHICLE), (0, -476))
                    advance(q, [0])
                    self.assertEqual((position(q)[1], velocity(q, VEHICLE)), (origin[1] + gravity, (0, gravity)))

    def test_platform_disappearing_during_opening(self):
        for wet, gravity in ((False, 64), (True, 32)):
            with self.subTest(wet=wet):
                if wet:
                    p = pilot(wet_frog(foreground(self.image, 4, 4), 384, 1759))
                    advance(p, [DASH, 0, 0, 0, UP | JUMP] + [0] * 16)
                else:
                    p = deepcopy(self.actors[0])
                    advance(p, [JUMP] * 11 + [0] * 3 + [UP | JUMP] + [0] * 17)
                self.assertEqual((p.word(0x0CCA), velocity(p, VEHICLE)), (0x0116, (0, gravity)))
                # Move the slot clear of the floor and remove its supplied contacts.
                p.put(0x0CD0, 1720 if wet else 1400, 2)
                p.put(0x0CF3, 0, 2)
                for age in range(2, 6):
                    y = position(p)[1]
                    advance(p, [0])
                    self.assertEqual((p.word(0x0CCA), velocity(p, VEHICLE), position(p)[1] - y),
                                     (0x0116, (0, age * gravity), age * gravity))


if __name__ == "__main__":
    unittest.main()
