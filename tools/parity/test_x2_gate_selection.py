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

    def test_held_hatch_restores_the_saved_origin_before_the_second_player_check(self):
        # Vary the occupied slot, camera cutoff in both axes and script phase.
        # The 16-bit tile read in $00:B742 is distinct from the long write.
        for item, earlier, cx, cy, ticks, script, page, work, queued in (
                (0, 0, 0x1C00, 0x2FF, 1, 0xC94B, 1, 42122, 96),
                (1, 0, 0x1C00, 0x2FF, 1, 0xC94B, 1, 42364, 96),
                (3, 1, 0x1C00, 0x2FF, 1, 0xC94B, 1, 42916, 96),
                (15, 0, 0x1C00, 0x2FF, 1, 0xC94B, 1, 45752, 96),
                (0, 0, 0x1C99, 0x2FF, 1, 0xC94B, 1, 27498, 32),
                (0, 0, 0x1D00, 0x2FF, 1, 0xC94B, 1, 20186, 0),
                (0, 0, 0x1B50, 0x2FF, 1, 0xC94B, 1, 20462, 0),
                (0, 0, 0x1C00, 0x308, 1, 0xC94B, 1, 31730, 48),
                (0, 0, 0x1C00, 0x200, 1, 0xC94B, 1, 21614, 0),
                (0, 0, 0x1C00, 0x208, 1, 0xC94B, 1, 31868, 48),
                (0, 0, 0x1C00, 0x320, 1, 0xC94B, 1, 21338, 0),
                (0, 0, 0x1C00, 0x2FF, 1, 0xC94B, 112, 42122, 96),
                (0, 0, 0x1C00, 0x2FF, 2, 0xC94B, 1, 964, 0),
                (0, 0, 0x1C00, 0x2FF, 1, 0xC948, 1, 1538, 0)):
            with self.subTest(item=item, camera=(cx, cy), ticks=ticks, script=script, page=page):
                p = Probe(self.image, db=6, d=0x14D8, s=0x136, p=0x37)
                door = 0x1518 + item * 48
                p.put(0x1518, earlier)
                for offset, value in ((0, 0x08FF), (5, 0x1C88), (8, 0x307),
                                      (10, 0x8006), (14, 0x81), (20, script),
                                      (26, 0x2F7), (28, 0xFA40)):
                    p.put(door + offset, value, 2)
                p.put(door + 19, ticks)
                p.put(door + 23, 0x1B)
                p.put(0x1F28, 1)
                p.put(0x1E5D, cx, 2)
                p.put(0x1E60, cy, 2)
                p.put(0x9C5, 0x188000, 3)
                p.put(0x7EE85C, page)
                p.put(0x7EE87C, 2)
                p.put(0x09EE, 2, 2)
                p.put(0xA42, 8)
                p.put(0xA7D, 0x12)
                p.put(0xA46, 1)
                p.put(0xA6, 24, 2)
                p.trace = PlayerTrace(p)
                p.run(0x00CED7, stop={0x01DDCF, 0x01DDC3}, limit=3000)
                cycles = [cost(*op, pc) for op, pc in zip(p.trace.operations, p.trace[1:] + [p.pc])]
                self.assertEqual((work, 24 + queued), (sum(cycles), p.word(0xA6)))
                if ticks > 1 or script == 0xC948:
                    self.assertEqual((0x01DDC3, 0, 1), (p.pc, p.byte(0xA7B), p.byte(0xA46)))
                    continue
                self.assertEqual((0x01DDCF, 0x88, 0x92, 0),
                                 (p.pc, p.byte(0xA7B), p.byte(0xA7D), p.byte(0xA46)))
                for column in range(3):
                    first = 0x7E2800 + page * 512 + 0x1EE + column * 2
                    second = 0x7E2C0E + column * 2
                    self.assertEqual(p.word(0x06E375 + column * 2), p.word(first))
                    self.assertEqual(p.word(first), p.word(second))
                if page == 112:
                    self.assertEqual(2, p.word(0x09EE))
                    self.assertEqual(p.word(0x188010), p.word(0x7EF01C))

    def test_hatch_release_reaches_the_first_gate_after_the_remaining_item_slots(self):
        # $01:DDCF is inside the hatch handler, its bank trampoline and
        # the frozen item sweep. Restore only these nested continuations.
        class Release(Probe):
            def _call_stack(self):
                return [('RTS', 0x134), ('RTS', 0x132), ('RTL', 0x12F), ('RTS', 0x12D)]

        for item, enemy, hp, flags, before, after in (
                (0, 0, 1, 0, 5054, 848), (1, 0, 1, 0, 4812, 848),
                (0, 1, 1, 0, 5054, 1090), (15, 14, 1, 0, 1424, 4236),
                (2, 4, 0x80, 0, 4338, 1816), (0, 0, 0, 0, 4822, 848),
                (0, 0, 2, 0x90, 4948, 848), (8, 8, 4, 0x81, 3118, 2784)):
            with self.subTest(item=item, enemy=enemy, hp=hp, flags=flags):
                door, gate = 0x1518 + item * 48, 0xD18 + enemy * 64
                p = Release(self.image, db=6, d=door, s=0x12D, p=0x34)
                for offset, ret, size in ((0x12E, 0xDC97, 2), (0x130, 0xF5ED, 3),
                                          (0x133, 0xCFD3, 2), (0x135, 0xCEDE, 2)):
                    p.put(offset, ret, size)
                for i in range(0x1F25, 0x1F2B):
                    p.put(i, 1)
                p.put(door, 0x08FF, 2)
                p.put(door + 2, 0xAA55, 2)
                p.put(door + 10, 0x8006, 2)
                p.put(door + 14, 0x8001, 2)
                p.put(door + 28, 0xFA40, 2)
                p.put(gate, 1)
                p.put(gate + 5, 0x1C80, 2)
                p.put(gate + 8, 0x360, 2)
                p.put(gate + 10, 14)
                p.put(gate + 14, 0x83)
                for a, v in ((0x9FF, hp), (0xA7D, flags), (0xA7B, 0x88), (0xA08, 3)):
                    p.put(a, v)
                p.trace = PlayerTrace(p)
                p.run(0x01DDCF, stop={0x07934F})
                index = p.trace.index(0xCEE4)
                cycles = [cost(*op, pc) for op, pc in zip(p.trace.operations, p.trace[1:] + [p.pc])]
                self.assertEqual((before, after), (sum(cycles[:index]), sum(cycles[index:])))
                self.assertEqual((gate, 0x07934F, 0xFA40), (p.d, p.pc, p.word(0x9F4)))
                self.assertEqual((0, 0, 0, 0x8006), tuple(p.word(door + i) for i in (0, 2, 14, 10)))
                self.assertEqual([0] * 6, [p.byte(i) for i in range(0x1F25, 0x1F2B)])
                self.assertEqual((0x1C80, 0x360, 3),
                                 (p.word(gate + 34), p.word(gate + 36), p.byte(gate + 14)))
                expected = (0x88, flags, 0, 3) if not hp & 127 else (
                    (0x88, flags | 32, 0, 3) if flags & 16 else (0x9E, flags & 127, 128, 0))
                self.assertEqual(expected, tuple(p.byte(i) for i in (0xA7B, 0xA7D, 0xA46, 0xA08)))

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
