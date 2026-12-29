"""X2 USA. Exercise the two Silk Shot handlers with the original allocator and camera."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x2_bank01_special import SHOT, projectile, update
from test_x2_sonic_slicer import motion


def visit(p, t=0):
    p.p |= M | X
    p.x &= 255
    p.y &= 255
    p.put(0x09CC, t & 255)
    update(p)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to X2 USA")
class SilkShotTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def create(self, material, weapon=9, ordinal=0, phase=0, right=True):
        p = projectile(self.image, weapon, right)
        p.put(0x09FC, 100, 2)
        p.put(0x1F1B, material)
        p.put(0x1FBE, 0xD000, 2)
        p.put(SHOT + 11, ordinal)
        p.put(SHOT + 2, phase)
        p.put(SHOT + 56, material)
        if ordinal:
            p.put(SHOT + 5, 100, 2)
            p.put(SHOT + 8, 100, 2)
            if weapon == 18:
                p.put(0x0A61, 1)
        return p

    def test_aliases_and_prior_contact_spend_a_bounce_before_integrating(self):
        for m, alias, count, vy in [(0, 9, 2, -288), (1, 24, 3, -448),
                                    (2, 27, 1, 768), (4, 30, 127, -688)]:
            with self.subTest(material=m):
                p = self.create(m)
                visit(p)
                self.assertEqual((alias, count), (p.byte(SHOT + 10), p.byte(SHOT + 55)))
                self.assertEqual((32000, 24064, 512, -768), motion(p))
                p.put(SHOT + 43, 4)
                p.put(SHOT + 28, 0xFD00, 2)
                visit(p)
                self.assertEqual(count - 1, p.byte(SHOT + 55))
                self.assertEqual((32000 if count == 1 else 32512, vy), motion(p)[::3])
                self.assertEqual(2 if count == 1 else 0, p.byte(SHOT + 2))

    def test_split_keeps_partial_allocation_and_reloads_id_but_not_motion_material(self):
        for slots in [0, 1, 3, 4]:
            p = self.create(4)
            visit(p)
            for i in range(1 + slots, 9):
                p.put(SHOT + i * 64, 1)
            p.put(SHOT + 1, 6)
            visit(p)
            self.assertEqual((2, 2), (p.byte(SHOT + 1), p.byte(SHOT + 2)))
            visit(p)
            self.assertEqual(10, p.byte(SHOT + 1))
            for i in range(1, slots + 1):
                child = SHOT + i * 64
                self.assertEqual((9, 5 - i, 4), tuple(p.byte(child + off) for off in (10, 11, 56)))
            if slots:
                p.put(0x1F1B, 0)
                for _ in range(2):
                    p.p |= M | X
                    p.x &= 255
                    p.y &= 255
                    p.d = SHOT + 64
                    p.run(0xD0F0, limit=4000)
                self.assertEqual(9, p.byte(SHOT + 64 + 10))
                self.assertEqual((-1280, 1280), motion(p, SHOT + 64)[2:])

    def test_timed_parent_and_sixty_child_steps_are_distinct(self):
        p = self.create(3)
        for t in range(32):
            visit(p, t)
            if t == 20:
                self.assertEqual((44160, 17984, 64, -608), motion(p))
            if t == 21:
                self.assertEqual((44160, 17984, 0, -256), motion(p))
            if t == 30:
                self.assertEqual(2, p.byte(SHOT + 2))
        self.assertEqual(10, p.byte(SHOT + 1))
        p = self.create(3, ordinal=1)
        visit(p)
        visit(p, 1)
        start = motion(p)
        for t in range(2, 62):
            p.put(SHOT + 14, 0)
            visit(p, t)
            self.assertEqual(t % 2, p.byte(SHOT + 14) >> 7)
            self.assertEqual(start[1] + (t - 1) * start[3], motion(p)[1])
        self.assertEqual(10, p.byte(SHOT + 1))

    def test_formation_uses_31_movements_before_attachment_and_a_separate_debit(self):
        for m, alias in enumerate([18, 31, 32, 33, 34]):
            p = self.create(m, 18, 1)
            for t in range(41):
                if t == 38:
                    p.put(0x0A0F, 0)
                visit(p, t)
                if t == 32:
                    self.assertEqual((92, 92), (p.word(SHOT + 5), p.word(SHOT + 8)))
                if t in (33, 38):
                    self.assertEqual((117, 94), (p.word(SHOT + 5), p.word(SHOT + 8)))
                if t < 39:
                    self.assertEqual(0xD000, p.word(0x1FBE))
            self.assertEqual(0xCFC0, p.word(0x1FBE))
            self.assertEqual(alias, p.byte(SHOT + 10))
            self.assertEqual((30976, 23840, 1024, -224), motion(p))

    def test_special_charge_checks_the_pressed_edge_and_retries_vacant_slots(self):
        # $00:E52E remaps +3A each visit. $08:C475 marks the same
        # bit on exit. It is neither a held test nor a persistent latch.
        from test_x2_spawn_dispatch import SpawnDispatch
        fixture = SpawnDispatch()
        fixture.image = self.image
        d = 0x09D8

        def dispatch(p):
            p.db, p.d, p.p = 6, 0, 0x30
            p.run(0x00E52E, limit=700)
            p.d = d
            p.run(0x08C475, limit=12000)
            self.assertEqual(0xDC00, p.word(0x1FBE))

        for free, held, previous, blocked, expected in (
                (0, True, True, False, 0), (1, True, True, False, 1),
                (3, True, True, False, 3), (8, True, True, False, 8),
                (9, True, True, False, 8), (9, False, True, False, 8),
                (9, True, False, False, 0), (9, False, True, True, 0)):
            p = fixture.prepare(0x4000 * held, 0, 0x4000 * previous, 0, 0)
            p.put(0x1FBF, 0xDC)
            p.put(0x1F71, int(blocked))
            p.put(d + 5, 128, 2)
            p.put(d + 8, 131, 2)
            for offset, value in ((0x33, 6), (0x58, 6), (0x5B, 1), (0x5A, 1)):
                p.put(d + offset, value)
            for i in range(free, 9):
                p.put(SHOT + 64 * i, 1)
            dispatch(p)
            self.assertEqual(expected, p.byte(d + 0x89))
            self.assertEqual([8 - i if i < expected else 0 for i in range(free)],
                             [p.byte(SHOT + 64 * i + 11) for i in range(free)])
            if free == 0:
                p.put(SHOT, 0)
                dispatch(p)
                self.assertEqual(0x0812, p.word(SHOT + 10))
                self.assertEqual(1, p.byte(d + 0x89))

    def test_generic_request_restores_the_extra_and_only_allocates_free_slots(self):
        for slots in (0, 2, 8):
            p = self.create(0, 18)
            for i in range(slots + 1, 9):
                p.put(SHOT + i * 64, 1)
            visit(p)
            self.assertEqual(0, p.byte(SHOT))
            self.assertEqual(0xD200, p.word(0x1FBE))
            self.assertEqual(slots, p.byte(0x0A61))
            for i in range(1, slots + 1):
                self.assertEqual((18, 9 - i, 4), tuple(p.byte(SHOT + i * 64 + o) for o in (10, 11, 2)))

    def test_item_paths_refund_ordinary_and_expire_after_one_allocation(self):
        for m, item in [(5, 2), (6, 1)]:
            p = self.create(m)
            visit(p)
            self.assertEqual((0, 0xD100), (p.byte(SHOT), p.word(0x1FBE)))
            p = self.create(m, 18, 1)
            for t in range(31):
                visit(p, t)
                self.assertEqual(0, p.byte(0x1518))
            visit(p, 31)
            self.assertEqual((item, 0, 84, 76),
                             (p.byte(0x1522), p.byte(0x1523), p.word(0x151D), p.word(0x1520)))
            visit(p, 32)
            self.assertEqual((0, 0xD000), (p.byte(SHOT), p.word(0x1FBE)))


if __name__ == "__main__":
    unittest.main()
