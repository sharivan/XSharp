"""Coverage is a join on the original file digest, never a parity verdict."""
from copy import deepcopy
import json
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest
from zipfile import ZipFile

import movie_coverage as coverage


class MovieCoverageTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.sources = coverage.sources()
        cls.snapshot = json.loads((coverage.ROOT / 'docs/parity/movie-coverage.json').read_bytes())

    def test_offline_snapshot_and_links(self):
        # Re-project retained receipts without requiring anyone's private files.
        # Only --check with the actual directory independently re-reads the BK2s.
        ids = [{k: row[k] for k in coverage.IDENTITY} for row in self.snapshot['movies']]
        actual = coverage.project(ids, self.sources, coverage.registrations())
        self.assertEqual(actual, self.snapshot)
        self.assertEqual((39, 82987, 83026), (actual['movieCount'], actual['inputs'], actual['statesIncludingStarts']))
        self.assertEqual({'x1': 22, 'x2': 11, 'x3': 6}, actual['byGame'])
        self.assertEqual(coverage.markdown(actual),
                         (coverage.ROOT / 'docs/parity/movie-coverage.md').read_text(encoding='utf-8'))
        self.assertEqual(len(ids), len({item['movieSha256'] for item in ids}))
        self.assertEqual(set(self.sources) - {row['movieSha256'] for row in ids}, set())

    def test_unknown_name_and_identity_do_not_share_evidence(self):
        row = self.snapshot['movies'][0]
        original = {k: row[k] for k in coverage.IDENTITY}
        same_name = dict(original, movieSha256='0' * 64)
        renamed = dict(original, movie='renamed.bk2')
        rows = coverage.project([same_name, renamed], self.sources, {})['movies']
        by_hash = {r['movieSha256']: r for r in rows}
        self.assertEqual('input', by_hash[same_name['movieSha256']]['coverage'])
        self.assertIsNone(by_hash[same_name['movieSha256']]['native'])
        self.assertEqual(row['native'], by_hash[original['movieSha256']]['native'])
        with self.assertRaises(ValueError):
            coverage.project([original, renamed], self.sources, {})

    def test_bad_boundaries_or_conflicting_metadata_fail(self):
        row = next(r for r in self.snapshot['movies'] if r['native'])
        original = {k: row[k] for k in coverage.IDENTITY}
        for change in [dict(inputs=row['inputs'] - 1), dict(game='x9'), dict(romSha1='F' * 40),
                       dict(core='other')]:
            with self.subTest(change=change), self.assertRaises(ValueError):
                coverage.project([dict(original, **change)], self.sources, {})
        receipt = deepcopy(self.sources[original['movieSha256']])
        receipt['native']['lastFrame'] += 1
        with self.assertRaises(ValueError):
            coverage.project([original], {original['movieSha256']: receipt}, {})

    def test_distinguishes_scopes(self):
        rows = {r['movie']: r for r in self.snapshot['movies']}
        self.assertEqual('events', rows['Penguin Stage.bk2']['native']['kind'])
        self.assertEqual('input', rows['Chop Register Floor Travel With CSG.bk2']['coverage'])
        self.assertEqual('component', rows['Frost Shield.bk2']['coverage'])
        self.assertEqual(1, rows['Basic Movements.bk2']['native']['firstFrame'])
        self.assertEqual(3147, rows['Penguin Fight.bk2']['managed'][0]['lastFrame'])
        self.assertEqual('assisted', rows['Penguin Fight.bk2']['coverage'])
        self.assertEqual('uncorrected', rows['Iceless.bk2']['coverage'])
        self.assertEqual(906, rows['Gator Capsule.bk2']['managed'][0]['firstFrame'])
        gap = rows['Gap Jumps.bk2']['managed']
        self.assertEqual([('uncorrected', 2185), ('assisted', None)],
                         [(run['kind'], run['firstMotionDifference']) for run in gap])
        self.assertEqual(2921, rows['X1 Intro Stage (Vile).bk2']['managed'][0]['exactMotionCameraHp'])

    def test_registry_links_do_not_turn_into_replay_passes(self):
        row = self.snapshot['movies'][0]
        identity = {k: row[k] for k in coverage.IDENTITY}
        key = identity['movieSha256']
        with TemporaryDirectory() as d:
            root = Path(d)
            registry = root / coverage.REGISTRY
            registry.parent.mkdir(parents=True)
            path = 'docs/scene.json'
            registry.write_text(json.dumps(dict(references=[path])), encoding='utf-8')
            report = dict(game=row['game'], movie=row['movie'], movieSha256=key, inputs=row['inputs'],
                          fullSceneParityPassed=True, complete=True, assisted=False, unmapped=[])
            (root / path).write_text(json.dumps(report), encoding='utf-8')
            refs = coverage.registrations(root)
            result = coverage.project([identity], {}, refs)
            self.assertEqual(1, result['registered'])
            self.assertEqual(path, result['movies'][0]['registration'])
            self.assertEqual({'input': 1}, result['byCoverage'])
            with self.assertRaisesRegex(ValueError, 'Registry identity'):
                coverage.project([dict(identity, inputs=2)], {}, refs)
            (root / path).write_text(json.dumps(dict(report, assisted=True)), encoding='utf-8')
            with self.assertRaises(ValueError):
                coverage.registrations(root)

    def test_external_corpus_counts_and_privacy(self):
        with TemporaryDirectory() as d:
            folder = Path(d)
            with self.assertRaisesRegex(ValueError, 'No BK2'):
                coverage.inventory(folder)
            with ZipFile(folder / 'sample.BK2', 'w') as movie:
                movie.writestr('Header.txt', 'Platform SNES\nCore BSNESv115+\nemuVersion Version 2.11\n'
                               'SHA1 C65216760BA99178100A10D98457CF11496C2097\nAuthor PRIVATE')
                movie.writestr('Input Log.txt', '|SECRET|\n |SECRET|\n')
            report = coverage.inventory(folder)
            self.assertEqual(2, report['inputs'])
            self.assertEqual(3, report['statesIncludingStarts'])
            self.assertEqual({'input': 1}, report['byCoverage'])
            rendered = json.dumps(report) + coverage.markdown(report)
            for private in [folder.name, 'Author', 'PRIVATE', 'SECRET']:
                self.assertNotIn(private, rendered)


if __name__ == '__main__':
    unittest.main()
