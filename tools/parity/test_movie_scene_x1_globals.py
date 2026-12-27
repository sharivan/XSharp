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
