"""B99. Compare ordinary HP controller awards, release and saved state across the three titles."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


# Item state dispatch, item, DBR, player, capacity, first dispatch lock.
TITLES = {
    "X1": (0x82E4CE, 0x1628, 0x86, 0x0BA8, 0x1F9A, 0x1F13),
    "X2": (0x01D58D, 0x1518, 0x06, 0x09D8, 0x1FD1, 0x1F25),
    "X3": (0x01D820, 0x1518, 0x06, 0x09D8, 0x1FD2, 0x1F25),
}


@unittest.skipUnless(all(os.getenv("XSHARP_TEST_ROM_" + g) for g in TITLES), "Requires all three pinned images")
class HealthCadence(unittest.TestCase):
    def test_item_visits_from_admission_to_release(self):
        for game, (start, item, db, player, cap, first) in TITLES.items():
            image = load_game(game)
            x1 = game == "X1"
            for action in (0, 4, 6, 8, 0x14):
                substate = 1 if action == 0x14 else 2
                for hp, size, n in ((15, 0x81, 1), (8, 1, 2), (8, 0, 8)):
                    p = Probe(image, db=db, d=item)
                    for a, v in ((item, 1), (item+1, 2), (item+2, 6), (item+10, 2), (item+11, size),
                                 (player+2, action), (player+3, substate), (player+0x27, hp), (cap, 16)):
                        p.put(a, v)
                    for t in range(4*n+2):
                        with self.subTest(game=game, action=action, hp=hp, size=size, visit=t):
                            release = t == 4*n+1
                            # X1 stops after writing the player fields. Begin each new item
                            # dispatch with its own stack, leaving the later services untested.
                            p.s = 0x1FF
                            p.run(start, stop=(0x849F97, 0x849FB6) if x1 else ())
                            self.assertEqual(p.byte(player+0x27) & 127, hp+t//4)
                            self.assertEqual([p.byte(first+i) for i in range(7)], [int(not release)]*7)
                            self.assertEqual(p.byte(item+1), 4 if release else 2)
                            self.assertEqual(p.byte(item+3), 4 if t >= 4*n else 2)
                            self.assertEqual(p.byte(item+0x27), (8 if size == 0 else 2)-t//4)
                            self.assertEqual(p.byte(player+0x6A), action)
                            if x1:
                                self.assertEqual(p.byte(player+2), action if release else 0x18)
                                self.assertEqual(p.byte(player+3), substate)
                                if t == 0 or release:
                                    self.assertEqual(p.pc, 0x849FB6 if release else 0x849F97)
                                continue
                            self.assertEqual(p.byte(player+0xA6), substate)
                            self.assertEqual(p.byte(player+0x6E), int(not release))
                            self.assertEqual(p.byte(player+0xA3), (128 | action) if release else 0 if t else 0x98)
                            override = game == "X2" or action == 0x14
                            self.assertEqual(p.byte(player+0xA5), 128 if release and override else 0)
                            if t == 0:
                                # Model the next player pass accepting the hold. The X2
                                # stance test executes the entire player and actor passes.
                                p.put(player+2, 0x18, 2)
                                p.put(player+0xA3, 0)


if __name__ == "__main__":
    unittest.main()
