"""X2 USA. A stopped field still runs between integration and the terrain probe."""

import os
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_slidame_closed import start_drop
from test_x2_slidame_contact import PLAYER, Watch
from test_x2_slidame_exit import CLOCK, RISE, encounter, visit
from test_x2_slidame_kick import update
from test_x2_slidame_pressure import markers, point


def parked(image, placement, variant):
    machine = encounter(image, placement)
    for tick in range(RISE[variant] + 215):
        visit(machine, CLOCK[variant] + tick)
    return machine


def state(machine):
    """Position, both subpixels, upward speed, action and merged contacts."""
    speed = machine.word(PLAYER + 0x1C)
    if speed >= 0x8000:
        speed -= 0x10000
    return (*point(machine, PLAYER), machine.byte(PLAYER + 4), machine.byte(PLAYER + 7),
            speed, machine.byte(PLAYER + 2), machine.byte(PLAYER + 0x2C))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SlidameCeiling(unittest.TestCase):
    def check_shifted_seam(self, machine, marker, steps, x, y, fraction, speed, dx, dy):
        p = start_drop(machine, marker, 0, marker.y - 24, marker.y - 112)
        for tick in range(steps):
            update(p, True, tick == 0)
        self.assertEqual(state(p)[:6], (x, y, 0, fraction, speed, 6))
        update(p, True, False)
        self.assertEqual(state(p)[:6], (x + dx, y + dy, 0, fraction, speed, 8))
        update(p, True, False)
        self.assertEqual(state(p)[:6], (x + dx, y + 2 * dy, 0, fraction, 0, 10))

    def test_field_and_world_order_at_the_intro_seam(self):
        image = load_game("X2")
        placement = markers(image)[0]
        _, marker = placement
        machine = parked(image, placement, 0)
        self.check_shifted_seam(machine, marker, 2, 6524, 642, 45, 1299, -4, 0)
        p = start_drop(machine, marker, 0, marker.y, marker.y - 112)
        self.assertEqual(state(p), (6528, 680, 0, 64, -64, 8, 0x87))
        for tick, (y, fraction, speed) in enumerate(((672, 64, 1363), (659, 45, 1299), (646, 90, 1235))):
            update(p, True, tick == 0)
            self.assertEqual(state(p), (6528, y, 0, fraction, speed, 6, 0x87))

        # At entry to $08:D0E6, both fields have already displaced X.
        for action, speed, flags in ((6, 1171, 0x8F), (8, 1171, 0x87), (10, 0, 0x87)):
            probes = []

            def observe(pc):
                if pc in (0x00CFA1, 0x08D0E6):
                    probes.append((pc, *point(p, PLAYER)))

            with patch.object(p, "trace", Watch(observe)):
                update(p, True, False)
            before = (6528, 641) if action == 6 else (6532, 642)
            self.assertEqual(probes, [(0x00CFA1, *before), (0x08D0E6, 6532, 638)])
            self.assertEqual(state(p), (6532, 642, 0, 199, speed, action, flags))

    def test_ceiling_holds_the_kick_request_and_clear_space_keeps_falling(self):
        image = load_game("X2")
        placements = markers(image)
        for variant in range(1, 5):
            with self.subTest(variant=variant):
                _, marker = placements[variant]
                machine = parked(image, placements[variant], variant)
                if variant == 2:
                    self.check_shifted_seam(machine, marker, 3, 896, 2866, 90, 1235, 0, 0)
                if variant == 3:
                    self.check_shifted_seam(machine, marker, 4, 640, 1829, 199, 1171, 0, -4)
                if variant == 4:
                    for dx in (-7, -9):
                        side = start_drop(machine, marker, dx, marker.y - 147, marker.y - 112)
                        self.assertEqual(state(side), (1910, 669, 0, 64, -64, 8, 0x8B))
                    clear = start_drop(machine, marker, 0, marker.y, marker.y - 112)
                    for step in range(1, 14):
                        offset = step * (step + 1) * 32
                        self.assertEqual(state(clear), (marker.x, marker.y + (offset >> 8), 0, offset & 255,
                                                       -64 * step, 8, 0))
                        update(clear, True, step == 1)

                dx, dy = (-8, -147) if variant == 4 else (0, 0)
                p = start_drop(machine, marker, dx, marker.y + dy, marker.y - 112)
                x, y = (1910, 669) if variant == 4 else (marker.x, marker.y)
                self.assertEqual(state(p), (x, y, 0, 64, -64, 8, 0x8B))
                for step in range(1, 7):
                    update(p, True, step == 1)
                    self.assertEqual(state(p), (x, y, 0, 64, -64 if step < 6 else 1363, 16, 0x8B))
                update(p, True, False)
                self.assertEqual(state(p), (x, y, 0, 64, 1363, 8, 0x8B))
                update(p, True, False)
                self.assertEqual(state(p), (x, y, 0, 128, -64, 8, 0x8B))


if __name__ == "__main__":
    unittest.main()
