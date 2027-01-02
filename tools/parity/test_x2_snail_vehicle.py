"""X2 USA, Crystal Snail. B238 downhill motion and B241 vehicle-only bridge."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_layouts as layouts
from test_x2_bank01_pickups import foreground
from test_x2_bank03_rabbit import ARMOR, PILOT
from test_x2_bank08_ice import prepare, signed
from test_x2_bank08_jump_clearance import update


def slope(base, direction, sampled, burner):
    p = deepcopy(base)
    x, y = (648, 627) if direction > 0 else (1880, 1251)
    prepare(p, x, y, x, y, 0, 0)
    right = 64 if direction > 0 else 0
    for a, v in ((0x1E5D, x-128), (0x1E60, y-128), (0x1E66, x-128), (0x1E68, x-128),
                 (0x1E6C, y-128), (0x09D6, 0x0D37), (0x0A09, 0x9609)):
        p.put(a, v, 2)
    for a, v in ((0x1F18, 9), (0x09D9, 2), (0x09DA, 0x5C if burner else 0),
                 (0x09F6, right), (0x0A03, 4), (0x09DC, 64), (0x09DF, 128),
                 (0x09E9, right), (0x0A41, right), (0x1FD1, 16)):
        p.put(a, v)
    if sampled:
        p.run(0xCF10, stop=(0xCF21,), limit=3000)
    return p, x * 256 + 64


def bridge(image, x, y, shape=0xB2B0, free=40):
    p = foreground(image, 6)
    row = layouts.pointer_rows(image, layouts.GAMES["X2"])[6]
    for a, v in ((0x09C5, row[3]), (0x09C8, row[8])):
        p.put(a, v, 3)
    p.put(0x1FEC, row[3] >> 16)
    for a, v in ((0x1E5D, 1344), (0x1E60, 1096), (PILOT, 1), (PILOT + 5, 1472), (PILOT + 8, 1208),
                 (PILOT + 10, 0x4F), (ARMOR, 1), (ARMOR + 5, x), (ARMOR + 8, y), (ARMOR + 32, shape)):
        p.put(a, v, 2)
    for i in range(free, 40):
        p.put(0x1818 + i * 32, 1)
    p.d = PILOT
    p.run(0x059145, limit=18000)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class CrystalSnail(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_prior_ice_drift_with_dash_and_ground_burner(self):
        base = foreground(self.image, 6)
        base.run(0xCE41, limit=1400)
        base.put(0x7F5E, 0)
        base.put(0x6620, 0)
        rows = ["direction,sampled,burner,visit,x,bottom,vx,slope,action,flags"]
        for direction in (1, -1):
            for sampled in (True, False):
                for burner in (False, True):
                    with self.subTest(direction=direction, sampled=sampled, burner=burner):
                        p, previous = slope(base, direction, sampled, burner)
                        drive = 1141 if burner else 885
                        last = (14 if burner else 16) + int(not sampled) if direction > 0 else 3 - int(burner and sampled)
                        for t in range(last + 3):
                            r = update(p, t, 0x8000 | (1 if direction > 0 else 2))
                            air = direction > 0 and t > last
                            drift = 0 if not sampled and t == 0 else 1016 if t <= last else 0
                            if air:
                                drift = 1016 - 8 * (t - last)
                            self.assertEqual(r[0] - previous, direction * (drift + (0 if air and t == last+1 else drive)))
                            self.assertEqual(r[2], direction * drive)
                            self.assertEqual(r[4], 8 if air else 0x5C if burner else 0x14)
                            self.assertEqual(r[6], 0 if direction > 0 and t >= last else 4)
                            self.assertLess(p.trace.index(0x08C624), p.trace.index(0x00CF10))
                            self.assertEqual(signed(p.word(0x0A7F)), direction * (
                                1024 if t < last else drift if direction > 0 else 0))
                            rows.append(",".join(map(str, (direction, int(sampled), int(burner), t,
                                r[0], r[1] + 17 * 256, r[2], signed(p.word(0x0A7F)), r[4], r[6]))))
                            previous = r[0]
        fixture = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/b238-snail-motion.csv"
        self.assertEqual(fixture.read_text(encoding="utf8").splitlines(), rows)

    def test_vehicle_descriptor_and_inclusive_bounds(self):
        for x, y, shape in ((1392, 1165, 0xB2B0), (1552, 1165, 0xB2B0), (1472, 1164, 0xB2B0), (1472, 1208, 0)):
            p = bridge(self.image, x, y, shape)
            self.assertEqual(p.word(PILOT), 0x101)
            self.assertNotIn(0x2AA800, p.trace)

    def test_foreground_before_partial_effect_pool(self):
        for x, free in ((1393, 0), (1472, 3), (1551, 40)):
            p = bridge(self.image, x, 1165, free=free)
            self.assertEqual(p.word(PILOT), 0)
            self.assertLess(p.trace.index(0x851E), p.trace.index(0x2AA800))
            self.assertLess(p.trace.index(0x2AA8C4), p.trace.index(0x05917F))
            self.assertEqual([(a, v) for a, v in p.writes if 0x7E2800 <= a < 0x7E8000],
                             [(a, 0) for a in range(0x7E6F70, 0x7E6F80)])
            self.assertEqual(p.trace.count(0x08CB42), min(13, free))
            for i in range(min(13, free)):
                slot = 0x1818 + 32*i
                self.assertEqual((p.word(slot+5), p.word(slot+8), p.byte(slot+10)), (1504 - 8*i, 1208, 0x37))
                self.assertIn(p.byte(slot+11), range(0x85, 0x89))
                self.assertEqual(p.byte(slot+17), 0x30)

    def test_bridge_fragments_keep_the_unflipped_crystal_group(self):
        p = bridge(self.image, 1472, 1165)
        for i in range(4):
            slot = 0x1818 + i*32
            p.d = slot
            p.p |= 0x30
            p.put(slot+11, 0x85+i)
            p.run(0x01F068, stop={0x01F0DF})
            self.assertEqual((p.byte(slot+22), p.byte(slot+17) & 0x40), (0x8B, 0))
