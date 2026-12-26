"""Regression probes for scheduling, WRAM writes, bank wraps and both output guards."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_resource_streams as streams
from native_probe import C, Probe


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in streams.WORKERS),
                     "Requires all three USA images")
class StreamCpu(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: streams.asm.load_game(g) for g in streams.WORKERS}

    def run_id(self, game, index, **kwargs):
        return streams.probe(game, self.images[game], index, **kwargs)

    def test_x1_first_poll_is_based_on_remaining_groups_before_decrement(self):
        cpu, polls = self.run_id("X1", 0x79, base=0x110)
        self.assertEqual(polls, [0x110+40, 0x110+296, 0x110+552])
        self.assertEqual((cpu.byte(0xF7), cpu.y, cpu.x), (0xA7, 0x812A, 0x430))
        self.assertEqual(self.run_id("X1", 0x0B)[1], [])

    def test_short_reference_ends_without_poll_or_debit(self):
        for g in ("X2", "X3"):
            cpu, polls = self.run_id(g, 0x0B, base=0x100)
            self.assertEqual(polls, [0x100, 0x110, 0x111, 0x114])
            self.assertEqual((cpu.byte(0xFE), cpu.x), (6, 0x120))
            self.assertEqual(cpu.word(0x7F8016), 0x100)
            self.assertEqual(self.run_id(g, 0x0B, base=0x7FE0)[0].x, 0x8000)

    def test_eighth_slot_exit_and_adjacent_copy_and_group_polls(self):
        for g, index, end, first, count in [("X2", 0x7C, 0x26BBF0, 10, 43),
                                            ("X3", 0x8C, 0x27FF64, 12, 75)]:
            cpu, polls = self.run_id(g, index)
            self.assertEqual(cpu.byte(0xF8) << 16 | cpu.y, end)
            self.assertEqual(cpu.byte(0xFE), 1)
            self.assertEqual(len(polls), count)
            same = [a for a, b in zip(polls, polls[1:]) if a == b]
            self.assertEqual(same[0], first)
        self.assertEqual(self.run_id("X3", 0xA6)[1], [0, 16, 18, 32, 46, 50, 50])

    def test_word_count_and_source_bank_survive_crossing(self):
        for g, index, end, count in [("X2", 0x92, 0x2780EA, 1504), ("X3", 0x8D, 0x288448, 1440)]:
            cpu, _ = self.run_id(g, index)
            self.assertEqual(cpu.x, count)
            self.assertEqual(cpu.byte(0xF8) << 16 | cpu.y, end)
            self.assertEqual(cpu.word(0xFB), 0)

    def test_x3_two_literal_job_has_no_minimum_tile_alignment(self):
        cpu, polls = self.run_id("X3", 0x22)
        self.assertEqual((cpu.x, polls, cpu.byte(0xFE)), (2, [0], 7))

    def test_validation_word_changes_nops_and_the_carry_saved_by_php(self):
        for g, nop in [("X2", 0xB2FD), ("X3", 0xB7CF)]:
            same, polls = self.run_id(g, 0x0B)
            other, visits = self.run_id(g, 0x0B, match=False)
            self.assertNotIn(nop, same.trace)
            self.assertGreater(other.trace.count(nop), 0)
            self.assertEqual(same.trace, [pc for pc in other.trace if pc != nop])
            self.assertEqual(polls, visits)
            changes = [(a, b) for a, b in zip(same.writes, other.writes, strict=True) if a != b]
            self.assertEqual(changes, [((0x2BD, 0x21), (0x2BD, 0x20))] * 2)
            self.assertEqual(same.p, other.p)

    def test_pending_event_saves_the_active_stack_without_retiring(self):
        for g, dest, expected, event, index in [
                ("X1", 0x808099, 0x2B2, 40, 0x79),
                ("X2", 0x0080F8, 0x2B5, 0, 0x0B),
                ("X3", 0x0080FB, 0x2B5, 0, 0x0B)]:
            w = streams.WORKERS[g]
            cpu = streams.WorkerProbe(g, self.images[g])
            cpu.put(0x98, index, 2)
            cpu.put(w.cursor-4, 1)
            cpu.put(cpu.status_address, 0x80)
            cpu.put(0xA0, 0x60)
            cpu.run(w.entry, stop=(dest,), limit=2000)
            self.assertEqual(cpu.polls, [event])
            self.assertEqual((cpu.word(0x90), cpu.word(0x94), cpu.s), (0x102, expected, expected))
            self.assertEqual((cpu.pc, cpu.m, cpu.ix, cpu.byte(w.cursor-4)), (dest, 16, 8, 1))
            self.assertEqual(cpu.word(w.cursor), 0)
            self.assertNotIn(w.retire, cpu.trace)

    def test_output_guard_can_leave_task_pending(self):
        for g, w in streams.WORKERS.items():
            ceiling = 0x8000 if g == "X1" else 0x8001
            cpu = Probe(self.images[g], db=w.directory >> 16, ix=16, x=ceiling-1)
            cpu.put(w.cursor-4, 1)
            cpu.run(w.guard-3, stop=(w.retire,))
            self.assertEqual((cpu.word(w.cursor), cpu.byte(w.cursor-4)), (ceiling-1, 0))
            cpu.x = ceiling
            cpu.put(w.cursor-4, 1)
            with self.assertRaisesRegex(ValueError, "Instruction limit"):
                cpu.run(w.guard-3, limit=4)
            self.assertEqual(cpu.trace[1:], [w.guard]*3)
            self.assertTrue(cpu.p & C)
            self.assertEqual((cpu.word(w.cursor), cpu.byte(w.cursor-4)), (ceiling-1, 1))


if __name__ == "__main__":
    unittest.main()
