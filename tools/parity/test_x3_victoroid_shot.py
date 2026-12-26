"""X3 USA. Victoroid horizontal shot from creation through silent cleanup.

The body port and optional Customer flag are supplied. Execute the original
allocation, projectile sweep, animation and collision helpers. No receiver,
other projectile, IRQ, Cx4 or hardware rendering is required for this probe.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe, C, N, V


BODY = 0x0D18
SHOT = 0x1318
MOVEMENT = (0x04FC91, 0x02D7C2, 0x04CB31, 0x04B94A, 0x04FD2F)


def create(image, customer, side, arm=0):
    """Supply the body at (1536,1024) with one selected port and the first projectile slot free."""
    p = Probe(image, db=6, d=BODY)
    for offset, value in ((0, 1), (10, 0x1E), (11, customer), (0x35, arm)):
        p.put(BODY + offset, value)
    p.put(0x7F8320, 0x26)  # Explicit resource attribute with bit five set.
    p.put(BODY + 5, 1536, 2)
    p.put(BODY + 8, 1024, 2)
    p.put(0x09DD, 1536 if side > 0 else 1200, 2)
    p.put(0x09E0, 960, 2)
    p.put(0x09F8, 0xB404, 2)
    p.put(0x09FF, 16)
    p.put(0x1E5D, 1408, 2)
    p.put(0x1E60, 896, 2)
    p.run(0x02E15C)
    p.run(0x02E13F)
    p.run(0x07D784)
    p.d = 0
    return p


def sweep(p):
    """Clear the display lists before each ordinary projectile sweep."""
    for a in range(0xE8, 0xEE):
        p.put(a, 0)
    p.d = 0
    p.run(0x00DC59, limit=2000)
    p.d = 0


def place_player(p, x, y):
    for a, v in ((0x09DD, x), (0x09FA, x), (0x09E0, y), (0x09FC, y)):
        p.put(a, v, 2)


def victoroid_contacts(image, side, customer=1):
    """One independent player overlap attempt per movement after initialization.

    The camera is re-centered horizontally before each visit. The player is
    placed 0, 16, 17 or 18 pixels ahead of the projectile's old X and at
    the same integer Y. Initialization is visit zero and does not move.
    Damage results are in HP. A True submission means a call to $02:D636.
    """
    p = create(image, customer, side)
    sweep(p)
    lifetime = p.byte(SHOT + 0x36)
    result = []
    for movement in range(1, lifetime + 1):
        x = p.word(SHOT + 5)
        y = p.word(SHOT + 8)
        p.put(0x1E5D, x - 128, 2)
        if movement in (1, 2, lifetime // 2, lifetime - 1, lifetime):
            for dx in (0, 16, 17, 18):
                q = deepcopy(p)
                place_player(q, x + dx * side, y)
                sweep(q)
                result.append(dict(
                    movement=movement, dx=dx, before=x, after=q.word(SHOT + 5), y=y,
                    prior=p.byte(SHOT + 14), current=q.byte(SHOT + 14),
                    box_test=0x04CC5C in q.trace, contact=0x04CD6A in q.trace,
                    damage=16 - (q.byte(0x09FF) & 127), pending=q.byte(0x0A7B),
                    submit=0x02D636 in q.trace, state=q.word(SHOT + 1)))
        sweep(p)
    return result


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class VictoroidShotTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_origin_resource_direction_and_owner_copy_precede_movement(self):
        for side in (-1, 1):
            for customer in (0, 1):
                for arm, (dx, dy) in enumerate(((49 * side, -18), (40 * side, -2),
                                                 (-5 if side < 0 else 4, -17))):
                    p = create(self.image, customer, side, arm)
                    self.assertIn(0x02D8DE, p.trace)
                    self.assertEqual(p.word(SHOT), 1)
                    self.assertEqual((p.word(SHOT + 10), p.byte(SHOT + 0x37)), (0x020E, customer))
                    self.assertEqual((p.word(SHOT + 5), p.word(SHOT + 8)), (1536 + dx, 1024 + dy))
                    self.assertEqual((p.byte(SHOT + 0x16), p.byte(SHOT + 0x28)), (0x28, 3))
                    sweep(p)
                    self.assertIn(0x04FB81, p.trace)
                    self.assertNotIn(0x04FC91, p.trace)
                    self.assertEqual((p.word(SHOT + 5), p.word(SHOT + 8)), (1536 + dx, 1024 + dy))
                    self.assertEqual((p.word(SHOT + 1), p.byte(SHOT + 14), p.byte(SHOT + 16)),
                                     (0x0202, 0, 0x66 if side > 0 else 0x26))
                    self.assertEqual((p.word(SHOT + 0x1A), p.word(SHOT + 0x1C), p.word(SHOT + 0x20)),
                                     ((side * (3 + customer) * 256) & 65535, 0, 0xD29F))
                    self.assertEqual([p.byte(SHOT + i) for i in (0x26, 0x27, 0x28, 0x36)],
                                     [4, 4, 1, 80 if customer else 96])

    def test_movement_contact_animation_then_blink_before_delayed_removal(self):
        for side in (-1, 1):
            for customer, life, period in ((0, 96, 3), (1, 80, 4)):
                p = create(self.image, customer, side)
                start = p.word(SHOT + 5)
                sweep(p)
                launches = []
                for age in range(1, life + 1):
                    # Keep all selected display probes within the camera window.
                    p.put(0x1E5D, p.word(SHOT + 5) - 128, 2)
                    sweep(p)
                    self.assertEqual(tuple(pc for pc in p.trace if pc in MOVEMENT), MOVEMENT)
                    self.assertNotIn(0x04C0F7, p.trace)
                    self.assertNotIn(0x04CB74, p.trace)
                    self.assertNotIn(0x02D58A, p.trace)
                    self.assertEqual(p.word(SHOT + 0x22), start + (age - 1) * side * period)
                    self.assertEqual((p.word(SHOT + 5), p.word(SHOT + 8)),
                                     (start + age * side * period, 1006))
                    self.assertEqual(p.byte(SHOT + 0x17) & 127, 27 + (age // 2 & 1))
                    remaining = life - age
                    self.assertEqual(p.byte(SHOT + 0x36), remaining)
                    self.assertEqual(p.word(SHOT + 1), 0x0202 if remaining else 0x0404)
                    if 0x02D636 in p.trace:
                        launches.append(remaining)
                    expected = remaining >= 48 or (32 <= remaining < 48 and not remaining % 2)
                    expected |= remaining in (8, 16, 24)
                    self.assertNotIn(0x04FD54, p.trace)
                    self.assertEqual((0x02D636 in p.trace, p.byte(SHOT + 14)),
                                     (expected, 0x81 if expected else 1))
                self.assertEqual(len(launches), 43 if customer else 59)
                self.assertEqual(launches[-4:], [32, 24, 16, 8])
                last = p.word(SHOT + 5)
                sweep(p)
                self.assertIn(0x02D933, p.trace)
                self.assertNotIn(0x04D6E0, p.trace)
                self.assertNotIn(0x04FC91, p.trace)
                self.assertEqual((p.word(SHOT), p.word(SHOT + 2), p.word(SHOT + 14), p.word(SHOT + 5)),
                                 (0, 0, 0, last))

    def test_first_movement_skips_contact_but_hidden_and_final_updates_can_hit(self):
        for side in (-1, 1):
            for customer in (0, 1):
                for r in victoroid_contacts(self.image, side, customer):
                    self.assertEqual(r["after"] - r["before"], side * (3 + customer))
                    first = r["movement"] == 1
                    self.assertEqual((r["box_test"], r["prior"] == 0), (not first, first))
                    contact = not first and r["dx"] <= 16 + customer
                    self.assertEqual((r["contact"], r["damage"], r["pending"]),
                                     (contact, 4 if contact else 0, 0x8E if contact else 0))
                    if first:
                        self.assertEqual(r["current"], 0x81)
                    if r["movement"] == (80 if customer else 96):
                        self.assertEqual((r["state"], r["submit"], r["prior"]), (0x0404, False, 1))

    def test_collision_uses_previous_submission_even_when_the_new_window_changes(self):
        p = create(self.image, 1, 1)
        sweep(p)
        x, y = p.word(SHOT + 5), p.word(SHOT + 8)
        for dx, dy in ((-33, 0), (-32, 0), (287, 0), (288, 0),
                       (0, -33), (0, -32), (0, 255), (0, 256)):
            q = deepcopy(p)
            q.put(0x1E5D, x + 4 - dx, 2)
            q.put(0x1E60, y - dy, 2)
            sweep(q)
            prior = -32 <= dx < 288 and -32 <= dy < 256
            self.assertEqual(q.byte(SHOT + 14), 0x81 if prior else 0)
            place_player(q, x + 4 + 17, y)
            sweep(q)
            current = -32 <= dx + 4 < 288 and -32 <= dy < 256
            self.assertEqual(q.byte(SHOT + 14), 0x81 if current else 0)
            self.assertEqual((0x04CC5C in q.trace, q.byte(0x09FF)),
                             (prior, 0x8C if prior else 16))
            self.assertEqual((q.word(SHOT + 1), q.db, q.m, q.ix), (0x0202, 6, 8, 8))

    def test_draw_gate_compares_a_slot_byte_and_an_earlier_draw_can_enable_contact(self):
        p = create(self.image, 1, 1)
        sweep(p)
        # These controls alter the cached attribute to exercise both branches
        # of CMP $10. They do not assert normal spawn attributes below $20.
        for attribute in (0, 0x10, 0x26, 0x66):
            for remaining in (4, 8, 12, 20, 24, 28):
                q = deepcopy(p)
                q.put(SHOT + 16, attribute)
                q.put(SHOT + 0x36, remaining + 1)
                sweep(q)
                self.assertEqual(0x04FD54 in q.trace, remaining >= attribute)
                self.assertEqual(0x02D636 in q.trace, remaining >= attribute or not remaining % 8)
        place_player(p, p.word(SHOT + 5) + 17, p.word(SHOT + 8))
        q = deepcopy(p)
        q.d = SHOT
        q.run(0x02D636)
        self.assertEqual(q.byte(SHOT + 14), 0x81)
        sweep(p)
        sweep(q)
        self.assertEqual((p.byte(0x09FF), q.byte(0x09FF)), (16, 0x8C))

    def test_steering_return_restores_jump_and_fall_widths(self):
        # The CP0 shot route also reaches the unlisted RTS after PLP here.
        for m in (8, 16):
            for buttons, vx in ((0, 0x1234), (1, 0x0375), (2, 0xFC8B), (3, 0xFC8B)):
                p = Probe(self.image, db=6, d=0x09D8, m=m, p=N | V | C)
                p.put(p.d + 0x37, buttons)
                p.put(p.d + 0x5C, 0x0375, 2)
                p.put(p.d + 0x1A, 0x1234, 2)
                flags = p.p
                p.run(0x04AFA6)
                self.assertEqual((p.pc, p.s, p.p, p.m, p.ix), (0x04AFBD, 0x1FF, flags, m, 8))
                self.assertEqual(p.word(p.d + 0x1A), vx)


if __name__ == "__main__":
    unittest.main()
