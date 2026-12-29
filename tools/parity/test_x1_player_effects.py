"""Run the X1 dash fire caller and the wall-dust producer through retirement."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x1_bank81_actors import put_fields
from test_x1_bank83_weapons import PLAYER as P, WEAPON as W, Probe, asm

S = 0x1928


@unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'), 'Requires X1 USA')
class PlayerEffects(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game('X1')

    def test_dash_shot_uses_incoming_script_flags_before_the_new_pose(self):
        for flags, expected in ((0, 38), (1, 40), (2, 42), (65, 40), (130, 42)):
            p = Probe(self.image, d=P, db=0x86)
            put_fields(p, P, {15: flags, 0x67: asm.read(self.image, 0x86BAB8, 1)[0], 0x3B: 64})
            p.put(P+32, 0xBB38, 2)
            p.run(0x818946, stop=(0x818955,), hooks={0x8088CD: lambda _: None}, limit=6000)
            self.assertIn(0x81941E, p.trace)
            self.assertEqual((p.byte(W), p.byte(W+60)), (1, expected))

    def test_wall_slide_dust_checks_all_gates_before_its_one_random_draw(self):
        for water, delay, cycle, free in ((1, 0, 0, True), (0, 1, 0, True), (0, 0, 1, True),
                                          (0, 0, 3, True), (0, 0, 4, False)):
            p = Probe(self.image, d=P, db=0x86)
            put_fields(p, P, {0x70: water, 0x77: delay})
            p.put(0x0B9C, cycle)
            p.put(0x0BA6, 0x34B0, 2)
            if not free:
                for slot in range(S, 0x1D08, 32):
                    p.put(slot, 0x101, 2)
            p.run(0x819BB5, limit=8000)
            self.assertEqual((p.word(0x0BA6), p.word(S)), (0x34B0, 0 if free else 0x101))
            self.assertNotIn(0x849086, p.trace)

    def test_dust_uses_retained_fractions_and_survives_a_later_kick(self):
        for side in (0, 64):
            p = Probe(self.image, d=P, db=0x86)
            put_fields(p, P, {17: 0x62, 0x4E: side})
            put_fields(p, P, {5: 100, 8: 130}, 2)
            put_fields(p, S, {4: 77, 7: 39, 18: 4})
            p.put(0xBA6, 0x34B0, 2)
            p.run(0x819BB5, limit=8000)
            self.assertEqual((p.word(S), p.word(S+10), p.byte(S+17), p.word(0xBA6)), (1, 0x0D10, 34, 0x9E4E))
            self.assertEqual((p.word(S+5), p.word(S+8), p.byte(S+4), p.byte(S+7)),
                             (114 if side else 90, 142, 77, 39))
            for age in range(26):
                if age == 4:
                    p.put(P+2, 16)
                p.d = 0
                p.run(0x80D35B, stop=(0x80D37F,), limit=5000)
                if age == 25:
                    self.assertEqual(p.word(S), 0)
                    break
                step = sum(age >= start for start in (6, 11, 16, 19, 22, 24))
                remaining = (6, 11, 16, 19, 22, 24, 26)[step] - age
                self.assertEqual((p.word(S), p.byte(S+14), p.byte(S+15)), (0x101, 129 if age else 0, 128 if age == 24 else 0))
                self.assertEqual((p.byte(S+18), p.byte(S+19), p.word(S+20), p.byte(S+22), p.byte(S+23)),
                                 (2, remaining, 0xAE40 + step*3, 23, 131+step if step < 5 else 159))


if __name__ == '__main__':
    unittest.main()
