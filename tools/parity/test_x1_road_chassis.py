"""Road Attacker draw flags, slot composition and recorded highway poses."""
import csv
import gzip
import hashlib
import json
import os
from pathlib import Path
import runpy
import unittest

if __package__:
    from .x1_road_chassis import audit_chassis
else:
    from x1_road_chassis import audit_chassis


ROOT = Path(__file__).resolve().parents[2]
SHEET = ROOT / 'XSharp.Enemies.X1/Assets/Enemies/RoadAttacker'
READ_PNG = runpy.run_path(str(ROOT / 'tools/Compare-NativeSpritePixels.py'))['read_png']
VIDEO = os.environ.get('XSHARP_TEST_X1_INTRO_VIDEO')
REPLAY = os.environ.get('XSHARP_TEST_X1_INTRO_REPLAY')
MOVIES = {4: 'tascar', 5: 'cars'}
# Logic update, chassis address, tire image, shell image, matching texels,
# texels that change if the tire layer incorrectly covers the shell.
POSES = {4: [(140, 0xEE8, 15, 9, 1719, 29), (150, 0xEE8, 16, 8, 1814, 29),
             (172, 0xEE8, 31, 27, 1174, 0), (174, 0xEE8, 31, 28, 621, 0),
             (178, 0xEE8, 31, 30, 518, 0), (476, 0xEE8, 16, 5, 1823, 29),
             (476, 0xF68, 15, 4, 1017, 15), (978, 0xEE8, 14, 3, 463, 40),
             (984, 0xEE8, 14, 2, 449, 40), (984, 0xF68, 15, 1, 1063, 80)],
         5: [(120, 0xEA8, 16, 5, 1823, 29)]}


def digest(data):
    return hashlib.sha256(data).hexdigest().upper()


def word(record, offset):
    return int.from_bytes(record[offset:offset + 2], 'little')


def screen_part(record, row, art, width, sheet):
    index = record[23] & 127
    frame = art['Frames'][index]
    ox = word(record, 5) - int(row['camera_x'])
    oy = word(record, 8) - int(row['camera_y'])
    geometry = art.get('X1Pieces', {}).get(str(index))
    parts = []
    if geometry:
        for x, y, n in zip(*[iter(geometry)] * 3, strict=True):
            px = ox + (-x - n if record[17] & 64 else x)
            if -16 <= px < 255 and -15 <= oy + y < 224:
                parts.append((px, oy + y, n))
    result = {}
    for y in range(frame['Height']):
        for x in range(frame['Width']):
            color = sheet[(frame['Top'] + y) * width + frame['Left'] + x]
            dx = x - frame['OriginX']
            px = ox + (-dx - 1 if record[17] & 64 else dx)
            py = oy + y - frame['OriginY']
            if color[3] and 0 <= px < 256 and 0 <= py < 224:
                if geometry and px == 255 and not any(x0 <= px < x0+n and y0 <= py < y0+n for x0, y0, n in parts):
                    continue
                result[px, py] = tuple(channel >> 3 for channel in color[:3])
    return result


class RoadChassisTests(unittest.TestCase):
    def test_hidden_wheel_still_counts_with_same_coordinates_as_other_car(self):
        memory = bytearray(8192)
        actors = []
        for slot, visible in [(0xEE8, False), (0xF68, True)]:
            memory[slot:slot+2] = b'\x01\x02'
            memory[slot+10] = 0x11
            memory[slot+14] = 0x81 if visible else 0
            memory[slot+17] = 0x69
            memory[slot+23] = 0x8F
            actors.append(dict(type='RoadAttacker', x=0, y=0, MarkedToRemove=False, Spawning=False,
                               sprite=dict(frame=15, Visible=visible, roadDirection='RIGHT', roadPalette=4,
                                           roadOrder=0 if visible else None)))
        self.assertEqual((2, True), audit_chassis(actors[::-1], memory))
        for key, invalid in [('frame', 16), ('Visible', True), ('roadDirection', 'LEFT'), ('roadPalette', 0)]:
            with self.subTest(key=key):
                broken = [dict(actors[0], sprite={**actors[0]['sprite'], key: invalid}), actors[1]]
                self.assertEqual((2, False), audit_chassis(broken, memory))
        self.assertEqual((2, False), audit_chassis(actors[1:], memory))

    def test_submitted_shell_must_follow_wheels(self):
        memory = bytearray(8192)
        actors = []
        for order, kind in enumerate(('RoadAttacker', 'RoadAttackerBody')):
            slot = 0xE68 + order * 64
            memory[slot], memory[slot+1], memory[slot+10], memory[slot+14] = 1, 2, 0x11 + order, 0x81
            actors.append(dict(type=kind, x=0, y=0, MarkedToRemove=False, Spawning=False,
                               sprite=dict(frame=0, Visible=True, roadDirection='LEFT', roadPalette=0,
                                           roadOrder=order + 1)))
        self.assertEqual((2, True), audit_chassis(actors[::-1], memory))
        for order in (0, 1, None):
            actors[1]['sprite']['roadOrder'] = order
            self.assertEqual((2, False), audit_chassis(actors, memory))

    @unittest.skipUnless(VIDEO, 'Requires both normal-speed Road Attacker movies')
    def test_chassis_and_shell_pixels(self):
        art = json.loads(SHEET.with_suffix('.json').read_bytes())
        width, _, atlas = READ_PNG(SHEET.with_suffix('.png'))
        for clip, name in MOVIES.items():
            folder = Path(VIDEO) / str(clip) / 'normal'
            receipt = ROOT / f'docs/parity/x1-intro/frame-advance-{name}.json'
            reference = json.loads(receipt.read_bytes())
            trace = (folder / 'frames.csv').read_bytes()
            scene = (folder / 'scene.bin').read_bytes()
            hashes = json.loads((folder / 'metadata.json').read_bytes())['screen_sha256']
            ordered = b''.join(bytes.fromhex(hashes[str(k)]) for k in range(reference['frames'] + 1))
            self.assertEqual(reference['orderedImageDigestSHA256'], digest(ordered))
            self.assertEqual(reference['trace_sha256'], digest(trace))
            self.assertEqual(reference['scene_sha256'], digest(scene))
            rows = list(csv.DictReader(trace.decode('utf-8-sig').splitlines()))
            for k, slot, tire_id, body_id, count, covered in POSES[clip]:
                with self.subTest(clip=clip, frame=k, slot=slot):
                    memory = scene[k*8192:(k+1)*8192]
                    car = memory[slot:slot+64]
                    link = word(car, 0x33)
                    shell = memory[link:link+64]
                    self.assertEqual((0x11, 0x12, slot), (car[10], shell[10], word(shell, 0x33)))
                    self.assertEqual((tire_id, body_id), (car[23] & 127, shell[23] & 127))
                    wheels, body = (screen_part(b, rows[k], art, width, atlas) for b in (car, shell))
                    pixels = wheels | body
                    self.assertEqual(count, len(pixels))
                    self.assertEqual(covered, sum(wheels[t] != body[t] for t in wheels.keys() & body.keys()))
                    path = folder / f'native-{k+1}.png'
                    self.assertEqual(hashes[str(k+1)], digest(path.read_bytes()))
                    w, _, screen = READ_PNG(path)
                    actual = {p: tuple(c >> 3 for c in screen[p[1]*w+p[0]][:3]) for p in pixels}
                    self.assertEqual(0, sum(value != actual[p] for p, value in pixels.items()))
            if clip == 4:
                for k, count in [(170, 448), (171, 506), (175, 635)]:
                    with self.subTest(frame=k, edge=True):
                        start = k * 8192 + 0xFA8
                        pixels = screen_part(scene[start:start+64], rows[k], art, width, atlas)
                        self.assertEqual(count, len(pixels))
                        path = folder / f'native-{k+1}.png'
                        self.assertEqual(hashes[str(k+1)], digest(path.read_bytes()))
                        w, _, screen = READ_PNG(path)
                        self.assertTrue(all(tuple(c >> 3 for c in screen[y*w+x][:3]) == value
                                            for (x, y), value in pixels.items()))

    def test_export_keeps_tire_and_driver_parts(self):
        recipes = json.loads((ROOT / 'docs/enemies/x1-art-recipes.json').read_bytes())
        car = next(r for r in recipes if r['Name'] == 'RoadAttacker')
        self.assertEqual(0x1F, car.get('AssemblyId'))
        self.assertEqual([4, 5, 16], car.get('X1PieceFrames'))
        art = json.loads(SHEET.with_suffix('.json').read_bytes())
        self.assertEqual({'4': 63, '5': 75, '16': 27}, {k: len(v) for k, v in art['X1Pieces'].items()})

    @unittest.skipUnless(VIDEO and REPLAY, 'Requires both native movies and a continuous engine replay')
    def test_both_actor_records_and_submission_order(self):
        memory = {clip: (Path(VIDEO) / str(clip) / 'normal/scene.bin').read_bytes() for clip in MOVIES}
        counts = {4: 0, 5: 0}
        seen = {4: 0, 5: 0}
        with gzip.open(Path(REPLAY) / 'scene.jsonl.gz') as stream:
            for line in stream:
                sample = json.loads(line)
                clip, k = sample['clip'], sample['frame']
                if clip not in MOVIES or not k:
                    continue
                seen[clip] += 1
                self.assertEqual(seen[clip], k)
                frame = memory[clip][k*8192:(k+1)*8192]
                count, equal = audit_chassis(sample['entities'], frame)
                self.assertTrue(equal, (clip, k))
                counts[clip] += count
                for tick, slot, tires, body, _, overlap in POSES[clip]:
                    if tick != k or not overlap:
                        continue
                    x = word(frame, slot + 5)
                    orders = {e['type']: e['sprite']['roadOrder'] for e in sample['entities']
                              if e['type'] in ('RoadAttacker', 'RoadAttackerBody') and
                              e['x'] >> 16 == x and not e['Spawning'] and not e['MarkedToRemove']}
                    self.assertLess(orders['RoadAttacker'], orders['RoadAttackerBody'], (clip, k, x))
        self.assertEqual({4: 1170, 5: 489}, seen)
        self.assertEqual({4: 4116, 5: 832}, counts)
