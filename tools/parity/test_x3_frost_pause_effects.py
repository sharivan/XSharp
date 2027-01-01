"""P02. Saved small effects and the X3 US recovery dispatch after the pause."""
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_x3_catfish_scheduler import TaskProbe, replay_tasks
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_frost_schedule import FROST_VECTORS, INITIAL, from_pause


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3 and Frost Shield")
class FrostPauseEffects(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, FROST)

    @unittest.skipUnless(os.environ.get(INITIAL), "Requires the initial full WRAM")
    def test_seven_gameplay_slots_replace_the_menu_without_touching_the_other_thirty_three(self):
        initial = self.scene.sample(0)
        rows = slice(0x1818, 0x18F8)
        tail = slice(0x18F8, 0x1D18)
        saved = Path(os.environ[INITIAL]).read_bytes()[0x1C840:0x1C920]
        # $00:CD89 and $00:CE33 reuse the first palette slot for a
        # body part. The second armor part is absent, leaving its latch clear.
        self.assertEqual((initial[0x1819], initial[0x1822], initial[0x1823]), (1, 0x33, 4))
        self.assertEqual((word(initial, 0x181D), word(initial, 0x1820)), (208, 49))
        self.assertEqual((saved[1], saved[10], saved[11]), (4, 0x33, 0x36))
        self.assertEqual((initial[0x1839], initial[0x1843]), (0, 0x35))
        # from_pause authenticates the full memory and only loads the
        # documented high-WRAM spans into the CPU before the first visit.
        for t, cpu in replay_tasks(self.image, self.scene, 1, 3, FROST_VECTORS, prepare=from_pause):
            row = self.scene.sample(t)
            self.assertEqual(cpu.trace.count(0xCB54), 224 if t == 3 else 0)
            self.assertEqual(row[rows], saved if t == 3 else initial[rows])
            self.assertEqual(row[tail], initial[tail])
        restored = self.scene.sample(3)
        for i, fractions in enumerate(((128, 88), (136, 128), (112, 48))):
            slot = 0x1858 + i * 32
            self.assertEqual((word(initial, slot), word(restored, slot)), (0x0100, 0))
            self.assertEqual((restored[slot + 4], restored[slot + 7]), fractions)

    def test_contact_publishes_new_armor_position_and_both_palette_programs_keep_dispatching(self):
        self.assertEqual(word(self.scene.sample(348), 0x0AED), 1939)
        for t, cpu in replay_tasks(self.image, self.scene, 349, 358, FROST_VECTORS):
            self.assertEqual(cpu.trace.count(0xDA7F), 1)
            self.assertEqual(cpu.trace.count(0x01836B), 2)
            self.assertEqual((cpu.word(0x0AED), cpu.word(0x0B2D)), (1942, 1942))
            self.assertEqual(cpu.trace.count(0xDB34), 40 if t < 358 else 0)
            self.assertEqual(cpu.trace.count(0x02FE6C), 2)
            self.assertEqual(cpu.byte(0x1838 + 19), 4 - (t - 347) % 4)

    def test_only_a_negative_header_advances_in_the_restricted_small_slot_pass(self):
        for header, remaining, calls in ((0x81, 1, 2), (0x01, 2, 1)):
            cpu = TaskProbe(self.image, self.scene.sample(349))
            cpu.put(0x1838, header)
            cpu.d, cpu.s = 0, 0x1FF
            cpu._status(0x30)
            cpu.run(0xDA1B, stop=(0xDA1E,), limit=4000)
            self.assertEqual(cpu.byte(0x1838 + 19), remaining)
            self.assertEqual(cpu.trace.count(0x02FE6C), calls)
