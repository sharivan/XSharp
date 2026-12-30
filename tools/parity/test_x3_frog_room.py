"""B141. X3 stage 04 lower channel and conditional mounted Hotareeca controls.

The aperture, object selector and chamber are separate CPU starts. No attempt
here teleports a vehicle across a wall during a running approach.
"""
from copy import deepcopy
import os
import unittest

import annotated_routines as asm
import native_object_programs as objects
from test_x3_bank01_pickups import foreground
from test_x3_current_motors import armed, run_pair
from test_x3_frog_motion import wet_frog
from test_x3_stage01_checkpoint import clear_outputs
from test_x3_vehicle_controls import RIGHT, VEHICLE
from test_x3_water_math import markers, place


BODY = 0x0D18
GATE = 0x1D18


def material(p, x, y):
    scene = p.byte(0x7EE800 + 32 * (y // 256) + x // 256)
    tile = p.word(0x7E2800 + 512 * scene + 32 * ((y & 255) // 16) + 2 * ((x & 255) // 16))
    return p.byte((p.word(0x09C2) | p.byte(0x09C4) << 16) + tile)


def collide(p, x, y, dx, dy, velocity=0):
    """One ordinary terrain visit with supplied integer displacement and native VY."""
    p.d = VEHICLE
    for a, v in ((0x0CCD, x), (0x0CD0, y), (0x0CEA, x - dx), (0x0CEC, y - dy), (0x0CE4, velocity)):
        p.put(a, v, 2)
    p.put(0x0CF7, 0)
    p.run(0x04C0F7, limit=3500)
    return p.word(0x0CCD), p.word(0x0CD0), p.byte(0x0CF3)


def room(base, mounted):
    """Supply the camera, set 08, a live pilot and the standard controller table."""
    x, y = 4400, 1439 if mounted else 1455
    p = wet_frog(base, x, y) if mounted else deepcopy(base)
    p.d = 0x09D8
    for a, v in ((0x09D8, 0x0201), (0x09DD, x), (0x09E0, y), (0x09FA, x), (0x09FC, y),
                 (0x09F8, 0xB404), (0x0A37, 0xFA80), (0x7EFFC0, 0x8040), (0x1E5D, 4352),
                 (0x1E60, 1280), (0x1E66, 4352), (0x1E68, 4352), (0x1E6C, 1280)):
        p.put(a, v, 2)
    for a, v in ((0x09F6, 64), (0x1F24, 0), (0x0A03, 4), (0xD2, 4), (0x7EFFC2, 0x20),
                 (0x09FF, 16), (0x1FB2, 1), (0x1F18, 8), (0x1F53, 1)):
        p.put(a, v)
    p.run(0x04A63C)
    p.a = 80
    p.run(0x04B8F4)
    return p


def visit(p, t, buttons):
    clear_outputs(p)
    p.d = 0
    p.put(0x09CB, t)
    p.put(0x09CC, t - 1)
    p.put(0xA8, buttons, 2)
    p.run(0x00E49E)
    p.run(0x00D96E, stop=(0x00D9D8,), limit=32000)
    if (p.pc, p.db, p.m, p.ix) != (0x00D9D8, 6, 8, 8):
        raise ValueError("Unexpected enemy pass exit")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA image")
class FrogRoom(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.base = foreground(cls.image, 4, 4)
        cls.events = markers(cls.image, 4)

    def test_both_motor_patches_leave_the_lower_aperture_intact(self):
        after = armed(self.base, 3888)
        run_pair(after, 3888)
        for p, motor in ((self.base, 0x3E), (after, 0)):
            self.assertEqual([material(p, 4032, y) for y in (1120, 1184)], [motor, motor])
            for x in range(4064, 4128, 16):
                self.assertEqual([material(p, x, y) for y in range(1360, 1440, 16)],
                                 [0x3B, 0x0D, 0x0D, 0x0D, 0x3B])

    def test_only_two_side_heights_pass_and_neither_survives_the_vertical_check(self):
        p = wet_frog(self.base, 4000, 1439)
        self.assertEqual(p.word(0x0CE8), 0xB503)
        self.assertEqual([p.byte(0x06B508 + i) for i in range(5)], [0, 255, 15, 33, 10])
        for y in range(1328, 1456):
            x, final, flags = collide(p, 4049, y, 1, 1)
            if y in (1400, 1401):
                self.assertEqual((x, final, flags), (4049, 1391, 4))
                self.assertEqual(p.trace.count(0x04C24E), 3)
            else:
                self.assertEqual((x, flags & 1), (4048, 1), y)
        for y in (1400, 1401):
            for dy, velocity in ((-1, 0), (0, 256), (0, -256), (0, 0), (1, 0)):
                ceiling = dy < 0 or velocity > 0
                self.assertEqual(collide(p, 4049, y, 1, dy, velocity),
                                 (4049, 1410, 8) if ceiling else (4049, 1391, 4))
        for last_y, accepted in ((1391, [9, 10]), (1410, [-10, -9])):
            for dx in (1, 2):
                x = 4049 + dx
                retained = [dy for dy in range(-10, 11) if collide(p, x, last_y + dy, dx, dy)[0] == x]
                self.assertEqual(retained, accepted)

    def test_selector_needs_an_observed_change_of_side(self):
        event = self.events[91]
        self.assertEqual((event.x, event.y, event.kind, event.selector, event.parameter),
                         (4128, 1400, 2, 0x15, 0x48))
        for mounted in (0, 1):
            for start in (4126, 4128):
                p = deepcopy(self.base)
                place(p, GATE, event)
                for a, v in ((0x1E5D, 3968), (0x1E60, 1280), (0x1E7A, 3968), (0x1E7C, 1280),
                             (0x09E0, 1400), (0x09FC, 1400), (0x09DA, 0x012C if mounted else 2)):
                    p.put(a, v, 2)
                for a, v in ((0x1F18, 9), (VEHICLE, mounted), (0x0CD3, mounted << 6), (0x09FF, 16)):
                    p.put(a, v)
                for x in range(start, 4130):
                    p.put(0x09DD, x, 2)
                    p.put(0x09FA, x - 1, 2)
                    p.d = 0
                    p.run(0x00DB5D, limit=3000)
                    fired = start == 4126 and x == 4128
                    self.assertEqual(0x39BFD7 in p.trace, fired)
                    self.assertEqual(0x39C033 in p.trace, fired)
                    self.assertEqual(p.word(GATE + 2), 2 if x < 4128 else 0)
                    self.assertEqual((p.byte(0x1F18), p.byte(0x40)),
                                     (8, 1) if start == 4126 and x >= 4128 else (9, 0))

    def test_fixed_slot_moves_a_boarded_pilot_during_the_accepted_wait(self):
        event = self.events[96]
        self.assertEqual((event.x, event.y, event.kind, event.selector), (4480, 1408, 3, 0x42))
        # Supply the eight worker waits from the on-foot control. The CPU
        # scatter service determines the rest of the delay independently.
        catalogue = objects.catalogue("X3", self.image)
        loaded, waits = objects.probe_set("X3", self.image, catalogue, 4, 12, wait=8)
        self.assertEqual([budget for budget, _ in waits], [0] * 8 + [32, 32, 10])
        self.assertEqual(loaded.byte(0x40), 0)
        setup = len(waits) + 1
        release = setup + 72
        for mounted, press, first_move, end_x in (
            (True, 13, 17, 4478), (True, 0, 4, 4481), (True, None, None, 4400),
            (False, 13, 87, 4400), (False, 0, 87, 4400),
        ):
            with self.subTest(mounted=mounted, press=press):
                p = room(self.base, mounted)
                self.assertEqual(p.byte(0x0A7B), 0xAC if mounted else 0)
                visit(p, 255, 0)
                self.assertEqual(p.word(0x09DA), 0x012C if mounted else 0x0200)
                place(p, BODY, event)
                positions = []
                for t in range(release + 4):
                    if t == setup:
                        p.put(0x40, loaded.byte(0x40))
                    held = RIGHT if press is not None and t >= press else 0
                    visit(p, t, held)
                    positions.append((p.word(0x09DD), p.word(0x09E0)))
                    if mounted and t <= release:
                        self.assertTrue(p.byte(0x0CD3) & 0x40)
                        self.assertEqual((p.word(0x0CFE), p.word(0x0D02)), (held, RIGHT if t == press else 0))
                        self.assertEqual(positions[-1], (p.word(0x0CCD), p.word(0x0CD0)))
                        order = [0x0393EF, 0x0393F4, 0x03A3A2, 0x03A3A7, 0x048213]
                        self.assertEqual([pc for pc in p.trace if pc in order], order)
                    if t == 0:
                        self.assertLess(p.trace.index(0x048213), p.trace.index(0x3DF8B2))
                        self.assertEqual((p.byte(0x1F18), p.byte(0x1F5F) & 1, p.byte(0x0A7B)), (12, 1, 0x9E))
                    elif t <= release:
                        actor = 0x3DF8D6 if t <= setup else 0x3DF926
                        self.assertLess(p.trace.index(0x04936E), p.trace.index(actor))
                        self.assertEqual(p.word(0x09DA), 0x041E)
                        self.assertEqual(p.byte(0x0A7B), 0x80 if t == release else 0)
                    elif t == release + 1:
                        self.assertEqual((p.word(0x09DA), p.byte(0x0A7B)), (0x0200, 0))
                    self.assertEqual(p.byte(0x0A46), 0x80 if t < release else 0)
                    if t < setup:
                        self.assertEqual((p.byte(0x40), p.byte(BODY + 2)), (1, 2))
                    elif t <= release:
                        self.assertEqual(p.byte(BODY + 2), 6 if t == release else 4)
                        self.assertEqual((p.word(BODY + 5), p.word(BODY + 8)), (4480, 1536 - 2 * (t - setup)))
                self.assertEqual(next((i for i, (x, _) in enumerate(positions) if x != 4400), None), first_move)
                self.assertEqual(positions[release], (end_x, 1439 if mounted else 1455))
                if mounted and press == 13:
                    self.assertEqual(positions[32], (4410, 1422))


if __name__ == "__main__":
    unittest.main()
