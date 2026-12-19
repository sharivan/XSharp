"""Regression checks for X1's outgoing pose on a movement request."""
import os
from pathlib import Path
import unittest

from audit_x1_arrival_decode import read_rom
from x1_intro_request import audit_request, expected_request

ROM = os.environ.get('XSHARP_TEST_ROM_X1_REV1')
CAPTURES = os.environ.get('XSHARP_TEST_X1_INTRO_CAPTURES')


class RequestPoseTests(unittest.TestCase):
    def test_walk_off_edge(self):
        frame = bytearray(8192)
        frame[0xBA9:0xBAC] = bytes((2, 8, 0))
        frame[0xBBF] = 6
        pose = dict(image=6, sequence='Walking', index=6)
        player = dict(type='Player', request=pose)
        self.assertTrue(audit_request([player], frame))
        self.assertFalse(audit_request([], frame))
        for field, wrong in (('image', 7), ('index', 7), ('sequence', 'Falling')):
            self.assertFalse(audit_request([dict(type='Player', request={**pose, field: wrong})], frame))
        frame[0xBAB] = 2
        self.assertFalse(audit_request([player], frame))
        self.assertIsNone(audit_request([], frame))

    @unittest.skipUnless(ROM, 'Requires X1 USA Rev 1')
    def test_controller_requests(self):
        rom = read_rom(Path(ROM).read_bytes())
        # PRE_WALK reaches WALK. Missing support requests FALL. The
        # branches return without loading the incoming sprite script.
        self.assertEqual(bytes.fromhex('C6 4E D0 07 A9 04 85 02 64 03 60'), rom[0x83F4:0x83FF])
        self.assertEqual(bytes.fromhex('E2 30 A9 08 85 02 64 03 A9 08 85 2F 60'), rom[0x9662:0x966F])

    @unittest.skipUnless(CAPTURES, 'Requires the numbered Intro WRAM captures')
    def test_requests_including_movie_start(self):
        for clip, count in enumerate((14, 9, 0, 2, 18, 19, 3)):
            raw = memoryview((Path(CAPTURES) / str(clip) / 'scene.bin').read_bytes())
            requests = {i // 8192: value for i in range(0, len(raw), 8192)
                        if (value := expected_request(raw[i:i + 8192])) is not None}
            self.assertEqual(count, len(requests), clip)
            if clip == 1:
                self.assertEqual(dict(image=12, sequence='Walking', index=22), requests[0])
            if clip == 5:
                self.assertEqual(dict(image=0x1F, sequence='Tired', index=0), requests[293])
                self.assertEqual(dict(image=0x1E, sequence='Tired', index=20), requests[355])
                self.assertEqual(dict(image=0x31, sequence='Shooting', index=0), requests[455])


if __name__ == '__main__':
    unittest.main()
