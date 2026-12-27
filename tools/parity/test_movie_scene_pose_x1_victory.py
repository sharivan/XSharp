"""The X1 boss exit owns its presentation and clock until viewport culling."""
import unittest

from compare_movie_scene import managed_pose


class X1VictoryPresentationTests(unittest.TestCase):
    @staticmethod
    def player(pose):
        return dict(state=dict(player=dict(
            x1=dict(victory=pose), stand=dict(image=2, ticks=1))))

    def test_exit_uses_the_selected_clock_across_repeated_images(self):
        for image, ticks, cursor in ((0, 80, 0xA378), (3, 2, 0xA39E), (80, 8, 0xA2C5),
                                     (80, 1, 0xA2C8), (80, 48, 0xA2CB), (80, 32, 0xA2CE),
                                     (61, 255, 0xA373), (60, 254, 0xA345)):
            player = self.player(dict(image=image, ticks=ticks, cursor=cursor))
            self.assertEqual((image, ticks), managed_pose(player, 'x1'))

    def test_other_profiles_and_absent_exit_keep_their_own_observation(self):
        player = self.player(dict(image=0, ticks=80, cursor=0xA378))
        for game in ('x2', 'x3'):
            self.assertEqual((2, 1), managed_pose(player, game))
        self.assertEqual((2, 1), managed_pose(self.player(None), 'x1'))

    def test_exit_does_not_fall_back_on_a_bad_clock(self):
        for key, value in (('image', True), ('image', 128), ('ticks', None), ('ticks', 0),
                           ('ticks', 256), ('cursor', -1), ('cursor', 65536)):
            pose = dict(image=0, ticks=80, cursor=0xA378)
            pose[key] = value
            with self.assertRaisesRegex(ValueError, 'Invalid X1 victory pose'):
                managed_pose(self.player(pose), 'x1')
