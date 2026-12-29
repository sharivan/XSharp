"""Execute X1 USA's repeat gate and both Fire Wave lifecycles on controlled terrain."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x1_bank83_weapons import PLAYER, WEAPON, asm, signed, visit, weapon


def wave(image, charged=True, *, right=True, wet=False, material=0, wall=256, floor=128):
    p = weapon(image, 19 if charged else 10, right)
    p.put(0xB92, 0x7F0000, 3)
    p.put(0xC18, int(wet))
    for row in range(16):
        for col in range(16):
            p.put(0x7E2000+2*(16*row+col), int(16*row >= floor or 16*col >= wall), 2)
    p.put(0x7F0000, material)
    p.put(0x7F0001, 0x34)
    return p


def state(p, at=WEAPON):
    return (p.byte(at+2), p.word(at+5), p.byte(at+4), p.word(at+8), p.byte(at+7),
            -signed(p.word(at+28)), p.byte(at+55), p.byte(at+48), p.byte(at+43))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to X1 USA 1.0")
class FireWave(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_repeat_predecrements_only_while_eligible_and_merges_other_edges(self):
        for held, selection, blocked, level in [(1,8,0,0), (1,8,0,2), (0,8,0,0), (1,6,0,0), (1,8,2,0), (1,8,0,1)]:
            p = wave(self.image, False)
            p.d = PLAYER
            p.put(0xBDB, selection)
            p.put(0xBDF, 0x40 * held)
            p.put(0xC25, blocked)
            p.put(0xC03, level)
            eligible = held and selection == 8 and not blocked and level != 1
            for count in (0, 1, 2, 4):
                p.put(0xC20, count)
                p.put(0xBE2, 0x0180, 2)
                p.run(0x819FD7)
                after = (count-1) & 255 if eligible else count
                self.assertEqual(p.byte(0xC20), 2 if eligible and count == 1 else after)
                self.assertEqual(p.word(0xBE2), 0x4180 if eligible and count == 1 else 0x0180)

    def test_ordinary_travel_and_wet_short_path_have_separate_scan_masks(self):
        for right in (False, True):
            for wet in (False, True):
                sign = 1 if right else -1
                p = wave(self.image, False, right=right, wet=wet)
                for tick in range(5 if wet else 11):
                    visit(p, sweep=True)
                    if tick == (4 if wet else 10):
                        self.assertEqual((p.byte(WEAPON), p.byte(0xBDD)), (0, 0))
                        break
                    moves = 0 if wet else max(0, min(5, tick-1))
                    self.assertEqual(p.word(WEAPON+5), 128 + sign * (16 + 7*moves))
                    self.assertEqual(p.byte(WEAPON+2), 2 if wet or tick >= 6 else 0)
                    self.assertEqual(p.byte(WEAPON+48), (2 if wet or not tick else 0) + tick % 2)
                    self.assertEqual(p.word(WEAPON+32), 0xBF10)

    def test_ordinary_cue_samples_bits_one_through_three_only_on_entry(self):
        for clock in (0, 1, 2, 7, 14, 15, 16, 17, 18, 255):
            p = wave(self.image, False)
            p.put(0xB9C, clock)
            visit(p, sweep=True)
            self.assertEqual(0x8088CD in p.trace, not (clock & 14))
            p.put(0xB9C, 0)
            visit(p, sweep=True)
            self.assertNotIn(0x8088CD, p.trace)

    def test_water_always_extinguishes_but_solid_requires_wet_player(self):
        for material in (12, 13, 14, 15, 0x33, 0x34, 0x4D, 0x8E, 0xFF):
            for wet in (False, True):
                p = wave(self.image, wet=wet, material=material)
                stop = material & 63 in (13,14) or wet and material & 63 >= 0x34
                visit(p, sweep=True)
                self.assertEqual(p.byte(WEAPON+2), 4 if stop else 0)
                self.assertEqual(p.byte(0x1932), 0x31 if stop else 0)
                if stop:
                    self.assertEqual((p.word(0x192D), p.word(0x1930)), (144,109))
                    visit(p, sweep=True)
                    self.assertEqual((p.byte(WEAPON), p.byte(0xBDD), p.byte(0xC25)), (0,0,0))

    def test_ground_seed_precedes_horizontal_advance_and_children_outlive_wall(self):
        p = wave(self.image, wall=176)
        checks = {7: (0,153,0,114,64,384,0,1,0), 8: (6,154,128,119,0,448,0,1,4),
                  9: (6,156,0,117,0,448,10,2,4), 19: (6,171,0,117,0,448,10,2,4),
                  20: (4,171,128,117,0,448,9,3,5)}
        for tick in range(60):
            visit(p, sweep=True)
            self.assertEqual(bool(p.byte(WEAPON+14) & 128), 0 < tick < 8 or tick == 20, tick)
            if tick in checks:
                self.assertEqual(state(p), checks[tick], tick)
            active = int(tick < 21) + int(9 <= tick < 49) + int(19 <= tick < 59)
            self.assertEqual((p.byte(0xBDD), p.byte(0xC25)), (active, active), tick)
            for n, start in enumerate((9,19), 1):
                if not start <= tick < start+40:
                    continue
                at = WEAPON+64*n
                self.assertEqual((p.byte(at+11), p.word(at+5), p.word(at+8)),
                                 (128,154,119) if n == 1 else (128,169,117))
                self.assertEqual(p.byte(at+2), 4 if tick == start+39 else 2)
                if tick > start:
                    self.assertEqual(p.word(at+32), 0xBFB6 + 4*(p.byte(at+15) & 15))
            self.assertEqual(0x8088A2 in p.trace, tick in (10,20))
