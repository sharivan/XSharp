"""Offline X3 scene diagnostics. No game data or movie playback is required."""
import struct
import unittest

from movie_scene_actors import ActorComparison
from movie_scene_actors_x3 import dispatch, measurements


ENGINE = 'XSharp.Engine.Entities.'
ENEMY = 'XSharp.Enemies.X3.'
WEAPON = ENGINE + 'Weapons.'
EFFECT = ENGINE + 'Effects.'


def managed(kind, address, *, visible=False, spawning=False, **details):
    return dict(type=kind, slot=address, position=[0, 0], velocity=[0, 0], visible=visible,
                state=dict(spawning=spawning, alive=not spawning), nativeActor=details)


class X3MovieSceneActorsTests(unittest.TestCase):
    def test_stationary_gravity_deck_owns_a_hidden_enemy_slot(self):
        memory = bytearray(8192)
        slot = 0xD18
        memory[slot:slot+2] = bytes((1, 2))
        memory[slot+10] = 0x37
        struct.pack_into("<H", memory, slot + 5, 1080)
        struct.pack_into("<H", memory, slot + 8, 896)
        platform = managed(ENGINE + "Objects.X3GravityWellPlatform", slot)
        platform["position"] = [1080 << 16, 896 << 16]
        self.assertIsNone(dispatch("effect", platform))  # Same number as the frost fragments.
        audit = ActorComparison("x3")
        audit.observe(0, {"deck": platform}, memory)
        memory[slot+4] = 1
        struct.pack_into("<h", memory, slot + 28, 192)
        audit.observe(1, {"deck": platform}, memory)
        memory[slot+10] = 0x26
        audit.observe(2, {"deck": platform}, memory)
        report = audit.report()["pools"]["enemy"]
        self.assertEqual((2, 0, 1), (report["matchedHidden"], report["unmappedSelector"], report["selectorMismatch"]))
        self.assertEqual({"position", "velocity"}, set(report["metrics"]))
        for field in report["metrics"].values():
            self.assertEqual(1, field["equal"])
            self.assertEqual(1, field["firstDifference"]["frame"])

    def test_frame_zero_includes_first_enemy_slot_and_hidden_projectile(self):
        memory = bytearray(8192)
        for address, selector in ((0x0D18, 6), (0x1098, 0x37), (0x14D8, 3)):
            memory[address:address+2] = bytes((1, 2))
            memory[address + 10] = selector
        body = managed(ENEMY + 'EarthCommander', 0x0D18)
        rotor = managed(ENEMY + 'EarthCommanderRotor', 0x14D8)
        audit = ActorComparison('x3')
        audit.observe(0, {'body': body, 'rotor': rotor}, memory)
        body['position'][0] += 1  # Less than a native subpixel must still differ.
        memory[0x14D8 + 10] = 4  # A different projectile now occupies that slot.
        audit.observe(1, {'body': body, 'rotor': rotor}, memory)
        report = audit.report()
        self.assertFalse(report['wholeSceneParity'])
        enemy = report['pools']['enemy']
        self.assertEqual((4, 2, 2), (enemy['occupied'], enemy['matchedHidden'], enemy['unlinked']))
        self.assertEqual(1, enemy['metrics']['position']['equal'])
        self.assertEqual(1, enemy['metrics']['position']['firstDifference']['frame'])
        shot = report['pools']['projectile']
        self.assertEqual(1, shot['matchedHidden'])
        self.assertEqual(1, shot['selectorMismatch'])

    def test_selector_requires_reviewed_type_and_pool_even_with_metadata(self):
        actor = managed(ENEMY + 'HeadGunner', 0x0D18, dispatch=0x55)
        self.assertEqual(0x18, dispatch('enemy', actor))
        self.assertIsNone(dispatch('projectile', actor))
        actor['type'] = 'Other.HeadGunner'
        self.assertIsNone(dispatch('enemy', actor))
        actor['type'] = WEAPON + 'NativeX3Buster'
        self.assertIsNone(dispatch('weapon', actor))
        actor['nativeActor']['dispatch'] = 0
        self.assertEqual(0, dispatch('weapon', actor))
        actor['nativeActor']['dispatch'] = False
        self.assertIsNone(dispatch('weapon', actor))

    def test_lift_motor_hidden_with_independent_image_clock(self):
        motor = managed(EFFECT + 'VerticalLiftMotor', 0x1818, animationFrame=6, animationRemaining=1, queue=4)
        slot = bytearray(32)
        slot[1], slot[10], slot[19], slot[23] = 2, 0x1E, 2, 0x86
        slot[18] = 6
        fields = measurements('effect', motor, slot)
        self.assertEqual((6, 4), fields['queue'])
        self.assertEqual((6, 6), fields['animationFrame'])
        self.assertEqual((2, 1), fields['animationRemaining'])
        self.assertEqual((False, False), fields['drawRequested'])
        motor.pop('nativeActor')
        motor['animation'] = dict(frame=2, timer=1)
        fields = measurements('effect', motor, slot)
        self.assertEqual((2, None), fields['animationRemaining'])

    def test_trigger_marker_is_integer_only_and_lock_reuses_it_as_scratch(self):
        lock = managed(ENGINE + 'Triggers.CameraLockTrigger', 0x1D18, visible=None, spawning=True)
        lock['position'] = [100 << 16, 200 << 16]
        slot = bytearray(16)
        slot[4:10] = bytes((123, 100, 0, 45, 200, 0))
        self.assertEqual(0, dispatch('event', lock))
        self.assertEqual((lock['position'], lock['position']), measurements('event', lock, slot)['marker'])
        slot[1] = 2
        self.assertIsNone(measurements('event', lock, slot)['marker'][0])
        crossing = managed(ENGINE + 'Triggers.ChangeDynamicPropertyTrigger', 0x1E08, visible=None,
                           dispatch=0x18, forward=3, backward=2, side=0)
        slot[10:12] = bytes((0x18, 0x23))
        self.assertEqual(0x18, dispatch('event', crossing))
        fields = measurements('event', crossing, slot)
        self.assertEqual((3, 3), fields['forward'])
        self.assertEqual((2, 2), fields['backward'])
        self.assertEqual((0, 0), fields['side'])
        self.assertEqual(lock['position'], fields['marker'][0])

    def test_frost_uses_byte_or_word_timer_and_separate_child_dispatch(self):
        slot = bytearray(64)
        slot[1], slot[2], slot[19], slot[23] = 2, 4, 3, 0x82
        slot[58:60] = bytes((104, 1))
        for selector, timer in ((0x0D, 104), (0x16, 360), (0x21, 104)):
            with self.subTest(selector=selector):
                slot[10] = selector
                ice = managed(WEAPON + 'X3FrostShieldWeapon', 0x10D8, dispatch=selector,
                              routine=2, phase=4, timer=timer, animationFrame=2, animationRemaining=3)
                self.assertEqual(selector, dispatch('weapon', ice))
                fields = measurements('weapon', ice, slot)
                for key, value in [('timer', timer), ('phase', 4), ('routine', 2),
                                   ('animationFrame', 2), ('animationRemaining', 3)]:
                    self.assertEqual((value, value), fields[key])
        ice.pop('nativeActor')
        self.assertIsNone(dispatch('weapon', ice))

    def test_shards_compare_signed_motion_and_exact_visible_bit_even_when_hidden(self):
        actor = managed(EFFECT + 'X3FrostFragment', 0)
        actor['ownedSlots'] = [0x1CF8]
        actor['animation'] = dict(sequence='Original', frame=11, timer=8)
        actor['position'] = [-256, 33024]
        actor['velocity'] = [-512, -256]
        memory = bytearray(8192)
        slot = memoryview(memory)[0x1CF8:0x1D18]
        slot[0], slot[1], slot[10], slot[23] = 1, 1, 0x37, 0x8B
        slot[4:10] = bytes((255, 255, 255, 129, 0, 0))
        struct.pack_into('<hh', slot, 26, -2, 1)
        audit = ActorComparison('x3')
        audit.observe(0, {'piece': actor}, memory)
        slot[14] = 128
        actor['velocity'][1] -= 1
        audit.observe(1, {'piece': actor}, memory)
        metrics = audit.report()['pools']['effect']['metrics']
        for field in ('position', 'animationFrame'):
            self.assertEqual(2, metrics[field]['equal'])
        for field in ('drawRequested', 'velocity'):
            self.assertEqual(1, metrics[field]['equal'])
            self.assertEqual(1, metrics[field]['different'])

    def test_health_and_action_only_after_initialization_and_in_corresponding_routine(self):
        crab = managed(ENEMY + 'Crablaster', 0x1098, action=6, attackTicks=23, animationRemaining=5)
        crab['health'] = (4 << 16) + 1
        slot = bytearray(64)
        slot[10], slot[2], slot[19], slot[39], slot[55] = 0x11, 6, 5, 0x84, 23
        self.assertNotIn('health', measurements('enemy', crab, slot))
        slot[1] = 2
        fields = measurements('enemy', crab, slot)
        self.assertEqual((4 << 16, (4 << 16) + 1), fields['health'])
        self.assertEqual((6, 6), fields['action'])
        self.assertEqual((23, 23), fields['attackTicks'])
        slot[1] = 4
        self.assertNotIn('action', measurements('enemy', crab, slot))

    def test_submission_bit_is_distinct_from_prior_contact_and_managed_visibility(self):
        slot = bytearray(64)
        slot[1], slot[10], slot[14] = 2, 0x18, 1
        gun = managed(ENEMY + 'HeadGunner', 0x0D18, visible=True, submitted=False)
        self.assertEqual((False, False), measurements('enemy', gun, slot)['drawRequested'])
        gun.pop('nativeActor')
        self.assertEqual((False, None), measurements('enemy', gun, slot)['drawRequested'])
        shot = managed(ENEMY + 'MetaCapsuleShot', 0x1318, visible=False)
        slot[10], slot[14] = 0x0A, 0x81
        self.assertEqual((True, False), measurements('projectile', shot, slot)['drawRequested'])
        shield = managed(WEAPON + 'X3FrostShieldWeapon', 0x10D8, visible=False, dispatch=0x16)
        slot[10], slot[14] = 0x16, 0x01
        self.assertEqual((False, False), measurements('weapon', shield, slot)['drawRequested'])

    def test_new_owner_never_inherits_old_script_values(self):
        slot = bytearray(64)
        slot[1], slot[10], slot[19] = 2, 0x3D, 255
        sensor = managed(ENEMY + 'Trapper', 0x0D18, spawning=True, animationRemaining=255)
        self.assertEqual({'position'}, set(measurements('enemy', sensor, slot)))
        sensor['state'] = dict(alive=True, spawning=False)
        slot[1] = 0
        self.assertEqual({'position'}, set(measurements('enemy', sensor, slot)))

    def test_pickup_id_encodes_resource_while_parameter_encodes_size(self):
        slot = bytearray(48)
        slot[1], slot[11] = 2, 0x80
        for resource, selector in (('Ammo', 1), ('Health', 2)):
            for size in ('Small', 'Big'):
                item = managed(ENGINE + 'Items.' + size + resource + 'Recover', 0x1518)
                self.assertEqual(selector, dispatch('stage', item))
                slot[10] = selector
                self.assertEqual((True, size == 'Big'), measurements('stage', item, slot)['large'])
        slot[11] = 2
        self.assertEqual((False, True), measurements('stage', item, slot)['large'])

    def test_fixed_auxiliary_and_vehicle_records_do_not_alias_enemy_slots(self):
        memory = bytearray(8192)
        for address in (0x0AE8, 0x0B28, 0x0B48, 0x0CA8, 0x0CC8, 0x0D18):
            memory[address] = 1
        audit = ActorComparison('x3')
        audit.observe(0, {}, memory)
        pools = audit.report()['pools']
        for name, count in (('pool0AE8', 2), ('pool0B48', 2), ('pool0CC8', 1), ('enemy', 1)):
            self.assertEqual(count, pools[name]['unlinked'])
            self.assertEqual(0, pools[name]['matched'])

    def test_ordinary_drill_row_and_offset_are_distinct_and_held_drill_has_no_pose_timer(self):
        slot = bytearray(64)
        slot[1], slot[3], slot[10], slot[55], slot[58], slot[59] = 2, 2, 0x0E, 18, 52, 2
        actor = managed(WEAPON + 'X3TornadoFangWeapon', 0x10D8, dispatch=0x0E, phase=0,
                        motionRow=2, motionTimer=2, admission=52, timer=18)
        fields = measurements('weapon', actor, slot)
        self.assertEqual((2, 2), fields['motionRow'])
        self.assertEqual((10, 10), fields['motionOffset'])
        self.assertEqual((2, 2), fields['motionTimer'])
        self.assertEqual((18, 18), fields['timer'])
        # The old comparison accepted a byte offset in place of the row.
        slot[3] = 10
        fields = measurements('weapon', actor, slot)
        self.assertEqual((10, 2), fields['motionRow'])
        self.assertEqual((50, 10), fields['motionOffset'])
        slot[3] = 52
        actor['nativeActor']['motionRow'] = 52
        fields = measurements('weapon', actor, slot)
        self.assertEqual((52, 52), fields['motionRow'])
        self.assertEqual((4, 4), fields['motionOffset'])
        del actor['nativeActor']['motionRow']
        fields = measurements('weapon', actor, slot)
        self.assertEqual((52, None), fields['motionRow'])
        self.assertEqual((4, None), fields['motionOffset'])
        slot[10] = 0x17
        actor['nativeActor'] = dict(dispatch=0x17, age=18, graphicsClock=52, contacts=2)
        fields = measurements('weapon', actor, slot)
        self.assertNotIn('animationRemaining', fields)
        self.assertNotIn('motionRow', fields)
        self.assertNotIn('motionOffset', fields)
        self.assertEqual((52, 52), fields['graphicsClock'])

    def test_wrong_drill_row_reports_both_raw_values_and_derived_offsets(self):
        memory = bytearray(8192)
        address = 0x10D8
        memory[address:address+4] = bytes((1, 2, 0, 1))
        memory[address+10] = 0x0E
        actor = managed(WEAPON + 'X3TornadoFangWeapon', address, dispatch=0x0E, motionRow=1)
        audit = ActorComparison('x3')
        audit.observe(0, {'drill': actor}, memory)
        memory[address+3] = 5
        audit.observe(1, {'drill': actor}, memory)
        fields = audit.report()['pools']['weapon']['metrics']
        for name, native, host in (('motionRow', 5, 1), ('motionOffset', 25, 5)):
            self.assertEqual((1, 1), (fields[name]['equal'], fields[name]['different']))
            diff = fields[name]['firstDifference']
            self.assertEqual((1, native, host), (diff['frame'], diff['native'], diff['managed']))

    def test_orb_core_and_child_reuse_the_same_timer_byte_differently(self):
        slot = bytearray(64)
        slot[1], slot[10], slot[55], slot[56] = 2, 0x1D, 18, 14
        actor = managed(WEAPON + 'X3ArmOrbWeapon', 0x10D8,
                        controller=dict(variant=0, accelerationTimer=14, patternTimer=3, patternIndex=18))
        control = actor['nativeActor']['controller']
        fields = measurements('weapon', actor, slot)
        self.assertEqual((14, 14), fields['accelerationTimer'])
        self.assertNotIn('patternTimer', fields)
        slot[11] = control['variant'] = 2
        fields = measurements('weapon', actor, slot)
        self.assertEqual((14, 3), fields['patternTimer'])
        self.assertEqual((18, 18), fields['patternIndex'])
        self.assertNotIn('accelerationTimer', fields)

    def test_lift_in_motion_and_retiring_keep_distinct_fields(self):
        slot = bytearray(64)
        slot[1], slot[2], slot[10], slot[53], slot[54] = 2, 2, 0x26, 1, 5
        lift = managed(ENGINE + 'Objects.VerticalLift', 0x0D58, travel=-640, inTransit=True, returning=True, delay=5, queue=6)
        slot[18] = 6
        fields = measurements('enemy', lift, slot)
        self.assertEqual((6, 6), fields['queue'])
        self.assertEqual((True, True), fields['inTransit'])
        self.assertEqual((True, True), fields['returning'])
        self.assertEqual((5, 5), fields['delay'])
        slot[1] = 4
        self.assertNotIn('returning', measurements('enemy', lift, slot))

    def test_stationary_impact_compares_its_atlas_cell_without_using_the_sheet_timer(self):
        slot = bytearray(32)
        slot[1], slot[10], slot[11], slot[14] = 1, 9, 1, 0x81
        slot[18], slot[19], slot[22], slot[23] = 255, 2, 0x17, 0x82
        impact = managed(EFFECT + 'X3WeaponImpact', 0x1898, visible=True, queue=255)
        self.assertEqual(9, dispatch('effect', impact))
        self.assertIsNone(dispatch('weapon', impact))
        impact['animation'] = dict(sequence='Impact', frame=6, timer=1, cell=2)
        fields = measurements('effect', impact, slot)
        for key, expected in (('animationFrame', 2), ('drawRequested', True), ('queue', 255),
                              ('sheet', 0x17), ('subtype', 1)):
            self.assertEqual((expected, expected), fields[key])
        self.assertNotIn('animationRemaining', fields)
        slot[11], slot[22] = 0x81, 0x18
        impact['animation']['sequence'] = 'Trail'
        fields = measurements('effect', impact, slot)
        self.assertEqual((0x81, 1), fields['subtype'])
        self.assertEqual((0x18, 0x17), fields['sheet'])
        self.assertEqual((2, None), fields['animationFrame'])

    def test_buster_queue_is_taken_from_the_actual_shot_and_can_be_missing_in_old_traces(self):
        slot = bytearray(64)
        slot[1], slot[10], slot[18] = 2, 1, 4
        shot = managed(WEAPON + 'NativeX3Buster', 0x10D8, dispatch=1)
        self.assertEqual((4, None), measurements('weapon', shot, slot)['queue'])
        shot['nativeActor']['queue'] = 0
        self.assertEqual((4, 0), measurements('weapon', shot, slot)['queue'])
        shot['nativeActor']['queue'] = 4
        self.assertEqual((4, 4), measurements('weapon', shot, slot)['queue'])

    def test_buster_and_trail_timers_have_separate_meanings(self):
        slot = bytearray(64)
        slot[1], slot[10], slot[19], slot[23], slot[55] = 2, 0x1F, 5, 0x88, 2
        actor = managed(WEAPON + 'X3CrossShotWeapon', 0x10D8,
                        dispatch=0x1F, controller=dict(timer=2, animationRemaining=5, animationScript=0x858E,
                                                       animationFrame=8))
        fields = measurements('weapon', actor, slot)
        self.assertEqual((2, 2), fields['timer'])
        self.assertEqual((5, 5), fields['animationRemaining'])
        self.assertEqual((8, 8), fields['animationFrame'])
        trail = managed(EFFECT + 'X3BusterTrailEffect', 0x1818, ordinal=7)
        slot[10], slot[11], slot[23] = 0x34, 7, 0x8E
        trail['animation'] = dict(sequence='Trail', frame=2, timer=1)
        self.assertEqual(0x34, dispatch('effect', trail))
        fields = measurements('effect', trail, slot[:32])
        self.assertEqual((14, 14), fields['animationFrame'])
        self.assertEqual((7, 7), fields['ordinal'])

    def test_detached_ice_trail_exposes_its_own_list_and_timer(self):
        slot = bytearray(32)
        slot[0], slot[1], slot[10], slot[19], slot[22] = 0x88, 1, 0x10, 2, 0x10
        actor = managed(EFFECT + 'X3FrostTrail', 0x18D8, queue=0, animationRemaining=2)
        fields = measurements('effect', actor, slot)
        self.assertEqual((0, 0), fields['queue'])
        self.assertEqual((2, 2), fields['animationRemaining'])
        slot[18], slot[19] = 6, 1
        fields = measurements('effect', actor, slot)
        self.assertEqual((6, 0), fields['queue'])
        self.assertEqual((1, 2), fields['animationRemaining'])

    def test_paused_body_borrows_the_selector_byte_from_the_palette_record(self):
        slot = bytearray(32)
        slot[0], slot[1], slot[10], slot[11] = 0x81, 1, 0x33, 4
        overlay = managed(ENGINE + 'Logical.PaletteAnimation', 0x1818, visible=None, pauseSelector=4)
        fields = measurements('effect', overlay, slot)
        self.assertEqual((4, 4), fields['pauseSelector'])
        self.assertNotIn('paletteProgram', fields)
        self.assertEqual((True, True), fields['pauseOverlay'])
        stale = managed(ENGINE + 'Logical.PaletteAnimation', 0x1818, visible=None, program=54)
        self.assertEqual((True, False), measurements('effect', stale, slot)['pauseOverlay'])
        slot[11] = 3
        self.assertEqual((3, 4), measurements('effect', overlay, slot)['pauseSelector'])
        slot[1], slot[11] = 4, 54
        self.assertEqual((54, None), measurements('effect', overlay, slot)['paletteProgram'])

    def test_logical_palette_and_placed_health_use_different_strides(self):
        memory = bytearray(8192)
        for address, selector in ((0x17E8, 2), (0x1818, 0x33)):
            memory[address:address+2] = bytes((1, 4 if selector == 0x33 else 2))
            memory[address + 10] = selector
        memory[0x1818+11] = 53
        item = managed(ENGINE + 'Items.BigHealthRecover', 0x17E8)
        loop = managed(ENGINE + 'Logical.PaletteAnimation', 0x1818, visible=None, program=53)
        audit = ActorComparison('x3')
        audit.observe(0, {'item': item, 'loop': loop}, memory)
        pools = audit.report()['pools']
        self.assertEqual(1, pools['stage']['matchedHidden'])
        self.assertEqual(1, pools['effect']['matchedLogical'])
        self.assertEqual(1, pools['effect']['metrics']['paletteProgram']['equal'])


if __name__ == '__main__':
    unittest.main()
