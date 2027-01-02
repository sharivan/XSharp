"""X1 fortress approach. Exercise the movement dispatch and inclusive player contact."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe


B = 0xEE8


def movement(image, phase, sub, speed, *, side=0, floor=4, marker=0, dx=-80, timer=4, cursor=0xA4EF):
    p = Probe(image, db=0x86, d=B)
    for offset, value in ((1, 2), (2, phase), (3, sub), (15, marker), (17, side),
                          (19, timer), (22, 1), (31, 8 if phase == 2 else 16), (43, floor),
                          (52, 5), (53, 5), (55, side)):
        p.put(B + offset, value)
    for offset, value in ((5, 1216), (8, 689), (20, cursor), (26, speed & 65535)):
        p.put(B + offset, value, 2)
    p.put(0xBAD, 1216 + dx, 2)
    p.run(0x888F91, stop=(0x888F96,))
    if p.pc != 0x888F96:
        raise ValueError("Missing return to the viewport check")
    return (p.byte(B + 2), p.byte(B + 3), p.byte(B + 55),
            (p.word(B + 5) - 1216) * 256 + p.byte(B + 4), (p.word(B + 26) ^ 32768) - 32768)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class FortressApproach(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_chase_integrates_before_clamping_and_reverses_only_after_cruise(self):
        def visit(*args, **kw):
            return movement(self.image, *args, **kw)

        self.assertEqual((0, 2, 0, 0, 0), visit(0, 0, -448))
        self.assertEqual((0, 2, 0, -16, -16), visit(0, 2, 0, dx=4))
        self.assertEqual((0, 4, 0, -448, -448), visit(0, 2, -432))
        self.assertEqual((0, 2, 64, 448, 448), visit(0, 2, 432, side=64, dx=80))
        self.assertEqual((0, 4, 64, 464, 448), visit(0, 2, 448, side=64, dx=80))
        self.assertEqual((2, 0, 0, 0, -448), visit(0, 4, -448, dx=0))
        self.assertEqual((0, 4, 64, 448, 448), visit(0, 4, 448, side=64, dx=0))

    def test_brake_includes_the_last_step_and_waits_for_the_turn_marker(self):
        def visit(*args, **kw):
            return movement(self.image, 2, *args, **kw)

        self.assertEqual((2, 2, 0, 0, -448), visit(0, -448))
        self.assertEqual((2, 2, 0, -64, -64), visit(2, -72))
        self.assertEqual((2, 4, 0, -56, 0), visit(2, -64))
        self.assertEqual((2, 4, 0, 0, 0), visit(2, -136, floor=6))
        self.assertEqual((2, 4, 0, 0, 0), visit(4, 0, timer=1, cursor=0xA4FD))
        self.assertEqual((0, 0, 64, 0, 0), visit(4, 0, marker=128))

    def test_contact_runs_with_the_body_descriptor_before_the_weapon_scans(self):
        for miner, limit in ((False, 20), (True, 17)):
            for direction in (-1, 1):
                for distance in (limit, limit + 1):
                    p = Probe(self.image, d=B, db=0x86, m=16 if miner else 8)
                    if miner:
                        p.run(0x83CE8B, stop=(0x83CE92,))
                    for address, value in ((B + 5, 1216), (B + 8, 689), (0xBAD, 1216 + direction * distance),
                                           (0xBB0, 687), (0xBC8, 0xA552)):
                        p.put(address, value, 2)
                    p.put(B + 14, 0x81)
                    p.put(B + 17, 64 if direction > 0 else 0)
                    p.put(B + 38, 3 if miner else 2)
                    p.put(B + 39, 8 if miner else 6)
                    p.put(0xBCF, 16)
                    exit_pc = 0x83CE40 if miner else 0x888FB0
                    p.run(0x83CE3C if miner else 0x888FA5, stop=(0x849D07, exit_pc))
                    self.assertEqual(0xCF71 if miner else 0xC8A3, p.word(B + 32))
                    self.assertEqual(0x849D07 if distance == limit else exit_pc, p.pc)

    def test_pickaxe_solver_uses_each_player_center_on_the_throw_visit(self):
        from test_x3_launch_solver import LaunchProbe
        for mx, my, px, py, expected in (
                (1194, 604, 1084, 536, (-789, 1317)),
                (1232, 684, 1122, 680, (-517, 1446)),
                (1194, 604, 1149, 687, (-112, 1531)),
                (1232, 684, 1203, 687, (-37, 1535))):
            p = LaunchProbe(self.image, "X1", d=0x0E68)
            for a, v in ((p.d + 5, mx), (p.d + 8, my), (0xBAD, px), (0xBB0, py)):
                p.put(a, v, 2)
            p.run(0x83CEE4, limit=5000)
            self.assertEqual((mx - 20, my - 12), (p.word(0x142D), p.word(0x1430)))
            self.assertEqual(expected, p.pair(0x1442))


if __name__ == "__main__":
    unittest.main()
