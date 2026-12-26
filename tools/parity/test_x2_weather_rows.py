"""X2 weather selector, row builders and HDMA register requests. No video emulation."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe, C, N, V, Z

SLOT = 0x1818
A, B = 0x7FD044, 0x7FD0CC


def data(cpu, start, count):
    return bytes(cpu.byte(start + i) for i in range(count))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA revision")
class WeatherRows(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X2")

    def test_every_phase_every_shift_and_both_pages(self):
        horizontal = asm.read(self.image, 0x06E9A9, 32)
        vertical = asm.read(self.image, 0x06E989, 32)
        self.assertEqual(set(horizontal), {0, 1})
        self.assertEqual(set(vertical), {0, 1, 2})
        # Each call covers all phases, including index 31 and one repeated sample.
        for start in range(32):
            for page in (0, 1):
                shift = (start + 5 * page) % 16
                cpu = Probe(self.image, d=SLOT, db=6, m=16, ix=16, p=C | V)
                cpu.put(SLOT + 12, 0x7FE0 | start, 2)
                cpu.put(SLOT + 15, 0xAD40 | page, 2)
                cpu.put(SLOT + 20, 2, 2)
                cpu.put(SLOT + 30, 0xFEA0 | shift, 2)
                cpu.put(0x1E5D, 0xFFFF, 2)
                cpu.put(0x1E9D, 0x1234, 2)
                cpu.run(0x07FE93, limit=3400)
                self.assertEqual(cpu.trace.count(0x07FEB8), 33)
                self.assertEqual(cpu.trace.count(0x07FEDF), 33 * shift)
                self.assertEqual((cpu.a, cpu.x, cpu.y), ((start + 1) % 32,
                                                        66 + page * 68, (start + 1) % 32))
                self.assertEqual((cpu.p, cpu.m, cpu.ix, cpu.db, cpu.d), (0, 16, 16, 6, SLOT))
                self.assertEqual((cpu.word(0), cpu.word(2), cpu.word(4)), (65535, 65535, vertical[start]))
                self.assertEqual((cpu.word(SLOT + 12), cpu.word(SLOT + 15), cpu.word(SLOT + 20)),
                                 (0x7FE0 | start, 0xAD40 | page, 1))
                for base, values in ((A, [(0xFFFF + v) & 65535 for v in horizontal]),
                                     (B, [0x1234 + (v >> shift) for v in vertical])):
                    first = base + 68 * page
                    self.assertEqual([cpu.word(first + i * 2) for i in range(34)],
                                     [values[(start + i) & 31] for i in range(33)] + [0])
                    # The sentinel is written first, and no byte on the inactive page is touched.
                    writes = [a for a, _ in cpu.writes if base <= a < base + 136]
                    self.assertEqual(writes, [first + 66, first + 67, *range(first, first + 66)])

    def test_timer_underflow_expiry_and_last_addition_flags(self):
        for timer, phase, base, remaining, flags in (
                (0, 2, 0xFFFF, 0xFFFF, C | N),
                (2, 2, 0x7FFF, 1, V),
                (1, 0xFFFF, 0x1200, 5, Z),
                (1, 0x7FFF, 0x1200, 5, N)):
            cpu = Probe(self.image, d=SLOT, db=6, m=16, ix=16)
            cpu.put(SLOT + 12, phase, 2)
            cpu.put(SLOT + 20, timer, 2)
            cpu.put(0x1E9D, base, 2)
            cpu.run(0x07FE93, limit=1200)
            self.assertEqual(cpu.word(SLOT + 20), remaining)
            self.assertEqual(cpu.word(SLOT + 12), (phase + (timer == 1)) & 65535)
            self.assertEqual(cpu.p, flags)
            self.assertEqual(cpu.a, 5 if timer == 1 else (phase + 1) % 32)

    def test_setup_and_divider_continue_with_a_frozen_transition(self):
        for action, tail, reload in ((2, 0x07F927, 5), (10, 0x07FCC3, 3)):
            cpu = Probe(self.image, d=SLOT, db=6)
            cpu.put(0x7FCD90, action)
            cpu.put(0x09CC, 1)
            cpu.put(SLOT + 16, 0x5A)
            cpu.run(0x07F7F9, limit=3500)
            self.assertEqual(cpu.byte(0x7FCDA3), action)
            self.assertEqual((cpu.word(SLOT + 12), cpu.word(SLOT + 20)), (0, 2))
            self.assertEqual((cpu.byte(SLOT + 3), cpu.byte(SLOT + 31)), (2, 20))
            tick = phase = 0
            remaining = 3
            for visit in range(1, 14):
                if visit != 1:
                    cpu.run(tail, limit=3500)
                remaining -= 1
                if remaining == 0:
                    phase += 1
                    remaining = reload
                self.assertEqual((cpu.word(SLOT + 12), cpu.word(SLOT + 20)), (phase, remaining))
                self.assertEqual(cpu.word(SLOT + 15), 0x5A00 | (visit & 1))
                self.assertEqual(cpu.byte(SLOT + 31), 20)
                self.assertEqual(cpu.byte(SLOT + 30), 12 if action == 2 else 0)
                for dest, pointer in ((0x0966, 0xD044), (0x0986, 0xD0CC)):
                    row = bytes([0xA0]) + (pointer + tick).to_bytes(2, "little")
                    self.assertEqual(data(cpu, dest, 23), row * 7 + bytes(2))
                tick ^= 68

    def test_action_two_phase_decrements_before_rows_and_unlocks_one_visit_later(self):
        cpu = Probe(self.image, d=SLOT, db=6)
        cpu.put(0x7FCD90, 2)
        cpu.put(0x09CC, 0)
        for visit in range(1, 47):
            cpu.put(0x09CC, visit - 1)
            cpu.run(0x07F7F9 if visit == 1 else 0x07F806, limit=3500)
            count = 12 - ((visit + 3) // 4)
            self.assertEqual(cpu.byte(SLOT + 30), count)
            self.assertEqual(cpu.trace.count(0x07FEDF), 33 * count)
            self.assertEqual(cpu.byte(0x7FCDA2), 2 if visit <= 45 else 0)
            self.assertEqual(cpu.byte(SLOT + 31), 20 if visit <= 45 else 19)
        self.assertEqual((cpu.byte(SLOT + 3), cpu.byte(SLOT + 11)), (4, 4))

    def test_weapon_classifier_inserts_the_intermediate_before_action_ten(self):
        accepted = {7: 10, 16: 10, 8: 8, 17: 8, 12: 0, 21: 0, 14: 2, 23: 2}
        for weapon in range(36):
            cpu = Probe(self.image, db=6, d=0xD18)
            cpu.put(0x1F2F, weapon)
            cpu.put(0x7FCD90, 0)
            cpu.run(0x04992C, stop={0x049941, 0x049948, 0x04995F})  # Z clear after the response
            if weapon not in accepted:
                self.assertEqual((cpu.pc, cpu.word(0x7FCDB0)), (0x049948, 0))
                continue
            action = accepted[weapon]
            self.assertEqual(cpu.pc, 0x049941)
            self.assertEqual((cpu.byte(0), cpu.word(0x7FCDB0)), (action, 600))
            expected = [0, 4, action] if action >= 8 else [0, 2] if action else [0]
            self.assertEqual(cpu.byte(0x7FCDA1), len(expected) - 1)
            self.assertEqual(list(data(cpu, 0x7FCD90, len(expected))), expected)
            if action == 10:
                # A separate, admitted dispatch at the published tail.
                cpu.d = SLOT
                cpu.put(0x7FCDA0, 2)
                cpu.run(0x07F7F9, limit=1500)
                self.assertIn(0x07FC1C, cpu.trace)
                self.assertIn(0x07FE46, cpu.trace)
                self.assertEqual(cpu.byte(0x1F53), 2)

    def test_both_actions_program_distinct_hdma_channels_before_publication(self):
        for action, rows in ((2, [(5, 0x0D, 0x0916), (4, 0x0F, 0x0936)]), (10, [(5, 0x11, 0x0916)])):
            cpu = Probe(self.image, db=0)
            cpu.run(0x00801A, stop={0x8047}, limit=5200)
            cpu.d = SLOT
            cpu.put(0x7FCD90, action)
            cpu.put(0x09CC, 3)
            cpu.put(0x1E5D, 0x180, 2)
            cpu.put(0x1E9D, 0x230, 2)
            cpu.put(SLOT + 4, 0x0EF0, 2)
            for i in range(68):
                cpu.put(B + i, 0xCC)
            cpu.run(0x07F7F9, limit=3400)
            if action == 10:
                self.assertEqual(data(cpu, B, 68), b"\xCC" * 66 + bytes(2))
                table = asm.read(self.image, 0x06E969, 32)
                self.assertEqual([cpu.word(A + i * 2) for i in range(33)],
                                 [(0xC0 + 0x0F + table[i % 32]) & 255 for i in range(33)])
            cpu.d = 0
            cpu.run(0x7E2156)
            mask = sum(1 << channel for channel, _, _ in rows)
            self.assertEqual(cpu.byte(0xC4), mask)
            for channel, selector, base in rows:
                start = 0x4300 + 16 * channel
                self.assertEqual([(bus & 65535, value) for bus, value in cpu.writes
                                  if start <= bus & 65535 < start + 16],
                                 [(start + k, v) for k, v in zip((0, 1, 2, 3, 4, 7),
                                                                (0x42, selector, base & 255, 9, 0, 0x7F))])
            shadow = data(cpu, 0x0952, 80)
            cpu.run(0x7E2314, stop={0x7E232B})
            self.assertEqual(cpu.writes[0], (0x06420C, mask))
            self.assertEqual(cpu.trace.count(0x7E2326), 80)
            self.assertEqual(data(cpu, 0x0902, 80), shadow)
            self.assertEqual(cpu.db, 0)
            for _, _, base in rows:
                self.assertEqual(data(cpu, base, 23), data(cpu, base + 0x50, 23))


if __name__ == "__main__":
    unittest.main()
