"""No emulator or private recording is required for these projection checks."""
import gzip
import hashlib
import json
from pathlib import Path
import tempfile
import unittest
import zipfile

import compare_movie_player as player


class PlayerComparisonTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        root = Path(temp.name)
        self.movie = root / 'renamed.bk2'
        self.trace = root / 'engine.jsonl.gz'
        self.frames = root / 'frames.csv'
        rom = '637079014421563283CDED6AEAA0604597B2E33C'
        with zipfile.ZipFile(self.movie, 'w') as archive:
            archive.writestr('Header.txt', 'Platform SNES\nCore BSNESv115+\nemuVersion Version 2.11\n'
                                          f'SHA1 {rom}\nStartsFromSavestate True\n')
            archive.writestr('Input Log.txt', '[Input]\nLogKey:#Reset|Power|#P1 Right|\n'
                                              '|..|R|\n|..|.|\n[/Input]\n')
        self.header = ('frame,lag,stage,mode,mode_substate,x,y,vx,vy,gravity,state,substate,health,camera_x,camera_y\r\n')
        self.rows = []
        self.samples = []
        digest = hashlib.sha256(self.movie.read_bytes()).hexdigest()
        self.pin = dict(movie_sha256=digest.upper(), rom_sha1=rom, input_frames=2, header={'Core': 'BSNESv115+'})
        for i, keys in enumerate((None, 4, 0)):
            self.samples.append(f'{i},0,2,4,4,{513+i},256,-123,99,64,36,1,16,87,22\r\n')
            controller = dict(controllerName='PRE_LADDER_CLIMB', controllerVelocity=[-123 << 8, -99 << 8])
            self.rows.append(dict(
                frame=i, inputs=2, input=keys, movieSha256=digest, core='BSNESv115+',
                complete=False, assisted=False, unmapped=['actors'],
                player=dict(position=[(513+i) << 8, 256 << 8], velocity=[0, 0],
                            health=16 << 16, state=dict(player=controller, alive=True), animation=None),
                camera=dict(position=[87 << 16, 22 << 16]), entities={},
                other=dict(rng=0, timing=dict(engineFrame=i), level=dict(game='X2', stage=2), triggers={})))
        self.write_frames(1)

    def write_frames(self, start):
        raw = (self.header + ''.join(self.samples[start:])).encode()
        self.frames.write_bytes(raw)
        self.pin.update(first_captured_frame=start, trace_sha256=hashlib.sha256(raw).hexdigest().upper())

    def project(self):
        self.trace.write_bytes(gzip.compress(''.join(json.dumps(r)+'\n' for r in self.rows).encode()))
        return player.compare(self.movie, self.trace, self.frames, [self.pin])

    def test_frame_one_capture_keeps_uncompared_zero_and_controller_speed(self):
        result = self.project()
        self.assertEqual(result['observedStates'], 3)
        self.assertEqual(result['comparedStates'], 2)
        self.assertEqual(result['firstComparedFrame'], 1)
        self.assertFalse(result['wholeSceneParity'])
        for name in ('position', 'velocity', 'camera', 'stage', 'health', 'controllerFamily', 'motion'):
            self.assertEqual(result['metrics'][name], dict(equal=2, different=0, unavailable=0))
        self.rows[0]['input'] = 0
        with self.assertRaises(ValueError):
            self.project()

    def test_low_fractional_bits_are_checked_including_zero_and_unavailable_is_separate(self):
        self.write_frames(0)
        self.rows[0]['player']['position'][1] += 1
        self.rows[1]['player']['state']['player']['controllerVelocity'][0] += 1
        self.rows[2]['player'] = None
        metrics = self.project()['metrics']
        self.assertEqual(metrics['position']['firstDifference']['frame'], 0)
        self.assertEqual(metrics['velocity']['firstDifference']['frame'], 1)
        self.assertEqual(metrics['motion']['different'], 2)
        self.assertEqual(metrics['motion']['firstUnavailable'], 2)
        self.assertEqual(metrics['camera']['equal'], 3)

    def test_inactive_ready_and_unreviewed_controllers_are_not_idle_matches(self):
        self.samples[1] = '1,0,2,4,2,514,256,-123,99,64,0,0,16,87,22\r\n'
        self.samples[2] = '2,0,2,4,4,515,256,-123,99,64,24,0,16,87,22\r\n'
        self.write_frames(1)
        metrics = self.project()['metrics']
        self.assertEqual(metrics['controllerFamily']['unavailable'], 2)
        self.assertEqual(metrics['motion']['equal'], 2)

    def test_wall_kick_controller_precedes_its_pose_and_releases_before_age_clears(self):
        self.samples = [f'{i},0,2,4,4,{513+i},256,-123,99,64,{state},2,16,87,22\r\n'
                        for i, state in enumerate((16, 16, 6))]
        for row, age, pose in zip(self.rows, (1, 2, 14), ('WALL_SLIDE', 'FALL', 'GOING_UP')):
            row['player']['state']['player'].update(controllerName=pose, wallJumpAge=age)
        self.write_frames(0)
        self.assertEqual(self.project()['metrics']['controllerFamily']['equal'], 3)
        self.rows[1]['player']['state']['player']['wallJumpAge'] = 0
        failure = self.project()['metrics']['controllerFamily']['firstDifference']
        self.assertEqual(failure['frame'], 1)
        self.assertEqual(failure['nativeAction'], '10/02')

    def test_rejects_unpinned_bytes_and_wrong_movie(self):
        self.frames.write_bytes(self.frames.read_bytes().replace(b'\r\n', b'\n'))
        with self.assertRaises(ValueError):
            self.project()
        self.write_frames(1)
        self.pin['movie_sha256'] = '0' * 64
        with self.assertRaises(ValueError):
            self.project()

    def test_rejects_incomplete_reordered_or_malformed_rows_even_with_matching_digest(self):
        for samples in (self.samples[:2], self.samples + self.samples[-1:],
                        self.samples[::-1], ['', self.samples[1], '2,0,2\r\n']):
            with self.subTest(samples=samples), self.assertRaises(ValueError):
                self.samples = samples
                self.write_frames(1)
                self.project()
