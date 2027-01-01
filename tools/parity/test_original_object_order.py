"""Submission order before individual OBJ pieces are packed, on the three USA releases."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe, X
import test_x3_drill_shaft as drill
import test_x3_hell_crusher as crusher


# Entry with a visible slot, first list, return, per-object packer, X, first counter.
SCANS = {
    "X1": (0x8280DF, 0x80D598, 0x80D5A4, 0x80D6BD, 0xBA8, 0xE7),
    "X2": (0x00D884, 0x00D291, 0x00D29D, 0x00D42A, 0x9D8, 0xE8),
    "X3": (0x02D661, 0x038DD7, 0x038DE3, 0x038F70, 0x9D8, 0xE8),
}


class OriginalObjectOrder(unittest.TestCase):
    def scan(self, game):
        if not os.environ.get("XSHARP_TEST_ROM_" + game):
            self.skipTest("Supply the " + game + " USA image")
        enter, scan, end, pack, player, counts = SCANS[game]
        p = Probe(asm.load_game(game), db=6)
        addresses = [0xE68 + 64 * i for i in range(8)]
        for address, selector in zip(addresses, (8, 4, 8, 0, 6, 2, 10, 0x88)):
            p.d = address
            p.put(address + 18, selector)
            p.run(enter)
        self.assertEqual([p.byte(counts + i) for i in range(6)], [2, 1, 1, 1, 1, 2])
        p.d = 0
        p.p &= ~X
        p.put(player + 14, 0x81)
        calls = []
        p.run(scan, stop=(end,), hooks={pack: lambda q: calls.append(q.x)})
        self.assertEqual(calls, [addresses[i] for i in (6, 7, 3, 5)] + [player] +
                         [addresses[i] for i in (1, 4, 0, 2)])

    def test_x1(self):
        self.scan("X1")

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Supply X1 USA")
    def test_x1_reused_shot_is_submitted_before_a_surviving_higher_record(self):
        from test_x1_bank83_weapons import WEAPON, weapon, visit

        image = asm.load_game("X1")
        low, high, last = WEAPON, WEAPON + 64, WEAPON + 128
        for selector in (0, 1, 3):
            with self.subTest(selector=selector):
                p = weapon(image, 0, True, pose=17)
                p.put(high, 1)
                p.put(high + 10, selector)
                p.put(high + 60, 34)
                visit(p, sweep=True)
                # The full charge has no visible muzzle until the next visit.
                self.assertEqual(p.byte(0xE8), 1 if selector == 3 else 2)
                p.put(low, 0)
                p.put(0xE8, 0)
                visit(p, sweep=True)
                self.assertEqual((p.byte(0xE8), p.word(0x960)), (1, high))

                # Two new pellets bracket the live record. Read the counted
                # prefix immediately after $80:D3F3, before the packer clears it.
                for addr in (low, last):
                    for field in range(64):
                        p.put(addr + field, 0)
                    p.put(addr, 1)
                    p.put(addr + 60, 34)
                p.put(0xE8, 0)
                visit(p, sweep=True)
                self.assertEqual(p.byte(0xE8), 3)
                self.assertEqual([p.word(0x960 + 2 * i) for i in range(3)], [low, high, last])

    def test_x2(self):
        self.scan("X2")

    def test_x3(self):
        self.scan("X3")

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Supply X3 USA")
    def test_x3_drill_hub_precedes_extension_even_after_slot_reuse(self):
        image = asm.load_game("X3")
        for reuse in (False, True):
            _, _, p = next(drill.locations(image))
            hub, bit = drill.start(p, reuse)
            for visit in range(3, 10):
                drill.step(p, visit)
                # Reusing a lower address delays the bit's first submission.
                if reuse and visit == 3:
                    self.assertEqual((p.byte(0xED), p.word(0x840), p.byte(bit + 14)), (1, drill.SHAFT, 0))
                    continue
                self.assertEqual([p.byte(a + 18) for a in (drill.BASE, hub, bit, drill.SHAFT)], [4, 6, 8, 8])
                self.assertEqual([p.byte(a) for a in (0xEB, 0xEC, 0xED)], [1, 1, 2])
                self.assertEqual([p.word(a) for a in (0x7C0, 0x800, 0x840, 0x842)],
                                 [drill.BASE, hub, bit, drill.SHAFT])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Supply X3 USA")
    def test_x3_hell_crusher_body_arm_and_treads(self):
        p = crusher.load_room(asm.load_game("X3"))
        for visit in range(225):
            for a in range(0xE8, 0xEE):
                p.put(a, 0)
            p.run(0x00DCC0, limit=9000)
            self.assertEqual([(p.byte(a + 17), p.byte(a + 18)) for a in (0xD18, 0xD58, 0xD98)],
                             [(0x29, 8), (0x39, 2), (0x29, 12)], visit)
            if visit >= 150:
                self.assertEqual((p.word(0x780), p.word(0x840)), (0xD58, 0xD18))
                self.assertEqual(sum(p.byte(a) for a in range(0xE8, 0xEE)), 2)
