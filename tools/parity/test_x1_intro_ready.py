"""Regression checks for the Intro loader, READY allocation and teleport boundary."""
from copy import deepcopy
import json
import os
from pathlib import Path
import unittest

if __package__:
    from .x1_intro_ready import check_ready_prefix, expected_opening
else:
    from x1_intro_ready import check_ready_prefix, expected_opening


def fixture():
    """Compressed synthetic sequence. No input count or movie offsets in the reader."""
    initial = bytearray(8192)
    initial[0xD4] = 1
    initial[0xB3] = 0x80
    initial[0xB9C] = 61
    initial[0xBA6:0xBA8] = bytes([0x54, 0x6E])
    initial[0x1E4D:0x1E52] = bytes([3, 2, 0, 0, 1])
    pending = initial.copy()
    pending[0xD3] = 2
    pending[0xB3] = 2
    pending[0x1CE8] = 1
    pending[0x1CF2] = 10
    hidden = pending.copy()
    hidden[0x1CE9] = 1
    hidden[0x1CF4] = 32
    hidden[0x1CFB:0x1D00] = bytes([2, 0x76, 0xAF, 0x19, 0x80])
    enabled = hidden.copy()
    enabled[0xB3] = 15
    enabled[0x1CF4] = 0
    enabled[0x1CF6] = 0x81
    enabled[0x1CFB:0x1D00] = bytes([8, 0xC1, 0xAF, 0x19, 0x8C])
    released = enabled.copy()
    released[0x1CE8:0x1CEA] = bytes(2)
    released[0x1CF6] = 0
    released[0xD3:0xD5] = bytes([4, 0])
    dispatched = released.copy()
    dispatched[0xBA9] = 2
    scene = b''.join([initial, pending, hidden, enabled, released, dispatched])

    def sample(frame, phase, step, brightness, ready):
        opening = dict(phase=phase, step=step, slot=0, cameraX=515, cameraY=256, logic=61,
                       rng=28244, brightness=brightness, ready=ready)
        return dict(clip=0, frame=frame, gameplayTick=420, opening=opening)

    records = [sample(0, 0, 1, 128, None),
               sample(1, 2, 1, 2, [10, 0, 0, 0, 0, 0, 0, 0]),
               sample(2, 2, 1, 2, [10, 1, 32, 0, 2, 0xAF76, 25, 128]),
               sample(3, 2, 1, 15, [10, 1, 0, 129, 8, 0xAFC1, 25, 140]),
               sample(4, 4, 0, 15, None),
               dict(clip=0, frame=5, gameplayTick=420, opening=None)]
    rows = [dict(clip='0', frame=str(i), cameraX='515', cameraY='256', rng='28244') for i in range(6)]
    return scene, records, rows


def lines(records):
    return (json.dumps(row).encode() for row in records)


class IntroReadyTests(unittest.TestCase):
    def test_prefix_counts_hidden_records_and_leaves_first_dispatch_unconsumed(self):
        scene, records, rows = fixture()
        for engine_rows in (None, rows):
            trace = lines(records)
            self.assertEqual(dict(samples=5, ready=3, initialized=2, enabled=1, forcedBlank=1,
                                  highwayMarker=0, highwayLight=0),
                             check_ready_prefix(scene, trace, engine_rows))
            self.assertEqual(records[-1], json.loads(next(trace)))

    def test_marker_release_and_controller_initialization_are_separate_from_ready_allocation(self):
        scene, records, _ = fixture()
        scene = bytearray(scene)
        scene[8192+0x1928:8192+0x1938] = bytes.fromhex('01000000008000007001190002FA0000')
        actor = dict(type='HighwayLight', Alive=True, MarkedToRemove=False, cameraEventSlot=None,
                     highwayMarker=dict(address=0x1928, x=128, y=368, kind=25, placement=0xFA02))
        records[1]['entities'] = [actor]
        for index in (2, 3, 4):
            i = index * 8192 + 0x1D08
            scene[i:i+16] = bytes.fromhex('01000000000000000000110400000000')
            records[index]['entities'] = [dict(actor, cameraEventSlot=0x1D08, highwayMarker=None,
                highwayLight=dict(Phase=0, Level=0, Left=0, Gap=0, Wait=0, Parameter=4))]
        actual = check_ready_prefix(scene, lines(records))
        self.assertEqual((1, 3), (actual['highwayMarker'], actual['highwayLight']))
        for index, wrong in ((1, []), (2, [actor]), (4, [])):
            bad = deepcopy(records)
            bad[index]['entities'] = wrong
            with self.subTest(index=index), self.assertRaisesRegex(ValueError, 'highway'):
                check_ready_prefix(scene, lines(bad))

    def test_all_registers_and_ready_fields_are_required(self):
        scene, records, _ = fixture()
        for key in records[0]['opening']:
            changed = deepcopy(records)
            del changed[0]['opening'][key]
            with self.subTest(key=key), self.assertRaisesRegex(ValueError, key):
                check_ready_prefix(scene, lines(changed))
        for index in range(8):
            changed = deepcopy(records)
            changed[2]['opening']['ready'][index] ^= 1
            with self.subTest(index=index), self.assertRaisesRegex(ValueError, 'ready'):
                check_ready_prefix(scene, lines(changed))

    def test_reject_stale_record_missing_allocation_or_inactive_player_as_boolean(self):
        scene, records, _ = fixture()
        for index, field, value in [(4, 'ready', records[3]['opening']['ready']),
                                    (1, 'ready', None), (2, 'ready', 'base64'),
                                    (1, 'ready', [10, False, 0, 0, 0, 0, 0, 0]),
                                    (0, 'slot', False), (2, 'logic', 62), (4, 'slot', 2)]:
            changed = deepcopy(records)
            changed[index]['opening'][field] = value
            with self.subTest(index=index, field=field), self.assertRaisesRegex(ValueError, field):
                check_ready_prefix(scene, lines(changed))

    def test_missing_or_reordered_prefix_and_advancing_gameplay_fail(self):
        scene, records, rows = fixture()
        for bad in [records[1:], records[:4], records[:1] + records, records[:2] + [dict(records[2], clip=1)],
                    [dict(records[0], opening=None)], records[:1] + [dict(records[1], gameplayTick=421)]]:
            with self.assertRaises(ValueError):
                check_ready_prefix(scene, lines(bad))
        for bad in [scene[:-1], scene[:-8192], scene[-8192:]]:
            with self.assertRaises(ValueError):
                check_ready_prefix(bad, lines(records))
        for key in rows[0]:
            changed = deepcopy(rows)
            changed[0][key] = '999'
            with self.subTest(key=key), self.assertRaisesRegex(ValueError, key):
                check_ready_prefix(scene, lines(records), changed)

    @unittest.skipUnless(os.environ.get('XSHARP_TEST_X1_INTRO_CAPTURES'), 'requires original Intro low WRAM')
    def test_reference_hud_lifecycle_and_masked_fill(self):
        scene = (Path(os.environ['XSHARP_TEST_X1_INTRO_CAPTURES']) / '0/scene.bin').read_bytes()

        def sample(i):
            return expected_opening(memoryview(scene)[i * 8192:(i + 1) * 8192])

        self.assertEqual(dict(phase=0, step=1, slot=0, cameraX=0, cameraY=256, logic=61,
                              rng=28244, brightness=128, ready=None), sample(0))
        self.assertEqual(list(range(0, 257, 32)), [sample(i)['cameraY'] for i in range(41, 50)])
        self.assertEqual([10, 0, 0, 0, 0, 0, 0, 0], sample(69)['ready'])
        self.assertEqual([10, 1, 32, 0, 2, 0xAF76, 25, 128], sample(70)['ready'])
        self.assertEqual([10, 1, 0, 129, 1, 0xAF76, 25, 128], sample(103)['ready'])
        self.assertEqual([10, 1, 0, 129, 8, 0xAFC1, 25, 140], sample(232)['ready'])
        self.assertIsNone(sample(233)['ready'])
        self.assertEqual(2, sample(234)['slot'])
