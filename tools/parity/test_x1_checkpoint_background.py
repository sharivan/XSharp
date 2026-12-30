"""X1 half-speed backgrounds whose checkpoint seed differs from the scroll target."""
import os
import unittest

import annotated_routines as asm
import native_checkpoints as checkpoints
from test_x1_bank81_effects import foreground
from test_x1_bank82_successors import select


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the X1 USA image")
class DisplacedBackground(unittest.TestCase):
    def test_checkpoint_seed_then_scroll_and_final_fortress_door(self):
        image = asm.load_game("X1")
        rows, _ = checkpoints.resolve(image, checkpoints.LAYOUTS["X1"])
        points = {(r["stage"], r["index"]): r for r in rows if r["installedControl"] == 2
                  and r["program"] == 0 and r["background"] !=
                  [x // 2 + offset for x, offset in zip(r["camera"], r["parameters"])]}
        self.assertEqual(set(points), {(3, 2), (9, 4), (10, 3)})
        for key, row in points.items():
            p = foreground(image, key[0])
            p.put(0x1E89, row["installedControl"])
            for address, pair, stride in ((0x1E4D, row["camera"], 3), (0x1E8D, row["background"], 3),
                                          (0x1E92, row["parameters"], 2)):
                for i, value in enumerate(pair):
                    p.put(address + i * stride, value & 65535, 2)
            samples = []
            for t in range(82):
                if key == (9, 4) and t >= 18:
                    p.put(0x1E4D, 5376 + 4 * (t - 17), 2)
                select(p, 0)
                p.run(0x80DEF1, stop=(0x80DF1D,))
                self.assertEqual((p.word(0x1E8D), p.word(0x1E90)), (p.word(0xB8), p.word(0xBA)))
                samples.append((p.word(0xB8), p.word(0xBA)))
            if key == (9, 4):
                self.assertEqual(samples[:17], [(2944 - 16 * t, 1024 + 16 * t) for t in range(17)])
                self.assertEqual(samples[17:], [(2688 + 2 * t, 1280) for t in range(65)])
            else:
                self.assertEqual(samples[16:], [((2432, 1152) if key == (3, 2) else (2432, 768))] * 66)


if __name__ == "__main__":
    unittest.main()
