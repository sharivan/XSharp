"""X2 $09CE is a posted scheduler signal, independent of player activity."""
import unittest

import movie_scene_globals as scene


class X2DisplayPost(unittest.TestCase):
    def setUp(self):
        self.ram = bytearray(8192)
        self.player = dict(state=dict(alive=False))
        self.values = dict(logicCounter=0, taskCounter=None, inventory=None, brightness=0,
                           healthCapacity=0, chargeMapped=False)
        self.other = dict(timing={}, level=dict(game='X2', stage=1), globals=self.values)

    def read(self):
        scene.validate(self.other, self.player, 0)
        return scene.measurements('x2', self.ram, dict(other=self.other, player=self.player))

    def test_unsupported_or_old_traces_do_not_claim_a_cleared_post(self):
        self.assertNotIn('x2DisplayPost', self.read())
        self.values['x2DisplayPost'] = None
        self.assertNotIn('x2DisplayPost', self.read())

    def test_compare_the_whole_byte_even_before_player_dispatch(self):
        self.values['x2DisplayPost'] = True
        for native in (0, 1, 255):
            self.ram[0x9CE] = native
            self.assertEqual((native, 255), self.read()['x2DisplayPost'])
        self.values['x2DisplayPost'] = False
        self.assertEqual((255, 0), self.read()['x2DisplayPost'])

    def test_reject_numeric_and_foreign_signals(self):
        for value in (0, 1, 255, 'true'):
            self.values['x2DisplayPost'] = value
            with self.assertRaisesRegex(ValueError, 'Invalid diagnostic globals'):
                self.read()
        self.values['x2DisplayPost'] = False
        self.other['level']['game'] = 'X3'
        with self.assertRaisesRegex(ValueError, 'Invalid diagnostic globals'):
            self.read()
