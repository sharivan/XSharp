"""X3 stage 00 script, from the checkpoint-six panel through the last window.

Run the original dispatch instructions on the project image. Each count is
an admitted visit. Scheduled resets, uploads and external signals are marked
explicitly. No task delay is converted into a displayed frame count.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe, Z


COMPLETE = __name__ == "__main__" and "--complete" in sys.argv


def boundary(cpu):
    """Leave an external call's effects outside the controlled visit."""


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class ScriptedWindows(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def scene(self, step, substep=0):
        p = Probe(self.image, db=6)
        p.put(0x3A, step)
        p.put(0x3B, substep)
        return p

    def visit(self, p, *, entry=0x9115, calls=None, stop=()):
        hooks = {0xE97B: boundary}
        hooks.update(calls or {})
        p.run(entry, hooks=hooks, stop=stop, limit=12000)
        self.assertEqual((p.d, p.db, p.m, p.ix), (0, 6, 8, 8))
        if entry == 0x9115 and not stop:
            self.assertEqual(p.pc, 0x911A)

    @staticmethod
    def rgb(p):
        return tuple(p.byte(index) for index in range(0xCB, 0xCE))

    def test_shared_wait_uses_unsigned_byte_and_never_clears_the_adjacent_substep(self):
        for step, count in ((4, 0), (10, 96), (16, 32)):
            p = self.scene(step, 0x82)
            p.put(0xD9, count)
            for remaining in range((count or 256) - 1, -1, -1):
                self.visit(p)
                self.assertIn(0x91D2, p.trace)
                self.assertEqual((p.byte(0xD9), p.byte(0x3A), p.byte(0x3B)),
                                 (remaining, step + 2 * (remaining == 0), 0x82))
                self.assertEqual(p.branch_results[0x91D4], 2 if remaining else 1)

    def test_three_uploads_per_panel_and_two_different_long_index_arguments(self):
        for step, groups, selectors, after in (
            (8, (0x50, 0x38, 0xC8), (0x1C4, 0x11C), 0x0208),
            (12, (0xB8, 0xB4, 0xB6), (0x174, 0x11C), 0x000E),
        ):
            p = self.scene(step)
            events = []
            hooks = {
                0xA52B: lambda c: events.append("reset"),
                0x8162: lambda c: events.append("yield"),
                0xB47A: lambda c: events.append(("group", c.y, c.ix)),
                0x01805B: lambda c: events.append(("selector", c.y, c.ix)),
            }
            self.visit(p, calls=hooks)
            pair = [("selector", y, 16) for y in selectors]
            staged = [item for y in groups for item in (("group", y, 8), "yield")]
            self.assertEqual(events, pair + ["yield"] + staged if step == 8 else ["reset"] + staged + pair)
            self.assertEqual(p.word(0x3A), after)
            if step == 8:
                self.assertEqual((p.word(0xB5), p.word(0xB7), p.word(0xBB)), (256, 24, 0xFFE0))
                self.assertEqual(p.byte(0x1F22), 4)
                self.assertIn(0x95BD, p.trace)
            else:
                self.assertEqual((p.byte(0xD8), p.word(0xDE), p.word(0xE0)), (48, 64, 159))
                self.assertEqual(p.word(0x72), 0x8675)
                self.assertNotIn(0x95BD, p.trace)

    def test_sixth_checkpoint_channel_gate_and_the_separate_task_status(self):
        p = self.scene(8, 2)
        self.visit(p)
        self.assertEqual((p.byte(0x3B), p.byte(0xD8), self.rgb(p)), (4, 48, (31, 31, 31)))
        self.assertEqual(p.word(0x72), 0x8675)
        for count in reversed(range(48)):
            self.visit(p)
            self.assertEqual((p.byte(0x3B), p.byte(0xD8)), (4, count) if count else (6, 4))
        self.assertEqual(p.byte(0xD9), 128)
        self.assertIn(0x07FC50, p.trace)

        # Run the subdispatch directly. Its tail would enter object processing.
        p.put(0xBB, 0xFFFF, 2)
        p.put(0x1E60, 0x403, 2)
        for tick, signal, color in ((7, 0, 31), (8, 0, 30), (16, 1, 31)):
            p.put(0x9CB, tick)
            p.put(0x1F50, signal)
            self.visit(p, entry=0x91F2, calls={0xD957: boundary}, stop=(0xDD59,))
            self.assertEqual(self.rgb(p), (color,) * 3)
            self.assertEqual(p.byte(0x3B), 8 if signal else 6)
        self.assertEqual((p.word(0xBB), p.word(0x1E60)), (1, 0x405))

        p.put(0xB6, 0xB7)
        p.put(0x1F50, 0)
        self.visit(p)
        self.assertEqual((p.byte(0xB6), self.rgb(p)), (0xB7, (31,) * 3))
        p.put(0x1F50, 1)
        for tick in range(1, 63):
            p.put(0x9CB, tick)
            self.visit(p)
            self.assertEqual((p.byte(0xB6), self.rgb(p)), (0, (31 - tick // 2,) * 3))
            self.assertEqual(p.byte(0x3B), 8 if tick < 62 else 10)
        for busy, substep in ((1, 10), (0, 12)):
            p.put(0x60, busy)
            self.visit(p)
            self.assertEqual(p.byte(0x3B), substep)
        self.assertEqual(p.byte(0x70), 1)

    def test_panel_fades_post_at_32_before_decrement_with_different_reloads(self):
        for step, sub, duration, delay in ((8, 12, 128, 96), (14, 4, 192, 32)):
            p = self.scene(step, sub)
            p.put(0xD9, duration)
            p.put(0x1F36, 0x43)
            p.put(0xB9, 16, 2)
            for timer in range(duration, 0, -1):
                scroll = p.word(0xB9)
                self.visit(p)
                self.assertEqual((0x867B in p.trace, p.word(0x72)), (timer == 32, 0x8687 if timer <= 32 else 0))
                self.assertEqual(p.byte(0xD9), timer - 1 if timer > 1 else delay)
                self.assertEqual(p.word(0xB9), (scroll - (8 if step == 14 else 0)) & 65535)
            self.assertEqual(p.word(0x3A), step + 2)
            self.assertEqual(p.byte(0x1F36), 0x80 if step == 8 else 0x43)

    def test_intervening_scroll_runs_before_the_signal_including_waiting_visits(self):
        p = self.scene(14)
        p.put(0xD8, 48)
        p.put(0xB9, 1, 2)
        for tick in range(1, 52):
            p.put(0x60, int(tick < 51))
            self.visit(p)
            self.assertEqual(p.word(0xB9), (1 - 8 * tick) & 65535)
            self.assertEqual(p.byte(0x3B), 0 if tick < 48 else 2 if tick < 51 else 4)
        self.assertEqual(p.byte(0xD9), 192)

    def test_last_panel_visits_from_activation_until_exit(self):
        p = self.scene(18)
        loaded = []
        self.visit(p, calls={0xA52B: boundary, 0xA54F: lambda c: loaded.append(c.byte(0x1FB5))})
        self.assertEqual((p.word(0x3A), p.byte(0x1F22), p.byte(0x1F2A), loaded), (20, 4, 1, [1]))
        self.assertEqual((p.word(0x9E0), p.byte(0xC1)), (0x400, 4))
        delays = []
        calls = {0x816E: lambda c: delays.append(c.a & 255)}
        # Keep one real common processing pass per phase. The optional full
        # run executes each pass up to the separate $DD59 tail.
        reached = set()
        changes = []
        for tick in range(797):
            before = p.byte(0x3B)
            if before in reached and not COMPLETE:
                calls[0xD957] = boundary
            else:
                calls.pop(0xD957, None)
            self.visit(p, entry=0x9400, calls=calls, stop=(0xDD59,))
            if 0xD957 in p.trace:
                reached.add(before)
            if 47 <= tick <= 555:
                self.assertEqual(p.pc, 0xDD59)
            if p.byte(0x3B) != before:
                changes.append((tick, p.byte(0x3B)))
            if tick == 1:
                self.assertEqual((p.word(0xD8), p.word(0x9E0)), (0xFF40, 0x480))
            if 46 <= tick <= 302:
                self.assertEqual((p.byte(0xD9), p.byte(0x1F55)), ((46 - tick) & 255, int(tick < 302)))
            if 303 <= tick <= 512:
                self.assertEqual(p.word(0x9E0), max(0x13C, 0x480 - 4 * (tick - 302)))
            if 513 <= tick <= 555:
                self.assertEqual((p.word(0xE0), 0x95DC in p.trace),
                                 (max(159, 201 - (tick - 512)), tick < 555))
            if tick >= 556:
                self.assertEqual((p.byte(0xD9), p.word(0x72)), (796 - tick, 0x8687))
        self.assertEqual(changes, [(0, 2), (1, 4), (46, 6), (302, 8), (512, 10),
                                   (555, 12), (556, 14), (796, 0)])
        self.assertEqual((p.word(0x3A), delays, reached), (22, [8], {2, 6, 8, 10}))
        self.visit(p, stop=(0xA52B,))
        self.assertEqual(p.pc, 0xA52B)
        self.assertEqual((p.byte(0x39), p.word(0x3A), p.byte(0xC1)), (4, 0, 19))
        self.assertEqual((p.word(0xC9), self.rgb(p)), (0, (0, 0, 0)))

    def test_busy_slots_delay_two_different_substeps(self):
        for sub in (2, 12):
            p = self.scene(20, sub)
            p.put(0x60, 3)
            p.put(0xD9, 0x51)
            self.visit(p, entry=0x9400, calls={0xD957: boundary}, stop=(0xDD59,))
            self.assertEqual((p.byte(0x3B), p.byte(0xD9)), (sub, 0x51))
            self.assertEqual(p.pc, 0x947A if sub == 2 else 0xDD59)
            self.assertEqual(0x95ED in p.trace, sub == 12)
            p.put(0x60, 0)
            self.visit(p, entry=0x9400, calls={0x816E: boundary})
            self.assertEqual((p.byte(0x3B), p.byte(0xD9)), (sub + 2, 0xFF if sub == 2 else 0xF0))

    def test_vertical_gate_checks_the_preceding_word_with_bmi(self):
        for value, after, advance in ((319, 319, True), (320, 316, False), (321, 317, False),
                                      (0x813F, 0x813B, False), (0x8140, 0x8140, True)):
            p = self.scene(20, 8)
            p.put(0x9E0, value, 2)
            self.visit(p, entry=0x9400, calls={0xD957: boundary}, stop=(0xDD59,))
            self.assertEqual((p.word(0x9E0), p.byte(0x3B)), (after, 10 if advance else 8))
            self.assertEqual(p.branch_results[0x94D5], 2 if advance else 1)

    def test_flash_wait_retries_zero_and_holds_both_short_channels_on_the_last_long_tick(self):
        p = self.scene(20, 6)
        # Seed zero returns a zero delay, so the next visit draws again.
        for _ in range(2):
            self.visit(p, entry=0x95ED)
            self.assertIn(0x04BE35, p.trace)
            self.assertEqual((p.byte(0xD8), self.rgb(p)), (0, (0, 0, 0)))
        p.put(0x9D6, 0x0102, 2)
        self.visit(p, entry=0x95ED)
        self.assertEqual((p.word(0x9D6), p.byte(0xD8), self.rgb(p)), (0x0305, 5, (0, 0, 0)))
        for delay in reversed(range(5)):
            self.visit(p, entry=0x95ED)
            self.assertNotIn(0x04BE35, p.trace)
            self.assertEqual((p.byte(0xD8), self.rgb(p)), (delay, (0, 0, 0) if delay else (10, 2, 2)))
        for tick in range(1, 11):
            self.visit(p, entry=0x95ED)
            self.assertNotIn(0x04BE35, p.trace)
            self.assertEqual(self.rgb(p), (10 - tick, max(2 - tick, 0), max(2 - tick, 0)))
        # With asymmetric inputs the second channel alone guards the third.
        for green, blue, expected in ((0, 8, (0, 0, 8)), (1, 0, (0, 0, 255))):
            p.put(0xCB, 1)
            p.put(0xCC, green)
            p.put(0xCD, blue)
            self.visit(p, entry=0x95ED)
            self.assertEqual(self.rgb(p), expected)

    def test_independent_color_task_has_an_extra_map_yield_between_both_ramps(self):
        p = self.scene(0)
        waits = []

        def record(cpu):
            waits.append((cpu.trace[-1], self.rgb(cpu), cpu.a & 255))

        self.visit(p, entry=0x9668, calls={0x8162: record, 0x816E: record}, stop=(0x815A,))
        self.assertEqual(p.pc, 0x815A)
        self.assertEqual([pc for pc, _, _ in waits],
                         [0x966E] + [0x968D] * 31 + [0x906C, 0x96A8] + [0x96B4] * 31)
        self.assertEqual(waits[33], (0x96A8, (31,) * 3, 31))
        self.assertEqual([color for _, color, _ in waits[1:32]], [(i,) * 3 for i in range(1, 32)])
        self.assertEqual([color for _, color, _ in waits[34:]], [(i,) * 3 for i in reversed(range(31))])
        self.assertEqual((p.word(0xC9), p.byte(0xC1)), (0x3F00, 19))

    def test_scroll_task_compares_the_previous_sample_after_yield(self):
        for stage, target, wrong in ((7, 0x300, 0xF00), (8, 0xF00, 0x300), (9, 0x300, 0xF00)):
            p = self.scene(0)
            p.put(0x1FAE, stage)
            p.put(0xB5, target + 1, 2)
            samples = []
            updates = iter((wrong, target, 0x89AB))

            def next_scroll(cpu):
                samples.append(cpu.word(0xBD))
                cpu.put(0xB5, next(updates), 2)

            self.visit(p, entry=0x96BF, calls={0x8162: next_scroll}, stop=(0x815A,))
            self.assertEqual(samples, [target + 1, wrong, target])
            self.assertEqual((p.pc, p.word(0xB5), p.word(0xBD)), (0x815A, 0x89AB, target))
            self.assertEqual((p.byte(0xC1), p.byte(0xCE), p.word(0xBF)), (23, 9, 0xFFFF))
            self.assertEqual((p.branch_results[0x96E1], p.branch_results[0x96F1], p.p & Z), (3, 3, Z))

    def test_eight_triplets_admit_only_the_slots_still_free(self):
        slots = [0x1818 + 32 * index for index in range(40)]
        rows = ((34, 168, 33), (36, 152, 35), (38, 136, 35), (40, 120, 35),
                (222, 168, 33), (220, 152, 35), (218, 136, 35), (216, 120, 35))
        for free in (0, 3, 8, 40):
            p = self.scene(8, 4)
            p.put(0xD8, 1)
            p.put(0x1E5D, 0xFFF0, 2)
            p.put(0x1E60, 0x100, 2)
            occupied = slots[:40 - free]
            for slot in occupied:
                p.put(slot + 1, 1)  # high byte alone makes the word busy
            self.visit(p)
            self.assertEqual((p.trace.count(0x02D859), p.byte(0x3B)), (8, 6))
            for slot in occupied:
                self.assertEqual((p.word(slot), p.word(slot + 10)), (256, 0))
            available = slots[len(occupied):]
            for slot, (dx, dy, variant) in zip(available, rows):
                observed = tuple(p.word(slot + i) for i in (0, 2, 5, 8, 10, 12, 17))
                self.assertEqual(observed, (1, 0x11E, dx - 16, 256 + dy, 16 + (variant << 8), 0x1F55, 63))
            for slot in available[8:]:
                self.assertEqual(p.word(slot), 0)

    def test_coordinates_draw_twice_even_when_the_sixteen_tick_gate_is_closed(self):
        for tick in (7, 8, 15, 16):
            enabled = tick == 16
            p = self.scene(20, 6)
            p.put(0x9CB, tick)
            p.put(0x9D6, 0x1234, 2)
            p.put(0x1E5D, 0x250, 2)
            p.put(0x1E60, 0x602, 2)
            for entry, left, top, seed in ((0x07FCAB, 0x6A, 0xCD, 0xA30D), (0x07FCCF, 0xE6, 0xB3, 0xBDB3)):
                p.run(entry, limit=2000)
                self.assertEqual((p.word(0), p.word(2)), (left + 0x250, top + 0x602))
                self.assertEqual((p.trace.count(0x04BE35), p.word(0x9D6)), (2, seed))
                self.assertEqual((p.m, p.ix, 0x04D6AE in p.trace), (8 if enabled else 16, 8, enabled))
                self.assertEqual(p.word(4), 0x508 if enabled else 0)
            self.visit(p, entry=0x07FD0D)
            self.assertEqual(0x07FD61 in p.trace, tick in (8, 16))

    def test_eight_tick_emission_draw_depends_on_capacity_after_the_first_two_calls(self):
        for tick in (7, 8, 15, 16):
            for free in (0, 1, 2, 3):
                p = self.scene(20, 6)
                p.put(0x9CB, tick)
                p.put(0x9D6, 0x1234, 2)
                p.put(0xD8, 6)  # keep the independent flash from drawing
                for i in range(40 - free):
                    p.put(0x1819 + i * 32, 1)
                self.visit(p, entry=0x9400, calls={0xD957: boundary}, stop=(0xDD59,))
                attempts = {7: 0, 8: 1, 15: 0, 16: 3}[tick]
                draws = 4 if attempts == 0 else 6 if free >= attempts else 5
                self.assertEqual(p.trace.count(0x02D859), attempts)
                self.assertEqual((p.trace.count(0x04BE35), p.word(0x9D6)),
                                 (draws, {4: 0xBDB3, 5: 0x39EC, 6: 0xAD99}[draws]))
                self.assertEqual((p.byte(0xD8), p.byte(0xD9)), (5, 255))


if __name__ == "__main__":
    if COMPLETE:
        sys.argv.remove("--complete")
    unittest.main()
