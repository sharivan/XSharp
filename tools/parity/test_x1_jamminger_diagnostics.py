"""X1 actor records and owner checks. No movie files or rendering required."""
import unittest

from audit_x1_inventory import Inventory
from movie_scene_actors_x1 import measurements
from movie_scene_x1_inventory import snapshot
from test_movie_scene_x1_inventory import actor, host, result


def put(memory, address, code, phase=2, param=0, status=1):
    slot = memoryview(memory)[address:]
    slot[0], slot[1], slot[10], slot[11] = status, phase, code, param
    return slot


def word(slot, offset, value):
    slot[offset:offset+2] = value.to_bytes(2, 'little')


def player():
    x = actor(1, 'Player')
    x['state'].update(direction=4, player=dict(controllerName='STAND', controllerVelocity=[0, 0],
                                               x1Charge=dict(phase=4)))
    return x


class X1IntroActorTests(unittest.TestCase):
    def test_highway_light_zero_is_live_without_a_marker_coordinate(self):
        raw = bytearray(8192)
        slot = put(raw, 0x1D58, 0x11, phase=0, param=3)
        slot[4], slot[9] = 6, 30
        word(slot, 5, 1234)
        word(slot, 7, 64)
        word(slot, 12, 0xFA02)
        for phase in (0, 1):
            slot[1] = phase
            light = snapshot(raw)['slots'][0x1D58]
            self.assertEqual('HighwayLight', light['family'])
            self.assertIsNone(light['placementIndex'])
            self.assertIsNone(light['position'])
            self.assertIsNone(light['drawBit'])
            self.assertIs(False, light['pending'])
            self.assertEqual([6, 1234, 64, 30, 3], [light[k] for k in ('level', 'left', 'gap', 'wait', 'parameter')])
        raw[0x1F18] = 1
        light = snapshot(raw)['slots'][0x1D58]
        self.assertTrue(light['sleeping'])

    def test_jamminger_slowdown_uses_the_live_axis_bytes_and_real_latch(self):
        raw = bytearray(8192)
        slot = put(raw, 0xF28, 0x36, phase=4)
        word(slot, 12, 0xFA02 + 5 * 9)
        word(slot, 0x37, 4567)
        slot[0x34:0x37] = bytes((16, 1, 4))
        slot[0x1E:0x20] = bytes((20, 26))
        body = actor(6, 'Enemies.Jamminger', 0xF28)
        body['nativeActor'] = dict(slowdownHorizontal=20, slowdownUpward=26, homeX=4567,
                                   quadrant=4, pendingContact=True, counter=16)
        parsed = snapshot(raw)['slots'][0xF28]
        self.assertEqual(9, parsed['placementIndex'])
        self.assertEqual('Jamminger', parsed['family'])
        self.assertEqual(26, parsed['slowdownHorizontal'])
        self.assertEqual(20, parsed['slowdownUpward'])
        fields = measurements('enemy', body, slot[:64])
        self.assertEqual((26, 20), fields['slowdownHorizontal'])
        self.assertEqual((20, 26), fields['slowdownUpward'])
        self.assertEqual((4567, 4567), fields['homeX'])
        self.assertEqual((True, True), fields['pendingContact'])
        slot[1] = 6
        self.assertNotIn('slowdownHorizontal', measurements('enemy', body, slot[:64]))
        self.assertNotIn('quadrant', snapshot(raw)['slots'][0xF28])
        slot[1] = 0
        pending = snapshot(raw)['slots'][0xF28]
        self.assertTrue(pending['pending'])
        self.assertNotIn('homeX', pending)
        self.assertNotIn('pendingContact', measurements('enemy', body, slot[:64]))

    def test_ammo_drop_does_not_inherit_the_old_placement_or_blend_draw_states(self):
        raw = bytearray(8192)
        slot = put(raw, 0x1658, 1, phase=0)
        word(slot, 12, 0xFA02)
        word(slot, 28, 0xFF80)
        word(slot, 20, 0xA822)
        slot[19], slot[22], slot[23], slot[15] = 1, 7, 2, 128
        pickup = actor(3, 'Items.BigAmmoRecover', 0x1658)
        pickup['state']['hiddenNext'] = True
        pickup.update(nativeActor=dict(collected=False), animation=dict(frame=7))
        parsed = snapshot(raw)['slots'][0x1658]
        self.assertEqual('BigAmmoRecover', parsed['family'])
        self.assertTrue(parsed['pending'])
        self.assertEqual([0, 32768], parsed['velocity'])
        self.assertNotIn('image', parsed)
        self.assertIsNone(parsed['placementIndex'])
        slot[1] = 2
        fields = measurements('item', pickup, slot[:48])
        self.assertEqual((7, 7), fields['animationFrame'])
        self.assertEqual((False, False), fields['drawEnabled'])
        slot[23] = 3
        self.assertIsNone(measurements('item', pickup, slot[:48])['animationFrame'][0])
        slot[1], slot[2] = 4, 4
        self.assertEqual((False, False), measurements('item', pickup, slot[:48])['collected'])
        slot[2] = 6
        self.assertEqual((True, False), measurements('item', pickup, slot[:48])['collected'])
        slot[1], slot[3] = 2, 2  # Selected weapon, timed credit before retirement.
        self.assertEqual((True, False), measurements('item', pickup, slot[:48])['collected'])
        slot[11] = 0x81
        self.assertEqual('SmallAmmoRecover', snapshot(raw)['slots'][0x1658]['family'])
        self.assertEqual(0, snapshot(raw)['slots'][0x1658]['placementIndex'])

    def test_effect_source_survives_release_but_cannot_establish_a_parent(self):
        raw = bytearray(8192)
        slot = put(raw, 0x1968, 9, param=1)
        word(slot, 26, 0x1228)
        put(raw, 0x1988, 2, param=5)
        for recycled in (False, True):
            if recycled:
                put(raw, 0x1228, 1)
            effects = snapshot(raw)['slots']
            self.assertEqual('X1SmallExplosionEffect', effects[0x1988]['family'])
            impact = effects[0x1968]
            self.assertEqual('X1LemonImpact', impact['family'])
            self.assertEqual(0x1228, impact['sourceShot'])
            self.assertIsNone(impact['parentSlot'])
            self.assertNotIn('velocity', impact)

    def test_buster_requires_a_unique_slot_and_an_independent_shooter_id(self):
        raw = bytearray(8192)
        raw[0xBA9] = 2
        slot = put(raw, 0x12A8, 0)
        slot[17], slot[60] = 64, 12
        shot = actor(2, 'Weapons.BusterLemon', 0x12A8)
        shot['state'].update(direction=4, id=0)
        shot['nativeActor'] = dict(dashLemon=False, shooter=1, gunPose=12)
        self.assertEqual((12, 12), measurements('shot', shot, slot[:64])['gunPose'])
        self.assertEqual((4, 4), measurements('shot', shot, slot[:64])['direction'])
        word(slot, 0x33, 0xFFFF)
        word(slot, 0x35, 305)
        slot[1] = 8
        shot['nativeActor']['pendingImpact'] = [-1, 305]
        self.assertEqual(([-1, 305], [-1, 305]), measurements('shot', shot, slot[:64])['pendingImpact'])
        slot[1] = 2
        self.assertNotIn('pendingImpact', measurements('shot', shot, slot[:64]))

        def check(*actors):
            return result(raw, *actors, player=player())['metrics']['BusterLemon.shooterIndex']
        self.assertEqual(1, check(shot)['equal'])
        shot['nativeActor']['shooter'] = 3
        self.assertEqual(1, check(shot)['different'])
        shot['nativeActor']['shooter'] = True
        self.assertEqual(1, check(shot)['unavailable'])
        shot['nativeActor']['shooter'] = 1
        self.assertEqual(1, check(shot, actor(9, 'Weapons.BusterSemiCharged', 0x12A8))['unavailable'])
        raw[0xBA9] = 0
        self.assertEqual(1, check(shot)['unavailable'])

    def test_semi_render_clock_uses_contact_pose_and_counts_the_launch_update(self):
        raw = bytearray(8192)
        slot = put(raw, 0x1228, 1, phase=8)
        semi = actor(2, 'Weapons.BusterSemiCharged', 0x1228)
        slot[17], slot[22] = 64, 14
        for age, state, cursor, image, remaining, flags, rendered in (
                (1, 0, 0xAB41, 0, 2, 0, 0), (10, 0, 0xAB4D, 3, 1, 140, 3),
                (11, 1, 0xAB52, 4, 1, 0, 4), (12, 1, 0xAB55, 5, 1, 0, 5),
                (15, 1, 0xAB5B, 5, 1, 128, 5), (16, 1, 0xAB52, 4, 2, 0, 4)):
            word(slot, 20, cursor)
            slot[23], slot[19], slot[15] = image, remaining, flags
            semi['state'].update(id=state, direction=4)
            semi['timers'] = dict(age=age)
            fields = measurements('shot', semi, slot[:64])
            self.assertEqual((state, state), fields['semiState'])
            self.assertEqual((rendered, rendered), fields['semiCell'])
            self.assertEqual(([cursor, remaining, flags], [cursor, remaining, flags]), fields['semiClock'])
        slot[2] = 4
        self.assertNotIn('pendingImpact', measurements('shot', semi, slot[:64]))
        slot[19] = 1
        self.assertNotEqual(*measurements('shot', semi, slot[:64])['semiClock'])
        word(slot, 20, 0xAB60)
        slot[23], slot[19] = 0, 2
        semi['state']['id'] = 2
        self.assertEqual((7, None), measurements('shot', semi, slot[:64])['semiCell'])
        semi['nativeActor'] = dict(impactTicks=10)
        self.assertEqual((7, 7), measurements('shot', semi, slot[:64])['semiCell'])


class X1ChargeRoleTests(unittest.TestCase):
    def setUp(self):
        self.raw = bytearray(8192)
        self.raw[0xBA9] = 2
        self.raw[0xC00] = 4
        slot = put(self.raw, 0xCB8, 1, phase=1, status=255)
        slot[4], slot[7], slot[14], slot[17] = 64, 12, 129, 96
        word(slot, 5, 25)
        word(slot, 8, 55)
        slot[19], slot[22], slot[23] = 1, 0x6F, 129
        word(slot, 20, 0xD210)
        self.effect = actor(20, 'Effects.ChargingEffect', parent=1)
        self.effect['state']['direction'] = 4
        self.effect.update(position=[25 << 16, 55 << 16], timers=dict(age=0),
                           nativeActor=dict(charger=1, stage=1, image=1))

    def observe(self, *agents, x=None):
        check = Inventory(frame=0)
        check.observe(0, dict(host(*agents), player=player() if x is None else x), self.raw)
        return check.report()

    def test_player_role_and_integer_origins_never_create_a_slot_claim(self):
        data = self.observe(self.effect)
        self.assertEqual(1, data['families']['ChargingEffect']['links']['unsupportedPool'])
        self.assertNotIn(0xCB8, data['sample']['links'])
        self.assertEqual('entity:20:1', data['sample']['chargeRole']['key'])
        for name in ('occupancy', 'parentIndex', 'chargerIndex', 'position', 'direction', 'visible',
                     'stage', 'image', 'scriptFromAge'):
            self.assertEqual(1, data['metrics']['ChargingEffect.' + name]['equal'], name)
        self.effect['position'][0] += 1
        self.effect['timers']['age'] = 1
        self.effect['nativeActor'] = None
        metrics = self.observe(self.effect)['metrics']
        self.assertEqual(1, metrics['ChargingEffect.position']['different'])
        self.assertEqual(1, metrics['ChargingEffect.scriptFromAge']['different'])
        self.assertEqual(1, metrics['ChargingEffect.stage']['unavailable'])
        self.assertEqual(1, metrics['ChargingEffect.chargerIndex']['unavailable'])

    def test_rejects_missing_duplicate_conflicting_and_unproven_roles(self):
        def unavailable(*actors, **kw):
            data = self.observe(*actors, **kw)
            self.assertIsNone(data['sample']['chargeRole'])
            self.assertEqual(1, data['metrics']['ChargingEffect.position']['unavailable'])

        unavailable()
        unavailable(self.effect, actor(21, 'Effects.ChargingEffect', parent=1))
        unavailable(self.effect, actor(21, 'Effects.Other', 0xCB8))
        self.effect['state']['parent'] = True
        unavailable(self.effect)
        self.effect['state']['parent'] = 1
        self.effect['nativeActor']['charger'] = 4
        unavailable(self.effect)
        self.effect['nativeActor']['charger'] = 1
        self.effect['state'].update(spawning=True, removing=True)
        unavailable(self.effect)
        self.effect['state'].update(spawning=False, removing=False)
        x = player()
        x['state']['player']['x1Charge'] = None
        unavailable(self.effect, x=x)
        self.raw[0xC00] = 2
        unavailable(self.effect)
        self.raw[0xC00] = 4
        self.raw[0xCD8:0xCF8] = self.raw[0xCB8:0xCD8]
        unavailable(self.effect)
        self.assertEqual(1, self.observe(self.effect)['metrics']['ChargingEffect.occupancy']['different'])
        self.assertEqual(1, self.observe(self.effect)['metrics']['ChargingEffect.parentIndex']['unavailable'])


if __name__ == '__main__':
    unittest.main()
