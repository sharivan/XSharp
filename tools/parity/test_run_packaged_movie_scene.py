"""Isolate the device-free player, preserve private data and reject false successes."""
from pathlib import Path
import os
import subprocess
import tempfile
import unittest
from unittest.mock import patch

import run_packaged_movie_scene as host


class PackagedSceneTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name).resolve()
        self.movie = self.root / 'Space in name.bk2'
        self.movie.write_bytes(b'movie')
        self.dll = self.root / 'XSharp.Tests.dll'
        self.dll.write_bytes(b'tests')
        self.identity = dict(movieSha256=host.digest(self.movie), startsFromSavestate=True, game='x2')
        self.trace = self.root / 'Space in name.jsonl.gz'
        self.failure = self.root / 'Space in name.failure.json'

    def attempt(self):
        return host.launch(self.movie, self.identity, self.root, self.dll, 'dotnet', 100)

    def test_launch_isolated_and_muted_without_original_observations(self):
        def invoke(args, **options):
            self.assertEqual(args[:3], ['dotnet', 'vstest', str(self.dll)])
            self.assertIn('--TestCaseFilter:FullyQualifiedName=' + host.CASE, args)
            self.assertEqual(options['timeout'], 100)
            self.assertEqual(options['stdin'], subprocess.DEVNULL)
            self.assertFalse(options.get('shell'))
            env = options['env']
            self.assertEqual({k: v for k, v in env.items() if k.upper().startswith('XSHARP_')}, {
                'XSHARP_TRACE_MOVIE': str(self.movie),
                'XSHARP_TRACE_OUTPUT': str(self.trace),
                'XSHARP_MUTE_AUDIO': '1', 'XSHARP_TEST_AUDIO_DEVICE': '0'})
            self.trace.write_bytes(b'output')
            return subprocess.CompletedProcess(args, 0, b'OK')

        with patch.dict(os.environ, {'XSHARP_TEST_X2_CAPTURES': 'captured', 'xsharp_cvar_sv_cheats': '1',
                                     'XSHARP_MUTE_AUDIO': '0'}), patch.object(host.subprocess, 'run', invoke):
            result = self.attempt()
        self.assertEqual(result['exitCode'], 0)
        self.assertFalse(self.failure.exists())
        self.assertEqual(self.trace.read_bytes(), b'output')

    def test_power_on_is_distinct_from_missing_start(self):
        self.identity['startsFromSavestate'] = False
        with patch.object(host.subprocess, 'run') as invoke:
            result = self.attempt()
            invoke.assert_not_called()
        self.assertNotEqual(0, result['exitCode'])
        self.assertIn('reset', result['reason'].lower())
        self.assertEqual(host.comparison.document(self.failure)['movieSha256'], self.identity['movieSha256'])
        self.assertNotIn('movieStart', result)

    def test_empty_success_has_a_failure_receipt(self):
        with patch.object(host.subprocess, 'run', return_value=subprocess.CompletedProcess([], 0, b'no tests')):
            self.assertNotEqual(0, self.attempt()['exitCode'])
        self.assertIn('trace', host.comparison.document(self.failure)['reason'])

    def test_existing_acknowledged_or_partial_outputs_are_never_reused(self):
        for path in (self.trace, self.failure, Path(str(self.trace) + '.partial')):
            with self.subTest(path=path), patch.object(host.subprocess, 'run') as invoke:
                path.write_bytes(b'private')
                with self.assertRaises(ValueError):
                    self.attempt()
                invoke.assert_not_called()
                self.assertEqual(path.read_bytes(), b'private')
                path.unlink()

    def test_stale_source_is_rejected_even_when_the_host_reported_success(self):
        def invoke(args, **options):
            self.trace.write_bytes(b'new trace')
            self.movie.write_bytes(b'changed')
            return subprocess.CompletedProcess(args, 0, b'ok')
        with patch.object(host.subprocess, 'run', invoke):
            result = self.attempt()
        self.assertIn('changed', result['reason'])
        self.assertFalse(self.trace.exists())
        self.assertTrue(self.failure.exists())
        self.assertEqual(Path(str(self.trace) + '.unverified').read_bytes(), b'new trace')

    def test_timeout_and_partial_output_do_not_become_a_complete_replay(self):
        def invoke(args, **options):
            Path(str(self.trace) + '.partial').write_bytes(b'partial')
            raise subprocess.TimeoutExpired(args, 100)
        with patch.object(host.subprocess, 'run', invoke):
            self.assertNotEqual(0, self.attempt()['exitCode'])
        self.assertIn('timed out', host.comparison.document(self.failure)['reason'])
        self.assertFalse(self.trace.exists())
        self.assertEqual(Path(str(self.trace) + '.partial').read_bytes(), b'partial')

    def test_disallow_a_worktree_or_directories_with_existing_records(self):
        target = self.root / 'report'
        target.mkdir()
        (target / 'file').write_text('keep')
        with self.assertRaises(ValueError):
            host.destination(target)
        (self.root / '.git').write_text('gitdir: test')
        with self.assertRaises(ValueError):
            host.destination(self.root / 'unused')
        with self.assertRaises(ValueError):
            host.destination(host.ROOT / 'unused')
        self.assertFalse((self.root / 'unused').exists())


if __name__ == '__main__':
    unittest.main()
