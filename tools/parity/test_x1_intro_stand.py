"""Regression checks for X1's standing pose and encounter hold."""
import os
from pathlib import Path
import unittest

from audit_x1_arrival_decode import read_rom
from x1_intro_stand import audit_stand, expected_stand

ROM = os.environ.get('XSHARP_TEST_ROM_X1_REV1')
CAPTURES = os.environ.get('XSHARP_TEST_X1_INTRO_CAPTURES')


class StandPoseTests(unittest.TestCase):
    def test_identical_image_requires_correct_cursor_and_timer(self):
        frame = bytearray(8192)
        frame[0xBA9:0xBAC] = bytes((2, 0, 2))
        frame[0xBBB:0xBC0] = bytes.fromhex('0A F5 A3 00 00')
        pose = dict(image=0, ticks=10, sequence='Stand', index=0, cursor=0xA3F5)
        player = dict(type='Player', stand=pose)
        self.assertTrue(audit_stand([player], frame))
        self.assertFalse(audit_stand([], frame))
        for field, wrong in (('cursor', 0xA378), ('ticks', 9), ('image', 1), ('index', 1), ('sequence', 'Tired')):
            self.assertFalse(audit_stand([dict(type='Player', stand={**pose, field: wrong})], frame))
        frame[0xBAB] = 0
        self.assertFalse(audit_stand([player], frame))
        self.assertIsNone(audit_stand([], frame))

    @unittest.skipUnless(ROM, 'Requires X1 USA Rev 1')
    def test_standing_scripts(self):
        rom = read_rom(Path(ROM).read_bytes())
        self.assertEqual(bytes.fromhex('A9 04 85 03 64 2F A9 22 22 07 8F 84 60'), rom[0x8B79:0x8B86])
        self.assertEqual(bytes.fromhex('22 07 8F 84 A9 22 85 6F 60 22 EA 8E 84 60'), rom[0x9572:0x9580])
        for address, durations, images, loop in [
            (0xA378, [80, 4, 8, 4, 48, 4, 4, 4, 4, 4, 4, 4], [0, 1, 2, 1] * 3, -36),
            (0xA3E7, [3, 2], [0x31, 0x32], -3),
            (0xA3EF, [1, 9, 10, 10, 10] * 2 + [1, 9, 10, 10, 2, 6, 2],
             [0x1E, 0x1E, 0, 0x1F, 0] * 2 + [0x1E, 0x1E, 0, 0x1F, 1, 2, 1], -51),
        ]:
            offset = 0x2F * 0x8000 + address - 0x8000
            end = offset + len(images) * 3
            self.assertEqual(bytes(durations), rom[offset:end:3])
            self.assertEqual(bytes(images), rom[offset + 2:end:3])
            self.assertEqual(loop, int.from_bytes(rom[end:end + 2], 'little', signed=True))

    @unittest.skipUnless(CAPTURES, 'Requires the numbered Intro WRAM captures')
    def test_movie_starts_and_releases(self):
        for clip, count in enumerate((136, 114, 0, 6, 332, 224, 755)):
            raw = memoryview((Path(CAPTURES) / str(clip) / 'scene.bin').read_bytes())
            poses = {i // 8192: value for i in range(0, len(raw), 8192)
                     if (value := expected_stand(raw[i:i + 8192])) is not None}
            self.assertEqual(count, len(poses), clip)
            if clip == 5:
                self.assertEqual(dict(image=0, ticks=10, sequence='Stand', index=0, cursor=0xA3F5), poses[0])
                self.assertEqual(0x1F, poses[10]['image'])
                self.assertEqual(0x31, poses[23]['image'])
                self.assertEqual(0x32, poses[25]['image'])
                self.assertEqual(0xA3EF, poses[39]['cursor'])
                self.assertEqual(80, poses[479]['ticks'])
            if clip == 6:
                self.assertEqual(dict(image=0, ticks=70, sequence='Stand', index=0, cursor=0xA378), poses[0])
                self.assertEqual(1, poses[80]['image'])
                self.assertNotIn(637, poses)
                self.assertEqual(0xA3F2, poses[639]['cursor'])
                self.assertEqual(0xA3EF, poses[642]['cursor'])


if __name__ == '__main__':
    unittest.main()
