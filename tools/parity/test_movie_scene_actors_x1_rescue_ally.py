"""The active $33 slot is initialized before its first charge dispatch."""
import unittest

from test_movie_scene_actors_x1 import entity, observe, record


class RescueAllyMovieTests(unittest.TestCase):
    def test_initialized_zero_image_does_not_require_submission(self):
        zero = entity('XSharp.NPCs.X1.Zero', details=dict(image=0, submitted=False))
        zero['health'] = 127 << 16
        data = record(0x33, phase=2)
        data[39] = 127
        metrics = observe(0xEE8, data, zero)['pools']['enemy']['metrics']
        for metric in ('position', 'lifecycle', 'velocity', 'health', 'image', 'submitted'):
            self.assertEqual(1, metrics[metric]['equal'])
        zero.update(visible=True, animation=dict(frame=18))
        zero['nativeActor']['image'] = data[23] = 4
        data[27] = 4
        metrics = observe(0xEE8, data, zero)['pools']['enemy']['metrics']
        self.assertEqual(1, metrics['velocity']['different'])
        self.assertEqual(1, metrics['image']['equal'])
        self.assertEqual(1, metrics['submitted']['equal'])
        zero['nativeActor'].update(image=18, submitted=True)
        metrics = observe(0xEE8, data, zero)['pools']['enemy']['metrics']
        self.assertEqual(1, metrics['image']['different'])
        self.assertEqual(1, metrics['submitted']['different'])
