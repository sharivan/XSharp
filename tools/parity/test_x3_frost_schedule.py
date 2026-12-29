"""P02. A saved pause stack, all X3 Frost task interruptions and the open gate at 828."""
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_scenes import FROST, load_scene
from native_x3_catfish_scheduler import WAIT, replay_tasks
from native_x3_frost_schedule import FROST_VECTORS, INITIAL, SAVED, from_pause


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


class FrostInputs(unittest.TestCase):
    def test_saved_high_wram_spans_and_sample_offsets(self):
        self.assertEqual(sum(length for _, length in SAVED), 1261)
        self.assertEqual(len(FROST_VECTORS), 22)
        self.assertEqual([t for t, v in FROST_VECTORS.items() if v.sample_pc is not None],
                         [757, 784, 828, 3985, 4337])


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA and private Catfish scenes")
class FrostSchedule(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, FROST)

    @unittest.skipUnless(os.environ.get(INITIAL), "Requires the private Frost Shield initial WRAM")
    def test_twelve_pause_return_visits_before_the_first_player_update(self):
        levels, saved = [], []
        for t, p in replay_tasks(self.image, self.scene, 1, 18, FROST_VECTORS, prepare=from_pause):
            levels.append(p.byte(0xB4))
            saved.append(p.word(0x34))
            self.assertEqual(p.byte(0x09CB), 116 + t)
            self.assertEqual(p.byte(0x09CC), 25 + max(0, t - 12))
            if t == 3:
                for pc, length in ((0xCD49, 512), (0xCFD8, 49), (0xCFE4, 80), (0xCB54, 224)):
                    self.assertEqual(p.trace.count(pc), length)
            if t == 4:
                self.assertEqual((p.trace.count(0xA39B), p.trace.count(0xA3A7)), (12, 384))
            if t in (11, 12):
                self.assertEqual(p.word(0x13A if t == 11 else 0x13C), 0x863D if t == 11 else 0x998E)
        self.assertEqual(levels, [0, 0, 0, 2, 4, 6, 8, 10, 12, 14] + [15] * 8)
        self.assertEqual(saved, [0x12B, 0x12B, 0x138] + [0x136] * 8 + [0x138] * 7)

    def test_cross_all_twenty_two_positions_without_patching_the_return_stack(self):
        positions, retained = [], []
        for first, last in (
            (730, 830), (2903, 2919), (3983, 3987),
            (4010, 4014), (4334, 4339), (4352, 4357),
        ):
            prior = self.scene.sample(first - 1)
            task, logic = prior[0x09CB], prior[0x09CC]
            for t, p in replay_tasks(self.image, self.scene, first, last, FROST_VECTORS):
                step = (p.byte(0x09CB) - task) & 255
                self.assertEqual((p.byte(0x09CC) - logic) & 255, step)
                self.assertIn(step, (0, 1))
                if not step:
                    retained.append(t)
                task, logic = p.byte(0x09CB), p.byte(0x09CC)
                if t + 1 in FROST_VECTORS:
                    v = FROST_VECTORS[t + 1]
                    positions.append(t + 1)
                    self.assertEqual(p.pc, v.sample_pc or v.pc)
                    self.assertEqual(p.byte(0x09CE), 0xFF)
                else:
                    self.assertEqual(p.pc, WAIT)
                if t == 756:
                    self.assertEqual((p.word(0x1C), p.a), (0x8231, 0x858E))
                if t in (783, 3984):
                    self.assertEqual((p.pc, p.s), (0x038FA4, 0x131))
                if t == 827:
                    self.assertEqual((p.pc, p.x), (0x00812E, 0x60))
                elif t == 828:
                    self.assertEqual(step, 1)
                elif t in (2910, 4011):
                    self.assertEqual((p.pc, p.word(0x34)), (0x00817F, 0x138))
                if t == 4336:
                    self.assertEqual((p.byte(0x1F), p.a), (0xEE, 0x910D))
        self.assertEqual(positions, list(FROST_VECTORS))
        self.assertEqual(retained, [t for t in positions if t != 828])


if __name__ == "__main__":
    unittest.main()
