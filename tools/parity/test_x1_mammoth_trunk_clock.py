"""B345. Distinguish intact color and submission from a detached child's gravity and actual lifetime."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_mammoth_trunk_clock as m

BUILD = os.environ.get("XSHARP_TEST_MAMMOTH_BUILD")
DIGEST = "bc11244670ee702f2b2e9ca8e7003e216e1ff0c4e32c842421901dfb03c5dcd0"


class Scope(unittest.TestCase):
    def test_case_and_build_coverage(self):
        page = m.PAGE.read_text(encoding="utf-8")
        self.assertEqual(len(set(m.cases())), 56)
        self.assertEqual(len(set(m.host.SOURCES)), 32)
        for marker in (m.host.BUILD, m.host.REVISION, DIGEST):
            self.assertIn(marker, page)

    def test_fractional_neighbors(self):
        self.assertEqual(len(m.EDGES), 10)
        for a, b in zip(m.EDGES[::2], m.EDGES[1::2], strict=True):
            self.assertEqual(abs(a[0] - b[0]) + abs(a[1] - b[1]), 1)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1")
class MammothClock(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = m.asm.load_game("X1")
        cls.data = {stage: m.room(cls.image, stage) for stage in m.STAGES}
        if BUILD:
            cls.lines = m.host.commands(BUILD, m.cases())
            cls.observed = m.compare(cls.data, cls.lines)

    def test_native_attachment_and_transition(self):
        self.assertEqual(self.data[4], self.data[11])
        for states, _, attached in self.data.values():
            self.assertEqual(attached[0], (False, True, 48))
            self.assertEqual(attached[63], (True, True, 48))
            self.assertEqual(attached[64], (True, True, 49))
            self.assertEqual(attached[374], (False, False, 49))
            self.assertEqual(states[421, 420], m.Visit(40704, 0, 13, True, True))
            self.assertEqual(states[421, 421], m.Visit(40976, 272, 63, True, True))

    def test_native_hold_and_free(self):
        states, edges, _ = self.data[11]
        for lethal, held in ((421, m.Visit(41264, 288, 63, False, True)),
                             (422, m.Visit(41568, 304, 63, True, True))):
            self.assertEqual({states[lethal, lethal + u] for u in range(1, 62)}, {held})
            self.assertEqual(states[lethal, lethal + 62].speed, held.speed + 16)
            self.assertEqual(states[lethal, 519], m.Visit(63168, 880, 63, False, False))
        self.assertEqual(sum(owned for (phase, _, _), (_, owned) in edges.items() if phase), 4)
        self.assertEqual({value for (phase, _, _), value in edges.items() if not phase}, {(False, True)})

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_MAMMOTH_BUILD")
    def test_strict_child_color_and_image_lag(self):
        attached = self.observed.attached
        for stage in m.STAGES:
            self.assertEqual([attached[stage, True, u].frame for u in (64, 65)], [48, 49])
            self.assertEqual([(attached[stage, True, u].body_gray, attached[stage, True, u].child_gray)
                              for u in (253, 344, 373)], [(0, 128), (8, 128), (240, 128)])
            self.assertEqual(attached[stage, True, 374], m.Attached(False, 248, 255, 49, False, 128, 255, 0))

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_MAMMOTH_BUILD")
    def test_ordinary_opaque_child_after_body_alpha_reaches_zero(self):
        for stage in m.STAGES:
            control = self.observed.attached
            self.assertEqual([control[stage, False, u].body_alpha for u in (416, 417, 444, 445)], [255, 246, 9, 0])
            self.assertEqual({control[stage, False, u] for u in range(445, 603)},
                             {m.Attached(True, 0, 0, 49, True, 128, 255, m.T)})

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_MAMMOTH_BUILD")
    def test_detachment_and_hold_boundaries(self):
        for stage in m.STAGES:
            native = self.data[stage][0]
            for age in m.AGES:
                baseline = self.observed.detached
                self.assertEqual(baseline[stage, age, 0, 0, 420], m.Visit(40976, 272, 63, False, True))
                self.assertEqual(baseline[stage, age, 0, 0, age].y, native[age, age].y)
                self.assertNotEqual(baseline[stage, age, 0, 0, age].draw, native[age, age].draw)
                for u in range(1, 61):
                    self.assertEqual(native[age, age + u].speed - baseline[stage, age, 0, 0, age + u].speed, 16)
                for t in range(age + 61, 519):
                    self.assertEqual(baseline[stage, age, 0, 0, t], native[age, t])
                for t in range(421, 519):
                    self.assertEqual(baseline[stage, age, 0, 1, t], native[age, t])

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_MAMMOTH_BUILD")
    def test_logic_alignment_and_slot_lifetime(self):
        for stage in m.STAGES:
            for age in m.AGES:
                rows = self.observed.detached
                for t in range(420, 523):
                    normal = rows[stage, age, 0, 0, t]
                    self.assertEqual(rows[stage, age, 1, 0, t], normal._replace(draw=not normal.draw))
                self.assertEqual(rows[stage, age, 0, 0, 519], m.Visit(63168, 880, 63, True, True))
                self.assertEqual(rows[stage, age, 0, 0, 522], m.Visit(65904, 928, 63, False, False))

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_MAMMOTH_BUILD")
    def test_bounds_parity_and_fractional_cutoff(self):
        for stage in m.STAGES:
            native = self.data[stage][1]
            host = self.observed.edges
            for x, y in m.EDGES:
                self.assertEqual(host[stage, 0, x, y][1], host[stage, 1, x, y][1])
                self.assertEqual(host[stage, 1, x, y][1], y <= 65536)
                self.assertEqual(native[1, x, y][1], -8192 <= x < 73728 and -4096 <= y < 61440)
            self.assertEqual(native[0, 0, 65537], (False, True))
            self.assertEqual(host[stage, 0, 0, 65537], (False, False))

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_MAMMOTH_BUILD")
    def test_regeneration(self):
        self.assertEqual(len(self.lines), 3228)
        self.assertEqual(self.observed.digest, DIGEST)
        self.assertEqual(m.render(self.image, self.data, self.observed), m.PAGE.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
