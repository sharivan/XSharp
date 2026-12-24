import json
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch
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
        self.rows = [dict(frame=i, complete=True, assisted=False, unmapped=[],
                          player=dict(position=[100+i, 0], state={'action': 0}),
                          entities={'slot42': dict(position=[22, 8], state={'visible': False, 'timer': 4})},
                          camera=dict(position=[0, 0], state=2, bounds=[0, 1], requestedBounds=[0, 20],
                                      target='player', transition=2),
                          other=dict(rng=99)) for i in range(3)]
        self.ref = dict(movie='sample.bk2', movieSha256='a' * 64, game='x1', inputs=2, complete=True, assisted=False,
                        fullSceneParityPassed=True, unmapped=[], frames=[
                            dict(frame=i, complete=True, assisted=False, unmapped=[],
                                 **{key: movies.digest(row[key]) for key in movies.DOMAINS})
                            for i, row in enumerate(self.rows)])
        # Independent of the compared entity objects, including when their digests are refreshed.
        self.inventory = dict(game='x1', movieSha256=self.ref['movieSha256'], inputs=2,
                              frames=[dict(frame=i, entities=['slot42']) for i in range(3)])
        self.pin_inventory()

    def pin_inventory(self):
        self.inventory_path = self.root / 'docs/parity/entity-inventories' / (self.ref['movieSha256'] + '.json')
        self.inventory_path.parent.mkdir(exist_ok=True)
        self.inventory_path.write_text(json.dumps(self.inventory), encoding='utf-8')
        self.ref['entityInventorySha256'] = movies.digest(self.inventory)

    def verify(self):
        movies.verify(self.ref, iter(map(json.dumps, self.rows)), self.root)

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

    def test_omitted_invisible_entity_even_with_matching_digest(self):
        for i in range(3):
            with self.subTest(frame=i), patch.dict(self.rows[i], entities={}), \
                    patch.dict(self.ref['frames'][i], entities=movies.digest({})):
                with self.assertRaisesRegex(ValueError, f'Frame {i}.*entities.*slot42'):
                    self.verify()

    def test_empty_invisible_entity_data_even_with_matching_digest(self):
        entities = self.rows[1]['entities']
        for field, empty in [('position', []), ('state', {}), ('state', '  \t'), ('position', None)]:
            with self.subTest(field=field, value=empty), patch.dict(entities['slot42'], {field: empty}):
                self.ref['frames'][1]['entities'] = movies.digest(entities)
                with self.assertRaisesRegex(ValueError, 'Frame 1.*slot42'):
                    self.verify()

    def test_zero_is_a_valid_state(self):
        entities = self.rows[1]['entities']
        entities['slot42']['state'] = 0
        self.ref['frames'][1]['entities'] = movies.digest(entities)
        self.verify()

    def test_spawn_and_removal_of_logical_entity(self):
        for i in (0, 2):
            self.rows[i]['entities'] = {}
            self.ref['frames'][i]['entities'] = movies.digest({})
            self.inventory['frames'][i]['entities'] = []
        self.pin_inventory()
        self.verify()
        self.rows[2]['entities'] = self.rows[1]['entities']
        self.ref['frames'][2]['entities'] = movies.digest(self.rows[2]['entities'])
        with self.assertRaisesRegex(ValueError, 'Frame 2.*entities.*slot42'):
            self.verify()

    def test_every_frame_requires_mapping_and_unassisted_completion_on_both_sides(self):
        for side, rows in [('original', self.ref['frames']), ('engine', self.rows)]:
            for i, row in enumerate(rows):
                for field, invalid in [('unmapped', ['slot43']), ('assisted', True), ('complete', False)]:
                    with self.subTest(side=side, frame=i, field=field), patch.dict(row):
                        row.pop(field)
                        with self.assertRaisesRegex(ValueError, f'Frame {i}.*{side}'):
                            self.verify()
                        row[field] = invalid
                        with self.assertRaisesRegex(ValueError, f'Frame {i}.*{side}'):
                            self.verify()

    def test_inventory_required_and_pinned(self):
        with patch.dict(self.ref):
            del self.ref['entityInventorySha256']
            with self.assertRaisesRegex(ValueError, 'inventory'):
                self.verify()
        self.inventory['frames'][1]['entities'] = []
        self.inventory_path.write_text(json.dumps(self.inventory), encoding='utf-8')
        with self.assertRaisesRegex(ValueError, 'inventory.*digest'):
            self.verify()
        self.inventory_path.unlink()
        with self.assertRaises(FileNotFoundError):
            self.verify()

    def test_duplicate_fields_cannot_hide_an_actor_or_mapping_failure(self):
        rows = list(map(json.dumps, self.rows))
        rows[0] = rows[0].replace('"slot42":', '"slot42": null, "slot42":')
        with self.assertRaisesRegex(ValueError, 'Duplicate.*slot42'):
            movies.verify(self.ref, iter(rows), self.root)

        self.registry.write_text(json.dumps(dict(references=['docs/parity/test/scene.json'])))
        self.path.write_text(json.dumps(self.ref).replace('"unmapped":', '"unmapped": ["slot43"], "unmapped":'))
        with self.assertRaisesRegex(ValueError, 'Duplicate.*unmapped'):
            movies.collection(self.root)

        data = json.dumps(self.inventory).replace('"entities":', '"entities": ["slot43"], "entities":')
        self.inventory_path.write_text(data, encoding='utf-8')
        with self.assertRaisesRegex(ValueError, 'Duplicate.*entities'):
            self.verify()

    def test_reject_inventory_for_another_movie_or_incomplete_frame_sequence(self):
        for field, invalid in [('game', 'x2'), ('movieSha256', 'b' * 64), ('inputs', 3),
                               ('frames', self.inventory['frames'][1:])]:
            with self.subTest(field=field), patch.dict(self.inventory, {field: invalid}):
                self.pin_inventory()
                with self.assertRaisesRegex(ValueError, 'inventory'):
                    self.verify()
        for invalid in (dict(frame=2), dict(entities=['slot42', 'slot42']),
                        dict(entities=['']), dict(entities='slot42')):
            with self.subTest(invalid=invalid), patch.dict(self.inventory['frames'][1], invalid):
                self.pin_inventory()
                with self.assertRaisesRegex(ValueError, 'Frame 1.*inventory'):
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

    def write_movie(self, *inputs, newline='\n'):
        movie = self.root / self.ref['movie']
        with zipfile.ZipFile(movie, 'w') as archive:
            archive.writestr('Input Log.txt', newline.join(('[Input]', *inputs, '[/Input]')))
        self.ref['movieSha256'] = movies.hashlib.sha256(movie.read_bytes()).hexdigest()
        self.inventory['movieSha256'] = self.ref['movieSha256']
        self.pin_inventory()
        return movie

    def install_synthetic_adapter(self):
        adapter = self.root / 'tools/parity/run_x1_full_scene.py'
        adapter.parent.mkdir(parents=True)
        payload = '\n'.join(map(json.dumps, self.rows))
        adapter.write_text("import sys, os, pathlib\nassert os.environ['XSHARP_MUTE_AUDIO']=='1'\n"
                           f"pathlib.Path(sys.argv[-1]).write_text({payload!r})")

    def test_indented_input_cannot_hide_a_missing_frame(self):
        # Bk2MovieFile.ReadInput trims each line and sees three inputs.
        # The reference, inventory and replay all cover only two.
        self.write_movie('|..|............|', ' \t|..|...R........|', '|..|............|')
        self.install_synthetic_adapter()
        with self.assertRaisesRegex(ValueError, 'Wrong input count'):
            movies.run_case(self.ref, self.root, self.root / 'run', self.root)

    def test_complete_replay_accepts_indented_inputs(self):
        self.install_synthetic_adapter()
        for i, (prefix, newline) in enumerate((('', '\n'), (' ', '\r\n'), ('\t', '\r'), ('\u2002', '\n'))):
            with self.subTest(prefix=prefix, newline=newline):
                self.write_movie('|..|............|', prefix + '|..|...R........|', newline=newline)
                movies.run_case(self.ref, self.root, self.root / f'run-{i}', self.root)

    def test_real_runner_contract_with_synthetic_adapter(self):
        output = self.root / 'run'
        with self.assertRaises(FileNotFoundError):
            movies.run_case(self.ref, self.root, output, self.root)
        movie = self.write_movie('|a|', '|b|')
        with self.assertRaisesRegex(ValueError, 'adapter'):
            movies.run_case(self.ref, self.root, output, self.root)
        self.install_synthetic_adapter()
        movies.run_case(self.ref, self.root, output, self.root)
        movie.write_bytes(b'changed')
        with self.assertRaisesRegex(ValueError, 'Wrong movie'):
            movies.run_case(self.ref, self.root, output, self.root)
