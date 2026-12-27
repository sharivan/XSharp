"""X2 USA fresh Jump between stopped Slidame fields with the head already parked."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_slidame_contact import PLAYER, fork
from test_x2_slidame_exit import CLOCK, RISE, encounter, visit
from test_x2_slidame_kick import falling, update
from test_x2_slidame_pressure import BODY, FIELDS, markers, point


def start_drop(machine, marker, dx, y, camera_y):
    probe = fork(machine)
    falling(probe, marker.x + dx, int(dx > 0))
    probe.put(PLAYER + 8, y, 2)
    probe.put(0x1E68, marker.x + 128, 2)
    probe.put(0x1E6C, camera_y + 128, 2)
    probe.put(0x1E60, camera_y, 2)
    update(probe, False, False)
    return probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SlidameClosed(unittest.TestCase):
    def test_stationary_fields_and_clearance_after_the_last_half_step(self):
        image = load_game("X2")
        placements = markers(image)
        for variant, (dx, dy, count) in enumerate(((0, 24, 6), (0, 0, 8), (0, 0, 10), (0, 0, 10), (-8, -147, 11))):
            with self.subTest(variant=variant):
                _, marker = placements[variant]
                p = encounter(image, placements[variant])
                for tick in range(RISE[variant] + 215):
                    visit(p, CLOCK[variant] + tick)
                self.assertEqual(p.byte(BODY + 1), 10)
                positions = {slot: point(p, slot) for slot in FIELDS if p.byte(slot)}
                self.assertEqual(len(positions), count)
                # Tight lower channels can still set the ceiling contact.
                # An accepted kick alone is insufficient to prove clearance.
                q = start_drop(p, marker, dx, marker.y + dy, marker.y - 128)
                self.assertEqual(q.byte(PLAYER + 0x2C), 0x8B)
                update(q, True, True)
                self.assertEqual(q.byte(PLAYER + 2), 16)
                self.assertEqual({slot: point(q, slot) for slot in positions}, positions)
                if variant == 0:
                    # A normal jump from deep inside the lower pair reaches
                    # the ceiling. $08:D0E6 corrects Y after the field scan.
                    q = start_drop(p, marker, 0, marker.y, marker.y - 112)
                    self.assertEqual(point(q, PLAYER), (marker.x, 680))
                    for tick, xy in enumerate(((6528, 672), (6528, 659), (6528, 646), (6532, 642))):
                        update(q, True, tick == 0)
                        self.assertEqual(point(q, PLAYER), xy)
                    self.assertEqual(q.byte(PLAYER + 2), 6)

                if variant not in (0, 3):
                    continue

                # One draw request at the new camera position enables the
                # upper row on the next physics visit.
                y, distance = (423, 8) if variant == 0 else (1471, 24)
                p.put(0x1E60, y - 112, 2)
                visit(p, CLOCK[variant] + RISE[variant] + 215)
                for side, contact in ((-1, 0xC2), (1, 0x81), (0, 0)):
                    q = start_drop(p, marker, side * distance, y, y - 112)
                    self.assertEqual(point(q, PLAYER), (marker.x + side * (distance - 1), y))
                    self.assertEqual(q.byte(PLAYER + 0x2C), contact)
                    update(q, True, True)
                    self.assertEqual(q.byte(PLAYER + 2), 16 if side else 8)
                    for _ in range(6):
                        update(q, True, False)
                    self.assertEqual(point(q, PLAYER)[1], y - 5 if side else y + 9)
                    self.assertEqual(q.byte(PLAYER + 0x2C), 0)


if __name__ == "__main__":
    unittest.main()
