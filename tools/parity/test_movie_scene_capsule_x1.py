"""Check the owner selected before the ordinary walk/idle rows, without a movie."""
import unittest

from compare_movie_scene import managed_pose


class X1CapsulePresentationTests(unittest.TestCase):
    @staticmethod
    def player(pose):
        return {'state': {'player': {'x1': {'capsule': pose}, 'controllerName': 'STAND',
                                     'request': {'image': 5, 'ticks': 1}}},
                'animation': {'sequence': 'Stand', 'frame': 1, 'timer': 79}}

    def test_selected_wait_and_celebration_outrank_the_underlying_movement_request(self):
        for image, ticks, base in [(0, 80, 0), (1, 4, 5), (2, 8, 10), (27, 4, 15), (80, 32, 0)]:
            for helmet in (0, 1):
                sheet = 'X1/Capsule/' + ('CapsuleCelebrationX1' if image == 80 else 'CapsuleWaitX1')
                pose = dict(image=image, ticks=ticks, sheet=sheet, base=base + helmet)
                player = self.player(pose)
                self.assertEqual(managed_pose(player, 'x1'), (image, ticks))
                for game in ('x2', 'x3'):
                    self.assertEqual(managed_pose(player, game), (5, 1))
        self.assertEqual(managed_pose(self.player(None), 'x1'), (5, 1))

    def test_unrelated_slot_and_invalid_owner_clocks_are_rejected(self):
        pose = dict(image=0, ticks=80, sheet='X1/Capsule/CapsuleWaitX1', base=0)
        for change in [dict(image=1), dict(image=80), dict(ticks=0), dict(ticks=81), dict(ticks=True),
                       dict(base=5), dict(base=False), dict(sheet='X'), dict(image=False)]:
            with self.subTest(change=change), self.assertRaisesRegex(ValueError, 'X1 capsule'):
                managed_pose(self.player(pose | change), 'x1')
