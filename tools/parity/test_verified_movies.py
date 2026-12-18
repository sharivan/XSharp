import json
from pathlib import Path
import tempfile
import unittest
import zipfile

import verified_movies as movies


class VerifiedMoviesTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)
        self.path = self.root / 'docs/parity/test/scene.json'
        self.path.parent.mkdir(parents=True)
        self.registry = self.root / movies.REGISTRY
        self.registry.write_text('{"references":[]}')
        self.rows = [dict(frame=i, complete=True, assisted=False,
                          player=dict(position=[100+i, 0], state={'action': 0}),
                          entities={'slot42': dict(position=[22, 8], state={'visible': False, 'timer': 4})},
                          camera=dict(position=[0, 0], state=2, bounds=[0, 1], requestedBounds=[0, 20],
                                      target='player', transition=2),
                          other=dict(rng=99)) for i in range(3)]
        self.ref = dict(movie='sample.bk2', game='x1', inputs=2, complete=True, assisted=False,
                        fullSceneParityPassed=True, unmapped=[], frames=[
                            dict(frame=i, **{key: movies.digest(row[key]) for key in movies.DOMAINS})
                            for i, row in enumerate(self.rows)])

    def verify(self):
        movies.verify(self.ref, iter(map(json.dumps, self.rows)))

    def test_repository_has_no_unregistered_full_scene_reports(self):
        movies.collection(movies.ROOT)

    def test_all_frames_and_domains(self):
        self.verify()
        for field in movies.DOMAINS:
            for index in range(3):
                with self.subTest(domain=field, frame=index):
                    self.rows[index][field]['changed'] = dict(position=[2, 1], state=1)
                    with self.assertRaisesRegex(ValueError, f'Frame {index}.*{field}'):
                        self.verify()
                    del self.rows[index][field]['changed']

    def test_hidden_timer_and_pending_camera_change(self):
        self.rows[1]['entities']['slot42']['state']['timer'] -= 1
        with self.assertRaisesRegex(ValueError, 'entities mismatch'):
            self.verify()
        self.rows[1]['entities']['slot42']['state']['timer'] += 1
        self.rows[2]['camera']['requestedBounds'][1] += 1
        with self.assertRaisesRegex(ValueError, 'camera mismatch'):
            self.verify()

    def test_gaps_and_assistance(self):
        original = self.rows
        for rows in (original[1:], original[:-1], original + original[:1], original[::-1],
                     [dict(original[0], assisted=True)], [dict(original[0], complete=False)]):
            self.rows = rows
            with self.assertRaises(ValueError):
                self.verify()

    def test_registry_detects_unregistered_and_missing_evidence(self):
        self.path.write_text('{"nested":{"wholeSceneParity":false}}')
        self.assertEqual(movies.collection(self.root), [])
        for key in movies.FLAGS:
            self.path.write_text(json.dumps({'nested': {key: True}}))
            with self.assertRaisesRegex(ValueError, 'Unregistered'):
                movies.collection(self.root)
        self.registry.write_text(json.dumps(dict(references=['docs/parity/test/scene.json'])))
        self.path.write_text(json.dumps(self.ref))
        self.assertEqual(movies.collection(self.root), [self.ref])
        self.path.unlink()
        with self.assertRaisesRegex(ValueError, 'missing'):
            movies.collection(self.root)

    def test_real_runner_contract_with_synthetic_adapter(self):
        output = self.root / 'run'
        movie = self.root / self.ref['movie']
        with self.assertRaises(FileNotFoundError):
            movies.run_case(self.ref, self.root, output, self.root)
        with zipfile.ZipFile(movie, 'w') as archive:
            archive.writestr('Input Log.txt', '[Input]\n|a|\n|b|\n[/Input]')
        self.ref['movieSha256'] = movies.hashlib.sha256(movie.read_bytes()).hexdigest()
        with self.assertRaisesRegex(ValueError, 'adapter'):
            movies.run_case(self.ref, self.root, output, self.root)
        adapter = self.root / 'tools/parity/run_x1_full_scene.py'
        adapter.parent.mkdir(parents=True)
        payload = '\n'.join(map(json.dumps, self.rows))
        adapter.write_text("import sys, os, pathlib\nassert os.environ['XSHARP_MUTE_AUDIO']=='1'\n"
                           f"pathlib.Path(sys.argv[-1]).write_text({payload!r})")
        movies.run_case(self.ref, self.root, output, self.root)
        movie.write_bytes(b'changed')
        with self.assertRaisesRegex(ValueError, 'Wrong movie'):
            movies.run_case(self.ref, self.root, output, self.root)
