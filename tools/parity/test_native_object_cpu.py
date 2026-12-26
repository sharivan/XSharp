"""Object set task, scatter suspension and palette publication on the pinned CPUs."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_object_programs as obj
from native_probe import Probe


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in obj.PROFILES),
                     "Requires all three USA images")
class ObjectTasks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: obj.asm.load_game(g) for g in obj.PROFILES}
        cls.reports = {g: obj.catalogue(g, im) for g, im in cls.images.items()}

    def set_probe(self, g, stage, selector, wait=1):
        return obj.probe_set(g, self.images[g], self.reports[g], stage, selector, wait=wait)

    def test_two_additional_busy_visits_per_record_do_not_change_queue_or_color_writes(self):
        for g, index in [("X1", 0), ("X2", 0), ("X3", 2)]:
            cpu, batches = self.set_probe(g, 0, index)
            more, extra = self.set_probe(g, 0, index, 3)
            self.assertEqual(cpu.writes, more.writes)
            self.assertEqual([b for b in batches if b[1]], [b for b in extra if b[1]])
            count = sum(0x7F8200 <= a < 0x7F8300 for a, _ in cpu.writes)
            self.assertGreater(count, 0)
            self.assertEqual(len(extra)-len(batches), 2*count)
            self.assertEqual(more.byte(0x7F830A), 4)

    def test_empty_lists_still_override_fixed_slot_and_retire(self):
        for g, i, j in [("X1", 13, 0), ("X2", 0, 4), ("X3", 1, 10)]:
            cpu, visits = self.set_probe(g, i, j)
            self.assertEqual(visits, [])
            self.assertEqual(cpu.byte(0x7F830A), 4)
            self.assertEqual(cpu.byte(0xA1), 0)
            self.assertNotIn(obj.PROFILES[g].scatter, cpu.trace)

    def test_marker_can_follow_a_budget_wait_without_new_descriptors(self):
        script = self.reports["X1"]["scatter"][0]
        _, visits = obj.probe_script("X1", self.images["X1"], script)
        self.assertEqual([(used, len(rows)) for used, rows in visits],
                         [(32, 1), (0, 0), (32, 1), (0, 0), (32, 1), (0, 0), (16, 1)])

    def test_exact_destination_bypass_and_tile_metadata(self):
        for g in obj.PROFILES:
            script = self.reports[g]["scatter"][0]
            for destination in (0x7FF0, 0x8000, 0x8010):
                cpu, visits = obj.probe_script(g, self.images[g], script, dest=destination)
                bypass = g != "X1" and destination == 0x8000
                self.assertEqual(any(rows for _, rows in visits), not bypass)
                self.assertEqual(cpu.byte(0x7F8200), destination >> 4 & 255)
                self.assertEqual(cpu.byte(0x4A), destination >> 12)
        self.set_probe("X2", 0, 10)
        self.set_probe("X2", 2, 3)
        self.set_probe("X3", 0, 15)

    def test_artificial_last_page_overflow_leaves_a_carry_only_in_x1_cursor_addition(self):
        for g, p in obj.PROFILES.items():
            cpu = Probe(self.images[g], db=p.root >> 16, ix=16)
            cpu.put(0x48, 0xFF00, 2)
            cpu.run(p.scatter, hooks={p.suspend: lambda c: (c.put(p.cursor, 0), c.put(p.budget, 0))},
                    limit=2048)
            self.assertEqual(cpu.byte(p.cursor), 9 if g == "X1" else 8)

    def test_adjustment_and_empty_program_both_mark_palette_pending(self):
        for g in obj.PROFILES:
            programs = self.reports[g]["palettePrograms"]
            first = obj.probe_palette(g, self.images[g], programs[8], 0)
            high = obj.probe_palette(g, self.images[g], programs[8], 128)
            colors = lambda c: [(a, v) for a, v in c.writes if 0x300 <= (a & 65535) < 0x500]
            self.assertEqual(colors(first), colors(high))
            self.assertTrue(colors(first))
            empty = obj.probe_palette(g, self.images[g], programs[6])
            self.assertEqual((colors(empty), empty.byte(0xA1)), ([], 1))

    def test_selected_overlength_requests_are_visible_before_any_dma(self):
        for game, stage, selection in [("X1", 2, 3), ("X2", 3, 5), ("X3", 0, 10)]:
            cpu, queue = self.set_probe(game, stage, selection)
            self.assertTrue(any(rows for _, rows in queue))
            self.assertFalse(any((a & 65535) == 0x420B for a, _ in cpu.writes))


if __name__ == "__main__":
    unittest.main()
