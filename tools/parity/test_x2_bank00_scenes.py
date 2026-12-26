"""X2 USA stage scene probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import C, Z, Probe


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank00Scenes(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def scene(self):
        p = self.probe()
        p.run(0x801A, stop={0x8047}, limit=4000)  # Relocate short inline queue reader.
        p.run(0xCE41, limit=1400)
        p.put(0x7F5E, 0)
        p.put(0x6620, 0)
        return p

    def test_a58e_resume_queues_brightness_then_waits_for_the_sign_bit(self):
        p = self.scene()
        initial = []

        def observe(c):
            initial.append(c.trace[-1])

        p.run(0xA556, stop={0x815F}, hooks={addr: observe for addr in (0xA1CC, 0xAFB6, 0x815F, 0xA6B5)})
        self.assertEqual(initial, [0xA565, 0xA574, 0xA577, 0xA57A])
        self.assertEqual((p.byte(0x1FAD), p.byte(0x1FB4), p.word(0xD3)), (7, 4, 0x100))
        requests = []
        p.run(0xA556, hooks={0x8457: lambda c: requests.append(c.a & 255)})
        self.assertEqual(requests, [0x30])
        self.assertEqual((p.word(0xD3), p.word(0x70), p.word(0x72)), (2, 0x101, 0x864D))
        for signal in (0, 0x7F, 0x80, 0xFF):
            p = self.scene()
            p.put(0xD3, 2)
            p.put(0xD4, 0x4321, 2)
            p.put(0xB4, 15)
            p.put(0x1F36, signal)
            p.run(0xA556, limit=5000)
            updating = signal < 0x80
            self.assertEqual(0xCE73 in p.trace, updating)
            self.assertEqual(0xD25A in p.trace, updating)
            self.assertEqual(p.byte(0x09CC), int(updating))
            self.assertEqual((p.byte(0xD3), p.word(0xD4), p.byte(0xB4)),
                             (2, 0x4321, 15) if updating else (4, 0, 0))
            self.assertEqual((p.d, p.db, p.m, p.ix), (0, 6, 8, 8))

    def test_a1cc_resets_fractions_but_preserves_all_three_part_bytes(self):
        p = self.probe()
        p.put(0x4210, 0)
        p.put(0x1FD6, 0xF38091, 3)
        for d in range(0xD18, 0xE59, 0x40):
            for offset in range(0x40):
                p.put(d + offset, 255)
        p.run(0xA1CC, stop={0x815F}, hooks={0xAFB6: lambda c: None}, limit=20000)
        self.assertIn(0xDA55, p.trace)
        self.assertEqual(span(p, 0xD18, 6 * 0x40), bytes(6 * 0x40))
        self.assertEqual(span(p, 0x1FD6, 3), bytes([0x91, 0x80, 0xF3]))

    def test_a5bf_six_record_heads_resource_order_and_fourteen_visit_wait(self):
        p = self.probe()
        slots = range(0xD18, 0xE59, 0x40)
        for slot in slots:
            p.put(slot, 0x6FFFFF, 3)
        for addr in (0x1E5D, 0x1E60, 0xB5, 0xB7, 0xB9, 0xBB):
            p.put(addr, 0xFFFF, 2)
        p.put(0x1F54, 5)
        p.put(0xD3, 4)
        p.put(0xD5, 0x42)
        calls = []

        def observe(c):
            calls.append((c.trace[-1], c.y if c.trace[-1] in (0xA5D1, 0xA5D9) else c.a & 255))

        p.run(0xA556, hooks={addr: observe for addr in (0xA1CC, 0xAFB6, 0x815F, 0x849D, 0x8457)},
              stop={0x85F7}, limit=3000)
        self.assertEqual([pc for pc, _ in calls], [0xA5BF, 0xA5D1, 0xA5D4, 0xA5D9, 0xA5DC, 0xA609, 0xA60F])
        self.assertEqual([calls[i][1] for i in (1, 3, 5, 6)], [0x2C, 0x5E, 0x63, 0x1C])
        self.assertEqual(p.trace.count(0x018011), 3)
        self.assertEqual([p.word(d) for d in slots], [1, 1, 0, 0, 0, 1])
        self.assertTrue(all(p.byte(d + 2) == 0x6F for d in slots))
        self.assertEqual((p.word(0x1E5D), p.word(0x1E60), span(p, 0xB5, 8)), (0, 0, bytes(8)))
        self.assertEqual((span(p, 0x1F21, 3), p.byte(0x1F54)), (bytes([6, 4, 4]), 0))
        self.assertEqual((p.pc, p.word(0xD4), p.byte(0xE0)), (0x85F7, 0x4202, 14))
        for left in range(13, -1, -1):
            p.run(0xA556)
            self.assertEqual((p.pc, p.byte(0xE0), p.word(0xD4)), (0xA651, left, 0x4202 if left else 4))
        p.put(0xD4, 2)
        p.run(0xA556)
        self.assertEqual((p.byte(0xE0), p.byte(0xD4)), (255, 2))

    def test_a652_scene_uses_the_new_marker_on_the_following_visit(self):
        p = self.scene()
        p.put(0xD3, 0x0404, 2)
        for d in (0xD18, 0xD58, 0xE58):
            p.put(d, 1)
        uploads = {
            85: [(0x08E6, 40)],
            112: [(0x09AA, 24)],
            132: [(0x51EA, 24), (0x520A, 24), (0x522A, 24)],
        }
        signals, retired, submitted, colors = [], [], [], []
        starts = {84: (0xD98, 0, 77, 128), 111: (0xDD8, 1, 63, 126), 131: (0xE18, 2, 77, 128)}
        yields = []
        for t in range(1, 233):
            p.put(0xA1, 0)  # Observe each new request independently.
            p.run(0xA556 if t == 1 else 0xA652, stop={0xA663},
                  hooks={0x815F: lambda c: yields.append(c.byte(0x09CC))}, limit=5000)
            self.assertEqual((p.pc, p.d, p.db, p.m, p.ix), (0xA663, 0, 6, 8, 8))
            self.assertEqual(p.word(0xD1D), max(36, 320 - 4 * (t - 1)))
            self.assertEqual(p.byte(0xD1A), 2 * sum(t >= n for n in (72, 84, 111, 165)))
            self.assertEqual(p.byte(0xD5), 2 * sum(t >= n for n in (85, 112, 132, 231)))
            self.assertEqual(p.byte(0x1F54), sum(t >= n for n in starts))
            self.assertIn(0xD25A, p.trace)
            if 2 <= t <= 71:
                self.assertEqual((p.word(0xD5D), p.word(0xE5D)), (p.word(0xD1D),) * 2)
                self.assertIn(0x2FFCB5, p.trace)
                self.assertEqual(0x2FFCB7 in p.trace, t % 2 == 0)
            if t == 72:
                self.assertEqual((p.byte(0xD58), p.byte(0xE58)), (0, 0))
                self.assertNotIn(0x2FFD67, p.trace)
            if t in starts:
                d, variant, x, y = starts[t]
                self.assertEqual((p.word(d), p.byte(d + 11), p.word(d + 5), p.word(d + 8)),
                                 (0x101, variant, x, y))
                self.assertEqual((p.word(d + 26), p.word(d + 28)), (0x680 if variant == 2 else 0x600, 0))
            for pc, d in ((0x2FFD19, 0xD98), (0x2FFD15, 0xDD8), (0x2FFD11, 0xE18)):
                if pc in p.trace:
                    retired.append((t, d, p.word(d + 5)))
                    self.assertEqual(p.byte(d), 0)
            if 0x851E in p.trace or 0x8549 in p.trace:
                signals.append((t, p.word(0x09A0 + p.byte(0x09D3))))
            if p.byte(0xA1):
                colors.append(t)
                source = 0x05D3E0 + (0, 32, 64, 96, 64, 32, 0)[len(colors) - 1]
                self.assertEqual(span(p, 0x340, 32), read(self.image, source, 32))
            if p.byte(0xA5):
                submitted.append(t)
                cursor = 0
                for target, count in uploads[t]:
                    self.assertEqual((p.byte(0x600 + cursor), p.word(0x601 + cursor), p.byte(0x603 + cursor)),
                                     (128, target, count))
                    cursor += 4 + count
                self.assertEqual(p.byte(0xA5), cursor)
                p.run(0x7E227F)  # Execute the uploaded reader, no DMA or NMI simulation.
                self.assertEqual(p.byte(0xA5), 0)
                self.assertEqual([v for a, v in p.writes if a & 65535 == 0x4305], [n for _, n in uploads[t]])
                self.assertEqual([v for a, v in p.writes if a & 65535 == 0x420B], [1] * len(uploads[t]))
            p.run(0xA663, stop={0xA652})
        self.assertEqual(yields, list(range(1, 233)))
        self.assertEqual(submitted, [85, 112, 132])
        self.assertEqual(retired, [(126, 0xD98, 323), (155, 0xDD8, 321), (170, 0xE18, 324)])
        self.assertEqual(signals, [(84, 0x1275), (111, 0x1275), (131, 0x1276), (207, 0x001D)])
        self.assertEqual(colors, list(range(207, 232, 4)))
        self.assertEqual((p.byte(0x1F55), p.byte(0x1F56)), (7, 4))

    def test_a66f_marker_must_equal_next_value_skipping_ahead_stalls(self):
        for d5, accepted in ((0, 1), (2, 2), (4, 3)):
            for signal in (accepted - 1, accepted + 1, 0xFF):
                p = self.probe()
                p.put(0xD5, d5)
                p.put(0x1F54, signal)
                p.put(0x09CC, 255)
                p.run(0xA652, stop={0xA65A})
                self.assertEqual((p.byte(0x09CC), p.byte(0xD5), p.byte(0xA5)), (0, d5, 0))
                self.assertNotIn(0x8669, p.trace)
                self.assertFalse(p.p & Z)
                self.assertEqual(bool(p.p & C), signal > accepted)
        p = self.probe()
        p.put(0xD5, 6)
        p.run(0xA652, stop={0xA65A})
        self.assertEqual((p.byte(0xD5), p.byte(0x1F56)), (6, 255))
        self.assertTrue(p.p & Z)

    def test_fb93_parts_sign_bits_and_the_unguarded_primary(self):
        for mask in range(8):
            p = self.probe(0x1800)
            for index in range(3):
                p.put(0x1FD6 + index, 0x80 | index if mask & 1 << index else 0x7F)
            p.put(0xD58, 1)
            p.put(0xE58, 1)
            p.run(0xA765)
            primary = 0x30 if mask == 7 else 0x32
            self.assertEqual((p.d, p.db, p.m, p.ix), (0x1800, 6, 8, 8))
            self.assertEqual((p.word(0xD18), p.word(0xD29), p.word(0xD69), p.word(0xE69)),
                             (0x100, primary, 0x200 | primary, 0x234))
            for d, selector in ((0xD18, 6), (0xD58, 7), (0xE58, 14)):
                self.assertEqual(p.byte(d + 0x16), 0x3A)
                self.assertEqual(p.word(d + 0x14), 0xE489 + p.word(0x2FE489 + 2 * selector))

    def test_fc0a_and_fc26_bit_six_does_not_require_equality(self):
        for call, d, state in ((0x2FFC0A, 0xD98, 2), (0x2FFC26, 0xDD8, 4)):
            for marker in (0, 0x40, 0x41, 0x80, 0xC0):
                p = self.probe(0xD18)
                p.put(0xD1A, state)
                p.put(0xD27, marker)
                p.put(0xD2B, 2)
                p.put(d, 0xFF)
                p.run(call)
                fires = bool(marker & 0x40)
                self.assertEqual((p.byte(d), p.byte(0xD1A), p.byte(0x1F54)),
                                 (0, state + 2, 1) if fires else (255, state, 0))

    def test_fc44_only_exact_40_launches_negative_has_priority(self):
        for marker in (0x00, 0x40, 0x41, 0x80, 0xC0):
            p = self.probe(0xD18)
            p.put(0xD1A, 6)
            p.put(0xD27, marker)
            p.put(0xD2B, 2)  # Pose time stays nonzero, flags survive the real advance.
            p.put(0xD2E, 0x3A)
            p.put(0x1F54, 2)
            p.run(0x2FFC44)
            launch = marker == 0x40
            self.assertEqual((p.byte(0xE18), p.byte(0x1F54)), (int(launch), 2 + launch))
            self.assertEqual(p.byte(0xD1A), 8 if marker & 0x80 else 6)
            self.assertEqual(0x08C690 in p.trace, bool(marker & 0x80))

    def test_fcb8_retirement_uses_variant_and_pre_motion_position(self):
        p = self.probe(0xDD8)
        p.put(0xDD8, 0x101, 2)
        p.put(0xD98, 1)
        p.put(0xDE3, 0)
        p.put(0xDDD, 319, 2)
        p.put(0xDF2, 0x0600, 2)
        p.run(0x2FFCB8)
        self.assertEqual((p.word(0xDDD), p.byte(0xD98), p.byte(0xDD8)), (325, 1, 1))
        p.run(0x2FFCB8)
        self.assertEqual((p.word(0xDDD), p.byte(0xD98), p.byte(0xDD8)), (325, 0, 1))
        self.assertNotIn(0xD9AF, p.trace)


if __name__ == "__main__":
    unittest.main()
