"""Controlled X1 USA probes for room $1D's terrain and effect programs."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x1_rt55j import (
    BODY, EFFECT, PIECE, PLAYER, ROOM, WEAPON, Probe, asm, event, fields, frame, point, select,
)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class BarrierTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game("X1")

    def test_reusing_the_item_record_changes_the_second_and_third_landings(self):
        # Ordinary play reuses the same item record. The independent control
        # clears its fractions while vacant to model fresh allocations.
        for fresh in (False, True):
            with self.subTest(fresh=fresh):
                cpu = Probe(self.rom, d=0, db=0x86)
                cpu.put(0x1F7A, 2)
                cpu.run(0x80BAD7, limit=500000)
                fields(cpu, ROOM, {0: 1, 10: 29})
                fields(cpu, ROOM, {5: 1536, 8: 320}, 2)
                fields(cpu, PLAYER, {5: 1584, 8: 416}, 2)
                cpu.put(0xBCF, 16)
                cpu.put(0x1E4D, 1536, 2)
                cpu.put(0x1E50, 256, 2)
                cpu.put(0x7F8316, 0x2A)
                landings = []
                for visit in range(1, 380):
                    if fresh and not cpu.byte(PIECE):
                        cpu.put(PIECE + 4, 0)
                        cpu.put(PIECE + 7, 0)
                    if visit == 363:
                        cpu.put(0xBAD, 1664, 2)
                    if frame(cpu, visit):
                        landings.append((visit, point(cpu, PIECE)))
                self.assertEqual([position for _, position in landings],
                                 [(1552, y) for y in range(432, 271, -32)])
                self.assertEqual([visit for visit, _ in landings],
                                 [115, 170, 224, 276, 326, 375] if fresh
                                 else [115, 169, 223, 276, 326, 375])

    def test_failed_body_reservation_wraps_the_timer_before_the_zero_command(self):
        cpu = Probe(self.rom, d=ROOM, db=0x86)
        fields(cpu, ROOM, {0: 1, 1: 4, 4: 1, 7: 1, 10: 29})
        for slot in range(BODY, WEAPON, 64):
            cpu.put(slot, 1)
        event(cpu)
        self.assertEqual((cpu.byte(ROOM + 1), cpu.byte(ROOM + 4), cpu.byte(ROOM + 7)), (12, 0, 0))
        for visit in range(1, 256):
            event(cpu)
            self.assertEqual(cpu.byte(ROOM + 7), 256 - visit)
            self.assertNotIn(0x848000, cpu.trace)
        # The actor does not select a six-row exit here. Stop before
        # executing a map program with an unprepared exit position.
        event(cpu, stop=(0x848000,))
        self.assertEqual((cpu.pc, cpu.a & 255, cpu.byte(ROOM + 7)), (0x848000, 0, 0))

    def test_burst_draws_subtypes_only_for_admitted_slots_then_vectors_in_slot_order(self):
        variants = (198, 197, 198, 199, 196, 197, 197, 198)
        vectors = ((384, 512), (128, 1152), (512, 1152), (-512, 768),
                   (384, 640), (-384, 1408), (-640, 1024), (-512, 1152))
        for free, seed in ((0, 0x1234), (1, 13930), (2, 41741), (8, 6586), (9, 6586)):
            cpu = Probe(self.rom, d=ROOM, db=0x86)
            fields(cpu, ROOM, {0: 1, 1: 12, 4: 6, 7: 1, 10: 29})
            fields(cpu, ROOM, {5: 1552, 8: 272}, 2)
            cpu.put(0xBA6, 0x1234, 2)
            for slot in range(EFFECT + free * 32, ROOM, 32):
                cpu.put(slot, 1)
            cpu.run(0x87FC92)
            self.assertEqual(cpu.word(0xBA6), seed)
            self.assertEqual(cpu.byte(EFFECT + min(8, free) * 32 + 10), 0)
            for index, variant in enumerate(variants[:free]):
                slot = EFFECT + index * 32
                self.assertEqual((cpu.byte(slot + 10), cpu.byte(slot + 11), point(cpu, slot)),
                                 (43, variant, (1552, 272)))
                if free < 8:
                    continue
                select(cpu, slot)
                cpu.run(0x83F945)
                vx, vy = vectors[index]
                self.assertEqual((cpu.word(slot + 26), cpu.word(slot + 28), cpu.word(slot + 30)),
                                 (vx & 65535, vy, 48))
                self.assertEqual((cpu.byte(slot + 11), cpu.byte(slot + 18), cpu.byte(slot + 22)),
                                 ((index & 1) * 32, 0 if variant & 1 else 2, 20))
                self.assertEqual(point(cpu, slot), (1552, 272))
            if free >= 8:
                self.assertEqual(cpu.word(0xBA6), 35546)


if __name__ == "__main__":
    unittest.main()
