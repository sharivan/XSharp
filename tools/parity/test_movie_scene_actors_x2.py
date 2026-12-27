"""X2 slot projections, using synthetic diagnostics only."""
import struct
import unittest

import compare_movie_scene as scene
import test_compare_movie_scene as fixture
from movie_scene_actors import ActorComparison
from movie_scene_actors_x2 import ACLANDA, BUSTER, CROSSING, DEBRIS, GAMEPLAY, LOCK, PALETTE, SCRIVER, SHOT


def entity(kind, **details):
    return dict(type=kind, visible=False, position=[0, 0], velocity=[0, 0], health=0, slot=0,
                nativeActor=details, state=dict(alive=True, spawning=False))


class X2ActorsTests(unittest.TestCase):
    def compare(self, pool, address, slot, actor):
        memory = bytearray(8192)
        memory[address:address+len(slot)] = slot
        actor['ownedSlots'] = [address]
        audit = ActorComparison('x2')
        audit.observe(0, {'entity:8:1': actor}, memory)
        return audit.report()['pools'][pool]

    def slot(self, selector, routine=2, length=64):
        slot = bytearray(length)
        slot[0] = 1
        slot[1] = routine
        slot[10] = selector
        return slot

    def test_x2_particle_compares_its_real_slot_and_rendered_cell_with_retained_fractions(self):
        slot = self.slot(1, routine=1, length=32)
        slot[0] = 255
        slot[4:10] = bytes((29, 140, 0, 33, 60, 0))
        slot[17], slot[22], slot[23] = 64, 0x6F, 0x90
        actor = entity('XSharp.Engine.Entities.Effects.ChargingEffect',
                       particleStage=1, particleImage=16, facingRight=True)
        actor.update(position=[(140 * 256 + 29) << 8, (60 * 256 + 33) << 8])
        result = self.compare('pool0B48', 0x0B68, slot, actor)
        self.assertEqual(result['matched'], 1)
        self.assertEqual(set(result['metrics']),
                         {'position', 'initialized', 'particleStage', 'particleImage', 'facingRight'})
        self.assertTrue(all(field['equal'] == 1 for field in result['metrics'].values()))
        actor['position'][0] += 1
        slot[1], slot[17], slot[22], slot[23] = 0, 0, 0x70, 0x91
        fields = self.compare('pool0B48', 0x0B68, slot, actor)['metrics']
        self.assertTrue(all(field['different'] == 1 for field in fields.values()))
        slot[10] = 7
        self.assertEqual(self.compare('pool0B48', 0x0B68, slot, actor)['selectorMismatch'], 1)

    def test_x2_particle_identity_still_requires_a_real_slot_owner(self):
        memory = bytearray(8192)
        memory[0x0B48:0x0B68] = self.slot(1, routine=1, length=32)
        particle = entity('XSharp.Engine.Entities.Effects.ChargingEffect',
                          particleStage=1, particleImage=1, facingRight=True)
        audit = ActorComparison('x2')
        audit.observe(0, {'particle': particle}, memory)
        self.assertEqual(audit.report()['pools']['pool0B48']['unlinked'], 1)

    def test_sinking_platform_compares_the_real_timer_request_and_stored_velocity(self):
        slot = self.slot(0x12, length=48)
        slot[7] = 40
        slot[14], slot[47] = 0x81, 143
        struct.pack_into('<H', slot, 8, 448)
        actor = entity('XSharp.Engine.Entities.Objects.X2SinkingPlatform',
                       phase='Waiting', periodicTicks=143, drawRequested=True, velocity=[0, 0])
        actor.update(position=[0, (448 * 256 + 40) << 8], velocity=None)
        result = self.compare('stage', 0x1518, slot, actor)
        self.assertEqual(result['matched'], 1)
        self.assertEqual(set(result['metrics']),
                         {'position', 'phase', 'periodicTicks', 'drawRequested', 'velocity'})
        self.assertTrue(all(field['equal'] == 1 for field in result['metrics'].values()))
        actor['position'][1] += 1
        slot[2], slot[14], slot[47] = 2, 0, 142
        struct.pack_into('<h', slot, 28, -55)
        result = self.compare('stage', 0x1518, slot, actor)
        self.assertTrue(all(field['different'] == 1 for field in result['metrics'].values()))
        slot[1] = slot[2] = 0
        actor['position'][1] -= 1
        actor['state'].update(alive=False, spawning=True)
        actor['nativeActor'].update(phase='Pending', velocity=[0, 55 << 8], drawRequested=False)
        pending = self.compare('stage', 0x1518, slot, actor)
        self.assertEqual(pending['matchedPending'], 1)
        self.assertNotIn('periodicTicks', pending['metrics'])
        self.assertTrue(all(field['equal'] == 1 for field in pending['metrics'].values()))
        slot[10] = 2
        self.assertEqual(self.compare('stage', 0x1518, slot, actor)['selectorMismatch'], 1)

    def test_vertical_door_checks_real_owner_phase_parameter_and_subpixels(self):
        slot = self.slot(7, routine=0, length=48)
        slot[11] = 0x87
        slot[7:10] = bytes((71, 135, 0))
        struct.pack_into('<hh', slot, 26, 288, 317)
        actor = entity('XSharp.Engine.Entities.Objects.X2VerticalDoor',
                       startsBossBattle=True, keepsSlotOffscreen=True, phase='Pending')
        actor.update(position=[0, (135 * 256 + 71) << 8], velocity=None)
        actor['state'].update(alive=False, spawning=True)
        pending = self.compare('stage', 0x1518, slot, actor)
        self.assertEqual(pending['matchedPending'], 1)
        self.assertEqual(set(pending['metrics']), {'position', 'phase', 'startsBossBattle', 'keepsSlotOffscreen'})
        for field in pending['metrics'].values():
            self.assertEqual(field['equal'], 1)
        slot[1] = 2
        slot[11] = 7
        actor['position'][1] += 1
        for field in self.compare('stage', 0x1518, slot, actor)['metrics'].values():
            self.assertEqual(field['different'], 1)
        slot[10] = 0x11
        self.assertEqual(self.compare('stage', 0x1518, slot, actor)['selectorMismatch'], 1)

    def test_stage_health_uses_selector_size_and_exact_fractional_motion_only(self):
        for name, parameter in (('BigHealthRecover', 128), ('SmallHealthRecover', 2), ('SmallHealthRecover', 130)):
            with self.subTest(parameter=parameter):
                slot = self.slot(2, length=48)
                slot[11] = parameter
                slot[7:10] = bytes((51, 185, 0))
                struct.pack_into('<hh', slot, 26, 0, -55)
                actor = entity('XSharp.Engine.Entities.Items.' + name)
                actor.update(position=[0, (185 * 256 + 51) << 8], velocity=[0, 55 << 8])
                result = self.compare('stage', 0x1518, slot, actor)
                self.assertEqual(result['matched'], 1)
                self.assertEqual(set(result['metrics']), {'position', 'velocity', 'smallPickup'})
                for field in result['metrics'].values():
                    self.assertEqual(field['equal'], 1)
                slot[11] ^= 2
                actor['position'][1] += 1
                actor['velocity'][1] -= 1
                for field in self.compare('stage', 0x1518, slot, actor)['metrics'].values():
                    self.assertEqual(field['different'], 1)
                slot[10] = 1
                self.assertEqual(self.compare('stage', 0x1518, slot, actor)['selectorMismatch'], 1)

    def test_stage_health_pulse_decodes_the_two_visits_of_each_supported_cell(self):
        for name, parameter, script in (('BigHealthRecover', 128, 0xBB5C), ('SmallHealthRecover', 2, 0xBB6F)):
            actor = entity('XSharp.Engine.Entities.Items.' + name)
            actor['visible'] = True
            actor['state']['hiddenNext'] = False
            slot = self.slot(2, length=48)
            slot[11], slot[14], slot[22] = parameter, 129, 18
            for i, frame in enumerate((7, 0, 1, 2, 3, 4, 5, 6)):
                slot[19] = 2 - i % 2
                struct.pack_into('<H', slot, 20, script + (i // 2) * 3)
                actor['animation'] = dict(sequence=name + 'Idle', frame=frame)
                fields = self.compare('stage', 0x1518, slot, actor)['metrics']
                self.assertEqual(fields['pulseFrame']['equal'], 1)
                self.assertEqual(fields['drawRequested']['equal'], 1)
            actor['animation']['frame'] += 1
            actor['state']['hiddenNext'] = True
            fields = self.compare('stage', 0x1518, slot, actor)['metrics']
            self.assertEqual(fields['pulseFrame']['different'], 1)
            self.assertEqual(fields['drawRequested']['different'], 1)
            slot[19] = 8
            fields = self.compare('stage', 0x1518, slot, actor)['metrics']
            self.assertNotIn('pulseFrame', fields)

    def test_scriver_exact_fields_and_single_managed_fixed_bit_differences(self):
        slot = self.slot(9, 8)
        slot[2] = 6
        slot[17] = 64
        slot[39] = 0x84
        slot[51], slot[52], slot[54], slot[55] = 123, 1, 44, 1
        slot[15], slot[19], slot[23] = 129, 5, 0x90
        struct.pack_into('<H', slot, 20, 0xBB01)
        struct.pack_into('<hh', slot, 26, -314, 1201)
        struct.pack_into('<H', slot, 32, 0xF123)
        observed = dict(mode=8, substate=6, facingClock=123, canFace=1, idleTimer=44,
                        drillTipContact=True, collisionDefinition=0xF123, animationRemaining=5,
                        animationFlags=129, animationFrame=16, animationScript=0xBB01)
        actor = entity(SCRIVER, controller=observed, facingRight=True)
        actor.update(velocity=[-314 << 8, -1201 << 8], health=4 << 16)
        fields = self.compare('enemy', 0xD18, slot, actor)['metrics']
        for key, result in fields.items():
            self.assertEqual(result['equal'], 1, key)
        actor['health'] += 1
        actor['velocity'][0] -= 1
        observed['animationFrame'] = 0x90
        observed['canFace'] = True
        fields = self.compare('enemy', 0xD18, slot, actor)['metrics']
        for key in ('velocity', 'health', 'animationFrame', 'canFace'):
            self.assertEqual(fields[key]['different'], 1, key)

    def test_aclanda_body_head_and_projectile_have_distinct_layouts(self):
        body = self.slot(0x5B)
        body[2], body[3], body[11], body[51], body[53] = 4, 6, 0x40, 13, 0
        details = dict(routine=2, attack=4, substate=6, part=0, timer=13, headLost=False)
        actor = entity(ACLANDA, controller=details)
        fields = self.compare('enemy', 0x1098, body, actor)['metrics']
        for key in ('attack', 'substate', 'timer', 'part', 'headLost'):
            self.assertEqual(fields[key]['equal'], 1, key)
        body[11] = 2
        fields = self.compare('enemy', 0x1098, body, actor)['metrics']
        self.assertEqual(fields['part']['different'], 1)
        self.assertNotIn('timer', fields)
        self.assertNotIn('headLost', fields)
        shot = self.slot(0x29)
        shot[55], shot[58] = 7, 9
        actor = entity(SHOT, controller=dict(timer=7, flashRemaining=9))
        self.assertEqual(self.compare('enemy', 0xD18, shot, actor)['unmappedSelector'], 1)
        fields = self.compare('projectile', 0x14D8, shot, actor)['metrics']
        self.assertEqual(fields['timer']['equal'], 1)
        self.assertEqual(fields['flash']['equal'], 1)

    def test_zero_buster_selector_and_full_charge_stale_fields(self):
        slot = self.slot(0)
        actor = entity(BUSTER, dispatch=0, controller=dict(routine=2, poseIndex=0, animationScript=0))
        fields = self.compare('weapon', 0x10D8, slot, actor)['metrics']
        self.assertEqual(fields['pose']['equal'], 1)
        self.assertEqual(fields['velocity']['equal'], 1)
        self.assertNotIn('animationFrame', fields)
        slot[10] = 3
        actor['nativeActor']['dispatch'] = 3
        self.assertNotIn('velocity', self.compare('weapon', 0x12D8, slot, actor)['metrics'])
        slot[2:4] = bytes((2, 2))
        actor['nativeActor']['controller'].update(state=2, substate=2, animationScript=55)
        fields = self.compare('weapon', 0x12D8, slot, actor)['metrics']
        self.assertEqual(fields['velocity']['equal'], 1)
        self.assertEqual(fields['animationScript']['different'], 1)

    def test_production_busters_require_a_matching_controller_family_and_shot_selector(self):
        lemon = 'XSharp.Engine.Entities.Weapons.BusterLemon'
        charge = 'XSharp.Engine.Entities.Weapons.X2StoredBuster'
        for kind, selector in ((lemon, 0), (lemon, 6), (charge, 1), (charge, 3)):
            with self.subTest(kind=kind, selector=selector):
                slot = self.slot(selector)
                slot[60] = 10
                slot[19] = 2
                slot[23] = 0x8C
                struct.pack_into('<H', slot, 20, 0xA97A)
                state = dict(routine=2, state=0, substate=0, poseIndex=10,
                             animationFrame=12, animationRemaining=2, animationFlags=0, animationScript=0xA97A)
                actor = entity(kind, dispatch=selector, facingRight=False, controller=state)
                result = self.compare('weapon', 0x10D8, slot, actor)
                self.assertEqual(result['matched'], 1)
                self.assertEqual(result['metrics']['animationFrame']['equal'], 1)
                self.assertEqual(result['metrics']['pose']['equal'], 1)
                state['routine'] = 6
                fields = self.compare('weapon', 0x10D8, slot, actor)['metrics']
                self.assertEqual(fields['routine']['different'], 1)
                actor['type'] = charge if kind == lemon else lemon
                self.assertEqual(self.compare('weapon', 0x10D8, slot, actor)['unmappedSelector'], 1)
        self.assertEqual(self.compare('weapon', 0x10D8, self.slot(0), entity(lemon))['unmappedSelector'], 1)

    def test_production_lemon_spark_has_a_source_slot_and_no_flight_velocity(self):
        slot = self.slot(9, 1, 32)
        struct.pack_into('<H', slot, 26, 0x10D8)
        actor = entity('XSharp.Engine.Entities.Effects.X2LemonImpact', producer=0x10D8)
        fields = self.compare('effect', 0x1898, slot, actor)['metrics']
        self.assertEqual(fields['producer']['equal'], 1)
        self.assertNotIn('velocity', fields)
        actor['nativeActor']['producer'] = 0x1118
        self.assertEqual(self.compare('effect', 0x1898, slot, actor)['metrics']['producer']['different'], 1)

    def test_effect_draw_request_is_independent_of_occupancy_and_reused_speed_bytes(self):
        slot = self.slot(9, length=32)
        struct.pack_into('<H', slot, 26, 0x10D8)
        actor = entity(GAMEPLAY+'NativeImpactSpark', producer=0x10D8)
        result = self.compare('effect', 0x1CF8, slot, actor)
        self.assertEqual(result['matchedHidden'], 1)
        fields = result['metrics']
        self.assertEqual(fields['producer']['equal'], 1)
        self.assertEqual(fields['drawRequested']['equal'], 1)
        self.assertNotIn('velocity', fields)
        slot[10], slot[14], slot[16] = 0x37, 128, 3
        debris = entity(DEBRIS, dispatch=0x37, controller=dict(counter=3))
        fields = self.compare('effect', 0x1818, slot, debris)['metrics']
        self.assertEqual(fields['counter']['equal'], 1)
        self.assertEqual(fields['drawRequested']['different'], 1)
        self.assertEqual(fields['velocity']['different'], 1)

    def test_logical_event_parameters_and_repurposed_marker_bytes(self):
        slot = self.slot(0, 0, 16)
        slot[4], slot[7] = 128, 128
        actor = entity(LOCK)
        actor['visible'] = None
        fields = self.compare('event', 0x1E08, slot, actor)['metrics']
        self.assertEqual(fields['marker']['equal'], 1)
        slot[1] = 2
        fields = self.compare('event', 0x1E08, slot, actor)['metrics']
        self.assertEqual(fields['marker']['unavailable'], 1)
        slot[2], slot[10], slot[11] = 2, 0x19, 0xB1
        crossing = entity(CROSSING, dispatch=0x19, forward=1, backward=11, side=2)
        fields = self.compare('event', 0x1D18, slot, crossing)['metrics']
        for key in ('marker', 'forward', 'backward', 'side'):
            self.assertEqual(fields[key]['equal'], 1, key)
        slot[1], slot[10], slot[11] = 1, 0x12, 8
        struct.pack_into('<HB', slot, 4, 4800, 8)
        sunset = entity(PALETTE, start=8, timer=4800, cursor=8)
        fields = self.compare('event', 0x1D18, slot, sunset)['metrics']
        self.assertEqual(fields['marker']['unavailable'], 1)
        self.assertEqual(fields['sunsetTimer']['equal'], 1)
        self.assertEqual(fields['sunsetCursor']['equal'], 1)

    def test_regular_roster_dispatch_never_borrows_projectile_pool(self):
        slot = self.slot(0x42)
        actor = entity('XSharp.Enemies.X2.Synthetic', pool='enemy', dispatch=0x42)
        result = self.compare('enemy', 0xD58, slot, actor)
        self.assertEqual(result['matched'], 1)
        self.assertEqual(set(result['metrics']), {'position'})
        self.assertEqual(self.compare('projectile', 0x1318, slot, actor)['unmappedSelector'], 1)
        actor['nativeActor']['dispatch'] = True
        with self.assertRaisesRegex(ValueError, 'selector'):
            self.compare('enemy', 0xD58, slot, actor)


    def test_disk_boy_body_child_and_disk_switch_state_fields_and_validate_owner_links(self):
        body = self.slot(0x49)
        body[2], body[3], body[39] = 2, 4, 16
        body[0x34:0x39] = bytes((3, 11, 128, 1, 1))
        control = dict(state=2, step=4, proximityBand=3, timer=11, shieldCondition=128,
                       shieldVisible=True, diskOutstanding=True)
        actor = entity('XSharp.Enemies.X2.DiskBoy08', controller=control)
        actor['health'] = 16 << 16
        fields = self.compare('enemy', 0xD18, body, actor)['metrics']
        for field in ('action', 'step', 'health', 'proximityBand', 'timer', 'shieldCondition',
                      'shieldEnabled', 'diskOutstanding'):
            self.assertEqual(fields[field]['equal'], 1, field)
        shield = self.slot(0x4A)
        struct.pack_into('<H', shield, 0x37, 0xD18)
        child = entity('XSharp.Enemies.X2.DiskBoyShield', controller=dict(owner=0xD18, step=0))
        fields = self.compare('enemy', 0xD58, shield, child)['metrics']
        self.assertEqual(fields['owner']['equal'], 1)
        self.assertNotIn('shieldEnabled', fields)
        disk = self.slot(0x20)
        disk[2], disk[0x39], disk[0x3A] = 4, 12, 45
        struct.pack_into('<H', disk, 0x37, 0xD58)
        shot = entity('XSharp.Enemies.X2.DiskBoyProjectile', controller=dict(owner=0xD18, wait=12, lifetime=45))
        fields = self.compare('projectile', 0x1318, disk, shot)['metrics']
        self.assertEqual(fields['owner']['different'], 1)
        self.assertEqual(fields['wait']['equal'], 1)
        self.assertEqual(fields['lifetime']['equal'], 1)

    def test_regular_hidden_repair_and_hanging_actor_use_independent_clocks(self):
        slot = self.slot(0x16)
        slot[3], slot[0x27], slot[0x33], slot[0x34], slot[0x36], slot[0x37] = 4, 255, 0, 2, 1, 1
        actor = entity('XSharp.Enemies.X2.GarakutaRobot',
                       controller=dict(mode=2, step=4, layer=1, remaining=0, spawnIndex=2, hidden=True))
        actor['health'] = 127 << 16
        fields = self.compare('enemy', 0xD18, slot, actor)['metrics']
        for field in ('routine', 'step', 'health', 'layer', 'spawnIndex', 'flicker'):
            self.assertEqual(fields[field]['equal'], 1, field)
        slot[10], slot[2], slot[3] = 0x11, 8, 12
        slot[19], slot[23] = 6, 0x84
        hanged = entity('XSharp.Enemies.X2.HangedReploid',
                        controller=dict(state=8, step=12, animation=dict(remaining=6, frame=4)))
        fields = self.compare('enemy', 0xD58, slot, hanged)['metrics']
        for field in ('action', 'step', 'animationFrame', 'animationRemaining'):
            self.assertEqual(fields[field]['equal'], 1, field)
        self.assertNotIn('layer', fields)
        slot[1] = 4
        self.assertNotIn('action', self.compare('enemy', 0xD58, slot, hanged)['metrics'])
        piece = self.slot(4)
        piece[11], piece[0x39] = 3, 1
        shot = entity('XSharp.Enemies.X2.GarakutaPiece', controller=dict(subtype=3, arrivals=1))
        fields = self.compare('projectile', 0x1318, piece, shot)['metrics']
        self.assertEqual(fields['subtype']['equal'], 1)
        self.assertEqual(fields['arrivals']['equal'], 1)

    def test_integrated_frame_zero_callback_legacy_census_and_digest_guard(self):
        case = fixture.SceneComparisonTests()
        case.setUp()
        self.addCleanup(case.doCleanups)
        case.fixture('x2')
        for frame, row in enumerate(case.rows):
            actor = entity(SCRIVER, ownedSlots=[0xD18])
            row['entities']['entity:2:1'] = actor
            start = frame * 8192 + 0xD18
            case.samples[start:start+64] = self.slot(9)
        case.write()
        records = []
        result = scene.compare(case.movie, case.trace, case.entry, [], case.root, actor_observer=records.append)
        census = result['observations']
        self.assertEqual(census['occupiedEnemySlots'], 3)
        self.assertEqual(census['linkedPositionsEqual'], 3)
        self.assertEqual(census.get('noUniqueManagedLink', 0), 0)
        self.assertEqual(result['actorComparison']['pools']['enemy']['matchedHidden'], 3)
        self.assertEqual([record['frame'] for record in records], [0, 1, 2])
        self.assertFalse(result['wholeSceneParity'])
        self.assertFalse(result['actorComparison']['wholeSceneParity'])
        case.entry['native']['sceneSha256'] = 'f' * 64
        with self.assertRaisesRegex(ValueError, 'digest'):
            case.compare()
        result = scene.compare(case.movie, case.trace, None, [], case.root)
        self.assertNotIn('actorComparison', result)


if __name__ == '__main__':
    unittest.main()
