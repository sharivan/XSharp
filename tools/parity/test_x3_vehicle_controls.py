"""X3 USA fixed Ride Armor slot from empty admission through landing controls.

The vehicle sees supplied mapped words and an overlapping player descriptor.
The scheduler runs from $00:D96E through the boundary before enemy dispatch.
Player logic, external threats, input mapping and hardware effects are excluded.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
from test_x3_bank01_03_hud import foreground


VEHICLE = 0x0CC8
JUMP, SHOT, UP, RIGHT, LEFT, DASH = 0x8000, 0x4000, 0x0800, 0x0100, 0x0200, 0x0080


def stage_vehicle(image, model):
    """Supply a stage 7 vehicle and a live player box. Leave the pilot unmounted."""
    p = foreground(image, 7)
    for a, v in ((0x1E5D, 4096), (0x1E60, 1280), (0x1E66, 4096), (0x1E68, 4096),
                 (0x1E6C, 1280), (0x1F18, 9), (0x09D6, 0x8A95), (VEHICLE, 1),
                 (0x0CCD, 4224), (0x0CD0, 1440), (0x09DD, 4224), (0x09E0, 1439),
                 (0x09F8, 0xB404)):
        p.put(a, v, 2)
    p.put(0x09FF, 16)
    p.put(0x0D13, model)
    p.put(0x0CFB, 0x40)
    p.put(0x1F24, 1)
    p.run(0x00DA3B)
    if (p.word(0x0CCA), p.word(0x0CE8), p.byte(0x0CD3)) != (0, 0xB50D, 0):
        raise ValueError("Expected initialized, unoccupied vehicle")
    return p


def position(p):
    return (p.word(0x0CCD) * 256 + p.byte(0x0CCC), p.word(0x0CD0) * 256 + p.byte(0x0CCF))


def vehicle_visit(p, held=0, pressed=0):
    p.put(0x0A0E, held, 2)
    p.put(0x0A12, pressed, 2)
    p.put(0x09D3, 0)
    for a in range(0xE8, 0xEE):
        p.put(a, 0)
    p.run(0x00D96E, stop=(0x00D9D5,), limit=8000)
    if p.pc != 0x00D9D5 or p.trace.index(0x00DA3B) >= p.trace.index(0x00DB9F):
        raise ValueError("Unexpected slot order")
    return p.byte(0x0CCA), p.byte(0x0CCB)


def boarded(image, model):
    """Run the entrance, overlap, player handoff and script up to the first idle state."""
    p = stage_vehicle(image, model)
    for t in range(1, 23):
        result = vehicle_visit(p)
        expected = (0, 1) if t == 1 else (20, 0) if t == 2 else (20, 1) if t < 22 else (2, 0)
        if result != expected:
            raise ValueError((t, result, expected))
        if t == 2 and (0x04CC5C not in p.trace or 0x03A149 not in p.trace):
            raise ValueError("Expected the real rectangle test followed by the handoff")
    if (p.word(0x0CE8), p.word(0x09F8), p.byte(0x0CD3), position(p)) != (
            0xB503, 0xB51B, 0x40, (4224 * 256, 1439 * 256)):
        raise ValueError("Unexpected mounted pose")
    return p


def kangaroo_landing_inputs(image, *, history=None):
    """Map (second pulse visit, mapped word) to (action, step, signed X displacement)."""
    p = boarded(image, 1)
    results = {}
    for t in range(1, 71):
        if t >= 54:
            pulses = (JUMP, 0, UP | JUMP, SHOT, JUMP | SHOT, DASH, RIGHT, LEFT) if t == 55 else (JUMP,)
            for edge in pulses:
                sample = deepcopy(p)
                action, step = vehicle_visit(sample, edge, edge)
                results[t, edge] = action, step, position(sample)[0] - position(p)[0]
        pulse = JUMP if t == 1 else 0
        action, step = vehicle_visit(p, pulse, pulse)
        if history is not None:
            history[t] = (action, step, position(p)[1] - 1439 * 256, p.word(0x0CE4),
                          p.byte(0x0CF3), p.byte(0x0CD7), p.byte(0x0D14))
    return results


def kangaroo_dash_jump(image):
    """Hold Dash three visits. Pulse Jump once at four and hold the selected direction from four."""
    p = boarded(image, 1)
    results = {}
    for t in range(1, 4):
        x, y = position(p)
        state = vehicle_visit(p, DASH, DASH if t == 1 else 0)
        for direction in (0, RIGHT, LEFT):
            results[direction, t] = (*state, position(p)[0] - x, position(p)[1] - y)
    for direction in (0, RIGHT, LEFT):
        q = deepcopy(p)
        for t in range(4, 15):
            x, y = position(q)
            pulse = direction | JUMP if t == 4 else 0
            state = vehicle_visit(q, direction | pulse, pulse)
            if t == 13 and q.trace.index(0x0399F0) >= q.trace.index(0x039A59):
                raise ValueError("Expected horizontal integration before two-axis integration")
            results[direction, t] = (*state, position(q)[0] - x, position(q)[1] - y)
    return results


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3VehicleControlTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def probe(self, **kw):
        return Probe(self.image, d=VEHICLE, db=6, **kw)

    def test_jump_delay_landing_gate_and_action_priority(self):
        history = {}
        results = kangaroo_landing_inputs(self.image, history=history)
        self.assertEqual(history[1], (8, 0, 0, 0, 4, 128, 0))
        for t in range(2, 10):
            self.assertEqual(history[t], (8, 2, 0, 1363, 0, 0, 0))
        self.assertEqual(history[10], (8, 4, -1299, 1299, 0, 129, 0))
        self.assertEqual(history[30], (8, 4, -13839, 19, 0, 129, 0))
        self.assertEqual(history[31], (8, 4, -13794, 0xFFD3, 0, 129, 0))
        self.assertEqual(history[32], (24, 0, -13794, 0xFFD3, 0, 129, 2))
        self.assertEqual(history[33], (24, 1, -13730, 0xFFC0, 0, 129, 0))
        self.assertEqual(history[53], (24, 1, 222, 0xFAC0, 4, 129, 0))
        self.assertEqual(history[54], (10, 0, 222, 0xFAC0, 4, 129, 0))
        for t in range(54, 70):
            self.assertEqual(results[t, JUMP], (*history[t][:2], 0))
        self.assertEqual(history[68], (10, 1, 222, 0xFAC0, 4, 128, 0))
        self.assertEqual(history[69][:2], (2, 0))
        self.assertEqual(history[70][:2], (2, 1))
        self.assertEqual(results[70, JUMP], (8, 0, 0))
        self.assertEqual({cmd: row for (t, cmd), row in results.items() if t == 55},
                         {0: (10, 1, 0), JUMP: (10, 1, 0), UP | JUMP: (22, 0, 0),
                          SHOT: (6, 0, 0), JUMP | SHOT: (6, 0, 0), DASH: (14, 1, 1024),
                          RIGHT: (10, 1, 304), LEFT: (10, 1, -304)})

    def test_dash_jump_integrates_twice_on_the_first_vertical_visit(self):
        rows = kangaroo_dash_jump(self.image)
        for direction, steering in ((0, 0), (RIGHT, 1024), (LEFT, -1024)):
            with self.subTest(direction=direction):
                self.assertEqual([rows[direction, t] for t in range(1, 15)],
                                 [(14, 1, 1024, 0)] * 3 + [(8, 0, 0, 0), (8, 2, 0, 0)] +
                                 [(8, 2, 1024, 0)] * 7 +
                                 [(8, 4, 1024 + steering, -1299), (8, 4, steering, -1235)])

    def empty(self, flag, dx, dy):
        p = self.probe()
        for a, v in ((0x0CE8, 0xB50D), (0x09F8, 0xB404), (0x0CCD, 128), (0x0CD0, 96),
                     (0x09DD, 128 + dx), (0x09E0, 96 + dy), (0x0A7F, 0xABCD)):
            p.put(a, v, 2)
        for a, v in ((0x0CCB, 1), (0x0CF3, 4), (0x09FF, 0x90), (0x0CD9, flag),
                     (0x0CFB, flag), (0x09DC, 19), (0x09DF, 35),
                     (0x0A56, 0xFF), (0x0A7D, 0xFF)):
            p.put(a, v)
        return p

    def test_boarding_sensor_closed_edges_handoff_and_disqualifiers(self):
        for face, left, right in ((0, -12, 32), (64, -32, 12)):
            for dx in (left - 1, left, right, right + 1):
                for dy in (-20, -19, 21, 22):
                    p = self.empty(face, dx, dy)
                    p.put(0x1FD1, face >> 6)
                    p.run(0x03960E, limit=5000)
                    allowed = left <= dx <= right and -19 <= dy <= 21
                    self.assertEqual(0x03A149 in p.trace, allowed)
                    self.assertEqual(p.word(0x0CCA), 20 if allowed else 0x0100)
                    self.assertEqual((p.d, p.db, p.m, p.ix), (VEHICLE, 6, 8, 8))
                    if not allowed:
                        self.assertEqual((p.word(0x09F8), p.word(0x0CE8), p.word(0x0A7F)),
                                         (0xB404, 0xB50D, 0xABCD))
                        continue
                    self.assertLess(p.trace.index(0x04B6D0), p.trace.index(0x00872F))
                    self.assertLess(p.trace.index(0x00872F), p.trace.index(0x03A39E))
                    self.assertEqual((p.word(0x09F8), p.word(0x0CE8), p.word(0x0A7F)), (0xB51B, 0xB503, 0))
                    self.assertEqual((p.word(0x09DD), p.word(0x09E0), p.byte(0x09DC), p.byte(0x09DF)),
                                     (128, 96, 19, 35))
                    self.assertEqual((p.byte(0x0A7B), p.byte(0x0A56), p.byte(0x0A7D), p.word(0x0A09)),
                                     (0xAC, 0xFE, 0x7F, 0xD568))
                    self.assertEqual((p.byte(0x09EE), p.byte(0x0CD3), p.byte(0x0A41), p.byte(0x1F22)),
                                     (0x6A + (face >> 6), 64, face, 10))
        for address, value in ((0x0CD3, 128), (0x0CD3, 2), (0x0A8E, 1), (0x09DA, 0x76),
                               (0x1F1D, 1), (0x1F36, 1), (0x09FF, 128), (0x0A60, 1)):
            with self.subTest(address=address, value=value):
                p = self.empty(64, 0, 0)
                p.put(address, value)
                p.run(0x03960E)
                self.assertEqual(0x04CC5C in p.trace, address in (0x1F36, 0x09FF, 0x0A60))
                self.assertEqual((p.word(0x0CCA), p.word(0x0A7F)), (0x100, 0xABCD))
        p = self.empty(64, 0, 0)
        p.put(0x0CF3, 0)
        p.run(0x03960E)
        self.assertEqual(p.word(0x0CCA), 24)
        self.assertNotIn(0x04CC5C, p.trace)

    def test_boarding_script_terminal_observed_on_the_following_visit(self):
        p = stage_vehicle(self.image, 1)
        for t in range(1, 23):
            state = vehicle_visit(p)
            if t == 1:
                self.assertEqual((state, p.word(0x0CE8)), ((0, 1), 0xB50D))
            if t == 2:
                self.assertEqual((state, p.word(0x0CE8)), ((20, 0), 0xB503))
            self.assertEqual(0x03A6B3 in p.trace, t == 21)
            if t in (19, 20, 21):
                self.assertEqual((state, p.byte(0x0CD7), p.byte(0x0CF8)), ((20, 1), (0, 1, 128)[t - 19], 34))
            if t == 22:
                self.assertEqual((state, p.byte(0x0CF8)), ((2, 0), 0))
        for countdown in (0, 1):
            p = self.probe()
            p.put(0x0CCA, 0x0114, 2)
            p.put(0x0CD7, 0x80)
            p.put(0x0CEE, countdown)
            p.put(0x0CF8, 34)
            p.run(0x039CD8)
            self.assertEqual((p.word(0x0CCA), p.byte(0x0CF8)), (2, 34 if countdown else 0))
            self.assertNotIn(0x04B94A, p.trace)

    def actor(self, action, step=0):
        """Isolate an action with a supplied Kangaroo family, grounded at (144,128)."""
        p = self.probe()
        for a, v in ((0x0CC8, 0x0201), (0x0CDE, 0x22), (0x0CD3, 0x40), (0x0D13, 1),
                     (0x0CFB, 64), (0x0CCD, 144), (0x0CD0, 128), (0x0CF3, 4), (0x09D6, 0x8A95),
                     (0x0CCA, action), (0x0CCB, step)):
            p.put(a, v, 2 if a in (0x0CC8, 0x0CCD, 0x0CD0, 0x09D6) else 1)
        return p

    def test_landing_shake_four_effects_and_capacity(self):
        for free, wet in ((40, 0), (2, 0), (0, 0), (40, 1)):
            with self.subTest(free=free, wet=wet):
                p = self.actor(10)
                p.put(0x0D14, wet)
                p.put(0x0CF3, 0)  # First visit forces the support bit.
                p.put(0x0D03, 0xC0)
                for a in range(0x1818 + free * 32, 0x1D18, 32):
                    p.put(a, 1)
                p.run(0x039A5E, limit=2500)
                self.assertEqual((p.word(0x0CCA), p.byte(0x0CF3), p.word(0x0CFC)), (6, 4, 304))
                self.assertEqual((p.byte(0x1E8A), p.byte(0x1E93), p.byte(0x1E8F), p.byte(0x1E91), p.byte(0x1E88)),
                                 (10, 2, 1, 1, 2))
                count = 0 if wet else min(free, 4)
                self.assertEqual(p.trace.count(0x04BE35), count)
                self.assertEqual(p.trace.count(0x02D859), count + int(free < 4 and not wet))
                self.assertEqual([p.word(a + 5) for a in range(0x1818, 0x1818 + 32 * count, 32)],
                                 [132, 135, 152, 130][:count])
                for a in range(0x1818, 0x1818 + count * 32, 32):
                    self.assertEqual((p.word(a), p.word(a + 10), p.word(a + 8)), (1, 9, 156))
                self.assertEqual((p.d, p.db, p.m, p.ix), (VEHICLE, 6, 8, 8))

    def test_airborne_shot_chord_inhibition_and_ceiling_order(self):
        for action, step, entry in ((8, 4, 0x0399B0), (24, 1, 0x039D79)):
            for blocked, flooded in ((False, False), (True, False), (False, True)):
                p = self.actor(action, step)
                p.put(0x0CD3, 0x42 if blocked else 0x40)
                p.put(0x0D14, 4 if flooded else 0)
                p.put(0x0CFF, 0xC8)
                p.put(0x0D03, 0xC0)
                p.put(0x0CF3, 0)
                p.run(entry)
                melee = action == 8 and not flooded
                self.assertEqual(p.word(0x0CCA), 12 if melee else 22)
                self.assertEqual(0x03A25C in p.trace, not melee)
                self.assertNotIn(0x02D6F8, p.trace)
        for model, upper, held, inhibit, target in ((1, 8, 0, 0, 24), (1, 0, 0, 0, 8),
                                                    (2, 0, 0, 0, 24), (2, 0, 128, 0, 8),
                                                    (2, 8, 0, 2, 8)):
            p = self.actor(8, 4)
            p.put(0x0D13, model)
            p.put(0x0CF4, upper)
            p.put(0x0CFF, held)
            p.put(0x0CD3, 64 | inhibit)
            p.put(0x0CE4, 256, 2)
            p.put(0x0CE6, 64)
            p.run(0x0399B0)
            self.assertEqual((p.byte(0x0CCA), p.byte(0x0D14)), (target, 2 if target == 24 else 0))
            self.assertEqual(p.word(0x0CE4), 192 if target == 8 and not inhibit else 256)

    def test_hawk_thrust_gates_after_a_real_boarding_and_ascent(self):
        p = boarded(self.image, 2)
        requests = []
        for t in range(1, 103):
            state = vehicle_visit(p, JUMP, JUMP if t == 1 else 0)
            if 0x039E28 in p.trace:
                requests.append(t)
            if t == 32:
                self.assertEqual((state, p.byte(0x0D14)), ((24, 0), 2))
            if 33 <= t <= 72:
                self.assertEqual((state, p.byte(0x0D12), p.word(0x0CE4)), ((24, 1), 72 - t, 192))
            if t == 72:
                self.assertEqual(position(p)[1] - 1439 * 256, -21474)
            if t == 101:
                self.assertEqual((p.byte(0x0CF3), p.word(0x0CE4)), (4, 0xFA40))
            if t == 102:
                self.assertEqual((state, position(p)[1] - 1439 * 256), ((10, 0), 158))
        self.assertEqual(requests, list(range(33, 73, 4)))

    def test_fall_impulse_gravity_clamp_and_unoccupied_touchdown(self):
        for preserved in (False, True):
            p = self.actor(24)
            p.put(0x0CF3, 0)
            p.put(0x0D14, 0x13 if preserved else 3)
            p.put(0x0CE4, 256, 2)
            p.put(0x0CE6, 64)
            p.put(0x0D0D, 8)
            p.run(0x039D79)
            self.assertEqual((p.word(0x0CE4), p.byte(0x0CE6), p.byte(0x0D0D)),
                             (192, 64, 8) if preserved else (0xFFE0, 32, 32))
            self.assertEqual((p.byte(0x0D14), p.byte(0x0D12)), (1, 40))
            self.assertNotIn(0x04B967, p.trace)
        # CMP/BMI observes the wrapped sign, including a synthetic very large upward value.
        for initial, final in ((0xFA7F, 0xFA40), (0xFA80, 0xFA40), (0xFA81, 0xFA41), (0x7FFF, 0xFA40)):
            p = self.actor(24, 1)
            p.put(0x0CF3, 0)
            p.put(0x0CE4, initial, 2)
            p.put(0x0CE6, 64)
            p.run(0x039D79)
            self.assertEqual(p.word(0x0CE4), final)
            self.assertEqual(0x039E3F in p.trace, initial != 0xFA81)
            self.assertEqual((p.m, p.ix), (8, 8))
        p = self.actor(24)
        p.put(0x0CD3, 0)
        p.run(0x039D79)
        self.assertEqual((p.word(0x0CCA), p.byte(0x0CF7), p.byte(0x1E8A)), (22, 0, 10))
        self.assertIn(0x04D5A2, p.trace)
        self.assertNotIn(0x03A25C, p.trace)

    def test_dash_counter_and_end_script_on_sustained_support(self):
        p = self.actor(14)
        p.put(0x0CD3, 0x48)
        p.put(0x0CFE, 128)
        for t in range(1, 66):
            p.run(0x039B56)
            self.assertEqual((p.byte(0x0D17), p.word(0x0CCD), p.word(0x0CFC)),
                             ((64 - t) & 255, 144 + t * 4, 1024))
            self.assertEqual(0x039BCF in p.trace, t < 65)
        self.assertEqual(p.word(0x0CCA), 16)
        for t in range(1, 22):
            p.run(0x039BD4)
            self.assertEqual((p.word(0x0CCA), p.word(0x0CFC), p.word(0x0CCD)),
                             (0x0110 if t <= 20 else 2, 304, 404))
            self.assertEqual(bool(p.byte(0x0CD7) & 128), t >= 20)

    def test_dash_side_stop_and_exit_priority(self):
        for terrain, edge, held, out in ((0, 0, 128, 24), (5, 0, 128, 16), (4, 0, 0, 16),
                                         (4, JUMP | SHOT, 0, 8), (4, SHOT, 0, 18),
                                         (4, JUMP, UP, 22)):
            p = self.actor(14)
            p.put(0x0CD3, 0x48)
            p.put(0x0CF3, terrain)
            p.put(0x0CFE, held | edge, 2)
            p.put(0x0D02, edge, 2)
            p.run(0x039B56)
            self.assertEqual((p.word(0x0CCA), p.byte(0x0D17), p.word(0x0CCD)), (out, 64, 144))
            self.assertEqual(p.byte(0x0D14), 128 if out == 8 else 0)
        for held, expected in ((JUMP | SHOT, 8), (SHOT | LEFT, 6), (LEFT, 4), (JUMP | UP, 22)):
            p = self.actor(16)
            p.put(0x0CFE, held, 2)
            p.put(0x0D02, held, 2)
            p.run(0x039BD4)
            self.assertEqual(p.word(0x0CCA), expected)


if __name__ == "__main__":
    unittest.main()
