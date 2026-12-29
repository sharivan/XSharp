"""P04. The complete X2 capsule recording, partial player dispatches and direct HDMA."""

import json
import os
from pathlib import Path
from types import SimpleNamespace
import unittest

import native_x2_moth_capsule as cap


def receipt():
    return json.loads(cap.DEST.with_suffix(".json").read_bytes())


def phase(display):
    return cap.reaching.moth.vblank_phase(1, 2892112572).at(display)


class CapsuleTests(unittest.TestCase):
    def test_mode_one_request_order_and_last_indirect_pointer(self):
        for mode, count, first, setup, total in (
            (0x41, 1, 112, 32, 7272), (0x41, 2, 112, 56, 12744),
            (1, 1, 112, 16, 3664), (1, 1, 113, 16, 3648),
        ):
            run = list(cap.requests(phase(848), mode, count, first))
            self.assertEqual((len(run), run[0], sum(cost for _, cost in run)), (226, (48996, setup), total))
            self.assertEqual({b[0]-a[0] for a, b in zip(run[1:], run[2:])}, {1324})
            if mode == 1:
                self.assertEqual([y for y, (_, clocks) in enumerate(run[1:]) if clocks == 32],
                                 [0, 112, 224] if first == 112 else [0, 113])
            else:
                self.assertEqual([run[n+1][1] for n in (111, 223, 224)],
                                 [48, 48, 40] if count == 1 else [88, 88, 80])
        for mode, count, first in ((1, 2, 112), (0x41, 1, 113), (1, 1, 114), (0x42, 1, 112)):
            with self.assertRaises(ValueError):
                list(cap.requests(phase(848), mode, count, first))

    def test_last_table_change_before_line_zero(self):
        live = {0x902: 112}
        p = SimpleNamespace(dma_ports={0x4370: 1}, byte=live.__getitem__)
        scan = cap.GigaScan(p, phase(848), 29708, 128)
        self.assertEqual(scan.requests[225][1], 32)
        live[0x902] = 113
        scan.at = 48996
        scan.pay(8)
        self.assertTrue(scan.pending)
        live[0x902] = 112
        scan.at += 8
        scan.pay(6)
        self.assertEqual((scan.index, scan.pending), (1, False))
        self.assertEqual([scan.requests[n+1][1] for n in (112, 113, 224)], [16, 32, 16])
        edge = cap.game.hold.WINDOW-4
        self.assertEqual(cap.game.ready.interrupt(208424-edge), (0x8103, 122))
        self.assertEqual(cap.game.ready.interrupt(208442-edge), (0x8100, 108))

    def test_write_callback_begins_before_the_increment_finishes(self):
        visit = (0x08A5D1, 3194832112, 3200, 0x31, 116, 0x37, 0x09D8, 6, 299)
        row = SimpleNamespace(phase=phase(848), schedule=[visit])
        self.assertEqual(cap.increment(row, 29708), [29656, 3194832112, 3194832196, 3194832204])
        with self.assertRaises(ValueError):
            cap.increment(row, 29700)
        row.schedule = [visit, visit]
        with self.assertRaises(ValueError):
            cap.increment(row, 29708)

    def test_reentry_precedes_window_activation_on_the_first_repeat(self):
        scan = SimpleNamespace(phase=phase(737), at=11292)
        status = cap.reaching.Status(scan)
        self.assertEqual((status.page, status.ready), (700, 11916))
        scan.phase = phase(738)
        with self.assertRaises(ValueError):
            cap.reaching.Status(scan)
        self.assertEqual(cap.GigaTrace.final_cycle("INC", "d", 60), (8, False))
        self.assertEqual(cap.GigaTrace.final_cycle("AND", "m", 16), (8, False))

    def test_player_and_stage_complete_in_different_fields(self):
        data = receipt()
        rows = {row[0]: row for row in data["table"]}
        self.assertEqual([i for i in range(823, 833) if rows[i][3] is not None], [823, 825, 827, 829, 831])
        self.assertEqual([i for i in range(823, 833) if rows[i][7] is not None], [823, 826, 828, 830, 832])
        self.assertEqual([i for i in range(823, 833) if rows[i][8] is not None], [824, 826, 828, 830, 832])
        self.assertEqual([rows[i][14:18] for i in range(823, 827)],
                         [[54, 40, 2, 2], [54, 40, 2, 1], [54, 40, 2, 1], [76, 64, 1, 12]])
        self.assertEqual([rows[i][1] for i in (824, 826, 828, 830, 832)],
                         [0xD13F, 0x08A59B, 0x08A4AC, 0x08A58C, 0x08A3F7])
        before = rows[738]
        delay = before[11] - before[10] - 708 - data["masked"][0][5]
        self.assertEqual((delay, rows[739][2]), (144, 13506))

    def test_receipt_and_deliberate_inconsistencies(self):
        data = receipt()
        self.assertEqual(cap.render(data), cap.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for path in (("lowBytes",), ("kinds", "poll"), ("scripts", 0), ("partial", 0, 7),
                     ("controllers", "089E21"), ("controllers", "08A0A4"), ("skipPlayer", 0),
                     ("skipStage", 2), ("radius", 1), ("modes", 0, 2),
                     ("anchors", 0, 1), ("masked", 0, 4), ("window", "clocks"), ("moves", "7E2326"),
                     ("increment", 2), ("indirect", 0, 2), ("release", 1, 2), ("reloads", 0, 3), ("table", 0, 0),
                     ("passage", "cells", 0), ("passage", "reads", 0, 0), ("passage", "cases", 1, 3),
                     ("total", "ticks"), ("transfers", "oam", 1), ("commands", 0, 1), ("early", 0, 1)):
            bad = receipt()
            target = bad
            for key in path[:-1]:
                target = target[key]
            target[path[-1]] += 1
            with self.subTest(path=path), self.assertRaises(ValueError):
                cap.verify(bad)


@unittest.skipUnless(os.getenv("XSHARP_TEST_SCENE_DIR") and os.getenv("XSHARP_TEST_ROM_X2"),
                     "Requires the pinned X2 USA image and capsule recording")
class PrivatePlayback(unittest.TestCase):
    def test_all_1469_low_wram_samples_and_both_forks(self):
        root = Path(os.environ["XSHARP_TEST_SCENE_DIR"])
        pair = os.getenv("XSHARP_TEST_X2_CAPSULE_PAIR")
        self.assertEqual(cap.evidence(cap.reaching.moth.asm.load_game("X2"), root, Path(pair) if pair else None),
                         receipt())


if __name__ == "__main__":
    unittest.main()
