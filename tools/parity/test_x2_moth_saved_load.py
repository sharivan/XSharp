"""P01. Check the suspended X2 loads against their first actual Moth CPU visits."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_moth_slope as slope


@unittest.skipUnless(os.getenv("XSHARP_TEST_MOVIES") and os.getenv("XSHARP_TEST_ROM_X2"),
                     "Set XSHARP_TEST_MOVIES and XSHARP_TEST_ROM_X2 to the X2 inputs.")
class SavedPlayer(unittest.TestCase):
    def test_first_dispatch_from_each_suspended_read(self):
        image = slope.moth.asm.load_game("X2")
        root = Path(os.environ["XSHARP_TEST_MOVIES"])
        cases = (
            (slope.SLOPE, 3502136336, 26, (120, 15966, 16562, 28520), 0, 0x84D5, (1, 0, 10, 0, 64)),
            (slope.REACH, 2513304612, 20, (114, 15960, 16556, 34434), 0x4000, 0x7177, (80, 6, 1, 16, 0)),
            (slope.CAPSULE, 2892112572, 4, (120, 15952, 16548, 28636), 0, 0xB884, (4, 0, 0, 16, 64)),
        )
        for name, origin, remaining, times, held, seed, arm in cases:
            with self.subTest(name=name):
                movie = slope.references()[name]
                path = root / movie["movie"]
                state = slope.rx.read_verified_state(path, movie["movie_sha256"])
                cpu, phase, pc, offset = slope.restore(image, state, name)
                self.assertEqual(phase.origin, origin)
                self.assertEqual(pc, 0x8103 if remaining > 4 else 0x8100)
                self.assertEqual(offset, remaining + 94 + (22 if pc == 0x8100 else 0))
                pads = slope.pads(path, movie["inputs"])
                first = next(slope.game.advance(cpu, phase, pc, offset, pads[:1]))
                sites = (0x7E2000, 0xCE75, 0xCEA4, 0xCEA8)
                self.assertEqual(tuple((a, t-origin) for a, t, *_ in first.schedule if a in sites),
                                 tuple(zip(sites, times)))
                self.assertEqual(slope.word(first.low, 0xA0E), held)
                self.assertEqual(slope.word(first.low, 0x9D6), seed)
                self.assertEqual(tuple(first.low[0x9D8+i] for i in (0x57, 0x58, 0xA5, 0x33, 0x69)), arm)


if __name__ == "__main__":
    unittest.main()
