"""X3 USA air and dash strikes in the fixed Ride Armor slot.

The normal cases run the stage 7 fixture with supplied mapped input. They
stop before the enemy sweep. A separate synthetic overlap measures whether
a retained weapon can still reach the damage routine on the transition.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
from test_x3_vehicle_controls import DASH, JUMP, LEFT, RIGHT, SHOT, VEHICLE, boarded, position, vehicle_visit


def chimera_punches(image, *, samples=None):
    """Map (vector, visit) to (action, step, timer byte, active ID 19, X delta, Y delta).

    Visit one is the first idle dispatch. Dash holds Dash on 1..3 and pulses
    Shot on 3, 20, 37 and 54. Air holds Jump on 1..10, Left from 10 and
    pulses Shot on 10. Deltas are signed subpixels for the current visit.
    """
    base = boarded(image, 0)
    rows = {}
    for vector, end in (("dash", 92), ("air", 15)):
        p = deepcopy(base)
        prev = 0
        for t in range(1, end + 1):
            if vector == "dash":
                held = (DASH if t <= 3 else 0) | (SHOT if t in (3, 20, 37, 54) else 0)
            else:
                held = (JUMP if t <= 10 else 0) | (LEFT if t >= 10 else 0) | (SHOT if t == 10 else 0)
            x, y = position(p)
            state = vehicle_visit(p, held, held & ~prev)
            prev = held
            active = p.byte(0x10D8) == 1 and p.byte(0x10E2) == 0x19
            rows[vector, t] = (*state, p.byte(0x0D17), active, position(p)[0] - x, position(p)[1] - y)
            if samples is not None and (vector == "air" and t in (13, 14, 15) or
                                        vector == "dash" and t in (3, 4, 70, 71)):
                samples[vector, t] = deepcopy(p)
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3VehicleStrikeTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_repeated_dash_strike_retains_step_and_air_landing_retains_the_weapon(self):
        samples = {}
        rows = chimera_punches(self.image, samples=samples)
        for t in (1, 2):
            self.assertEqual(rows["dash", t], (14, 1, 64 - t, False, 1024, 0))
        for j, pulse in enumerate((3, 20, 37, 54)):
            for age in range(17):
                action = 18 if age < 16 else 14 if j < 3 else 16
                remaining = (62 - j * 16 - age) & 255
                self.assertEqual(rows["dash", pulse + age],
                                 (action, int(age != 0), remaining, 1 <= age <= 8, 0, 0))
        for t in range(71, 93):
            self.assertEqual(rows["dash", t], (2, int(t > 71), 254, False, 0, 0))
        self.assertNotIn(0x03A5D4, samples["dash", 3].trace)
        self.assertIn(0x03A5D4, samples["dash", 4].trace)
        self.assertEqual(samples["dash", 70].byte(0x0CD7), 128)
        self.assertIn(0x039C6D, samples["dash", 70].trace)
        self.assertIn(0x039C05, samples["dash", 71].trace)
        self.assertNotIn(0x039BE7, samples["dash", 71].trace)

        self.assertEqual([rows["air", t] for t in range(10, 16)], [
            (12, 0, 0, False, 0, 0), (12, 1, 0, True, -304, 64), (12, 1, 0, True, -304, 128),
            (12, 1, 0, True, -304, -64), (10, 0, 0, True, 0, 0), (10, 1, 0, False, -304, 0)])
        for t in (13, 14, 15):
            p = samples["air", t]
            self.assertEqual((p.byte(0x0CD7), p.word(0x10F8)), (80 if t < 15 else 0, 0xBB0E))
            self.assertEqual(0x02D933 in p.trace, t == 15)
            if t == 14:
                self.assertLess(p.trace.index(0x039AFC), p.trace.index(0x01C0AF))
                self.assertNotIn(0x039B46, p.trace)
            # Separate fresh receiver at the center of the right-facing
            # second fist box. HP=17, row 10h, supplied descriptor EAC7.
            p.d = 0x0D18
            for addr, val in ((0x0D18, 0x0201), (0x0D26, 1), (0x0D1D, p.word(0x0CCD) + 32),
                              (0x0D20, p.word(0x0CD0) + 2), (0x0D38, 0xEAC7), (0x0D3F, 0x1091)):
                p.put(addr, val, 2)
            p.run(0x04CB74, limit=1800)
            self.assertEqual((0x04CEDC in p.trace, p.byte(0x0D3F)), (True, 0x8C) if t < 15 else (False, 17))
            if t < 15:
                self.assertEqual((p.word(0x1F30), p.byte(0x1F2F), p.word(0x10D8), p.byte(0x1108)),
                                 (0x10D8, 0x19, 0x0801, 1))

    def test_air_strike_steers_independently_of_facing_and_carries_the_impulse(self):
        base = boarded(self.image, 0)
        for t in range(1, 10):
            vehicle_visit(base, JUMP, JUMP if t == 1 else 0)
        for direction, dx in ((0, 0), (RIGHT, 304), (LEFT, -304), (RIGHT | LEFT, -304)):
            p = deepcopy(base)
            self.assertEqual(vehicle_visit(p, JUMP | direction | SHOT, direction | SHOT), (12, 0))
            self.assertIn(0x03A2BC, p.trace)
            self.assertNotIn(0x03A5D4, p.trace)
            self.assertEqual((p.word(0x0CE4), p.byte(0x0CD7)), (1363, 129))
            for age in range(1, 20):
                x, y = position(p)
                state = vehicle_visit(p, JUMP | direction)
                terminal = age == 19
                self.assertEqual(state, (24, 0) if terminal else (12, 1))
                self.assertEqual(p.byte(0x0CFB), 64)
                self.assertEqual((position(p)[0] - x, position(p)[1] - y),
                                 (0, 0) if terminal else (dx, -1363 + age * 64))
                self.assertEqual((p.byte(0x1F1E), p.byte(0x10D8)), (26 if age == 1 else 0, int(age < 12)))
                if age < 12:
                    stage = 0 if age < 3 else 1 if age < 6 else 2
                    self.assertEqual((p.byte(0x0CD7), p.word(0x10F8)), (64 + 16 * stage, 0xBB0A + 4 * stage))
                    self.assertEqual((p.word(0x10DD), p.word(0x10E0)), (p.word(0x0CCD), p.word(0x0CD0)))
                    self.assertEqual((p.byte(0x10E2), p.byte(0x1108)), (25, 0))
            self.assertEqual((p.byte(0x0D14), p.byte(0x0CD7), p.word(0x0CE4)), (16, 128, 211))
            self.assertEqual(vehicle_visit(p, JUMP | direction), (24, 1))
            self.assertEqual((p.byte(0x0D14), p.word(0x0CE4)), (0, 147))
            if direction == LEFT:
                self.assertEqual(p.byte(0x0CFB), 0)

    def test_air_and_dash_reserve_only_on_first_dispatch_even_if_full(self):
        base = boarded(self.image, 0)
        for button, pulse, action, active_ticks in ((JUMP, 10, 12, 11), (DASH, 3, 18, 8)):
            start = deepcopy(base)
            for t in range(1, pulse + 1):
                edge = button if t == 1 else SHOT if t == pulse else 0
                vehicle_visit(start, button | edge, edge)
            self.assertEqual(start.word(0x0CCA), action)
            self.assertNotIn(0x02D8C4, start.trace)
            for full in (False, True):
                p = deepcopy(start)
                # A high state byte alone blocks allocation while keeping the
                # synthetic occupants out of the ordinary low-byte sweep.
                for slot in range(0x10D8, 0x1318 if full else 0x12D8, 64):
                    p.put(slot, 0x0100, 2)
                for visit in range(1, active_ticks + 2):
                    if visit == 2:
                        p.put(0x10D8, 0, 2)
                    self.assertEqual(vehicle_visit(p, button), (action, 1))
                    self.assertEqual(p.trace.count(0x02D8C9), 9 if visit == 1 else 0)
                    self.assertEqual(p.byte(0x1F1E), (2 if full else 26) if visit == 1 else 0)
                    self.assertEqual(bool(p.byte(0x0CD7) & 64), visit <= active_ticks)
                    self.assertEqual(p.byte(0x10D8), 0)
                    self.assertEqual(p.byte(0x12D8), int(not full and visit <= active_ticks))
                    if not full:
                        self.assertEqual(p.byte(0x12E2), 25)
                        if visit == 1:
                            self.assertLess(p.trace.index(0x02D8C4), p.trace.index(0x01C095))

    def test_dash_contact_yields_with_live_marker_before_the_ordinary_dash_stop(self):
        p = boarded(self.image, 0)
        observed = []
        for t in range(1, 32):
            edge = DASH if t == 1 else SHOT if t in (3, 20) else 0
            action, step = vehicle_visit(p, DASH | edge, edge)
            if t >= 27:
                observed.append((action, step, p.byte(0x0D17), p.word(0x0CCD), p.byte(0x0CF3),
                                 p.byte(0x0CD7), p.byte(0x10D8)))
            if t == 29:
                self.assertIn(0x039C67, p.trace)
                self.assertNotIn(0x039C63, p.trace)
                self.assertNotIn(0x039C7B, p.trace)
        self.assertEqual(observed, [
            (18, 1, 39, 4320, 4, 96, 1), (18, 1, 38, 4320, 5, 96, 1),
            (14, 1, 37, 4320, 4, 96, 1), (14, 1, 36, 4320, 5, 0, 0),
            (16, 0, 36, 4320, 4, 0, 0)])

    def test_air_ceiling_inhibition_and_signed_clamp_under_supplied_contacts(self):
        for flags, ceiling, jump, speed, result in (
                (0, 8, True, 256, -64), (0, 8, True, -192, -64),
                (0, 0, False, 256, -64), (0, 0, False, -192, -256),
                (0, 0, True, -1409, -1472), (0, 0, True, -1407, -1471),
                (2, 8, False, 256, 256)):
            p = Probe(self.image, d=VEHICLE, db=6)
            for offset, value in ((2, 12), (3, 1), (11, flags), (19, 4), (30, 64),
                                  (44, ceiling), (55, int(jump) << 7)):
                p.put(VEHICLE + offset, value)
            p.put(0x0CE4, speed & 65535, 2)
            p.run(0x039ADA)
            self.assertEqual(p.word(0x0CE4), result & 65535)
            self.assertEqual((p.byte(0x0CDB), p.m, p.ix, p.d, p.db), (3, 8, 8, VEHICLE, 6))
            self.assertEqual(0x02D6F8 in p.trace, not flags)

    def test_dash_alternate_script_is_an_isolated_entry_and_has_no_second_launch(self):
        # No caller established for 9C80. Supply the record selected by the
        # normal Dash Shot edge, then invoke each body directly for comparison.
        base = boarded(self.image, 0)
        for t in range(1, 4):
            edge = DASH if t == 1 else SHOT if t == 3 else 0
            vehicle_visit(base, DASH | edge, edge)
        base.d = VEHICLE
        for entry, visits, active in ((0x039C28, 16, range(1, 9)), (0x039C80, 18, (4,))):
            p = deepcopy(base)
            for t in range(1, visits + 1):
                p.run(entry)
                self.assertEqual(p.trace.count(0x03A5D4), int(t == 1))
                self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, VEHICLE, 6))
                self.assertEqual((p.byte(0x0D17), p.word(0x0CCA)), (62 - t, 0x0112 if t < visits else 0x010E))
                self.assertEqual(bool(p.byte(0x0CD7) & 64), t in active)
                p.run(0x00DB9F)
                p.d = VEHICLE
                self.assertEqual(p.byte(0x10D8), int(entry == 0x039C28 and t in active))
            for terrain, status, flags, remaining, action, advanced in (
                    (0, 0, 0, 1, 24, False), (5, 0, 0, 1, 14, False), (5, 0, 0, 0, 16, False),
                    (5, 2, 0, 0, 18, True), (5, 0, 4, 0, 18, True)):
                q = deepcopy(base)
                q.put(0x0CF3, 0)
                q.put(0x0CF4, terrain)
                q.put(0x0CD3, status | 64)
                q.put(0x0D14, flags)
                q.put(0x0D17, remaining)
                q.run(entry)
                self.assertEqual((q.byte(0x0CCA), q.byte(0x0CCB), q.byte(0x0D17)),
                                 (action, int(action != 24), (remaining - 1) & 255))
                self.assertEqual(0x04B94A in q.trace, advanced)
                self.assertNotIn(0x02D7F3, q.trace)


if __name__ == "__main__":
    unittest.main()
