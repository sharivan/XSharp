"""Synthetic rows for the Wire Sponge capture receipt. No ROM or movie is required."""
import hashlib
import unittest

from verify_x2_sponge_weather import project


class SpongeWeatherCaptureTests(unittest.TestCase):
    def setUp(self):
        self.slot = 0x1878
        self.body = 0x0D58
        self.rows = []
        for i, tick in enumerate([255, 255, 0, 1, 1, 2]):
            row = bytearray(8192)
            row[0x9CC] = tick
            row[0x9DD:0x9DF] = (128 if i < 2 else 577).to_bytes(2, 'little')
            row[0x1F53] = 1 if i < 3 else 0
            row[self.slot] = 1
            row[self.slot + 1] = 2
            row[self.slot + 2] = 0 if i < 3 else 2
            row[self.slot + 3] = 4 if i < 2 else 2
            row[self.slot + 10] = 0x19
            row[self.slot + 16] = 3 if i < 2 else 6
            row[self.body] = 1
            row[self.body + 1] = 2
            row[self.body + 2] = 2 if i < 2 else 10
            row[self.body + 5:self.body + 7] = (656).to_bytes(2, 'little')
            row[self.body + 8:self.body + 10] = (884).to_bytes(2, 'little')
            row[self.body + 10] = 0x17
            self.rows.append(row)

    def test_zero_wrap_held_sample_and_one_body_decision(self):
        result = project(self.rows, self.slot)
        self.assertEqual(result['first_logic_advance'], 2)
        self.assertEqual(result['holds'], [4])
        self.assertEqual(result['regions'], [dict(frame=0, playerX=128, region=3),
                                            dict(frame=2, playerX=577, region=6)])
        self.assertEqual(result['body_decisions'], [
            dict(frame=2, slot=self.body, x=656, y=884, weather=1, action=10)])
        raw = bytes([1, 0, 4, 3, 0, 0] * 2 + [1, 0, 2, 6, 0, 0] + [0, 2, 2, 6, 0, 0] * 3)
        self.assertEqual(result['projection_sha256'], hashlib.sha256(raw).hexdigest().upper())

    def test_row_projection_keeps_both_timer_bytes_and_the_held_observation(self):
        for i, row in enumerate(self.rows):
            row[self.slot + 15] = i & 1
            row[self.slot + 20:self.slot + 22] = (0x1200 + i).to_bytes(2, 'little')
        expected = bytes([0, 0, 18, 1, 1, 18, 0, 2, 18, 1, 3, 18, 0, 4, 18, 1, 5, 18])
        result = project(self.rows, self.slot)
        self.assertEqual(result['row_projection_sha256'], hashlib.sha256(expected).hexdigest().upper())

    def test_rejects_ambiguous_weather_on_an_actor_decision(self):
        self.rows[2][0x1F53] = 0
        with self.assertRaises(ValueError):
            project(self.rows, self.slot)

    def test_rejects_wrong_slot_dropped_dispatch_and_incomplete_rows(self):
        for address, value in [(self.slot + 10, 0x18), (self.slot, 0), (0x9CC, 42)]:
            with self.subTest(address=address):
                changed = self.rows[3][:]
                changed[address] = value
                with self.assertRaises(ValueError):
                    project(self.rows[:3] + [changed], self.slot)
        with self.assertRaises(ValueError):
            project(self.rows + [self.rows[-1][:-1]], self.slot)
