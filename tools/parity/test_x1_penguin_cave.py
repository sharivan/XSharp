import csv
import gzip
import hashlib
import json
from pathlib import Path
import unittest

from audit_x1_penguin_cave import verify_ledge
from audit_x1_lifetimes import native_actors

ROOT = Path(__file__).resolve().parents[2]/'docs/parity/penguin-stage-cave'


class CaveReferenceTests(unittest.TestCase):
    def test_video_advances_twice_without_actor_updates(self):
        scene = gzip.decompress((ROOT/'native/scene.bin.gz').read_bytes())
        frames = [scene[i:i+8192] for i in range(0, len(scene), 8192)]
        held = [i for i in range(1, len(frames)) if frames[i][0xB9C] == frames[i-1][0xB9C]]
        self.assertEqual(held, [469, 472])
        for i in held:
            before, after = frames[i-1], frames[i]
            self.assertEqual(after[0xB9E], (before[0xB9E] + 1) & 255)
            self.assertEqual(after[0xE68:0x1D08], before[0xE68:0x1D08])

    def test_capture_continues_the_opening_and_classifies_live_slots(self):
        scene = gzip.decompress((ROOT/'native/scene.bin.gz').read_bytes())
        meta = json.loads((ROOT/'native/metadata.json').read_text())
        self.assertEqual(meta['scene_sha256'], hashlib.sha256(scene).hexdigest().upper())
        self.assertEqual(len(scene), 2839 * 8192)
        opening = gzip.decompress((ROOT.parent/'penguin-stage-begin/native/scene.bin.gz').read_bytes())
        self.assertEqual(scene[:8192], opening[-8192:])

        def actors(i, kind):
            return [(live, x, y) for _, name, live, x, y in native_actors(scene[i*8192:(i+1)*8192])
                    if name == kind]

        self.assertEqual([len(actors(i, 'BombBeenBomb')) for i in (0, 41, 42, 121, 122)], [2, 2, 1, 1, 0])
        self.assertEqual(actors(157, 'BattonBone'), [(False, 1637, 1104)])
        self.assertEqual(actors(158, 'BattonBone'), [(True, 1637, 1104)])
        self.assertFalse(actors(205, 'BattonBone'))
        self.assertFalse(actors(307, 'BigAmmoRecover'))
        self.assertFalse(actors(308, 'BigAmmoRecover')[0][0])
        self.assertTrue(actors(309, 'BigAmmoRecover')[0][0])
        self.assertEqual(actors(377, 'SmallHealthRecover'), [(False, 1890, 1352)])
        self.assertTrue(actors(378, 'SmallHealthRecover')[0][0])
        self.assertFalse(actors(407, 'SmallHealthRecover'))

    def test_cave_rejects_early_motion_and_missed_rng_draw(self):
        with gzip.open(ROOT/'comparison.csv.gz', 'rt', encoding='utf-8-sig') as stream:
            rows = list(csv.DictReader(stream))[833:]
        self.assertEqual(len(rows), 2839)
        verify_ledge(rows)
        for frame, field in [(272, 'dx'), (205, 'xsharp_rng'), (319, 'y_residue'),
                             (320, 'dy'), (333, 'xsharp_camera_y'), (468, 'dx')]:
            changed = rows.copy()
            changed[frame] = {**rows[frame], field: '-1'}
            with self.assertRaisesRegex(ValueError, f'Cave frame {frame}'):
                verify_ledge(changed)
