"""X2 USA directional fluid and slide dust probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import C, Probe
from test_x2_bank01_pickups import foreground
from test_x2_bank08_spikes import prepare
import test_x2_bank08_player as player


D = 0x09D8
SEED = 35201
SCENARIOS = [(right, y) for right in (0, 1) for y in (160, *range(167, 177))]
NATIVE = ("t x y vx vy slide wet requestedX requestedY rng dustX dustY facing "
          "state step oldWet material ageDelay logic draws").split()


def position(p):
    return tuple(256*p.word(a+1) + p.byte(a) for a in (D+4, D+7))


def speed(v):
    return (v ^ 32768) - 32768


def approach(image, right, y, stage=None):
    """Hold the direction toward a solid wall. Visit 1 is the first falling update."""
    if stage is None:
        p = Probe(image, db=6)
        dx = dy = 0
        cells = [(144 if right else 112, row, 0x3B) for row in range(112, 256, 16)]
        cells.extend((128, row, 14 if row == 192 else 13) for row in range(192, 256, 16))
        player.X2Bank08Player.terrain(p, cells)
    else:
        p = foreground(image, stage)
        cell, surface = {3: ((1088, 976)[right], 880), 10: ((960, 992)[right], 736)}[stage]
        dx, dy = cell - 128, surface - 192
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    p.put(0x6620, 0)
    prepare(p, 136+dx, y+dy, 136+dx, y+dy, False, False)
    for off, value in ((0, 1), (1, 2), (2, 8), (0x69, 64*right), (0x11, 64*right), (0x50, 0xFF),
                       (0x1E, 64), (0x6F, 0x49), (0x67, 3), (0x37, 1 if right else 2)):
        p.put(D + off, value)
    for a, v in ((D+0x5C, 0x178), (D+0x5F, 0xFA80), (0x09D6, SEED), (0x1E5D, dx), (0x1E60, dy),
                 (0x1E68, dx + 256), (0x1E6C, dy + 256)):
        p.put(a, v, 2)
    p.put(0x09CC, 117)
    p.put(0x1F18, 9)
    pending = []
    raw = p._write

    def watch(addr, value, bits):
        if p.trace[-1] == 0xCF12 and addr & 65535 == 0x1F2E:
            pending.append(position(p))
        raw(addr, value, bits)

    p._write = watch
    rows = []
    try:
        for t in range(1, 15):
            old = p.byte(D+0x70) & 1
            for a in (0x9D3, 0xA4, *range(0xE8, 0xEE)):
                p.put(a, 0)
            p.run(0xCE73, limit=18000)
            if len(pending) != t or 0x08C171 in p.trace and p.trace.index(0x08C171) > p.trace.index(0xCF12):
                raise AssertionError("Expected player action before late terrain")
            x, after_y = position(p)
            state = p.byte(D+2)
            drawn = p.trace.count(0x08C1AF)
            rows.append(dict(t=t, x=x, y=after_y, vx=speed(p.word(D+26)), vy=-speed(p.word(D+28)),
                             slide=int(state == 18), wet=p.byte(D+0x70) & 1, requestedX=pending[-1][0],
                             requestedY=pending[-1][1], rng=p.word(0x09D6), dustX=p.word(0x181D) if drawn else 0,
                             dustY=p.word(0x1820) if drawn else 0, facing=(p.byte(0x1829) >> 6) & 1 if drawn else 0,
                             state=state, step=p.byte(D+3), oldWet=old, material=p.byte(D+0x2E),
                             ageDelay=p.byte(D+0x77), logic=p.byte(0x09CC), draws=drawn))
    finally:
        del p._write
    return rows


def wall_samples(image):
    return {case: approach(image, *case)[:13] for case in SCENARIOS}


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank08SlideWater(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_upper_and_lower_dispatch_and_preserved_bits(self):
        # Dispatch directly through the ROM's upper/lower tables with M8/X16.
        for up, pc, stop, wet_pc, dry_pc in ((True, 0x08D02B, 0x08D02E, 0x08D0F1, 0x08D0C4),
                                              (False, 0x08D18E, 0x08D191, 0x08D4EB, 0x08D22A)):
            for material in (0, 13, 14, 15, 16):
                wet = material in (13, 14)
                for active in (0, 128):
                    p = self.probe(ix=16, x=2*material)
                    p.put(0x1F2E, active)
                    p.put(0x0A48, 0xA0 if wet else 0xA1)
                    p.put(0x09F6, 0xBB68, 2)
                    p.put(0x0A37, 0x1357, 2)
                    p.put(0x0A39, 0x2468, 2)
                    p.run(pc, stop={stop})
                    self.assertIn(wet_pc if wet else dry_pc, p.trace)
                    self.assertEqual((stop, 8, 16, 0), (p.pc, p.m, p.ix, p.a & 255))
                    expected = ((0xA1, 0xBB21, 0xFD40, 0xFF00) if wet else
                                (0xA0, 0xBB40, 0xFA80, 0x2468)) if active else (
                                    0xA0 if wet else 0xA1, 0xBB68, 0x1357, 0x2468)
                    self.assertEqual(expected, (p.byte(0x0A48), p.word(0x09F6), p.word(0x0A37), p.word(0x0A39)))

    def test_real_map_fluid_boundaries_by_vertical_direction(self):
        p = foreground(self.image, 3)
        # Static surface $0E starts at 704. Keep the shared $1F40 at zero.
        for delta, first, wet, dry in ((-1, 722, 0x08D0F1, 0x08D0C4),
                                      (0, 682, 0x08D4EB, 0x08D22A),
                                      (1, 682, 0x08D4EB, 0x08D22A)):
            for y in (681, 682, 704, 706, 721, 722, 744):
                prepare(p, 3182, y, 3182, y-delta, False, False)
                p.put(0x0A48, 1 if y < first else 0)
                p.run(0xCF10, stop={0xCF21}, limit=4000)
                self.assertEqual(3, p.trace.count(wet if y >= first else dry))
                self.assertEqual((y, int(y >= first), 0, 0, 0),
                                 (p.word(0x09E0), p.byte(0x0A48), p.byte(0x0A03),
                                  p.word(0x1F40), p.byte(0x1F2E)))
        prepare(p, 397, 882, 397, 881, False, False)
        p.run(0xCF10, stop={0xCF21}, limit=4000)
        self.assertEqual((13, 1, 0), (p.byte(0x0A06), p.byte(0x0A48), p.word(0x1F40)))

    def test_static_foregrounds_and_synthetic_wall_have_the_same_threshold(self):
        for stage, xs, surface in ((None, (136, 136), 192), (3, (1096, 984), 880), (10, (968, 1000), 736)):
            for right in (0, 1):
                for y in (168, 169):
                    with self.subTest(stage=stage, right=right, y=y):
                        timeline = approach(self.image, right, y, stage)
                        rows = timeline[:11]
                        end = rows[-1]
                        self.assertEqual(([512] if y == 168 else [256]) + [256, 256],
                                         [r["vy"] for r in timeline[11:]])
                        self.assertEqual([1]*3, [r["wet"] for r in timeline[11:]])
                        self.assertEqual([8, 8] + [18]*9, [r["state"] for r in rows])
                        self.assertEqual([0]*3 + list(reversed(range(8))), [r["ageDelay"] for r in rows])
                        self.assertEqual([0, 0] + [int(y == 169)]*9, [r["wet"] for r in rows])
                        self.assertEqual([0] + [r["wet"] for r in rows[:-1]], [r["oldWet"] for r in rows])
                        self.assertEqual([0]*10 + [int(y == 168)], [r["draws"] for r in rows])
                        self.assertEqual(128, end["logic"])
                        self.assertEqual(xs[right]*256 + (360 if right else -360), end["x"])
                        self.assertEqual((surface-192+y)*256 + 384, end["y"])
                        self.assertEqual(end["x"] + (256 if right else -256), end["requestedX"])
                        self.assertEqual(end["y"], end["requestedY"])
                        self.assertEqual((39965, xs[right]+(15 if right else -14), surface-11, 1-right)
                                         if y == 168 else (SEED, 0, 0, 0),
                                         tuple(end[k] for k in ("rng", "dustX", "dustY", "facing")))

    def test_exhaustion_precedes_rng_and_the_two_water_gates_are_independent(self):
        for tag, level, eligible in ((0, 0, True), (0, 99, False), (0, 100, True), (0, 101, True),
                                     (1, 0, False), (0x80, 101, True), (0x81, 101, False)):
            for full in (False, True):
                for carry in (0, C):
                    p = self.probe(D, p=carry)
                    p.put(0x09D6, SEED, 2)
                    p.put(D+0x70, tag)
                    p.put(0x1F40, level, 2)
                    p.put(D+5, 0xFFFF, 2)
                    p.put(D+8, 100, 2)
                    p.put(D+0x11, 0xDF)
                    p.put(D+0x4E, 64)
                    if full:
                        for slot in range(0x1818, 0x1D18, 32):
                            p.put(slot, 1)
                    p.run(0x08C171, limit=2000)
                    success = eligible and not full
                    self.assertEqual(eligible, 0xDA97 in p.trace)
                    self.assertEqual(success, 0x08CB42 in p.trace)
                    self.assertEqual(39965 if success else SEED, p.word(0x09D6))
                    self.assertEqual((8, 8, D), (p.m, p.ix, p.d))
                    if success:
                        self.assertEqual((0x0D10, 0xD5, 12, 112),
                                         (p.word(0x1822), p.byte(0x1829), p.word(0x181D), p.word(0x1820)))

    def test_stag_sample_and_first_inactive_visit(self):
        # Frames 1435..1442 share one pre-motion origin and a left wall.
        # The mirror is a controlled direction change using those same inputs.
        for right in (0, 1):
            p = self.probe(D)
            p.put(0x09D6, SEED, 2)
            for off, value in ((0, 1), (1, 2), (2, 0x12), (0x69, right*64), (0x50, 0xFF),
                               (0x5E, 1 if right else 2), (0x37, 1 if right else 2), (0x8A, 1), (0x6F, 0x49)):
                p.put(D+off, value)
            for t in range(1, 9):
                p.put(D+4, 1455868, 3)
                p.put(D+7, 30830, 3)
                p.put(0x09CC, 120+t)
                p.run(0x089BA6, limit=3000)
                self.assertEqual((8-t, int(t == 8)), (p.byte(D+0x77), p.trace.count(0x08CB42)))
            self.assertEqual((39965, 5700 if right else 5674, 132, 4 if right else 68),
                             (p.word(0x09D6), p.word(0x181D), p.word(0x1820), p.byte(0x1829)))
            p.d = 0
            for t in range(1, 27):
                p.run(0xD008, limit=3800)
                self.assertEqual(t < 26, bool(p.byte(0x1818)))
                if t < 26:
                    self.assertEqual(2, p.byte(0x1818 + 0x12))
                self.assertEqual(2 <= t <= 25, 0xD859 in p.trace)
                if t in (1, 25):
                    self.assertEqual((0xC69B, 6, 0) if t == 1 else (0xC6AD, 2, 128),
                                     (p.word(0x182C), p.byte(0x182B), p.byte(0x1827)))
            self.assertIn(0x03EB2C, p.trace)
            self.assertIn(0xDB5C, p.trace)
            self.assertEqual(2, p.byte(0x182B))

    def test_ordered_mixed_floor_samples(self):
        # One static surface tile in a dry row. The last sample controls +$70.
        for x, probes, wet in ((128, [14, 0, 14], 1), (136, [14, 14, 14], 1),
                               (138, [14, 14, 0], 0), (144, [0, 14, 0], 0)):
            p = self.probe()
            player.X2Bank08Player.terrain(p, [(128, 192, 14)])
            prepare(p, x, 172, x, 171, False, False)
            p.put(0x0A39, 0x1234, 2)
            p.run(0xCF10, stop={0xCF21}, limit=4000)
            self.assertEqual(probes, [v for a, v in p.writes if a & 65535 == 0x0A06])
            self.assertEqual((wet, 0xFD40 if wet else 0xFA80, 0xFF00),
                             (p.byte(0x0A48), p.word(0x0A37), p.word(0x0A39)))
