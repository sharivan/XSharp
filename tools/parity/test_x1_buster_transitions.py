"""X1 pre-walk firing and recoil have clocks independent of the expanded atlas."""
import unittest

from compare_movie_scene import managed_pose
from movie_scene_globals import _x1_player


class BusterTransitionTests(unittest.TestCase):
    def setUp(self):
        self.slot = 0xBA8
        self.ram = bytearray(8192)
        self.x = dict(shooting=True, x1=dict())
        self.player = dict(animation=dict(sequence='PreWalking', timer=1),
                           state=dict(direction=1, player=self.x))

    def test_shooting_preparation_and_recoil_use_their_own_live_clocks(self):
        for key, image, ticks in [('preWalkFiring', 0x31, 2), ('recoil', 0x34, 13)]:
            self.x['x1'] = {key: dict(image=image, ticks=ticks)}
            self.assertEqual((image, ticks), managed_pose(self.player, 'x1'))
            self.x['x1'][key]['ticks'] -= 1
            self.assertEqual((image, ticks - 1), managed_pose(self.player, 'x1'))
            self.assertNotEqual((image, ticks - 1), managed_pose(self.player, 'x2'))

    def test_recoil_entry_retains_the_submitted_flip_and_buster_selector(self):
        self.ram[self.slot+2] = 0x0E
        self.ram[self.slot+0x11] = 0x40
        self.x['x1']['recoilFacing'] = 4
        result = _x1_player(self.ram, self.slot, self.player, True)
        self.assertEqual((4, 4), result['x1Facing'])
        self.assertEqual((True, True), result['x1BusterShooting'])
        self.ram[self.slot+3] = 2
        self.ram[self.slot+0x11] = 0
        self.ram[self.slot+0x6F] = 0x22
        result = _x1_player(self.ram, self.slot, self.player, True)
        self.assertEqual((1, 4), result['x1Facing'])
        self.assertEqual((False, True), result['x1BusterShooting'])
        del self.x['x1']['recoilFacing']
        self.assertNotIn('x1Facing', _x1_player(self.ram, self.slot, self.player, True))
        self.ram[self.slot+3] = 4
        self.assertNotIn('x1BusterShooting', _x1_player(self.ram, self.slot, self.player, True))
