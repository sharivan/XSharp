"""B452. Measure the camera, contacts and player requests through the last hit."""
import os
import unittest

import native_x3_maoh_floor as fight
import native_x3_maoh_room as room


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class MaohClock(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = room.asm.load_game("X3")
        cart, cls.rows, *_ = room.approach(image, room.resources_for(image))
        cls.samples = {}
        cls.seed = cart.word(0x09D6)
        cls.protection = {}
        cls.bounds = [(cart.word(0x1E66), cart.word(0x1E6E))]
        previous = 0
        cls.walk = []
        cls.recovery = {}
        for t in range(1035, 2988):
            held = fight.controls(t, cart.word(0x09DD))
            fight.visit(cart, t, held, previous)
            if t < 1360:
                cls.rows.append(room.snapshot(cart, t))
            if 2338 <= t <= 2346:
                cls.walk.append((cart.word(0x09DA), cart.word(0x09DD) * 256 + cart.byte(0x09DC),
                                 cart.byte(0x09EF), cart.byte(0x09EB), cart.byte(0x0A28)))
            if t in (1089, 1090, 2843, 2986, 2987):
                cls.recovery[t] = (cart.byte(0x0D3F) & 127, cart.byte(0x0D4F))
            if t == 1035:
                cls.bounds.append((cart.word(0x1E66), cart.word(0x1E6E)))
            if t in (1266, 1267, 1298, 1357, 1358, 1359):
                cls.protection[t] = (cart.byte(0x09FF) & 127, cart.byte(0x0A62), cart.word(0x09DA),
                                     cart.byte(0x0A08), cart.byte(0x0A43))
            if t in (1163, 1180, 1276, 1355):
                cls.samples[t] = (cart.word(0x09D6), tuple((s.owner, s.queue) for s in room.group(cart)))
            previous = held

    def test_last_landing_requests_idle_before_the_first_step(self):
        # +$02, X in Q8, image, +$13 and +$50. The final landing visit
        # requests idle, which installs its own row before accepting Left.
        self.assertEqual([
            (0x0000, 1773964, 29, 3, 255),
            (0x0200, 1773964, 0, 80, 255),
            (0x0002, 1773964, 0, 79, 255),
            (0x0202, 1773708, 81, 7, 255),
            (0x0202, 1773452, 81, 6, 255),
            (0x0202, 1773196, 81, 5, 255),
            (0x0202, 1772940, 81, 4, 255),
            (0x0004, 1772940, 81, 4, 255),
            (0x0204, 1772564, 3, 1, 255),
        ], self.walk)

    def test_lethal_hit_does_not_reload_recovery(self):
        self.assertEqual({1089: (30, 60), 1090: (30, 59), 2843: (2, 60),
                          2986: (2, 0), 2987: (0, 0)}, self.recovery)

    def test_first_attack_changes_the_left_boundary(self):
        # $02:E8C7 publishes the low byte of $1E6E after choosing an attack.
        self.assertEqual([(6656, 6656), (6784, 6784)], self.bounds)
        self.assertEqual((6910, (6784, 256)), (self.rows[1066].pilot[0], self.rows[1066].camera))

    def test_first_fist_cannot_damage_x_on_the_last_protected_visit(self):
        self.assertEqual({
            1266: (16, 0, 0x0006, 0, 0),
            1267: (15, 1, 0x0206, 1, 0),
            1298: (15, 8, 0x0000, 8, 60),
            1357: (15, 8, 0x0208, 8, 1),
            1358: (15, 8, 0x0208, 0, 0),
            1359: (14, 1, 0x0208, 1, 0),
        }, self.protection)

    def test_first_offset_occurs_after_the_request(self):
        for trigger, duration in ((810, 128), (1180, 30), (1276, 30)):
            for t in range(trigger, trigger + duration + 1):
                view = self.rows[t]
                phase = int(t - trigger < duration - 1 and (t - trigger) % 2 == 1)
                self.assertEqual((256 + 2 * phase, 128 + phase),
                                 (view.camera[1], view.bg2[1] - view.offset), t)

    def test_leaders_and_followers_precede_the_eye(self):
        self.assertEqual(0x5034, self.seed)
        for t, seed, side in ((1163, 20980, 1), (1180, 45561, 1), (1276, 27090, 0), (1355, 65292, 0)):
            parts = (0xD58, 0xD98, *(0xDD8 + 64 * (side + i) for i in (0, 2, 4)))
            expected = tuple((a, 4) for a in parts) + ((0xD18, 6),)
            self.assertEqual((seed, expected), self.samples[t], t)


if __name__ == "__main__":
    unittest.main()
