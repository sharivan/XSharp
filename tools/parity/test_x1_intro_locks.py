"""Check pending/initialized camera controllers and reject extra invisible locks."""
from collections import Counter
import os
from pathlib import Path
import unittest

from audit_x1_arrival_decode import read_rom
from x1_intro_locks import REGIONS, audit_camera_events, audit_camera_records, audit_locks, audit_splitter_sides

ROM = os.environ.get('XSHARP_TEST_ROM_X1_REV1')
CAPTURES = os.environ.get('XSHARP_TEST_X1_INTRO_CAPTURES')


class IntroLockTests(unittest.TestCase):
    @unittest.skipUnless(ROM, 'Requires X1 USA Rev 1')
    def test_splitter_initialization_and_axis_table(self):
        rom = read_rom(Path(ROM).read_bytes())
        self.assertEqual(bytes.fromhex('A2 02 86 01 20 D3 FD 10 04 A2 02 86 02'), rom[0x1FD95:0x1FDA2])
        self.assertEqual(bytes.fromhex('A5 0A 38 E9 15 00 AA BD DC E4 AA BD A8 0B D5 00 60'), rom[0x1FDD3:0x1FDE4])
        self.assertEqual(bytes.fromhex('05 05 05 08 08 08'), rom[0x364DC:0x364E2])

    @unittest.skipUnless(ROM, 'Requires X1 USA Rev 1')
    def test_region_tables_and_directions(self):
        rom = read_rom(Path(ROM).read_bytes())

        def word(offset):
            return int.from_bytes(rom[offset:offset + 2], 'little')

        table = 0x30000 + word(0x364E2) % 32768
        for index, (pointer, left, right, top, bottom, max_y) in enumerate(REGIONS):
            self.assertEqual(pointer, word(table + 2 * index))
            entry = 0x30000 + pointer % 32768
            self.assertEqual([right, left, bottom, top], [word(entry + 2 * j) for j in range(4)])
            boundary = 0x36CD0 + 4 * (word(entry + 8) - 1)
            self.assertEqual(0x1E6E, word(boundary))
            self.assertEqual(max_y, word(boundary + 2) + 224)

    def test_initialized_lock_checks_region_pointer_placement_and_scroll_words(self):
        frame = bytearray(8192)
        frame[0x1D18:0x1D28] = bytes.fromhex('0102000046e64302c3000000bbfa0000')
        region = dict(left=2496, right=2559, top=256, bottom=400, maxY=480, scrollY=259)
        lock = dict(type='CameraLockTrigger', cameraEventSlot=0x1D18, x=2528 << 16,
                    y=328 << 16, Alive=True, Spawning=False, MarkedToRemove=False, cameraRegion=region)
        self.assertEqual((1, True), audit_camera_records([lock], frame))
        for offset in range(16):
            broken = frame.copy()
            broken[0x1D18 + offset] ^= 1
            self.assertEqual((1, False), audit_camera_records([lock], broken), offset)
        for field in region:
            wrong = dict(lock, cameraRegion={**region, field: region[field] + 1})
            self.assertEqual((1, False), audit_camera_records([wrong], frame), field)
        # A pending slot stores integer marker coordinates in these words.
        # Bytes +4 and +7 still belong to an earlier allocation.
        frame[0x1D18:0x1D28] = bytes.fromhex('0100000046400d0b48010002edfa0000')
        lock.update(x=3392 << 16, Alive=False, Spawning=True)
        region.update(left=3360, right=3423, maxY=736)
        self.assertEqual((1, True), audit_camera_records([lock], frame))
        frame[0x1D18 + 5] += 1
        self.assertEqual((1, False), audit_camera_records([lock], frame))

    @unittest.skipUnless(CAPTURES, 'Requires the numbered Intro WRAM captures')
    def test_captured_latches(self):
        counts = Counter()
        for clip in range(7):
            frame = memoryview((Path(CAPTURES) / str(clip) / 'scene.bin').read_bytes())
            for offset in range(8192, len(frame), 8192):
                for slot in range(offset + 0x1D08, offset + 0x1E08, 16):
                    if frame[slot] and 0x15 <= frame[slot + 10] <= 0x1A:
                        counts[frame[slot + 1], frame[slot + 2]] += 1
        self.assertEqual({(0, 0): 11, (2, 2): 930, (2, 0): 1441}, counts)

    def test_observed_side_is_neither_recomputed_nor_guessed_from_activation(self):
        frame = bytearray(8192)
        frame[0x1D28:0x1D38] = bytes.fromhex('0102000064a0130f8001155679fb0000')
        # Keep X behind the crossing. An imported latch is still FORWARD.
        frame[0xBAD:0xBAF] = (5023).to_bytes(2, 'little')
        state = dict(orientation='VERTICAL', property='OBJECT_TILE', side='FORWARD', Forward=6, Backward=5)
        line = dict(type='ChangeDynamicPropertyTrigger', cameraEventSlot=0x1D28, x=5024 << 16,
                    y=384 << 16, Alive=True, Spawning=False, MarkedToRemove=False, splitter=state)
        self.assertEqual((1, True), audit_splitter_sides([line], frame))
        self.assertEqual((1, True), audit_camera_records([line], frame))
        for offset in (0, 1, 2, 3, 5, 6, 8, 9, 10, 11, 12, 13, 14, 15):
            broken = frame.copy()
            broken[0x1D28 + offset] ^= 1
            self.assertEqual((1, False), audit_camera_records([line], broken), offset)
        for key, value in [('side', 'BACKWARD'), ('side', None), ('Forward', 5), ('Backward', 6),
                           ('orientation', 'HORIZONTAL'), ('property', 'PALETTE')]:
            wrong = dict(line, splitter={**state, key: value})
            self.assertEqual((1, False), audit_splitter_sides([wrong], frame))
        self.assertEqual((1, False), audit_splitter_sides([dict(line, splitter=None)], frame))
        self.assertEqual((1, False), audit_splitter_sides([], frame))
        frame[0x1D2A] = 2
        self.assertEqual((1, False), audit_splitter_sides([line], frame))
        state['side'] = 'BACKWARD'
        self.assertEqual((1, True), audit_splitter_sides([line], frame))
        frame[0x1D2A] = 1
        self.assertEqual((1, False), audit_splitter_sides([line], frame))
        frame[0x1D29:0x1D2B] = b'\x00\x00'
        line.update(Alive=False, Spawning=True)
        self.assertEqual((1, False), audit_splitter_sides([line], frame))
        state['side'] = None
        self.assertEqual((1, True), audit_splitter_sides([line], frame))

    def test_each_line_selects_its_axis_and_property(self):
        frame = bytearray(8192)
        frame[0x1D28:0x1D38] = bytes.fromhex('0102020064a0130f8001155679fb0000')
        for i, prop in enumerate(('OBJECT_TILE', 'BACKGROUND_TILE', 'PALETTE') * 2):
            frame[0x1D32] = 0x15 + i
            state = dict(orientation='VERTICAL' if i < 3 else 'HORIZONTAL', property=prop,
                         side='BACKWARD', Forward=6, Backward=5)
            line = dict(type='ChangeDynamicPropertyTrigger', cameraEventSlot=0x1D28,
                        Alive=True, Spawning=False, MarkedToRemove=False, splitter=state)
            self.assertEqual((1, True), audit_splitter_sides([line], frame))
            self.assertEqual((2, False), audit_splitter_sides([line, line], frame))

    def test_imported_line_after_a_vacant_record(self):
        frame = bytearray(8192)
        frame[0x1D08:0x1D18] = bytes.fromhex('01000000006f13f90100110000000000')
        frame[0x1D28:0x1D38] = bytes.fromhex('0102000064a0130f8001155679fb0000')
        line = dict(type='ChangeDynamicPropertyTrigger', cameraEventSlot=0x1D28, x=5024 << 16,
                    y=384 << 16, Alive=True, Spawning=False, MarkedToRemove=False)
        self.assertEqual((1, True), audit_camera_events([line], frame))
        self.assertEqual((0, True), audit_locks([line], frame))
        self.assertEqual((1, False), audit_camera_events([dict(line, cameraEventSlot=0x1D18)], frame))
        self.assertEqual((1, False), audit_camera_events([dict(line, type='CameraLockTrigger')], frame))

    def test_pending_and_initialized_share_a_marker_and_keep_their_slot(self):
        frame = bytearray(8192)
        # Occupied by a splitter, not a camera lock.
        frame[0x1D28:0x1D38] = bytes.fromhex('010202000080090080011534b1fa0000')
        actor = dict(type='CameraLockTrigger', cameraEventSlot=0x1D18, x=2528 << 16,
                     y=328 << 16, Alive=False, Spawning=True, MarkedToRemove=False)
        self.assertEqual((0, True), audit_locks([], frame))
        self.assertEqual((1, False), audit_locks([actor], frame))
        frame[0x1D18:0x1D28] = bytes.fromhex('0100000000e0090048010000bbfa0000')
        self.assertEqual((1, True), audit_locks([actor], frame))
        frame[0x1D18:0x1D28] = bytes.fromhex('0102000046e64002c0000000bbfa0000')
        self.assertEqual((1, False), audit_locks([actor], frame))
        actor.update(Alive=True, Spawning=False)
        self.assertEqual((1, True), audit_locks([actor], frame))
        for key, value in [('x', actor['x'] + 1), ('y', actor['y'] - 1), ('cameraEventSlot', 0x1D38)]:
            self.assertEqual((1, False), audit_locks([{**actor, key: value}], frame))
        self.assertEqual((1, False), audit_locks([], frame))
        self.assertEqual((2, False), audit_locks([actor, actor], frame))
        frame[0x1D18] = 0
        self.assertEqual((0, True), audit_locks([dict(actor, MarkedToRemove=True)], frame))
