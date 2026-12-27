"""Synthetic movie controls and published low-WRAM receipt checks, without emulation."""
from contextlib import redirect_stdout
from hashlib import sha256
import io
import json
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest
from zipfile import ZipFile

import movie_wram_receipts as wram


class WramReceiptTests(unittest.TestCase):
    def setUp(self):
        tmp = TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.root = Path(tmp.name)
        self.movies = self.root / 'movies'
        self.movies.mkdir()
        self.movie = self.movies / 'Private title.bk2'
        self.folder = self.root / 'private user' / 'unrelated folder'
        self.folder.mkdir(parents=True)
        self.meta = self.folder / 'metadata.json'
        self.csv = self.folder / 'frames.csv'
        self.ram = self.folder / 'scene-memory.bin'
        self.output = self.root / 'public.json'
        self.docs = self.root / 'docs/parity'
        (self.docs / 'cloud-reviews').mkdir(parents=True)
        (self.docs / 'cloud-reviews/linux-wram.json').write_text('{"recordings":[]}')
        rom = '637079014421563283CDED6AEAA0604597B2E33C'
        header = dict(Platform='SNES', SHA1=rom, Core='BSNESv115+', emuVersion='Version 2.11',
                      StartsFromSavestate='False', Author='PRIVATE')
        with ZipFile(self.movie, 'w') as z:
            z.writestr('Header.txt', ''.join(f'{k} {v}\n' for k, v in header.items()))
            z.writestr('Input Log.txt', '|SECRET|\n|SECRET|\n')
        self.identity = dict(wram.inspect_movie(self.movie), native=None)
        self.key = self.identity['movieSha256']
        (self.docs / 'movie-coverage.json').write_text(json.dumps(dict(movieCount=1, movies=[self.identity])))
        self.lines = ['frame,lag,stage,mode,mode_substate,x,y,vx,vy,gravity,state,substate,health,camera_x,camera_y']
        self.scene = bytearray()
        for i in range(3):
            data = bytearray(8192)
            data[0x1FAD:0x1FAF] = bytes([7, 4])
            data[0x9F2:0x9F4] = b'\xff\xff'
            data[0x9DC] = i
            self.scene.extend(data)
            self.lines.append(f'{i},0,7,0,0,{i},0,-1,0,0,0,0,0,0,0')
        memory = dict(file=self.ram.name, layout='x2-usa-low-wram-v1', frame_count=3,
                      bytes_per_frame=8192, first_frame=0, first_address=0, domain='WRAM')
        self.metadata = dict(header=header, input_frames=2, first_captured_frame=0, movie_sha256=self.key,
                             rom_sha1=rom, scene_memory=memory, movie='Private title.bk2', arbitrary='PRIVATE')
        self.save()

    def save(self):
        self.csv.write_bytes(('\r\n'.join(self.lines) + '\r\n').encode())
        self.ram.write_bytes(self.scene)
        self.metadata['scene_memory']['sha256'] = sha256(self.scene).hexdigest()
        self.metadata['trace_sha256'] = sha256(self.csv.read_bytes()).hexdigest()
        self.meta.write_text(json.dumps(self.metadata))

    def run_cli(self, *options, single=False):
        arg = ['--movie', str(self.movie)] if single else ['--movies', str(self.movies)]
        with redirect_stdout(io.StringIO()):
            wram.main([*arg, '--captures', str(self.folder.parent), '--output', str(self.output), *options],
                      root=self.root)

    def test_order_independent_identity_and_private_data(self):
        self.run_cli()
        text = self.output.read_text()
        for private in ('Private title', 'SECRET', 'PRIVATE', 'Author', 'private user', 'unrelated folder'):
            self.assertNotIn(private, text)
        actual = json.loads(text)
        self.assertEqual(3, actual['statesIncludingStarts'])
        self.assertFalse(actual['movies'][0]['startsFromSavestate'])
        self.movie = self.movie.rename(self.movies / 'different name.BK2')
        self.run_cli('--check')
        self.run_cli('--check', single=True)
        self.assertEqual(text, self.output.read_text())
        self.output.write_text(text + '\n')
        with self.assertRaises(ValueError):
            self.run_cli('--check')

    def test_missing_or_ambiguous_capture_and_movie(self):
        other = self.folder.parent / 'other'
        other.mkdir()
        (other / 'metadata.json').write_bytes(self.meta.read_bytes())
        with self.assertRaisesRegex(ValueError, 'Duplicate'):
            self.run_cli()
        (other / 'metadata.json').unlink()
        (self.movies / 'copy.bk2').write_bytes(self.movie.read_bytes())
        with self.assertRaisesRegex(ValueError, 'Duplicate'):
            self.run_cli()
        (self.movies / 'copy.bk2').unlink()
        self.metadata['movie_sha256'] = '0' * 64
        self.save()
        with self.assertRaises(ValueError):
            self.run_cli()

    def test_frame_zero_length_order_and_labels_even_when_rehashed(self):
        for index, change in [(1, '1,0,7'), (2, '1,2,7'), (3, '2,0,4')]:
            with self.subTest(change=change), self.assertRaises(ValueError):
                old = self.lines[index]
                self.lines[index] = change + old[5:]
                self.save()
                self.run_cli()
            self.lines[index] = old
        self.scene = self.scene[:-1]
        self.save()
        with self.assertRaises(ValueError):
            self.run_cli()

    def test_check_rejects_unlabelled_byte_and_lag_changes_after_rehash(self):
        self.run_cli()
        for offset in (0, len(self.scene) - 1):
            self.scene[offset] ^= 1
            self.save()
            with self.subTest(offset=offset), self.assertRaises(ValueError):
                self.run_cli('--check', single=True)
            self.scene[offset] ^= 1
        self.lines[-1] = self.lines[-1].replace('2,0,7', '2,1,7')
        self.save()
        with self.assertRaises(ValueError):
            self.run_cli('--check')

    def test_capture_digests_and_payload_boundaries(self):
        self.scene[-1] ^= 1
        self.ram.write_bytes(self.scene)
        with self.assertRaisesRegex(ValueError, 'WRAM digest'):
            self.run_cli()
        self.scene.extend(b'\0')
        self.save()
        with self.assertRaisesRegex(ValueError, 'Trailing'):
            self.run_cli()
        self.csv.write_bytes(self.csv.read_bytes() + b'\n')
        with self.assertRaisesRegex(ValueError, 'CSV digest'):
            self.run_cli()

    def test_same_filename_different_archive_cannot_claim_the_old_receipt(self):
        with ZipFile(self.movie, 'a') as z:
            z.writestr('Comment.txt', 'changed')
        with self.assertRaisesRegex(ValueError, 'Unknown BK2'):
            self.run_cli()

    def test_conflicting_metadata(self):
        for obj, key, bad in [(self.metadata, 'rom_sha1', '0' * 40), (self.metadata, 'first_captured_frame', 1),
                              (self.metadata['header'], 'Core', 'Snes9x'),
                              (self.metadata['header'], 'StartsFromSavestate', 'True'),
                              (self.metadata['scene_memory'], 'first_frame', False),
                              (self.metadata['scene_memory'], 'frame_count', 2),
                              (self.metadata['scene_memory'], 'first_address', 1),
                              (self.metadata['scene_memory'], 'bytes_per_frame', 8191),
                              (self.metadata['scene_memory'], 'domain', 'CGRAM'),
                              (self.metadata['scene_memory'], 'file', '../other.bin')]:
            old = obj[key]
            obj[key] = bad
            self.save()
            with self.subTest(key=key), self.assertRaises(ValueError):
                self.run_cli()
            obj[key] = old

    def test_earlier_linux_receipt_cannot_be_replaced_by_rehashing(self):
        record = dict(movieSha256=self.key, lowWramSha256=sha256(self.scene).hexdigest(),
                      traceLfSha256=sha256(self.csv.read_bytes().replace(b'\r\n', b'\n')).hexdigest())
        (self.docs / 'cloud-reviews/linux-wram.json').write_text(json.dumps(dict(recordings=[record])))
        self.run_cli()
        self.scene[-1] ^= 1
        self.save()
        with self.assertRaisesRegex(ValueError, 'Linux'):
            self.run_cli()
        self.scene[-1] ^= 1
        self.lines[1] = self.lines[1].replace('0,0,7', '0,1,7')
        self.save()
        with self.assertRaisesRegex(ValueError, 'Linux'):
            self.run_cli()

    def test_explicit_wrong_recording_cannot_fall_back_to_retained_data(self):
        # Retain a synthetic pair, then present the correct BK2 with another capture.
        self.run_cli()
        retained = self.root / 'retained'
        self.folder.rename(retained)
        self.folder.mkdir()
        self.identity['native'] = dict(retained=True, receipt='retained/metadata.json')
        (self.docs / 'movie-coverage.json').write_text(json.dumps(dict(movieCount=1, movies=[self.identity])))
        self.metadata['movie_sha256'] = '0' * 64
        self.save()
        with self.assertRaisesRegex(ValueError, 'Missing capture'):
            self.run_cli('--check', single=True)

    def test_real_retained_x1_gzip_including_prefixed_labels(self):
        index, _ = wram.sources(wram.ROOT)
        retained = [v for v in index.values() if (v['native'] or {}).get('retained')]
        self.assertEqual(9, len(retained))
        for entry in retained:
            native = entry['native']
            with self.subTest(key=entry['movieSha256']):
                result = wram.measure(wram.ROOT / native['receipt'], entry)
                self.assertEqual((native['sceneSha256'], native['traceSha256']), result)

    def test_x3_stage_byte_is_independent_of_x2(self):
        rom = 'B226F7EC59283B05C1E276E2F433893F45027CAC'
        identity = dict(self.identity, game='x3', romSha1=rom)
        self.metadata['rom_sha1'] = self.metadata['header']['SHA1'] = rom
        self.metadata['scene_memory']['layout'] = 'x3-usa-low-wram-v1'
        self.save()
        with self.assertRaisesRegex(ValueError, 'differs from low WRAM'):
            wram.measure(self.meta, identity)
        self.lines = [row.replace(',7,0,0,', ',4,0,0,') for row in self.lines]
        self.save()
        self.assertEqual(sha256(self.scene).hexdigest(), wram.measure(self.meta, identity)[0])

    def test_published_hashes_and_coverage(self):
        path = Path(__file__).resolve().parents[2] / 'docs/parity/movie-wram-receipts.json'
        report = wram.read_manifest(path)
        self.assertEqual((39, 82987, 83026),
                         (report['movieCount'], report['inputs'], report['statesIncludingStarts']))
        rows = report['movies']
        self.assertEqual(sorted({row['movieSha256'] for row in rows}), [row['movieSha256'] for row in rows])
        self.assertEqual(1, sum(not row['startsFromSavestate'] for row in rows))
        self.assertNotIn('registration', report)
        for row in rows:
            self.assertEqual(row['inputs'] + 1, row['states'])
            self.assertEqual({'game', 'romSha1', 'core', 'emuVersion', 'startsFromSavestate', 'movieSha256',
                              'inputs', 'states', 'sceneSha256', 'traceSha256'}, set(row))
