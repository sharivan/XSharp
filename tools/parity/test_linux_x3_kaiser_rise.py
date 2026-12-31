"""B432/B433. Verify the $02/05 transfers and motion on both live X3 captures."""
import csv
import os
from pathlib import Path
import unittest

import annotated_routines as asm
import linux_x3_kaiser_rise as rise

CAPTURE = os.getenv("XSHARP_TEST_KAISER_RISE")


@unittest.skipUnless(CAPTURE and os.getenv("XSHARP_TEST_ROM_X3"), "Requires both private X3 USA rise captures")
class KaiserRise(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.root = Path(CAPTURE)
        cls.folder, cls.raw, cls.wram, cls.pixels, _ = rise.read_pair(cls.root)
        cls.rom = asm.load_game("X3")

    @classmethod
    def state(cls, n):
        off = (n - rise.FIRST) * 8192
        return memoryview(cls.wram)[off:off+8192]

    def test_three_bg2_frames_keep_their_palette_and_follow_the_existing_transfer(self):
        # $07:84EB queues 416 bytes at word $21E0. DMA publishes the
        # preceding visit. Check the full 13-tile range and the new map.
        source = [asm.read(self.rom, 0x3EB000 + 512*i, 416) for i in range(3)]
        sequence = []
        positions = [*range(7950, 8301), *range(8320, 8897, 32)]
        for n in positions:
            before = self.state(n-1)
            self.assertEqual(before[0xD22:0xD24], bytes([2, 5]))
            expected = before[0xD2F]
            with self.subTest(display=n):
                normal, paused = [(self.root / mode / f"vram-{n}.bin").read_bytes()
                                  for mode in rise.live.MODES]
                self.assertEqual(len(normal), 65536)
                self.assertEqual(normal, paused)
                self.assertEqual(normal[0x43C0:0x4560], source[expected])
                if n <= 8300:
                    sequence.append(expected)
                if 8448 <= n <= 8640:
                    self.assertEqual(normal[0xB000:0xC000], page)
                    self.assertEqual(rise.live.state(self.raw, n)[2][224:256], colors)
            if n == 8416:
                page = normal[0xB000:0xC000]
                colors = bytes(rise.live.state(self.raw, n)[2][224:256])
        self.assertEqual(sequence, [(i // 6) % 3 for i in range(351)])

    def test_camera_follows_the_limits_during_recoil_even_without_a_climb(self):
        with (self.folder / "input.csv").open() as frames:
            inputs = {int(n): int(buttons) for n, buttons in csv.reader(frames)}
        self.assertEqual([inputs[n] for n in range(7840, rise.END+1)], [0] * (rise.END - 7839))

        def word(n, a):
            return int.from_bytes(self.state(n)[a:a+2], "little")

        self.assertEqual([(n, self.state(n)[0x9FF]) for n in range(8400, 8700)
                          if self.state(n-1)[0x9FF] != self.state(n)[0x9FF]],
                         [(8459, 2), (8561, 1), (8664, 0)])
        self.assertEqual([word(n, 0x1E60) for n in range(8466, 8469)], [2560, 2560, 2559])
        self.assertEqual([word(n, 0x1E6A) for n in range(8466, 8469)], [2560, 2559, 2558])
        for n in range(8467, 8897):
            top = word(n, 0x1E6A)
            self.assertEqual(top, word(n, 0x1E6C))
            self.assertEqual(top + 1, word(n, 0x1E60))
            self.assertIn(word(n-1, 0x1E6A)-top, (0, 1))
        self.assertEqual((word(8664, 0x1E60), word(8896, 0x1E60)), (2384, 2233))


if __name__ == "__main__":
    unittest.main()
