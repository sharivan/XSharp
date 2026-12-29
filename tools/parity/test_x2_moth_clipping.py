"""B96. Vertical command clipping after admission in the two shared-origin slots."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from native_x2_moth_parts import Allocation, CENTER, LOW
import test_x2_moth_packet as packet


# First screen Y with the specified commit counts in the fixed aligned fixture.
HEIGHTS = ((186, 12, 11), (191, 12, 9), (199, 12, 7), (206, 12, 4), (210, 12, 2),
           (213, 12, 1), (215, 10, 1), (222, 10, 0), (231, 7, 0), (239, 6, 0))


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Supply X2 USA")
class Clipping(unittest.TestCase):
    def test_fixed_pose_and_separate_counts_at_every_height(self):
        packet.Packet.setUpClass()
        case = packet.Packet()
        changes = []
        for screen_y in range(186, 241):
            with self.subTest(y=screen_y):
                # Queue once. Change only the camera snapshot seen by the CPU command builder.
                p, command, slots = case.prepare(camera=444-screen_y, horizontal=3022-96)
                self.assertEqual([(p.word(d+5), p.word(d+8), p.byte(d+17) & 0xC1, p.byte(d+23))
                                  for d in (CENTER, LOW)], [(3022, 444, 0, 0), (3022, 444, 1, 143)])
                check = Allocation(p.image, None)
                detail = check.measure(p, command, slots)
                self.assertEqual((check.hits[0x73], check.hits[0x83]), (44, 44))
                actors = [(attempt, done) for slot, attempt, done in detail if slot in (CENTER, LOW)]
                self.assertEqual([pair[0] for pair in actors], [12, 11])
                pair = tuple(done for attempt, done in actors)
                if not changes or changes[-1][1:] != pair:
                    changes.append((screen_y, *pair))
        self.assertEqual(tuple(changes), HEIGHTS)


if __name__ == "__main__":
    unittest.main()
