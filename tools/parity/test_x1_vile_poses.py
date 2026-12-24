import csv
import hashlib
import json
import os
from pathlib import Path
import runpy
import unittest

if __package__:
    from .x1_vile_poses import audit_vile_poses
else:
    from x1_vile_poses import audit_vile_poses


ROOT = Path(__file__).resolve().parents[2]
VIDEO = os.environ.get('XSHARP_TEST_X1_INTRO_VIDEO')


class VilePoseTests(unittest.TestCase):
    def setUp(self):
        self.frame = bytearray(8192)
        self.slot = memoryview(self.frame)[0xEA8:0xEE8]
        self.slot[0], self.slot[1], self.slot[10], self.slot[14] = 1, 2, 0x32, 0x81
        self.slot[19:24] = bytes.fromhex('02 2b c7 52 aa')
        self.pose = dict(image=42, ticks=2, right=False, pilot=0, flash=True, offset=0)
        self.entity = dict(type='RoadAttackerPassenger', MarkedToRemove=False, Spawning=False,
                           sprite=dict(frame=0, Visible=True), vilePose=self.pose)

    @unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1_REV1'), 'Requires X1 USA Rev 1')
    def test_long_dash_source_and_animation_loops(self):
        read_rom = runpy.run_path(str(ROOT / 'tools/parity/audit_x1_arrival_decode.py'))['read_rom']
        rom = read_rom(Path(os.environ['XSHARP_TEST_ROM_X1_REV1']).read_bytes())

        def read(address, size):
            offset = (address >> 16 & 127) * 32768 + (address & 32767)
            return rom[offset:offset + size]

        self.assertEqual(bytes.fromhex('f6 d2'), read(0x83D03C + 0x26, 2))
        # $D2F6 dispatch, $CB6C fist test and $8EEA script interpreter.
        for address, length, digest in (
            (0x83D2F6, 118, '05233626fdb84d18b27391c7b17381ed16748193505afc49c56d36b7c9a546a2'),
            (0x83CB6C, 56, '08ed4e7b06b39c2e2964363c0ecbea09f9677358e2069e4d28881fc7822f46b9'),
            (0x848EEA, 104, '7366f9b23f5fcb3541e841787b6ffea4ccfc00ddfe008ecdca62587a142079b8'),
        ):
            self.assertEqual(digest, hashlib.sha256(read(address, length)).hexdigest())
        table = int.from_bytes(read(0xAFA000 + 3 * 0x52, 3), 'little')
        for selector, frames, masks in (
            (0x16, [16, 0, 13, 14, 15, 14, 13], [0] * 7),
            (0x15, [23, 24, 25, 24] * 3, [0x40, 0x50, 0x60, 0] * 3),
        ):
            base = table + int.from_bytes(read(table + selector * 2, 2), 'little')
            for i, image in enumerate(frames):
                duration, flags, pose = read(base + i * 3, 3)
                self.assertEqual((2, image), (duration, pose))
                self.assertEqual(i == len(frames) - 1, bool(flags & 128))
                self.assertEqual(masks[i], flags & 0x70 if flags & 64 else 0)
            end = base + len(frames) * 3
            self.assertEqual(base, end + int.from_bytes(read(end, 2), 'little', signed=True))

    def test_firing_is_distinct_from_idle_even_on_the_same_chassis(self):
        self.assertEqual((1, 1, []), audit_vile_poses([self.entity], self.frame))
        for field in self.pose:
            with self.subTest(field=field):
                original = self.pose[field]
                self.pose[field] = original ^ 1
                self.assertTrue(audit_vile_poses([self.entity], self.frame)[2])
                self.pose[field] = original

    def test_recoil_and_cleanup(self):
        for image, offset in ((43, 1), (44, 2)):
            self.slot[23] = 128 | image
            self.pose.update(image=image, pilot=3, flash=False, offset=offset)
            self.assertEqual((1, 1, []), audit_vile_poses([self.entity], self.frame))
        self.assertTrue(audit_vile_poses([], self.frame)[2])
        self.entity['MarkedToRemove'] = True
        self.slot[0] = 0
        self.assertEqual((0, 0, []), audit_vile_poses([self.entity], self.frame))

    def test_upload_keeps_the_previous_draw_eligibility(self):
        previous = bytes(self.frame)
        self.slot[14] = 1
        self.assertTrue(audit_vile_poses([self.entity], self.frame)[2])
        self.assertEqual((1, 0, []), audit_vile_poses([self.entity], self.frame, previous))
        self.entity['sprite']['Visible'] = False
        self.assertTrue(audit_vile_poses([self.entity], self.frame, previous)[2])
        self.assertEqual((1, 0, []), audit_vile_poses([self.entity], self.frame))

    @unittest.skipUnless(VIDEO, 'Requires the normal-speed Intro Vile capture')
    def test_music_upload_preserves_oam_and_display_during_the_cleared_draw_bit(self):
        folder = Path(VIDEO) / '6/normal'
        scene = (folder / 'scene.bin').read_bytes()
        with (folder / 'domains.csv').open(encoding='utf-8-sig') as stream:
            domains = list(csv.DictReader(stream))
        image = (folder / 'native-627.png').read_bytes()
        for tick in range(627, 638):
            slot = 8192 * tick + 0xEA8
            self.assertEqual(0x32, scene[slot + 10])
            self.assertEqual(0x81 if tick in (627, 637) else 1, scene[slot + 14])
            self.assertEqual(domains[627]['OAM:544'], domains[tick]['OAM:544'])
            self.assertEqual(image, (folder / f'native-{tick}.png').read_bytes())

    def test_pending_only_before_the_first_pose(self):
        self.entity['Spawning'] = True
        self.assertTrue(audit_vile_poses([self.entity], self.frame)[2])
        self.slot[14], self.slot[23] = 0, 159
        self.assertEqual((1, 0, []), audit_vile_poses([self.entity], self.frame))

    @unittest.skipUnless(VIDEO, 'Requires the normal-speed Intro Vile capture')
    def test_poses_match_latched_display_and_recorded_overlaps(self):
        folder = Path(VIDEO) / '6/normal'
        reference = json.loads((ROOT / 'docs/parity/x1-intro/frame-advance-vile.json').read_bytes())
        scene = (folder / 'scene.bin').read_bytes()
        self.assertEqual(reference['scene_sha256'], hashlib.sha256(scene).hexdigest().upper())
        read_png = runpy.run_path(str(ROOT / 'tools/Compare-NativeSpritePixels.py'))['read_png']
        width, _, sheet = read_png(ROOT / 'XSharp/Assets/Sprites/Enemies/Bosses/X1/Vile.png')

        def rgb555(color):
            return tuple(c >> 3 for c in color[:3])

        def word(ram, offset):
            return int.from_bytes(ram[offset:offset+2], 'little')

        # Native OBJ tiles are mirrored on the left-facing samples.
        # Source rectangle, then screen anchor relative to the passenger.
        chassis = {
            16: (8, 238, 55, 58, 29, -25), 13: (128, 241, 55, 55, 29, -22),
            14: (188, 242, 55, 54, 29, -21), 15: (248, 243, 55, 53, 29, -20),
            33: (71, 650, 78, 52, 23, -19), 32: (154, 646, 78, 56, 27, -23),
            27: (124, 859, 47, 56, 21, -23), 31: (178, 848, 47, 67, 21, -25),
            52: (230, 848, 51, 67, 25, -25),
        }
        # Count every difference, including the foreground effects. Pin their
        # inclusive bounds and visible palette instead of masking entire limbs.
        smoke = {(v, v, v) for v in (13, 17, 20, 24, 30, 31)}
        grip = {(27, 18, 10), (30, 26, 15), (30, 30, 30)}
        overlaps = {
            378: (55, (-19, 28, 16, 32), smoke), 384: (124, (-20, -6, 16, 32), smoke),
            386: (133, (-20, -2, 16, 32), smoke), 977: (87, (-55, 3, -27, 15), grip),
            985: (88, (-51, -6, -25, 10), grip), 1695: (49, (11, -19, 18, -12), smoke),
            1938: (144, (1, -42, 17, -13), smoke), 1939: (187, (1, -35, 17, -8), smoke),
        }
        for number, image, size in ((378, 16, 2653), (384, 14, 2550), (386, 15, 2525), (509, 13, 2575),
                                    (784, 42, 2752), (786, 43, 2574), (788, 44, 2574),
                                    (794, 0, 2599), (798, 1, 2505), (807, 3, 2380), (971, 9, 2236),
                                    (977, 33, 2712), (985, 32, 2813), (1695, 27, 2342),
                                    (1938, 31, 2500), (1939, 52, 2642)):
            with self.subTest(frame=number):
                ram = scene[(number-1)*8192:number*8192]
                actor = ram[0xEA8:0xEE8]
                self.assertEqual((0x32, 0x52, image, 0), (actor[10], actor[22], actor[23] & 127, actor[17] & 64))
                x = word(actor, 5) - word(ram, 0x1E4D)
                y = word(actor, 8) - word(ram, 0x1E50)
                sw, sh, display = read_png(folder / f'native-{number}.png')
                self.assertEqual((256, 224), (sw, sh))
                projected = {}

                def layer(left, top, w, h, ox, oy):
                    for v in range(h):
                        for u in range(w):
                            color = sheet[(top + v) * width + left + u]
                            if color != sheet[0]:
                                projected[x + ox - u - 1, y + oy + v] = rgb555(color)

                recoil = {43: 1, 44: 2}.get(image, 0)
                px = 15 + recoil if recoil else {9: 12, 33: 7, 32: 11}.get(image, 14)
                py = {1: -44, 3: -41, 16: -42, 13: -39, 14: -38, 15: -37,
                      33: -36, 31: -42, 52: -42}.get(image, -40)
                sx = 122 if recoil else {9: 48, 33: 84, 32: 84}.get(image, 12)
                layer(sx, 85, {122: 29, 84: 30}.get(sx, 32), 21, px, py)
                if image in chassis:
                    layer(*chassis[image])
                elif image == 9:
                    layer(15, 519, 47, 55, 24, -22)
                else:
                    if image in (1, 3):
                        inset = 3 if image == 3 else 0
                        layer(8 + (image-1)*60, 306 + inset, 55, 60 - inset, 29, -27 + inset)
                    else:
                        layer(8, 172, 55, 56, 29 + recoil, -23)
                if sx in (12, 122):
                    layer(sx + 21, 104, 3, 2, px - 21, py + 19)
                if image == 42:
                    layer(413, 987, 16, 15, -16, -37)

                self.assertEqual(size, len(projected))
                differences = {}
                for (i, j), color in projected.items():
                    self.assertTrue(0 <= i < sw and 0 <= j < sh)
                    actual = rgb555(display[j * sw + i])
                    if actual != color:
                        differences[i - x, j - y] = actual
                if number not in overlaps:
                    self.assertEqual({}, differences)
                    continue
                count, bounds, palette = overlaps[number]
                self.assertEqual(count, len(differences))
                xs, ys = zip(*differences)
                self.assertEqual(bounds, (min(xs), min(ys), max(xs), max(ys)))
                self.assertTrue(set(differences.values()) <= palette)
