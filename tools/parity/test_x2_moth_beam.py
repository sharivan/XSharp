"""Trace the X2 adult beam through the 65C816 and both Cx4 commands."""
from hashlib import sha256
import os
import sys
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from math import asin, pi
from native_cx4_bridge import cpu
from native_cx4_windows import Window, Tangent, pair
from native_cx4_preview import SquareRoot
from annotated_routines import load_game
from native_object_pixels import object_page, opaque_points
from native_object_programs import catalogue
from native_obj_order import Submission, project

BODY = 0x0D18

class BeamTerms(Tangent):
    """Positive root, arc sine and tangent tables accessed by commands 1F and 22."""
    def __getitem__(self, n):
        if 0x101 <= n < 0x200:
            return SquareRoot()[n]
        if 0x280 <= n < 0x300:
            return int(asin((n - 0x280) / 128) * (1 << 24) / pi)
        return super().__getitem__(n)


def aim_beam(image, dx, dy, right):
    p = cpu("X2", image, BODY)
    for addr, value in ((BODY + 5, 0x1480), (BODY + 8, 0x730), (0x1E5D, 0x1400),
                        (0x1E60, 0x700), (0x09DD, 0x1480 + dx), (0x09E0, 0x730 + dy)):
        p.put(addr, value, 2)
    p.put(BODY + 15, 128)
    p.put(BODY + 17, 64 if right else 0)
    p.put(0x09CC, 1)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class MorphMothBeam(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_original_clamp_origin_and_downward_hdma_pages(self):
        for dx, dy, right, heading, aim, first, later in (
                (-80, 80, False, 193, 193, 107, 76), (80, 80, True, 63, 63, 135, 166),
                (80, 80, False, 63, 128, 108, 108), (-80, 80, True, 193, 128, 134, 134),
                (-100, 10, False, 249, 224, 105, 33), (100, 10, True, 7, 32, 136, 211),
                (-64, -5, False, 261, 224, 105, 33), (64, -5, True, 507, 128, 134, 134)):
            p = aim_beam(self.image, dx, dy, right)
            with Window(self.image, BeamTerms()).attach(p) as device:
                p.run(0x298BB1, limit=5000, hooks={0x08C690: lambda _: None, 0x00851E: lambda _: None})
            self.assertEqual([c.pc for c in device.calls], [0x1F, 0x22])
            self.assertEqual(device.calls[0].result[2], heading)
            self.assertEqual(p.word(BODY + 60), aim)
            angle = (128 - aim) & 511
            self.assertEqual(device.calls[-1].args,
                             (0x1400, 0x700, 0x1486 if right else 0x146C, 0x736, angle, angle, 0xF00))
            self.assertEqual([pair(p, 0x7FE200, r) for r in (54, 55, 86, 223)],
                             [(255, 0), (first, first + 15), (later, later + 15), (255, 0)])

    def test_vertical_window_covers_the_near_leg_on_both_sides(self):
        tables = catalogue("X2", self.image)
        for stage, request in ((1, 15), (12, 1)):
            vram, valid, _ = object_page("X2", self.image, tables, stage, request, {0x4B})
            for right, total, digest in (
                    (False, 207, "d59cdfcc16065f7d4f23c1eb591e612e09751f7e548420f35b04baedbacc1c4a"),
                    (True, 198, "02fd980d38120da4a9fa6ef018bb58427382d8a7dd31d80d1c23854a8eef94c6")):
                # Cross over while aiming to obtain a vertical ray. Use the
                # actual window rows, including the empty row at the muzzle.
                p = aim_beam(self.image, -80 if right else 80, 80, right)
                p.put(BODY + 17, 0x69 if right else 0x29)
                with Window(self.image, BeamTerms()).attach(p):
                    p.run(0x298BB1, limit=5000, hooks={0x08C690: lambda _: None, 0x00851E: lambda _: None})
                self.assertEqual(p.word(BODY + 60), 128)
                actor = Submission(0, 0, 128, 48, p.byte(BODY + 17), 0x50, 11, 0)
                parts = project("X2", self.image, [actor], (0, 0), 0)
                self.assertEqual(len(parts), 22)
                self.assertEqual({part.entry.attr & 0x3E for part in parts}, {0x28})
                ink = opaque_points(parts, vram, valid)
                self.assertEqual(len(ink), 961)
                indices = bytearray(80 * 80)
                covered = []
                for (x, y), hits in ink.items():
                    indices[(y - 8) * 80 + x - 88] = hits[0][1] & 15
                    left, right_edge = pair(p, 0x7FE200, y)
                    if left <= x <= right_edge:
                        covered.append(y)
                self.assertEqual(sha256(indices).hexdigest(), digest)
                self.assertEqual(len(covered), total)
                self.assertEqual(sum(y >= 64 for y in covered), 135)

    def test_original_fixed_color_damage_and_shutdown(self):
        p = aim_beam(self.image, -80, 80, False)
        hits = []
        with Window(self.image, BeamTerms()).attach(p) as device:
            for n in range(17):
                p.put(0x09CC, n + 1)
                p.put(0x0A62, int(n == 3))
                p.run(0x298C4E if n else 0x298BB1, limit=5000,
                      hooks={0x08C690: lambda _: None, 0x00851E: lambda _: None,
                             0x08DBE4: lambda q: hits.append((n, q.byte(0x09FE)))})
                self.assertEqual(p.byte(BODY + 51), 16 - n)
                self.assertEqual([p.byte(a) for a in (0xC8, 0xC9, 0xCA, 0x08DF, 0x08E6)],
                                 [0x20, 0x10, 0x17, 1, 1] if n < 16 else [0] * 5)
                rgb = 1 if n == 0 else (n - 1) % 7 + 1
                self.assertEqual([p.byte(a) & 31 for a in (0xCB, 0xCC, 0xCD)],
                                 [31 if rgb & bit else 0 for bit in (4, 2, 1)])
                self.assertEqual(pair(p, 0x7FE000 + ((n + 1) & 1) * 512, 86), (76, 91))
            self.assertEqual(len(device.commands), 17)
            self.assertEqual(hits, [(n, 2) for n in range(1, 16) if n != 3])
            # $35 survived the expiry tick. The next latch reads it once before clearing it.
            p.run(0x298BB1, limit=5000, hooks={0x08C690: lambda _: None, 0x00851E: lambda _: None})
            self.assertEqual([p.byte(a) & 31 for a in (0xCB, 0xCC, 0xCD)], [0, 31, 31])
            self.assertEqual(p.byte(BODY + 53), 0)
