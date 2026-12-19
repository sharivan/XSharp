import hashlib
import runpy
import unittest
from collections import Counter
from pathlib import Path

from x1_buster_presentation import buster_pixels


# Local X Weapons atlas crops and the right-facing origin within each crop.
LEMON = (123, 253, 8, 6, 4, 3)
FIRING = (170, 321, 23, 16, 8, 8)
BURST = (341, 315, 24, 28, 8, 14)
IMPACT = (137, 250, 12, 12, 6, 6)


def actor(kind, rectangle, x=100, y=100, order=0, mirrored=False):
    draw = dict(zip(('left', 'top', 'width', 'height', 'pivotX', 'pivotY'), rectangle))
    draw.update(order=order, mirrored=mirrored)
    return dict(type=kind, x=x << 16, y=y << 16, MarkedToRemove=False,
                sprite=dict(Visible=True, busterDraws=[draw]))


def project(*actors, camera=(0, 0), brightness=15):
    return buster_pixels(dict(entities=actors, GameplayBrightness=brightness), camera)


class BusterPresentationTests(unittest.TestCase):
    def test_png_row_limit_preserves_full_decode_and_row_order(self):
        root = Path(__file__).resolve().parents[2]
        read_png = runpy.run_path(str(root / 'tools/Compare-NativeSpritePixels.py'))['read_png']
        path = root / 'XSharp/Assets/Sprites/X/X1ArmBuster.png'
        width, height, pixels = read_png(path)
        self.assertEqual((width, height), (192, 32))
        # RGBA digest from the original full-image reader.
        self.assertEqual(hashlib.sha256(b''.join(map(bytes, pixels))).hexdigest(),
                         'dd693631c1e4e8151595b1b2bbcce6859e84e820c38690e8838f236e8ae327f5')
        self.assertEqual(read_png(path, max_rows=7), (width, 7, pixels[:7 * width]))
        self.assertEqual(read_png(path, max_rows=33), (width, height, pixels))
        with self.assertRaises(ValueError):
            read_png(path, max_rows=-1)

    def test_shot_is_quantized_before_brightness_and_clipped_after_camera(self):
        shot = actor('BusterLemon', LEMON, x=300, y=250)
        shot['x'] += 65535
        shot['y'] += 32768
        pixels = project(shot, camera=(200, 150))
        self.assertEqual(len(pixels), 36)
        self.assertEqual(pixels[96, 99], ((247, 148, 99), 'BusterLemon'))
        self.assertNotIn((96, 97), pixels)  # transparent corner
        dim = project(shot, camera=(200, 150), brightness=14)
        self.assertEqual(dim[96, 99], ((231, 140, 90), 'BusterLemon'))
        self.assertEqual(project(shot), {})
        clipped = project(shot, camera=(300, 250))
        self.assertEqual(clipped, {(x - 100, y - 100): p for (x, y), p in pixels.items()
                                   if x >= 100 and y >= 100})
        clipped = project(shot, camera=(44, 26))
        self.assertEqual(clipped, {(x + 156, y + 124): p for (x, y), p in pixels.items()
                                   if x < 100 and y < 100})

    def test_asymmetric_charge_mirrors_around_its_origin(self):
        right = project(actor('X1FullCharge', FIRING))
        left = project(actor('X1FullCharge', FIRING, mirrored=True))
        self.assertEqual(len(right), 280)
        self.assertEqual(left, {(199 - x, y): p for (x, y), p in right.items()})

    def test_first_bee_hit_occludes_charge_in_actual_render_order(self):
        # Update 2073: the impact is one pixel above and left of the burst.
        charge = actor('X1FullCharge', BURST, 2761, 347, order=1)
        impact = actor('X1LemonImpact', IMPACT, 2760, 346, order=2)
        camera = (2661, 247)
        pixels = project(impact, charge, camera=camera)
        self.assertEqual(Counter(name for _, name in pixels.values()),
                         {'X1FullCharge': 278, 'X1LemonImpact': 68})
        impact['sprite']['busterDraws'][0]['order'] = 0
        self.assertEqual(project(impact, charge, camera=camera), project(charge, camera=camera))

    def test_non_draws_are_absent_and_old_trace_is_rejected(self):
        shot = actor('BusterLemon', LEMON)
        shot['sprite']['busterDraws'] = None
        self.assertEqual(project(shot, dict(type='BeeBlader')), {})
        del shot['sprite']['busterDraws']
        with self.assertRaisesRegex(KeyError, 'busterDraw'):
            project(shot)

    def test_partial_draw_uses_each_trimmed_piece_and_respects_scene_order(self):
        actor1 = actor('BusterLemon', LEMON, order=2)
        full = project(actor1)
        pieces = [dict(actor1['sprite']['busterDraws'][0], width=4, left=123 + x, pivotX=4 - x)
                  for x in (0, 4)]
        actor1['sprite']['busterDraws'] = pieces
        self.assertEqual(project(actor1), full)
        scene = dict(entities=[actor1], GameplayBrightness=15)
        occluders = {(x, y): 3 if x < 100 else 1 for x, y in full}
        expected = {p: rgb for p, rgb in full.items() if p[0] >= 100}
        self.assertEqual(buster_pixels(scene, (0, 0), occluders=occluders), expected)
        actor1['sprite']['busterDraws'] = pieces[1:]
        self.assertEqual(project(actor1), expected)

    def test_invalid_crop_does_not_wrap_an_atlas_row(self):
        with self.assertRaises(ValueError):
            project(actor('BusterLemon', (-1, 253, 8, 6, 4, 3)))


if __name__ == '__main__':
    unittest.main()
