import os
from pathlib import Path
import unittest

import audit_x1_intro_music as music


class IntroMusicTests(unittest.TestCase):
    def test_unsupported_revision(self):
        with self.assertRaisesRegex(ValueError, 'revision'):
            music.read_rom(bytes(32768))

    def test_stream_order_and_terminators(self):
        rom = bytearray(0x58000)
        rom[0x3006B + 0x23] = 0x7B
        rom[0x300F6:0x300F9] = bytes([0x23, 0x41, 0xFF])
        for key, offset, size in [(0x41, 0x7FFB, 100), (0x23, 0x450, 7)]:
            start = 0x48000 + 3 * key
            rom[start:start+3] = offset.to_bytes(3, 'little')
            rom[0x48000 + offset] = size
        streams = music.streams(rom, 0x23)
        self.assertEqual([0x41, 0x23], [item.key for item in streams])
        self.assertEqual([100, 7], [item.length for item in streams])
        self.assertEqual(99, streams[0].end)

    def test_interrupt_can_prefetch_one_byte_and_skip_stale_registers(self):
        stream = music.Stream(0x23, 20, 20, 0x300)
        ram = bytearray(8192)
        ram[0x120:0x122] = bytes.fromhex('ac 87')
        ram[0x116:0x11A] = bytes.fromhex('f7 02 0a 00')
        ram[0x11D:0x11F] = bytes.fromhex('36 87')
        self.assertEqual((0, 10), music.interrupted(ram, [stream]))
        ram[0x116] += 1
        self.assertIsNone(music.interrupted(ram, [stream]))

    def test_in_call_and_total_holds_are_distinct(self):
        for payload, count, expected in [(4805, 3, (9, 10)), (4913, 2, (9, 10)),
                                         (8923, 3, (16, 16)), (1461, 1, (3, 3))]:
            self.assertEqual(expected, music.estimate(payload, count, 599, 164, 158))

    def test_model_overestimates_penguin_victory(self):
        self.assertEqual((2682, 16), music.penguin_victory())
        self.assertEqual((17, 17), music.estimate(9193, 4, 599, 164, 158))

    @unittest.skipUnless(os.getenv('XSHARP_TEST_ROM_X1_REV1') and os.getenv('XSHARP_TEST_X1_INTRO_CAPTURES'),
                         'Provide the X1 Rev 1 ROM and seven Intro captures')
    def test_actual_uploads(self):
        result = music.audit(Path(os.environ['XSHARP_TEST_ROM_X1_REV1']),
                             Path(os.environ['XSHARP_TEST_X1_INTRO_CAPTURES']) / '6')
        self.assertEqual((599, 164, 158), result['costs'])
        self.assertEqual([4805, 4913, 8923, 1461], [row['payload'] for row in result['intro']])
        self.assertEqual([True, True, False, False], [row['oamPending'] for row in result['intro']])
        self.assertEqual(17, result['penguin']['predicted'])


if __name__ == '__main__':
    unittest.main()
