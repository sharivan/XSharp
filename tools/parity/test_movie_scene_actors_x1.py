"""Pure synthetic slots. No movie, level, native executable or artwork required."""
import unittest

from movie_scene_actors import ActorComparison
from movie_scene_actors_x1 import POOLS, dispatch, measurements


ENGINE = 'XSharp.Engine.Entities.'


def entity(name, *, details=None, pending=False, visible=False):
    return dict(type=name if name.startswith('XSharp.') else ENGINE + name,
                nativeActor=details, slot=0, position=[0, 0], velocity=[0, 0], health=0,
                state=dict(spawning=pending, alive=not pending, direction=1), visible=visible)


def record(selector, phase=2, parameter=0, size=64):
    data = bytearray(size)
    data[0], data[1], data[10], data[11] = 1, phase, selector, parameter
    return data


def observe(address, data, actor):
    memory = bytearray(8192)
    memory[address:address+len(data)] = data
    actor['ownedSlots'] = [address]
    ledger = ActorComparison('x1')
    ledger.observe(0, {'entity:3:1': actor}, memory)
    return ledger.report()


class MovieSceneActorsX1Tests(unittest.TestCase):
    def test_pool_edges_and_strict_type_selector(self):
        self.assertEqual(tuple(POOLS), (
            ('enemy', 0xE68, 0x1228, 64), ('shot', 0x1228, 0x1428, 64),
            ('child', 0x1428, 0x1628, 64), ('item', 0x1628, 0x1928, 48),
            ('effect', 0x1928, 0x1D08, 32), ('event', 0x1D08, 0x1E08, 16)))
        self.assertEqual(0x3D, dispatch('enemy', entity('XSharp.Objects.X1.BoomerKuwangerElevator')))
        self.assertEqual(0x16, dispatch('enemy', entity('Objects.HoverPlatform')))
        self.assertEqual(0x17, dispatch('enemy', entity('Enemies.TurnCannon.TurnCannon')))
        self.assertIsNone(dispatch('child', entity('Enemies.TurnCannon.TurnCannonShot')))
        self.assertIsNone(dispatch('child', entity('Enemies.TurnCannon.TurnCannon')))
        self.assertIsNone(dispatch('enemy', entity('XSharp.Unrelated.TurnCannon')))
        self.assertIsNone(dispatch('enemy', entity('Enemies.SpikyProxy', details={'selector': 0x15})))
        self.assertIsNone(dispatch('shot', entity('Weapons.BusterLemon')))
        for flag in (0, 1, 'false', None):
            self.assertIsNone(dispatch('shot', entity('Weapons.BusterLemon', details={'dashLemon': flag})))
        for dash, expected in ((True, 6), (False, 0)):
            shot = entity('Weapons.BusterLemon', details={'dashLemon': dash})
            self.assertEqual(expected, dispatch('shot', shot))
            self.assertIsNone(dispatch('effect', shot))

    def test_turn_cannon_requires_an_observed_velocity_vector_for_dispatch(self):
        shot = entity('Enemies.TurnCannon.TurnCannonShot')
        for velocity in (None, 1, [5], [False, 0], [0, 1.5], [0, 0], [1, 0, 0]):
            shot['velocity'] = velocity
            self.assertIsNone(dispatch('child', shot))
        for velocity, selector in (([2 << 16, 0], 0x13), ([-2 << 16, 0], 0x13),
                                   ([0x17000, 0x17000], 0x27), ([-0x17000, -0x17000], 0x27)):
            shot['velocity'] = velocity
            self.assertEqual(selector, dispatch('child', shot))
            self.assertIsNone(dispatch('enemy', shot))

    def test_turn_cannon_horizontal_owns_x_and_parameter_but_not_the_old_vertical_word(self):
        shot = entity('Enemies.TurnCannon.TurnCannonShot', pending=True)
        shot['velocity'] = [-2 << 16, 0]
        slot = record(0x13, phase=0, parameter=5)
        slot[26:30] = bytes.fromhex('00 FE 70 01')
        slot[0x38:0x3A] = bytes((77, 29))
        pool = observe(0x1428, slot, shot)['pools']['child']
        self.assertEqual(1, pool['matchedPending'])
        self.assertEqual(1, pool['metrics']['horizontalVelocity']['equal'])
        self.assertEqual(1, pool['metrics']['parameter']['equal'])
        self.assertNotIn('velocity', pool['metrics'])
        self.assertNotIn('shotAge', pool['metrics'])
        shot['state'].update(alive=True, spawning=False)
        shot['timers'] = dict(age=68)
        slot[1] = 2
        fields = measurements('child', shot, slot)
        self.assertEqual((68, 68), fields['shotAge'])
        slot[0x39] = 28
        slot[26] = 1
        fields = measurements('child', shot, slot)
        self.assertEqual((69, 68), fields['shotAge'])
        self.assertEqual((-0x1FF00, -0x20000), fields['horizontalVelocity'])
        slot[11] = 0
        fields = measurements('child', shot, slot)
        self.assertEqual((0, 5), fields['parameter'])
        self.assertNotIn('shotAge', fields)

    def test_turn_cannon_diagonal_owns_both_axes_and_the_other_timer(self):
        shot = entity('Enemies.TurnCannon.TurnCannonShot')
        shot.update(velocity=[0x17000, -0x17000], timers=dict(age=1))
        slot = record(0x27, parameter=3)
        slot[26:30] = bytes.fromhex('70 01 70 01')
        slot[0x38:0x3A] = bytes((96, 0xF0))
        fields = measurements('child', shot, slot)
        self.assertNotIn('parameter', fields)
        self.assertEqual((shot['velocity'], shot['velocity']), fields['velocity'])
        self.assertEqual((1, 1), fields['shotAge'])
        slot[0x38] = 0
        self.assertIsNone(measurements('child', shot, slot)['shotAge'][0])
        slot[10] = 0x13
        pool = observe(0x1468, slot, shot)['pools']['child']
        self.assertEqual(1, pool['selectorMismatch'])
        self.assertFalse(pool['metrics'])

    def test_hidden_dust_first_dispatch_and_last_slot_are_observed_exactly(self):
        dust = entity('Effects.X1DashDust', details=dict(image=3, remaining=6, cursor=0xAE40, flags=0))
        slot = record(0x31, phase=1, size=32)
        slot[4:10] = bytes.fromhex('80 ff ff ff 00 01')
        slot[19:24] = bytes.fromhex('06 40 AE 17 83')
        slot[28:30] = bytes.fromhex('10 00')
        dust['position'] = [-0x8000, 0x100ff00]
        dust['velocity'] = [0, -0x1000]
        result = observe(0x1CE8, slot, dust)
        self.assertFalse(result['wholeSceneParity'])
        pool = result['pools']['effect']
        self.assertEqual(1, pool['matchedHidden'])
        for key in ('position', 'verticalVelocity', 'visible', 'image', 'imageTimer', 'animationCursor'):
            self.assertEqual(1, pool['metrics'][key]['equal'], key)
        dust['position'][0] += 1
        dust['nativeActor']['remaining'] = 5
        slot[14] = 128
        metrics = observe(0x1CE8, slot, dust)['pools']['effect']['metrics']
        for key in ('position', 'visible', 'imageTimer'):
            self.assertEqual(0, metrics[key]['firstDifference']['frame'], key)

    def test_pending_wheel_does_not_compare_stale_script_or_damage(self):
        actor = entity('Enemies.Spiky', pending=True)
        slot = record(0x15, phase=0)
        slot[0x13:] = bytes([255]) * (64 - 0x13)
        result = observe(0xE68, slot, actor)['pools']['enemy']
        self.assertEqual(1, result['matchedPending'])
        self.assertEqual(1, result['metrics']['position']['equal'])
        self.assertEqual(1, result['metrics']['lifecycle']['equal'])
        self.assertNotIn('health', result['metrics'])
        self.assertNotIn('velocity', result['metrics'])
        self.assertNotIn('image', result['metrics'])

    def test_hidden_wheel_control_health_and_native_sprite_clock(self):
        actor = entity('Enemies.Spiky', details=dict(phase=4, subphase=1, slopePhase=2, grade=7,
                       contact=5, below=6, side=2, airborne=8, gravity=64, deathCounter=4,
                       destruction=False, suppressDrop=True, script=dict(image=8, remaining=3, cursor=0x9A01, flags=1)))
        actor['velocity'] = [-32768 << 8, 32768 << 8]
        slot = record(0x15, phase=4)
        slot[2:4] = bytes([1, 2])
        slot[0x0F], slot[0x13], slot[0x17] = 1, 3, 0x88
        slot[0x14:0x16] = bytes.fromhex('01 9a')
        slot[0x1A:0x1F] = bytes.fromhex('00 80 00 80 40')
        slot[0x27], slot[0x2B], slot[0x2D], slot[0x2E], slot[0x2F] = 128, 5, 2, 6, 8
        slot[0x34], slot[0x38], slot[0x3B], slot[0x3E] = 4, 7, 1, 2
        pool = observe(0x11E8, slot, actor)['pools']['enemy']
        self.assertEqual(1, pool['matchedHidden'])
        for key in ('velocity', 'visible', 'health', 'spentHealth', 'phase', 'subphase', 'slopePhase',
                    'grade', 'contact', 'below', 'side', 'airborne', 'gravity', 'deathCounter',
                    'destruction', 'suppressDrop', 'animationFlags', 'image', 'imageTimer', 'animationCursor'):
            self.assertEqual(1, pool['metrics'][key]['equal'], key)
        # +34 has other uses when the death latch is clear.
        slot[0x3B] = 0
        self.assertEqual((0, 4), measurements('enemy', actor, slot)['deathCounter'])

    def test_wheel_hit_marker_is_independent_of_shell_health_and_countdown(self):
        slot = record(0x15)
        slot[0x27] = 0x81
        details = dict(phase=2, deathCounter=0, hitMarker=True)
        actor = entity('Enemies.Spiky', details=details)
        actor['health'] = 1 << 16
        def marker():
            return measurements('enemy', actor, slot)['spentHealth']

        self.assertEqual((True, True), marker())
        details['hitMarker'] = False
        self.assertEqual((True, False), marker())
        slot[0x27] = 1
        self.assertEqual((False, False), marker())
        del details['hitMarker']
        self.assertEqual((False, None), marker())
        details['hitMarker'] = 1
        with self.assertRaises(ValueError):
            marker()

    def test_penguin_children_only_inherit_the_fields_the_dispatcher_preserves(self):
        base = 'Enemies.Bosses.ChillPenguin.Penguin'
        puff = entity(base + 'Snow', pending=True, details=dict(phase=0, bossLink=0xE68))
        slot = record(0x1A, phase=0)
        slot[12:14] = bytes.fromhex('68 0e')
        slot[26:30] = bytes.fromhex('00 fc 00 02')
        self.assertEqual(0x1A, dispatch('child', puff))
        self.assertIsNone(dispatch('enemy', puff))
        self.assertEqual({'position', 'lifecycle', 'parameter', 'phase', 'bossLink'},
                         set(measurements('child', puff, slot)))
        slot[1], slot[14], slot[17], slot[18], slot[19] = 2, 129, 43, 6, 1
        slot[20:24] = bytes.fromhex('b9 d0 67 a0')
        slot[27], slot[52] = 254, 40
        puff.update(state=dict(alive=True, spawning=False, direction=1), visible=True,
                    animation=dict(sequence='Snow', frame=0), velocity=[-2 << 16, 0])
        puff['nativeActor'].update(phase=2, lifetime=40, queue=6)
        fields = measurements('child', puff, slot)
        self.assertNotIn('velocity', fields)
        self.assertNotIn('health', fields)
        self.assertEqual((-2 << 16, -2 << 16), fields['horizontalVelocity'])
        self.assertEqual((40, 40), fields['lifetime'])
        self.assertEqual((6, 6), fields['queue'])
        self.assertEqual((32, 32), fields['image'])
        puff['animation']['frame'] = 14
        fields = measurements('child', puff, slot)
        self.assertEqual((32, 31), fields['image'])
        self.assertEqual((0, 128), fields['animationFlags'])
        self.assertEqual((0xD0B9, 0xD0E3), fields['animationCursor'])
        slot[11] = 1
        self.assertEqual({'parameter': (1, 0)}, measurements('child', puff, slot))

        statue = entity(base + 'Sculpture', visible=True,
                        details=dict(phase=4, bossLink=0xE68, remaining=18, queue=0))
        statue.update(animation=dict(sequence='Sculpture', frame=19), health=8 << 16)
        slot[1], slot[17], slot[18], slot[19], slot[39] = 4, 42, 0, 18, 8
        slot[20:24] = bytes.fromhex('03 d1 68 81')
        fields = measurements('child', statue, slot)
        self.assertEqual(0x1A, dispatch('child', statue))
        self.assertNotIn('velocity', fields)
        self.assertEqual((1, 1), fields['image'])
        self.assertEqual((18, 18), fields['imageTimer'])
        self.assertEqual((8 << 16, 8 << 16), fields['health'])
        slot[1] = 6
        self.assertIn('velocity', measurements('child', statue, slot))
        ice = entity(base + 'Ice', visible=True, details=dict(phase=6, bossLink=0xE68, queue=2))
        ice.update(animation=dict(sequence='Ice', frame=0), velocity=[-4 << 16, 0], health=3 << 16)
        slot[10], slot[11], slot[15], slot[18], slot[19], slot[39] = 6, 0, 128, 2, 4, 3
        slot[20:24], slot[26:30] = bytes.fromhex('97 d0 67 95'), bytes.fromhex('00 fc 00 02')
        self.assertEqual(6, dispatch('child', ice))
        fields = measurements('child', ice, slot)
        self.assertNotIn('velocity', fields)
        self.assertEqual((21, 21), fields['image'])
        self.assertEqual((2, 2), fields['queue'])
        slot[1] = 2
        self.assertIn('velocity', measurements('child', ice, slot))
        ice['animation']['frame'] = 1
        self.assertEqual((21, None), measurements('child', ice, slot)['image'])

    def test_penguin_shard_and_attached_ice_use_separate_clocks(self):
        slot = record(8, phase=0, parameter=4, size=32)
        slot[12:14] = bytes.fromhex('68 0e')
        slot[26:28] = bytes.fromhex('40 01')
        shard = entity('Enemies.Bosses.ChillPenguin.PenguinIceExplosionEffect', pending=True,
                       details=dict(phase=0, parameter=4, bossLink=0xE68))
        shard['velocity'] = [0x14000, 0]
        fields = measurements('effect', shard, slot)
        self.assertEqual(set(fields), {'position', 'velocity', 'lifecycle', 'phase', 'bossLink', 'parameter'})
        self.assertEqual(fields['velocity'][0], fields['velocity'][1])
        self.assertEqual(8, dispatch('effect', shard))
        slot[1], slot[14], slot[15], slot[17], slot[19] = 4, 129, 128, 43, 4
        slot[20:24] = bytes.fromhex('9c d0 67 96')
        slot[30] = 64
        shard.update(state=dict(spawning=False, alive=True), visible=True)
        shard['nativeActor'].update(phase=4, sheet=0x67, image=22, cursor=0xD09C, remaining=4,
                                    flags=128, gravity=64, queue=0, attributes=43, tile=0)
        metrics = observe(0x1928, slot, shard)['pools']['effect']['metrics']
        for key in ('position', 'velocity', 'lifecycle', 'phase', 'parameter', 'bossLink', 'gravity',
                    'sheet', 'image', 'animationCursor', 'imageTimer', 'animationFlags', 'queue', 'tile',
                    'attributes', 'visible'):
            self.assertEqual(1, metrics[key]['equal'], key)
        slot[15] = 0
        self.assertEqual((0, 128), measurements('effect', shard, slot)['animationFlags'])

        slot[1], slot[11], slot[26], slot[27] = 2, 0, 0x2B, 1
        block = entity('Enemies.Bosses.ChillPenguin.PenguinFrozenBlock',
                       details=dict(phase=2, parameter=0, bossLink=0xE68, freezeTicks=299))
        self.assertEqual(8, dispatch('effect', block))
        fields = measurements('effect', block, slot)
        self.assertEqual((299, 299), fields['freezeTicks'])
        self.assertNotIn('velocity', fields)
        self.assertNotIn('gravity', fields)
        fields = measurements('effect', shard, slot)
        self.assertEqual((0, 4), fields['parameter'])
        self.assertNotIn('velocity', fields)
        self.assertNotIn('image', fields)

    def test_vehicle_smoke_distinguishes_stationary_and_attached_records(self):
        armor = 'XSharp.Objects.X1.RideArmorEffect'
        for variant, code, sheet in ((11, 0x10, 0x4A), (12, 0x2C, 0x4F), (13, 0x2C, 0x4F)):
            with self.subTest(variant=variant):
                slot = record(code, phase=1, parameter=variant, size=32)
                slot[12:14] = bytes.fromhex('18 0e')
                slot[19:24] = bytes((2, 0xE5, 0xC3, sheet, 0xA2))
                slot[26:30] = bytes.fromhex('44 33 22 11')
                actor = entity(armor, details=dict(parameter=variant, source=0x0E18, image=34,
                                                    remaining=2, cursor=0xC3E5, flags=0, sheet=sheet))
                self.assertEqual(code, dispatch('effect', actor))
                fields = measurements('effect', actor, slot)
                self.assertNotIn('velocity', fields)
                self.assertEqual(variant != 11, 'source' in fields)
                for key in ('visible', 'sheet', 'image', 'imageTimer', 'animationCursor', 'animationFlags'):
                    self.assertEqual(*fields[key], key)
                slot[11] ^= 1
                changed = measurements('effect', actor, slot)
                self.assertNotEqual(*changed['parameter'])
                self.assertNotIn('image', changed)
        for value in (None, True, '11', 11.0, 14):
            self.assertIsNone(dispatch('effect', entity(armor, details={'parameter': value})))
        self.assertIsNone(dispatch('effect', entity(armor + 'Proxy', details={'parameter': 12})))

    def test_wall_and_takeoff_smoke_have_distinct_motion_and_clocks(self):
        script = dict(image=3, remaining=6, cursor=0xAE40, flags=0)
        for wall in (False, True):
            slot = record(0x10 if wall else 0x31, phase=1, parameter=13 if wall else 0, size=32)
            slot[19:24] = bytes.fromhex('06 40 ae 17 83')
            slot[26:31] = bytes.fromhex('1a 92 10 00 10')
            actor = (entity('Effects.X1WallSlideDust', details=script) if wall else
                     entity('Enemies.Tombot.TombotTakeoffDust', details=dict(script=script, gravity=16)))
            actor['velocity'] = [0, -4096]
            self.assertEqual(slot[10], dispatch('effect', actor))
            fields = measurements('effect', actor, slot)
            self.assertNotIn('velocity', fields)
            self.assertEqual(not wall, 'verticalVelocity' in fields)
            if not wall:
                self.assertEqual(*fields['verticalVelocity'])
                self.assertEqual(*fields['gravity'])
            self.assertEqual((False, False), fields['visible'])
            self.assertEqual((0xAE40, 0xAE40), fields['animationCursor'])
            slot[19] = 1
            self.assertEqual((1, 6), measurements('effect', actor, slot)['imageTimer'])

    def test_tombot_fragments_replace_the_variant_with_display_parity(self):
        slot = record(0x30, phase=1, parameter=0, size=32)
        slot[2], slot[14], slot[15], slot[18], slot[30] = 255, 1, 0x80, 6, 0x30
        slot[19:24] = bytes.fromhex('01 de ce 64 96')
        slot[26:30] = bytes.fromhex('80 ff d0 ff')
        actor = entity('Enemies.Tombot.TombotLoad', details=dict(
            parameter=0, tick=255, gravity=0x30, queue=6,
            script=dict(image=22, cursor=0xCEDE, remaining=1, flags=128)))
        actor['velocity'] = [-32768, 12288]
        self.assertEqual(0x30, dispatch('effect', actor))
        fields = measurements('effect', actor, slot)
        for key in ('position', 'lifecycle', 'visible', 'velocity', 'parameter', 'tick', 'gravity', 'queue',
                    'image', 'animationCursor', 'imageTimer', 'animationFlags'):
            self.assertEqual(*fields[key], key)
        slot[11], slot[14], slot[18] = 1, 0x81, 4
        fields = measurements('effect', actor, slot)
        self.assertEqual((1, 0), fields['parameter'])
        self.assertEqual((True, False), fields['visible'])
        self.assertEqual((4, 6), fields['queue'])
        self.assertIsNone(dispatch('effect', entity('Enemies.Tombot.TombotLoadProxy')))

    def test_snowball_fragments_keep_their_own_slot_clock_while_hidden(self):
        slot = record(0x2B, phase=1, parameter=0x20, size=32)
        slot[15], slot[16], slot[19], slot[22], slot[23], slot[30] = 0x80, 2, 6, 0x8B, 0x8A, 0x40
        slot[20:22] = bytes.fromhex('7c dc')
        actor = entity('Enemies.Snowball.SnowballDebrisEffect',
                       details=dict(parity=32, tick=2, image=10, remaining=6, cursor=0xDC7C, flags=128,
                                    gravity=64, sheet=0x8B))
        result = observe(0x1948, slot, actor)['pools']['effect']
        self.assertEqual(1, result['matchedHidden'])
        for key in ('position', 'visible', 'parameter', 'velocity', 'tick', 'image', 'imageTimer',
                    'animationCursor', 'animationFlags', 'gravity', 'sheet'):
            self.assertEqual(1, result['metrics'][key]['equal'], key)
        slot[11], slot[19] = 0, 7
        fields = measurements('effect', actor, slot)
        self.assertEqual((0, 32), fields['parameter'])
        self.assertEqual((7, 6), fields['imageTimer'])
        self.assertIsNone(dispatch('effect', entity('Enemies.Snowball.SnowballDebrisProxy')))

    def test_event_controller_scratch_bytes_are_not_coordinates(self):
        light = entity('Logical.HighwayLight', visible=None, details=dict(
            phase=0, level=1, left=0x1234, gap=0x5678, wait=0, parameter=1))
        slot = record(0x11, phase=0, parameter=1, size=16)
        slot[4:10] = bytes.fromhex('01 34 12 78 56 00')
        pool = observe(0x1DF8, slot, light)['pools']['event']
        self.assertEqual(1, pool['matchedLogical'])
        self.assertNotIn('position', pool['metrics'])
        self.assertNotIn('lifecycle', pool['metrics'])
        for key in ('phase', 'level', 'left', 'gap', 'wait', 'parameter'):
            self.assertEqual(1, pool['metrics'][key]['equal'], key)
        lock = entity('Triggers.CameraLockTrigger', visible=None, details=dict(region=7))
        slot = record(0, phase=2, parameter=7, size=16)
        slot[4:10] = bytes.fromhex('46 e6 41 00 01 ff')
        self.assertNotIn('position', measurements('event', lock, slot))
        slot[1] = 0
        self.assertIn('position', measurements('event', lock, slot))

    def test_splitter_uses_both_nibbles_and_the_recorded_side(self):
        line = entity('Triggers.ChangeDynamicPropertyTrigger', visible=None, details=dict(
            dispatch=0x1A, forward=3, backward=15, side=2))
        slot = record(0x1A, phase=2, parameter=0xF3, size=16)
        slot[2] = 2
        slot[4:10] = bytes.fromhex('71 00 01 82 02 00')
        line['position'] = [256 << 16, 2 << 16]
        metrics = observe(0x1D08, slot, line)['pools']['event']['metrics']
        for key in ('position', 'forward', 'backward', 'side'):
            self.assertEqual(1, metrics[key]['equal'], key)
        self.assertIsNone(dispatch('event', entity('Triggers.ChangeDynamicPropertyTrigger')))
        line['nativeActor']['dispatch'] = 0x1B
        self.assertIsNone(dispatch('event', line))

    def test_effect_programs_are_disambiguated_before_interpreting_scratch_words(self):
        impact = entity('Effects.X1LemonImpact', details={'sourceShot': 0x1268})
        slot = record(9, phase=1, parameter=1, size=32)
        slot[26:28] = bytes.fromhex('68 12')
        values = measurements('effect', impact, slot)
        self.assertEqual((0x1268, 0x1268), values['sourceShot'])
        self.assertNotIn('velocity', values)
        slot[11] = 0
        wrong = measurements('effect', impact, slot)
        self.assertEqual((0, 1), wrong['parameter'])
        self.assertNotIn('sourceShot', wrong)

    def test_lift_contact_delay_release_motor_and_arrival_are_independent(self):
        slot = record(0x3D)
        for phase, step, controller, aboard in ((0, 0, 0, False), (2, 0, 2, True), (2, 2, 3, False),
                                                (2, 4, 3, True), (4, 0, 4, False), (4, 1, 4, False)):
            slot[2:4] = bytes((phase, step))
            slot[0x2C] = 4 if aboard else 0
            slot[0x33:0x36] = bytes((0, 63, 16))
            lift = entity('XSharp.Objects.X1.BoomerKuwangerElevator', details=dict(
                phase=controller, step=step, supported=aboard, delay=0, motorDelay=63, motorInterval=16))
            fields = measurements('enemy', lift, slot)
            for field in ('phase', 'step', 'supported'):
                self.assertEqual(fields[field][0], fields[field][1], field)
            if phase == 2:
                self.assertEqual((63, 63), fields['motorDelay'])
                self.assertEqual((16, 16), fields['motorInterval'])
            slot[0x2C] ^= 4
            slot[3] ^= 2
            fields = measurements('enemy', lift, slot)
            self.assertEqual((not aboard, aboard), fields['supported'])
            self.assertEqual((step ^ 2, step), fields['step'])

    def test_legacy_frames_remain_partial_and_wrong_selectors_have_no_field_credit(self):
        lift = entity('XSharp.Objects.X1.BoomerKuwangerElevator')
        slot = record(0x3D)
        metrics = observe(0xE68, slot, lift)['pools']['enemy']['metrics']
        self.assertEqual(1, metrics['phase']['unavailable'])
        self.assertEqual(1, metrics['position']['equal'])
        slot[10] = 0x16
        pool = observe(0xE68, slot, lift)['pools']['enemy']
        self.assertEqual(1, pool['selectorMismatch'])
        self.assertFalse(pool['metrics'])

    def test_body_and_root_of_composite_do_not_share_a_live_position(self):
        # Pending Axe Max uses the root marker. The initialized record belongs
        # to its linked lumberjack, while the root stays at the log pile.
        slot = record(0x0B, phase=4, parameter=9)
        slot[2], slot[5], slot[8], slot[0x27], slot[0x3B] = 2, 40, 12, 0x85, 7
        owner = entity('Enemies.AxeMax.AxeMax', details=dict(
            bodyPosition=[40 << 16, 12 << 16], bodyHealth=5 << 16, phase=4, subphase=2,
            actionTimer=7, regenerationTimer=9))
        metrics = observe(0xE68, slot, owner)['pools']['enemy']['metrics']
        for key in ('position', 'health', 'phase', 'subphase', 'actionTimer', 'regenerationTimer'):
            self.assertEqual(1, metrics[key]['equal'], key)
        owner['nativeActor'] = None
        self.assertIsNone(measurements('enemy', owner, slot)['position'][1])
        owner['state'].update(spawning=True, alive=False)
        self.assertIsNone(measurements('enemy', owner, slot)['position'][1])
        slot[1] = 0
        self.assertEqual([0, 0], measurements('enemy', owner, slot)['position'][1])

    def test_attack_only_bytes_and_bomb_counters_are_conditioned_on_the_native_routine(self):
        gun = entity('Enemies.GunVolt.GunVolt', details=dict(
            phase=2, idleTicks=41, history=3, remainingMissiles=2, pattern=5))
        slot = record(0x29)
        slot[52:56] = bytes((41, 2, 5, 3))
        idle = measurements('enemy', gun, slot)
        self.assertEqual((41, 41), idle['idleTicks'])
        self.assertNotIn('pattern', idle)
        slot[1] = 4
        self.assertEqual((5, 5), measurements('enemy', gun, slot)['pattern'])
        shot = entity('Enemies.BombBeen.BombBeenBomb', details=dict(phase=6, image=12, fuseStage=2, fuseRemaining=4))
        child = record(0x0B, phase=6)
        child[23], child[0x37], child[0x38] = 12, 2, 4
        values = measurements('child', shot, child)
        self.assertEqual((2, 2), values['fuseStage'])
        self.assertEqual((4, 4), values['fuseRemaining'])
        child[1] = 2
        self.assertNotIn('fuseStage', measurements('child', shot, child))

    def test_logical_carrier_uses_byte_and_word_clocks_and_preserves_low_speed_bits(self):
        ship = entity('XSharp.Enemies.X1.RoadAttackerCarrier', visible=None, details=dict(
            phase=10, step=4, turn=9, horizontal=-1, engineTimer=4, retired=2))
        slot = record(0x1A)
        slot[2], slot[3], slot[14], slot[0x39] = 10, 4, 2, 4
        slot[26:28] = bytes.fromhex('e0 ff')
        slot[0x33:0x35] = bytes.fromhex('09 f0')
        first = measurements('enemy', ship, slot)
        self.assertEqual((9, 9), first['turnTimer'])
        self.assertEqual((-8192, -8192), first['horizontalVelocity'])
        self.assertNotIn('visible', first)
        self.assertNotIn('lifecycle', first)
        slot[3], slot[26] = 10, 0xe1
        next_values = measurements('enemy', ship, slot)
        self.assertEqual((0xf009, 9), next_values['turnTimer'])
        self.assertEqual((-7936, -8192), next_values['horizontalVelocity'])

    def test_boss_action_and_image_are_semantic_not_raw_enum_or_atlas_cell(self):
        boss = entity('Enemies.Bosses.ChillPenguin.ChillPenguin')
        boss['state']['id'] = 6  # HANGING, not native action 6
        boss['animation'] = {'name': 'Hanging', 'frame': 8, 'cell': 2}
        slot = record(2, phase=4)
        slot[2], slot[23] = 2, 0x92
        values = measurements('enemy', boss, slot)
        self.assertEqual((2, 2), values['action'])
        self.assertEqual((18, 18), values['image'])
        boss['animation']['frame'] = -1
        self.assertIsNone(measurements('enemy', boss, slot)['image'][1])
        slot[1] = 6
        self.assertNotIn('action', measurements('enemy', boss, slot))

    def test_stun_pose_hidden_portrait_and_detached_passenger(self):
        shot = entity('XSharp.Enemies.X1.IntroStunShot')
        shot['animation'] = dict(sequence='Shock', frame=1)
        child = record(0x16, phase=1)
        child[2], child[23] = 2, 56
        match = observe(0x1428, child, shot)['pools']['child']
        self.assertEqual(1, match['matchedHidden'])
        self.assertEqual(1, match['metrics']['image']['equal'])
        owner = entity('XSharp.Enemies.X1.IntroDialoguePortrait')
        portrait = record(0x3C)
        portrait[23] = 99
        self.assertNotIn('image', measurements('enemy', owner, portrait))
        self.assertEqual(1, observe(0xE68, portrait, owner)['pools']['enemy']['matchedHidden'])
        passenger = entity('XSharp.Enemies.X1.RoadAttackerPassenger', details=dict(image=42, remaining=7))
        armor = record(0x32)
        armor[23], armor[19], armor[0x27] = 42, 7, 128
        metrics = observe(0xE68, armor, passenger)['pools']['enemy']['metrics']
        for key in ('health', 'image', 'imageTimer'):
            self.assertEqual(1, metrics[key]['equal'])

    def test_road_projectile_keeps_only_horizontal_velocity_and_held_head_skips_stale_hp(self):
        bullet = entity('XSharp.Enemies.X1.RoadAttackerShot')
        bullet['velocity'] = [-65536, 123]
        slot = record(0x0A)
        slot[26:30] = bytes.fromhex('00 ff 12 34')
        fields = measurements('child', bullet, slot)
        self.assertEqual((-65536, -65536), fields['horizontalVelocity'])
        self.assertNotIn('velocity', fields)
        head = entity('XSharp.Enemies.X1.CrusherHead')
        head['velocity'] = [-65536, -0x341200]
        slot[1], slot[10], slot[0x27] = 0, 9, 99
        fields = measurements('child', head, slot)
        self.assertEqual(head['velocity'], fields['velocity'][0])
        self.assertNotIn('lifecycle', fields)
        self.assertNotIn('health', fields)
        self.assertNotIn('image', fields)

    def test_selector_zero_and_parameter_zero_are_valid_values(self):
        lock = entity('Triggers.CameraLockTrigger', visible=None, details=dict(region=0))
        data = record(0, phase=1, size=16)
        metrics = observe(0x1D08, data, lock)['pools']['event']['metrics']
        self.assertEqual(1, metrics['region']['equal'])
        self.assertEqual(1, metrics['phase']['different'])  # initialized lock requires phase 2
        marker = entity('Triggers.CheckpointTriggerOnce', visible=None, details=dict(activation='AtOrBeforeY', target=2))
        data[10], data[11] = 11, 0xC2
        metrics = observe(0x1D08, data, marker)['pools']['event']['metrics']
        for key in ('phase', 'activation', 'target'):
            self.assertEqual(1, metrics[key]['equal'], key)

    def test_tortoise_projectiles_and_deferred_blast_use_distinct_pools(self):
        for pool, name, selector in (
            ('enemy', 'Enemies.MegaTortoise.MegaTortoise', 0x5B),
            ('child', 'Enemies.MegaTortoise.X1MegaTortoiseBomb', 0x25),
            ('enemy', 'XSharp.Enemies.X1.SkyClawBlast', 0x4A),
        ):
            actor = entity(name, details=dict(phase=2, subphase=0, counter=27,
                script=dict(cursor=0xB6BE, flags=1, image=2, remaining=4)))
            self.assertEqual(selector, dispatch(pool, actor))
            self.assertIsNone(dispatch('enemy' if pool == 'child' else 'child', actor))
            data = record(selector)
            data[15], data[19], data[20], data[21], data[23] = 1, 4, 0xBE, 0xB6, 0x82
            data[0x34] = 27
            fields = measurements(pool, actor, data)
            for key in ('phase', 'animationFlags', 'image', 'imageTimer', 'animationCursor',
                        'visible', 'velocity', 'position', 'health'):
                self.assertEqual(*fields[key], key)
            if selector == 0x5B:
                self.assertEqual((27, 27), fields['counter'])
            data[20] += 3
            self.assertEqual((0xB6C1, 0xB6BE), measurements(pool, actor, data)['animationCursor'])
        pending = entity('Enemies.MegaTortoise.X1MegaTortoiseBomb', pending=True)
        fields = measurements('child', pending, record(0x25, phase=0))
        self.assertIn('velocity', fields)
        self.assertNotIn('animationCursor', fields)

    def test_tortoise_launch_is_effect_10_variant_28_and_owns_a_separate_clock(self):
        actor = entity('Enemies.MegaTortoise.X1MegaTortoiseLaunch',
                       details=dict(cursor=0xE1AA, remaining=3, image=8, flags=0))
        self.assertEqual(0x10, dispatch('effect', actor))
        data = record(0x10, phase=1, parameter=0x28, size=32)
        data[19:24] = bytes.fromhex('03 aa e1 98 88')
        fields = measurements('effect', actor, data)
        self.assertEqual((0x28, 0x28), fields['parameter'])
        self.assertEqual((0xE1AA, 0xE1AA), fields['animationCursor'])
        data[11] = 14
        fields = measurements('effect', actor, data)
        self.assertEqual((14, 0x28), fields['parameter'])
        self.assertNotIn('animationCursor', fields)

    def test_repeated_explosion_images_do_not_collapse_the_script_age(self):
        blast = entity('Effects.X1SmallExplosionEffect')
        blast['timers'] = dict(age=3)
        blast['animation'] = dict(frame=4)
        slot = record(2, phase=1, parameter=5, size=32)
        slot[19:24] = bytes.fromhex('03 63 a8 08 05')
        values = measurements('effect', blast, slot)
        self.assertEqual((3, 3), values['explosionAge'])
        self.assertEqual((4, 4), values['animationFrame'])
        slot[19:22] = bytes.fromhex('01 5d a8')
        self.assertEqual((0, 3), measurements('effect', blast, slot)['explosionAge'])
        slot[20] += 1
        self.assertIsNone(measurements('effect', blast, slot)['explosionAge'][0])


if __name__ == '__main__':
    unittest.main()
