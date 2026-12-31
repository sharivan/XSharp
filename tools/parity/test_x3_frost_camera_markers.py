"""P02. X3 US stage 05 type-two marker release at the live scroll edge."""
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_scheduler import TaskProbe, replay_tasks
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_frost_schedule import FROST_VECTORS
from test_x3_camera_follow import SCROLL, put
from test_x3_camera_rectangles import SLOTS, visit


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
CROSSINGS = ((103, 1470, 1473, (0x1D28, 0x1D38)), (264, 1728, 1730, (0x1D18,)),
             (712, 1728, 1729, (0x1D18,)))


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3 and Frost Shield")
class FrostCameraMarkers(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, FROST)

    def test_complete_tasks_run_the_origin_test_and_free_before_the_band_scan(self):
        for t, old, new, leaving in CROSSINGS:
            with self.subTest(sample=t):
                before, after = self.scene.sample(t - 1), self.scene.sample(t)
                self.assertEqual((old, new), (word(before, SCROLL[0]), word(after, SCROLL[0])))
                # Start at the scheduler with one preceding observation. replay_tasks
                # checks the whole low-WRAM result against the independent recording.
                (_, cpu), = replay_tasks(self.image, self.scene, t, t, FROST_VECTORS)
                begin = cpu.trace.index(0xDA23)
                end = cpu.trace.index(0xDA30)
                calls = cpu.trace[begin:end]
                self.assertEqual(tuple(a for a in SLOTS if before[a] and not after[a]), leaving)
                self.assertEqual(calls.count(0x02D58A), sum(bool(before[a]) for a in SLOTS))
                self.assertEqual(calls.count(0x02D917), len(leaving))
                self.assertEqual(calls.count(0x03C47D), int(t == 103))
                self.assertEqual(calls.count(0x39BF97), 2 if t == 103 else 1)
                self.assertLess(end, cpu.trace.index(0xDE3A))

    def test_old_scroll_or_held_visit_keeps_both_kinds_of_marker(self):
        for t, old, new, leaving in CROSSINGS:
            before = self.scene.sample(t - 1)
            for x, held in ((old, False), (new, True), (new, False)):
                with self.subTest(sample=t, scroll=x, held=held):
                    cpu = TaskProbe(self.image, before)
                    cpu.put(0x1F2A, int(held))
                    put(cpu, SCROLL, (x, word(before, SCROLL[1])))
                    visit(cpu)
                    removed = tuple(a for a in SLOTS if before[a] and not cpu.byte(a))
                    self.assertEqual(removed, () if held or x == old else leaving)
                    self.assertEqual(0x02D58A in cpu.trace, not held)
