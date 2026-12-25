import csv
import hashlib
import json
import unittest
from pathlib import Path

from audit_x1_intro import CLIPS
from audit_x1_lifetimes import native_actors, compare


class IntroTests(unittest.TestCase):
    def test_bee_blader_flight_and_lock_windows(self):
        path = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/bee-blader.csv'
        with path.open() as stream:
            rows = [list(map(int, r.values())) for r in csv.DictReader(stream)]
        # The two original recordings include one pending slot before each initialized lifetime.
        series = 'clip,frame,rng\n' + ''.join(f'{r[0]},{r[1]},{r[-1]}\n' for r in rows)
        self.assertEqual(hashlib.sha256(series.encode('ascii')).hexdigest(),
                         '5ca07c6cb278a9f6f5978f426a5ba308fa67508c6f8aeb6dcb8c0e1d996229f4')
        for clip, first, last, lock, stalls in ((0, 2031, 2411, 2564, 6), (1, 328, 685, 3204, 7)):
            pending, *flight = [r for r in rows if r[0] == clip]
            self.assertEqual(pending[1], first - 1)
            self.assertEqual(pending[4:7], [0, 0, 0])
            self.assertEqual(pending[7], flight[0][7])
            self.assertEqual(pending[10], (4, 128)[clip])
            self.assertEqual(pending[14:16], [0, 6912])
            self.assertEqual([r[1] for r in flight], list(range(first, last + 1)))
            self.assertEqual(sum(r[4] for r in flight), 32)
            self.assertEqual({tuple(r[14:16]) for r in flight[:-1]}, {(lock, lock)})
            self.assertEqual(flight[-1][14:16], [0, 6912])
            held = [(a, b) for a, b in zip(flight, flight[1:]) if a[2] == b[2]]
            self.assertEqual(len(held), stalls)
            for a, b in held:
                self.assertEqual(a[5:], b[5:])

    def test_carrier_background_transfers_and_stalled_updates(self):
        path = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/carrier-background.csv'
        with path.open() as stream:
            rows = [list(map(int, r.values())) for r in csv.DictReader(stream)]
        self.assertEqual([r[1] for r in rows if not r[8]], list(range(931, 965)))
        self.assertEqual([r[1] for r in rows if r[9]], [*range(1549, 1565), *range(2146, 2149)])
        self.assertEqual([r[6] for r in rows[:35]], [2691]*17 + [2947]*17 + [2691])
        self.assertEqual([r[7] for r in rows[:34]], list(range(592, 335, -16))*2)
        self.assertEqual({r[0] for r in rows}, {4, 5, 6})
        for i, (clip, frame, x, y, sx, sy, bx, by, visible, held) in enumerate(rows[35:], 35):
            self.assertEqual(visible, 1)
            if held:
                self.assertEqual(rows[i-1][6:8], [bx, by])
            else:
                self.assertEqual((bx + sx - x, by + sy - y), (2848, 336), (clip, frame))

    def test_rescue_signals_follow_the_intervention(self):
        path = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/rescue.csv'
        with path.open() as stream:
            rows = [{k: int(v) for k, v in row.items()} for row in csv.DictReader(stream)]
        self.assertEqual([r['frame'] for r in rows], list(range(1303, 2017)))
        for key, expected in {
            'phase': [(1547, 28), (1936, 30), (1957, 32), (1974, 34)],
            'carrierStep': [(1548, 16), (1744, 18), (1834, 20)],
            'allyPhase': [(1526, 10), (1626, 2), (1734, 0), (1957, 6)],
            'playerPhase': [(1547, 46), (1957, 50)],
            'stun': [(1548, 0)]
        }.items():
            self.assertEqual([(b['frame'], b[key]) for a, b in zip(rows, rows[1:])
                              if a[key] != b[key]], expected, key)
        self.assertEqual([b['frame'] for a, b in zip(rows, rows[1:])
                          if a['clock'] == b['clock']], list(range(1550, 1566)))

    def test_encounter_opening_through_capture_camera(self):
        path = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/encounter-opening.csv'
        with path.open() as stream:
            frames = {int(r['frame']): {k: int(v) for k, v in r.items()} for r in csv.DictReader(stream)}
        self.assertEqual(list(frames), list(range(637, 989)))
        changes = [(f, row['phase'], row['step']) for f, row in frames.items()
                   if f == 637 or (row['phase'], row['step']) !=
                   (frames[f-1]['phase'], frames[f-1]['step'])]
        self.assertEqual(changes, [(637, 4, 0), (639, 24, 0), (640, 24, 2), (683, 24, 4),
                                   (692, 4, 0), (693, 14, 0), (694, 14, 1), (739, 24, 0),
                                   (740, 24, 2), (783, 24, 4), (792, 4, 0), (793, 6, 0),
                                   (794, 6, 1), (812, 26, 0), (813, 26, 2), (933, 26, 4),
                                   (962, 26, 6), (988, 26, 8)])
        self.assertEqual([f for f, r in frames.items() if r['hit']], [680, 691])
        for slot, start in [('shot1', 692), ('shot2', 792)]:
            self.assertEqual(next(f for f, r in frames.items() if r[slot] >= 0), start)
            for axis, offset in [('X', 22), ('Y', 30)]:
                self.assertEqual(frames[start][slot + axis] // 256,
                                 frames[start - 1][axis.lower() + '256'] // 256 - offset)
        for f in range(694, 782):
            self.assertEqual(frames[f]['shot1X'], frames[f-1]['shot1X'] - 501)
            self.assertEqual(frames[f]['shot1Y'], frames[f-1]['shot1Y'] + 99)
        self.assertEqual([f for f, r in frames.items() if r['shot1'] == 2], list(range(781, 989)))
        self.assertEqual([f for f, r in frames.items() if r['playerPhase'] == 46 and r['stunned']],
                         list(range(781, 976)))
        self.assertEqual([f for f, r in frames.items() if r['playerPhase'] == 48], list(range(976, 989)))
        self.assertEqual(next(f for f in range(793, 989) if frames[f]['shot2'] < 0), 946)
        self.assertEqual([f for f, r in frames.items() if r['capture'] & 128], list(range(812, 989)))

    def test_passenger_entry_and_player_release(self):
        path = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/passenger.csv'
        with path.open() as stream:
            rows = [tuple(map(int, row)) for row in list(csv.reader(stream))[1:]]
        self.assertEqual([r[0] for r in rows], list(range(211, 638)))
        self.assertEqual([r[:1] + r[2:4] for p, r in zip(rows, rows[1:]) if p[2:4] != r[2:4]],
                         [(212, 0, 1), (295, 2, 0), (296, 2, 1), (319, 36, 0), (320, 36, 2),
                          (377, 36, 4), (392, 36, 6), (568, 36, 8), (637, 4, 0)])
        self.assertEqual([r[0] for p, r in zip(rows, rows[1:]) if p[1] == r[1]], list(range(629, 638)))
        self.assertEqual({r[4] for r in rows}, {7490 * 256 + 244})
        self.assertEqual([r[0] for r in rows[1:] if r[9]], list(range(376, 638)))
        self.assertEqual({r[5] for r in rows[1:] if r[9]}, {414 * 256 + 38})
        self.assertEqual([r[0] for r in rows if not r[10]], [637])

    def test_intro_recoil_entry(self):
        path = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/recoil.csv'
        with path.open() as stream:
            rows = [tuple(map(int, row)) for row in list(csv.reader(stream))[1:]]
        self.assertEqual([r[:2] for r in rows[::3]],
                         [(0, 2095), (0, 2187), (1, 401), (1, 493), (4, 543), (4, 637), (4, 813)])
        for hit, start, move in zip(rows[::3], rows[1::3], rows[2::3]):
            self.assertEqual(hit[2:5], (0, 14, 0))
            self.assertEqual(start[2:5], (1, 14, 2))
            self.assertEqual(move[2:5], (2, 14, 2))
            self.assertEqual((abs(start[5]), start[6]), (138, 512))
            self.assertEqual(move[5:], (start[5], 448))

    def test_road_shots_use_the_pre_camera_display_window(self):
        path = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/road-shots.csv'
        with path.open() as stream:
            rows = [tuple(map(int, row)) for row in list(csv.reader(stream))[1:]]
        self.assertEqual(len(rows), 613)
        last = {}
        for spawn, slot, frame, cx, cy, x, y, live in rows:
            self.assertEqual(bool(live), -32 <= x // 256 - cx < 288 and -16 <= y // 256 - cy < 240)
            if spawn in last:
                self.assertEqual(last[spawn][0], slot)
                self.assertEqual(last[spawn][2:], (x - 1024, y, 1))
            else:
                self.assertEqual(frame, spawn + 1)
            last[spawn] = slot, frame, x, y, live
        self.assertEqual({spawn: row[1] for spawn, row in last.items() if not row[4]},
                         {243: 244, 330: 331, 334: 448, 421: 535, 425: 520,
                          515: 599, 549: 609, 618: 699, 709: 780})

    def test_road_rider_transitions_and_subpixels(self):
        path = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/road-rider.csv'
        with path.open() as stream:
            rows = [tuple(map(int, row)) for row in list(csv.reader(stream))[1:]]
        self.assertEqual([row[0] for row in rows], list(range(604, 686)))
        self.assertEqual([(b[0], b[5]) for a, b in zip(rows, rows[1:]) if a[5] != b[5]],
                         [(605, 1), (637, 0), (639, 1), (684, 0)])
        self.assertEqual(rows[0][1:3], (1654698, 105536))
        self.assertEqual(rows[-1][1:3], (1697976, 107072))
        self.assertEqual(rows[639 - 604][3:5], (-138, 448))
        self.assertEqual([(b[0], b[6]) for a, b in zip(rows, rows[1:]) if a[6] != b[6]],
                         [(643, 0), (670, 1)])
        self.assertEqual([b[0] for a, b in zip(rows, rows[1:]) if a[9] != b[9]], [637])
        self.assertEqual(rows[637 - 604][7:10], (14, 0, 4))
        self.assertEqual(rows[638 - 604][7:10], (14, 2, 4))
        self.assertEqual(rows[636 - 604][9:11], (5, 0))
        self.assertEqual(rows[668 - 604][10], 60)
        self.assertEqual([r[0] for r in rows if r[11]], list(range(618, 686)))
        self.assertEqual(tuple(v % 256 for v in rows[0][-2:]), (40, 152))
        self.assertEqual(rows[618 - 604][-2:], (6493 * 256 + 40, 423 * 256 + 152))
        for frame, *_, x, y in rows[618 - 604:]:
            self.assertEqual((x, y), (1662248 + max(0, frame - 619) * 1024, 108440))

    def test_delivered_car_slot_reuse_and_destruction(self):
        path = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/delivered-combat.csv'
        with path.open() as stream:
            rows = list(csv.DictReader(stream))
        self.assertEqual(len(rows), 376)
        self.assertEqual([(int(r['frame']), int(r['x256']) & 255, int(r['y256']) & 255)
                          for r in rows if r['tick'] == '0'], [(46, 212, 6), (291, 4, 182)])
        self.assertEqual([(int(r['frame']), int(r['credit'])) for r in rows if r['active'] == '0'],
                         [(236, 1), (475, 2)])
        self.assertEqual([int(r['frame']) for r in rows if int(r['damage'])],
                         [159, 176, 181, 191, 199, 208, 211, 216, 220,
                          416, 425, 436, 440, 444, 448, 451, 455, 459])

    def test_delivery_fire_button_edges(self):
        path = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/delivery-input.csv'
        with path.open() as stream:
            edges = [(int(r['frame']), int(r['held'])) for r in csv.DictReader(stream)]
        self.assertEqual([held for _, held in edges], [1, 0] * 26)
        self.assertEqual([(a, b) for (a, _), (b, _) in zip(edges[::2], edges[1::2])
                          if b - a >= 30], [(23, 151), (228, 415)])

    def test_delivery_launch_anchors_and_slot_reuse(self):
        path = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/delivery-launches.csv'
        with path.open() as stream:
            launches = list(csv.DictReader(stream))
        self.assertEqual(len(launches), 26)
        self.assertEqual([int(r['frame']) for r in launches if r['kind'] == '3'], [151, 415])
        self.assertEqual([(int(r['frame']), int(r['anchorY256']) // 256, int(r['pose']))
                          for r in launches if r['frame'] in ('425', '436')], [(425, 434, 12), (436, 433, 10)])
        end = {}
        for r in launches:
            self.assertLess(end.get(r['slot'], 0), int(r['frame']))
            end[r['slot']] = int(r['end'])
        self.assertEqual(set(map(int, end)), {0x1228, 0x1268, 0x12A8})

    def test_delivery_shot_geometry_predicts_damage_frames(self):
        root = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro'
        with (root / 'delivered-combat.csv').open() as stream:
            cars = {int(r['frame']): r for r in csv.DictReader(stream)}
        with (root / 'delivery-shots.csv').open() as stream:
            shots = list(csv.DictReader(stream))
        self.assertEqual(len(shots), 229)
        contacts = []
        for shot in shots:
            frame = int(shot['frame'])
            car = cars[frame]
            # Phase 8 retains the graphics during the destruction bursts.
            if not int(car['active']) or int(car['phase']) == 8:
                continue
            stripped = 178 <= frame < 236 or frame >= 427
            y, w, h = (2, 28, 8) if stripped else (-2, 24, 12)
            # Left-facing $86:BE9C boxes and the ordinary $86:BE1D lemon.
            charged = int(shot['kind']) == 3
            x, a, b = [(0, 9, 11), (-4, 13, 11), (4, 18, 17), (1, 21, 17)][int(shot['box'])] if charged else (0, 4, 4)
            dx = int(shot['x256']) // 256 + x - int(car['x256']) // 256
            dy = int(shot['y256']) // 256 - int(car['y256']) // 256 - y
            if abs(dx) <= w + a and abs(dy) <= h + b:
                contacts.append((frame, 4 if charged else 1))
        self.assertEqual(contacts, [(f, int(c['damage'])) for f, c in cars.items() if int(c['damage'])])

        with (root / 'delivery-impacts.csv').open() as stream:
            impacts = [tuple(map(int, row)) for row in list(csv.reader(stream))[1:]]
        self.assertEqual([row[0] for row in impacts], [f + 1 for f, damage in contacts if damage == 1])
        self.assertEqual(impacts[0], (177, 7241, 406))
        with (root / 'delivery-camera.csv').open() as stream:
            cameras = {int(r['frame']): int(r['left']) for r in csv.DictReader(stream)}
        self.assertEqual((cameras[459], cameras[460]), (7187, 7192))

    def test_player_hold_crosses_save_boundary_and_ends_after_ascent(self):
        path = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/player-hold.json'
        hold = json.loads(path.read_text())
        self.assertEqual(hold['begin'], [5, 478, 93])
        self.assertEqual(hold['ascent_end'], [6, 623, 204])
        self.assertEqual(hold['release'], [6, 637, 209])
        self.assertEqual(hold['landing_ticks'], 5)
        self.assertEqual(hold['held_samples'], 648)
        self.assertEqual(hold['position256'], [7318 * 256 + 26, 431 * 256 + 122])

    def test_carrier_return_signals(self):
        path = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/return.csv'
        with path.open() as stream:
            rows = list(csv.DictReader(stream))
        self.assertEqual(len(rows), 2070)
        self.assertEqual(sum(a['clock'] == b['clock'] for a, b in zip(rows, rows[1:])), 29)
        transitions = [(int(r['frame']), int(r['step'])) for p, r in zip(rows, rows[1:])
                       if p['step'] != r['step']]
        self.assertEqual(transitions, [(1548, 16), (1744, 18), (1834, 20), (2017, 22), (2200, 24)])
        self.assertEqual([r['frame'] for r in rows if r['finished'] == '1'], ['2693'])

    def test_carrier_handoff_clock_and_boss_entry(self):
        path = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/handoff.csv'
        with path.open() as stream:
            rows = list(csv.DictReader(stream))
        self.assertEqual(len(rows), 636)
        self.assertEqual(sum(a['clock'] == b['clock'] for a, b in zip(rows, rows[1:])), 11)
        first = next(r for r in rows if r['boss'] == '1')
        self.assertEqual((first['clip'], first['frame']), ('6', '211'))

    def test_carrier_camera_closes_after_scroll_across_save_boundary(self):
        path = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/handoff-camera.csv'
        with path.open() as stream:
            rows = [tuple(map(int, row)) for row in list(csv.reader(stream))[1:]]
        self.assertEqual(len(rows), 50)
        self.assertEqual(rows[10][:3], (5, 489, 7210))
        self.assertEqual(rows[11][:3], (6, 1, 7212))
        for tick, (_, _, left, lower, upper, target_min, target_max) in enumerate(rows):
            self.assertEqual((target_min, target_max), (7286, 7286))
            self.assertEqual(left, min(7190 + 2 * tick, target_min))
            self.assertEqual((lower, upper), (min(left + 2, target_min), target_max))

    def test_encounter_camera_sources_and_recall_clock(self):
        path = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/encounter-camera.csv'
        with path.open() as stream:
            rows = [tuple(map(int, row)) for row in list(csv.reader(stream))[1:]]
        self.assertEqual(len(rows), 68)
        self.assertEqual([r for r in rows if r[1]], [
            (813, 1, 7331, 7331, 7286, 7284, 7284, 7203, 7203, 0),
            (1674, 1, 7314, 7347, 7203, 7205, 7205, 7251, 7251, 110)])
        for row in rows:
            self.assertEqual(row[5], row[6])
            self.assertEqual(row[7], row[8])
        self.assertEqual(rows[42][0:5], (855, 0, 7331, 7331, 7203))
        self.assertEqual(rows[-1][4], 7251)

    def test_vehicle_fragment_samples(self):
        path = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/debris.csv'
        with path.open() as stream:
            rows = list(csv.DictReader(stream))
        self.assertEqual(len(rows), 1652)
        self.assertEqual(sum(int(r['active']) for r in rows), 1604)
        self.assertEqual(sum(int(r['draw']) for r in rows), 760)
        outside = []
        for r in rows:
            if r['active'] == '0' or r['age'] == '0':
                continue
            x = int(r['x256']) // 256 - int(r['relativeLeft'])
            y = int(r['y256']) // 256 - int(r['relativeTop'])
            if not (-32 <= x < 288 and -16 <= y < 240):
                outside.append(r)
        self.assertEqual(len(outside), 26)
        self.assertTrue(all(r['draw'] == '0' for r in outside))
        for frame, count in [(28, 12), (177, 6), (209, 6), (221, 12), (426, 6), (449, 6), (460, 12)]:
            slots = [r['slot'] for r in rows if int(r['frame']) == frame and r['age'] == '0']
            self.assertEqual(len(set(slots)), count)

    def test_road_drop_lifetimes_and_display_across_vile_boundary(self):
        path = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/road-drops.csv'
        with path.open() as stream:
            rows = [{k: int(v) for k, v in r.items()} for r in csv.DictReader(stream)]
        self.assertEqual([(r['clip'], r['frame']) for r in rows],
                         [(4, i) for i in range(966, 1171)] + [(5, i) for i in range(1, 490)] +
                         [(6, i) for i in range(1, 21)])
        self.assertTrue(all(a['seed'] == b['previousSeed'] for a, b in zip(rows, rows[1:])))
        self.assertEqual([(r['frame'], r['carX'] // 256, r['delivered']) for r in rows if r['carY']],
                         [(1121, 7263, 0), (28, 6979, 0), (221, 7223, 1), (460, 7286, 1)])
        self.assertEqual([(r['frame'], r['seed'] & 255) for r in rows if r['retired']],
                         [(1136, 68), (43, 212), (236, 238), (475, 139)])
        self.assertEqual([r['kind'] for r in rows], [0] * 247 + [2] * 3 + [0] * 190 + [1] * 273 + [0])
        self.assertEqual([r['phase'] for r in rows[247:251]], [0, 2, 4, 0])
        self.assertEqual([r['phase'] for r in rows[-3:]], [2, 4, 0])
        supported = [r for r in rows if r['kind'] == 1 and r['motion'] == 4]
        self.assertEqual([r['remaining'] for r in supported], list(range(240, -1, -1)))
        self.assertEqual({(r['y'], r['upward']) for r in supported}, {(441 * 256 + 239, -880)})
        self.assertEqual([r['draw'] for r in supported], [1] * 182 + [0, 1] * 29 + [0])

    def test_all_three_road_attacker_burst_sequences(self):
        path = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/bursts.csv'
        with path.open() as stream:
            bursts = [tuple(map(int, row)) for row in list(csv.reader(stream))[1:]]
        self.assertEqual([(frame, tick, x - cx, y - cy) for frame, tick, _, _, cx, cy, x, y in bursts],
                         [(first + tick - 1, tick, dx, 0) for first in (29, 222, 461)
                          for tick, dx in ((1, 0), (5, -16), (10, 8), (15, -8))])

    def test_intro_enemy_events_are_included_in_parity_counts(self):
        for code, name in [(0x0F, 'Crusher'), (0x11, 'RoadAttacker'), (0x22, 'BeeBlader'),
                           (0x27, 'BallDeVoux'), (0x29, 'GunVolt')]:
            frame = bytearray(8192)
            frame[0xe68] = 1
            frame[0xe72] = code
            (_, kind, _, x, y), = native_actors(frame)
            self.assertEqual(kind, name)
            record = dict(kind=kind, x=x, y=y, spawn=100, active=101, despawn=110)
            self.assertEqual(compare([record], [])['spawn']['onlyOriginal'], [(name, x, y, 100)])

    def test_captures_cover_both_encounters_and_all_seven_movies(self):
        folder = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro'
        for i, count in enumerate([2415, 703, 1108, 349, 1170, 489, 3107]):
            capture = json.loads((folder / f'{i}.json').read_text())
            self.assertEqual(capture['source']['movie'], f'X1 Intro Stage ({CLIPS[i]}).bk2')
            self.assertEqual(capture['source']['frames'], count)
            if i < 2:
                bee, = [a for a in capture['actors'] if a['kind'] == 'BeeBlader']
                self.assertEqual((bee['spawn'], bee['active'], bee['despawn']),
                                 [(2030, 2031, 2411), (327, 328, 685)][i])
                self.assertEqual([t[3:5] for t in capture['transitions'] if t[2] == 'BeeBlader'],
                                 [[0, 0], [2, 0], [4, 0], [6, 0], [8, 0], [8, 1],
                                  [14, 0], [14, 2], [14, 4], [14, 6]])
