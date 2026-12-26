"""X2 USA stage selection and background probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
import native_checkpoints as checkpoints
import test_x2_bank00_services as services
from native_probe import C, V, Probe


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank00Select(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_bc9c_stage_select_through_last_brightness_write(self):
        for complete, variant in ((False, 0), (True, 4)):
            p = self.probe()
            p.run(0x801A, stop={0x8047}, limit=4000)
            p.run(0xCE41, limit=1400)
            p.put(0x7F5E, 0)
            p.put(0x6620, 0)
            p.put(0x1FAE, variant)
            p.put(0x1FD5, 18)
            for index in range(8):
                p.put(0x1FBB + 2 * index, 64 if complete else 0)
            calls, queues, values, parent_visits = [], [], [], []

            def event(c):
                addr = c.trace[-1]
                calls.append((addr, c.y if addr not in (0xBD2D, 0xBD39) else c.a & 255))

            hooks = {0xAFB6: event, 0x815F: event, 0x8457: event}
            for visit in range(1, 38 + variant):
                p.run(0xBC69, hooks=hooks, limit=22000)
                self.assertEqual((p.d, p.db, p.m, p.ix), (0, 6, 8, 8))
                if 0x2AB275 in p.trace:
                    parent_visits.append(visit)
                if visit == 1:
                    self.assertEqual((p.byte(0x1E81), p.byte(0x1E84)), (63, 8) if complete else (18, 0))
                    self.assertEqual(p.trace.count(0x018011), 1)
                    self.assertEqual(p.trace.count(0x018000), 2)
                    self.assertIn(0x7E2686, p.trace)
                    self.assertIn((0x062107, 0x52), p.writes)
                values.extend((visit, v) for a, v in p.writes if a == 0x0600B4)
                if p.byte(0xA5):
                    queues.append((visit, p.byte(0xA5)))
                    p.run(0x7E227F, limit=1200)
                    self.assertEqual(p.byte(0xA5), 0)
            self.assertEqual([v for _, v in calls[:-1:2]], [46, 114, 64, 32, 68, 66, 122, 128])
            self.assertEqual([a for a, _ in calls[1:-1:2]],
                             [0xBCA9, 0xBCB1, 0xBCB9, 0xBCC1, 0xBCC9, 0xBCD1, 0xBCD9, 0xBCE1])
            self.assertEqual(calls[-1], (0xBD39, 0x23) if complete else (0xBD2D, 0x1D))
            self.assertEqual(queues, list(enumerate([160, 44, 64, 22, 64, 40, 46, 46], 2)) if complete else [])
            self.assertEqual(parent_visits, list(range(8 + variant, 38 + variant)))
            self.assertEqual(values, [(7 + variant + 2 * value, value) for value in range(1, 16)])
            self.assertEqual((p.word(0x1E59), p.byte(0x1E5B), p.byte(0x1E7E), p.byte(0x1E80)), (6, 0, 0, 16))
            self.assertEqual((p.word(0xDCB), p.byte(0xE19)), (0xFF00, 2))
            slots = [p.word(0x7FCD70 + 2 * i) for i in range(8)]
            self.assertEqual(slots, [0x1878 + 32 * i for i in range(8)])
            self.assertTrue(all(p.byte(d + 10) == 0x25 for d in slots))

    def test_bd62_three_independent_bit_six_gates_and_no_variant(self):
        for mask in range(8):
            p = self.probe(0x1E58)
            for i, addr in enumerate((0x1FC1, 0x1FC9, 0x1FBD)):
                p.put(addr, 0x40 if mask & 1 << i else 0xBF)
            p.put(0x1E59, 2)
            p.put(0x1E84, 7)
            got = []
            for turn in range(5):
                p.run(0xBD62, hooks={0x2AAD17: lambda c: got.append((turn, c.a & 255))})
            self.assertEqual(got, [(i + 1, i + 3) for i in range(3) if mask & 1 << i])
            self.assertEqual(p.word(0x1E59), 4)

    def test_bdba_fifth_forced_request_reads_beyond_the_ten_word_directory(self):
        p = self.probe(0x1E58)
        p.put(0x1E5A, 8)
        p.put(0x1E7F, 4)
        p.put(0x1FAE, 5)
        p.run(0xBD62, stop={0x2AAD32})
        self.assertEqual((p.byte(0x1E7F), p.byte(2), p.word(0x10), p.db), (5, 10, 0x6D0C, 6))
        self.assertEqual(p.word(0x0699A0), 0x6D0C)
        # A larger count hits the local limit on the following visit.
        p = self.probe(0x1E58)
        p.put(0x1E5A, 8)
        p.put(0x1E7F, 5)
        p.put(0x1FAE, 6)
        p.run(0xBD62)
        self.assertEqual(p.word(0x1E59), 4)
        self.assertNotIn(0x2AAD17, p.trace)

    def test_bdfd_constructor_can_fail_but_the_timer_still_advances(self):
        p = self.probe(0x1E58)
        p.put(0x1E59, 0x204, 2)
        p.put(0x1E80, 5)
        for d in range(0x1818, 0x1D18, 32):
            p.put(d, 1)
        p.run(0xBDDE)
        self.assertEqual((p.byte(0x1E7E), p.byte(0xB4), p.byte(0xE19)), (255, 0, 0))
        p.put(0x1E7E, 1)
        p.run(0xBDDE)
        self.assertIn(0xDAB0, p.trace)
        self.assertEqual((p.byte(0x1E7E), p.byte(0xB4), p.byte(0xE19)), (2, 5, 0))
        p.put(0x1E7E, 1)
        p.put(0x1E80, 255)
        p.run(0xBDDE)
        self.assertEqual((p.byte(0x1E80), p.byte(0xB4), p.byte(0x1E59)), (0, 255, 4))

    def test_ad17_ten_directory_entries_count_bytes_and_ignore_selector_bit_seven(self):
        sizes = [64, 96, 58, 44, 64, 22, 64, 40, 46, 46]
        rows = [4, 6, 5, 4, 7, 3, 8, 4, 5, 5]
        for selector, (size, count) in enumerate(zip(sizes, rows)):
            for upper in (0, 128):
                p = self.probe(0x1E58, a=selector | upper)
                p.put(0xA5, 5)
                p.run(0x2AAD17, limit=1200)
                self.assertEqual((p.d, p.m, p.ix, p.x, p.y), (0x1E58, 8, 8, 5 + size, size - count))
                self.assertEqual((p.byte(0xA5), p.word(0x10)), (5 + size, p.word(0x06998C + 2 * selector)))
                source = 0x060000 + p.word(0x10)
                at = 0x605
                for _ in range(count):
                    n = p.byte(source)
                    self.assertEqual((p.byte(at), p.word(at + 1), p.byte(at + 3)), (128, p.word(source + 1), n))
                    self.assertEqual(span(p, at + 4, n), read(self.image, source + 3, n))
                    source += n + 3
                    at += n + 4
                self.assertEqual((p.byte(source), at), (0, 0x605 + size))

    def test_e05f_sixteen_rows_use_saved_coordinates_while_camera_tracks(self):
        row_fixture = services.X2Bank00Services
        for mode, target in ((2, (101, 151)), (4, (201, 301)), (10, (200, 300)),
                             (12, (200, 300)), (14, (101, 301)), (16, (201, 151))):
            p = self.probe(p=C | V)
            row_fixture.seed_layout(p)
            half_x, half_y = mode in (2, 14), mode in (2, 16)
            p.put(0x1E99, 8)
            p.put(0x1E9B, mode)
            p.put(0x1E9D, 200, 2)
            p.put(0x1EA0, 300, 2)
            p.put(0x1E5D, 202 if half_x else 201, 2)
            p.put(0x1E60, 302 if half_y else 301, 2)
            p.run(0xDEDC)
            self.assertEqual((p.word(0x1EA6), p.word(0x1EA8), p.word(0x1EB4)), (200, 300, 0))
            self.assertEqual(p.word(0x1E99), 0x208)
            for step in range(1, 17):
                p.put(0xA6, 0, 2)
                p.run(0xDEDC, limit=2200)
                self.assertEqual(row_fixture.inline(p), row_fixture.row_records(200, 300 + 16 * (step - 1), True))
                self.assertLess(p.trace.index(0xB383), p.trace.index(0xE061))
                self.assertEqual((p.word(0x1EB4), p.word(0x1E99)), (16 * step, 0x208 if step < 16 else mode))
                self.assertEqual(p.byte(0x1E9B), mode if step < 16 else 0)
                self.assertEqual((p.d, p.db, p.m, p.ix, p.p & (C | V)), (0, 6, 8, 8, C | V))
            self.assertEqual((p.word(0xB9), p.word(0xBB)), target)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1") and os.environ.get("XSHARP_TEST_ROM_X3"),
                         "Set the X1 and X3 image variables for the cross-game comparison")
    def test_e05f_the_three_row_programs_differ_only_in_two_word_operands(self):
        for game, entry, row, directory in (("X1", 0xE055, 0xB5C0, 0xDF1E), ("X2", 0xE040, 0xB383, 0xDF09),
                                             ("X3", 0xE253, 0xB855, 0xE0F3)):
            image = load_game(game)
            code = read(image, entry, 56)
            ref = read(self.image, 0xE040, 56)
            self.assertEqual(code, ref[:29] + row.to_bytes(2, "little") + ref[31:34]
                             + directory.to_bytes(2, "little") + ref[36:])
            self.assertEqual(int.from_bytes(read(image, directory + 8, 2), "little"), entry - 9)
            records, _ = checkpoints.resolve(image, checkpoints.LAYOUTS[game])
            self.assertNotIn(8, {point["installedControl"] for point in records})


if __name__ == "__main__":
    unittest.main()
