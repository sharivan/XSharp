"""Check READY, Crusher and health pickups against the normal-speed movie."""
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


def first_movie(video):
    source = video / '0/normal'
    metadata = json.loads((source / 'metadata.json').read_bytes())
    reference = json.loads((ROOT / 'docs/parity/x1-intro/frame-advance-first-bee.json').read_bytes())
    hashes = metadata['screen_sha256']
    ordered = hashlib.sha256()
    for i in range(len(hashes)):
        ordered.update(bytes.fromhex(hashes[str(i)]))
    if (ordered.hexdigest().upper() != reference['orderedImageDigestSHA256'] or
            metadata['movie_sha256'] != reference['movie_sha256']):
        raise ValueError('Unreviewed video source')

    return source, reference, hashes


def banner_digest(video):
    # $81:F091 sets the first visible flag on 103. OAM displays it on
    # the next video sample. The uncovered background stays still.
    source, _, hashes = first_movie(video)
    digest = hashlib.sha256()
    crops = {}
    for sample in range(103, 235):
        path = source / f'native-{sample}.png'
        checksum = hashlib.sha256(path.read_bytes()).hexdigest().upper()
        if checksum != hashes[str(sample)]:
            raise ValueError(f'Changed READY image at {sample}')
        if checksum not in crops:
            width, height, pixels = READ_PNG(path)
            if (width, height) != (256, 224):
                raise ValueError('Unexpected video dimensions')
            crops[checksum] = [pixels[y * width + x][:3] for y in range(107, 120) for x in range(108, 147)]
        cell = crops[checksum]
        if sample == 103:
            empty = cell
        else:
            for color, backdrop in zip(cell, empty):
                digest.update(bytes(c >> 3 for c in color) if color != backdrop else bytes(3))
    return digest.hexdigest().upper()


def rgb5(rgba):
    return tuple(c >> 3 for c in rgba[:3])


class OpeningPixelTests(unittest.TestCase):
    @unittest.skipUnless(VIDEO, 'Requires the Intro opening captured at normal speed')
    def test_crusher_birth_and_explosion(self):
        source, reference, hashes = first_movie(Path(VIDEO))
        trace = (source / 'frames.csv').read_bytes()
        scene = (source / 'scene.bin').read_bytes()
        self.assertEqual(reference['trace_sha256'], hashlib.sha256(trace).hexdigest().upper())
        self.assertEqual(reference['scene_sha256'], hashlib.sha256(scene).hexdigest().upper())
        rows = list(csv.DictReader(trace.decode('utf-8-sig').splitlines()))
        folder = ROOT / 'XSharp.Enemies.X1/Assets/Enemies'
        frames = json.loads((folder / 'Crusher.json').read_bytes())['Frames']
        width, _, atlas = READ_PNG(folder / 'Crusher.png')
        item_width, _, items = READ_PNG(ROOT / 'XSharp/Assets/Sprites/X/Weapons.png')

        def pickup(tick, crop, expected_image):
            start = tick * 8192 + 0x1628
            z = scene[start:start + 48]
            self.assertEqual((2, 0, 128, expected_image), (z[10], z[11] & 127, z[14] & 128, z[23] & 127))
            size = 14 if crop == 3 else 16
            left = int.from_bytes(z[5:7], 'little') - int(rows[tick]['camera_x']) - size // 2
            top = int.from_bytes(z[8:10], 'little') - int(rows[tick]['camera_y']) - 6
            return {(left + x, top + y): rgb5(px) for y in range(12) for x in range(size)
                    if (px := items[(150 + y) * item_width + crop + x])[3]}

        # Compare the proposed draw on both sides of each transition.
        # Use the patrol pose for the negative case before the first draw.
        for tick, slot, image, hits, total in (
                (830, 0xEA8, 4, 0, 197), (831, 0xEA8, 4, 259, 259),
                (896, 0xEA8, 4, 0, 499), (897, 0xEA8, 4, 566, 566),
                (1048, 0xE68, 4, 0, 499), (1049, 0xE68, 4, 532, 532),
                (867, 0xE68, 7, 745, 748)):
            with self.subTest(tick=tick):
                start = tick * 8192 + slot
                z = scene[start:start + 64]
                self.assertEqual(15, z[10])
                self.assertEqual(bool(hits), bool(z[14] & 128))
                if hits:
                    self.assertEqual(image, z[23] & 127)
                cell = frames[image]
                left = int.from_bytes(z[5:7], 'little') - int(rows[tick]['camera_x']) - cell['OriginX']
                top = int.from_bytes(z[8:10], 'little') - int(rows[tick]['camera_y']) - cell['OriginY']
                path = source / f'native-{tick + 1}.png'
                self.assertEqual(hashes[str(tick + 1)], hashlib.sha256(path.read_bytes()).hexdigest().upper())
                w, h, screen = READ_PNG(path)
                body = {}
                for y in range(cell['Height']):
                    for x in range(cell['Width']):
                        px = atlas[(cell['Top'] + y) * width + cell['Left'] + x]
                        if px[3] and 0 <= left + x < w and 0 <= top + y < h:
                            body[left + x, top + y] = rgb5(px)
                observed = {(x, y): rgb5(screen[y * w + x]) for x, y in body}
                self.assertEqual((hits, total), (sum(px == observed[pos] for pos, px in body.items()), len(body)))
                if tick == 867:
                    # The native pickup covers exactly three body pixels.
                    hp = pickup(tick, 3, 2)
                    self.assertEqual({(188, 46), (188, 47), (188, 48)}, hp.keys() & body.keys())
                    composed = body | hp
                    self.assertEqual(869, len(composed))
                    self.assertEqual(composed, {(x, y): rgb5(screen[y * w + x]) for x, y in composed})

        # Settlement still shows the flight pose. The supported animation
        # spends its first tick immediately, then repeats the four cells.
        for tick, crop, image in ((1227, 3, 2), (1228, 19, 3), (1229, 37, 4),
                                  (1231, 55, 5), (1233, 37, 4), (1235, 19, 3)):
            with self.subTest(tick=tick):
                hp = pickup(tick, crop, image)
                path = source / f'native-{tick + 1}.png'
                self.assertEqual(hashes[str(tick + 1)], hashlib.sha256(path.read_bytes()).hexdigest().upper())
                w, _, screen = READ_PNG(path)
                self.assertEqual(124 if image == 2 else 148, len(hp))
                self.assertEqual(hp, {(x, y): rgb5(screen[y * w + x]) for x, y in hp})

    @unittest.skipUnless(VIDEO, 'Requires the Intro opening captured at normal speed')
    def test_visible_banner_and_first_empty_update(self):
        self.assertEqual('02E81C394F5AE1A1463155B48330DC20F76AD387F531E38C265796BBE8615164', banner_digest(Path(VIDEO)))
