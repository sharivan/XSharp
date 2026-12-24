"""Optional RGB555 comparison of X1 Intro portrait atlas cells with normal-speed video."""
from collections import Counter
import hashlib
import json
import os
from pathlib import Path
import runpy
import unittest

if __package__:
    from .audit_x1_arrival_decode import STRIDE, read_capture, word
    from .compare_frame_advance import validate
else:
    from audit_x1_arrival_decode import STRIDE, read_capture, word
    from compare_frame_advance import validate


VIDEO = os.environ.get('XSHARP_TEST_X1_INTRO_VIDEO')
ROOT = Path(__file__).resolve().parents[2]
SPRITES = ROOT / 'XSharp/Assets/Sprites'
READ_PNG = runpy.run_path(str(ROOT / 'tools/Compare-NativeSpritePixels.py'))['read_png']


def crop(png, left, top):
    width, height, pixels = png
    if left < 0 or top < 0 or left + 32 > width or top + 32 > height:
        raise ValueError(f'Portrait outside {width}x{height} at ({left},{top})')
    result = []
    for row in range(top, top + 32):
        offset = row * width + left
        for r, g, b, alpha in pixels[offset:offset + 32]:
            if alpha != 255:
                raise ValueError('Expected a fully opaque portrait')
            result.append((r >> 3, g >> 3, b >> 3))
    return result


def atlas_cells():
    # $7A assembly order. Zero's mouth comes before the two blinks on the sheet.
    cells = {}
    for name, top, positions in (
        ('X/X.png', 2992, {0: 798, 1: 832, 2: 866, 3: 900}),
        ('Enemies/Bosses/X1/Vile.png', 80, {4: 179}),
        ('NPC/zero.png', 236, {5: 6, 6: 74, 7: 108, 8: 40}),
    ):
        atlas = READ_PNG(SPRITES / name, max_rows=top + 32)
        for image, left in positions.items():
            cells[image] = crop(atlas, left, top)
        del atlas
    return cells


class IntroPortraitPixelTests(unittest.TestCase):
    @unittest.skipUnless(VIDEO, 'Requires XSHARP_TEST_X1_INTRO_VIDEO with clip 6 normal video')
    def test_zero_charge_layers_at_the_muzzle(self):
        folder = Path(VIDEO) / '6' / 'normal'
        frames = read_capture(folder, 6)
        width, _, atlas = READ_PNG(SPRITES / 'NPC/zero.png', max_rows=300)
        cells = {8: (25, 284, 16), 9: (7, 285, 14), 10: (45, 286, 12)}
        counts = Counter()
        for i in range(len(frames) // STRIDE):
            state = frames[i * STRIDE:(i + 1) * STRIDE]
            for slot in range(0x0E68, 0x1228, 64):
                actor = state[slot:slot + 64]
                image = actor[0x17] & 0x7F
                if not actor[0] or actor[10] != 0x33 or not actor[14] & 0x80 or image not in cells:
                    continue
                self.assertEqual(0x53, actor[0x16])
                left, top, size = cells[image]
                x = word(actor, 5) - word(state, 0x1E4D) + 28 - size // 2
                y = word(actor, 8) - word(state, 0x1E50) - 2 - size // 2
                stride, _, screen = READ_PNG(folder / f'native-{i + 1}.png', max_rows=y + size)
                with self.subTest(sample=i, image=image):
                    for dy in range(size):
                        for dx in range(size):
                            pixel = atlas[(top + dy) * width + left + dx]
                            rgb = tuple(v >> 3 for v in pixel[:3])
                            if rgb != (0, 20, 20):  # Sheet color key.
                                actual = screen[(y + dy) * stride + x + dx]
                                self.assertEqual(rgb, tuple(v >> 3 for v in actual[:3]))
                counts[image] += 1
        self.assertEqual({8: 27, 9: 26, 10: 27}, counts)

    @unittest.skipUnless(VIDEO, 'Requires XSHARP_TEST_X1_INTRO_VIDEO with clip 6 normal video')
    def test_each_visible_actor_matches_the_next_displayed_image(self):
        folder = Path(VIDEO) / '6' / 'normal'
        reference = json.loads((ROOT / 'docs/parity/x1-intro/frame-advance-vile.json').read_bytes())
        meta, _, _ = validate(folder, 'normal')
        frames = read_capture(folder, 6)
        hashes = meta['screen_sha256']
        digest = hashlib.sha256()
        for i in range(reference['samplesIncludingInitial']):
            digest.update(bytes.fromhex(hashes[str(i)]))
        self.assertEqual(reference['orderedImageDigestSHA256'], digest.hexdigest().upper())
        self.assertEqual(reference['movie_sha256'], meta['movie_sha256'])

        cells = atlas_cells()
        counts = Counter()
        previous = None
        for i in range(len(frames) // STRIDE):
            state = frames[i * STRIDE:(i + 1) * STRIDE]
            for slot in range(0x0E68, 0x1228, 64):
                actor = state[slot:slot + 64]
                if not actor[0] or actor[0x0A] != 0x3C or not actor[0x0E] & 0x80:
                    continue
                image = actor[0x17] & 0x7F
                self.assertEqual(0x7A, actor[0x16])
                x = word(actor, 5) - word(state, 0x1E4D) - 16
                y = word(actor, 8) - word(state, 0x1E50) - 16
                with self.subTest(sample=i, slot=hex(slot), image=image, x=x, y=y):
                    self.assertEqual(((48, 88), (176, 72), (176, 88))[actor[11]], (x, y))
                    # The end-of-update actor appears in the following video sample.
                    # Reuse only byte-identical PNGs at the same coordinates.
                    key = hashes[str(i + 1)], x, y
                    if key != previous:
                        screen = READ_PNG(folder / f'native-{i + 1}.png', max_rows=y + 32)
                        self.assertEqual(256, screen[0])
                        pixels = crop(screen, x, y)
                        previous = key
                    self.assertEqual(cells[image], pixels)
                    counts[image] += 1
        self.assertEqual({0: 16, 2: 4, 3: 20, 4: 132, 5: 253, 8: 18}, counts)


if __name__ == '__main__':
    unittest.main()
