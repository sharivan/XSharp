"""Check the Bomb Been carrier poses against clip 2 at normal speed."""
import csv
import hashlib
import json
import os
from pathlib import Path
import re
import runpy
import unittest


ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / 'XSharp/Engine/Entities/Enemies/BombBeen/BombBeen.cs'
VIDEO = os.environ.get('XSHARP_TEST_X1_INTRO_VIDEO')
READ_PNG = runpy.run_path(str(ROOT / 'tools/Compare-NativeSpritePixels.py'))['read_png']


def carrier_poses():
    # SpriteSheet.FrameSequence.AddFrame uses the hitbox corner (-7, -11)
    # plus each crop's two pivot offsets. Duplicate poses share a crop.
    source = SOURCE.read_text(encoding='utf-8-sig')
    palette = [tuple(bytes.fromhex(color)) for color in re.findall(r'FromBgra\(0xFF([0-9A-F]{6})\)', source)]
    width, _, pixels = READ_PNG(ROOT / 'XSharp/Assets/Sprites/Enemies/X1/Bomb Been.png')
    tip = re.search(r'RestoreWingTip\(sheet.CurrentTexture, (\d+), (\d+), (\d+)\)', source)
    if tip:
        src, dst, top = map(int, tip.groups())
        for y in range(top, top + 2):
            start = y * width
            pixels[start + dst:start + dst + 2] = pixels[start + src:start + src + 2]
    poses = {}
    for line in re.findall(r'sequence\.AddFrame\(([\d, ]+)', source):
        dx, dy, left, top, w, h = map(int, line.split(', ')[:6])
        if left > 400 or left in poses:
            continue
        pose = {}
        for y in range(h):
            for x in range(w):
                color = pixels[(top + y) * width + left + x]
                # Both indexed graphics backends map an unmatched color
                # to index zero. Two opaque sky texels are such holes.
                if color[3] and color[:3] in palette:
                    pose[x - 7 - dx, y - 11 - dy] = palette.index(color[:3]) + 1
        poses[left] = pose
    return [poses[x] for x in (110, 55, 5, 255, 200, 150, 400, 345, 296)], palette


def carrier_parts(image):
    # Read the crop boundaries independently of the renderer. C# tests
    # exercise its actual SpriteSheet and X1SpritePieces selection.
    code = SOURCE.read_text(encoding='utf-8-sig').split('switch (image % 3)')[1]
    wing = code.split(f'case {image % 3}:')[1].split('break;')[0]
    parts = []
    for line in re.findall(r'(?:Full|Part)\(([-0-9, ]+)\);', wing):
        x, y, size, *crop = map(int, line.split(', '))
        parts.append((x, y, *(crop or (x, y, x + size, y + size))))
    offset = int(image % 3 == 1)
    size = 16 if image < 3 else 8
    for y in range(offset, offset + 16, size):
        for x in range(-7, 9, size):
            parts.append((x, y, x, y, x + size, y + size))
    return parts


def submitted(origin, parts, pose):
    x, y = origin
    if not any(x + a == 255 for a, *_ in parts):
        return pose
    crops = [crop for a, b, *crop in parts if -16 <= x + a < 255 and -15 <= y + b < 224]
    return {p: v for p, v in pose.items() if any(l <= p[0] < r and t <= p[1] < b for l, t, r, b in crops)}


def digest(data):
    return hashlib.sha256(data).hexdigest().upper()


def visible_samples(video):
    data = video / '2/normal'
    meta = json.loads((data / 'metadata.json').read_bytes())
    ref = json.loads((ROOT / 'docs/parity/x1-intro/frame-advance-falling-floor.json').read_bytes())
    events = (data / 'frames.csv').read_bytes()
    memory = (data / 'scene.bin').read_bytes()
    hashes = meta['screen_sha256']
    ordered = b''.join(bytes.fromhex(hashes[str(i)]) for i in range(len(hashes)))
    if (ref['movie_sha256'] != meta['movie_sha256'] or digest(events) != ref['trace_sha256'] or
            digest(memory) != ref['scene_sha256'] or digest(ordered) != ref['orderedImageDigestSHA256']):
        raise ValueError('Unreviewed falling-floor reference')
    rows = list(csv.DictReader(events.decode('utf-8-sig').splitlines()))
    for tick, row in enumerate(rows[:-1]):
        # OBJ submissions appear at the next display update. A held
        # actor pass presents the preceding image again first.
        if row['logic_counter'] == rows[tick + 1]['logic_counter']:
            continue
        frame = memory[tick * 8192:(tick + 1) * 8192]
        for slot in range(0xE68, 0x1228, 64):
            z = frame[slot:slot + 64]
            if not (z[0] and z[1] and z[10] == 0x19 and z[14] & 128):
                continue
            level = next(frame[j + 4] for j in range(0x1D08, 0x1E08, 16) if frame[j] and frame[j + 10] == 0x11)
            x = int.from_bytes(z[5:7], 'little') - int(row['camera_x'])
            y = int.from_bytes(z[8:10], 'little') - int(row['camera_y'])
            path = data / f'native-{tick + 1}.png'
            if digest(path.read_bytes()) != hashes[str(tick + 1)]:
                raise ValueError(f'Changed movie image at {tick + 1}')
            yield tick, slot, z[23] & 127, (x, y), level, (z[17] >> 1) & 7, path


def audit(video):
    poses, palette = carrier_poses()
    parts = [carrier_parts(i) for i in range(9)]
    mismatches = {}
    draws = samples = matches = clipped = 0
    for tick, slot, image, (x, y), level, bank, path in visible_samples(video):
        visible = {p: v for p, v in poses[image].items() if 0 <= x + p[0] < 256 and 0 <= y + p[1] < 224}
        pixels = submitted((x, y), parts[image], visible)
        clipped += len(visible) - len(pixels)
        if not pixels:
            continue
        draws += 1
        width, _, screen = READ_PNG(path, max_rows=y + max(b for _, b in pixels) + 1)
        diff = 0
        for (a, b), index in pixels.items():
            if bank == 0:  # Enemy.FLASHING_PALETTE, no highway subtraction
                expected = (32 - index, 31, 31)
            elif bank == 6:
                expected = tuple(max(0, (c >> 3) - n) for c, n in zip(palette[index - 1], (level, level, level >> 1)))
            else:
                raise ValueError('Unexpected carrier palette')
            sample = screen[(y + b) * width + x + a]
            diff += expected != tuple(c >> 3 for c in sample[:3])
        samples += len(pixels)
        matches += len(pixels) - diff
        if diff:
            mismatches[tick, slot] = diff
    return draws, samples, matches, clipped, mismatches


class BombPixelTests(unittest.TestCase):
    def test_same_outer_wing_in_every_bay_position(self):
        # Assembly $24 refers to the same tile $23 at (+18,-9) on all three.
        poses, _ = carrier_poses()
        wings = [{p: v for p, v in poses[i].items() if p[0] >= 18} for i in (2, 5, 8)]
        self.assertEqual(7, len(wings[0]))
        self.assertEqual(wings[0], wings[1])
        self.assertEqual(wings[0], wings[2])

    def test_right_edge_preserves_other_parts_in_the_same_column(self):
        poses, _ = carrier_poses()
        for image, x, hidden, visible in ((0, 246, -25, -5), (2, 250, -8, -9), (1, 264, -16, -10), (2, 245, -7, None)):
            with self.subTest(image=image, left=x):
                parts = carrier_parts(image)
                before = submitted((x - 1, 30), parts, poses[image])
                after = submitted((x, 30), parts, poses[image])
                self.assertIn((255 - x, hidden), before)
                self.assertNotIn((255 - x, hidden), after)
                if visible is not None:
                    self.assertIn((255 - x, visible), after)

    @unittest.skipUnless(VIDEO, 'Requires the falling-floor movie captured at normal speed')
    def test_all_visible_updates(self):
        draws, samples, matches, clipped, differences = audit(Path(VIDEO))
        # Compare the whole masked sprite, including the hit flash. The
        # source PNG also contains the pole, weapon and impact overlays.
        self.assertEqual((195, 71470, 71181, 33), (draws, samples, matches, clipped))
        self.assertEqual({
            (408, 0xE68): 42,
            (481, 0xE68): 13, (482, 0xE68): 56, (483, 0xE68): 45,
            (484, 0xE68): 55, (485, 0xE68): 46, (486, 0xE68): 26,
            (674, 0xEA8): 6,
        }, differences)
