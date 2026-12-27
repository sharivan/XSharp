"""Isolated checks of the X1 movie reader. No engine, ROM or recordings."""
import struct
import unittest

import movie_scene_globals as globals_reader


def raw(*values):
    return [n << 16 for n in values]


class X1GlobalTests(unittest.TestCase):
    def setUp(self):
        self.data = bytearray(8192)
        self.data[0x1E49] = 2
        struct.pack_into('<6H', self.data, 0x1E56, 126, 131, 192, 197, 0, 512)
        struct.pack_into('<4H', self.data, 0x1E68, 176, 127, 195, 448)
        self.camera = dict(bounds=raw(0, 176, 768, 672), requestedBounds=None,
                           state=dict(size=raw(256, 224), unconstrained=False, focus=None,
                                      previousScroll=raw(127, 195)),
                           transition=dict(left=126 << 16, right=131 << 16,
                                           top=192 << 16, bottom=421 << 16))
        self.row = dict(other=dict(level=dict(game='X1', stage=0), timing={}),
                        player=None, camera=self.camera)

    def observe(self, game='x1'):
        globals_reader.validate(self.row['other'], self.row['player'], 0)
        return globals_reader.measurements(game, self.data, self.row)

    def test_opening_window_and_saved_scroll_are_independent_of_requested_edges(self):
        result = self.observe()
        for name, expected in [('bounds', raw(126, 192, 387, 421)), ('requestedBounds', raw(0, 176, 768, 672)),
                               ('x1PreviousScroll', raw(127, 195))]:
            self.assertEqual(result[name], (expected, expected))
        self.camera['bounds'][0] += 1
        self.camera['transition']['right'] -= 1
        self.camera['state']['previousScroll'][1] -= 1
        result = self.observe()
        for name in ('bounds', 'requestedBounds', 'x1PreviousScroll'):
            self.assertNotEqual(*result[name])

    def test_only_an_explicitly_released_horizontal_pair_uses_the_requested_limits(self):
        self.camera['transition'].update(left=None, right=None)
        struct.pack_into('<2H', self.data, 0x1E56, 0, 512)
        expected = raw(0, 192, 768, 421)
        self.assertEqual(self.observe()['bounds'], (expected, expected))
        del self.camera['transition']['left']
        self.assertNotIn('bounds', self.observe())
        self.assertIn('requestedBounds', self.observe())
        del self.camera['state']['previousScroll']
        self.assertNotIn('x1PreviousScroll', self.observe())

    def test_unknown_follow_state_and_other_titles_never_reuse_x1_work_bytes(self):
        for game in ('x2', 'x3'):
            self.assertFalse(self.observe(game))
        self.data[0x1E49] = 0
        self.assertFalse(self.observe())
        self.data[0x1E49] = 2
        for key, value in [('unconstrained', True), ('size', raw(256, 240)), ('focus', raw(1, 1, 1, 1))]:
            state = self.camera['state']
            previous = state[key]
            state[key] = value
            self.assertFalse(self.observe())
            state[key] = previous
        self.camera['transition']['top'] = None
        self.assertNotIn('bounds', self.observe())
        self.camera['transition']['top'] = False
        with self.assertRaises(ValueError):
            self.observe()

    def test_forward_door_has_its_own_limits_while_free_cameras_still_have_none(self):
        state = self.camera['state']
        state['unconstrained'] = True
        self.assertEqual({}, self.observe())
        state['x1DoorScroll'] = True
        self.camera['target'] = None
        fields = self.observe()
        for name in ('requestedBounds', 'bounds', 'x1PreviousScroll'):
            self.assertEqual(*fields[name])
        state['previousScroll'][0] += 2 << 16
        self.assertNotEqual(*self.observe()['x1PreviousScroll'])
        self.camera['target'] = 'entity:0:1'
        self.assertEqual({}, self.observe())
        self.camera['target'] = None
        state['x1DoorScroll'] = 1
        with self.assertRaises(ValueError):
            self.observe()

    def test_reversed_native_limits_do_not_hide_a_valid_other_pair(self):
        struct.pack_into('<H', self.data, 0x1E56, 132)
        result = self.observe()
        self.assertNotIn('bounds', result)
        self.assertIn('requestedBounds', result)
        struct.pack_into('<H', self.data, 0x1E6E, 175)
        self.assertNotIn('requestedBounds', self.observe())

    def charge(self):
        self.data[0xBA9] = 2
        self.data[0xC03], self.data[0xC2A], self.data[0xC2F] = 3, 2, 0xC2
        self.row['other']['globals'] = dict(logicCounter=0, taskCounter=None, brightness=15,
                                             healthCapacity=0, inventory=None, chargeMapped=True)
        charge = dict(phase=4, countdown=146, paletteTimer=2, paletteLevel=3, paletteIndex=2, soundActive=True)
        self.row['player'] = dict(state=dict(alive=True, player=dict(x1Charge=charge)))
        return charge

    def test_x1_live_selector_is_independent_of_completed_graphics_during_upload_and_exit(self):
        self.charge()
        self.data[0xD2:0xD4] = bytes((4, 4))
        self.data[0x1F08:0x1F0B] = bytes((8, 1, 3))
        actual = self.row['other']['globals']['resourceKey'] = [7, 1, 3]
        for busy in (0x40, 0x50, 0x90, 0xF4):
            self.data[busy] = 2
            result = self.observe()
            self.assertEqual(([8, 1, 3], [7, 1, 3]), result['x1ResourceRequest'])
            self.assertNotIn('resourceKey', result)
            self.data[busy] = 0
        actual[0] = 8
        result = self.observe()
        self.assertEqual(([8, 1, 3], [8, 1, 3]), result['x1ResourceRequest'])
        self.assertEqual(result['x1ResourceRequest'], result['resourceKey'])

        for state in (8, 10):
            self.data[0xD3] = state
            result = self.observe()
            self.assertEqual(([8, 1, 3], [8, 1, 3]), result['x1ResourceRequest'])
            self.assertNotIn('resourceKey', result)
        for address, value in ((0xD2, 0), (0xD3, 2), (0x1F7A, 1), (0xBA9, 0)):
            old = self.data[address]
            self.data[address] = value
            self.assertNotIn('x1ResourceRequest', self.observe())
            self.data[address] = old
        self.row['player']['state']['alive'] = False
        self.assertNotIn('x1ResourceRequest', self.observe())

    def test_charge_level_next_palette_and_cue_use_separate_bytes(self):
        charge = self.charge()
        result = self.observe()
        self.assertEqual(result['x1ChargePaletteLevel'], (3, 3))
        self.assertEqual(result['x1ChargePaletteIndex'], (2, 2))
        self.assertEqual(result['x1ChargeCue'], (True, True))
        charge.update(paletteLevel=2, paletteIndex=0)
        self.data[0xC2F] &= ~64
        result = self.observe()
        self.assertEqual(result['x1ChargePaletteLevel'], (3, 2))
        self.assertEqual(result['x1ChargePaletteIndex'], (2, 0))
        self.assertEqual(result['x1ChargeCue'], (False, True))

    def test_charge_observations_require_the_live_controller_and_the_actual_fields(self):
        charge = self.charge()
        self.data[0xBA9] = 0
        self.assertNotIn('x1ChargePaletteIndex', self.observe())
        self.data[0xBA9] = 2
        self.row['other']['globals']['chargeMapped'] = False
        self.assertNotIn('x1ChargePaletteIndex', self.observe())
        self.row['other']['globals']['chargeMapped'] = True
        for key, invalid in [('paletteIndex', False), ('paletteLevel', 256), ('soundActive', 1)]:
            charge[key] = invalid
            with self.assertRaises(ValueError):
                self.observe()
            del charge[key]
        observed = self.observe()
        self.assertIn('chargeClock', observed)
        self.assertFalse(any(name.startswith('x1Charge') for name in observed))

    def test_x1_facing_uses_the_applied_bit_and_shooting_is_independent_of_charged_ownership(self):
        self.charge()
        state = self.row['player']['state']
        state['direction'] = 4
        state['player'].update(shooting=True, chargedBusterActive=False)
        self.data[0xBA8+2] = 4
        self.data[0xBA8+0x11] = 0x62
        self.data[0xBA8+0x69] = 0
        self.data[0xBA8+0x50] = 0
        self.data[0xBA8+0x6F] = 0
        self.data[0xBA8+0x7D] = 0
        result = self.observe()
        self.assertEqual(result['x1Facing'], (4, 4))
        self.assertEqual(result['x1BusterShooting'], (True, True))
        self.assertEqual(result['x1ChargedBusterActive'], (False, False))
        self.data[0xBA8+0x11] ^= 0x40
        self.data[0xBA8+0x6F] = 0x22
        self.data[0xBA8+0x7D] = 2
        result = self.observe()
        self.assertEqual(result['x1Facing'], (1, 4))
        self.assertEqual(result['x1BusterShooting'], (False, True))
        self.assertEqual(result['x1ChargedBusterActive'], (True, False))

    def test_dash_and_recovery_use_the_applied_flip_and_live_buster_set(self):
        self.charge()
        player = self.row['player']['state']
        for action, phase in ((0x14, 2), (0x20, 0), (0x20, 1)):
            for right in (False, True):
                for shooting in (False, True):
                    with self.subTest(action=action, phase=phase, right=right, shooting=shooting):
                        self.data[0xBAA:0xBAC] = bytes((action, phase))
                        self.data[0xBA8+0x11] = 0x40 if right else 0
                        self.data[0xBA8+0x69] = 0 if right else 0x40
                        self.data[0xBA8+0x6F] = 0 if shooting else 0x22
                        player['direction'] = 1 if right else 4
                        player['player']['shooting'] = not shooting
                        observed = self.observe()
                        self.assertEqual(observed['x1Facing'], (4 if right else 1, player['direction']))
                        self.assertEqual(observed['x1BusterShooting'], (shooting, not shooting))

    def test_dash_observations_exclude_unknown_phases_and_other_weapons(self):
        self.charge()
        player = self.row['player']['state']
        player['direction'] = 4
        player['player']['shooting'] = True
        for action, phase in ((0x14, 0), (0x14, 4), (0x20, 2)):
            self.data[0xBAA:0xBAC] = bytes((action, phase))
            observed = self.observe()
            self.assertNotIn('x1Facing', observed)
            self.assertNotIn('x1BusterShooting', observed)
        self.data[0xBAA:0xBAC] = bytes((0x14, 2))
        self.data[0xBA8+0x33] = 2
        observed = self.observe()
        self.assertIn('x1Facing', observed)
        self.assertNotIn('x1BusterShooting', observed)
        self.data[0xBA8+0x33] = 0
        self.data[0xBA8+0x6F] = 1
        self.assertNotIn('x1BusterShooting', self.observe())

    def test_slide_cells_keep_the_contact_side_separate_from_the_displayed_flip(self):
        self.charge()
        state = self.row['player']['state']
        state['direction'] = 1
        player = state['player']
        player.update(shooting=False, wall=dict(image=0x28), x1=dict(wallSide=1, wallFacing=4))
        self.data[0xBA8+0x11] = 0x62
        self.data[0xBA8+0x6F] = 0x22
        for action, phase, side in ((0x12, 2, 0x4E), (0x10, 0, 0x4F)):
            self.data[0xBAA:0xBAC] = bytes((action, phase))
            self.data[0xBA8+side] = 0
            observed = self.observe()
            self.assertEqual(observed['x1Facing'], (4, 4))
            self.assertEqual(observed['x1WallSide'], (1, 1))
            self.assertEqual(observed['x1BusterShooting'], (False, False))
            self.data[0xBA8+side] = 0x40
            self.data[0xBA8+0x11] ^= 0x40
            observed = self.observe()
            self.assertEqual(observed['x1Facing'], (1, 4))
            self.assertEqual(observed['x1WallSide'], (4, 1))
            self.data[0xBA8+0x11] ^= 0x40
        del player['x1']
        self.assertNotIn('x1Facing', self.observe())
        self.assertNotIn('x1WallSide', self.observe())

    def test_ladder_climb_kick_landing_and_saved_air_controls_use_their_own_state(self):
        self.charge()
        state = self.row['player']['state']
        state['direction'] = 4
        state['player'].update(shooting=False, x1=dict(heartHold=False))
        self.data[0xBA8+0x6F] = 0x22
        for action, phase in ((0x2A, 1), (0x26, 0), (0x26, 1), (0x10, 0),
                              (0x10, 2), (0x10, 4), (0x12, 0), (0x0A, 2)):
            self.data[0xBAA:0xBAC] = bytes((action, phase))
            observed = self.observe()
            self.assertEqual(observed['x1Facing'], (1, 4))
            self.assertEqual(observed['x1BusterShooting'], (False, False))
            self.assertNotIn('x1WallSide', observed)
        self.data[0xBAA:0xBAC] = bytes((0x18, 2))
        self.data[0xBA8+0x6A] = 6
        self.assertNotIn('x1Facing', self.observe())
        self.data[0x1F13:0x1F19] = bytes([1]) * 6
        self.assertEqual(self.observe()['x1Facing'], (1, 4))
        self.assertEqual(self.observe()['x1BusterShooting'], (False, False))
        self.data[0xBA8+0x6A] = 0x2C
        self.assertNotIn('x1BusterShooting', self.observe())

    def test_x1_firing_observations_require_a_known_row_and_supported_weapon(self):
        self.charge()
        state = self.row['player']['state']
        state['direction'] = 1
        state['player'].update(shooting=False, chargedBusterActive=True)
        self.data[0xBA8+0x6F] = 1
        self.assertNotIn('x1BusterShooting', self.observe())
        self.data[0xBA8+0x6F] = 0
        self.data[0xBA8+0x33] = 2
        result = self.observe()
        self.assertIn('x1Facing', result)
        self.assertNotIn('x1BusterShooting', result)
        self.assertNotIn('x1ChargedBusterActive', result)
        self.data[0xBA8+0x33] = 0
        self.data[0xBA8+2] = 0x2C
        result = self.observe()
        self.assertNotIn('x1Facing', result)
        self.assertNotIn('x1BusterShooting', result)
        self.data[0xBA8+2] = 0
        state['player']['shooting'] = 1
        with self.assertRaises(ValueError):
            self.observe()
        state['player']['shooting'] = True
        state['direction'] = False
        with self.assertRaises(ValueError):
            self.observe()

    def test_x1_task_clock_uses_its_own_byte_and_never_derives_a_phase_from_input(self):
        self.row['other']['globals'] = dict(logicCounter=68, taskCounter=255, brightness=15,
                                             healthCapacity=0, inventory=None, chargeMapped=False)
        self.data[0xB9B], self.data[0xB9C] = 255, 68
        self.data[0x9CB] = 77
        self.assertEqual(self.observe()['taskCounter'], (255, 255))
        self.data[0xB9B] = 0
        self.assertEqual(self.observe()['taskCounter'], (0, 255))
        self.row['other']['globals']['taskCounter'] = 0
        result = self.observe()
        self.assertEqual(result['taskCounter'], (0, 0))
        self.assertEqual(result['logicCounter'], (68, 68))
        self.row['other']['level']['game'] = 'X2'
        with self.assertRaises(ValueError):
            self.observe('x2')
        self.row['other']['level']['game'] = 'X1'
        self.row['other']['globals']['taskCounter'] = None
        self.assertIsNone(self.observe().get('taskCounter', (None, None))[1])
