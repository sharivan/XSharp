"""Compare X1 Intro portrait and Zero effect cells with normal-speed RGB555 video."""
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


BLAST_CELLS = [(66, 285, 16, 14, 4, 7), (88, 280, 24, 24, 4, 12),
               (118, 286, 28, 12, 4, 6), (152, 288, 32, 8, 4, 4),
               (193, 281, 40, 19, 4, 11), (239, 286, 38, 12, 4, 6),
               (283, 281, 36, 22, 3, 10)]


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
    @unittest.skipUnless(VIDEO and os.environ.get('XSHARP_TEST_ROM_X1'),
                         'Requires clip 6 video and the X1 USA ROM for assembly $52')
    def test_vile_shots_and_attached_electricity(self):
        import struct

        folder = Path(VIDEO) / '6' / 'normal'
        frames = read_capture(folder, 6)
        rom = Path(os.environ['XSHARP_TEST_ROM_X1']).read_bytes()
        rom = rom[len(rom) % 32768:]
        self.assertEqual('449a00631208fbcc8d58209e66d0d488674b7fb1', hashlib.sha1(rom).hexdigest())

        def pc(address):
            return ((address >> 16) & 127) * 32768 + (address & 32767)

        def assembly(image):
            offset = pc(0x8D9533 + image * 3)
            ptr = pc(int.from_bytes(rom[offset:offset + 3], 'little'))
            return [struct.unpack_from('bbBB', rom, ptr + 1 + 4 * j) for j in range(rom[ptr])]

        def cell(png, left, top, width, height, key):
            stride, _, pixels = png
            data = {}
            for y in range(height):
                for x in range(width):
                    rgb = pixels[(top + y) * stride + left + x][:3]
                    if tuple(rgb) != key:
                        data[x, y] = tuple(c >> 3 for c in rgb)
            return data

        atlas = READ_PNG(SPRITES / 'Enemies/Bosses/X1/Vile.png', max_rows=1016)
        tiles = {tile: cell(atlas, left, 1008, 8, 8, (56, 64, 88))
                 for tile, left in ((0xAC, 414), (0xC0, 434), (0xC1, 424))}
        effects = {}
        for image, left, top, size, pivot in [(53, 432, 988, 13, 7), (54, 449, 990, 9, 5)]:
            pixels = cell(atlas, left, top, size, size, (112, 136, 168))
            effects[image] = {(x - pivot, y - pivot): rgb for (x, y), rgb in pixels.items()}
        for image in (55, 56, 57):
            layer = effects[image] = {}
            for dx, dy, tile, flags in assembly(image):
                for (x, y), rgb in tiles[tile].items():
                    # All three tiles are stored horizontally reversed on this sheet.
                    layer[dx + (x if flags & 64 else 7 - x), dy + (7 - y if flags & 128 else y)] = rgb
            self.assertEqual(180, len(layer))

        # The weapon pool and lower-index enemy projectiles are in front.
        # Zero's contribution is checked independently by test_zero_rescue_shots.
        zero = READ_PNG(SPRITES / 'NPC/zero.png', max_rows=304)
        blasts = {}
        for image, (left, top, w, h, ox, oy) in enumerate(BLAST_CELLS):
            pixels = cell(zero, left, top, w, h, (0, 160, 160))
            blasts[image] = {(x - ox, y - oy): rgb for (x, y), rgb in pixels.items()}

        try:
            from PIL import Image
        except ImportError:
            Image = None

        counts = Counter()
        compared = 0
        for i in range(len(frames) // STRIDE):
            state = frames[i * STRIDE:(i + 1) * STRIDE]
            covered = set()
            visible = {}
            for slot in range(0x1228, 0x1628, 64):
                shot = state[slot:slot + 64]
                if not shot[0] or not shot[14] & 128:
                    continue
                rescue = slot < 0x1428
                if shot[10] != (0x1C if rescue else 0x16):
                    continue
                image = shot[23] & 127
                x = word(shot, 5) - word(state, 0x1E4D)
                y = word(shot, 8) - word(state, 0x1E50)
                before = len(visible)
                for (dx, dy), rgb in (blasts if rescue else effects)[image].items():
                    point = x + dx, y + dy
                    if not (0 <= point[0] < 256 and 0 <= point[1] < 224) or point in covered:
                        continue
                    covered.add(point)
                    if not rescue:
                        visible[point] = rgb
                if len(visible) > before:
                    counts[image] += 1
            if not visible:
                continue
            path = folder / f'native-{i + 1}.png'
            if Image is None:
                stride, _, screen = READ_PNG(path)
                observed = [screen[y * stride + x][:3] for x, y in visible]
            else:
                with Image.open(path) as png:
                    rgb = png.convert('RGB')
                    observed = [rgb.getpixel(p) for p in visible]
            with self.subTest(sample=i):
                self.assertEqual(list(visible.values()), [tuple(c >> 3 for c in p) for p in observed])
            compared += len(visible)
        self.assertEqual({53: 102, 54: 103, 55: 255, 56: 256, 57: 256}, counts)
        self.assertEqual(154658, compared)

    @unittest.skipUnless(VIDEO, 'Requires XSHARP_TEST_X1_INTRO_VIDEO with clip 6 normal video')
    def test_zero_rescue_shots(self):
        folder = Path(VIDEO) / '6' / 'normal'
        frames = read_capture(folder, 6)
        width, _, atlas = READ_PNG(SPRITES / 'NPC/zero.png', max_rows=304)
        counts = Counter()
        submitted = compared = 0
        for i in range(len(frames) // STRIDE):
            state = frames[i * STRIDE:(i + 1) * STRIDE]
            for slot in range(0x1228, 0x1428, 64):
                shot = state[slot:slot + 64]
                if not shot[0] or shot[10] != 0x1C or not shot[14] & 0x80:
                    continue
                submitted += 1
                self.assertEqual(0x0E, shot[22])
                image = shot[23] & 127
                left, top, w, h, ox, oy = BLAST_CELLS[image]
                x = word(shot, 5) - word(state, 0x1E4D) - ox
                y = word(shot, 8) - word(state, 0x1E50) - oy
                pixels = [(x + dx, y + dy, atlas[(top + dy) * width + left + dx])
                          for dy in range(h) for dx in range(w)
                          if 0 <= x + dx < 256 and 0 <= y + dy < 224]
                layer = [(px, py, tuple(v >> 3 for v in color[:3])) for px, py, color in pixels]
                layer = [p for p in layer if p[2] != (0, 20, 20)]
                if not layer:
                    continue
                stride, _, screen = READ_PNG(folder / f'native-{i + 1}.png', max_rows=y + h)
                with self.subTest(sample=i, image=image):
                    for px, py, rgb in layer:
                        self.assertEqual(rgb, tuple(v >> 3 for v in screen[py * stride + px][:3]))
                counts[image] += 1
                compared += len(layer)
        self.assertEqual((113, 26490), (submitted, compared))
        self.assertEqual({0: 25, 1: 6, 2: 2, 3: 8, 4: 20, 5: 20, 6: 21}, counts)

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
