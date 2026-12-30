"""P04. X2 Moth command preemption, the actor tail and the two-channel window."""

import json
import os
from pathlib import Path
from types import SimpleNamespace
import unittest

import native_x2_moth_reaching as reach
import native_x2_moth_reaching_sites as sites


def receipt():
    return json.loads(reach.DEST.with_suffix(".json").read_bytes())


class ReachingTests(unittest.TestCase):
    def test_masked_polling_defers_the_handler_until_after_rtl(self):
        phase = reach.moth.vblank_phase(1, 2513304612).at(104)
        cost = reach.timing(phase, 340486, 8603)
        self.assertEqual(cost, reach.cx.Cost(618, 122, 10, 118, 7, 9548))
        self.assertEqual(cost.extra, 9828)
        edge = reach.game.hold.WINDOW-4*phase.odd
        last = reach.game.masked_rtl(340486+cost.intrinsic, edge)
        self.assertEqual(last, (0x7E26D4, 4094, 4130, 4138))
        self.assertEqual(reach.cx.stamp(phase.at(105), last[-1]+94)-phase.at(105).origin, 4352)
        for duration in (42, 43, 45):
            with self.assertRaises(ValueError):
                reach.game.masked_rtl(edge+duration, edge)

    def test_short_line_can_meet_either_status_loop(self):
        phase = reach.moth.vblank_phase(1, 2513304612)
        for display, offset, work, expected in (
            (310, 20038, 11473, (574, 160, 11, 169, 10, 13642)),
            (312, 17696, 11370, (880, 150, 7, 152, 9, 12272)),
            (314, 20980, 11473, (196, 90, 15, 170, 10, 13642)),
            (360, 12394, 7981, (874, 144, 7, 118, 7, 9544)),
        ):
            self.assertEqual(reach.timing(phase.at(display), offset, work), reach.cx.Cost(*expected))
        for offset in (-2, 1):
            with self.assertRaises(ValueError):
                reach.timing(phase, offset, 1)

    def test_reviewed_interrupt_widths_and_line_crossings(self):
        for op in (("TAY", "i", 14), ("ASL", "a", 14), ("LSR", "a", 14)):
            self.assertEqual(reach.ReachingTrace.final_cycle(*op), (6, True))
        for op in (("INC", "d", 38), ("LDX", "wy", 46), ("PLX", "i", 36), ("AND", "m", 24)):
            self.assertEqual(reach.ReachingTrace.final_cycle(*op), (8, False))
        for pc in (0x7E26BE, 0x7E26CB):
            self.assertEqual([reach.crossing(pc, 22, t) for t in (14, 16, 18, 20, 22)], [2, 0, 4, 2, 0])
        for pc in (sites.PAGE, sites.COMMAND):
            self.assertEqual([reach.crossing(pc, 40, t) for t in (30, 32, 34)], [2, 0, 2])
        for args in ((0x7E26C1, 40, 2), (0x7E26BE, 22, 1), (0x7E26CB, 22, 24)):
            with self.assertRaises(ValueError):
                reach.crossing(*args)

    def test_636_pointer_fetch_separates_the_two_idles(self):
        # Same 60 clocks with HDMA disabled. The request falls 24 clocks into LDA (d),Y.
        phase = reach.moth.vblank_phase(1, 2513304612).at(636)
        op = SimpleNamespace(raw=bytes((0xB1, 0)), m=16, x=16, bus=0x08C9DF)
        def scan():
            result = reach.WindowScan.__new__(reach.WindowScan)
            result.phase, result.at, result.index, result.total = phase, 76504, 0, 0
            result.requests, result.pending = [(76528, 24)], False
            result.p = SimpleNamespace(d=0x0D18, indirect=[])
            return result

        aligned, shifted = scan(), scan()
        self.assertEqual(reach.indirect_y(op, 60, 0x0D18), (8, 8, 6, 8, 8, 6, 8, 8))
        self.assertEqual(reach.indirect_y(op, 54, 0), (8, 8, 8, 8, 6, 8, 8))
        with self.assertRaises(ValueError):
            reach.indirect_y(op, 60, 0)
        aligned.advance(op, 60)
        for step in (8, 8, 6, 6, 8, 8, 8, 8):
            shifted.pay(step)
            shifted.at += step
        self.assertEqual((aligned.total, shifted.total), (30, 32))
        self.assertEqual(shifted.at-aligned.at, 2)
        edge = reach.game.hold.WINDOW-4*phase.odd
        self.assertEqual(reach.game.ready.interrupt(167618-edge)[0], 0x8100)
        self.assertEqual(reach.game.ready.interrupt(167610-edge)[0], 0x8103)

    def test_retry_registers_and_endpoint(self):
        cost = reach.cx.Cost(618, 122, 10, 118, 7, 9548)
        rows = [(pc, t, 0x1400, 22, 23, 0xB7, 0, 6, 310) for pc, t in
                ((sites.PAGE, 396), (sites.COMMAND, 522), (0x7E26D4, 664))]
        full = list(sites.retry_visits(rows, cost))
        self.assertEqual(len(full), 129)
        self.assertEqual(full[1], (sites.PAGE, 474, 0x1440, 22, 23, 0x35, 0, 6, 310))
        self.assertEqual(full[10], (sites.COMMAND, 522+9*78, *rows[1][2:]))
        self.assertEqual(full[-1][1], cost.intrinsic-44)

    def test_public_record_and_boundary_guards(self):
        data = receipt()
        self.assertEqual(reach.render(data), reach.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for path in (("lowBytes",), ("holds", 0), ("partial", 0, 1), ("masked", 0, 6),
                     ("anchors", 3, 2), ("edges", 1, 3), ("early", 0, 4), ("transfers", "wide", 1),
                     ("window", "first"), ("carries", 0, 1), ("preVector", 0, 2), ("moves", "7E2326"),
                     ("worker", 0, 3), ("orderControl", 0, 0), ("splits", 0, 1), ("total", "reads")):
            damaged = receipt()
            obj = damaged
            for key in path[:-1]:
                obj = obj[key]
            obj[path[-1]] += 1
            with self.subTest(path=path), self.assertRaises(ValueError):
                reach.verify(damaged)


@unittest.skipUnless(os.getenv("XSHARP_TEST_SCENE_DIR") and os.getenv("XSHARP_TEST_ROM_X2"),
                     "Requires the private X2 USA image and Moth recording")
class ReachingPlayback(unittest.TestCase):
    def test_all_968_states_and_optional_paired_callback_logs(self):
        directory = os.environ.get("XSHARP_TEST_X2_REACH_PAIR")
        fresh = reach.evidence(reach.moth.asm.load_game("X2"), Path(os.environ["XSHARP_TEST_SCENE_DIR"]),
                               Path(directory) if directory else None)
        self.assertEqual(fresh, receipt())


if __name__ == "__main__":
    unittest.main()
