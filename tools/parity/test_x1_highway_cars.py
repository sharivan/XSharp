"""Independent X1 passing car artwork and actual submission checks."""
import csv
import hashlib
from pathlib import Path
import unittest

from test_x1_intro_opening_pixels import READ_PNG, VIDEO, first_movie, rgb5
from x1_highway_cars import ASSETS, audit_cars, traffic_models


class HighwayCarTests(unittest.TestCase):
    def test_actual_draw_is_required_even_with_the_right_controller(self):
        scene = bytearray(8192)
        slot = memoryview(scene)[0x1928:0x1948]
        slot[0], slot[1], slot[10], slot[14], slot[22] = 1, 1, 0x21, 0x81, 0x3A
        camera = dict(camera_x=0, camera_y=0)
        draw = dict(left=0, top=0, width=80, height=36, pivotX=44, pivotY=17, mirrored=False)
        traffic = dict(model='Standard', palette='HighwayCarStandard', draws=[draw])
        car = dict(type='HighwayCar', MarkedToRemove=False, Spawning=False, effectSlot=0,
                   sprite=dict(Visible=True, frame=0), traffic=traffic)
        self.assertEqual((1, []), audit_cars([car], scene, camera))
        for obj, key, bad in ((traffic, 'model', 'Original'), (traffic, 'palette', 'RoadAttacker'),
                              (traffic, 'draws', []), (draw, 'pivotX', 43), (draw, 'mirrored', True)):
            with self.subTest(key=key):
                old, obj[key] = obj[key], bad
                self.assertTrue(audit_cars([car], scene, camera)[1])
                obj[key] = old
        self.assertTrue(audit_cars([], scene, camera)[1])
        self.assertTrue(audit_cars([car, car], scene, camera)[1])

    @unittest.skipUnless(VIDEO, 'Set XSHARP_TEST_X1_INTRO_VIDEO')
    def test_native_traffic_including_the_shaded_section(self):
        source, _, hashes = first_movie(Path(VIDEO))
        memory = (source / 'scene.bin').read_bytes()
        with (source / 'frames.csv').open(encoding='utf-8-sig') as stream:
            rows = list(csv.DictReader(stream))
        # Display n+1 latches sample n. Two damaged poses overlap traffic
        # or exhaust on the open highway, so use unobstructed entry crops.
        for tick, model, index, opaque in ((352, 0, 0, 1960), (357, 0, 1, 1997),
                                           (308, 1, 0, 3708), (306, 1, 1, 3774),
                                           (462, 2, 0, 2909), (416, 2, 1, 548), (419, 2, 2, 1169)):
            with self.subTest(tick=tick):
                path = source / f'native-{tick + 1}.png'
                self.assertEqual(hashes[str(tick + 1)], hashlib.sha256(path.read_bytes()).hexdigest().upper())
                width, height, pixels = READ_PNG(path)
                scene = memory[8192 * tick:8192 * (tick + 1)]
                car, = [scene[i:i + 32] for i in range(0x1928, 0x1D08, 32)
                        if scene[i] and scene[i + 10] == 0x21 and scene[i + 22] == 0x3A + model]
                self.assertEqual(index, car[23] & 127)
                level, = [scene[i + 4] for i in range(0x1D08, 0x1E08, 16)
                          if scene[i] and scene[i + 10] == 0x11]
                data = traffic_models()[model]
                w, _, atlas = READ_PNG(ASSETS / f'HighwayCar{data["Name"]}.png')
                frame = data['Frames'][index]
                x = int.from_bytes(car[5:7], 'little') - int(rows[tick]['camera_x']) - frame['Origin'][0]
                y = int.from_bytes(car[8:10], 'little') - int(rows[tick]['camera_y']) - frame['Origin'][1]
                count = 0
                for dy in range(frame['Height']):
                    for dx in range(frame['Width']):
                        color = atlas[(frame['Top'] + dy) * w + frame['Left'] + dx]
                        if not color[3] or not (0 <= x + dx < width and 0 <= y + dy < height):
                            continue
                        r, g, b = rgb5(color)
                        expected = (max(0, r - level), max(0, g - level), max(0, b - (level >> 1)))
                        self.assertEqual(expected, rgb5(pixels[(y + dy) * width + x + dx]), (dx, dy))
                        count += 1
                self.assertEqual(opaque, count)
