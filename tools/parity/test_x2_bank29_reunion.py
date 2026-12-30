"""X2 USA Zero full inventory and post-fight scene probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_map_programs as maps
from native_probe import Probe
from test_x2_bank01_buster import SHOT
from test_x2_bank29_fortress import fortress_room, fortress_scene, fortress_tick
from test_x2_bank29_violen import FIRST, PLAYER, center_buster


def map_writes(image, number, origin=(0, 0)):
    address = maps.directory(image, "X2")[1][5][2][number]
    layer, _, strips = maps.program(image, address)
    if layer != 1:
        raise ValueError("Expected a foreground program")
    _, grid = maps.fixture(image, "X2", 5, layer)
    return maps.project(image, "X2", layer, strips, grid, origin)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank29Reunion(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_player_entry_uses_stored_ground_then_waits_for_support(self):
        for ground in (False, True):
            p = self.probe(PLAYER)
            p.put(PLAYER + 2, 0x3A)
            p.put(PLAYER + 0x5E, 4 if ground else 0)
            p.run(0x08B634)
            self.assertEqual((p.byte(0x0A47), p.byte(0x09DB)), (0x49, 4 if ground else 2))
            if not ground:
                self.assertIn(0x08BE74, p.trace)
                p.run(0x08B634)
                self.assertIn(0x00D919, p.trace)
                self.assertEqual(p.byte(0x09DB), 2)
                p.put(PLAYER + 0x5E, 4)
                p.run(0x08B634)
                self.assertEqual(p.byte(0x09DB), 4)

    def test_camera_target_accepts_adjacent_pixels_without_snapping(self):
        for dx, ticks, x, fraction in (
                (-16, 12, 3632, 40), (-2, 2, 3631, 120), (-1, 1, 3631, 0),
                (0, 1, 3632, 0), (1, 1, 3633, 0), (2, 2, 3632, 136),
                (16, 11, 3633, 80), (103, 70, 3633, 168)):
            p = self.probe(PLAYER)
            p.put(0x1E5D, 3584, 2)
            p.put(0x09DD, 3632 + dx, 2)
            p.put(0x09DA, 0x3A)
            p.put(0x09DB, 4)
            p.run(0x08B634)
            self.assertEqual((p.byte(0x09DB), p.word(0x09F2), p.byte(0x0A41)),
                             (6, 376, 64) if dx < 0 else (6, 65536 - 376, 0))
            for step in range(1, ticks + 1):
                p.run(0x08B634)
                self.assertEqual(p.byte(0x09DB), 8 if step == ticks else 6)
            self.assertEqual((p.word(0x09DD), p.byte(0x09DC), p.byte(0x0A41)), (x, fraction, 64))
            p.run(0x08B634)
            self.assertEqual(p.trace, [0x08B634, 0x08B636, 0x08B6C6])

    def test_three_small_effects_and_unchecked_caller_on_exhaustion(self):
        d = FIRST
        for pc, marker, timer in ((0x29C0FC, 0x0510, 20), (0x29C14B, 0x0510, 20), (0x29C174, 0x0611, 48)):
            for full in (False, True):
                p = fortress_room(self.image, 7)
                if full:
                    for a in range(0x1818, 0x1D18, 32):
                        p.put(a, 1)
                p.put(d + 0x33, 1)
                p.run(pc, hooks={0x849D: lambda c: None}, limit=2500)
                self.assertEqual((p.byte(d + 0x33), p.word(0x1822)), (timer, 0 if full else 0x043F))
                self.assertEqual((p.word(0x181A), p.word(0x1D1A)), (0, marker) if full else (marker, 0))
                if pc == 0x29C0FC:
                    self.assertEqual([(a, v) for a, v in p.writes if 0x7E2800 <= a < 0x7EA600],
                                     map_writes(self.image, 13, (3584, 416)))
                    self.assertEqual(p.word(0x20), 0xE4A3)

    def test_scene_relocation_and_bounded_fragment_prefix(self):
        d = FIRST
        for free in (0, 1, 4, 9):
            p = self.probe(d)
            end = 0x1818 + 32 * free
            for a in range(end, 0x1D18, 32):
                p.put(a, 1)
            p.put(d + 5, 3760, 2)
            p.put(d + 8, 441, 2)
            p.put(d + 0x33, 1)
            p.run(0x29C19D, limit=5000)
            self.assertEqual(p.trace.count(0x2AD034), 8)
            self.assertLess(p.trace.index(0x08E0F0), p.trace.index(0x2AD034))
            self.assertEqual([(p.word(a + 10), p.word(a + 5), p.word(a + 8)) for a in range(0x1818, end, 32)],
                             [(word, 3760, 441) for word in ([0x0502] + [0xB737 + i * 256 for i in range(8)])[:free]])
            self.assertEqual((p.word(d + 5), p.word(d + 8), p.word(d + 0x1A), p.word(d + 0x1C)),
                             (3520, 442, 896, 0))
            self.assertEqual((p.byte(d + 2), p.byte(d + 0x33), p.word(0x1D18)), (8, 60, 0))
        for gate in (0, 1):
            p = self.probe(d)
            p.put(d + 0x33, 1)
            p.put(0x1F39, gate)
            for a in range(0x1818, 0x1D18, 32):
                p.put(a, 1)
            calls = []
            p.run(0x29C1F6, hooks={0x8457: lambda c: calls.append(c.a & 255)}, limit=2000)
            self.assertEqual(calls, [0x21] * gate)
            self.assertEqual((p.word(0x1D36), p.byte(d + 2), p.byte(0x7FCD90)), (d, 10, 1))
            self.assertEqual([v for a, v in p.writes if a & 65535 == 0x1D36], [d & 255] * 2)

    def test_shared_break_programs_and_late_relative_wall(self):
        d = FIRST
        for prior in (0, 1):
            p = fortress_room(self.image, 7)
            p.put(0x7FCD91, prior)
            p.put(d + 0x27, prior)
            p.put(d + 0x0F, 64)
            p.run(0x29C321, limit=10000)
            expected = ([] if prior else map_writes(self.image, 9)) + map_writes(self.image, 11)
            self.assertEqual(len(expected), 26 if prior else 74)
            self.assertEqual([(a, v) for a, v in p.writes if 0x7E2800 <= a < 0x7EA600], expected)
            self.assertEqual((p.byte(0x7FCD91), p.byte(d + 0x27), p.byte(d + 0x33)), (prior, (prior - 1) & 255, 60))
            self.assertEqual(0x29C60D in p.trace, not prior)
            self.assertEqual(p.trace.count(0x08DFB2), 1)
            p.put(0x09CC, 7)
            p.put(d + 0x33, 0)
            p.run(0x29C358, limit=2500)
            self.assertEqual([(a, v) for a, v in p.writes if 0x7E2800 <= a < 0x7EA600],
                             map_writes(self.image, 13, (3824, 416)))
            self.assertEqual(tuple(p.word(a) for a in (0, 2, 4, 6)), (0xFFC0, 38, 32, 20))
            self.assertEqual((p.byte(8), p.byte(d + 0x33)), (7, 255))

    def test_postfight_wait_and_rightward_start(self):
        d = FIRST
        for ground, x, action in ((0, 3760, 4), (4, 3775, 6), (4, 3776, 8), (4, 3777, 8)):
            p = self.probe(d)
            p.put(d + 2, 4)
            p.put(d + 5, x, 2)
            p.put(0x0A03, ground)
            p.run(0x29C440)
            self.assertEqual((p.byte(d + 2), p.byte(0x0A7B)), (action, 0xBA if ground else 0))
            if action == 6:
                self.assertEqual((p.word(d + 0x1A), p.byte(0x7FCD90)), (1408, 1))
            elif action == 8:
                self.assertEqual((p.byte(d + 0x33), p.byte(0x7FCD90)), (30, 0))
        p = self.probe(d)
        p.put(d + 2, 8)
        p.put(d + 0x33, 1)
        p.put(0x09DB, 6)
        for _ in range(3):
            p.run(0x29C4B8)
            self.assertEqual((p.byte(d + 2), p.byte(d + 0x33)), (8, 1))
        p.put(0x09DB, 8)
        p.run(0x29C4B8)
        self.assertEqual(p.byte(d + 2), 10)

    def check_scene(self, complete):
        """Execute the player from the first control request, through the release scan."""
        d = FIRST
        actions, tasks, breaks, bursts, exit_checks = [], [], [], [], []
        previous = None
        end = 2112 if complete else 1937
        for t, p, trace, task in fortress_scene(self.image, 7 if complete else 0, end, player_from=4):
            if t == 3:
                self.assertEqual(p.byte(0x0A7B), 0xBA)
            if t == 4:
                self.assertEqual(p.word(0x09DA), 0x043A)
            if t == 16:
                self.assertEqual((p.word(0x09DA), p.word(0x09DD)), (0x083A, 3633))
            # Sigma's $2E/$08 slot stays on the floor until the scene
            # pool has cleared the text flag. Its rise begins 11 visits later.
            departure = 1321 if complete else 696
            actor = 0x1318
            if 385 <= t < departure + 39:
                self.assertEqual((p.byte(actor), p.word(actor + 10)), (1, 0x082E))
            if departure - 1 <= t <= departure + 10:
                self.assertEqual(p.word(actor + 8), 431)
                self.assertEqual(p.byte(0x1F3F), 0)
            if t == departure:
                self.assertEqual((p.byte(actor + 2), p.word(actor + 28)), (8, 1024))
            if t == departure + 11:
                self.assertEqual((p.word(actor + 8), p.word(actor + 28)), (427, 1088))
            if t == departure + 39:
                self.assertEqual((p.byte(actor), p.word(actor + 8)), (0, 206))
            if t == 921 and not complete:
                # Isolate the last point of damage, using a real weapon launch on visit 922.
                center_buster(p, d, 2)
                p.put(SHOT + 10, 1)
            if t == 922 and not complete:
                self.assertIn(0x29BD52, trace)
                self.assertEqual((p.byte(d + 0x27), p.byte(0x1F1D)), (1, 1))
            if not complete and t in (984, 985, 986, 1020, 1055, 1056):
                if t == 984:
                    self.assertEqual(p.byte(0x0A7B), 0xBA)
                if t == 985:
                    self.assertEqual(p.word(0x09DA), 0x043A)
                if t in (986, 1020, 1055):
                    self.assertEqual((p.word(0x09DA), p.word(0x09DD)), (0x063A, {986: 3735, 1020: 3685, 1055: 3633}[t]))
                if t in (1020, 1055):
                    self.assertEqual((p.byte(d + 2), p.byte(d + 0x33)), (8, 1))
                if t == 1056:
                    self.assertLess(trace.index(0x08B6B4), trace.index(0x29C4BE))
                    self.assertEqual((p.word(0x09DA), p.word(0x09DD), p.byte(d + 2)), (0x083A, 3633, 10))
            if p.byte(d + 1) in (6, 8) and p.byte(d + 2) != previous:
                self.assertEqual(p.byte(d + 1), 6 if complete else 8)
                previous = p.byte(d + 2)
                actions.append((t, previous))
            if task:
                tasks.append((t, *task))
            if 0x29C325 in trace:
                breaks.append((t, p.byte(d + 0x27), trace.count(0x2AA800)))
            if 0x29C37B in trace:
                bursts.append((t, 0x08E12B in trace))
            if 0x29C3D0 in trace:
                exit_checks.append((t, p.word(d + 5)))
            if 0x29C3D8 in trace:
                self.assertLess(trace.index(0x08DD02), trace.index(0x29C3DC))
                self.assertLess(trace.index(0x29C3DC), trace.index(0x29C3E0))
        self.assertEqual((t, p.byte(d), p.word(0x09DA), p.byte(0x0A7B)), (end, 0, 0x083A, 0x80))
        self.assertEqual((p.byte(0x1F1D), p.byte(0x1F4F), p.byte(0x7FCD90), p.word(0x1F1F)), (0, 0, 0, 0))
        self.assertEqual((len(exit_checks), exit_checks[-2:]), (43, [(end - 1, 3901), (end, 3905)]))
        self.assertEqual(actions, list(zip(
            (384, 696, 716, 736, 784, 844, 895, 1381, 1441, 1761, 1777, 1807, 1819, 1880, 2069)
            if complete else
            (922, 923, 983, 984, 990, 1056, 1057, 1078, 1112, 1152, 1580, 1602, 1632, 1644, 1705, 1894),
            range(0, 32, 2))))
        self.assertEqual(tasks, [(475, 49, 171), (986, 50, 285), (1532, 51, 179), (1971, 20, 48)]
                         if complete else [(475, 49, 171), (1243, 52, 287), (1796, 20, 48)])
        hit = 1819 if complete else 1644
        self.assertEqual(breaks, [(hit, 255 if complete else 0, 2)])
        self.assertEqual(bursts, [(i, i % 8 == 0) for i in range(hit + 1, hit + 62)])
        trace = fortress_tick(p, end + 1, player=True)
        self.assertNotIn(0x29BA44, trace)
        self.assertEqual((p.word(0x09DA), p.byte(0x0A7B)), (0x0200, 0))

    def test_full_parts_reunion_and_release(self):
        self.check_scene(True)

    def test_one_point_handoff_and_release(self):
        self.check_scene(False)
