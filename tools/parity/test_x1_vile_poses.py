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
    def test_unobscured_poses_match_latched_display(self):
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
        for number, image, size in ((784, 42, 2752), (786, 43, 2574), (788, 44, 2574),
                                    (794, 0, 2599), (798, 1, 2505), (807, 3, 2380), (971, 9, 2236)):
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
                px = 15 + recoil if recoil else 12 if image == 9 else 14
                py = {1: -44, 3: -41}.get(image, -40)
                sx = 122 if recoil else 48 if image == 9 else 12
                layer(sx, 85, 29 if recoil else 32, 21, px, py)
                if image == 9:
                    layer(15, 519, 47, 55, 24, -22)
                else:
                    if image in (1, 3):
                        inset = 3 if image == 3 else 0
                        layer(8 + (image-1)*60, 306 + inset, 55, 60 - inset, 29, -27 + inset)
                    else:
                        layer(8, 172, 55, 56, 29 + recoil, -23)
                    layer(sx + 21, 104, 3, 2, px - 21, py + 19)
                if image == 42:
                    layer(413, 987, 16, 15, -16, -37)

                self.assertEqual(size, len(projected))
                for (i, j), color in projected.items():
                    self.assertEqual(color, rgb555(display[j * sw + i]), (i, j))
