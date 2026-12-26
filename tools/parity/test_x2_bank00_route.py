"""X2 USA route setup probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import C, V, Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank00Route(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_edd8_setup_groups_yield_before_palette_and_fixed_controls(self):
        p = self.probe(0x145, m=16, ix=16, p=C | V)
        p.put(0x1E5C, 0xFF)
        p.put(0x1E5F, 0xFF)
        p.put(0x1E98, 0xFFFF, 2)
        events = []

        def observe(c):
            events.append((c.trace[-1], c.d, c.a & 255, c.x, c.y, c.m, c.ix))

        p.run(0xEDCB, stop={0xEDD8}, hooks=dict.fromkeys((0x8457, 0xAFB6, 0x815F, 0x018011, 0x018000), observe),
              limit=15000)
        self.assertEqual((p.pc, p.s, p.d, p.db, p.m, p.ix), (0xEDD8, 0x1FC, 0x1E58, 6, 8, 8))
        self.assertEqual((p.word(0x1E58), p.byte(0x1E5C), p.byte(0x1E5F), p.word(0x1E98)), (0x201, 0, 0, 0))
        self.assertEqual(p.word(0x1F22), 0x404)
        self.assertEqual(events[0][:3], (0xEE2A, 0x1E58, 0x1E))
        self.assertEqual([pc for pc, *_ in events[1:]],
                         [0xEE35, 0xEE38, 0xEE3D, 0xEE40, 0xEE45, 0xEE48, 0xEE4D, 0xEE59])
        self.assertTrue(all(d == 0 for _, d, *_ in events[1:]))
        self.assertEqual([events[i][4] for i in (1, 3, 5, 7, 8)], [0x7C, 0x4A, 0x56, 0xCE, 0x142])
        self.assertEqual(events[-1][3:], (0x40, 0x142, 8, 16))
        self.assertEqual(p.trace.count(0xEE66), 16)
        self.assertEqual([p.word(d + 10) for d in (0x1A38, 0x1A58)], [0x4933, 0x4A33])
        p.run(0xEDD8, stop={0xF30B})  # Stop at the external data dependency.
        self.assertEqual((p.s, p.word(p.s + 1)), (0x1FA, 0xEDDA))

    def test_edd8_active_posts_main_grid_and_one_feedback_record_before_finalization(self):
        p = self.probe(0x1E58)
        p.put(p.d, 1)
        calls = []
        p.run(0xEDDB, stop={0xEDCF}, hooks=dict.fromkeys((0xF4DA, 0xD25A, 0x815F),
                                                        lambda c: calls.append((c.trace[-1], c.d))), limit=4000)
        self.assertEqual(calls, [(0xEDEB, 0x1E58), (0xEDF2, 0), (0xEDF5, 0)])
        self.assertEqual((p.byte(0xE9), p.trace.count(0xD859)), (18, 18))
        self.assertEqual([p.word(0x740 + 2 * i) for i in range(18)], [0xD18, *range(0x1818, 0x1A38, 32)])
        self.assertTrue(p.trace.index(0x018256) < p.trace.index(0xEDE3) < p.trace.index(0xEDE7) < p.trace.index(0xEDEB))

    def test_eddb_inactive_yields_once_after_exit_and_restores_nonzero_page(self):
        p = self.probe(0x120, p=C | V)
        status = p.p
        p.put(0x1E58, 0x0801, 2)
        waits = []
        p.run(0xEDCB, stop={0xEDD8}, hooks=dict.fromkeys((0x84EF, 0x8619, 0x815F),
                                                        lambda c: waits.append((c.trace[-1], c.d))), limit=15000)
        self.assertEqual((p.word(0x1E58), p.s, p.d), (0, 0x1FC, 0x1E58))
        self.assertEqual(waits, [(0xEF20, 0x1E58), (0xEF28, 0), (0xEF30, 0)])
        p.run(0xEDDB, stop={0xEE06}, hooks=dict.fromkeys((0xD25A, 0x815F),
                                                        lambda c: waits.append((c.trace[-1], c.d))))
        self.assertEqual(waits[-2:], [(0xEDFE, 0), (0xEE01, 0)])
        self.assertEqual((p.s, p.d, p.db, p.p), (0x1FF, 0x120, 6, status))
        self.assertNotIn(0x018256, p.trace)
        self.assertNotIn(0xD859, p.trace)
        p.run(0xEE06)
        self.assertEqual(p.pc, 0xEE06)

    def test_ee81_vertical_step_gates_horizontal_motion_before_wrap(self):
        for row in range(5):
            for column in range(4):
                for edges in range(16):
                    p = self.probe(0x1E58, p=C | V)
                    p.put(p.d + 4, column)
                    p.put(p.d + 7, row)
                    p.put(0xAD, edges)
                    p.run(0xEE81, stop={0xEE9A})
                    raw = (row + bool(edges & 4) - bool(edges & 8)) & 255
                    y = 4 if raw == 255 else raw % 5
                    x = (column + bool(edges & 1) - bool(edges & 2)) % 4 if raw < 4 else column
                    self.assertEqual((p.byte(p.d + 4), p.byte(p.d + 7)), (x, y))
                    self.assertEqual(0xF557 in p.trace, raw < 4)
                    self.assertEqual((p.d, p.db, p.m, p.ix), (0x1E58, 6, 8, 8))

    def test_ef11_feedback_timers_leave_distinct_last_ticks(self):
        for start, selector, phase, following, left in ((0xEF05, 8, 6, 8, 1), (0xEEE7, 9, 10, 4, 0)):
            p = self.probe(0x1E58)
            p.run(start)
            self.assertEqual((p.pc, p.word(0x1E98), p.byte(0x1E59)),
                             (0xEF11 if selector == 8 else 0xEEF3, 60 * 256 + selector, phase))
            for visit in range(1, 61):
                p.run(0xEF13 if phase == 6 else 0xEF38)
                self.assertEqual((p.byte(0x1E99), p.byte(0x1E59)),
                                 (60 - visit, phase) if visit < 60 else (left, following))
            p.put(0x1E99, 0)
            p.run(0xEF13 if phase == 6 else 0xEF38)
            self.assertEqual(p.byte(0x1E99), 255)

    def test_f4f5_marker_timer_selector_and_first_visit_only_position(self):
        p = self.probe(0x1500, m=16, ix=16, p=C | V)
        status = p.p
        d = 0x1A18
        self.assertEqual((p.word(0x2FA0FF), p.byte(0x2FA101)), (0xD0E3, 0x2F))
        p.put(d + 0x18, 0xFF)
        for i, (selector, count, x, pose) in enumerate(((9, 0, 78, 10), (8, 60, 78, 10), (9, 1, 128, 12),
                                                       (0, 255, 128, 12), (9, 0, 78, 10))):
            p.put(0x1E98, selector)
            p.put(0x1E99, count)
            p.put(d + 4, 0x77)
            if i:
                p.put(d + 8, 50, 2)
            p.run(0xF4F5)
            self.assertEqual((p.p, p.d, p.db), (status, 0x1500, 6))
            self.assertEqual(0xF509 in p.trace, i == 0)
            self.assertEqual((p.word(d), p.byte(d + 0x18)), (0x100, 0))
            self.assertEqual((p.byte(d + 4), p.word(d + 5), p.word(d + 8)), (0, x, 50 if i else 195))
            self.assertEqual((p.byte(d + 0x11), p.byte(d + 0x16), p.byte(d + 0x17)), (0x3E, 0x55, 0x80 | pose))
            self.assertEqual((p.word(d + 0x14), p.byte(d + 0x13)), (0xD133 if pose == 10 else 0xD13D, 16))
            self.assertEqual((p.byte(0xE9), p.word(0x740 + 2 * i)), (i + 1, d))
            self.assertEqual(p.word(0x1E98), selector + 256 * count)

    def test_f4f5_feedback_can_be_dropped_after_the_last_grid_slot(self):
        for used in (14, 15):
            p = self.probe(0x1E58)
            p.put(p.d, 1)
            p.put(0xE9, used)
            p.put(0x780, 0xFACE, 2)
            p.run(0xEDDB, stop={0xEDEB}, limit=4000)
            self.assertEqual((p.byte(0xE9), p.word(0x77E), p.word(0x780)), (32, 0x1A18 if used == 14 else 0x19F8, 0xFACE))
            self.assertEqual((p.trace.count(0x08C690), p.trace.count(0xD859), p.trace.count(0xD8BC)),
                             (18, 18, 32 - used))
            self.assertEqual(p.byte(0x1A26), 0x81)

    def test_8256_cursor_coordinates_and_cached_pose_transitions(self):
        d = 0x0D18
        p = self.probe(0x1E58)
        for row in (0, 1, 2, 3, 4, 2):
            for col in range(4):
                cold = not p.byte(d + 1)
                previous = p.byte(d + 7)
                p.put(0x1E5F, row)
                p.put(0x1E5C, col)
                p.put(0xE9, 0)
                p.run(0x018256)
                self.assertEqual((p.d, p.db, p.m, p.ix), (0x1E58, 6, 8, 8))
                expected = (56 + 48 * col, 35 + 40 * row) if row < 4 else (48, 194)
                self.assertEqual((p.word(d + 5), p.word(d + 8)), expected)
                self.assertEqual((p.byte(d + 11), p.byte(d + 17), p.byte(d + 22)), (14 if row < 4 else 13, 46, 85))
                self.assertEqual((p.byte(d + 4), p.byte(d + 7)), (col if row < 4 else 3, row))
                reloaded = cold or (row < 4) != (previous < 4)
                self.assertEqual((p.trace.count(0x08C690), p.trace.count(0x08C673)), (int(reloaded), 1))
                if reloaded:
                    self.assertEqual((p.word(d + 20), p.byte(d + 19)), (0xD156 if row < 4 else 0xD142, 5))
                self.assertEqual((p.word(0x740), p.byte(0xE9)), (d, 1))

    def test_8256_feedback_eight_writes_the_next_row_after_the_current_draw_position(self):
        p = self.probe(0x1E58)
        d = 0x0D18
        p.put(p.d, 1)
        p.put(0x1E5C, 2)
        p.put(0x1E5F, 3)
        for code, timer, first, count, position in ((9, 60, 0x1818, 17, (152, 155)), (9, 0, d, 18, (152, 155)),
                                                   (8, 60, d, 18, (152, 155)), (8, 59, d, 18, (48, 194))):
            p.put(0xE9, 0)
            p.put(0x1E98, code + 256 * timer, 2)
            p.run(0xEDDB, stop={0xEDEB}, limit=4000)
            self.assertEqual((p.word(0x740), p.byte(0xE9)), (first, count))
            self.assertEqual((p.word(d + 5), p.word(d + 8)), position)
            self.assertEqual(p.byte(0x1E5F), 4 if code == 8 else 3)
            self.assertEqual(p.trace.count(0x08C673), 1)
            self.assertEqual(p.word(0x1E98), code + 256 * timer)


if __name__ == "__main__":
    unittest.main()
