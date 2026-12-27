"""A boarding clamp uses a distinct motion phase and animation clock."""
import unittest

from test_movie_scene_actors_x1 import entity, observe, record


class BoardingClampMovieSceneTests(unittest.TestCase):
    def test_hidden_initialization_and_held_open_clock(self):
        for phase, timer, image, cursor, remaining, flags in (
                (0, 84, 0, 0xB796, 4, 0), (2, 0, 5, 0xB7AE, 2, 128),
                (4, 60, 5, 0xB7AE, 1, 128), (6, 0, 3, 0xB7C7, 4, 0),
                (8, 42, 0, 0xB7D3, 3, 131)):
            with self.subTest(phase=phase):
                details = dict(phase=phase, timer=timer, image=image, cursor=cursor,
                               remaining=remaining, flags=flags)
                actor = entity('XSharp.Enemies.X1.IntroBoardingClamp', details=details, visible=bool(phase))
                actor['animation'] = dict(frame=image)
                native = record(0x2D, phase=1, parameter=128, size=32)
                native[2], native[14], native[15], native[16] = phase, 129 if phase else 0, flags, timer
                native[19], native[23] = remaining, image | 128
                native[20:22] = cursor.to_bytes(2, 'little')
                fields = observe(0x1988, native, actor)['pools']['effect']['metrics']
                for field in ('position', 'lifecycle', 'visible', 'phase', 'clampTimer', 'image',
                              'controllerImage', 'imageTimer', 'animationCursor', 'animationFlags'):
                    self.assertEqual(1, fields[field]['equal'], field)
                self.assertNotIn('parameter', fields)
                actor['nativeActor'].update(phase=phase ^ 2, timer=timer ^ 1, image=image ^ 1)
                fields = observe(0x1988, native, actor)['pools']['effect']['metrics']
                for field in ('phase', 'clampTimer', 'controllerImage'):
                    self.assertEqual(1, fields[field]['different'], field)
                self.assertEqual(1, fields['image']['equal'])
