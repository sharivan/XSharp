"""X2 air actions and the item pass that holds and restores them."""
import unittest

from compare_movie_scene import x2_controller_fields


def player(name='FALL', *, dash='Inactive', burner=False, hold=False, game='X2', upward=False):
    return dict(controllerName=name, x2Dispatch=dict(heartHold=hold, airBurner=burner, dashPhase=dash,
                                                     dashGame=game, upward=upward))


def pickup(burner, release):
    data = bytearray(8192)
    data[0xA42], data[0xA7E] = (0x5E, 1) if burner else (8, 2)
    data[0x1F4F] = 6
    data[0x1FD3] = 0xB7
    data[0x1522:0x1524] = bytes((11, 1))
    if release:
        data[0x1518:0x151C] = bytes((1, 4, 6, 6))
        data[0xA7B] = data[0xA42] | 128
        data[0xA7D] = 128
    else:
        data[0x1518:0x151C] = bytes((129, 2, 6, 2))
        data[0xA46] = 1
        data[0x1F25:0x1F2C] = bytes([1]) * 7
    return data


class X2PlayerDispatcherTests(unittest.TestCase):
    def test_two_air_shots_include_request_and_running_steps(self):
        for state, name in ((0x4E, 'AIR_ARM_FIRST'), (0x50, 'AIR_ARM_SECOND')):
            observed = dict(controllerName='FALL', arm=dict(active=True, air=True, second=state == 0x50))
            for step in (0, 2):
                fields = x2_controller_fields(state, step, observed)
                self.assertEqual(((name,), name), fields['controllerFamily'])
                self.assertNotIn('rawStateFamily', fields)
            self.assertEqual({}, x2_controller_fields(state, 1, observed))
            observed['arm']['air'] = False
            self.assertNotEqual(name, x2_controller_fields(state, 2, observed)['controllerFamily'][1])

    def test_air_dash_recovery_and_burner_use_separate_owners(self):
        for state, name, observed in ((0x54, 'AIR_DASH', player(dash='Dash')),
                                      (0x56, 'AIR_DASH_RECOVERY', player(dash='Recovery')),
                                      (0x5E, 'AIR_SPEED_BURNER', player('DASH', burner=True))):
            fields = x2_controller_fields(state, 1, observed)
            self.assertEqual(((name,), name), fields['controllerFamily'])
            self.assertNotIn('rawStateFamily', fields)
            self.assertEqual({}, x2_controller_fields(state, 2, observed))
            self.assertNotIn('controllerFamily', x2_controller_fields(
                state, 1, dict(controllerName=name, dashImage=55, dashTicks=2)))
        for owner in (player(game='X3', dash='Dash'), player(upward=True, dash='Dash')):
            self.assertIsNone(x2_controller_fields(0x54, 1, owner)['controllerFamily'][1])

    def test_effective_owner_cannot_mask_a_normal_action_mismatch(self):
        state = player('FALL', burner=True)
        fields = x2_controller_fields(8, 2, state)
        self.assertEqual((('FALL',), 'AIR_SPEED_BURNER'), fields['controllerFamily'])
        self.assertEqual((('FALL',), 'FALL'), fields['rawStateFamily'])
        old = dict(controllerName='FALL', wallJumpAge=1)
        self.assertEqual((('WALL_JUMP',), 'WALL_JUMP'), x2_controller_fields(16, 0, old)['controllerFamily'])

    def test_item_dispatch_preserves_the_action_through_the_release(self):
        for burner in (False, True):
            for release in (False, True):
                observed = player('DASH' if burner else 'FALL', burner=burner, hold=True)
                data = pickup(burner, release)
                fields = x2_controller_fields(0x18, 0, observed, data)
                self.assertEqual((('HEART_HOLD',), 'HEART_HOLD'), fields['controllerFamily'])
                saved = 'AIR_SPEED_BURNER' if burner else 'FALL'
                self.assertEqual(((saved,), saved), fields['x2SavedControllerFamily'])
                self.assertNotIn('rawStateFamily', fields)
                observed['x2Dispatch']['heartHold'] = False
                self.assertEqual((('HEART_HOLD',), saved),
                                 x2_controller_fields(0x18, 0, observed, data)['controllerFamily'])
                legacy = dict(controllerName='DASH' if burner else 'FALL', freezed=True)
                self.assertNotIn('controllerFamily', x2_controller_fields(0x18, 0, legacy, data))

    def test_a_door_a_stale_pointer_and_multiple_items_cannot_claim_a_hold(self):
        observed = player(hold=True)
        self.assertEqual({}, x2_controller_fields(0x18, 0, observed))
        for offset in (0x1F4F, 0x1518, 0x1519, 0x151A, 0x1522, 0x1523, 0x1FD3, 0x1F26, 0xA46):
            data = pickup(False, False)
            data[offset] = 0
            self.assertEqual({}, x2_controller_fields(0x18, 0, observed, data))
        data = pickup(False, False)
        data[0x1548:0x1578] = data[0x1518:0x1548]
        self.assertEqual({}, x2_controller_fields(0x18, 0, observed, data))
        for offset in (0xA7B, 0xA7D):
            data = pickup(True, True)
            data[offset] = 0
            self.assertEqual({}, x2_controller_fields(0x18, 0, observed, data))

    def test_malformed_dispatch_is_not_an_inactive_signal(self):
        for field, value in [('heartHold', 1), ('airBurner', None), ('dashPhase', 'Intro'), ('upward', 0)]:
            observed = player()
            observed['x2Dispatch'][field] = value
            with self.assertRaisesRegex(ValueError, 'Invalid X2 dispatcher'):
                x2_controller_fields(8, 2, observed)
        with self.assertRaisesRegex(ValueError, 'Invalid X2 arm dispatcher'):
            x2_controller_fields(0x4E, 2, dict(arm=dict(active=True, air=1, second=False)))

    def test_same_image_and_countdown_can_have_different_body_scripts(self):
        data = bytearray(8192)
        data[0x9D8 + 0x14:0x9D8 + 0x16] = (0xA61A).to_bytes(2, 'little')
        data[0x9D8 + 0x0F] = 0x42
        data[0x9D8 + 0x17] = 55 | 128
        observed = player('DASH')
        observed.update(dashImage=55, dashTicks=1)
        self.assertNotIn('x2BodyScriptAddress', x2_controller_fields(0x14, 1, observed, data))
        observed['x2BodyScript'] = dict(address=0xA617, flags=1, image=55)
        fields = x2_controller_fields(0x14, 1, observed, data)
        self.assertEqual((0xA61A, 0xA617), fields['x2BodyScriptAddress'])
        self.assertEqual((0x42, 1), fields['x2BodyScriptFlags'])
        self.assertEqual((55, 55), fields['x2BodyScriptImage'])
        observed['x2BodyScript'] = dict(address=0xA61A, flags=0x42, image=55)
        fields = x2_controller_fields(0x14, 1, observed, data)
        self.assertEqual((0xA61A, 0xA61A), fields['x2BodyScriptAddress'])
        self.assertEqual((0x42, 0x42), fields['x2BodyScriptFlags'])

    def test_body_script_requires_all_native_fields(self):
        for key, value in [('address', 0x7FFF), ('address', 65536), ('flags', False),
                           ('flags', 256), ('image', 128), ('image', None)]:
            pose = dict(address=0xA51D, flags=0x82, image=25)
            pose[key] = value
            with self.assertRaisesRegex(ValueError, 'Invalid X2 body script'):
                x2_controller_fields(6, 2, dict(controllerName='GOING_UP', x2BodyScript=pose), bytes(8192))

    def test_horizontal_control_reads_the_stored_magnitude_and_only_terrain_sides(self):
        observed = player('WALK')
        data = bytearray(8192)
        data[0x9D8+0x1A:0x9D8+0x1C] = (456).to_bytes(2, 'little')
        data[0x9D8+0x5C:0x9D8+0x5E] = (376).to_bytes(2, 'little')
        data[0x9D8+0x2C] = 3
        for terrain, direction in [(0, 0), (1, 4), (2, 1), (3, 5)]:
            data[0x9D8+0x2B] = 12 | terrain
            observed['x2Dispatch']['horizontal'] = dict(magneticResistance=456, terrainSides=1)
            fields = x2_controller_fields(4, 2, observed, data)
            self.assertEqual((376, 456), fields['x2MagneticResistance'])
            self.assertEqual((direction, 1), fields['x2TerrainSides'])

    def test_horizontal_control_preserves_disabled_probes_and_absent_legacy_sources(self):
        observed = player()
        data = bytes(8192)
        for source in [{}, dict(horizontal=None)]:
            observed['x2Dispatch'].update(source)
            fields = x2_controller_fields(0, 2, observed, data)
            self.assertNotIn('x2MagneticResistance', fields)
            self.assertNotIn('x2TerrainSides', fields)
        observed['x2Dispatch']['horizontal'] = dict(magneticResistance=0, terrainSides=None)
        fields = x2_controller_fields(0x22, 0, observed, data)
        self.assertEqual((0, 0), fields['x2MagneticResistance'])
        self.assertNotIn('x2TerrainSides', fields)
        self.assertNotIn('x2MagneticResistance', x2_controller_fields(0x22, 0, observed))

    def test_horizontal_control_rejects_partial_words_and_nonhorizontal_flags(self):
        for signal in [False, {}, dict(magneticResistance=1), dict(terrainSides=1),
                       dict(magneticResistance=True, terrainSides=None),
                       dict(magneticResistance=-1, terrainSides=1),
                       dict(magneticResistance=65536, terrainSides=None),
                       dict(magneticResistance=1, terrainSides=True),
                       dict(magneticResistance=1, terrainSides=2),
                       dict(magneticResistance=1, terrainSides=8)]:
            observed = player()
            observed['x2Dispatch']['horizontal'] = signal
            with self.subTest(signal=signal), self.assertRaisesRegex(ValueError, 'Invalid X2 horizontal control'):
                x2_controller_fields(0, 2, observed, bytes(8192))

    def test_body_cache_is_independent_of_the_script_and_visible_followers(self):
        data = bytearray(8192)
        data[0x9D8 + 0xA4] = 55
        data[0x9D8 + 23] = 55 | 128
        observed = player('DASH')
        self.assertNotIn('x2BodyCachedFrame', x2_controller_fields(0x14, 1, observed, data))
        observed['x2Dispatch'].update(cachedFrame=54, framePending=False)
        fields = x2_controller_fields(0x14, 1, observed, data)
        self.assertNotIn('x2BodyScriptImage', fields)
        self.assertEqual((55, 54), fields['x2BodyCachedFrame'])
        self.assertEqual((True, False), fields['x2BodyFramePending'])
        observed['x2Dispatch'].update(cachedFrame=55, framePending=True)
        fields = x2_controller_fields(0x14, 1, observed, data)
        self.assertEqual((55, 55), fields['x2BodyCachedFrame'])
        self.assertEqual((True, True), fields['x2BodyFramePending'])
        observed['x2Dispatch'].update(framePending=None)
        fields = x2_controller_fields(0x14, 1, observed, data)
        self.assertNotIn('x2BodyFramePending', fields)
        self.assertEqual((55, 55), fields['x2BodyCachedFrame'])
        observed['x2Dispatch'].update(cachedFrame=None)
        self.assertNotIn('x2BodyCachedFrame', x2_controller_fields(0x14, 1, observed, data))

    def test_body_cache_rejects_malformed_or_partial_snapshots(self):
        for fields in (dict(cachedFrame=2), dict(framePending=False), dict(cachedFrame=None, framePending=False),
                       dict(cachedFrame=0, framePending=0), dict(cachedFrame=False, framePending=True),
                       dict(cachedFrame=-1, framePending=True), dict(cachedFrame=256, framePending=False)):
            observed = player()
            observed['x2Dispatch'].update(fields)
            with self.subTest(fields=fields), self.assertRaisesRegex(ValueError, 'Invalid X2 body cache'):
                x2_controller_fields(8, 2, observed, bytes(8192))
