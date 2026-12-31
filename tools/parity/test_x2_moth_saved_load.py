"""P01. Check the suspended X2 loads against their first actual Moth CPU visits."""
from hashlib import sha256
import os
from pathlib import Path
from struct import pack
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

    def test_the_same_state_runs_through_the_first_rising_ladder_probes(self):
        image = slope.moth.asm.load_game("X2")
        movie = slope.references()[slope.SLOPE]
        path = Path(os.environ["XSHARP_TEST_MOVIES"]) / movie["movie"]
        saved = slope.rx.read_verified_state(path, movie["movie_sha256"])
        start = slope.restore(image, saved)
        inputs = slope.pads(path, movie["inputs"])[:38]
        # Same 76-byte projection as X2MothSlopeStartTests.Snapshot.
        player = (
            0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x0F, 0x11, 0x13, 0x14, 0x15,
            0x17, 0x1A, 0x1B, 0x1C, 0x1D, 0x1E, 0x20, 0x21, 0x2B, 0x2C, 0x2D, 0x2E, 0x33,
            0x35, 0x36, 0x37, 0x3A, 0x3B, 0x4E, 0x4F, 0x50, 0x51, 0x52, 0x53, 0x54, 0x55,
            0x57, 0x58, 0x5A, 0x5B, 0x5C, 0x5D, 0x5F, 0x60, 0x64, 0x69, 0x75, 0x79, 0x7A,
            0x7D, 0x7E, 0x7F, 0x80, 0x82, 0x86, 0x87, 0x8E, 0x8F, 0xA4, 0xA5,
        )
        world = (0xA4, 0x9CC, 0x9D6, 0x9D7, 0x1E5D, 0x1E5E, 0x1E60, 0x1E61,
                 0x1E9D, 0x1E9E, 0x1EA0, 0x1EA1, 0x1F38)
        sites = (0x7E2000, 0xCE75, 0xCEA8, 0xCF49, 0xD25A, 0xD2AA, 0x812B)
        controls, clocks = sha256(), sha256()
        for t, row in enumerate(slope.game.advance(*start, inputs), 1):
            self.assertEqual(t, row.phase.display)
            stamps = [(a, when) for a, when, *_ in row.schedule if a in sites]
            self.assertEqual(tuple(a for a, _ in stamps), sites)
            clocks.update(pack("<7Q", *(when for _, when in stamps)))
            controls.update(bytes(row.low[0x9D8+i] for i in player))
            controls.update(bytes(row.low[i] for i in world))
        self.assertEqual(t, 38)
        self.assertEqual(controls.hexdigest(), "82b6d7023afe702e226c12ab03c5071ddee44762e3ebd4c935ef9e27c2ad1c2b")
        self.assertEqual(clocks.hexdigest(), "15384832713db375c0df36ce78f5a13c82a52e5b7fcaba3bab9fa10e1280809d")


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 image.")
class RisingLadder(unittest.TestCase):
    def test_9882_probes_the_unmoved_coordinates_even_next_to_the_ladder(self):
        from test_x2_bank08_landing import D, falling, foreground
        from native_x2_neons_life import dash

        base = foreground(slope.moth.asm.load_game("X2"), 2)
        for dx in range(-9, 25):
            cpu = falling(base, (192+dx)*256+11, 355*256+2, held=0x89)
            for offset, value in ((1, 2), (2, 6), (0x27, 28), (0x10, 255), (0x11, 0x62),
                                  (0x6F, 0x49), (0xA4, cpu.byte(D+0x17) & 127)):
                cpu.put(D+offset, value)
            cpu.put(D+28, 979, 2)
            cpu.put(D+0x31, 0x9609, 2)
            cpu.d = 0
            cpu.trace = dash.Trace(cpu)
            cpu.run(0xCEA4, stop=(0xCEA8,), limit=4000)
            mounted = -8 <= dx <= 23
            offset, clocks = ((0, 14596) if 0 <= dx <= 15 else (8, 17244) if -8 <= dx < 0 else
                              (248, 19902) if mounted else (248, 21800))
            self.assertEqual(cpu.trace.elapsed, clocks)
            self.assertEqual(cpu.byte(D+0x86), offset)
            self.assertEqual(cpu.byte(D+0x4E), 42 if mounted else 0)
            self.assertEqual(cpu.byte(D+2), 0x24 if mounted else 6)
            self.assertEqual(cpu.byte(D+3), 0 if mounted else 2)
            self.assertEqual(cpu.byte(D+0x13), 4 if mounted else 3)
            self.assertEqual(cpu.word(D+26), 885)
            self.assertEqual(cpu.word(D+28), 979 if mounted else 915)
            self.assertEqual(cpu.word(D+5)*256 + cpu.byte(D+4), (5536+dx)*256+11 + (0 if mounted else 885))
            self.assertEqual(cpu.word(D+8)*256 + cpu.byte(D+7), 355*256+2 - (0 if mounted else 915))
            self.assertIn(0x089882, cpu.trace)
            self.assertEqual(0x08C61A in cpu.trace, not mounted)
            self.assertEqual(0x08C2D3 in cpu.trace, not mounted)


if __name__ == "__main__":
    unittest.main()
