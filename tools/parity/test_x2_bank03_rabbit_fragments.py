"""X2 USA player Rabbit breakup, small-slot flight and post-ejection bursts."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X, Probe
from test_x2_bank03_rabbit import ARMOR, damage_samples, step


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class RabbitDestruction(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def source(self, available=40):
        p = Probe(self.image, db=6, d=ARMOR)
        p.put(ARMOR + 5, 120, 2)
        p.put(ARMOR + 8, 110, 2)
        p.put(ARMOR + 0x11, 0x59)
        p.put(ARMOR + 0x33, 0x40)
        p.put(0x09D6, 0x1234, 2)
        for i, d in enumerate(range(0x1818, 0x1D18, 32)):
            p.put(d, 0 if i < available else 0x0100, 2)
            p.put(d + 4, 192)
            p.put(d + 7, 64)
            p.put(d + 12, 0xABBA, 2)
        return p

    def test_admission_retries_the_tail_without_the_pilot_pair(self):
        expected = list(range(0x38, 0x41)) + [0x40, 0x3F] * 4
        for available in range(19):
            p = self.source(available)
            commands = []
            p.run(0x0389E1, hooks={0x851E: lambda c: commands.append((c.a & 255, c.word(0x09D6)))}, limit=6000)
            count = min(available, 17)
            self.assertEqual(commands, [(0x29, 0x1234)])
            self.assertEqual(p.trace.count(0xDA97), count + int(available < 9) + int(available < 17))
            self.assertEqual(p.trace.count(0x08CB42), 2 * count)
            self.assertNotIn(0x038B02, p.trace)
            for i, subtype in enumerate(expected[:count]):
                d = 0x1818 + 32 * i
                self.assertEqual((p.byte(d + 10), p.byte(d + 11)), (0x2B, subtype))
                self.assertEqual((p.word(d + 12), p.byte(d + 17)), (0, 0x70) if i < 9 else (0xABBA, 0x59))
                self.assertEqual((p.byte(d + 4), p.byte(d + 7), p.word(d + 30)), (192, 64, 48))

    def test_initialization_and_flight_do_not_redraw_the_launch(self):
        p = self.source()
        p.run(0x0389E1, hooks={0x851E: lambda c: None}, limit=6000)
        seed = p.word(0x09D6)
        for i in range(17):
            d = 0x1818 + i * 32
            image = 47 + p.byte(d + 11) - 0x38
            x, y = 120 * 256 + 192, 110 * 256 + 64
            horizontal = (p.word(d + 26) ^ 0x8000) - 0x8000
            upward = p.word(d + 28)
            for tick in range(18):
                # Direct entry to the native small-object callback. Restore
                # the dispatcher register widths and clear the submission list.
                p.p, p.db, p.d, p.x, p.y = M | X, 6, d, 0, 0
                p.put(0xE9, 0, 2)
                p.run(0x01F068)
                self.assertNotIn(0x08CB42, p.trace)
                self.assertEqual(p.word(0x09D6), seed)
                if tick:
                    upward -= 48
                    x += horizontal
                    y -= upward
                self.assertEqual((p.word(d + 5) * 256 + p.byte(d + 4), p.word(d + 8) * 256 + p.byte(d + 7)), (x, y))
                self.assertEqual((p.word(d + 26), p.word(d + 28)), (horizontal & 65535, upward & 65535))
                self.assertEqual((p.byte(d + 16), p.byte(d + 19), p.word(d + 20), p.byte(d + 23) & 127),
                                 (tick, 16 - tick % 16, 0xD351 + 5 * (image - 47), image))
                self.assertEqual(0x00D859 in p.trace, bool(tick and (tick ^ i) & 1))

    def test_exit_on_the_breakup_visit_launches_once_before_the_occupancy_check(self):
        before = next(p for tick, p in damage_samples(self.image, 2, visits=491) if tick == 491)
        for edge in (492, 493, 494):
            p = deepcopy(before)
            launches = []
            for tick in range(492, 496):
                held, pressed = {edge - 1: (0x0800, 0), edge: (0x8800, 0x8000)}.get(tick, (0, 0))
                step(p, tick + 64, held, pressed)
                launches.extend([tick] * p.trace.count(0x0387B4))
                if tick == 494:
                    self.assertIn(0x0389BE, p.trace)
                    if edge == 493:
                        self.assertLess(p.trace.index(0x0387B4), p.trace.index(0x0389BE))
                    self.assertEqual(p.byte(ARMOR + 11), 13 if edge < 494 else 0)
                    self.assertEqual(p.byte(0x0A7B), 0x86)
            self.assertEqual(launches, [min(494, edge + 1)])

    def test_spread_and_centered_bursts_draw_before_admission(self):
        # $08:E10B uses the global counter. $08:E0F0 ignores it.
        for available in (0, 1):
            for frame, seed, remaining, commands, draws, pos in (
                    (1, 0x1234, 20, [], 0, None), (8, 0x1234, 20, [], 2, (117, 123)),
                    (16, 0x1234, 20, [0x23], 3, (120, 132)), (16, 0x1235, 20, [0x26], 3, (121, 133)),
                    (17, 0x1234, 1, [0x23], 0, (120, 110))):
                p = self.source(available)
                p.put(0x09D6, seed, 2)
                p.put(ARMOR + 0x2C, remaining)
                p.put(0x09CC, frame)
                actual = []
                p.run(0x0389EC, hooks={0x851E: lambda c: actual.append(c.a & 255)}, limit=2000)
                self.assertEqual(actual, commands)
                self.assertEqual(p.trace.count(0x08CB42), draws)
                self.assertEqual(p.trace.count(0xDA97), int(pos is not None))
                if available and pos:
                    self.assertEqual((p.word(0x181D), p.word(0x1820)), pos)
                    self.assertEqual((p.byte(0x1822), p.byte(0x1823)), (2, 5))


if __name__ == "__main__":
    unittest.main()
