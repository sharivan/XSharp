"""Two independent controls for the origin of the third fragment at observation 3166."""
from dataclasses import replace
import os
from pathlib import Path
import unittest
from unittest.mock import Mock

import native_x3_frost_reuse as study


class Stored(unittest.TestCase):
    def test_report_and_owners(self):
        study.fp.asm.verify({study.DEST.name+".md": study.render()}, study.DEST.parent)
        self.assertEqual([(r[1], r[10], r[5] & 255) for r in study.REUSE[:4]],
                         [(0x1938, 0, 0x20), (0x1958, 0x90, 0xB0),
                          (0x1978, 0x60, 0x20), (0x1998, 0, 0xB0)])
        for t, (_, group) in study.DROPS.items():
            self.assertEqual(tuple(row[1] for row in study.REUSE if row[0] == t), group)
        self.assertEqual([r[11] for r in study.REUSE if r[0] == 3191], [0, 3258, 3246, 3252])

    def test_word_coverage_and_offset(self):
        s = study.Store(0x02D7AB, 0x1978, 6, 16, 8, 86, 0x197F, 0x2520, 16, 0x1C00)
        self.assertEqual([i for i in range(0x1978, 0x1998) if s.covers(i)], [0x197F, 0x1980])
        self.assertFalse(replace(s, addr=0x1980).covers(0x197F))
        self.assertFalse(replace(s, bits=8).covers(0x1980))
        self.assertEqual(study.fp.asm.offset(s.pc), 0x157AB)
        self.assertEqual(study.fp.asm.offset(0x01BDB8), 0x00BDB8)

    def test_one_byte_trial_rejects_an_extra_change_or_a_missing_carry(self):
        scene = Mock()
        base = bytearray(8192)
        base[0x197F:0x1982] = bytes([0xB0, 0x86, 0x04])
        scene.sample.return_value = bytes(base)
        trial = study.Trial(scene, 0x1978, 0xA0)
        self.assertEqual(trial.sample(3165)[0x197F], 0xA0)
        self.assertEqual(trial.sample(3166)[0x197F], 0xB0)
        base[0x197F] = 0x30
        cpu = Mock()
        cpu.low.side_effect = lambda: bytes(base)
        with self.assertRaises(ValueError):
            trial.check(cpu, 3168)
        base[0x1980] = 0x87
        trial.check(cpu, 3168)
        base[0x199F] = 1
        with self.assertRaises(ValueError):
            trial.check(cpu, 3168)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Private X3 USA revision")
class Original(unittest.TestCase):
    def test_decoded_operations(self):
        study.verify_rom(study.fp.asm.load_game("X3"))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X3_CAPTURES"), "Private P02 observations")
    def test_allocations_and_two_fraction_controls(self):
        image = study.fp.asm.load_game("X3")
        scene = study.load_scene(Path(os.environ["XSHARP_TEST_X3_CAPTURES"]), study.FROST)
        visits = dict(study.windows(image, scene))
        study.check(scene, visits)
        study.controls(image, scene)
        truncated = dict(visits)
        truncated[2985] = tuple(s for s in visits[2985] if s.addr != 0x197F)
        with self.assertRaises(ValueError):
            study.check(scene, truncated)
        delayed = dict(visits)
        delayed[3252] = tuple(s for s in visits[3252] if s.addr != 0x19F8)
        with self.assertRaises(ValueError):
            study.check(scene, delayed)


if __name__ == "__main__":
    unittest.main()
