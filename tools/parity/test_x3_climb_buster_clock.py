"""P04. A full Buster, its particles and the interrupted dash contact shape."""
from collections import Counter
import os
import unittest

from native_x3_catfish_scenes import CLIMB, load_scene, word
from native_x3_catfish_scheduler import TaskProbe
from test_x3_climb_orbit_clock import cycles
from x3_task_work import CameraTrace, asm

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3 and Catfish captures")
class ClimbBusterClock(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = load_scene(ROOT, CLIMB)
        cls.image = asm.load_game("X3")

    def begin(self, n, stop):
        p = TaskProbe(self.image, self.scene.sample(n - 1))
        pc = p.admit(self.scene.pad(n), word(self.scene.sample(n), 0x02FD))
        p.run(pc, stop=(stop,), limit=45000)
        p.trace = CameraTrace(p)
        return p

    def test_buster_packets_follow_the_animation_tick_and_precede_the_draw(self):
        for n, front, transfers, trails, submits in (
                (236, 283572, (6, 5), 5, 2), (238, 280090, (), 5, 1),
                (240, 226658, (5, 5), 6, 1), (241, 289470, (), 6, 1),
                (243, 219380, (5, 5), 6, 2)):
            with self.subTest(task=n):
                p = self.begin(n, 0x9987)
                p.run(0x9987, stop=(0x9C54,), limit=45000)
                t = p.trace
                clocks = cycles(t)
                self.assertEqual(front, sum(clocks))
                sweep = t.sweep(clocks)
                calls = Counter(c["Entry"] for c in sweep["Wrappers"]["Calls"])
                self.assertEqual((1, trails, 9, 2),
                                 (calls[0x018FA2], calls[0x0187B8], calls[0x02FD2B], calls[0x04F242]))
                self.assertLess(t.index(0x019063), t.index(0x018FF4))
                self.assertLess(t.index(0x018FF4), t.index(0x018FF8))
                self.assertEqual((1, submits), (t.count(0x04F606), t.count(0x04F5EB)))
                self.assertEqual(8 * len(transfers), p.byte(0xA4))
                self.assertEqual([size * 32 for size in transfers],
                                 [p.word(0x503 + 8 * i) for i in range(len(transfers))])

    def test_a_stored_shot_interruption_preserves_the_dash_rectangle_through_the_kick(self):
        for n in (196, 205, 214, 223, 230, 236, 241, 248, 290):
            with self.subTest(display=n):
                p = self.begin(n, 0x9987)
                if n not in (196, 290):
                    p.put(0x9F8, 0xB404, 2)
                p.run(0x9987, stop=(0x9C54,), limit=45000)
                self.assertEqual(n == 196, 0x04B666 in p.trace)
                self.assertEqual(n == 290, 0x04B653 in p.trace)
                self.assertEqual(0xB418 if n == 196 else 0xB404, p.word(0x9F8))
                self.assertEqual(0xB404 if n == 290 else 0xB418, word(self.scene.sample(n), 0x9F8))

    def test_the_weapon_lock_uses_the_live_shot_then_the_surviving_trails(self):
        for n, front in ((244, 293038), (248, 266260)):
            for count in (0, 1, 6):
                with self.subTest(task=n, trails=count):
                    p = self.begin(n, 0x9987)
                    p.put(0x0A82, count)
                    p.run(0x9987, stop=(0x9C54,), limit=45000)
                    clocks = cycles(p.trace)
                    self.assertEqual(front + (370 if n == 248 and not count else 0), sum(clocks))
                    if n == 244:
                        self.assertEqual((8, 4), (p.byte(0x10D9), p.byte(0x1108)))

    def test_the_split_probes_the_floor_twice_and_visits_its_copy_immediately(self):
        for n, flags, horizontal, vertical in (
                (244, [4, 4], 0, 0), (246, [0], 1, 0),
                (247, [4], 0, 1), (248, [4], 1, 0)):
            with self.subTest(task=n):
                p = self.begin(n, 0x9987)
                p.run(0x9987, stop=(0x9C54,), limit=45000)
                t = p.trace
                sweep = t.sweep(cycles(t))
                contacts = [v for v in sweep["Terrain"]["Contacts"] if v["Page"] == 0x1318]
                self.assertEqual(flags, [v["Flags"] for v in contacts])
                self.assertEqual((horizontal, vertical), (t.count(0x04F308), t.count(0x04F393)))
                self.assertEqual(n == 246, 0x04F31B in t)
                if n == 244:
                    self.assertLess(t.index(0x04F4B3), t.index(0x04F254))
                    self.assertEqual((28, 512, 0), (p.byte(0x13CF), p.word(0x13B2), p.word(0x13B4)))

    def test_surface_slowdown_updates_the_unused_axis_with_its_own_sign(self):
        for x, y in ((-512, 0), (-170, -512), (0, 512), (512, -170)):
            with self.subTest(incoming=(x, y)):
                p = self.begin(244, 0x04F606)
                self.assertEqual(0x1318, p.d)
                p.put(p.d + 26, x & 65535, 2)
                p.put(p.d + 28, y & 65535, 2)
                p.run(0x04F606, stop=(0x04F5E6,))
                expected = tuple((-170 if v < 0 else 170) & 65535 for v in (x, y))
                self.assertEqual(expected, (p.word(p.d + 26), p.word(p.d + 28)))
                self.assertEqual(408 + 16 * ((x >= 0) + (y >= 0)), sum(cycles(p.trace)))
