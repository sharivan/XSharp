"""P01 and G08. Check the Moth READY clocks and optional paired private replay."""

import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_moth_cx4 as cx
from native_x3_poll_clock import Phase, CPU_HZ, CX4_HZ, USABLE, beam


def receipt():
    return json.loads(cx.DEST.with_suffix(".json").read_bytes())


class MothClockTests(unittest.TestCase):
    def test_recompute_status_counts_and_reject_changed_totals(self):
        self.assertEqual(cx.render(receipt()), cx.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for field, index in (("work", 2), ("phases", 1), ("selected", 3), ("waits", 2)):
            data = receipt()
            data[field][0][index] += 1
            with self.subTest(field=field), self.assertRaises(ValueError):
                cx.verify(data)
        for key in receipt()["totals"]:
            data = receipt()
            data["totals"][key] += 2
            with self.subTest(field=key), self.assertRaises(ValueError):
                cx.verify(data)

    def test_all_even_page_phases_for_one_and_two_lines(self):
        for page in range(0, USABLE, 2):
            strobe = page+36
            np = 1
            while strobe < USABLE:
                strobe += 78
                np += 1
            trigger = strobe-USABLE+90
            for ticks, lines in ((1255, 1), (1452, 2), (2500, 2)):
                read, nc = trigger+36, 1
                while read < lines*USABLE:
                    read += 78
                    nc += 1
                item = cx.timing(17*USABLE-396+page, False, ticks)
                self.assertEqual(item, cx.timing(17*USABLE-400+page, True, ticks))
                self.assertEqual((item.page, item.trigger, item.page_reads, item.command_reads, item.lines),
                                 (page, trigger, np, nc, lines))
                self.assertEqual(item.intrinsic, 708+(np+nc-2)*78)

    def test_first_possible_strobe_and_underdetermined_divider(self):
        at = 17*USABLE-396
        early = cx.timing(at+1286, False, 1255)
        exact = cx.timing(at+1288, False, 1255)
        self.assertEqual((early.page_reads, early.trigger), (2, 166))
        self.assertEqual((exact.page_reads, exact.trigger), (1, 90))
        floor, remainder = divmod(exact.debit*CX4_HZ, CPU_HZ)
        self.assertTrue(remainder)
        with self.assertRaises(ValueError):
            cx.timing(at+1288, False, floor)
        self.assertEqual(cx.timing(at+1288, False, floor-1).lines, 1)
        self.assertEqual(cx.timing(at+1288, False, floor+1).lines, 2)
        for offset, ticks in ((at-2*USABLE, 1255), (at+1, 1255), (at, 0), (276*USABLE, 1255)):
            with self.subTest(offset=offset, ticks=ticks), self.assertRaises(ValueError):
                cx.timing(offset, False, ticks)

    def test_refresh_short_line_and_transition_through_v_zero(self):
        for odd in (False, True):
            p = Phase(1, 225*1364, odd)
            for offset in (0, 530, 534, 538, 16*USABLE-4, 16*USABLE, 31*USABLE+530):
                self.assertEqual(cx.stamp(p, offset), beam(p, offset)[2])
            edge = 37*USABLE-4*odd
            self.assertEqual(cx.stamp(p, edge), p.origin+37*1364-4*odd)
            self.assertEqual(cx.stamp(p, edge+200)-cx.stamp(p, edge-2), 202)

    def test_equal_work_can_change_the_return_by_eight_polls(self):
        slow, fast = (cx.timing(20*USABLE-396+page, False, 1452) for page in (248, 846))
        self.assertEqual((slow.lines, fast.lines, slow.intrinsic-fast.intrinsic), (2, 2, 624))
        self.assertEqual(slow.extra-fast.extra, 8*78)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class HeaderTests(unittest.TestCase):
    def test_current_header_alone_controls_the_empty_list(self):
        p = cx.Ready(cx.moth.asm.load_game("X2"))
        with self.assertRaises(ValueError):
            cx.work(p)
        for i in range(10):
            p._write(0x066620+i, 0, 8)
        for reserved in (0, 16, 17, 20):
            p._write(0x066626, reserved, 8)
            p._write(0x066627, 4*reserved, 16)
            self.assertEqual(cx.work(p), (0, 0, 1431-11*reserved))
        for count in (1, 2):
            p._write(0x066620, count, 8)
            with self.assertRaises(ValueError):
                cx.work(p)


INPUTS = ("MOTH_PAIRS", "SCENE_DIR", "CLOCK_BUILD")


@unittest.skipUnless(all(os.getenv("XSHARP_TEST_"+key) for key in INPUTS),
                     "Optional private Moth traces, sample directories and compiled assemblies")
class MothReplayTests(unittest.TestCase):
    def test_two_admitted_intervals_and_compiled_commands(self):
        roots = [Path(os.environ["XSHARP_TEST_"+key]) for key in INPUTS]
        self.assertEqual(cx.evidence(*roots), receipt())


if __name__ == "__main__":
    unittest.main()
