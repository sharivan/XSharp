"""The wall replay contract can be checked without a game host or an external movie."""
import csv
import gzip
import json
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch
import zipfile

from run_x1_wall_replay import movie_inputs, prepare_reference, verify_actors, verify_contract, verify_idle_pose, verify_player_pose

SOURCE = Path(__file__).resolve().parents[2] / 'docs/parity/x1-collision-regression'


class WallReplayTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        with (SOURCE / 'native-frames.csv').open(encoding='utf-8-sig') as stream:
            cls.native = list(csv.DictReader(stream))
        cls.scene = gzip.decompress((SOURCE / 'native-scene.bin.gz').read_bytes())
        fixture = json.loads((SOURCE / 'fixture.json').read_text(encoding='utf-8-sig'))
        cls.inputs = [r['input'] for r in fixture['frames']]
        states = {0: 'STAND', 2: 'PRE_WALK', 4: 'WALK', 6: 'JUMP', 8: 'FALL', 20: 'DASH', 32: 'POST_DASH'}
        cls.rows = []
        for i, sample in enumerate(cls.native):
            row = dict.fromkeys(('dx', 'dy', 'dvx', 'dvy', 'x_residue', 'y_residue', 'vx_residue', 'vy_residue'), '0')
            for field in ('x', 'y', 'vx', 'vy', 'rng', 'camera_x', 'camera_y', 'health'):
                row['original_' + field] = row['xsharp_' + field] = sample[field]
            row.update(frame=str(i), input=str(cls.inputs[i]), original_state=sample['state'],
                       original_substate=sample['substate'], xsharp_state=states[int(sample['state'])],
                       render_camera_x=sample['camera_x'], render_camera_y=sample['camera_y'], alive='True')
            cls.rows.append(row)

    def setUp(self):
        self.report = dict(playFromState=True, muted=True, automaticWholeSceneParity=False,
                           configuration=dict(playerProfile='x1-strict', physicsProfile='x1-strict',
                                              busterProfile='x1-strict', originalObjectSlots=True),
                           diagnostics=dict(traceActors=True), timingAssistance=dict(enabled=False, heldUpdates=0),
                           nativeCadenceAssistance=False, heldUpdates=0, completeMovie=True, firstComparedFrame=0,
                           lastComparedFrame=1149, comparedInputFrames=1149, exactFrames=1150,
                           exactMotion=1149, exactPosition=1149, exactVelocity=1149, exactCamera=1149,
                           exactRenderCamera=1149, exactRng=1149)
        active = dict(Alive=True, Spawning=False, MarkedToRemove=False)
        self.player = dict(active, type='Player', direction='RIGHT')
        self.lift = dict(active, type='BoomerKuwangerElevator', x=1408, y=4480.5, vx=0, vy=0,
                         nativePhase=0, nativeSlot=0xE68)
        self.sample = dict(frame=0, actors=[self.player, self.lift], objectTile=3, backgroundTile=0, palette=0)

    def test_both_kuwanger_captures_use_the_reviewed_x1_pose_records(self):
        # The retained script graph is USA 1.0. Verify the observed Rev 1
        # player cells directly before using those rows as shared evidence.
        graph = json.loads((SOURCE.parent / 'native-animation-graph/x1.json').read_text(encoding='utf-8-sig'))
        iceless = gzip.decompress((SOURCE.parent / 'iceless/native/scene.bin.gz').read_bytes())
        for label, scene, states in (('Wall', self.scene, 1150), ('Iceless', iceless, 419)):
            self.assertEqual(len(scene), states * 8192)
            for frame in range(states):
                start = frame * 8192 + 0xBA8
                slot = scene[start:start + 24]
                cursor = int.from_bytes(slot[0x14:0x16], 'little')
                key = f'AF:{cursor:04X}'
                row = graph['frames'][key]
                context = f'{label} sample {frame} at {key}'
                self.assertEqual(int(row['pose'], 16), slot[0x17], context)
                self.assertTrue(1 <= slot[0x13] <= row['duration'], context)

    def test_idle_blink_and_outgoing_cell_use_the_saved_clock(self):
        for frame, image, ticks, cursor in ((0, 0, 28, 0xA378), (115, 2, 1, 0xA396)):
            pose = dict(Sequence='Stand', Image=image, Index=84 if image == 2 else 0, Ticks=ticks, Cursor=cursor)
            sample = dict(playerState=dict(stand=pose, request=None, dash=None))
            self.assertEqual('stand', verify_idle_pose(frame, sample, self.scene))
            for field in ('Image', 'Index', 'Ticks', 'Cursor'):
                with self.subTest(frame=frame, field=field), self.assertRaisesRegex(ValueError, 'idle'):
                    sample['playerState']['stand'] = dict(pose, **{field: pose[field] + 1})
                    verify_idle_pose(frame, sample, self.scene)

    def test_pre_walk_blink_resume_and_jump_require_the_outgoing_pose(self):
        for frame, image in ((116, 1), (434, 0), (934, 0), (1042, 0)):
            pose = dict(Sequence='Stand', Image=image, Index=80 if image else 0)
            sample = dict(playerState=dict(stand=None, request=pose, dash=None))
            self.assertEqual('request', verify_idle_pose(frame, sample, self.scene))
            for bad in (None, dict(pose, Image=2), dict(pose, Sequence='PreWalking'), dict(pose, Index=84)):
                with self.subTest(frame=frame, bad=bad), self.assertRaisesRegex(ValueError, 'idle'):
                    sample['playerState']['request'] = bad
                    verify_idle_pose(frame, sample, self.scene)

    def test_other_poses_include_the_last_walk_cell_and_the_reused_dash_image(self):
        for frame, key, fields, invalid in (
                (117, 'prewalk', dict(sequence='PreWalking', tick=1), dict(sequence='Stand', tick=0)),
                (121, 'request', dict(request=dict(Image=0x51, Sequence='PreWalking', Index=0)),
                 dict(request=dict(Image=0x51, Sequence='Walking', Index=0))),
                (122, 'walk', dict(walk=0, walkTimer=1), dict(walk=1, walkTimer=1)),
                (179, 'walk', dict(walk=3, walkTimer=1), dict(walk=3, walkTimer=2)),
                (180, 'request', dict(request=dict(Image=5, Sequence='Walking', Index=3)),
                 dict(request=dict(Image=5, Sequence='Walking', Index=6))),
                (617, 'air', dict(air=dict(Image=0x17, Ticks=3)), dict(air=dict(Image=0x17, Ticks=2))),
                (635, 'air', dict(air=dict(Image=0x1B, Ticks=4)), dict(air=dict(Image=0x1A, Ticks=4))),
                (669, 'request', dict(request=dict(Image=12, Sequence='Walking', Index=22)),
                 dict(request=dict(Image=12, Sequence='Walking', Index=19))),
                (756, 'dash', dict(dash=dict(image=0x36)), dict(dash=dict(image=0x37))),
                (852, 'dash', dict(dash=dict(image=0x37)), dict(dash=dict(image=0x38)))):
            self.assertEqual(key, verify_player_pose(frame, dict(playerState=fields), self.scene))
            for bad in (invalid, {}):
                with self.subTest(frame=frame, bad=bad), self.assertRaisesRegex(ValueError, 'pose'):
                    verify_player_pose(frame, dict(playerState=bad), self.scene)

    def test_complete_recording_accepts_both_jump_and_dash_phases_and_masked_hp(self):
        rows = [dict(row) for row in self.rows]
        native = [dict(row) for row in self.native]
        native[0]['health'] = str(int(native[0]['health']) | 128)
        for phase, alternative in [('JUMP', 'GOING_UP'), ('DASH', 'PRE_DASH')]:
            next(row for row in rows if row['xsharp_state'] == phase)['xsharp_state'] = alternative
        verify_contract(rows, self.report, native, self.inputs)

    def test_wrong_movie_is_rejected_before_build_or_playback(self):
        with tempfile.TemporaryDirectory() as tmp:
            movie = Path(tmp) / 'other.bk2'
            movie.write_bytes(b'wrong recording')
            with self.assertRaisesRegex(ValueError, 'movie'):
                prepare_reference(movie, Path(tmp) / 'reference')

    def test_external_input_uses_snes_columns_and_includes_neutral_frame_zero(self):
        key = ('LogKey:#Reset|Power|#P1 Up|P1 Down|P1 Left|P1 Right|P1 Select|P1 Start|'
               'P1 Y|P1 B|P1 X|P1 A|P1 L|P1 R|')
        with tempfile.TemporaryDirectory() as tmp:
            movie = Path(tmp) / 'sample.bk2'
            with zipfile.ZipFile(movie, 'w') as archive:
                archive.writestr('Input Log.txt', '\n'.join(('[Input]', key, '|..|...R...B.A..|',
                                                             '|..|..L.........|', '[/Input]')))
            self.assertEqual(movie_inputs(movie), [0, 100, 1])

    def test_rejects_missing_or_shifted_input_and_reordered_rows(self):
        with self.assertRaisesRegex(ValueError, '1150'):
            verify_contract(self.rows[:-1], self.report, self.native, self.inputs)
        for frame, field, value in ((0, 'input', '1'), (116, 'input', '0'), (1149, 'frame', '1148')):
            with self.subTest(frame=frame), patch.dict(self.rows[frame], {field: value}):
                with self.assertRaisesRegex(ValueError, str(frame)):
                    verify_contract(self.rows, self.report, self.native, self.inputs)

    def test_rejects_drift_on_any_axis_health_camera_state_rng_or_liveness(self):
        for key in ('dx', 'dy', 'dvx', 'dvy', 'x_residue', 'y_residue', 'vx_residue', 'vy_residue',
                    'xsharp_x', 'xsharp_y', 'xsharp_vx', 'xsharp_vy',
                    'xsharp_health', 'xsharp_rng', 'xsharp_camera_x', 'xsharp_camera_y',
                    'render_camera_x', 'render_camera_y', 'original_state', 'original_substate',
                    'xsharp_state', 'alive'):
            with self.subTest(key=key), patch.dict(self.rows[0], {key: '99'}):
                with self.assertRaisesRegex(ValueError, '0'):
                    verify_contract(self.rows, self.report, self.native, self.inputs)
        for key in ('health', 'rng', 'camera_x', 'camera_y'):
            with self.subTest(key=key), patch.dict(self.rows[-1], {'original_' + key: '0', 'xsharp_' + key: '0'}):
                with self.assertRaisesRegex(ValueError, '1149'):
                    verify_contract(self.rows, self.report, self.native, self.inputs)

    def test_rejects_assistance_wrong_profile_and_whole_scene_claims(self):
        for group, key, value in ((None, 'playFromState', False), (None, 'nativeCadenceAssistance', True),
                                  (None, 'heldUpdates', 1), ('timingAssistance', 'enabled', True),
                                  ('timingAssistance', 'heldUpdates', 1), (None, 'muted', False),
                                  (None, 'automaticWholeSceneParity', True), ('diagnostics', 'traceActors', False),
                                  ('configuration', 'playerProfile', 'x2'), ('configuration', 'busterProfile', 'x3'),
                                  ('configuration', 'physicsProfile', 'x1'), ('configuration', 'originalObjectSlots', False),
                                  (None, 'firstComparedFrame', 1), (None, 'lastComparedFrame', 1148),
                                  (None, 'exactRenderCamera', 1148)):
            target = self.report[group] if group else self.report
            with self.subTest(group=group, key=key), patch.dict(target, {key: value}):
                with self.assertRaises(ValueError):
                    verify_contract(self.rows, self.report, self.native, self.inputs)

    def test_facing_and_idle_elevator_match_all_native_frames(self):
        for frame in range(1150):
            self.sample['frame'] = frame
            self.player['direction'] = 'RIGHT' if self.scene[frame * 8192 + 0xBB9] & 64 else 'LEFT'
            verify_actors(frame, self.sample, self.scene)

    def test_rejects_loading_checkpoint_graphics_instead_of_saved_resources(self):
        for field, wrong in (('objectTile', 0), ('backgroundTile', 1), ('palette', 1)):
            with self.subTest(field=field), self.assertRaisesRegex(ValueError, field):
                verify_actors(0, dict(self.sample, **{field: wrong}), self.scene)

    def test_rejects_dead_or_reversed_player_and_active_or_pending_tortoise(self):
        for field, value in (('Alive', False), ('direction', 'LEFT'), ('MarkedToRemove', True)):
            with self.subTest(field=field), patch.dict(self.player, {field: value}):
                with self.assertRaisesRegex(ValueError, 'Player'):
                    verify_actors(0, self.sample, self.scene)
        for pending in (False, True):
            tortoise = dict(type='MegaTortoise', Alive=not pending, Spawning=pending, MarkedToRemove=False)
            data = dict(frame=0, actors=self.sample['actors'] + [tortoise])
            with self.subTest(pending=pending), self.assertRaisesRegex(ValueError, 'MegaTortoise'):
                verify_actors(0, data, self.scene)

    def test_rejects_wrong_actor_frame_and_missing_duplicate_or_changed_elevator(self):
        with self.assertRaisesRegex(ValueError, 'frame'):
            verify_actors(1, self.sample, self.scene)
        for count in (0, 2):
            with self.subTest(count=count), self.assertRaisesRegex(ValueError, 'Elevator'):
                verify_actors(0, dict(frame=0, actors=[self.player] + [self.lift] * count), self.scene)
        for key, value in (('x', 1409), ('y', 4480), ('vx', 1), ('vy', -1), ('nativePhase', 1),
                           ('nativeSlot', 0xEA8), ('MarkedToRemove', True), ('Alive', False), ('Spawning', True)):
            with self.subTest(key=key), patch.dict(self.lift, {key: value}):
                with self.assertRaisesRegex(ValueError, 'Elevator'):
                    verify_actors(0, self.sample, self.scene)


if __name__ == '__main__':
    unittest.main()
