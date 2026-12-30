"""P04. Validate clock calibration, control transfers and gate ordering on X3 Catfish Begin."""
from copy import deepcopy
import json
import os
from pathlib import Path
import unittest

import native_x3_catfish_begin as m

PATHS = ("XSHARP_TEST_X3_CATFISH_END", "XSHARP_TEST_X3_CAPTURES", "XSHARP_TEST_X3_BEGIN_PHASE",
         "XSHARP_TEST_X3_BEGIN_CLOCKS")
OFFSETS = [226802, 227060, 227812, 228558, 228610, 228842, 229372, 229424]


def receipt():
    return json.loads(m.DEST.with_suffix(".json").read_bytes())


class Begin(unittest.TestCase):
    def test_suspended_jump_and_status(self):
        page = bytearray(m.rx.PAGE)
        for offset, ret in ((0xEC8, 0x10E977), (0xEF8, 0x35681), (0xF28, 0x11EB17)):
            page[offset:offset+8] = (m.rx.HOST+ret).to_bytes(8, "little")
        self.assertEqual(m.saved_jump(0xB807, 0xB806, 2, page), 116)
        for args in ((0xB806, 0xB806, 2), (0xB807, 0xB807, 2), (0xB807, 0xB806, 0)):
            with self.assertRaises(ValueError):
                m.saved_jump(*args, page)
        page[0xEF8] ^= 1
        with self.assertRaises(ValueError):
            m.saved_jump(0xB807, 0xB806, 2, page)

    def test_identify_the_first_tick_from_adjacent_boundaries(self):
        seed = m.rx.Seed(4028536452, 1, 0, 0, m.clk.CPU_HZ, 2050560, 1185881384)
        start = m.modes.Start(seed, (), 13945, 16384)
        phase = m.clk.Phase(1, seed.origin, False).at(38)
        self.assertEqual(m.epoch(seed), 1181780264)
        fit = m.calibrate(start, phase, OFFSETS)
        self.assertEqual((fit["tick"], fit["sizes"], fit["bounds"]), (1284051, [25, 3, 1], [1284035, 1284060]))
        # Two clocks earlier excludes the true phase. Fourteen later leaves more than one.
        for last in (229422, 229438, 229372):
            with self.assertRaises(ValueError):
                m.calibrate(start, phase, OFFSETS[:-1]+[last])
        for delta in (2, 6, 10):
            nearby = m.calibrate(start, phase, OFFSETS[:-1]+[229424+delta])
            self.assertEqual(nearby["tick"], fit["tick"])
        self.assertFalse(m.rx.acknowledged(11, 11))
        self.assertTrue(m.rx.acknowledged(12, 11))

    def test_control_selection_ignores_the_remaining_polls(self):
        rows = list(zip((0x842A, 0x842A, 0x8431, 0x84A9, 0x84AC, 0x84AC, 0x84B1, 0x8458,
                         0x8450, 0x8450, 0x8455), (10, 20, 30, 40, 50, 60, 70, 80, 90, 100, 110)))
        self.assertEqual(m.brackets(rows, 0), [10, 20, 40, 50, 60, 80, 90, 100])
        self.assertEqual(m.brackets(rows, 0), m.brackets([(0x842A, 0)]+rows+[(0x8458, 120)], 0))
        for k in (1, 2, 3, 7, 8):
            with self.assertRaises(ValueError):
                m.brackets(rows[:k]+rows[k+1:], 0)

    def test_crossing_the_next_short_line_and_interrupt_tests(self):
        # The masked loop resumes beyond V240 of the following odd field.
        before = m.clk.Phase(27, 4037827968, False)
        self.assertEqual(m.origin.task_stamp(before, m.fp.FIELD+26072)-before.at(28).origin, 26872)
        for odd in (False, True):
            base = m.clk.Phase(1, 160, odd)
            edge = m.fp.FIELD-4*odd
            for t in (0, 2, 532, 540, 16*1324-4, 16*1324, 26072):
                self.assertEqual(m.origin.task_stamp(base, edge+t), m.origin.stamp(base.at(2), t))
        self.assertEqual(m.carry.sample_edge("STZ", "w", -16, 16), (8, 16))
        self.assertEqual(m.carry.sample_edge("CMP", "w", -18, 12), (6, 12))
        self.assertEqual(m.carry.sample_edge("CMP", "w", -24, 12), (6, 12))
        self.assertIsNone(m.carry.sample_edge("CMP", "w", -20, 10))
        self.assertEqual(m.carry.sample_edge("INC", "a", -2, 12), (6, 14))

    def test_aggregate_and_controls(self):
        data = receipt()
        self.assertEqual(m.render(data), m.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for key in ("inputs", "callbacks", "ports", "transfers", "lowBytes", "dmaBytes", "images"):
            with self.assertRaises(ValueError):
                m.verify(dict(data, **{key: data[key]+1}))
        for j, key, value in ((1, "entry", 124), (2, "atH0", 0), (6, "atVector", 255), (6, "player", 0),
                              (7, "player", 1), (-1, "saved", "008106")):
            changed = deepcopy(data)
            changed["checks"][j][key] = value
            with self.assertRaises(ValueError):
                m.verify(changed)


@unittest.skipUnless(all(os.getenv(k) for k in (*PATHS, "XSHARP_TEST_ROM_X3")), "Needs the private controls")
class PrivateReplay(unittest.TestCase):
    def test_continuous_from_saved_jump(self):
        self.assertEqual(m.evidence(*(Path(os.environ[k]) for k in PATHS)), receipt())


if __name__ == "__main__":
    unittest.main()
