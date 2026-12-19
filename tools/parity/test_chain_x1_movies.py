import gzip
from pathlib import Path
import unittest
from tempfile import TemporaryDirectory
from unittest.mock import patch
import zipfile

from chain_x1_movies import join_segments, main


def segment(label, first, last):
    return (label, [b'[Input]', b'LogKey:test', b'|..|', b'[/Input]'],
            [b'frame,x', b'0,1', b'1,1'], (first + last), 'same')


class MovieChainTests(unittest.TestCase):
    def test_penguin_boundary_preserves_all_samples_with_live_bombs(self):
        root = Path(__file__).resolve().parents[2] / 'docs/parity/penguin-stage-begin/native'
        scene = gzip.decompress((root/'scene.bin.gz').read_bytes())
        rows = (root/'frames.csv').read_bytes().splitlines()
        parts = []
        for start, end in [(0, 911), (911, 991)]:
            samples = [rows[0]] + [str(i).encode() + b',' + row.split(b',', 1)[1]
                                   for i, row in enumerate(rows[start+1:end+2])]
            log = [b'[Input]', b'LogKey:test'] + [b'|..|']*(end-start) + [b'[/Input]']
            parts.append(('clip', log, samples, scene[start*8192:(end+1)*8192], 'same'))
        _, joined_rows, joined_scene, offsets = join_segments(parts)
        self.assertEqual(offsets, [0, 911])
        self.assertEqual(joined_rows, rows)
        self.assertTrue(joined_scene == scene)

    def setUp(self):
        a, b, c = [bytes([v])*8192 for v in range(3)]
        self.parts = [segment('a', a, b), segment('b', b, c)]

    def test_nested_chain_keeps_only_the_first_starting_state(self):
        with TemporaryDirectory() as temp:
            root = Path(temp)
            first, second = root/'first.bk2', root/'second.bk2'
            header = b'Core BSNESv115+\nStartsFromSavestate True\n'
            for path in (first, second):
                with zipfile.ZipFile(path, 'w') as archive:
                    archive.writestr('Header.txt', header)
                    archive.writestr('Core.bin.zst', path.name.encode())
                    archive.writestr('SyncSettings.json', b'{}')
                    archive.writestr('Framebuffer.bmp', b'preview')
            for output in (root/'pair', root/'nested'):
                meta = dict(core='BSNESv115+', rom_sha1='test')
                args = ['chain', '--segment', str(first), temp, '--segment', str(second), temp,
                        '--output', str(output)]
                with patch('sys.argv', args), patch('chain_x1_movies.read_segment',
                        side_effect=[(part, meta, header) for part in self.parts]):
                    main()
                first = output/'inputs.bk2'
                with zipfile.ZipFile(first) as archive:
                    self.assertEqual(archive.read('Core.bin.zst'), b'first.bk2')
                    self.assertEqual(archive.read('SyncSettings.json'), b'{}')
                    self.assertNotIn('Framebuffer.bmp', archive.namelist())
                    self.assertEqual(archive.read('Input Log.txt').count(b'|..|'), 2)

    def test_shared_boundary_is_sampled_once_without_dropping_input(self):
        inputs, rows, scene, offsets = join_segments(self.parts)
        self.assertEqual(inputs[2:-1], [b'|..|', b'|..|'])
        self.assertEqual(rows, [b'frame,x', b'0,1', b'1,1', b'2,1'])
        self.assertEqual(scene[::8192], bytes([0, 1, 2]))
        self.assertEqual(offsets, [0, 1])

    def test_rejects_discontinuous_actor_memory(self):
        head = self.parts[1]
        changed = bytearray(head[3])
        changed[0x1428] ^= 1
        self.parts[1] = (*head[:3], changed, head[4])
        with self.assertRaisesRegex(ValueError, 'WRAM'):
            join_segments(self.parts)

    def test_rejects_different_controller_layout_and_missing_samples(self):
        self.parts[1][1][1] = b'LogKey:different'
        with self.assertRaisesRegex(ValueError, 'layout'):
            join_segments(self.parts)
        self.parts[0][2].pop()
        with self.assertRaisesRegex(ValueError, 'samples'):
            join_segments(self.parts)
