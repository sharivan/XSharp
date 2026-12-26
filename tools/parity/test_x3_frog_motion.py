"""X3 USA Frog bursts and leaps, plus the ordinary ranged attack.

The supplied stage 4 or stage 7 camera, pilot and vehicle run through the
boarded slot. The player's mapper, stage triggers and other actors are omitted.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
from test_x3_bank01_pickups import foreground
from test_x3_vehicle_controls import DASH, JUMP, LEFT, RIGHT, SHOT, UP, VEHICLE, boarded, position, vehicle_visit


def follow(p, x, y):
    for a, v in ((0x1E5D, x - 128), (0x1E60, y - 160), (0x1E66, x - 128),
                 (0x1E68, x - 128), (0x1E6C, y - 160)):
        p.put(a, v, 2)


def wet_frog(base, x, y):
    """Board on the real stage 4 foreground with the water enable bit supplied."""
    p = deepcopy(base)
    follow(p, x, y)
    for a, v in ((0x1F18, 9), (0x09D6, 0x8A95), (VEHICLE, 1), (0x0CCD, x), (0x0CD0, y + 1),
                 (0x09DD, x), (0x09E0, y), (0x09F8, 0xB404)):
        p.put(a, v, 2)
    for a, v in ((0x09FF, 16), (0x0D13, 3), (0x0CFB, 64), (0x1F24, 1), (0x1F53, 1)):
        p.put(a, v)
    p.run(0x00DA3B)
    for _ in range(22):
        vehicle_visit(p)
    if (p.word(0x0CCA), p.word(0x0CE8), p.byte(0x0CD3), p.byte(0x0D14), position(p)) != (
            2, 0xB503, 0x40, 1, (x * 256, y * 256)):
        raise ValueError("Expected occupied, wet idle vehicle")
    return p


def swim_visit(p, t, dash):
    pulse = DASH if dash else 0
    action, step = vehicle_visit(p, pulse, pulse)
    x, y = position(p)
    return dict(visit=t, action=action, step=step, x=x, y=y,
                vx=(p.word(0x0CE2) ^ 32768) - 32768, vy=32768 - (p.word(0x0CE4) ^ 32768),
                gravity=p.byte(0x0CE6), wet=p.byte(0x0D14) & 1, strokes=p.byte(0x0D10),
                window=p.byte(0x0D12), renewed=int(0x0398C1 in p.trace))


def frog_swim(image):
    """Map (start X, second Dash visit or zero) to each post-update state.

    Absolute X and Y and signed velocities use 256 units per pixel, right and
    down positive. Each right-facing actor sees a single Dash at visit one,
    the first idle dispatch after boarding. A second edge is an independent
    one-visit pulse. Wet is sampled before that visit's movement.
    """
    base = foreground(image, 4, 4)
    results = {}
    for x, y, length in ((384, 1759, 46), (6080, 991, 30)):
        p = wet_frog(base, x, y)
        control = []
        for t in range(1, length + 1):
            if x == 384 and t >= 27:
                results[x, t] = control + [swim_visit(deepcopy(p), t, True)]
            control.append(swim_visit(p, t, t == 1))
        results[x, 0] = control
    return results


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3FrogMotionTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_swim_pulse_window_and_gravity_when_crossing_the_surface(self):
        groups = frog_swim(self.image)
        deep, shallow = groups[384, 0], groups[6080, 0]
        self.assertEqual((len(groups), len(deep), len(shallow)), (22, 46, 30))
        for row in deep:
            t = row["visit"]
            moves = min(t - 1, 44)
            self.assertEqual((row["action"], row["step"]), (36, 2) if t <= 45 else (24, 0))
            self.assertEqual((row["x"], row["y"]), (384 * 256 + 376 * moves,
                                                      1759 * 256 - moves * 832 + 16 * moves * (moves + 1)))
            self.assertEqual((row["vx"], row["vy"], row["gravity"], row["wet"]), (376, 32 * moves - 832, 32, 1))
            self.assertEqual(row["window"], max(0, min(16, 44 - t)))
            self.assertEqual(row["strokes"], 5 if t <= 44 else 0)
        for tick in range(27, 47):
            rows = groups[384, tick]
            self.assertEqual(len(rows), tick)
            sample = rows[-1]
            if 29 <= tick <= 44:
                previous = deep[tick - 2]
                self.assertEqual((sample["renewed"], sample["vy"], sample["window"], sample["strokes"]),
                                 (1, -832, 16, 4))
                self.assertEqual((sample["x"], sample["y"]), (previous["x"], previous["y"]))
            else:
                self.assertEqual(sample, deep[tick - 1])
        self.assertEqual([r["wet"] for r in shallow], [1] * 7 + [0] * 23)
        self.assertEqual([r["gravity"] for r in shallow], [32] * 29 + [64])
        self.assertEqual([r["action"] for r in shallow], [36] * 28 + [24, 24])
        self.assertEqual([r["y"] - 991 * 256 for r in shallow[-3:]], [-10368, -10368, -10304])
        self.assertEqual([r["vy"] for r in shallow[-3:]], [32, 32, 64])

    def test_swim_limits_strokes_even_when_every_eligible_first_edge_arrives(self):
        base = foreground(self.image, 4, 4)
        for spacing, displacement in ((28, (10152, -10368)), (43, (15792, -6048))):
            with self.subTest(spacing=spacing):
                p = wet_frog(base, 384, 1759)
                renewed = []
                # Keep the supplied camera around the actor throughout the six impulses.
                end = 1 + 5 * spacing + 28
                for t in range(1, end + 1):
                    follow(p, p.word(0x0CCD), p.word(0x0CD0))
                    row = swim_visit(p, t, (t - 1) % spacing == 0 or t == end)
                    self.assertEqual(row["wet"], 1)
                    self.assertEqual(row["action"], 36 if t < end else 24)
                    if row["renewed"]:
                        renewed.append(t)
                        self.assertEqual(row["strokes"], 5 - len(renewed))
                        self.assertEqual((row["x"] - 384 * 256, row["y"] - 1759 * 256),
                                         tuple(len(renewed) * n for n in displacement))
                        self.assertNotIn(0x02D6F8, p.trace)
                        self.assertNotIn(0x04B94A, p.trace)
                self.assertEqual(renewed, [1 + k * spacing for k in range(1, 6)])

    def test_ground_steps_hop_and_dual_dry_launch_paths(self):
        start = boarded(self.image, 3)
        for command, launch, land, offset, stride, first_up in (
                (RIGHT, 15, 41, 320, 376, 768), (JUMP, 10, 52, 0, 304, 1299),
                (DASH, 9, 51, 0, 304, 1299)):
            with self.subTest(command=command):
                p = deepcopy(start)
                x, y = position(p)
                for t in range(1, land + 1):
                    initial = t <= (6 if command == RIGHT else 1)
                    held = command if initial else LEFT
                    edge = command if t == 1 else LEFT if t == (7 if command == RIGHT else 2) else 0
                    state = vehicle_visit(p, held, edge)
                    if command == RIGHT and t <= 6:
                        self.assertEqual(position(p), (x + (t - 1) * 64, y))
                        self.assertEqual(state, (30, 0) if t == 1 else (30, 1) if t < 6 else (32, 0))
                        if t >= 2:
                            self.assertEqual(p.byte(0x0D12), 6 - t)
                    elif t < launch:
                        self.assertEqual(position(p), (x + offset, y))
                        if t != 1 or command != JUMP:
                            self.assertEqual((state[1], p.word(0x0CFC)), (2, stride))
                    elif t == launch:
                        self.assertEqual((state[1], p.byte(0x0CD7)), (4, 0x81))
                        self.assertEqual(position(p), (x + offset + stride, y - first_up))
                        self.assertIn(0x03994C, p.trace)
                    if launch <= t < land:
                        self.assertEqual((state, p.byte(0x0CFB), p.word(0x0CE2)),
                                         ((32 if command == RIGHT else 34, 4), 64, stride))
                    if t == land:
                        self.assertEqual(state, (10, 0))
                        self.assertEqual(position(p), (x + offset + stride * (land - launch),
                                                       y + (64 if command == RIGHT else 34)))

        for direction, action in ((RIGHT, 34), (LEFT, 34), (LEFT | RIGHT, 34), (0, 2)):
            p = deepcopy(start)
            vehicle_visit(p, RIGHT, RIGHT)
            self.assertEqual(vehicle_visit(p, direction | JUMP, JUMP), (action, 0))
            self.assertEqual(0x0397AF in p.trace, bool(direction))
            self.assertEqual(p.byte(0x0D12), 5)

    def test_leap_speed_clamp_precedes_gravity_and_ceiling_precedes_support(self):
        for entry in (0x039908, 0x0398CF):
            for contacts, speed, displacement in ((0, 0xFA40, 1472), (4, 0xFA70, 0),
                                                  (8, 0xFFC0, 64), (12, 0xFFC0, 64)):
                p = Probe(self.image, db=6, d=VEHICLE)
                p.put(0x0CCB, 4)
                p.put(0x0CF3, contacts)
                p.put(0x0CE4, 0xFA70, 2)
                p.put(0x0CE6, 64)
                p.run(entry)
                self.assertEqual((p.word(0x0CE4), position(p)[1]), (speed, displacement))
                self.assertEqual(p.word(0x0CCA), 10 if contacts == 4 else 0x400)

    def test_frog_turn_in_water_and_sign_of_a_dry_launch(self):
        start = wet_frog(foreground(self.image, 4, 4), 384, 1759)
        for short, launch, speed in ((False, 10, 304), (True, 15, 376)):
            p = deepcopy(start)
            for t in range(1, launch + 2):
                first = 6 if short else 1
                command = RIGHT if short else JUMP
                held = command if t <= first else LEFT if t <= launch else RIGHT
                state = vehicle_visit(p, held, held if t in (1, first + 1, launch + 1) else 0)
                if t == launch:
                    self.assertEqual((p.byte(0x0CFB), p.word(0x0CE2), p.word(0x0CFC)),
                                     (0, 65536 - speed, speed))
                    self.assertEqual(state, (32 if short else 34, 4))
                    self.assertIn(0x03A35B, p.trace)
                    prior = position(p)[0]
            # Right sets the bit but leaves Z set on the first reversal.
            self.assertEqual((p.byte(0x0CFB), p.word(0x0CE2), position(p)[0]), (64, 0, prior))
            vehicle_visit(p, RIGHT)
            self.assertEqual((p.word(0x0CE2), position(p)[0]), (speed, prior + speed))
        # Isolate a change of wet status after a dry, left-facing setup.
        for entry, action, speed in ((0x0398CF, 32, 376), (0x039908, 34, 304)):
            p = Probe(self.image, db=6, d=VEHICLE)
            for a, v in ((0x0CDE, 0x3C), (0x0D13, 3), (0x0CCA, action), (0x0CFF, 2)):
                p.put(a, v)
            p.run(entry)
            self.assertEqual((p.word(0x0CE2), p.word(0x0CFC)), (65536 - speed,) * 2)
            p.put(0x0D14, 1)
            for _ in range(8):
                p.run(entry)
            self.assertEqual((p.byte(0x0CCB), p.word(0x0CE2), p.byte(0x0CE6)), (4, speed, 64))

    def test_swim_ceiling_precedes_support_and_refresh_requires_negative_speed(self):
        for terrain, target, delta in ((4, 10, 0), (8, 36, 32), (12, 36, 32), (0, 36, -224)):
            p = Probe(self.image, db=6, d=VEHICLE)
            for a, v in ((0x0CDE, 0x3C), (0x0D13, 3), (0x0CCA, 36), (0x0D14, 1), (0x0CFB, 64)):
                p.put(a, v)
            p.run(0x039815)
            p.put(0x0CE4, 256, 2)
            p.put(0x0CF3, terrain)
            p.put(0x0D02, DASH)
            p.put(0x0CD0, 100, 2)
            p.run(0x039815)
            self.assertEqual((p.byte(0x0CCA), position(p)[1], p.byte(0x0D10)), (target, 25600 + delta, 5))
            self.assertNotIn(0x0398C1, p.trace)

    def test_ground_shot_uses_the_pre_dispatch_accumulator_and_ignores_mid_script_jump(self):
        dry = boarded(self.image, 3)
        wet = wet_frog(foreground(self.image, 4, 4), 384, 1759)
        for p, published in ((dry, 1), (wet, 4)):
            for t in range(1, 20):
                edge = SHOT if t == 1 else JUMP | UP if t == 4 else 0
                state = vehicle_visit(p, edge, edge)
                self.assertEqual(state, (28, 0) if t == 1 else (28, 1) if t < 19 else (2, 0))
                writes = [value for address, value in p.writes if address == 0x061F1E]
                self.assertEqual(writes, [0, published] if t == 2 else [0])
                if t == 1:
                    self.assertEqual((p.byte(0x0D15), p.word(0x10E2), p.word(0x1122)), (2, 0x124, 0x24))
                    self.assertNotIn(0x0397F4, p.trace)
                if t == 2:
                    self.assertEqual(0x03A7D9 in p.trace, published == 4)
                if t == 18:
                    self.assertEqual(p.byte(0x0CD7), 0x80)
                if t == 19:
                    self.assertNotIn(0x039810, p.trace)


if __name__ == "__main__":
    unittest.main()
