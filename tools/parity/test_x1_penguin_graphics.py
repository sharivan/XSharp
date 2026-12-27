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
    6: ((0x61, 1016, 4296, 4152, (64, 0, 64, 0, 64, 0, 62)),
        (0x62, 232, 1016, 865, (45, 13))),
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

    @unittest.skipUnless(ROM, 'Provide the X1 USA Rev 1 image')
    def test_door_cue_gate_and_first_group_six_slice(self):
        rom = decode.read_rom(Path(ROM).read_bytes())

        def offset(address):
            return ((address >> 16) & 127) * 0x8000 + (address & 0x7FFF)

        # Rev 1. The restricted type-2 loop skips slots without bit seven.
        self.assertEqual(0x1F18, decode.word(rom, offset(0x80D28B)))
        self.assertEqual(0xD3BC, decode.word(rom, offset(0x80D290)))
        self.assertEqual(0x10, rom[offset(0x80D3C6)])  # BPL
        self.assertEqual(0xD39B, decode.word(rom, offset(0x80D295)))
        # Arm +$34, test the music flag, call, then decrement the timer.
        self.assertEqual(60, rom[offset(0x81B538)])
        self.assertEqual(0x1F26, decode.word(rom, offset(0x81B53C)))
        self.assertEqual(0x2E, rom[offset(0x81B541)])
        call = offset(0x81B542)
        self.assertEqual(0x22, rom[call])
        self.assertEqual(0x8087A2, int.from_bytes(rom[call+1:call+4], 'little'))
        self.assertEqual(0x34C6, decode.word(rom, offset(0x81B546)))
        descriptor = offset(0x86F6F7) + 5 * 0x61
        source = offset(int.from_bytes(rom[descriptor+2:descriptor+5], 'little'))
        self.assertEqual(112, decode.literal_counts(rom, source, 20)[0])
        self.assertEqual(40560, 20 * 1804 + 112 * 40)

    def test_fight_splitter_waits_for_the_penguin_entry_cue(self):
        path = ROOT / 'docs/parity/penguin-fight/native'
        meta = json.loads((path / 'metadata.json').read_bytes())
        raw = gzip.decompress((path / 'scene.bin.gz').read_bytes())
        self.assertEqual((decode.SHA1, 'BSNESv115+'), (meta['rom_sha1'], meta['core']))
        self.assertEqual(meta['scene_sha256'], hashlib.sha256(raw).hexdigest().upper())
        self.assertEqual((meta['frames'] + 1) * decode.STRIDE, len(raw))
        rows = memoryview(raw)

        def row(i):
            return rows[i * decode.STRIDE:(i + 1) * decode.STRIDE]

        with ZipFile(ROOT / 'XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel') as stage:
            events = json.loads(stage.read('events/native.json'))
        slot = 0x1D38
        index, residue = divmod(decode.word(row(0), slot + 12) - 0xFA02, 5)
        self.assertEqual((90, 0), (index, residue))
        event = events[index]
        self.assertEqual((index, 2, 0x15, 0x56, 7680, 376),
                         tuple(event[k] for k in ('index', 'type', 'id', 'subtype', 'x', 'y')))
        self.assertLess(decode.word(row(187), 0xBAD), event['x'])
        self.assertEqual(event['x'], decode.word(row(188), 0xBAD))
        for i in range(84, 365):
            current = row(i)
            self.assertEqual(i < 338, bool(current[0x1F18]))
            self.assertEqual((1, 2, 2 if i < 342 else 0), tuple(current[slot:slot+3]))
            self.assertEqual(5 if i < 342 else 6, current[0x1F08])
            self.assertEqual(342 <= i < 364, bool(current[0x40]))
            if 338 <= i <= 342:
                self.assertEqual(i < 342, decode.word(current, 0x128) == 0x87AC and
                                 decode.word(current, 0x12A) == 0x0E68 and
                                 decode.word(current, 0x12D) == 0xB545)
            if 342 <= i < 364:
                self.assertEqual(0x61 if i < 359 else 0x62, current[0x98])
        self.assertEqual(1016 - 20, decode.word(row(342), 0xFA))
        self.assertEqual(7, decode.word(row(360), 0xFA))
        self.assertEqual(0, decode.word(row(361), 0xFA))
        self.assertEqual((0x80, 0xB2D9), (row(361)[0x2BF], decode.word(row(361), 0x2BD)))
        self.assertEqual([361], [i for i in range(343, 365) if row(i - 1)[0xB9C] == row(i)[0xB9C]])
        self.assertEqual(row(360)[0xBA8:0x1D08], row(361)[0xBA8:0x1D08])

    def test_waiting_penguin_owns_the_slot_from_the_camera_scan(self):
        path = ROOT / 'docs/parity/penguin-fight/native'
        raw = gzip.decompress((path / 'scene.bin.gz').read_bytes())
        self.assertEqual(json.loads((path / 'metadata.json').read_bytes())['scene_sha256'],
                         hashlib.sha256(raw).hexdigest().upper())
        rows = memoryview(raw)

        def row(i):
            return rows[i * decode.STRIDE:(i + 1) * decode.STRIDE]

        with ZipFile(ROOT / 'XSharp.LevelSandbox/Assets/Levels/X1/08.xlevel') as stage:
            events = json.loads(stage.read('events/native.json'))
        slot = 0x0E68
        index, residue = divmod(decode.word(row(221), slot + 12) - 0xFA02, 5)
        self.assertEqual((91, 0), (index, residue))
        event = events[index]
        self.assertEqual((91, 3, 2, 0, 7888, 264),
                         tuple(event[k] for k in ('index', 'type', 'id', 'subtype', 'x', 'y')))
        old = row(220)[slot:slot+64]
        new = row(221)[slot:slot+64]
        self.assertEqual(0, decode.word(old, 0))
        self.assertEqual([0, 5, 6, 8, 9, 10, 12, 13],
                         [k for k in range(64) if old[k] != new[k]])
        self.assertEqual((0x30, 0x62), (old[4], old[7]))
        left = [decode.word(row(i), 0x1E4D) for i in (220, 221)]
        self.assertEqual((7615, 7617), tuple(left))
        self.assertNotEqual(event['x'] >> 5, (left[0] + 256) >> 5)
        self.assertEqual(event['x'] >> 5, (left[1] + 256) >> 5)
        for i in range(221, 403):
            current = row(i)[slot:slot+64]
            self.assertEqual(new[4:14], current[4:14])
            self.assertEqual(1, current[0])
            self.assertEqual(0 if i < 402 else 2, current[1])
            self.assertEqual(338 <= i < 402, current[2] == 1)
            self.assertEqual(0, current[14] & 128)
        self.assertEqual(1, row(401)[slot + 0x34])
        self.assertEqual(0, row(402)[slot + 0x34])
        self.assertEqual(0x80, row(403)[slot + 14] & 128)
        self.assertEqual(64, row(403)[slot + 7] - row(402)[slot + 7])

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
