"""X2 USA. Compare roaming Violen with his own preceding placement and the linked flail."""

from copy import deepcopy
import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_cx4_preview import SquareRoot
from test_x2_bank29_violen import defeat_visits, room, tick
from test_x2_bank29_weapon import RecallMath
from test_x2_violen_fortress import sample


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2ViolenRoaming(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_hunter_choices_include_the_grounded_punch_instead_of_the_block_command(self):
        p, body, _ = room(self.image, 1)
        patterns = ((1, [2, 2, 10, 12, 6, 10, 12, 2, 2, 6, 2, 12, 2, 2, 12, 2]),
                    (9, [10, 2, 10, 12, 16, 10, 12, 10, 2, 16, 10, 12, 2, 16, 12, 10]))
        for stage, choices in patterns:
            p.put(0x1FAD, stage)
            for column, expected in enumerate(choices):
                with self.subTest(stage=stage, column=column):
                    q = deepcopy(p)
                    q.d = body
                    q.put(body + 1, 2)
                    q.put(body + 2, 0, 2)
                    q.run(0x29A413, hooks={0x08CB42: lambda c: setattr(c, "a", column)})
                    self.assertEqual(1, q.trace.count(0x29A42F))
                    self.assertEqual(expected, q.byte(body + 2))

    def test_punch_consumes_the_five_variants_even_without_a_free_projectile_slot(self):
        p, body, _ = room(self.image, 1)
        for free in (True, False):
            q = deepcopy(p)
            q.d = body
            q.put(body + 1, 2)
            q.put(body + 2, 6)
            q.put(body + 3, 4)
            q.put(body + 55, 5)
            for slot in range(0x1318, 0x1518, 64):
                q.put(slot, 1)
            for variant in range(4, -1, -1):
                with self.subTest(free=free, variant=variant):
                    calls = []
                    if free:
                        q.put(0x1318, 0)
                    q.put(body + 15, 128)
                    q.run(0x29A4F1, hooks={0x851E: lambda c: calls.append(c.a & 255)})
                    self.assertEqual([0x71] if free else [], calls)
                    self.assertEqual(variant, q.byte(body + 55))
                    self.assertEqual(6 if variant else 0, q.byte(body + 2))
                    if free:
                        self.assertEqual((1, 0x28, variant), (q.byte(0x1318), q.byte(0x1322), q.byte(0x1323)))

    def test_retreat_keeps_accelerating_upward_until_the_weapon_retires(self):
        p, body, weapon = room(self.image, 1)
        for visit in range(1, 123):
            tick(p, visit)
        for elapsed, trace in defeat_visits(p, body, 123, 107, 1, 65):
            if elapsed == 61:
                self.assertEqual((0xC1, 0x81), (p.byte(0x1FD8), p.byte(0x1F3F)))
            if elapsed == 65:
                start = p.word(body + 8) * 256 + p.byte(body + 7)
            if 66 <= elapsed <= 104:
                age = elapsed - 65
                self.assertIn(0x00D957, trace)
                self.assertEqual(64 * age, p.word(body + 28))
                self.assertEqual(start - 32 * age * (age + 1), p.word(body + 8) * 256 + p.byte(body + 7))
            if elapsed in (103, 104, 105):
                self.assertEqual((elapsed < 105, elapsed < 104), (bool(p.byte(body)), bool(p.byte(weapon))))

    def test_every_body_and_flail_visit_from_the_roaming_event(self):
        p, body, weapon = room(self.image, 1)
        p.run(0xCE41, limit=1400)
        p.put(0x7F5E, 0)
        p.put(0xC3, 0x81)
        p.d = body
        p.put(0x09D6, 0x634B, 2)
        p.put(0x09DD, 3920, 2)
        digest = hashlib.sha256()

        def slot(address):
            return bytes(p.byte(address + i) for i in range(64))

        with RecallMath(self.image, SquareRoot()).attach(p):
            for visit in range(1, 701):
                trace = tick(p, visit)
                row = sample(slot(body), slot(weapon), p.word(0x09D6), trace)
                digest.update(struct.pack("<22i", *row))
        self.assertEqual("BF7D1FB846272621AD40FCDCD59F70920240B2E8BCBE3A78D99F439E9A2B30F9", digest.hexdigest().upper())


if __name__ == "__main__":
    unittest.main()
