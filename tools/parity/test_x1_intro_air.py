"""Regression coverage for the X1 air-pose trace and source scripts."""
import os
from pathlib import Path
import unittest

from audit_x1_arrival_decode import read_rom
from x1_intro_air import audit_air, expected_air

ROM = os.environ.get('XSHARP_TEST_ROM_X1_REV1')
CAPTURES = os.environ.get('XSHARP_TEST_X1_INTRO_CAPTURES')


class AirPoseTests(unittest.TestCase):
    def test_first_bee_firing_fall(self):
        frame = bytearray(8192)
        frame[0xBA9:0xBAC] = bytes((2, 8, 2))
        frame[0xBB7], frame[0xBBB], frame[0xBBF] = 1, 4, 0x23
        pose = dict(image=0x23, ticks=4, sequence='ShootFalling', index=0)
        player = dict(type='Player', air=pose)
        self.assertTrue(audit_air([player], frame))
        for field, wrong in dict(image=0x24, ticks=1, sequence='Falling', index=4).items():
            self.assertFalse(audit_air([dict(type='Player', air={**pose, field: wrong})], frame))
        self.assertFalse(audit_air([], frame))
        frame[0xBAB] = 0
        self.assertIsNone(audit_air([], frame))
        self.assertFalse(audit_air([player], frame))

    @unittest.skipUnless(ROM, 'Requires X1 USA Rev 1')
    def test_scripts(self):
        rom = read_rom(Path(ROM).read_bytes())
        for address, first in ((0xA3BE, 0x17), (0xA3D1, 0x19), (0xA46F, 0x20), (0xA47A, 0x22)):
            offset = 0x2F * 0x8000 + (address & 0x7FFF)
            self.assertEqual(bytes((4, 0, first, 4, 1, first + 1, 4, 0x82, first + 2, 0xFD, 0xFF)),
                             rom[offset:offset + 11])

    @unittest.skipUnless(CAPTURES, 'Requires the numbered Intro WRAM captures')
    def test_recorded_controllers(self):
        for clip, count in enumerate((366, 175, 588, 156, 267, 67, 0)):
            raw = memoryview((Path(CAPTURES) / str(clip) / 'scene.bin').read_bytes())
            self.assertEqual(0, len(raw) % 8192)
            self.assertEqual(count, sum(expected_air(raw[i:i + 8192]) is not None
                                        for i in range(0, len(raw), 8192)), clip)


if __name__ == '__main__':
    unittest.main()
