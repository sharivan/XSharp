"""B353. Regress the first lethal request, conversion clock, player release and host signal."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_jedi_conversion as probe


BUILD = os.environ.get("XSHARP_TEST_JEDI_BUILD")


class ExitEvent(unittest.TestCase):
    def test_recorded_events_in_all_three_modes(self):
        rows = probe.host()
        self.assertEqual((len(probe.managed.SOURCES), len(rows)), (31, 3630))
        self.assertEqual(sum(" 1 Request " in line for line in rows), 6)
        for mode in ("direct", "sandbox", "campaign"):
            for hp in (0, 16):
                self.assertIn(f"{mode} {hp} 602 DYING False True 542 0 None False False", rows)
                self.assertIn(f"{mode} {hp} 603 DYING False False 543 1 "
                              f"{'Request' if hp else 'None'} {mode != 'direct'} False", rows)

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_JEDI_BUILD to rerun the compiled stage controls")
    def test_compiled_sandbox_campaign_and_direct(self):
        self.assertEqual(probe.host(BUILD), probe.host())


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to the approved X1 image")
class Conversion(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = probe.asm.load_game("X1")
        cls.study = probe.describe(cls.image)
        cls.clock = cls.study.visits

    def test_one_visit_changes_the_fatal_contact_on_both_sides(self):
        self.assertEqual(len(self.study.launches), 6)
        for side, x in ((-1, 153), (1, 183)):
            for u in (128, 129, 130):
                v = self.study.launches[u, side]
                self.assertEqual(v.initial, (2, 2, 32, x))
                self.assertEqual(v.weapon, (4, 1, x) if u == 128 else (6, 0, x))
                self.assertEqual((v.scans, v.reflect), (2, True) if u == 128 else (1, False))
                self.assertEqual(v.boss, (10, 8, 1, 32, 1, 0) if u == 128 else (12, 0, 0, 128, 0, 0))

    def test_restricted_weapon_pass_and_survivor_boundary(self):
        w = self.study.weapon
        self.assertEqual(w[130], (False, 1, 2, 153, 1))
        self.assertEqual(w[131], (False, 1, 6, 153, 1))
        self.assertEqual(w[132], (False, 1, 2, 157, 1))
        self.assertEqual([w[u] for u in range(133, 193)], [(True, 1, 2, 157, 1)] * 60)
        self.assertEqual(self.study.frontier, (0x849FBF, 16, 157, 0, 0))
        self.assertEqual(w[193], (False, 1, 2, 161, 1))
        self.assertEqual(w[225], (False, 1, 8, 289, 1))
        self.assertEqual(w[226], (False, 0, 0, 289, 0))

    def test_two_different_zero_tests_in_shared_defeat(self):
        rows = self.clock
        self.assertEqual(list(rows), list(range(130, 1197)))
        self.assertEqual([rows[u].timer for u in range(132, 192)], list(range(60, 0, -1)))
        changes = [u for u in range(131, 636) if rows[u].boss[:3] != rows[u-1].boss[:3]]
        self.assertEqual(changes, [131, 132, 192, 312, 314, 316, 318, 320, 322, 384, 505, 605, 635])
        for u, step, timer, count in ((192, 4, 120, 31), (384, 18, 90, 31),
                                       (474, 18, 0, 31), (475, 18, 0, 30), (504, 18, 0, 1),
                                       (505, 20, 40, 31), (544, 20, 1, 31), (545, 20, 2, 30),
                                       (605, 22, 30, 0), (634, 22, 1, 0)):
            v = rows[u]
            self.assertEqual((v.boss[2], v.timer, v.count), (step, timer, count))

    def test_new_task_despite_same_final_word(self):
        self.assertEqual(self.study.writes, [(64, 16), (66, 167), (67, 176), (64, 1), (65, 1)])
        self.assertEqual([(self.clock[u].events, self.clock[u].task, self.clock[u].boss[5])
                          for u in (504, 505, 507, 508)],
                         [(1, 257, 0), (2, 257, 1), (2, 257, 1), (2, 0, 128)])
        self.assertEqual(self.clock[508].hands, (2, 2))
        self.assertEqual(self.clock[508].effects, (2, 0, 0))
        p = self.study.saves[508]
        self.assertEqual((p.word(probe.ROOT+5), p.word(probe.ROOT+8)), (128, 62))
        self.assertEqual([p.word(s+10) for s in probe.sigma.HANDS], [0x6B, 0x806B])

    def test_step_14_retains_actor_and_uses_stage_12_exit(self):
        self.assertEqual(self.study.terminal, {hp: (14, 4, 0, False) for hp in (0, 16, 128, 144)})
        p = self.study.saves[635]
        self.assertEqual([p.byte(a) for a in (0xBD8, 0x1F0C, 0x1F49)], [0, 0, 0])
        self.assertEqual(self.clock[734].boss[:3], (14, 2, 0))
        self.assertEqual(self.clock[734].effects, (4, 0, 0))
        self.assertEqual([u for u, v in self.clock.items() if v.release], [1180])

    def test_preserve_existing_messages_while_assembling_wolf(self):
        self.assertEqual([self.clock[u].effects for u in (793, 1034, 1087)],
                         [(10, 8, 0), (10, 14, 6), (10, 14, 12)])
        p = self.study.saves[1087]
        self.assertEqual([p.byte(probe.sigma.SMALL[i]+10) for i in (1, 30)], [42, 42])
        self.assertEqual([p.word(s+10) for s in probe.EFFECTS], [0x43, 0x8043, 0x143])
        self.assertEqual([p.word(s+12) for s in probe.EFFECTS], [probe.ROOT]*3)

    def test_odd_ticks_and_delay_to_enable_hands(self):
        increments = [(u, v.boss[3]) for u, v in self.clock.items() if v.refill]
        self.assertEqual(increments, list(zip(range(1088, 1151, 2), range(129, 161), strict=True)))
        self.assertEqual(self.study.parity, ((0, 1088, 69, 129, True), (0, 1089, 70, 129, False),
                                             (1, 1088, 70, 128, False), (1, 1089, 71, 129, True)))
        self.assertEqual([self.clock[u].boss[4] for u in range(1150, 1180)], list(range(30, 0, -1)))
        v = self.clock[1180]
        self.assertEqual((v.boss, v.events, v.enabled), ((16, 0, 0, 160, 16, 128), 3, 1))
        self.assertEqual(v.draws, ((0x0EA8, 0x28B3), (0x0EE8, 0x7A2D)))
        self.assertEqual(v.seed, 0x6E9B)

    def test_three_choices_from_order_alone(self):
        self.assertEqual(len(self.study.controls), 12)
        for u in range(1193, 1197):
            self.assertEqual(self.study.controls[0, u], self.clock[u])
        self.assertEqual(self.clock[1193].draws, ((0x0EA8, 0xA2DD), (0x0EE8, 0xE8C5)))
        self.assertEqual(self.clock[1193].seed, 0xBA7F)
        for hold, action, count, request, hands in ((0, 4, 30, 0, (2, 8)), (1, 2, 0, 1, (6, 8)),
                                                    (2, 6, 60, 0, (2, 8))):
            v = self.study.controls[hold, 1196]
            starts = next(u for u in range(1193, 1197) if self.study.controls[hold, u].hands[1] == 8)
            self.assertEqual(starts, 1193+hold)
            self.assertEqual((v.boss[1], v.boss[4], v.request, v.hands), (action, count, request, hands))
        self.assertEqual(self.clock[1196].draws, ((0x0E68, 0x8F3D), (0x0E68, 0xADEA),
                                                  (0x0E68, 0x09F3), (0x0EA8, 0x1D10)))
        self.assertEqual(self.study.saves[1196].byte(0x1F42), 29)

    def test_regeneration(self):
        self.assertEqual(probe.DEST.read_text(encoding="utf-8"), probe.render(self.image, self.study))


if __name__ == "__main__":
    unittest.main()
