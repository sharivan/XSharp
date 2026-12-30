"""X2 USA fortress replacement combat and recovery probes."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_layouts import GAMES, pointer_rows
from native_probe import Probe
import native_placements as placements
import native_map_programs as maps
from test_x2_bank01_buster import SHOT
from test_x2_bank01_pickups import foreground
from test_x2_bank29_hologram import text_states
from test_x2_bank29_violen import FIRST, center_buster
from test_x2_boss_victory import clear_queues
from test_x2_water import launch


def fortress_room(image, parts):
    """Use the original last-room floor. The test supplies the event location and inventory."""
    p = foreground(image, 5)
    row = pointer_rows(image, GAMES["X2"])[5]
    p.put(0x09C5, row[3], 3)
    p.put(0x09C8, row[8], 3)
    p.put(0x1FEC, row[3] >> 16)
    p.d = FIRST
    e = placements.decode_directory(image, placements.DIRECTORIES["X2"])[5][2][47]
    if (e.address, e.kind, e.selector, e.parameter, e.x, e.y) != (0x29E704, 3, 8, 0, 3704, 392):
        raise ValueError("Unexpected fortress event")
    launch(p, FIRST, e)
    p.put(0x1FAE, 4)
    for a, v in ((0x09DD, 3648), (0x09E0, 440), (0x1E5D, 3584), (0x1E60, 272), (0x09D6, 0x634B)):
        p.put(a, v, 2)
    for i in range(3):
        p.put(0x1FD6 + i, (0x80 if parts >> i & 1 else 0) | (i + 1))
    for a, v in ((0x0A03, 4), (0x09FF, 16), (0x1FD1, 16), (0x1F39, 1)):
        p.put(a, v)
    return p


def fortress_tick(p, t, *, player=False):
    """Visit the pools, acknowledging the loader after the actor scan.

    The caller controls whether the player runs. The two audio calls are external.
    Suspended text status is supplied at the boundary between ticks.
    """
    p.d = 0
    clear_queues(p)
    p.put(0x1F38, 0)
    p.put(0xA5, 0)
    p.put(0x09CB, t & 255)
    hooks = {0x8457: lambda c: None, 0x849D: lambda c: None}
    if not player:
        hooks[0x089428] = lambda c: None
    p.run(0xCE8C, stop={0xCF10}, limit=40000, hooks=hooks)
    trace = list(p.trace)
    if p.byte(0x40):
        p.put(0x40, 0)
    p.run(0xCF2F, stop={0xCF3C}, limit=28000)
    trace.extend(p.trace)
    return trace


def fortress_scene(image, parts, end, *, player_from=None):
    """Hold Start in a separate ROM text worker and feed back status after each small scan."""
    p = fortress_room(image, parts)
    if player_from is not None:
        p.put(0x09D8, 1)
        p.put(0x09D9, 2)
        p.put(0x09E6, 0x81)
        p.put(0x09F8, 0xA153, 2)
        p.put(0x0A09, 0x9609, 2)
    timeline = None
    for t in range(1, end + 1):
        trace = fortress_tick(p, t, player=player_from is not None and t >= player_from)
        task = None
        if 0xEA07 in trace:
            selector = next(p.byte(a + 6) for a in range(0x1818, 0x1D18, 32)
                            if p.byte(a) and p.byte(a + 10) == 0x2A)
            timeline = text_states(image, selector, t, 1)
            task = selector, len(timeline)
        if timeline:
            for a, value in zip((0x60, 0x1F50, 0x1F51), timeline.popleft()):
                p.put(a, value)
        yield t, p, trace, task
        if not p.byte(FIRST):
            break


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank29Fortress(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_ground_camera_and_loader_gates(self):
        for ground, camera, mode, expected in (
                (0, 3584, 0, False), (4, 3583, 0, False), (4, 3585, 0, False),
                (4, 3584, 0, True), (4, 3584, 16, True)):
            p = self.probe(FIRST)
            p.put(FIRST + 2, 2)
            p.put(0x09FF, 16)
            p.put(0x0A03, ground)
            p.put(0x0A7D, mode)
            p.put(0x1E5D, camera, 2)
            p.run(0x29BA44)
            self.assertEqual((p.byte(FIRST + 2), p.byte(0x1F18), p.byte(0x40), p.m, p.ix),
                             (4, 4, 1, 8, 8) if expected else (2, 0, 0, 8, 8))
            if expected:
                self.assertLess(p.trace.index(0x08DCDD), p.trace.index(0x08DD20))
                self.assertEqual((p.byte(0x0A7B), p.byte(0x0A7D)), (0, 48) if mode else (0xBA, 0))

        for loader, cursor, gate in ((1, 0, 1), (0, 8, 1), (0, 0, 1), (0, 0, 0)):
            p = self.probe(FIRST)
            p.put(FIRST + 2, 4)
            p.put(0x40, loader)
            p.put(0x1F38, cursor)
            p.put(0x1F39, gate)
            p.run(0x29BB08, stop={0x29BB21})
            self.assertEqual((p.pc, p.byte(FIRST + 2), p.byte(0xA3)),
                             (0x29BB07, 4, 0) if loader or cursor else (0x29BB21, 6, 4))
            self.assertEqual(0x29BB0D in p.trace, not loader)

    def test_opening_unchecked_writes_after_small_pool_end(self):
        for free in (0, 1, 2):
            p = self.probe(FIRST)
            p.put(0x09DD, 3648, 2)
            for a in range(0x1818, 0x1D18 - 32 * free, 32):
                p.put(a + 1, 1)
            p.run(0x29BA44, limit=2500)
            self.assertEqual(p.byte(FIRST + 2), 2)
            self.assertEqual([v for a, v in p.writes if a & 65535 == 0x1D18],
                             list(range(1, 3 - free)))
            if free < 2:
                self.assertEqual((p.word(0x1D22), p.word(0x1D1D), p.word(0x1D20)), (0x0C3F, 3824, 416))
            if free:
                self.assertEqual(p.word(0x1D18 - free * 32 + 5), 3584)

    def test_meter_setup_gate(self):
        for gate in (0, 1):
            p = self.probe(FIRST)
            p.put(0x1F39, gate)
            p.put(0x1F4F, 0xAA)
            calls = []
            p.run(0x29BC7C, hooks={a: lambda c, a=a: calls.append((a, c.a & 255)) for a in (0x8457, 0x849D)})
            self.assertEqual(calls, [(0x849D, 0x63)] + [(0x8457, 0x21)] * gate)
            self.assertEqual((p.word(0x1F1F), p.word(FIRST + 2), p.byte(FIRST + 0x33), p.byte(0x1F4F)),
                             (FIRST, 10, 60, 0 if gate else 0xAA))

    def test_missing_parts_original_floor_to_first_choice(self):
        d = FIRST
        contacts, tasks, meter = [], [], []
        for t, p, trace, task in fortress_scene(self.image, 0, 929):
            if task:
                tasks.append((t, *task))
            if t == 1:
                self.assertEqual(p.word(d + 10), 0x68)
            if t == 2:
                self.assertEqual([(p.word(s + 10), p.word(s + 5)) for s in (0x1818, 0x1838)],
                                 [(0x0C3F, 3584), (0x0C3F, 3824)])
            if 204 <= t <= 383 and p.byte(d + 3) in (6, 8):
                contacts.append((t, p.word(d + 8), p.byte(d + 0x33)))
            if t == 384:
                self.assertEqual((p.byte(d + 1), p.byte(d + 3), p.byte(0x1F3F)), (0, 10, 128))
            if 694 <= t <= 696:
                self.assertEqual((p.byte(0x1F3F), p.byte(d + 3)), [(128, 10), (0, 10), (0, 12)][t - 694])
            if t == 797:
                self.assertIn(0x29BC7C, trace)
                self.assertEqual((p.word(0x1F1F), p.byte(d + 0x33)), (d, 60))
            if 0x29BCC5 in trace:
                meter.append((t, p.byte(d + 0x27)))
            if t in (921, 922):
                self.assertEqual((p.byte(d + 1), p.byte(d + 3), p.byte(d + 0x27), p.byte(0x0A7B)),
                                 (2, 0, 160, 128) if t == 921 else (2, 2, 32, 128))
                if t == 921:
                    for weapon, hp, mode, action, remain in (
                            (0, 32, 2, 10, 32), (1, 32, 2, 0, 159), (14, 32, 2, 0, 158),
                            (1, 3, 2, 0, 130), (1, 2, 8, 0, 1), (1, 1, 8, 0, 1)):
                        c = deepcopy(p)
                        center_buster(c, d, hp)
                        c.put(SHOT + 10, weapon)
                        path = fortress_tick(c, t + 1)
                        self.assertIn(0x08DA9B, path)
                        self.assertEqual((c.byte(d + 1), c.byte(d + 2), c.byte(d + 0x27)),
                                         (mode, action, remain))
                        self.assertEqual(c.byte(d + 0x35), 59 if mode == 2 and weapon else 0)
                        self.assertEqual(c.byte(d + 0x3A), int(weapon != 0))
                        if mode == 8:
                            self.assertEqual((c.byte(0x1F1D), c.byte(d + 3)), (1, 0))
        self.assertEqual(contacts, [(t, 441, (6 - i) & 255) for i, t in
                                    enumerate((240, 270, 295, 317, 336, 353, 369, 383))])
        self.assertEqual(tasks, [(475, 0x31, 171)])
        self.assertEqual(meter, [(857 + i * 2, 129 + i) for i in range(32)])
        self.assertEqual((t, p.byte(d + 2), p.byte(d + 3)), (929, 4, 0))

    def test_first_choice_to_next_idle_visits_with_sealed_walls(self):
        for _, state, _, _ in fortress_scene(self.image, 0, 921):
            pass
        d = FIRST
        for dx, dy, choice, end, x, fraction, velocity, pose in (
                (-20, -1, 6, 975, 3642, 248, -2072, 18),
                (-65, 0, 2, 971, 3760, 0, -4224, 9),
                (-127, 0, 4, 1023, 3760, 0, -4224, 8),
                (-23, 50, 8, 983, 3760, 0, -4224, 29),
                (-90, 40, 8, 1021, 3700, 240, -1568, 29)):
            with self.subTest(dx=dx, dy=dy):
                p = deepcopy(state)
                p.put(0x09DD, 3760 + dx, 2)
                p.put(0x09E0, 441 - dy, 2)
                p.put(0x0A62, 255)  # Probe the rush without moving X into custody.
                for t in range(922, end + 1):
                    fortress_tick(p, t)
                    if t == 928:
                        self.assertEqual(p.byte(d + 0x33), 1)
                    if 929 <= t < end:
                        self.assertEqual(p.byte(d + 2), choice)
                self.assertEqual((p.byte(d + 2), p.word(d + 5), p.byte(d + 4), p.word(d + 8),
                                  p.word(d + 0x1A), p.byte(d + 0x17) & 127),
                                 (0, x, fraction, 441, velocity & 65535, pose))

    def test_idle_countdown_alignment_and_low_byte_distance(self):
        d = FIRST
        for dy, dx, expected in (
                (-1, 47, (6, 0)), (39, 48, (2, 0)), (39, -95, (2, 0)), (39, 96, (4, 0)),
                (40, -31, (8, 6)), (40, 32, (8, 0)), (41, 287, (8, 6)), (41, -288, (8, 0)),
                (0, -256, (6, 0)), (0, 0, (6, 0))):
            p = self.probe(d)
            for a, v in ((d + 5, 3704), (d + 8, 441), (0x09DD, 3704 + dx), (0x09E0, 441 - dy)):
                p.put(a, v, 2)
            p.put(d + 3, 2)
            p.put(d + 0x33, 1)
            p.run(0x29BD8B, stop={0x29BE17})
            self.assertEqual((p.byte(d + 2), p.byte(d + 3)), expected)
            self.assertEqual((p.word(d + 0x20), p.byte(d + 0x11) & 64), (0xDC7F, 64 if dx > 0 else 0))
        for tick, signal, ground, special in (
                (31, 1, 4, False), (32, 0, 4, False), (32, 1, 0, False),
                (32, 1, 4, True), (0, 128, 4, True)):
            p = self.probe(d)
            p.put(0x09CC, tick)
            p.put(0x0A0D, signal)
            p.put(0x0A03, ground)
            p.put(0x7FCD90, 9)
            p.run(0x29BD8B, stop={0x29BE17})
            self.assertEqual((p.byte(d + 2), p.byte(d + 3), p.byte(d + 0x33), p.byte(0x7FCD90)),
                             (10, 0, 8, 0) if special else (0, 2, 7, 0))

    def test_receiver_row_selection_and_reflection_during_carry(self):
        d = FIRST
        for player_hp, action, clock, want in (
                (16, 0, 0, (26, 10, 32, 4)), (16, 0, 1, (5, 0, 160, 8)),
                (16, 10, 1, (0, 10, 32, 4)), (0, 0, 0, (26, 0, 32, 2)),
                (128, 0, 0, (26, 10, 32, 4))):
            p = self.probe(d)
            for a, v in ((d + 5, 3760), (d + 8, 441), (d + 0x20, 0xDC7F),
                         (0x1E5D, 3584), (0x1E60, 272)):
                p.put(a, v, 2)
            center_buster(p, d, 32)
            p.put(0x09FF, player_hp)
            p.put(d + 0x0E, 0x81)
            p.put(d + 0x35, clock)
            p.put(d + 2, action)
            p.put(d + 0x11, 0x40)
            p.put(d + 0x3B, int(not action))
            p.put(0x7FCD90, 1)
            p.put(0x0A08, 8)
            p.d = 0
            p.run(0xCE8C, stop={0xD1C1}, hooks={0x089428: lambda c: None}, limit=10000)
            p.d = d
            p.run(0x29BCF7, stop={0x29BD4D})
            self.assertEqual((p.byte(d + 0x28), p.byte(d + 2), p.byte(d + 0x27), p.byte(SHOT + 1)), want)
            self.assertEqual((p.byte(d + 0x30), p.byte(d + 0x35)), (int(player_hp == 0), 0))
            if want[1] == 10:
                self.assertIn(0x08DB99, p.trace)
                self.assertEqual((p.byte(d + 0x11), p.byte(0x7FCD90), p.byte(d + 3)), (0, 0, 0))
                self.assertEqual(0x08DC3C in p.trace, not action)
                self.assertEqual((p.byte(d + 0x3B), p.byte(0x0A08)), (0, 8) if action else (1, 0))

    def test_recovery_palette_and_final_restore(self):
        d = FIRST
        for action, timer, clock, result in (
                (0, 0, 2, 0x47), (2, 2, 2, 0x47), (0, 2, 1, 0x4B),
                (0, 2, 2, 0x41), (0, 1, 2, 0x4B), (2, 1, 2, 0x4B)):
            p = self.probe(d)
            for a, v in ((d + 2, action), (d + 0x11, 0x47), (d + 0x34, 10), (d + 0x35, timer), (0x09CC, clock)):
                p.put(a, v)
            p.run(0x29C59F)
            self.assertEqual((p.byte(d + 0x11), p.byte(d + 0x35)), (result, max(0, timer - 1)))

    def test_capture_edges_against_standing_player(self):
        d = FIRST
        for sign in (-1, 1):
            for dx, dy, hit in ((12, 0, False), (13, 0, True), (47, 0, True), (48, 0, False),
                                (30, -11, False), (30, -10, True), (30, 40, True), (30, 41, False)):
                p = self.probe(d)
                p.put(d + 0x11, 64 if sign > 0 else 0)
                for a, v in ((d + 5, 3704), (d + 8, 441), (0x09F8, 0xA153),
                             (0x09DD, 3704 + dx * sign), (0x09E0, 441 + dy)):
                    p.put(a, v, 2)
                p.run(0x29BF3E, stop={0x29BF66})
                self.assertEqual((p.word(d + 0x20), p.byte(d + 0x3B), p.byte(0x0A7B), p.ix),
                                 (0xDC89, int(hit), 0x96 if hit else 0, 8))

    def test_dash_releases_on_edited_wall_after_attachment(self):
        d = FIRST
        # Let the two small actors finish the actual stage 05 wall changes.
        for _, source, _, _ in fortress_scene(self.image, 0, 18):
            pass
        for sign in (-1, 1):
            for immune, armor in ((True, 0), (False, 0), (False, 4)):
                p = deepcopy(source)
                p.d = d
                p.put(d + 1, 2)
                p.put(d + 2, 6)
                p.put(d + 3, 0)
                p.put(0x1FD0, armor)
                p.put(0x0A62, int(immune))
                for a, v in ((d + 5, 3704), (d + 8, 441), (0x09DD, 3704 + sign * 30), (0x09F8, 0xA153)):
                    p.put(a, v, 2)
                p.run(0x29BEDB, stop={0x29BF1C})
                self.assertEqual((p.word(d + 0x1A), p.word(d + 0x1C), p.word(d + 0x1E), p.byte(d + 0x3B)),
                                 (sign * 896 & 65535, 0, 0x3800, 0))
                p.put(d + 0x0F, 0x80)
                p.run(0x29BEDB, stop={0x29BF35})
                self.assertEqual(p.byte(d + 3), 4)
                for t in range(1, 17):
                    p.run(0x29BEDB, limit=2000)
                    if t == 1:
                        self.assertEqual((p.byte(d + 0x3B), p.byte(d + 0x2B)), (int(not immune), 4))
                        self.assertEqual(0x08D865 in p.trace, not immune)
                        if not immune:
                            self.assertEqual((p.word(0x09DD), p.word(0x09E0), p.byte(0x0A41) & 64),
                                             (p.word(d + 5) + sign * 32, 451, 64 if sign < 0 else 0))
                            # Suppress further overlap checks while the carry latch remains set.
                            p.put(0x0A62, 1)
                    if 0x29BFA0 in p.trace:
                        break
                self.assertEqual((t, p.word(d + 5), p.byte(d + 0x2B)),
                                 (13, 3642, 6) if sign < 0 else (15, 3781, 5))
                self.assertLess(p.trace.index(0x29C571), p.trace.index(0x08CD5E))
                self.assertEqual((p.byte(d + 0x3B), p.word(d + 2), p.byte(0x7FCD90)), (0, 0, 0))
                if immune:
                    self.assertEqual((p.byte(0x09FF), p.byte(0x09FE)), (16, 0))
                else:
                    self.assertEqual((p.word(0x09DD), p.word(0x09E0)), (3606 if sign < 0 else 3814, 451))
                    self.assertLess(p.trace.index(0x08DC3C), p.trace.index(0x08DBE4))
                    self.assertEqual((p.byte(0x09FF), p.byte(0x09FE)), (140 if armor else 139, 5))

    def test_action_eight_stops_before_motion_or_on_wall(self):
        d = FIRST
        for _, source, _, _ in fortress_scene(self.image, 0, 18):
            pass
        for sign in (-1, 1):
            for dx in (31, 32):
                p = deepcopy(source)
                p.d = d
                p.put(d + 2, 8)
                p.put(d + 3, 0)
                p.put(d + 5, 3704, 2)
                p.put(d + 8, 441, 2)
                p.put(0x09DD, 3704 + dx * sign, 2)
                p.run(0x29BFA8, stop={0x29BF1C})
                p.put(d + 3, 4)
                p.put(d + 0x20, 0xDC89, 2)
                p.run(0x29BFA8, limit=2000)
                self.assertEqual(0x08CD5E in p.trace, dx == 32)
                self.assertEqual(p.byte(d + 3), 6 if dx == 31 else 4)
                if dx == 32:
                    p.put(0x09DD, 3704 + sign * 144, 2)
                    for _ in range(16):
                        p.run(0x29BFA8, limit=2000)
                        if p.byte(d + 3) == 6:
                            break
                    self.assertTrue(p.byte(d + 0x2B) & 3)
                self.assertEqual((p.byte(d + 3), p.byte(0x7FCD90)), (6, 0))

    def test_single_terrain_change_even_when_small_pool_is_full(self):
        d = FIRST
        programs = maps.directory(self.image, "X2")[1][5][2][8:10]
        self.assertEqual(programs, [0x04E3E4, 0x04E41B])
        expected = []
        for entry in programs:
            layer, _, strips = maps.program(self.image, entry)
            self.assertEqual(layer, 1)
            _, grid = maps.fixture(self.image, "X2", 5, layer)
            expected.extend(maps.project(self.image, "X2", layer, strips, grid, (0, 0)))
        self.assertEqual(len(expected), 82)
        for full in (False, True):
            p = fortress_room(self.image, 0)
            if full:
                for a in range(0x1818, 0x1D18, 32):
                    p.put(a, 1)
            p.put(d + 0x0F, 0x40)
            p.run(0x29BFEC, limit=12000)
            self.assertEqual((p.byte(d + 3), p.byte(0x7FCD91)), (8, 1))
            self.assertEqual((p.trace.count(0x2AA800), p.trace.count(0x08DFB2)), (2, 2))
            self.assertEqual([(a, v) for a, v in p.writes if 0x7E2800 <= a < 0x7EA600], expected)
            self.assertEqual((p.word(0x1822), p.word(0x1D18)), (0, 0) if full else (0x063F, 0))
            p.put(d + 0x0F, 0x40)
            p.run(0x29BFEC, limit=2000)
            self.assertEqual((p.trace.count(0x2AA800), p.trace.count(0x08DFB2), p.trace.count(0x29C60D)),
                             (0, 1, 0))
