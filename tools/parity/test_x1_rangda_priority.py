"""X1 USA. Draw Rangda's live queues with a controlled X pose in the fixed player slot."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_x1_oam_order as oam
import native_x1_rangda_orders as room
from test_x1_bank81_successors import wall_fixture
from test_x1_bank82_successors import select
from test_x1_fortress_victory import P, LEFT, RIGHT, NOSE, REGULAR


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class RangdaPriority(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.graphics = oam.ObjResource(cls.image, 10, 8, 0x8F)
        cls.player = wall_fixture(cls.image)

    def display(self, p, order, raised=()):
        # This room fixture runs the enemy sweeps without X's action handler.
        # Set the view latch and pose on a display copy after submission.
        q = room._copy(p)
        q.put(P + 14, 0x81)
        for offset in (17, 22, 23, 24, 25):
            q.put(P + offset, self.player.byte(P + offset))
        select(q, 0)
        result = oam.pack(q)
        oam.cross_check(q, result)
        self.assertEqual(tuple(s for s in result.consumed if s in order), order)
        last = -1
        for slot in order:
            pieces = result.parts(slot)
            self.assertTrue(pieces)
            self.assertGreater(pieces[0].index, last)
            self.assertEqual({i.priority for i in pieces}, {3 if slot in raised else 2})
            last = pieces[-1].index

    def test_chase_return_walls_and_nose(self):
        p = room._start(self.image, self.graphics, 0x1210)
        east, west = REGULAR[4:6]
        for t in range(778):
            room._step(p, t)
            if t in (16, 266, 710, 777):
                self.assertEqual([p.byte(s + 18) for s in (RIGHT, LEFT, NOSE)], [6, 6, 6])
                self.display(p, (P, RIGHT, LEFT, NOSE))
            elif t in (103, 158, 265):
                self.assertEqual((p.byte(LEFT + 2), p.byte(LEFT + 18)), (0 if t == 265 else 4, 4))
                self.display(p, (P, LEFT, RIGHT, NOSE))
            elif t in (284, 285):
                self.assertEqual([p.byte(s + 18) for s in (east, west)], [4, 4])
                self.display(p, (P, east, west, RIGHT, LEFT, NOSE), (east,) if t == 284 else (east, west))
            elif t == 334:
                self.assertEqual(p.byte(NOSE + 18), 4)
                self.display(p, (P, NOSE, west, RIGHT, LEFT), (west,))
            elif t in (412, 709):
                # The last live return still submits to the active list.
                self.assertEqual((p.byte(NOSE + 2), p.byte(NOSE + 18)), (4 if t == 412 else 0, 4))
                self.display(p, (P, NOSE, RIGHT, LEFT))
            elif t in (712, 761, 762):
                # Restoring the outer pair lowers east one visit before west.
                raised = {712: (east, west), 761: (west,), 762: ()}
                self.assertEqual([p.byte(s + 18) for s in (east, west)], [4, 4])
                self.display(p, (P, east, west, RIGHT, LEFT, NOSE), raised[t])

    def test_wall_admission_preserves_both_slot_fractions(self):
        p = room._start(self.image, self.graphics, 0x1210)
        east, west = REGULAR[4:6]
        for t in range(268):
            room._step(p, t)
        for i, slot in enumerate((east, west)):
            self.assertEqual(p.byte(slot), 0)
            p.put(slot + 4, 16 + i)
            p.put(slot + 7, 32 + i)
        for t in (268, 269):
            room._step(p, t)
        for i, (slot, x) in enumerate(((east, 246), (west, 8))):
            self.assertEqual((p.word(slot + 5), p.word(slot + 8)), (5120 + x, 103))
            self.assertEqual((p.byte(slot + 4), p.byte(slot + 7)), (16 + i, 32 + i))

    def test_eye_shot_uses_the_list_before_x(self):
        p = room._start(self.image, self.graphics, 0x1239)
        shot = 0x1428
        for t in range(379):
            room._step(p, t)
            if t == 158:
                self.assertEqual((p.byte(shot + 10), p.byte(shot + 18)), (0x26, 0))
                self.display(p, (shot, P, RIGHT, LEFT, NOSE))
            elif t == 250:
                self.assertEqual((p.byte(LEFT + 2), p.byte(LEFT + 18)), (8, 4))
                self.display(p, (shot, P, LEFT, RIGHT, NOSE))
            elif t in (291, 378):
                # A second volley reuses the first slots while $14A8 is occupied.
                volley = (shot, 0x1468, 0x14A8 if t == 291 else 0x14E8)
                self.assertTrue(all((p.byte(s + 10), p.byte(s + 18)) == (0x26, 0) for s in volley))
                self.display(p, (*volley, P, LEFT, RIGHT, NOSE))


if __name__ == "__main__":
    unittest.main()
