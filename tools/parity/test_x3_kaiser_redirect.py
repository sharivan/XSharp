"""B195. Identify the first hostile shot separately from both Buster receivers."""
import os
from pathlib import Path
import unittest

import native_x3_kaiser_redirect as study


BASE = os.environ.get("XSHARP_TEST_KAISER_LIVE")
ROM = os.environ.get("XSHARP_TEST_ROM_X3")


class Controls(unittest.TestCase):
    def test_three_branches_share_96_inputs(self):
        def mask(t):
            return tuple(study.wall.controls(t+shift, edge) for shift, edge in ((49, 185), (0, 185), (20, 205)))

        self.assertEqual({mask(t) for t in range(1, 97)}, {(0x4200,)*3})
        self.assertEqual(mask(97), (0xC200, 0x4200, 0x4200))
        self.assertEqual(mask(126), (0xC000, 0x4200, 0xC200))
        self.assertEqual([next(t for t in range(1, 200) if not mask(t)[case] & 0x4000)
                          for case in range(3)], [136, 185, 185])
        for t in range(1, 215):
            self.assertEqual(mask(t)[2] & ~0x4000, study.wall.controls(t+20, 185) & ~0x4000)

    def test_local_release_boundaries(self):
        for release in (178, 190, 180.0, True):
            with self.assertRaises(ValueError):
                study.boundary(None, release)


@unittest.skipUnless(ROM, "Requires X3 USA")
class Instructions(unittest.TestCase):
    def test_widths_offsets_and_table_dispatch(self):
        image = study.asm.load_game("X3")
        listing = study.listing(image)
        for line in ("$05:9F10  $029F10  8  8   LDA $09CC",
                     "$04:E915  $026915 16  8   LDA $E18E,X",
                     "$04:CF19  $024F19  8 16   JSR ($CFE4,X)",
                     "$04:CE26  $024E26  8 16   TSB $09FF",
                     "$00:9CE2  $001CE2  8  8   INC $09CC"):
            self.assertIn(line, listing)
        for y, expected in ((0x01C5, 128), (0x04BD, 2)):
            self.assertEqual(study.asm.read(image, 0x06E4A5+y, 1), bytes([expected]))
        self.assertEqual(study.asm.read(image, 0x04CFE4, 2), bytes((236, 207)))


@unittest.skipUnless(ROM and BASE, "Requires the private Kaiser opening pair and X3 USA")
class Missile(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = study.evidence(Path(BASE))
        cls.vectors, cls.window, cls.late = study.measure(cls.scene)

    def test_redirect_vectors(self):
        self.assertEqual(self.vectors, [(60, 124, 65040), (64, 0, 65024), (64, 0, 65024)])

    def test_positive_damage_and_boundary_controls(self):
        self.assertEqual([s.release for s in self.window], list(range(179, 190)))
        self.assertEqual([(s.check.visit, s.check.x, s.check.dy) for s in self.window],
                         [(184, 1860, 2), (185, 1860, 0), (186, 1860, -1), (187, 1860, -3),
                          (188, 1860, -6), (189, 1860, -8), (190, 1860, -11), (191, 1860, -13),
                          (192, 1860, -16), (193, 1860, -20), (192, 1852, -1)])
        for s in self.window[1:-1]:
            self.assertEqual(s.response, ((s.release+5, study.BODY, 0x04BD, 2),))
            self.assertEqual((s.check.dx, s.hp, s.weapon), (-7, 0x9E, 8))
        miss, reflected = self.window[0], self.window[-1]
        self.assertEqual((miss.response, miss.check.carry, miss.hp), ((), False, 32))
        self.assertEqual(reflected.response, ((192, 0x0E18, 0x01C5, 128),))
        self.assertEqual((reflected.hp, reflected.weapon), (32, 4))

    def test_death_wait_retains_the_submitted_record(self):
        self.assertEqual(self.late[0], (6547, 6546, 6547, (39,)))
        self.assertEqual(self.late[1], (6548, 6547, 6548, (43,)))
        self.assertEqual(self.late[2:32], [(n, n-1, n, (41,)) for n in range(6549, 6579)])
        self.assertEqual(self.late[32:], [(n, n-1, n, ()) for n in range(6579, 6582)])
        self.assertEqual([self.scene.field(n, 0x09CC) for n in (6546, 6547, 6548, 6577)], [54, 55, 57, 115])

    def test_report(self):
        report = study.render(self.scene.image, self.vectors, self.window, self.late)
        self.assertEqual(study.DEST.read_text(encoding="utf-8"), report)


if __name__ == "__main__":
    unittest.main()
