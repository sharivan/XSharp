"""B234. Exercise both callers of the X2 scanner marker consumer."""

import os
import unittest

from annotated_routines import load_game
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the supplied X2 USA revision")
class ScannerCues(unittest.TestCase):
    def test_capture_and_raider_intro_request_two_pulses(self):
        image = load_game("X2")
        slot = 0x0D18
        for entry, level in ((0x03C518, 0), (0x03C518, 1), (0x03C518, 2), (0x03C75E, 2)):
            with self.subTest(entry=entry, level=level):
                cpu = Probe(image, d=slot, db=6, a=7 + level)
                cpu.put(slot + 0x16, 0x74)
                cpu.put(slot + 0x17, 0xFF)
                cpu.put(slot + 0x34, 60)
                cpu.run(0x08C690)
                events = []
                for tick in range(1, 61):
                    cpu.run(entry)
                    if 0x00851E in cpu.trace:
                        events.append(tick)
                        self.assertEqual(cpu.byte(slot + 0x17) & 127, 10)
                        self.assertEqual(cpu.byte(slot + 15), 0)
                    self.assertEqual(cpu.s, 0x1FF)
                self.assertEqual(events, [29 + 4 * level, 47 + 4 * level])
                self.assertEqual(cpu.byte(0x09D3), 4)
                self.assertEqual((cpu.byte(0x09A2), cpu.byte(0x09A4)), (0x75, 0x75))
                self.assertEqual(cpu.byte(0x1F59), int(entry == 0x03C518))
