"""Original X3 player cells during a neutral first dash and the first squeeze."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x3_crawfish_capture import combat
from test_x3_player_actions import D, available


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the supplied X3 USA image")
class CrawfishGrabPose(unittest.TestCase):
    def test_contact_overwrites_the_hold_only_when_it_can_damage_x(self):
        image = asm.load_game("X3")
        for immune in (False, True):
            with self.subTest(immune=immune):
                p = combat(image, 6290)
                if immune:
                    p.put(0x0a43, 80)
                    p.put(D + 48, 1)
                visits = []
                for n in range(44):
                    available(p)
                    p.put(0x09cb, n)
                    p.put(D + 55, 0)
                    p.put(D + 59, 0)
                    p.run(0x00d957, limit=21000)
                    visits.append((p.byte(D + 2), p.byte(D + 23) & 127, p.byte(D + 19),
                                   p.byte(0x0a7b), p.byte(D + 39) & 127))
                hp = 16 if immune else 15
                self.assertEqual((0, 0, 69, 0x96 if immune else 0x8e, hp), visits[11])
                if immune:
                    self.assertEqual([(0x16, 0x33 if t < 8 else 0x34, 8 - t % 8, 0, hp)
                                      for t in range(30)], visits[12:42])
                    self.assertEqual((0x16, 0x34, 2, 0x8e, hp-1), visits[42])
                else:
                    self.assertEqual([0x33] * 4 + [0x34, 0x34, 0x35, 0x35] * 3 +
                                     [0x34] * 13 + [0x33], [v[1] for v in visits[12:42]])
                    self.assertEqual((8, 0x19, 4, 0x8e, hp-1), visits[42])
                self.assertEqual((0x0e, 0x33, 4, 0, hp-1), visits[43])


if __name__ == "__main__":
    unittest.main()
