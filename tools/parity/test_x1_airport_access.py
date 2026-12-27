"""X1/05 isolated contact boundaries. Stage geometry, actor code and pellets
come from the local USA image. Camera, actors and standing X are controlled."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x1_bee_capacity import ACTOR, WEAPON, asm, entry, level, select, weapon_visit

STAGE_OBJECT = 0x1628


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class AirportAccess(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.base = level(asm.load_game("X1"), 5)
        cls.base.put(0xBC8, 0xA552, 2)

    def actor(self, address, kind, subtype, x, y, slot=ACTOR):
        p = deepcopy(self.base)
        entry.layers._camera(p, x - 128, y - 96, x - 96)
        p.put(slot, 1)
        p.put(slot + 10, kind)
        p.put(slot + 11, subtype)
        p.put(slot + 5, x, 2)
        p.put(slot + 8, y, 2)
        select(p, slot)
        p.run(address, limit=6000)
        return p

    def test_each_shootable_end_accepts_one_pellet_at_both_horizontal_edges(self):
        for subtype, x in ((0, 1416), (1, 1912)):
            base = self.actor(0x87B542, 0x41, subtype, x, 608)
            for dx in (-13, -12, 0, 12, 13):
                with self.subTest(subtype=subtype, dx=dx):
                    p = deepcopy(base)
                    p.put(WEAPON, 1)
                    p.put(0xBAD, x + dx - 16, 2)
                    p.put(0xBB0, 611, 2)
                    p.put(0xBB9, 64)
                    p.put(0xBDD, 1)
                    weapon_visit(p)
                    self.assertEqual((x + dx, 608), (p.word(WEAPON + 5), p.word(WEAPON + 8)))
                    self.assertEqual(2, p.byte(ACTOR + 39))
                    select(p, ACTOR)
                    p.run(0x87B542, stop=(0x848011, 0x8087A2), limit=17000)
                    hit = abs(dx) <= 12
                    self.assertEqual(hit, p.pc == 0x848011)
                    self.assertEqual(0x81 if hit else 2, p.byte(ACTOR + 39))
                    if hit:
                        self.assertEqual((subtype, x - 8, 560), (p.a & 255, p.word(0x2C), p.word(0x2E)))

    def test_contact_registers_before_boarding_gate_and_falling_delay(self):
        for address, kind, x, y, slot, controls in (
            (0x87C07A, 0x48, 6208, 352, ACTOR,
             ((-45, 2, False), (-44, 2, True), (54, 2, True), (55, 2, False), (0, 1, False),
              (0, 2, True), (0, 8, True), (0, 9, False), (0, 10, False))),
            (0x81EC40, 0x16, 6120, 231, STAGE_OBJECT,
             ((-1, 12, False), (0, 0, True), (19, 27, True), (20, 12, False), (0, 28, False))),
            (0x87EE82, 0x10, 5584, 272, STAGE_OBJECT,
             ((0, -24, False), (0, -23, True), (30, -23, True), (31, -23, False), (-30, -23, True))),
        ):
            base = self.actor(address, kind, 0x16 if kind == 0x16 else 0, x, y, slot)
            for dx, dy, expected in controls:
                with self.subTest(kind=kind, dx=dx, dy=dy):
                    p = deepcopy(base)
                    p.put(0xBAD, x + dx, 2)
                    p.put(0xBB0, y + dy, 2)
                    p.put(0xBD3, 0, 2)
                    select(p, slot)
                    p.run(address, stop=(0x849FF2, 0x849F85), limit=12000)
                    self.assertEqual(expected, p.pc in (0x849FF2, 0x849F85) or bool(p.byte(slot + 44)))
