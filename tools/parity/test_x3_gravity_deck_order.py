"""Catfish $37. Exercise the OBJ queue on all three native entry paths."""
from collections import Counter
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_scenes import CLIMB, load_scene, word
from test_x3_gravity_deck import SLOT, deck, visit

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class GravityDeckOrder(unittest.TestCase):
    def setUp(self):
        self.p = deck(asm.load_game("X3"))
        visit(self.p, 960, 768, 0)

    def test_earlier_projectile_then_enemies_then_piece(self):
        # Isolate the $02:D636 append operation. The neighboring pages
        # use the same selector and position, in the original pool order.
        p = self.p

        def submit(page):
            p.d = page
            p.put(page + 5, 1080, 2)
            p.put(page + 8, 896, 2)
            p.put(page + 18, 6)
            p.run(0x02D636)

        submit(0x1318)
        p.d = SLOT
        p.run(0x01CC5A, limit=6000)
        submit(0x0D58)
        submit(0x1818)
        self.assertEqual(p.byte(0xEC), 4)
        self.assertEqual([p.word(0x800 + 2*i) for i in range(4)], [0x1318, SLOT, 0x0D58, 0x1818])

    def test_charge_release_and_landing_keep_the_same_queue_and_plane(self):
        p = self.p
        # Same floor and reaction 5 as test_x3_catfish_platform. Keep
        # the camera on the deck so every request reaches the queue.
        p.put(0x09C2, 0x7E2000, 3)
        p.put(0x7E2001, 0x3B)
        for i in range(16):
            p.put(0x7E2800 + (9*16 + i)*2, 1, 2)
        p.d = 0x10D8
        p.put(p.d, 1)
        p.put(p.d + 10, 0x15)
        p.put(2, 1)
        p.run(0x01A5AB, limit=6000)
        p.d = SLOT
        callers = Counter()
        for i in range(538):
            if i == 263:
                p.put(0x10D8, 0)
            for j in range(0xE8, 0xEE):
                p.put(j, 0)
            p.put(SLOT + 0x24, p.word(SLOT + 8), 2)
            p.put(0x1E60, p.word(SLOT + 8) - 128, 2)
            state = p.byte(SLOT + 1)
            caller = {2: 0x01CC5A, 6: 0x01CBE7, 8: 0x01CC24}[state]
            callers[caller] += 1
            p.run(caller, stop=(0x01CBEF,), limit=6000)
            self.assertEqual(p.trace[:2], [caller, 0x02D636])
            if state == 6:
                # Isolate the stack-consuming end of the reaction.
                # The real submission and animation have already run.
                p.run(0x02DD4F, stop=(0x02DD58,))
                p.run(0x01CBF3, limit=6000)
            self.assertEqual((p.byte(SLOT + 17) >> 4 & 3, p.byte(SLOT + 18)), (2, 6))
            self.assertEqual((p.byte(0xEC), p.word(0x800)), (1, SLOT))
            if i in (263, 323):
                self.assertEqual(p.word(SLOT + 8), 704)
        self.assertEqual(p.word(SLOT + 8), 895)
        self.assertEqual(callers, {0x01CBE7: 264, 0x01CC24: 60, 0x01CC5A: 214})

    @unittest.skipUnless(ROOT, "Requires the Catfish climb capture")
    def test_visible_climb_observations(self):
        climb = load_scene(ROOT, CLIMB)
        visible = []
        for i in range(len(climb)):
            row = climb.sample(i)
            if row[SLOT] and row[SLOT + 10] == 0x37 and row[SLOT + 14]:
                visible.append(i)
                self.assertEqual((row[SLOT + 17] >> 4 & 3, row[SLOT + 18], word(row, 0x800)), (2, 6, SLOT))
        self.assertEqual(visible, list(range(652, 839)))


if __name__ == "__main__":
    unittest.main()
