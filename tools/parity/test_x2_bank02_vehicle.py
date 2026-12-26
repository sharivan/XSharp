"""X2 USA single ride vehicle control probes."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_placements as placements
from native_probe import Probe
from test_x2_bank01_pickups import foreground


VEHICLE = 0x0CC8
REQUEST = 0x1818


def placed(image):
    """Stage seven type-one ID $35, mapped and dispatched through a free small slot."""
    events = placements.decode_directory(image, placements.DIRECTORIES["X2"])[7][2]
    base = foreground(image, 7)
    for event in events:
        if event.kind != 1 or event.selector != 0x35:
            continue
        p = deepcopy(base)
        p.put(REQUEST, 1)
        p.put(REQUEST + 10, event.selector | event.parameter << 8, 2)
        x, y = event.x, event.y
        for a, value in ((REQUEST + 5, x), (REQUEST + 8, y), (0x1E5D, x - 128), (0x1E60, y - 112),
                         (0x1E66, x - 128), (0x1E68, x + 1024), (0x09DD, x), (0x09E0, y),
                         (0x09FF, 16), (0x09F8, 0xA153)):
            p.put(a, value, 2)
        p.run(0x00D008)
        yield event, p


def dispatch(p, tick, held=0, pressed=0):
    p.put(0x09CC, tick)
    p.put(0x0A0E, held, 2)
    p.put(0x0A12, pressed, 2)
    for a in (0xE9, 0xEA, 0xA4, 0x09D3):
        p.put(a, 0)
    p.run(0x00CE92, stop={0x00CE9F}, limit=6000)


def position(p, v=VEHICLE):
    return tuple(p.word(v + i + 1) * 256 + p.byte(v + i) for i in (4, 7))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank02Vehicle(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=VEHICLE, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_two_real_placements_wait_for_the_second_idle_visit_to_board(self):
        v = VEHICLE
        vehicles = list(placed(self.image))
        self.assertEqual([(e.index, e.x, e.y, e.parameter) for e, _ in vehicles],
                         [(15, 824, 5520, 64), (68, 3544, 4944, 64)])
        for event, p in vehicles:
            self.assertIn(0x03F5E8, p.trace)
            self.assertEqual((p.byte(REQUEST), p.word(v), p.byte(v + 10)), (0, 1, 1))
            p.put(0x09DC, 0x9A)
            p.put(0x09DF, 0x7B)
            for tick in range(4):
                dispatch(p, tick)
                self.assertEqual((p.word(v + 5), p.word(v + 8)), (event.x, event.y + 3))
                self.assertEqual((p.byte(v + 1), p.byte(v + 2), p.byte(v + 3)),
                                 (2, 2 if tick >= 2 else 0, tick & 1))
                self.assertEqual((p.byte(0x0A41), p.word(0x09E0)),
                                 (64, event.y + 3) if tick >= 2 else (0, event.y))
                self.assertEqual((p.byte(0x09DC), p.byte(0x09DF)), (0x9A, 0x7B))
                self.assertEqual(p.trace.count(0x02A49F), {2: 2, 3: 1}.get(tick, 0))
                self.assertEqual(0x02A13E in p.trace, tick == 2)
            self.assertEqual((p.word(0x09F8), p.byte(v + 16)), (0xB2F8, 64))

    def test_delayed_previous_floor_and_air_terminal_speed_on_stage_seven(self):
        v = VEHICLE
        _, p = next(placed(self.image))
        checks = {
            # tick: action, x256, y256, upward word, previous contacts, new contacts
            22: (6, 217024, 1412502, 0x056A, 4, 0),
            44: (8, 230400, 1398202, 0xFFEA, 0, 0),
            65: (8, 243168, 1413448, 0xFAAA, 0, 0),
            66: (8, 243776, 1414878, 0xFA80, 0, 0),
            69: (8, 245600, 1418014, 0xFA80, 0, 4),
            70: (4, 246176, 1418270, 0, 4, 4),
        }
        for tick in range(71):
            dispatch(p, tick, pressed=0x8000 if tick == 22 else 0)
            if tick in checks:
                self.assertEqual((p.byte(v + 2), *position(p), p.word(v + 28), p.byte(v + 25),
                                  p.byte(v + 43)), checks[tick])
            if tick == 66:
                self.assertIn(0x02A1FD, p.trace)
                self.assertEqual(position(p)[1] - checks[65][2], 1430)
            if tick == 70:
                self.assertLess(p.trace.index(0x02A1E0), p.trace.index(0x02A1F0))
                self.assertEqual((p.word(v + 26), p.word(v + 30)), (0x0240, 0x2000))

    def test_release_and_jump_share_the_previously_latched_input(self):
        v = VEHICLE
        _, base = next(placed(self.image))
        for tick in range(22):
            dispatch(base, tick)
        for held in (0, 0x0800):
            p = deepcopy(base)
            dispatch(p, 22, held, 0x8000)
            self.assertEqual((p.byte(v + 2), p.word(v + 28), p.byte(v + 58)), (6, 0x056A, 0x80))
            self.assertEqual((p.byte(v + 16), p.word(0x09DD), p.word(0x09F4)),
                             (2, 845, 0x0553) if held else (0x42, 847, 0))
            if held:
                self.assertLess(p.trace.index(0x02A77F), p.trace.index(0x02A67A))
            dispatch(p, 23, held, 0x4000)
            self.assertEqual((p.byte(v + 58), p.word(0x09DD)), (0, 845) if held else (0x40, 850))

    def test_turn_animation_changes_the_player_facing_before_the_vehicle(self):
        v = VEHICLE
        _, p = next(placed(self.image))
        for tick in range(72):
            dispatch(p, tick, held=0x0200 if tick >= 20 else 0)
            if tick >= 22:
                self.assertEqual(p.byte(v + 2), 10 if tick < 70 else 4)
                self.assertEqual(p.byte(v + 51), 64 if tick < 70 else 0)
                self.assertEqual(p.byte(0x0A41), 64 if tick < 46 else 0)
                self.assertEqual(0x02A258 in p.trace, 23 <= tick <= 70)
            if tick in (45, 46, 69):
                self.assertEqual(p.byte(v + 15), {45: 0, 46: 0x40, 69: 0xC0}[tick])
            if tick in (69, 70, 71):
                self.assertEqual((position(p)[0], p.word(v + 26)),
                                 {69: (231872, 136), 70: (232016, 0), 71: (231984, 65504)}[tick])

    def test_ascent_skips_integration_at_previous_ceiling_and_steps_before_negative_test(self):
        v = VEHICLE
        for ceiling in (False, True):
            for old in (63, 64, 65):
                for flags in (2, 66):
                    p = self.probe()
                    p.put(v + 2, 6)
                    p.put(v + 16, flags)
                    p.put(v + 19, 2)
                    p.put(v + 25, 8 if ceiling else 0)
                    p.put(v + 26, 320, 2)
                    p.put(v + 28, old, 2)
                    p.put(v + 30, 0x2020, 2)
                    p.put(v + 8, 128, 2)
                    p.run(0x02A18E)
                    fall = ceiling or old == 63
                    self.assertEqual(0x00D919 in p.trace, not ceiling)
                    self.assertEqual((p.word(v + 2), p.byte(v + 16), p.byte(v + 47)),
                                     (8 if fall else 262, flags & ~2 if fall else flags, 1))
                    dy = old if ceiling else old - 64
                    self.assertEqual((p.word(v + 28), p.word(v + 30)), (dy & 65535, 64))
                    self.assertEqual(position(p), (0, 32768) if ceiling else (320, 32768 - dy))

    def test_turn_friction_commits_displacement_before_zeroing_reversed_speed(self):
        v = VEHICLE
        for facing in (0, 64):
            for old in (-9, -8, -7, -1, 0, 1, 7, 8, 9):
                p = self.probe()
                p.put(v + 51, facing)
                p.put(v + 26, old, 2)
                p.put(v + 28, 80, 2)
                p.put(v + 30, 0x2030, 2)
                p.put(v + 5, 128, 2)
                p.put(v + 8, 128, 2)
                p.run(0x02A61E)
                moved = old + (-8 if facing else 8)
                stored = max(moved, 0) if facing else min(moved, 0)
                self.assertEqual(position(p), (32768 + moved, 32768 - 32))
                self.assertEqual((p.word(v + 26), p.word(v + 28), p.word(v + 30)),
                                 (stored & 65535, 32, 0x2030))
                self.assertEqual((p.trace.count(0x00D919), p.trace.count(0x00D93A)),
                                 (1, 0) if facing else (0, 1))

    def test_sync_copies_before_the_late_camera_clamp_and_preserves_fractions(self):
        v = VEHICLE
        for x in (111, 112, 113, 559, 560, 561):
            p = self.probe()
            p.put(0x1E66, 96, 2)
            p.put(0x1E68, 320, 2)
            p.put(v + 4, 0xAB)
            p.put(v + 5, x, 2)
            p.put(v + 8, 112, 2)
            p.put(v + 16, 0x40)
            p.put(v + 15, 0x40)
            p.put(v + 51, 0x40)
            p.put(v + 39, 0x87)
            p.put(v + 44, 3)
            p.put(v + 53, 3)
            p.put(0x09DC, 0x83)
            p.put(0x0A41, 0x40)
            p.run(0x02A0B1)
            self.assertLess(p.trace.index(0x02A48D), p.trace.index(0x02A643))
            self.assertEqual((p.word(0x09DD), p.byte(0x09DC), p.byte(0x0A41)), (x, 0x83, 0))
            self.assertEqual((p.word(v + 5), p.byte(v + 4)), (max(112, min(x, 560)), 0xAB))
            self.assertEqual((p.byte(v + 39), p.byte(v + 44), p.word(v + 53)), (7, 0, 0x0304))
            self.assertEqual((0x02A661 in p.trace, 0x02A675 in p.trace), (x >= 560, x < 112))

    def test_blink_parity_is_after_decrement_with_separate_rider_and_particle_gates(self):
        v = VEHICLE
        for mounted in (0, 0x40):
            for hp in (0x80, 0x81):
                for old in (0, 1, 2, 3, 100, 101, 102):
                    p = self.probe()
                    for a, value in ((v + 38, old), (v + 16, mounted), (v + 18, 4),
                                     (v + 48, 0x22), (0x09E6, 0x55), (0x09FF, hp)):
                        p.put(a, value)
                    p.run(0x02A0D3)
                    timer = max(0, old - 1)
                    restore = old == 1 and hp & 127
                    rider = 1 if restore else 0x55
                    if mounted and timer:
                        rider = 1 - (timer & 1)
                    self.assertEqual((p.byte(v + 38), p.byte(v + 48), p.byte(0x09E6)),
                                     (timer, 0 if restore else 0x22, rider))
                    writes = [b for a, b in p.writes if a & 65535 == 0x09E6]
                    self.assertEqual(writes, [1, 0] if mounted and timer & 1 else
                                     [1] if restore or mounted and timer else [])
                    self.assertEqual((0x00D859 in p.trace, 0x02A7C1 in p.trace),
                                     (not timer & 1, bool(timer & 1)))
                    self.assertEqual((p.trace.count(0x08CB42), p.byte(0x1822)), (2, 49) if old == 102 else (0, 0))


if __name__ == "__main__":
    unittest.main()
