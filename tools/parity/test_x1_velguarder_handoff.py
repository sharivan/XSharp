"""Boundaries between Velguarder's charged reaction, release and Sigma's own bar."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_velguarder_handoff as probe


class Scope(unittest.TestCase):
    def test_distinct_reports_and_release_sites(self):
        self.assertNotEqual(probe.DEST, probe.intro.DEST)
        self.assertEqual(probe.FLAGS, (0xBD8, 0x1F0C, 0x1F13, 0x1F14, 0x1F17))
        self.assertEqual(probe.asm.offset(0x86D787), 0x35787)
        self.assertEqual(len({row[0] for row in probe.SITES}), len(probe.SITES))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to the approved image")
class Handoff(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = probe.asm.load_game("X1")
        cls.result = probe.describe(cls.image)
        cls.main, cls.earlier, cls.responses, cls.last, cls.capacities, cls.windows = cls.result

    def test_full_bar_sequence_both_orders(self):
        for walk, first in ((self.main, 362), (self.earlier, 364)):
            self.assertEqual([h.t for h in walk.hits], list(range(first, first + 341, 34)))
            self.assertEqual([h.hp for h in walk.hits], list(range(157, 129, -3)) + [128])
            self.assertEqual([(h.action, h.timer) for h in walk.hits], [(12, 33)] * 10 + [(0, 0)])
            self.assertEqual([(h.x, h.y) for h in walk.hits],
                             [(192, 191), (226, 191), (214, 191), (205, 192), (223, 191), (215, 191),
                              (219, 191), (217, 191), (205, 192), (223, 191), (201, 192)])

    def test_enemy_shot_retirement_and_reuse(self):
        slots = tuple(probe.ENEMY[:5])
        expected = [(489 + 2*i, slots[:i+1]) for i in range(5)]
        expected += [(548 + 2*i, slots[i+1:]) for i in range(5)]
        expected += [(562, slots[:1]), (612, ())]
        self.assertEqual(self.main.projectiles, expected)

    def test_reaction_without_damage_is_distinct_from_hit(self):
        self.assertEqual(len(self.responses), 68)
        for row in self.responses:
            charged = row.selector == 3
            self.assertEqual(row.armed, row.t in (385, 386))
            self.assertEqual(row.reacted, charged and row.t >= 385)
            self.assertEqual(row.damage, (3 if charged else 1) if row.t == 396 else 0)
            if row.reacted:
                self.assertEqual(row.remaining, 33)
            elif row.t == 396:
                self.assertEqual(row.remaining, 23)
            else:
                self.assertEqual(row.remaining, 395 - row.t)

    def test_player_hp_and_launch_sign(self):
        gates, velocities = self.last
        self.assertEqual(gates, [(0, 0xC04, 33, (0,) * 5), (1, 6, 0, (1,) * 5),
                                 (128, 0xC04, 33, (0,) * 5), (129, 6, 0, (1,) * 5)])
        self.assertEqual(velocities, [(-1, 640, 1152, 64), (0, -640, 1152, 64), (1, -640, 1152, 64)])
        p = self.main.before[735]
        self.assertEqual((p.word(probe.CHILD + 1), p.byte(probe.CHILD + 53), probe.flags(p)),
                         (6, 0, (1,) * 5))

    def test_burst_partial_complete_and_spare(self):
        self.assertEqual(self.capacities, [(0, 1, 0, 0, 0xB7A5), (1, 2, 1, 1, 0x743F),
                                          (15, 16, 15, 15, 0xE4D3), (16, 16, 16, 16, 0xB8C),
                                          (17, 16, 16, 16, 0xB8C), (29, 16, 16, 16, 0xB8C)])

    def test_earlier_child_publishes_before_parent_wait(self):
        sites = (0x82C938, 0x82D054, 0x82D0A4, 0x82D0DF, 0x88C585)
        self.assertEqual([self.main.times[a] for a in sites], [[702], [735], [770], [849], [850]])
        self.assertEqual([self.earlier.times[a] for a in sites], [[704], [737], [772], [851], [851]])
        p = self.main.before[850]
        self.assertEqual((p.byte(0x1F3F), p.word(probe.CHILD), p.byte(probe.ROOT + 1), p.word(0x1F0E)),
                         (0, 0, 6, probe.CHILD))

    def test_second_message_and_fill_parity(self):
        self.assertEqual(self.windows, [(False, 0, 1081, 1191, 1193, 1255, 1285),
                                        (True, 0, 1081, 1191, 1193, 1255, 1285),
                                        (True, 1, 1082, 1192, 1193, 1255, 1285),
                                        (True, 2, 1083, 1193, 1195, 1257, 1287)])
        self.assertEqual(self.main.times[0x88C678], list(range(1193, 1256, 2)))
        self.assertEqual([self.main.times[a] for a in (0x88C5AA, 0x88C5C6, 0x88C616)], [[970], [990], [1080]])

    def test_control_and_descriptor_change_on_different_visits(self):
        a, b = probe.ROOT, probe.CHILD
        p, q, r = self.main.before[1285], self.main.before[1286], self.main.result
        self.assertEqual([(cpu.byte(0xBAA), cpu.word(0x1F0E), cpu.word(a+32), cpu.byte(a+39))
                          for cpu in (p, q, r)], [(58, a, b, 160), (0, a, b, 160), (0, a, 0xD787, 32)])
        self.assertEqual((r.byte(a+38), r.byte(a+40), r.word(a+26), r.byte(a+51)), (10, 18, 0xFC00, 17))

    def test_regeneration(self):
        self.assertEqual(probe.DEST.read_text(encoding="utf-8"), probe.render(self.image, self.result))


if __name__ == "__main__":
    unittest.main()
