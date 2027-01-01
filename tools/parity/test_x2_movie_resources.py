"""X2 stage bindings and requests crossing busy graphics slots."""
import unittest

import movie_scene_globals as scene


class X2MovieResources(unittest.TestCase):
    def setUp(self):
        self.ram = bytearray(8192)
        self.ram[0xD0:0xD4] = bytes((2, 4, 4, 0))
        self.ram[0x9D9] = 2
        self.ram[0x1FAD] = 1
        self.ram[0x1F18:0x1F1C] = bytes((3, 0, 1, 8))
        self.player = dict(state=dict(alive=True))
        self.values = dict(logicCounter=0, taskCounter=None, inventory=None,
                           brightness=15, healthCapacity=0, chargeMapped=False, x2ResourceRequest=[3, 0, 1])
        self.other = dict(timing={}, level=dict(game='X2', stage=1), globals=self.values)

    def read(self):
        scene.validate(self.other, self.player, 0)
        return scene.measurements('x2', self.ram, dict(other=self.other, player=self.player))

    def test_old_traces_cannot_establish_a_request(self):
        del self.values['x2ResourceRequest']
        fields = self.read()
        self.assertEqual(fields['x2ResourceRequest'], ([3, 0, 1], None))
        self.assertEqual(fields['x2IdleResourceKey'], ([3, 0, 1], None))
        self.assertNotIn('resourceKey', fields)

    def test_busy_object_background_and_decoder_preserve_the_requested_selection(self):
        self.ram[0x41] = self.ram[0x51] = self.ram[0x91] = 1
        self.assertEqual(self.read()['x2IdleResourceKey'], ([3, 0, 1], [3, 0, 1]))
        self.values['x2ResourceRequest'] = [0, 0, 1]
        for address in (0x40, 0x50, 0x90, 0xF4, 0xF5):
            self.ram[address] = 1
            fields = self.read()
            self.assertEqual(fields['x2ResourceRequest'], ([3, 0, 1], [0, 0, 1]))
            self.assertNotIn('x2IdleResourceKey', fields)
            self.ram[address] = 0

    def test_only_the_active_stage_dispatch_owns_this_triple(self):
        for address in (0xD0, 0xD1, 0xD2, 0xD3, 0x9D9, 0x1FAD):
            self.ram[address] ^= 1
            fields = self.read()
            self.assertNotIn('x2ResourceRequest', fields)
            self.assertNotIn('x2IdleResourceKey', fields)
            self.ram[address] ^= 1
        self.player['state']['alive'] = False
        self.assertNotIn('x2ResourceRequest', self.read())

    def test_a_present_key_requires_exactly_three_bytes_and_the_right_game(self):
        for value in ([True, 0, 1], [0, -1, 0], [0, 0, 256], [0, 0], '030001'):
            self.values['x2ResourceRequest'] = value
            with self.assertRaisesRegex(ValueError, 'Invalid diagnostic globals'):
                self.read()
        self.values['x2ResourceRequest'] = [3, 0, 1]
        self.other['level']['game'] = 'X3'
        with self.assertRaisesRegex(ValueError, 'Invalid diagnostic globals'):
            self.read()
