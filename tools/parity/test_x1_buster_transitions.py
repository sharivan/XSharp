"""X1 pre-walk firing and recoil have clocks independent of the expanded atlas."""
import unittest

from compare_movie_scene import managed_pose
from movie_scene_globals import FIELDS, _x1_player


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

    def test_firing_timer_compares_live_counts_including_recoil_zero(self):
        self.assertIn('x1BusterTimer', FIELDS)
        for action, phase, saved, actual in [(2, 2, 15, 14), (6, 0, 16, 16), (14, 2, 0, 0), (0, 0, 0, 1)]:
            self.ram[self.slot+2:self.slot+4] = bytes([action, phase])
            self.ram[self.slot+0x50] = saved
            self.x['x1']['busterTimer'] = actual
            result = _x1_player(self.ram, self.slot, self.player, True)
            self.assertEqual((saved, actual), result['x1BusterTimer'])
        self.ram[self.slot+0x6F] = 0x22
        result = _x1_player(self.ram, self.slot, self.player, True)
        self.assertEqual((False, True), result['x1BusterShooting'])
        self.assertNotIn('x1BusterTimer', result)

    def test_firing_timer_rejects_invalid_counts_and_skips_unowned_bytes(self):
        def read(mapped=True):
            return _x1_player(self.ram, self.slot, self.player, mapped)

        self.assertNotIn('x1BusterTimer', read())
        for bad in (True, -1, 17, '0'):
            self.x['x1']['busterTimer'] = bad
            with self.assertRaises(ValueError):
                read()
        self.x['x1']['busterTimer'] = 0
        self.x['shooting'] = False
        with self.assertRaises(ValueError):
            read()
        self.x['shooting'] = True
        self.assertNotIn('x1BusterTimer', read(False))
        self.ram[self.slot+0x33] = 2
        self.assertNotIn('x1BusterTimer', read())
        self.ram[self.slot+0x33] = 0
        self.ram[self.slot+2] = 0x18
        self.assertNotIn('x1BusterTimer', read())
        self.x['x1']['busterTimer'] = None
        self.x['shooting'] = False
        self.ram[self.slot+2] = 0
        self.assertNotIn('x1BusterTimer', read())
