"""Verify the X1 object-load descriptors and interrupted tasks independently of the engine."""
import gzip
import hashlib
import json
import os
from pathlib import Path
import unittest
from zipfile import ZipFile

import audit_x1_arrival_decode as decode


ROOT = Path(decode.__file__).resolve().parents[2]
ROM = os.getenv('XSHARP_TEST_ROM_X1_REV1')
CAPTURES = os.getenv('XSHARP_TEST_X1_CAPTURES')

# Descriptor, groups, literals, literals through the last poll, DMA tile runs.
# Use the existing ROM reader here. No ROM or graphics data are stored.
TILE_4A = (0x4A, 164, 702, 542, (41,))
TILE_09 = (0x09, 80, 282, 176, (20,))
PAGES = {
    1: (TILE_4A, TILE_09),
    2: ((0x25, 128, 557, 416, (0,)), (0x92, 128, 657, 496, (0,)),
        (0x3C, 128, 346, 253, (0,)), (0x7C, 60, 304, 149, (0,)), TILE_4A,
        (0x1F, 304, 1522, 1369, (64, 0, 12)), TILE_09),
    3: (TILE_4A, (0x58, 64, 338, 179, (16,)), (0x02, 312, 1639, 1480, (32, 0, 32, 0, 14))),
    4: ((0x5F, 208, 689, 573, (52,)), (0x49, 768, 3398, 3254, (64, 0, 64, 0, 64)),
        (0x8B, 108, 540, 415, (27,)), (0x36, 48, 263, 101, (12,))),
    5: ((0x81, 176, 802, 699, (44,)), (0x85, 320, 1232, 1103, (64, 0, 16)),
        (0x19, 44, 236, 69, (11,))),
}


class PenguinGraphicsTests(unittest.TestCase):
    @unittest.skipUnless(ROM, 'Provide the X1 USA Rev 1 image')
    def test_stage_eight_tables(self):
        rom = decode.read_rom(Path(ROM).read_bytes())
        for group, expected in PAGES.items():
            jobs = decode.queue(rom, stage=8, group=group)
            self.assertEqual(expected, tuple((j.key, j.groups, j.literals, j.through_poll, j.transfers)
                                            for j in jobs))

    @unittest.skipUnless(ROM, 'Provide the X1 USA Rev 1 image')
    def test_dash_clocks_and_obj_counts(self):
        rom = decode.read_rom(Path(ROM).read_bytes())

        def offset(address):
            return ((address >> 16) & 127) * 0x8000 + (address & 0x7FFF)

        def parts(image):
            header = offset(0x8D8210) + 3 * image
            pointer = int.from_bytes(rom[header:header + 3], 'little')
            return rom[offset(pointer)]

        # Duration and image only. The middle byte supplies gun flags.
        cells = [offset(p) for p in (0xAFA4BB, 0xAFA4BE, 0xAFA4C1, 0xAFA4C4, 0xAFA4C9, 0xAFA4CC)]
        self.assertEqual([(2, 0x36), (1, 0x37), (1, 0x37), (2, 0x38), (2, 0x36), (6, 0x36)],
                         [(rom[p], rom[p + 2]) for p in cells])
        self.assertEqual([5, 4, 1], [parts(image) for image in (0x36, 0x37, 0x38)])

    def _windows(self, clips, root=None):
        with ZipFile(ROOT / 'XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel') as stage:
            events = json.loads(stage.read('events/native.json'))
        windows, holds = [], []
        for clip in clips:
            path = ROOT / 'docs/parity' / ('penguin-stage-' + clip) / 'native' if root is None else root / clip
            metadata = json.loads((path / 'metadata.json').read_bytes())
            raw = (gzip.decompress((path / 'scene.bin.gz').read_bytes()) if root is None
                   else (path / 'scene.bin').read_bytes())
            self.assertEqual(decode.SHA1, metadata['rom_sha1'])
            self.assertEqual('BSNESv115+', metadata['core'])
            self.assertEqual(metadata['scene_sha256'], hashlib.sha256(raw).hexdigest().upper())
            self.assertEqual((metadata['frames'] + 1) * decode.STRIDE, len(raw))
            rows = memoryview(raw)
            previous = rows[:decode.STRIDE]
            group = None
            for frame in range(1, metadata['frames'] + 1):
                current = rows[frame * decode.STRIDE:(frame + 1) * decode.STRIDE]
                if not previous[0x40] and current[0x40]:
                    self.assertIsNone(group)
                    start, group, keys = frame, current[0x1F08], []
                    # Type 2 crossing service. Confirm the side change, the
                    # back-link and the event's two selector nibbles.
                    changed = [p for p in range(0x1D08, 0x1E08, 16)
                               if current[p] and current[p + 10] == 0x15 and
                               previous[p + 2] == 2 and current[p + 2] == 0]
                    self.assertEqual(1, len(changed))
                    slot = changed[0]
                    index, residue = divmod(decode.word(current, slot + 12) - 0xFA02, 5)
                    self.assertEqual(0, residue)
                    self.assertTrue(0 <= index < len(events))
                    event = events[index]
                    self.assertEqual((index, 2, 0x15, current[slot + 11]),
                                     tuple(event[k] for k in ('index', 'type', 'id', 'subtype')))
                    self.assertEqual(event['x'], decode.word(current, slot + 5))
                    self.assertEqual(event['y'], decode.word(current, slot + 8))
                    self.assertLess(decode.word(previous, 0xBAD), event['x'])
                    self.assertGreaterEqual(decode.word(current, 0xBAD), event['x'])
                    self.assertEqual((previous[0x1F08], group), divmod(event['subtype'], 16))
                if group is not None:
                    if not current[0x40]:
                        self.assertEqual(keys, [entry[0] for entry in PAGES[group]])
                        windows.append((clip, index, group, start, frame))
                        group = None
                    elif not keys or current[0x98] != keys[-1]:
                        keys.append(current[0x98])
                    if previous[0xB9C] == current[0xB9C]:
                        self.assertEqual((previous[0xB9E] + 1) & 255, current[0xB9E])
                        self.assertEqual(previous[0xBA8:0x1D08], current[0xBA8:0x1D08])
                        self.assertEqual((3, 1, 0, 0), (previous[0x90], previous[0xF4],
                                                       current[0x90], current[0xF4]))
                        self.assertEqual(0, decode.word(current, 0xFA))
                        self.assertEqual(0x80, current[0x2BF])
                        holds.append((group, frame, previous[0x98], decode.word(previous, 0xFA),
                                      decode.word(current, 0x2BD)))
                previous = current
            self.assertIsNone(group)
        return windows, holds

    def test_crossings_reach_the_object_queue_before_the_decoder_tail(self):
        windows, holds = self._windows(('cave', 'post-capsule', 'ending'))
        self.assertEqual([('cave', 11, 1, 156, 161), ('cave', 20, 2, 465, 487),
                          ('post-capsule', 40, 3, 68, 84), ('post-capsule', 57, 4, 531, 553),
                          ('ending', 74, 5, 70, 84)], windows)
        self.assertEqual([(2, 469, 0x92, 16, 0xB2AB), (2, 472, 0x3C, 15, 0xB2C6),
                          (3, 76, 0x02, 14, 0xB2C4), (4, 549, 0x8B, 12, 0xB2BD),
                          (5, 72, 0x81, 5, 0xB2B1)], holds)

    @unittest.skipUnless(CAPTURES, 'Provide the local X1 BizHawk capture directory')
    def test_alternate_crossings_use_the_same_events_with_different_tails(self):
        first, second = 'Penguin Stage', 'Penguin Stage (non stop ostrich)'
        windows, holds = self._windows((first, second), Path(CAPTURES))
        self.assertEqual([(first, 11, 1, 903, 908), (first, 20, 2, 1221, 1245),
                          (second, 40, 3, 69, 86), (second, 57, 4, 526, 553)], windows)
        self.assertEqual([(2, 1234, 0x4A, 1, 0xB2C4),
                          (3, 79, 0x02, 31, 0xB2C4), (4, 528, 0x5F, 6, 0xB2DD),
                          (4, 545, 0x8B, 3, 0xB2B5)], holds)


if __name__ == '__main__':
    unittest.main()
