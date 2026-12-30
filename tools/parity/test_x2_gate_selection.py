"""X2 USA $07:934F gate request, selector order and call costs, without port data."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from native_probe import Probe
from test_x2_airborne_buster_work import PlayerTrace, cost
from test_x2_boss_exceptions import BODY, SHOT, launch, load_game


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class GateSelectionTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_request_checks_the_whole_byte_and_stages_the_owner_before_the_call(self):
        for link in (0, 1, 2, 0x80, 0xFF):
            with self.subTest(link=link):
                p = launch(self.image, 7270, 1150, camera_x=7168, camera_y=767)
                p.put(SHOT, 0)
                p.d = BODY
                for address, value in ((BODY, 1), (BODY + 10, 14), (0x1F39, link), (0x1FAD, 0),
                                       (0x1F18, 9), (0x1F1A, 4), (0xCF, 9)):
                    p.put(address, value)
                p.put(0x09DD, 7304, 2)
                p.put(0x09E0, 811, 2)
                p.put(0x0A7A, link)
                p.trace = PlayerTrace(p)
                calls = []

                def remember(cpu):
                    calls.append((cpu.a & 255, cpu.d, cpu.byte(BODY + 1), cpu.word(0x40),
                                  cpu.byte(0x1F18), cpu.byte(0x1F1A)))

                p.run(0x07934F, stop={0xB1A8}, hooks={0x8457: remember})
                self.assertEqual([(0x26, BODY, 2, 0x0101, 10, 5)] if link else [], calls)
                self.assertEqual(0xB1A8, p.pc)
                self.assertEqual((link | 0x30, 2, 10, 5, 0x101, 0xAD38), (p.byte(0x0A7A), p.byte(0xCF),
                    p.byte(0x1F18), p.byte(0x1F1A), p.word(0x40), p.word(0x42)))
                cycles = [cost(*op, pc) for op, pc in zip(p.trace.operations, p.trace[1:] + [p.pc])]
                self.assertEqual(266, sum(cycles[:p.trace.index(0xAD18)]))
                self.assertEqual(1028, sum(cycles[:p.trace.index(0x079366)]))
                self.assertEqual(1210 if link else 1138, sum(cycles[:-1]))
                self.assertEqual(32, cycles[-1])

    def test_descriptor_calls_dependents_before_the_head_without_transmitting(self):
        for selector, dependents in ((0x11, ()), (0x12, (0x4D, 0x4F, 0x50, 0x53, 0x5A)),
                                     (0x13, (0x4E, 0x50, 0x51, 0x55, 0x5B)), (0x26, (0x4D, 0x4F, 0x54))):
            with self.subTest(selector=selector):
                p = Probe(self.image, db=6, d=BODY, m=8, ix=8)
                p.a = selector
                calls = []

                def remember(cpu):
                    calls.append((cpu.a & 255, cpu.y))

                # Observe each nested JSR but stop at the primary tail jump.
                p.run(0x8457, hooks={0x837B: remember}, stop={0x837B})
                self.assertEqual(0x837B, p.pc)
                self.assertEqual([(entry, 0xF9) for entry in dependents], calls)
                self.assertEqual((selector, 0xFA, selector), (p.a & 255, p.y, p.byte(0x7EFFFD)))


if __name__ == "__main__":
    unittest.main()
