"""Check the type 3 Sea Canthller exit signal for type 1 $36 in X2 USA."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2HunterSea(unittest.TestCase):
    def test_only_the_parked_command_bypasses_the_second_exit_write(self):
        image = load_game("X2")
        actor = 0x0D18
        for cursor, expected in ((0, 0), (5, 2), (0x45, 4), (0x48, 6), (0x52, 8), (0xD6, 0), (0xDB, 10)):
            for previous in (0, 0x5A):
                with self.subTest(cursor=cursor, previous=previous):
                    command = read(image, 0x06CB7D + cursor, 1)[0]
                    self.assertEqual(expected, command)
                    p = Probe(image, db=6, d=actor)
                    p.put(actor + 1, 2)
                    p.put(actor + 2, command)
                    p.put(0x1F5B, previous)
                    p.run(0x07D833)
                    self.assertEqual((1, 4, 0), (p.byte(0x1F5A), p.byte(actor + 1), p.byte(actor + 2)))
                    self.assertEqual(previous if command == 10 else 1, p.byte(0x1F5B))
                    self.assertEqual(int(command != 10), p.trace.count(0x07D840))


if __name__ == "__main__":
    unittest.main()
