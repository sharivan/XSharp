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
                          player=dict(position=[(100 << 16) + i, 0], velocity=[1, 0], state={'action': 0},
                                      visible=True, timers={'stun': 0}, health=16,
                                      animation=dict(sequence='Stand', frame=1, timer=3 - i)),
                          entities={'slot42': dict(position=[22, 8], velocity=[0, 0], state={'timer': 4},
                                                   visible=False, timers={'life': 4}, health=0,
                                                   animation=dict(sequence=0, frame=0, timer=0))},
                          layers=dict(stack=['BG1.low', 'OBJ2', 'BG1.high', 'OBJ3'],
                                      backgrounds={'BG1': 'a' * 64},
                                      player=[dict(plane='OBJ2', order=5), dict(plane='OBJ2', order=7)],
                                      entities={'slot42': []}),
                          camera=dict(position=[0, 0], state=2, bounds=[0, 1, 2, 3], requestedBounds=[0, 20, 30, 40],
                                      target='player', transition=2),
                          other=dict(rng=99, timing={'clock': i}, level=0, triggers=[])) for i in range(3)]
        self.ref = dict(movie='sample.bk2', movieSha256='a' * 64, game='x1', inputs=2, complete=True, assisted=False,
                        romSha1='C65216760BA99178100A10D98457CF11496C2097', core='BSNESv115+', originalSha256='b' * 64,
                        fullSceneParityPassed=True, unmapped=[], frames=[
                            dict(frame=i, complete=True, assisted=False, unmapped=[],
                                 **{key: movies.digest(row[key]) for key in movies.DOMAINS})
                            for i, row in enumerate(self.rows)])
        # Independent of the compared entity objects, including when their digests are refreshed.
        self.inventory = dict(game='x1', movieSha256=self.ref['movieSha256'], inputs=2,
                              frames=[dict(frame=i, entities=['slot42'], planes=row['layers']['stack'][:])
                                      for i, row in enumerate(self.rows)])
        self.pin_inventory()

    def pin_inventory(self):
        self.inventory_path = self.root / 'docs/parity/entity-inventories' / (self.ref['movieSha256'] + '.json')
        self.inventory_path.parent.mkdir(exist_ok=True)
        self.inventory_path.write_text(json.dumps(self.inventory), encoding='utf-8')
        self.ref['entityInventorySha256'] = movies.digest(self.inventory)

    def verify(self):
        movies.verify(self.ref, iter(map(json.dumps, self.rows)), self.root)

    def check_invalid_observation(self, domain, obj, key, invalid, reason):
        # Recompute the reference digest after dropping a field on both sides.
        # A successful hash comparison alone must never qualify these states.
        row = self.rows[1]
        with patch.dict(obj), patch.dict(self.ref['frames'][1]):
            if invalid is None:
                del obj[key]
            else:
                obj[key] = invalid
            self.ref['frames'][1][domain] = movies.digest(row[domain])
            with self.assertRaisesRegex(ValueError, 'Frame 1.*' + reason):
                self.verify()

    def test_exact_actor_fields_required_even_if_both_exporters_omit_them(self):
        for domain, actor in (('player', self.rows[1]['player']), ('entities', self.rows[1]['entities']['slot42'])):
            for key, invalid in [('position', False), ('position', [2]), ('position', [0, True]),
                                 ('position', [1.5, 0]), ('velocity', None), ('velocity', [0, '0']),
                                 ('state', False), ('state', {'timer': 1.25}), ('state', {'action': {}}),
                                 ('visible', 0), ('health', None), ('health', 'none'),
                                 ('timers', None), ('timers', 'none'), ('timers', {'life': True}),
                                 ('animation', None), ('animation', 'none')]:
                with self.subTest(domain=domain, key=key, value=invalid):
                    self.check_invalid_observation(domain, actor, key, invalid, key)
            for key, invalid in [('sequence', None), ('sequence', ''), ('frame', None),
                                 ('frame', '0'), ('timer', None), ('timer', False)]:
                with self.subTest(domain=domain, key=key, value=invalid):
                    self.check_invalid_observation(domain, actor['animation'], key, invalid, 'animation')

    def test_animation_cell_and_clock_are_independent_at_frame_zero_and_after_inputs(self):
        for n, row in enumerate(self.rows):
            for domain, actor in (('player', row['player']), ('entities', row['entities']['slot42'])):
                for key in ('sequence', 'frame', 'timer'):
                    with self.subTest(domain=domain, frame=n, field=key), patch.dict(actor['animation'], {key: 99}):
                        with self.assertRaisesRegex(ValueError, f'Frame {n}.*{domain} mismatch'):
                            self.verify()
            with patch.dict(row['player'], position=[row['player']['position'][0] + 1, 0]):
                with self.assertRaisesRegex(ValueError, f'Frame {n}.*player mismatch'):
                    self.verify()

    def test_empty_camera_and_global_fields_cannot_qualify(self):
        for key, invalid in [('position', [0, 0.0]), ('state', {}), ('bounds', []), ('bounds', [0, 1]),
                             ('requestedBounds', [0, False, 0, 0]), ('target', ' '), ('transition', {})]:
            with self.subTest(camera=key, value=invalid):
                self.check_invalid_observation('camera', self.rows[1]['camera'], key, invalid, 'camera')
        for key, invalid in [('rng', True), ('timing', None), ('timing', 'none'), ('timing', {'clock': 1.0}),
                             ('level', ''), ('triggers', None)]:
            with self.subTest(other=key, value=invalid):
                self.check_invalid_observation('other', self.rows[1]['other'], key, invalid, 'other')

    def test_logical_controller_requires_pinned_absence_and_real_state(self):
        actor = self.rows[1]['entities']['slot42']
        actor.update(position='none', velocity='none', animation='none', health='none')
        self.ref['frames'][1]['entities'] = movies.digest(self.rows[1]['entities'])
        with self.assertRaisesRegex(ValueError, 'slot42'):
            self.verify()
        census = self.inventory['frames'][1]
        census.update(nonSpatial=['slot42'], nonAnimated=['slot42'], noHealth=['slot42'])
        self.pin_inventory()
        self.verify()
        self.check_invalid_observation('entities', actor, 'state', {}, 'slot42')
        self.check_invalid_observation('entities', actor, 'timers', None, 'slot42')
        self.check_invalid_observation('entities', actor, 'visible', True, 'slot42')
        with patch.dict(census, noTimers=['slot42']), patch.dict(actor, timers='none'), \
                patch.dict(self.ref['frames'][1], entities=movies.digest(self.rows[1]['entities'])):
            self.pin_inventory()
            self.verify()
        for invalid in (['slot42', 'slot42'], ['missing'], 'slot42'):
            with self.subTest(value=invalid), patch.dict(census, nonSpatial=invalid):
                self.pin_inventory()
                with self.assertRaisesRegex(ValueError, 'inventory'):
                    self.verify()

    def test_malformed_metadata_rejected_before_inventory_lookup(self):
        for invalid in (dict(movieSha256='../file'), dict(inputs=2.0), dict(movie='../sample.bk2'),
                        dict(complete=False), dict(assisted=True), dict(unmapped=['state'])):
            with self.subTest(invalid=invalid), patch.dict(self.ref, invalid):
                with self.assertRaises(ValueError):
                    self.verify()

    def test_field_hook_keeps_order_and_rejects_the_first_nested_duplicate(self):
        def decode(text):
            return json.loads(text, object_pairs_hook=movies.unique_fields)

        row = decode('{"z": {"b": null, "a": 1}, "x": [{"a": []}], "y": {}}')
        self.assertEqual(list(row), ['z', 'x', 'y'])
        self.assertEqual(list(row['z'].items()), [('b', None), ('a', 1)])
        self.assertEqual(row['x'], [dict(a=[])])
        self.assertEqual(row['y'], {})
        with self.assertRaisesRegex(ValueError, '^Duplicate JSON field: x$'):
            decode(r'{"entities":[{"a":1,"x":null,"\u0078":null,"a":1}]}')
        with self.assertRaisesRegex(ValueError, '^Duplicate JSON field: z$'):
            movies.unique_fields(iter([('z', 2), ('z', 2)]))

    def test_duplicate_json_key_cannot_hide_an_unregistered_success(self):
        self.path.write_text('{"nested":{"fullSceneParityPassed":true},"nested":{}}')
        with self.assertRaisesRegex(ValueError, 'Duplicate|Unregistered'):
            movies.collection(self.root)

    def test_uncompared_top_level_state_is_not_silently_dropped(self):
        for rows in (self.rows, self.ref['frames']):
            with patch.dict(rows[1], externalClock=True):
                with self.assertRaisesRegex(ValueError, 'Frame 1.*externalClock'):
                    self.verify()

    def test_duplicate_registered_movie_cannot_inflate_coverage(self):
        self.path.write_text(json.dumps(self.ref))
        self.path.with_name('second.json').write_text(json.dumps(dict(self.ref, movie='second.bk2')))
        paths = ['docs/parity/test/scene.json', 'docs/parity/test/second.json']
        self.registry.write_text(json.dumps(dict(references=paths)))
        with self.assertRaisesRegex(ValueError, 'Duplicate certified movie'):
            movies.collection(self.root)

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

    def test_layer_only_changes_fail_at_frame_zero_and_each_input(self):
        self.assertIn('layers', movies.DOMAINS)
        for i, row in enumerate(self.rows):
            layers = row['layers']
            for obj, key, value in ((layers['player'][0], 'plane', 'OBJ3'),
                                    (layers['player'][1], 'order', 25),
                                    (layers['backgrounds'], 'BG1', 'e' * 64),
                                    (layers, 'stack', layers['stack'][::-1])):
                with self.subTest(frame=i, key=key), patch.dict(obj, {key: value}):
                    with self.assertRaisesRegex(ValueError, f'Frame {i}.*layers mismatch'):
                        self.verify()

    def test_layer_census_and_piece_validation_survive_shared_exporter_omissions(self):
        layers = self.rows[1]['layers']
        for obj, key, invalid in ((layers, 'stack', ['OBJ2']), (layers, 'stack', ['OBJ2', 'OBJ2']),
                                  (layers, 'backgrounds', {}), (layers['backgrounds'], 'BG1', '0'),
                                  (layers, 'player', []), (layers['player'][0], 'order', True),
                                  (layers['player'][0], 'plane', 'OBJ1'), (layers, 'entities', {}),
                                  (layers['entities'], 'slot42', 'none')):
            with self.subTest(key=key, invalid=invalid):
                self.check_invalid_observation('layers', obj, key, invalid, 'layers')
        self.inventory['frames'][1]['planes'].append('BG2.low')
        self.pin_inventory()
        with self.assertRaisesRegex(ValueError, 'Frame 1.*layers'):
            self.verify()

    def test_legacy_scene_without_layers_cannot_be_certified(self):
        self.rows[0].pop('layers')
        self.ref['frames'][0].pop('layers', None)
        with self.assertRaisesRegex(ValueError, 'Frame 0.*layers'):
            self.verify()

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
            self.rows[i]['layers']['entities'] = {}
            self.ref['frames'][i]['layers'] = movies.digest(self.rows[i]['layers'])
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
            archive.writestr('Header.txt', 'Platform SNES\nCore BSNESv115+\nemuVersion Version 2.11\n'
                                           'SHA1 C65216760BA99178100A10D98457CF11496C2097\n')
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
                           "assert len(sys.argv)==5 and sys.argv[1::2]==['--movie', '--output']\n"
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
        movie = self.write_movie('|..|............|', '|..|...R........|')
        with self.assertRaisesRegex(ValueError, 'adapter'):
            movies.run_case(self.ref, self.root, output, self.root)
        self.install_synthetic_adapter()
        movies.run_case(self.ref, self.root, output, self.root)
        movie.write_bytes(b'changed')
        with self.assertRaisesRegex(ValueError, 'Wrong movie'):
            movies.run_case(self.ref, self.root, output, self.root)

    def test_bk2_header_must_match_the_reviewed_game_revision_and_core(self):
        self.write_movie('|..|............|', '|..|...R........|')
        for invalid in (dict(game='x2'), dict(romSha1='449A00631208FBCC8D58209E66D0D488674B7FB1'),
                        dict(core='Snes9x')):
            with self.subTest(invalid=invalid), patch.dict(self.ref, invalid):
                with self.assertRaisesRegex(ValueError, 'BK2'):
                    movies.run_case(self.ref, self.root, self.root / 'run', self.root)

    def review_capture(self, rows, *, pin=True, metadata=None):
        original = self.root / 'original.jsonl'
        original.write_text('\n'.join(map(json.dumps, rows)), encoding='utf-8')
        manifest = {k: v for k, v in self.ref.items() if k not in ('frames', 'fullSceneParityPassed')}
        if pin:
            manifest['originalSha256'] = movies.hashlib.sha256(original.read_bytes()).hexdigest()
        manifest.update(metadata or {})
        path = self.root / 'review.json'
        path.write_text(json.dumps(manifest), encoding='utf-8')
        return movies.review_case(path, original, self.root, self.root / 'review-run', self.root)

    def test_reviewed_original_uses_real_runner_and_never_registers_automatically(self):
        self.write_movie('|..|............|', '|..|...R........|')
        with self.assertRaisesRegex(ValueError, 'adapter'):
            self.review_capture(self.rows)
        self.install_synthetic_adapter()
        report = self.review_capture(self.rows)
        self.assertIs(report['fullSceneParityPassed'], True)
        self.assertEqual(self.ref['frames'], report['frames'])
        self.assertEqual(movies.collection(self.root), [])
        movies.run_case(report, self.root, self.root / 'rerun', self.root)

    def test_reject_unpinned_gapped_assisted_or_unsourced_originals(self):
        self.write_movie('|..|............|', '|..|...R........|')
        with self.assertRaisesRegex(ValueError, 'digest'):
            self.review_capture(self.rows, pin=False)
        for invalid in (dict(frames=self.ref['frames']), dict(fullSceneParityPassed=True),
                        dict(fullSceneParityPassed=False), dict(externalClock=True)):
            with self.assertRaisesRegex(ValueError, 'review'):
                self.review_capture(self.rows, metadata=invalid)
        for incomplete in (self.rows[1:], self.rows[:-1], self.rows + self.rows[:1],
                           [dict(self.rows[0], assisted=True), *self.rows[1:]],
                           [dict(self.rows[0], entities={}), *self.rows[1:]],
                           [dict(self.rows[0], player=dict(self.rows[0]['player'], animation={})), *self.rows[1:]]):
            with self.subTest(length=len(incomplete)), self.assertRaisesRegex(ValueError, 'original'):
                self.review_capture(incomplete)

    def test_original_and_engine_must_match_before_returning_positive_report(self):
        self.write_movie('|..|............|', '|..|...R........|')
        self.install_synthetic_adapter()
        self.rows[0]['player']['animation']['timer'] += 1
        with self.assertRaisesRegex(ValueError, 'Frame 0.*player mismatch'):
            self.review_capture(self.rows)
        self.assertEqual(movies.collection(self.root), [])
