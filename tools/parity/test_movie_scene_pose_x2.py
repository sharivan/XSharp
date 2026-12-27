"""An active X2 scene controller owns its image and remaining ticks."""
import unittest

from compare_movie_scene import managed_pose, x2_controller_fields


class X2PlayerScenePoseTests(unittest.TestCase):
    def test_selected_overlay_precedes_the_underlying_standing_or_falling_clock(self):
        for image, ticks in ((27, 4), (0, 80), (80, 8), (80, 1), (80, 32), (99, 8), (102, 251)):
            state = dict(controllerName='STAND', stand=dict(image=1, ticks=3),
                         x2Scene=dict(image=image, ticks=ticks))
            self.assertEqual(managed_pose(dict(state=dict(player=state)), 'x2'), (image, ticks))
            self.assertEqual(x2_controller_fields(0, 2, state)['rawStateFamily'], (('STAND',), 'STAND'))

    def test_other_games_and_unselected_overlays_use_the_normal_clock(self):
        state = dict(stand=dict(image=1, ticks=3), x2Scene=dict(image=80, ticks=8))
        for game in ('x1', 'x3'):
            self.assertEqual(managed_pose(dict(state=dict(player=state)), game), (1, 3))
        state['x2Scene'] = None
        self.assertEqual(managed_pose(dict(state=dict(player=state)), 'x2'), (1, 3))

    def test_malformed_scene_clock_is_never_a_fallback(self):
        for image, ticks in ((80, 0), (-1, 2), (208, 8), (True, 4), (27, None), (102, 256)):
            state = dict(stand=dict(image=1, ticks=3), x2Scene=dict(image=image, ticks=ticks))
            with self.assertRaisesRegex(ValueError, 'Invalid X2 scene pose'):
                managed_pose(dict(state=dict(player=state)), 'x2')
