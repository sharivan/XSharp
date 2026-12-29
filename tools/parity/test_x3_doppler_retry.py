"""X3 USA. The remaining-life branch and the Doppler III room selector."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class DopplerRetryTests(unittest.TestCase):
    def test_normalization_is_for_a_nonzero_point_in_stage_twelve_with_lives_left(self):
        image = load_game("X3")
        for stage in (11, 12, 13):
            for point in range(9):
                for lives in (0, 1, 2):
                    with self.subTest(stage=stage, point=point, lives=lives):
                        p = Probe(image, db=6)
                        for addr, value in ((0x1FAE, stage), (0x1FB4, lives), (0x1FB5, point), (0x1FDA, 0xA5)):
                            p.put(addr, value)
                        # The brightness worker at $8641 yields before the
                        # selector. Supply its return without a scheduler.
                        calls = []
                        p.run(0x009D1C, stop=(0x009D40, 0x009D56), hooks={
                            0x008641: lambda q: calls.append(q.byte(0x1FB4))})
                        retry = bool(lives)
                        normalize = retry and stage == 12 and point != 0
                        self.assertEqual(0x009D40 if retry else 0x009D56, p.pc)
                        self.assertEqual([lives-1] if retry else [], calls)
                        self.assertEqual(max(0, lives-1), p.byte(0x1FB4))
                        self.assertEqual(1 if normalize else point, p.byte(0x1FB5))
                        self.assertEqual(0xA5, p.byte(0x1FDA))
                        self.assertEqual(normalize, 0x009D3D in p.trace)
