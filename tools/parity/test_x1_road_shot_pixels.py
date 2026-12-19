"""X1 Road Attacker projectile OAM submission at the right edge of clip 4."""
import csv
import hashlib
import json
import os
from pathlib import Path
import runpy
import unittest


ROOT = Path(__file__).resolve().parents[2]
VIDEO = os.environ.get('XSHARP_TEST_X1_INTRO_VIDEO')
READ_PNG = runpy.run_path(str(ROOT / 'tools/Compare-NativeSpritePixels.py'))['read_png']
SHOT = ROOT / 'XSharp.Enemies.X1/Assets/Enemies/RoadAttackerShot'


def digest(data):
    return hashlib.sha256(data).hexdigest().upper()


def projection(ox, oy, mirror):
    art = json.loads(SHOT.with_suffix('.json').read_bytes())
    width, _, texels = READ_PNG(SHOT.with_suffix('.png'))
    pose, = art['Frames']
    parts = art.get('X1Pieces', {}).get('0')
    out = {}
    for y in range(pose['Height']):
        for x in range(pose['Width']):
            color = texels[(pose['Top'] + y) * width + pose['Left'] + x]
            if not color[3]:
                continue
            dx, dy = x - pose['OriginX'], y - pose['OriginY']
            px = ox + (-dx - 1 if mirror else dx)
            py = oy + dy
            if not (0 <= px < 256 and 0 <= py < 224):
                continue
            if parts and px == 255:
                # $80:D76A tests the transformed OBJ anchor, not the crop.
                if not any(a <= dx < a + n and b <= dy < b + n and ox + (-a - n if mirror else a) < 255
                           for a, b, n in zip(*[iter(parts)] * 3, strict=True)):
                    continue
            out[px, py] = tuple(c >> 3 for c in color[:3])
    return out


class RoadShotTests(unittest.TestCase):
    def test_right_edge_keeps_the_other_half(self):
        for mirror in (False, True):
            for x, count in ((253, 38), (255, 22), (258, 10)):
                with self.subTest(mirror=mirror, x=x):
                    self.assertEqual(count, len(projection(x, 167, mirror)))

    def test_export_recipe_preserves_the_two_parts(self):
        requests = json.loads((ROOT / 'docs/enemies/x1-projectile-art-recipes.json').read_bytes())
        shot = next(r for r in requests if r['Name'] == 'RoadAttackerShot')
        self.assertEqual(0x21, shot['AssemblyId'])
        self.assertEqual([0], shot.get('X1PieceFrames'))
        geometry = json.loads(SHOT.with_suffix('.json').read_bytes()).get('X1Pieces')
        self.assertEqual({'0': [0, -4, 8, -8, -4, 8]}, geometry)

    @unittest.skipUnless(VIDEO, 'Requires the normal-speed TAScar capture')
    def test_every_crossing_and_its_neighboring_updates(self):
        folder = Path(VIDEO) / '4/normal'
        reference = json.loads((ROOT / 'docs/parity/x1-intro/frame-advance-tascar.json').read_bytes())
        metadata = json.loads((folder / 'metadata.json').read_bytes())
        trace = (folder / 'frames.csv').read_bytes()
        scene = (folder / 'scene.bin').read_bytes()
        self.assertEqual(reference['movie_sha256'], metadata['movie_sha256'])
        self.assertEqual(reference['trace_sha256'], digest(trace))
        self.assertEqual(reference['scene_sha256'], digest(scene))
        hashes = metadata['screen_sha256']
        ordered = b''.join(bytes.fromhex(hashes[str(i)]) for i in range(len(hashes)))
        self.assertEqual(reference['orderedImageDigestSHA256'], digest(ordered))
        rows = list(csv.DictReader(trace.decode('utf-8-sig').splitlines()))
        crossings = []
        for tick, row in enumerate(rows):
            for slot in range(0x1428, 0x1628, 64):
                start = tick * 8192 + slot
                obj = scene[start:start + 64]
                if not (obj[0] and obj[1] and obj[10] == 0x0A and obj[14] & 128):
                    continue
                if int.from_bytes(obj[5:7], 'little') - int(row['camera_x']) == 255:
                    crossings.append((tick, slot))
        self.assertEqual([(595, 0x1468), (686, 0x1428), (767, 0x1428)], crossings)
        for tick, slot in crossings:
            for t in (tick - 1, tick, tick + 1):
                with self.subTest(tick=t):
                    start = t * 8192 + slot
                    obj = scene[start:start + 64]
                    self.assertEqual((10, 0x21, 0, 0x60), (obj[10], obj[22], obj[23] & 127, obj[17]))
                    x = int.from_bytes(obj[5:7], 'little') - int(rows[t]['camera_x'])
                    y = int.from_bytes(obj[8:10], 'little') - int(rows[t]['camera_y'])
                    path = folder / f'native-{t + 1}.png'
                    self.assertEqual(hashes[str(t + 1)], digest(path.read_bytes()))
                    width, _, screen = READ_PNG(path)
                    expected = projection(x, y, bool(obj[17] & 64))
                    matching = sum(rgb == tuple(c >> 3 for c in screen[b * width + a][:3])
                                   for (a, b), rgb in expected.items())
                    # In 594..596 a truck covers the bottom half of the shot.
                    self.assertEqual(len(expected) // (2 if tick == 595 else 1), matching)
