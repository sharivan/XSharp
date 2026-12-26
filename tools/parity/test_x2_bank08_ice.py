"""X2 USA. Slope drift at the end of the player pass, before the late terrain query."""

from collections import Counter
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
import native_layouts as layouts
from native_probe import C, M, X, Probe
from test_x2_bank01_pickups import foreground
from test_x2_bank08_spikes import prepare


PLAYER = 0x09D8


def signed(v):
    return (v ^ 32768) - 32768


def ice_runs(image):
    """Standing player, real stage six, no directional input. Visit 0 is the supplied starting point."""
    base = foreground(image, 6)
    base.run(0xCE41, limit=1400)
    base.put(0x7F5E, 0)
    base.put(0x6620, 0)
    result = {}
    for direction, x, y in ((1, 648, 627), (-1, 1880, 1251)):
        for sampled in (False, True):
            p = deepcopy(base)
            prepare(p, x, y, x, y, 0, 0)
            for a, v in ((0x1E5D, x - 128), (0x1E60, y - 128), (0x1E66, x - 128),
                         (0x1E68, x - 128), (0x1E6C, y - 128), (0x09D6, 0x0D37)):
                p.put(a, v, 2)
            for a, v in ((0x1F18, 9), (0x09D9, 2), (0x09DA, 0), (0x09F6, 64), (0x0A03, 4),
                         (0x09DC, 64), (0x09DF, 128)):
                p.put(a, v)
            if sampled:
                p.run(0xCF10, stop=(0xCF21,), limit=3000)
            rows = []
            for t in range(14):
                if t:
                    for a in (0x9D3, 0xA4, *range(0xE8, 0xEE)):
                        p.put(a, 0)
                    p.run(0xCE73, limit=20000)
                    order = (0x089428, 0x089481, 0x08C624, 0x08C640, 0x089493, 0x08949C,
                             0x0894B3, 0x00CF10, 0x08C314, 0x08D18E)
                    nested = (0x08D432, 0x08D4C3, 0x08D18E) if 0x08D432 in p.trace else ()
                    if tuple(a for a in p.trace if a in order + nested) != order + nested or p.byte(0x1F2E):
                        raise ValueError("Expected one player drift and one later terrain pass")
                px = p.word(0x09DD) * 256 + p.byte(0x09DC)
                py = p.word(0x09E0) * 256 + p.byte(0x09DF)
                rows.append(dict(visit=t, x=px, y=py, bottom=py + 17 * 256,
                                 dx=px - rows[-1]["x"] if t else 0, dy=py - rows[-1]["y"] if t else 0,
                                 slope=signed(p.word(0x0A7F)), vx=signed(p.word(0x09F2)),
                                 vy=signed(p.word(0x09F4)), action=p.byte(0x09DA), step=p.byte(0x09DB),
                                 flags=p.byte(0x0A03), material=p.byte(0x0A06),
                                 base=int(0x08D432 in p.trace)))
            result[direction, sampled] = rows
    return result


def penetrate(p, x, y, *, initial=32, center=True, active=128):
    """Drive the ordinary $08:D14E floor path with its sample forced into the base cell."""
    prepare(p, x, y - 22, x, y - 22, 0, 0)
    p.put(0x09DC, 64)
    p.put(0x09DF, 128)
    p.d, p.x, p.p = 0, PLAYER, M
    for a, v in ((0x0A01, 0), (0x0A02, 16), (0x0A03, 0), (0x1F2E, active), (8, 134 if center else 6)):
        p.put(a, v)
    p.put(0x0A7F, initial, 2)
    p.run(0x08D14E, limit=3000)
    if (p.d, p.db, p.m, p.ix, p.s, p.byte(0x09DF), p.byte(0x0A03)) != (0, 6, 8, 16, 511, 128, 4):
        raise ValueError("Unexpected floor return")
    return ([v for a, v in p.writes if a & 65535 == 0x0A06],
            p.word(0x09DD) * 256 + p.byte(0x09DC) - 256 * x - 64,
            p.word(0x09E0), signed(p.word(0x0A7F)), p.trace.count(0x08D18E))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank08Ice(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_real_stage_six_first_impulse_and_flat_stop(self):
        for (direction, sampled), rows in ice_runs(self.image).items():
            with self.subTest(direction=direction, sampled=sampled):
                x, y = (648, 627) if direction > 0 else (1880, 1251)
                for i, row in enumerate(rows):
                    n = max(0, i - int(not sampled))
                    moves = min(n, 7) if direction < 0 else n
                    drops = min(n, 6) if direction < 0 else n
                    px = x * 256 + 64 + direction * moves * 1016
                    py = (y + 2 * drops) * 256 + 128
                    self.assertEqual((row["x"], row["y"]), (px, py), i)
                    self.assertEqual(row["base"], int(n in ((5, 13) if direction > 0 else (5, 6))))
                    self.assertEqual((row["vx"], row["vy"], row["flags"], row["action"], row["step"]),
                                     (0, 0, 4, 0, 2 if i else 0))
                    if not sampled and i == 0:
                        self.assertEqual((row["slope"], row["material"]), (0, 0))
                    elif direction < 0 and n >= 7:
                        self.assertEqual((row["slope"], row["material"]), (0, 0x3B))
                    else:
                        shape = 4 - ((px >> 12) & 1) if direction > 0 else 1 + ((px >> 12) & 1)
                        self.assertEqual((row["slope"], row["material"]), (direction * 1024, 128 + shape))

    def test_static_materials_and_managed_neighborhood(self):
        spec = layouts.GAMES["X2"]
        counts, outside, bases, belts = Counter(), set(), Counter(), Counter()
        for stage, row in enumerate(layouts.pointer_rows(self.image, spec)[:spec.stages]):
            layer = layouts.read_layer(layouts.Footprint(self.image), spec, row, False, descriptors=False)
            cells = {}
            scenes = [layer.map_words(i) for i in range(layer.layout.count)]
            for i, scene in enumerate(layer.layout.grid):
                x0, y0 = (i % layer.layout.width) * 256, (i // layer.layout.width) * 256
                for k, word in enumerate(scenes[scene]):
                    if word >= layouts.MAP_COUNT:
                        outside.add((stage, word))
                        continue
                    material = read(self.image, row[4] + word, 1)[0]
                    if material & 63 in (55, 56, 57, 58) and (material & 63 < 57 or material & 64):
                        belts[stage, material] += 1
                    if material & 128:
                        counts[stage, material] += 1
                    cells[x0 + k % 16 * 16, y0 + k // 16 * 16] = material
            if stage == 6:
                snail = cells
            for (x, y), material in cells.items():
                if material & 63 not in (57, 58):
                    continue
                top = y
                while cells[x, top] & 63 in (57, 58):
                    top -= 16
                upper = cells[x, top]
                self.assertTrue(1 <= upper & 63 <= 12 or upper in (0, 59))
                bases[(y - top) // 16, upper if upper in (0, 59) else upper & 128 or 1] += 1
        self.assertEqual(bases, {(1, 1): 960, (1, 128): 70, (1, 59): 27, (1, 0): 8, (2, 1): 1})
        self.assertEqual(belts, {})
        self.assertEqual(counts, {(6, 0x81): 4, (6, 0x82): 4, (6, 0x83): 31, (6, 0x84): 31,
                                  (6, 0xB9): 8, (6, 0xBA): 62})
        self.assertEqual(outside, {(9, 0x04FE), (9, 0x0BFE)})
        for i in range(4):
            x, y = 640 + 32 * i, 640 + 16 * i
            self.assertEqual([snail[x + dx, y + dy] for dy in (0, 16) for dx in (0, 16)],
                             [0x84, 0x83, 0xBA, 0xBA])
        self.assertEqual([snail[x, 1264] for x in (1856, 1872)], [0x81, 0x82])
        self.assertEqual([snail[x, 1280] for x in range(1808, 1888, 16)], [0x3B] * 3 + [0xB9] * 2)

    def test_lock_skips_decay_and_motion_while_preserving_the_cleanup(self):
        for lock in (0, 1, 128):
            p = Probe(self.image, db=6, d=PLAYER)
            p.put(0x09DC, 0x01FFFE, 3)
            p.put(0x0A7F, 10, 2)
            p.put(0x0A46, lock)
            p.put(PLAYER + 0x9C, 0x1234, 2)
            p.put(PLAYER + 0x9E, 0x5678, 2)
            for off, v in ((0x65, 3), (0x2C, 0x80), (0x7E, 0xFF), (0x19, 0x55)):
                p.put(PLAYER + off, v)
            p.run(0x089481, stop=(0x0894B9,))
            self.assertEqual((p.word(0x09DD), p.byte(0x09DC), p.word(0x0A7F)),
                             (511, 254, 10) if lock else (512, 0, 2))
            self.assertEqual((0x08C624 in p.trace, 0x08C640 in p.trace), (not lock, not lock))
            self.assertEqual((p.word(PLAYER + 0x9C), p.word(PLAYER + 0x9E)), (0, 0))
            self.assertEqual(tuple(p.byte(PLAYER + i) for i in (0x2C, 0x66, 0x7E, 0x19)), (0, 3, 0xF7, 0))

    def test_signed_decay_and_fractional_carries_wrap_in_twenty_four_bits(self):
        p = Probe(self.image, db=6, d=PLAYER)
        for start in (0, 0x018001, 0x0FFFFF, 0xFFFFFF):
            for drift in (-32768, -1024, -9, -8, -7, -1, 0, 1, 7, 8, 9, 1024, 32767):
                p.put(PLAYER + 4, start, 3)
                p.put(PLAYER + 0xA7, drift, 2)
                p.p = C | M | X
                p.run(0x08C624)
                remaining = drift - max(-8, min(8, drift))
                self.assertEqual(signed(p.word(0x0A7F)), remaining)
                p.p |= C
                p.run(0x08C640)
                self.assertEqual((p.word(0x09DD) << 8) | p.byte(0x09DC), (start + remaining) & 0xFFFFFF)
                self.assertEqual((p.word(0), p.d, p.db, p.m, p.ix),
                                 (65535 if remaining < 0 else 0, PLAYER, 6, 8, 8))

    def test_center_resamples_above_the_base_and_side_probes_stop(self):
        for stage, cases in (
                (3, [(1864, 1681, [57, 57, 1], 1643, 0, 32), (3080, 993, [58, 59], 839, 0, 32)]),
                (6, [(648, 657, [186, 132], 627, 1024, 96), (1864, 1281, [185, 129], 1259, -992, -32)]),
                (7, [(792, 5569, [57, 0], 5537, 32, 32)]),
                (8, [(2536, 257, [57, 0], 225, 32, 32)])):
            p = foreground(self.image, stage)
            for x, y, chain, snap, slope, side in cases:
                with self.subTest(stage=stage, x=x):
                    self.assertEqual(penetrate(p, x, y), (chain, 0, snap, slope, len(chain)))
                    self.assertEqual(p.byte(14), 128)
                    self.assertEqual(p.trace.count(0x08D4C3), len(chain) - 1)
                    self.assertEqual(penetrate(p, x, y, center=False), (chain[:2], 0, y - 18, side, 1))

    def test_flat_conveyor_words_reach_the_shared_positive_and_negative_pushes(self):
        p = Probe(self.image, db=6)
        p.put(0x09C2, 0x7FC000, 3)
        p.put(0x7E28E8, 2, 2)
        for material, target, shift in ((55, 0x08D565, -128), (56, 0x08D557, 128)):
            p.put(0x7FC002, material)
            self.assertEqual(penetrate(p, 72, 112), ([material], shift, 95, 0, 1))
            self.assertLess(p.trace.index(target), p.trace.index(0x08D573))
            self.assertLess(p.trace.index(0x08D573), p.trace.index(0x08CE4C))

    def test_side_probes_use_upper_ice_and_lower_direction_and_belt(self):
        # Two map IDs and materials in probe WRAM. The source image is unchanged.
        p = Probe(self.image, db=6)
        p.put(0x09C2, 0x7FC000, 3)
        p.put(0x7E28C8, 1, 2)
        p.put(0x7E28E8, 2, 2)
        for lower in (57, 58, 121, 122, 185, 186):
            for upper in (5, 133):
                p.put(0x7FC001, upper)
                p.put(0x7FC002, lower)
                sign = 1 if lower & 63 == 58 else -1
                for active in (0, 128):
                    for initial in (-1024, 32, 1024):
                        slope = initial
                        adjust = bool(active and upper & 128)
                        if adjust:
                            slope = max(-1024, min(1024, initial + sign * 64))
                        dx = sign * 128 if lower & 64 else 0
                        if dx and active:
                            slope = 0
                        self.assertEqual(penetrate(p, 72, 112, center=False, active=active, initial=initial),
                                         ([lower, upper], dx, 95, slope, 1))
                        self.assertEqual(0x08D4AA in p.trace, adjust)

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + k) for k in ("X1", "X3")),
                         "Requires the X1 and X3 USA images")
    def test_decay_and_integration_pair_is_identical_in_x3(self):
        pair = read(self.image, 0x08C624, 54)
        self.assertEqual(pair, read(load_game("X3"), 0x04B876, 54))
        self.assertEqual(load_game("X1").count(pair), 0)

    def test_spawn_resets_prior_ice_before_activation(self):
        p = Probe(self.image, db=6, d=PLAYER, m=16)
        p.put(0x0A7F, -1024, 2)
        p.run(0x08959F, stop=(0x0895B2,))
        self.assertEqual(tuple(p.word(PLAYER + i) for i in (0x20, 0x5F, 0xA7, 0x31)),
                         (0xA153, 0xFA80, 0, 0x9609))
        self.assertEqual((p.m, p.ix), (8, 8))


if __name__ == "__main__":
    unittest.main()
