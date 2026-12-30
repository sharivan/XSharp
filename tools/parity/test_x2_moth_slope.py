"""P01 to B94. Check slope-jumps origins, partial writes and retained posts."""
from dataclasses import replace
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_moth_slope as slope
from native_x3_poll_clock import elapsed_ticks, retirement


def receipt():
    return json.loads(slope.DEST.with_suffix(".json").read_bytes())


class SlopeClock(unittest.TestCase):
    def test_partial_stack_word_counts_only_the_committed_high_byte(self):
        low = bytes([0x55])*slope.LOW
        sp = 0x2BE
        for elapsed in (24, 26, 28, 30):
            updated = slope.push_sample(low, sp, 0x2345, elapsed)
            self.assertEqual(updated[sp-1:sp+1], bytes([0x55, 0x23]))
            self.assertEqual(updated[:sp]+updated[sp+1:], low[:sp]+low[sp+1:])
        self.assertEqual(low[sp-1:sp+1], bytes([0x55, 0x55]))
        for elapsed in (20, 22, 32):
            with self.assertRaises(ValueError):
                slope.push_sample(low, sp, 0x2345, elapsed)

    def test_fractional_progress_selects_the_next_interrupt_pc(self):
        phase = slope.moth.vblank_phase(1, 3502136336).at(322)
        self.assertEqual((phase.origin, phase.odd), (3616850820, False))
        with self.assertRaisesRegex(ValueError, "divider phase"):
            retirement(138, 8889)
        self.assertEqual(elapsed_ticks(3617066334, 3617075880), 8890)
        self.assertEqual(elapsed_ticks(3617066336, 3617075882), 8889)
        command = slope.timing(phase, 207872, 8889)
        shifted = slope.timing(replace(phase, origin=phase.origin+2), 207872, 8889)
        self.assertEqual((command.lines, command.debit, command.command_reads), (7, 9546, 118))
        self.assertEqual((shifted.lines, shifted.debit, shifted.command_reads), (8, 10912, 135))
        self.assertEqual(shifted.extra-command.extra, 1326)
        current = next(row for row in receipt()["playback"]["samples"] if row[0] == 322)
        idle = current[-1]-slope.hold.WINDOW
        self.assertEqual(slope.game.ready.interrupt(idle), (0x8103, 112))
        self.assertEqual(slope.game.ready.interrupt(idle+1326), (0x8100, 110))

    def test_recording_joins_are_by_full_state_with_duplicates(self):
        old = (b"aa", b"ab", b"ab")
        new = (b"xb", b"ab")
        self.assertEqual(slope.joins(old, new), [[1, 1], [2, 1]])
        self.assertEqual(slope.joins(old, new, 1), [[1, 0], [2, 0], [1, 1], [2, 1]])

    def test_retained_post_boundaries_and_reproducible_report(self):
        data = receipt()
        self.assertEqual(slope.render(data), slope.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for path in (("survey", "spans", 4, 1), ("survey", "joins", 1, 2, 0, 0),
                     ("playback", "lowBytes"), ("playback", "kinds", "poll"),
                     ("playback", "splits", 0, 2), ("playback", "marginal", 0, 6),
                     ("playback", "edges", 3, 2), ("playback", "samples", 0, 2),
                     ("playback", "commands", 0, 1), ("playback", "transfers", "oam")):
            changed = receipt()
            node = changed
            for key in path[:-1]:
                node = node[key]
            node[path[-1]] += 2
            with self.subTest(path=path), self.assertRaises(ValueError):
                slope.verify(changed)


@unittest.skipUnless(os.getenv("XSHARP_TEST_SCENE_DIR") and os.getenv("XSHARP_TEST_ROM_X2"),
                     "Requires the private X2 USA image and Moth recordings")
class SlopePlayback(unittest.TestCase):
    def test_archived_controls_and_all_569_low_wram_samples(self):
        actual = slope.evidence(slope.moth.asm.load_game("X2"), Path(os.environ["XSHARP_TEST_SCENE_DIR"]))
        slope.verify(actual)
        self.assertEqual(actual, receipt())


if __name__ == "__main__":
    unittest.main()
