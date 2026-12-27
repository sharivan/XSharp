"""Check the Windows batch protocol using synthetic launch responses only."""
import json
from pathlib import Path
from types import SimpleNamespace
import subprocess
import tempfile
import unittest
from unittest.mock import patch

import run_movie_scene as host


class LaunchTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name)
        self.movie = self.root / 'Test with spaces.bk2'
        self.movie.write_bytes(b'mock')
        # These constants are unavailable on non-Windows builders. Exercise
        # the same startup contract everywhere without creating a window.
        flags = patch.multiple(host.subprocess, create=True, STARTF_USESHOWWINDOW=1,
                               STARTUPINFO=lambda: SimpleNamespace(dwFlags=0), SW_HIDE=0,
                               CREATE_NO_WINDOW=0x08000000)
        flags.start()
        self.addCleanup(flags.stop)

    def run_one(self, game='x1', animation=False, transfers=False, ground=False):
        return host.launch(self.movie, {'game': game, 'movieSha256': host.digest(self.movie)}, self.root,
                           ['dotnet', 'host.dll'], self.root / 'levels', self.root / 'content', 300,
                           trace_x2_animation=animation, trace_x1_transfers=transfers, original_ground_jumps=ground)

    def test_routes_each_game_by_managed_stage_without_captures_and_isolates_overrides(self):
        for game in ('x1', 'x2', 'x3'):
            with self.subTest(game=game), patch.dict(host.os.environ, {
                    'XSHARP_CVAR_PLAYER_PROFILE': 'custom', 'XSHARP_CVAR_SV_CHEATS': '1',
                    'XSHARP_WEAPON': 'other', 'XSHARP_MUTE_AUDIO': '0'}):
                def invoke(command, **kwargs):
                    args = command[2:]
                    self.assertTrue(args[0].startswith('--trace-levels='))
                    self.assertEqual(args[1], '--trace-checkpoint')
                    self.assertIn('--original-object-slots', args)
                    self.assertNotIn('--trace-x2-animation', args)
                    self.assertNotIn('--trace-x1-transfers', args)
                    self.assertNotIn('--original-ground-jumps', args)
                    self.assertIn('--trace-movie=' + str(self.movie), args)
                    self.assertEqual('--native-camera-bounds' in args, game == 'x2')
                    self.assertEqual(len([a for a in args if a.startswith('--asset-package=')]), 3)
                    self.assertFalse(any('clock' in a or 'cadence' in a for a in args))
                    env = kwargs['env']
                    self.assertEqual(env['XSHARP_MUTE_AUDIO'], '1')
                    self.assertNotIn('XSHARP_CVAR_PLAYER_PROFILE', env)
                    self.assertNotIn('XSHARP_CVAR_SV_CHEATS', env)
                    self.assertNotIn('XSHARP_WEAPON', env)
                    for name in ('PLAYER', 'PHYSICS', 'BUSTER'):
                        self.assertEqual(env['XSHARP_'+name], 'x1-strict' if game == 'x1' else game)
                    self.assertEqual(kwargs['timeout'], 300)
                    self.assertEqual(env['DOTNET_DISABLE_GUI_ERRORS'], '1')
                    self.assertEqual(kwargs['creationflags'], subprocess.CREATE_NO_WINDOW)
                    info = kwargs['startupinfo']
                    self.assertTrue(info.dwFlags & subprocess.STARTF_USESHOWWINDOW)
                    self.assertEqual(info.wShowWindow, subprocess.SW_HIDE)
                    self.assertFalse(getattr(info, 'lpDesktop', None))
                    self.assertEqual(kwargs['stdin'], subprocess.DEVNULL)
                    self.assertEqual(kwargs['stdout'], subprocess.PIPE)
                    self.assertEqual(kwargs['stderr'], subprocess.PIPE)
                    self.assertFalse(kwargs.get('shell', False))
                    out = next(a for a in args if a.startswith('--trace-output=')).split('=', 1)[1]
                    Path(out).write_bytes(b'mock')
                    log = f'MovieStart=CoreState\nMovieStage={game.upper()}/05\nMovieCheckpoint=1\n'
                    return subprocess.CompletedProcess(command, 0, log.encode())
                with patch.object(host.subprocess, 'run', side_effect=invoke):
                    run = self.run_one(game)
                self.assertEqual(run['stage'], game.upper() + '/05')
                self.assertEqual(run['exitCode'], 0)
                self.assertEqual(run['checkpoint'], 1)
                self.assertEqual(host.os.environ['XSHARP_MUTE_AUDIO'], '0')
                (self.root / 'Test with spaces.jsonl.gz').unlink()
                self.assertEqual(run['movieStart'], 'CoreState')

    def test_autonomous_transfer_clock_requires_an_x1_host_acknowledgement(self):
        for game, ack in (('x1', True), ('x1', False), ('x2', False), ('x3', False)):
            with self.subTest(game=game, ack=ack):
                def invoke(command, **kwargs):
                    self.assertEqual('--trace-x1-transfers' in command, game == 'x1')
                    self.assertNotIn('--native-cadence', command)
                    trace = next(a.split('=', 1)[1] for a in command if a.startswith('--trace-output='))
                    Path(trace).write_bytes(b'mock')
                    log = f'MovieStart=CoreState\nMovieStage={game.upper()}/08\nMovieCheckpoint=0\n'
                    if ack:
                        log += 'X1TransferTiming=1\n'
                    return subprocess.CompletedProcess(command, 0, log.encode())

                with patch.object(host.subprocess, 'run', side_effect=invoke):
                    run = self.run_one(game, transfers=True)
                if game == 'x1' and not ack:
                    self.assertNotEqual(run['exitCode'], 0)
                    self.assertIn('transfer', run['reason'].lower())
                    (self.root / 'Test with spaces.failure.json').unlink()
                else:
                    self.assertEqual(run['exitCode'], 0)
                    self.assertEqual(run['x1TransferTiming'], ack)
                (self.root / 'Test with spaces.jsonl.gz').unlink()

    def test_original_ground_jumps_require_confirmation_on_x2_and_x3_only(self):
        for game, ack in (('x1', False), ('x2', True), ('x2', False), ('x3', True), ('x3', False)):
            with self.subTest(game=game, ack=ack):
                def invoke(command, **kwargs):
                    self.assertEqual('--original-ground-jumps' in command, game in ('x2', 'x3'))
                    trace = next(a.split('=', 1)[1] for a in command if a.startswith('--trace-output='))
                    Path(trace).write_bytes(b'mock')
                    log = f'MovieStart=CoreState\nMovieStage={game.upper()}/08\nMovieCheckpoint=0\n'
                    if ack:
                        log += 'OriginalGroundJumps=1\n'
                    return subprocess.CompletedProcess(command, 0, log.encode())

                with patch.object(host.subprocess, 'run', side_effect=invoke):
                    run = self.run_one(game, ground=True)
                if game in ('x2', 'x3') and not ack:
                    self.assertNotEqual(run['exitCode'], 0)
                    self.assertIn('ground', run['reason'].lower())
                    (self.root / 'Test with spaces.failure.json').unlink()
                else:
                    self.assertEqual(run['exitCode'], 0)
                    self.assertEqual(run['originalGroundJumps'], ack)
                (self.root / 'Test with spaces.jsonl.gz').unlink()

    def test_optional_x2_animation_observes_the_standard_controller_only(self):
        for game in ('x1', 'x2', 'x3'):
            with self.subTest(game=game):
                def invoke(command, **kwargs):
                    self.assertEqual('--trace-x2-animation' in command, game == 'x2')
                    self.assertNotIn('--native-player-animation', command)
                    out = next(a for a in command if a.startswith('--trace-output=')).split('=', 1)[1]
                    Path(out).write_bytes(b'mock')
                    log = f'MovieStart=CoreState\nMovieStage={game.upper()}/05\nMovieCheckpoint=1\n'
                    return subprocess.CompletedProcess(command, 0, log.encode())
                with patch.object(host.subprocess, 'run', side_effect=invoke):
                    run = self.run_one(game, animation=True)
                self.assertEqual(run['exitCode'], 0)
                (self.root / 'Test with spaces.jsonl.gz').unlink()

    def test_unsupported_start_preserves_the_decoders_classification_without_a_stage(self):
        for start in ('PowerOn', 'SaveRam', 'InputsOnly', 'XSharpSnapshot', 'CoreState'):
            with self.subTest(start=start):
                failed = subprocess.CompletedProcess([], 1, f'MovieStart={start}\n'.encode(),
                                                     b'System.IO.InvalidDataException: Unsupported start\n')
                with patch.object(host.subprocess, 'run', return_value=failed):
                    run = self.run_one('x2')
                receipt = self.root / 'Test with spaces.failure.json'
                details = json.loads(receipt.read_text())
                receipt.unlink()
                self.assertEqual(run['exitCode'], 1)
                self.assertEqual(run['movieStart'], start)
                self.assertIsNone(run['stage'])
                self.assertIsNone(run['checkpoint'])
                self.assertIn('Unsupported start', run['reason'])
                self.assertEqual(details['movieStart'], start)

    def test_power_on_cannot_succeed_by_publishing_a_stage(self):
        log = b'MovieStart=PowerOn\nMovieStage=X2/00\nMovieCheckpoint=0\n'
        trace = self.root / 'Test with spaces.jsonl.gz'

        def invoke(command, **kwargs):
            trace.write_bytes(b'mock')
            return subprocess.CompletedProcess(command, 0, log)

        with patch.object(host.subprocess, 'run', side_effect=invoke):
            run = self.run_one('x2')
        self.assertNotEqual(run['exitCode'], 0)
        self.assertIn('start', run['reason'])

    def test_changed_movie_invalidates_the_reported_start(self):
        def invoke(command, **kwargs):
            self.movie.write_bytes(b'changed')
            return subprocess.CompletedProcess(command, 1, b'MovieStart=PowerOn\n')

        with patch.object(host.subprocess, 'run', side_effect=invoke):
            run = self.run_one('x2')
        self.assertEqual(run['reason'], 'BK2 changed during playback')
        self.assertNotIn('movieStart', run)

    def test_timeout_unsupported_pose_and_missing_trace_are_explicit(self):
        for failure in ('timeout', 'pose', 'no file'):
            with self.subTest(failure=failure):
                def invoke(command, **kwargs):
                    if failure == 'timeout':
                        raise subprocess.TimeoutExpired(command, kwargs['timeout'])
                    if failure == 'pose':
                        return subprocess.CompletedProcess(command, 1,
                            b'MovieStage=X1/08\nSystem.IO.InvalidDataException: Unknown pose\n')
                    return subprocess.CompletedProcess(command, 0, b'MovieStage=X1/08\n')
                with patch.object(host.subprocess, 'run', side_effect=invoke):
                    run = self.run_one()
                receipt = self.root / 'Test with spaces.failure.json'
                self.assertNotEqual(run['exitCode'], 0)
                details = json.loads(receipt.read_text())
                self.assertEqual({key: details[key] for key in run}, run)
                self.assertTrue(run['reason'])
                self.assertNotIn('movieStart', run)
                receipt.unlink()

    def test_failure_keeps_full_stderr_and_bounds_stdout_in_private_receipt_only(self):
        stack = 'System.InvalidOperationException: Could not create device\n' + '   at InitDevice()\n' * 2000
        log = 'MovieStage=X3/05\nMovieCheckpoint=2\n' + ('startup ' * 6000) + 'last line\n'
        failed = subprocess.CompletedProcess([], 1, log.encode(), stack.encode())
        with patch.object(host.subprocess, 'run', return_value=failed):
            run = self.run_one('x3')
        self.assertEqual(run['reason'], stack.splitlines()[0])
        self.assertEqual((run['stage'], run['checkpoint']), ('X3/05', 2))
        self.assertNotIn('stderr', run)
        self.assertNotIn('stdoutTail', run)
        details = json.loads((self.root / 'Test with spaces.failure.json').read_text())
        self.assertEqual(details['stderr'], stack)
        self.assertEqual(details['stdoutTail'], log[-4096:])

    def test_timeout_retains_partial_diagnostics(self):
        stopped = subprocess.TimeoutExpired([], 300, output=b'MovieStage=X2/06\n', stderr=b'partial stack')
        with patch.object(host.subprocess, 'run', side_effect=stopped):
            run = self.run_one('x2')
        self.assertEqual(run['exitCode'], 124)
        self.assertEqual(run['stage'], 'X2/06')
        details = json.loads((self.root / 'Test with spaces.failure.json').read_text())
        self.assertEqual(details['stderr'], 'partial stack')

    def test_no_replacement_of_existing_trace(self):
        trace = self.root / 'Test with spaces.jsonl.gz'
        trace.write_bytes(b'prior')
        with patch.object(host.subprocess, 'run') as process:
            with self.assertRaises(FileExistsError):
                self.run_one()
            process.assert_not_called()
        self.assertEqual(trace.read_bytes(), b'prior')


class BatchReceiptTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        root = Path(temp.name)
        self.movie = root / 'input.bk2'
        self.movie.write_bytes(b'input')
        self.output = root / 'trace'
        self.host = root / 'host' / 'XSharp.LevelSmoke.dll'
        self.host.parent.mkdir()
        self.host.write_bytes(b'host')
        self.engine = self.host.with_name('XSharp.dll')
        self.engine.write_bytes(b'engine')
        self.content = root / 'content'
        (self.content / 'Assets/Sounds/Native').mkdir(parents=True)
        for name in host.ASSETS:
            (self.content / name).write_bytes(b'asset')
        self.levels = root / 'levels'
        (self.levels / 'X1').mkdir(parents=True)
        self.stage = self.levels / 'X1/08.xlevel'
        self.stage.write_bytes(b'level')
        (self.levels / 'X1/04.xlevel').write_bytes(b'other')
        self.args = ['trace', '--movie', str(self.movie), '--host', str(self.host),
                     '--levels', str(self.levels), '--content-root', str(self.content),
                     '--output', str(self.output)]
        self.start = dict(movie=self.movie.name, stage='X1/08', exitCode=0)

    def trace(self, launch, compare):
        with (patch('sys.argv', self.args), patch.object(host, 'os', SimpleNamespace(name='nt')),
              patch.object(host.shutil, 'which', return_value='dotnet'),
              patch.object(host.comparison, 'document', return_value=dict(movies=[])),
              patch.object(host, 'inspect_movie', return_value=dict(game='x1')),
              patch.object(host, 'launch', side_effect=launch),
              patch.object(host.comparison, 'batch', side_effect=compare)):
            return host.main()

    def test_rebuilding_after_all_hosts_exit_does_not_relabel_the_completed_traces(self):
        files = [self.host, self.engine, self.content / host.ASSETS[0], self.stage]
        expected = [host.digest(p) for p in files]

        def compare(*args):
            for item in files:
                item.write_bytes(b'next build')
            return dict(byStatus=dict(compared=1))

        self.assertEqual(self.trace(lambda *a, **k: self.start, compare), 0)
        report = json.loads((self.output / 'report.json').read_text(encoding='utf-8'))
        self.assertEqual(report['hostSha256'], expected[0])
        self.assertEqual(report['modules'][self.engine.name], expected[1])
        self.assertEqual(report['assets'][host.ASSETS[0]], expected[2])
        self.assertEqual(report['levels'], {'X1/08': expected[3]})

    def test_replacing_a_dependency_during_playback_rejects_the_mixed_batch(self):
        def replace(*args, **kwargs):
            self.engine.write_bytes(b'newdll')
            return self.start

        with self.assertRaisesRegex(ValueError, 'changed during playback'):
            self.trace(replace, lambda *args: dict(byStatus=dict(compared=1)))
        self.assertFalse((self.output / 'report.json').exists())


if __name__ == '__main__':
    unittest.main()
