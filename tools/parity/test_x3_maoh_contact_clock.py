"""B452. Compare the two scroll registers before and after Maoh's landing pulses."""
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
        previous = 0
        for t in range(1035, 1356):
            held = fight.controls(t, cart.word(0x09DD))
            fight.visit(cart, t, held, previous)
            cls.rows.append(room.snapshot(cart, t))
            if t in (1163, 1180, 1276, 1355):
                cls.samples[t] = (cart.word(0x09D6), tuple((s.owner, s.queue) for s in room.group(cart)))
            previous = held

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
