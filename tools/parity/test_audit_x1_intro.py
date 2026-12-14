import json
import unittest
from pathlib import Path

from audit_x1_intro import CLIPS
from audit_x1_lifetimes import native_actors, compare


class IntroTests(unittest.TestCase):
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
