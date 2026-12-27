"""Voluntary X3 Ride Armor exits through the fixed slot and player passes.

The supplied pilot resumes after the boarding fixture. Scene visits start
at $00:D957 with mapped controls, no display, interrupts or input mapper.
Report subpixels with down positive. Player and vehicle retain independent
fraction bytes. Compare against X3RideArmorDismountTests.cs.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x3_frog_motion import follow, foreground, wet_frog
from test_x3_player_requests import scene
from test_x3_vehicle_controls import (DASH, JUMP, LEFT, RIGHT, SHOT, UP, VEHICLE, boarded, position,
                                      stage_vehicle, vehicle_visit)


PLAYER = 0x09D8


def pilot(p):
    p.put(0x09D9, 2)
    p.put(0x1F24, 0)
    p.put(0x09F6, 64)
    p.put(0x0A37, 0xFA80, 2)
    p.put(0x09DC, 19)
    p.put(0x09DF, 35)
    return p


def visit(p, held, previous=0):
    p.put(0x0A0E, held, 2)
    p.put(0x0A12, held & ~previous, 2)
    scene(p, mapped=True)


def pilot_position(p):
    return (p.word(0x09DD) * 256 + p.byte(0x09DC), p.word(0x09E0) * 256 + p.byte(0x09DF))


def velocity(p, slot):
    return ((p.word(slot + 26) ^ 32768) - 32768, 32768 - (p.word(slot + 28) ^ 32768))


def pose(p, slot):
    return p.byte(slot + 23) & 127, p.byte(slot + 19)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3VehicleExitTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_boarding_clears_the_previous_blink_and_selects_the_equipped_helmet(self):
        base = stage_vehicle(self.image, 0)
        vehicle_visit(base)
        for mask in (0, 1, 14, 15):
            with self.subTest(equipment=mask):
                p = deepcopy(base)
                p.put(0x1FD1, mask)
                p.put(0x0A43, 60)
                p.put(0x09E6, 0)
                self.assertEqual(vehicle_visit(p), (20, 0))
                self.assertIn(0x03A170, p.trace)
                self.assertEqual((p.byte(0x0A43), p.byte(0x09E6), p.byte(0x09EE)), (0, 1, 0x6A + (mask & 1)))
                self.assertEqual([p.byte(a) for a in (0x0AF8, 0x0B18, 0x0B38)], [0x6C] * 3)

    def test_overlap_restarts_boarding_before_both_advances(self):
        p = stage_vehicle(self.image, 0)
        vehicle_visit(p)  # first empty visit
        pilot(p)
        visit(p, 0)
        self.assertIn(0x03A149, p.trace)
        self.assertEqual((p.word(0x0CCA), pose(p, VEHICLE), pose(p, PLAYER)), (20, (1, 8), (1, 7)))
        for age in range(1, 21):
            visit(p, 0)
            self.assertEqual(p.word(0x0CCA), 0x0114 if age < 20 else 2)
            expected = (1, 8 - age) if age < 8 else (2, 14 - age) if age < 14 else (
                (3, 18 - age) if age < 18 else (0, 1))
            self.assertEqual((pose(p, VEHICLE), pose(p, PLAYER)), (expected, expected))

    def check_supported(self, p):
        x, y = pilot_position(p)
        visit(p, UP | JUMP)
        self.assertEqual(p.word(0x0CCA), 22)
        for age in range(1, 26):
            visit(p, JUMP | RIGHT, UP | JUMP if age == 1 else JUMP | RIGHT)
            self.assertEqual(p.word(0x0CCA), 0x0116 if age < 25 else 0)
            self.assertEqual(pose(p, VEHICLE)[0], (0, 3, 2, 1)[age // 8])
            self.assertEqual(velocity(p, VEHICLE), (0, 0))
            if age <= 8:
                vy = -1363 + 64 * age
                x, y = x + 376, y + vy
                self.assertEqual((pilot_position(p), velocity(p, PLAYER), pose(p, PLAYER)),
                                 ((x, y), (376, vy), (23 + age // 4, 4 - age % 4)))

    def test_terminal_warning_finishes_the_move_then_launches_the_pilot(self):
        base = pilot(boarded(self.image, 0))
        for dash, held in ((False, 0), (False, JUMP | RIGHT), (True, JUMP | RIGHT)):
            with self.subTest(dash=dash, held=held):
                p = deepcopy(base)
                previous = 0
                for keys in ([DASH] * 3 if dash else []) + [JUMP] * 12:
                    visit(p, keys, previous)
                    previous = keys
                x, y = position(p)
                self.assertEqual(velocity(p, VEHICLE), (0, -1171))
                # Supply only the terminal warning counters and damage bit.
                p.put(VEHICLE + 11, p.byte(VEHICLE + 11) | 128)
                p.put(VEHICLE + 0x32, 1)
                p.put(VEHICLE + 0x47, 1)
                visit(p, held, previous)
                order = [0x03A4D0, 0x03A1E3, 0x03A63D, 0x04845C]
                self.assertEqual([pc for pc in p.trace if pc in order], order)
                self.assertEqual(p.byte(VEHICLE + 0x3E), 4)
                self.assertTrue(all(p.byte(0x1818 + 32 * i) for i in range(7)))
                x += (1024 if dash else 304) if held else 0
                y -= 1107
                self.assertEqual(position(p), (x, y))
                vx, vy = ((885 if dash else 376), -1299) if held else (0, 64)
                self.assertEqual((pilot_position(p), velocity(p, PLAYER), pose(p, PLAYER)),
                                 ((x // 256 * 256 + 19 + vx, y // 256 * 256 + 35 + vy),
                                  (vx, vy), (23 if held else 25, 3)))

    def test_frog_exit_over_a_water_tile(self):
        # Relocate the admitted slot to a water tile. The level reference
        # alone at x=384 only submerges the vehicle, not the player's tile.
        p = pilot(wet_frog(foreground(self.image, 4, 4), 384, 1759))
        follow(p, 3750, 1056)
        for slot in (PLAYER, VEHICLE):
            p.put(slot + 5, 3750, 2)
            p.put(slot + 8, 1056, 2)
        p.put(PLAYER + 0x1E, 33)
        previous = 0
        for held in (DASH, 0, 0, 0, UP | JUMP):
            visit(p, held, previous)
            previous = held
        self.assertEqual(velocity(p, VEHICLE), (376, -736))
        for keys in (0, JUMP | RIGHT):
            q = deepcopy(p)
            for age in range(1, 4):
                visit(q, keys, UP | JUMP if age == 1 else keys)
                self.assertEqual((pose(q, VEHICLE)[0], velocity(q, VEHICLE)),
                                 (33 if age == 1 else 18, (0, 32 * (age - 1))))
                self.assertEqual(q.byte(PLAYER + 0x1E), 33)
                self.assertEqual((velocity(q, PLAYER), pose(q, PLAYER)),
                                 ((885 if keys else 0, (-1299 if keys else 64) + 33 * (age - 1)),
                                  (23 if keys else 25, 4 - age)))

    def test_held_pulse_tap_and_speed_classes(self):
        for model in range(4):
            base = pilot(boarded(self.image, model))
            with self.subTest(model=model, motion="supported"):
                self.check_supported(deepcopy(base))
            with self.subTest(model=model, motion="leap"):
                if model == 3:
                    self.check_left_frog(deepcopy(base))
                p = deepcopy(base)
                for tick in range(1, 15):
                    if tick == 9:
                        marker = deepcopy(p)
                        visit(marker, 0, JUMP)
                        self.assertEqual(marker.byte(0x0CDF) & 127, 16)
                        visit(marker, UP | JUMP)
                        self.assertEqual((marker.word(0x0CCA), marker.byte(0x0CDF) & 127,
                                          position(marker)), (22, 18, position(p)))
                        visit(marker, JUMP, UP | JUMP)
                        self.assertEqual((marker.word(0x0CCA), marker.byte(0x0CDF) & 127,
                                          position(marker)), (24, 18, position(p)))
                        for age in range(1, 9):
                            if age > 1:
                                visit(marker, JUMP, JUMP)
                            self.assertEqual(pose(marker, PLAYER), (23 + age // 4, 4 - age % 4))
                    visit(p, JUMP if tick <= 11 else 0, JUMP if tick > 1 else 0)
                    if tick <= 9:
                        self.assertEqual((pose(p, VEHICLE)[0], pose(p, PLAYER)[0]),
                                         (0 if tick < 6 else 16, 0 if tick < 5 else 16 if tick < 9 else 18))
                x, y = position(p)
                self.assertEqual((x - 4224 * 256, y - 1439 * 256, velocity(p, VEHICLE)),
                                 (1520 if model == 3 else 0, -2342 if model == 2 else -5855,
                                  (304 if model == 3 else 0, 128 if model == 2 else -1043)))
                before = velocity(p, VEHICLE)
                visit(p, UP | JUMP | RIGHT)
                self.assertIn(0x03A25C, p.trace)
                self.assertEqual((p.word(0x0CCA), p.byte(0x0CD3) & 64, position(p), velocity(p, VEHICLE)),
                                 (22, 64, (x, y), before))
                px, py = pilot_position(p)
                self.assertEqual((px, py), (x // 256 * 256 + 19, y // 256 * 256 + 35))
                tap = deepcopy(p)
                visit(tap, 0, UP | JUMP | RIGHT)
                self.assertEqual((tap.word(0x0CCA), velocity(tap, VEHICLE), tap.word(0x09DA),
                                  pilot_position(tap), velocity(tap, PLAYER), pose(tap, PLAYER)),
                                 (24, (0, 0), 0x0208, (px, py + 64), (0, 64), (25, 3)))
                visit(p, JUMP | RIGHT, UP | JUMP | RIGHT)
                order = (0x039D03, 0x03A1E3, 0x039D4D, 0x048000, 0x04845C)
                self.assertEqual([pc for pc in p.trace if pc in order], list(order))
                self.assertNotIn(0x039D52, p.trace)
                self.assertEqual((p.word(0x0CCA), p.byte(0x0CD3) & 64, position(p), velocity(p, VEHICLE),
                                  pose(p, VEHICLE)), (24, 0, (x, y), (0, 0), (18, 48)))
                self.assertEqual((p.word(0x09DA), p.word(0x0A34), pilot_position(p), velocity(p, PLAYER),
                                  pose(p, PLAYER)), (0x0206, 376, (px + 376, py - 1299), (376, -1299), (23, 3)))
                visit(p, JUMP | LEFT, JUMP | RIGHT)
                self.assertIn(0x039E41, p.trace)
                self.assertEqual((p.word(0x0CCA), position(p), velocity(p, VEHICLE), pose(p, VEHICLE)),
                                 (0x0118, (x, y + 64), (0, 64), (18, 48)))
                self.assertEqual((pilot_position(p), velocity(p, PLAYER), pose(p, PLAYER)),
                                 ((px, py - 2534), (-376, -1235), (23, 2)))
                visit(p, 0, JUMP | LEFT)
                self.assertEqual((position(p), velocity(p, VEHICLE), pose(p, VEHICLE)),
                                 ((x, y + 192), (0, 128), (18, 48)))
                self.assertEqual((pilot_position(p), velocity(p, PLAYER), pose(p, PLAYER)),
                                 ((px, py - 2470), (0, 64), (25, 3)))
                if model == 0:
                    self.check_opening(p)

            with self.subTest(model=model, motion="hop" if model == 3 else "dash"):
                p = base
                controls = ([RIGHT] * 6 + [UP | JUMP] + [0] * 9 if model == 3 else
                            [DASH] * 3 + [JUMP] * 12 + [0])
                previous = 0
                for tick, held in enumerate(controls, 1):
                    visit(p, held, previous)
                    previous = held
                    if model == 3 and tick == 7:
                        self.assertEqual(p.word(0x0CCA), 0x0220)
                        self.assertNotIn(0x03A25C, p.trace)
                visit(p, UP | JUMP)
                self.assertEqual((p.word(0x0CCA), p.word(0x0CFC)), (22, 376 if model == 3 else 1024))
                held = JUMP | RIGHT if model == 3 else JUMP
                visit(p, held, UP | JUMP)
                self.assertEqual((p.word(0x0CCA), p.word(0x0A34), velocity(p, PLAYER)),
                                 (24, 885, (885 if model == 3 else 0, -1299)))
                visit(p, JUMP | LEFT, held)
                self.assertEqual(velocity(p, PLAYER), (-885, -1235))

    def check_left_frog(self, p):
        previous = 0
        for held in [LEFT, LEFT | JUMP] + [LEFT] * 10 + [UP | JUMP]:
            visit(p, held, previous)
            previous = held
        self.assertEqual((p.word(0x0CCA), p.word(0x0CFC)), (22, 65536 - 304))
        visit(p, LEFT | JUMP, previous)
        self.assertEqual((p.word(0x0A34), velocity(p, PLAYER)), (885, (-885, -1299)))

    def check_opening(self, p):
        for _ in range(24):
            visit(p, RIGHT, p.word(0x0A0E))
            self.assertEqual(p.byte(0x0CDF) & 127, 18)
            if p.word(0x0CCA) == 22:
                break
        self.assertEqual((p.word(0x0CCA), p.byte(0x0CF3) & 4), (22, 4))
        self.assertIn(0x039DD7, p.trace)
        for age in range(1, 26):
            visit(p, RIGHT, RIGHT)
            self.assertEqual(p.word(0x0CCA), 0x0116 if age < 25 else 0)
            self.assertEqual(p.byte(0x0CDF) & 127, (0, 3, 2, 1)[age // 8])

    def test_swimming_volley_tests_the_count_once_before_the_exit_chord(self):
        base = wet_frog(foreground(self.image, 4, 4), 384, 1759)
        vehicle_visit(base, DASH, DASH)
        for _ in range(3):
            vehicle_visit(base)
        self.assertEqual(base.word(0x0CCA), 0x0224)
        for count, jump, expected in ((0, JUMP, 2), (5, JUMP, 7), (6, JUMP, 6), (5, 0, 7)):
            with self.subTest(active=count, jump_edge=jump):
                p = deepcopy(base)
                # Supply only the prior count. Both weapon slots stay free.
                p.put(VEHICLE + 0x4D, count)
                held = UP | SHOT | JUMP
                state = vehicle_visit(p, held, SHOT | jump)
                self.assertEqual(state, (22, 0) if jump else (36, 2))
                self.assertEqual(p.byte(VEHICLE + 0x4D), expected)
                self.assertLess(p.trace.index(0x03A2F7), p.trace.index(0x03A25C))
                self.assertEqual(0x03A301 in p.trace, count < 6)
                if count < 6:
                    self.assertLess(p.trace.index(0x03A301), p.trace.index(0x03A25C))
                    self.assertEqual((p.word(0x10E2), p.word(0x1122)), (0x124, 0x24))
                self.assertNotIn(0x03A1E3, p.trace)
                if jump:
                    self.assertEqual(position(p), position(base))
                    vehicle_visit(p, held)
                    self.assertIn(0x03A1E3, p.trace)

    def test_wet_frog_keeps_the_stroke_for_the_exit_then_falls(self):
        base = pilot(wet_frog(foreground(self.image, 4, 4), 384, 1759))
        for idle, speed in ((False, 885), (True, 376)):
            with self.subTest(idle=idle):
                p = deepcopy(base)
                if idle:
                    visit(p, 0)
                self.check_swim(p, speed)

    def check_swim(self, p, speed):
        previous = 0
        for tick, keys in enumerate((DASH, 0, 0, 0, UP | JUMP, UP | JUMP, UP | JUMP, UP | JUMP), 1):
            visit(p, keys, previous)
            previous = keys
            if tick < 4:
                continue
            state = (p.word(0x0CCA), p.byte(0x0CDF) & 127, position(p)[1] - 1759 * 256, velocity(p, VEHICLE))
            self.assertEqual(state, {
                4: (0x0224, 33, -2304, (376, -736)),
                5: (22, 33, -2304, (376, -736)),
                6: (24, 33, -2304, (0, 0)),
                7: (0x0118, 18, -2272, (0, 32)),
                8: (0x0118, 18, -2208, (0, 64)),
            }[tick])
            if tick == 6:
                self.assertEqual(p.word(0x0A34), speed)


if __name__ == "__main__":
    unittest.main()
