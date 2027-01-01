"""X3 marker bodies at $39:BF8D and $03:C473, excluding $02:D58A."""
import os
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_catfish_scheduler import TaskProbe
from x3_task_work import CameraTrace, cost


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


def clocks(trace, cpu):
    return [cost(*op, dest) for op, dest in zip(trace.operations, trace[1:] + [cpu.pc])]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3")
class MarkerWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def marker(self, kind, phase, side, x, scroll, link, palettes=1):
        p = Probe(self.image, d=0x1D18, db=6)
        param = 0x10 if kind == 4 else palettes
        for offset, value in ((0, 1), (1, phase), (2, side), (3, 0xA5), (5, 90), (8, 90),
                              (10, kind), (11, param), (14, 0x81), (15, 0x42)):
            p.put(p.d + offset, value)
        p.put(0x1FAE, 5)
        p.put(0x1E5D, scroll, 2)
        p.put(p.d + 12, 0xFA02 if link else 0, 2)
        p.put(0x7EFA02, 1)
        p.put(0x9DD, x, 2)
        p.put(0x9E0, 90, 2)
        p.put(0xA1, 255, 2)
        p.trace = trace = CameraTrace(p)
        p.run(0x03C473 if kind == 4 else 0x39BF8D, limit=18000)
        counts = clocks(trace, p)
        (a, b, _), = trace.visibility.calls
        return p, sum(counts[:a]) + sum(counts[b:])

    def test_initial_side_check_and_retirement_around_an_excluded_window(self):
        for kind, steady, init in ((4, 710, 324), (0x15, 770, 384), (0x17, 770, 384)):
            for x, side in ((89, 2), (90, 0), (0x805A, 2)):
                for phase in (0, 2):
                    for scroll, link, extra in ((0, True, 0), (200, False, 362), (200, True, 510)):
                        with self.subTest(kind=kind, phase=phase, x=x, scroll=scroll, link=link):
                            p, work = self.marker(kind, phase, side if phase else 0, x, scroll, link)
                            self.assertEqual(work, steady + extra + (0 if phase else init + 20 * side))
                            self.assertEqual(p.word(p.d), 0 if extra else 0x0201)
                            self.assertEqual(p.word(p.d + 2), 0 if extra else 0xA500 | side)
                            self.assertEqual(p.word(p.d + 14), 0 if extra else 0x4281)
                            self.assertEqual(p.byte(0x7EFA02), int(not (extra and link)))
                            self.assertEqual(p.word(0xA1), 255)

    def test_each_catfish_selector_copies_one_palette_in_either_direction(self):
        for selector in range(4):
            for x, old_side, expected in ((89, 0, 6598), (90, 2, 6424)):
                with self.subTest(selector=selector, x=x):
                    choices = selector << 4 if not old_side else selector
                    p, actual = self.marker(0x17, 2, old_side, x, 0, True, choices)
                    self.assertEqual(expected, actual)
                    self.assertEqual(selector, p.byte(0x1F1A))
                    self.assertEqual(256, p.word(0xA1))

    def test_palette_crossing_precedes_retirement_and_carries_into_the_partial_byte(self):
        for x, side, work, selected in ((89, 0, 6598, 0), (90, 2, 6424, 1)):
            for scroll in (0, 200):
                p, actual = self.marker(0x17, 2, side, x, scroll, True)
                self.assertEqual(actual, work + (510 if scroll else 0))
                self.assertEqual(p.byte(0x1F1A), selected)
                self.assertEqual(p.word(0xA1), 256)
                self.assertLess(p.trace.index(0xB67A), p.trace.index(0x02D58A))
                self.assertEqual(p.word(p.d + 2), 0 if scroll or side else 0xA502)

    @unittest.skipUnless(ROOT, "Requires Frost Shield")
    def test_live_caller_costs_and_releases(self):
        scene = load_scene(ROOT, FROST)
        for n, count, expected in ((14, 3, 2250), (103, 3, 3270), (127, 1, 6424), (145, 1, 770),
                                   (264, 1, 1280), (516, 1, 6598), (547, 1, 6424), (712, 1, 1280)):
            with self.subTest(sample=n):
                p = TaskProbe(self.image, scene.sample(n - 1))
                begin = p.admit(scene.pad(n), word(scene.sample(n), 0x02FD))
                p.run(begin, stop=(0x9987,), limit=20000)
                p.trace = trace = CameraTrace(p)
                p.run(0x9987, stop=(0x9C54,), limit=45000)
                sweep = trace.sweep(clocks(trace, p))
                before = next(sweep[k]["Other"] for k in ("Sparks", "Dust", "Arcs", "Action") if k in sweep)
                markers = sweep["Markers"]
                self.assertEqual((len(markers["Calls"]), markers["Skipped"]), (count, 0))
                self.assertEqual(before - markers["Other"], expected)
                if n == 145:
                    self.assertEqual(markers["Other"], 0)
