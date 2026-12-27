"""The Intro encounter owns live, hidden and task-only records in three distinct pools."""
import unittest

from movie_scene_actors_x1 import dispatch
from test_movie_scene_actors_x1 import entity, observe, record


PASSENGER = 'XSharp.Enemies.X1.RoadAttackerPassenger'
TRAIL = 'XSharp.Enemies.X1.IntroArmorTrail'
FLASH = 'XSharp.Enemies.X1.IntroArmorFlash'
DUST = 'XSharp.Objects.X1.RideArmorDust'
WINDOW = 'XSharp.Engine.Entities.HUD.Dialogue'


class EncounterMovieSceneTests(unittest.TestCase):
    def test_hidden_passenger_checks_the_retained_image_and_dispatch_state(self):
        actor = entity(PASSENGER, details=dict(image=31, remaining=4, action=0, step=0, submitted=False))
        actor.update(health=127 << 16)
        slot = record(0x32, parameter=128)
        slot[19], slot[23], slot[39] = 4, 159, 127
        fields = observe(0xEA8, slot, actor)['pools']['enemy']['metrics']
        for name in ('image', 'imageTimer', 'health', 'velocity', 'action', 'step', 'submitted', 'lifecycle'):
            self.assertEqual(1, fields[name]['equal'], name)
        # The presentation can still show the last image while the next pass
        # is inside a blocking call, before the actor reaches $82:80B4.
        actor['visible'] = True
        actor['nativeActor'].update(action=0x24, step=8)
        slot[2], slot[3], slot[14] = 0x24, 8, 1
        fields = observe(0xEA8, slot, actor)['pools']['enemy']['metrics']
        self.assertEqual(1, fields['submitted']['equal'])
        actor['nativeActor'].update(submitted=True, step=0, action=4)
        slot[28:30] = bytes.fromhex('80 fa')
        fields = observe(0xEA8, slot, actor)['pools']['enemy']['metrics']
        for name in ('submitted', 'step', 'action', 'velocity'):
            self.assertEqual(1, fields[name]['different'], name)

    def test_passenger_flash_is_live_when_hidden_and_recoil_is_a_separate_signed_speed(self):
        actor = entity(PASSENGER, details=dict(image=31, remaining=4, action=0, step=0,
                                               submitted=False, flashCooldown=6))
        slot = record(0x32)
        slot[0x3C] = 6
        fields = observe(0xEA8, slot, actor)['pools']['enemy']['metrics']
        self.assertEqual(1, fields['flashCooldown']['equal'])
        self.assertNotIn('armorRecoil', fields)

        slot[2], slot[0x3C] = 0x1C, 4
        slot[0x36:0x38] = (-192).to_bytes(2, 'little', signed=True)
        actor['nativeActor'].update(action=0x1C, recoil=-192)
        fields = observe(0xEA8, slot, actor)['pools']['enemy']['metrics']
        self.assertEqual(1, fields['flashCooldown']['different'])
        self.assertEqual(1, fields['armorRecoil']['equal'])
        actor['nativeActor'].update(flashCooldown=4, recoil=192)
        fields = observe(0xEA8, slot, actor)['pools']['enemy']['metrics']
        self.assertEqual(1, fields['flashCooldown']['equal'])
        self.assertEqual(1, fields['armorRecoil']['different'])

    def test_shared_trail_type_requires_the_controller_variant(self):
        for details in (None, {}, {'jump': 0}, {'jump': 1}, {'jump': 'true'}):
            self.assertIsNone(dispatch('effect', entity(TRAIL, details=details)))
        for name, jump, selector, parameter, image, cursor, timer in (
                (TRAIL, True, 0x2C, 12, 34, 0xC3E5, 2), (TRAIL, False, 0x10, 11, 29, 0xC3D1, 4),
                (FLASH, False, 0x2C, 13, 35, 0xC3ED, 2), (DUST, False, 9, 0, 3, 0xAE40, 5)):
            actor = entity(name, details=dict(jump=jump, image=image, remaining=timer, cursor=cursor, flags=0))
            self.assertEqual(selector, dispatch('effect', actor))
            self.assertIsNone(dispatch('child', actor))
            data = record(selector, phase=1, parameter=parameter, size=32)
            data[19], data[23] = timer, image | 128
            data[20:22] = cursor.to_bytes(2, 'little')
            metrics = observe(0x1948, data, actor)['pools']['effect']['metrics']
            for field in ('parameter', 'image', 'imageTimer', 'animationCursor', 'animationFlags', 'visible'):
                self.assertEqual(1, metrics[field]['equal'], (name, field))
            data[15] ^= 128
            metrics = observe(0x1948, data, actor)['pools']['effect']['metrics']
            self.assertEqual(1, metrics['animationFlags']['different'])
            data[11] ^= 1
            metrics = observe(0x1948, data, actor)['pools']['effect']['metrics']
            self.assertEqual(1, metrics['parameter']['different'])
            self.assertNotIn('image', metrics)

    def test_dialogue_task_has_its_own_phase_and_extents_instead_of_sprite_coordinates(self):
        for details in (None, {}, {'window': 'Opening'}, {'window': 'other', 'introFarewell': True}):
            self.assertIsNone(dispatch('effect', entity(WINDOW, details=details)))
        for name, phase, step in (('WaitForResources', 0, 0), ('Initialize', 0, 1), ('Opening', 1, 0),
                                  ('WaitForText', 1, 2), ('Closing', 1, 4), ('Cleanup', 1, 6)):
            actor = entity(WINDOW, details=dict(window=name, introFarewell=False, halfWidth=34, halfHeight=26))
            self.assertEqual(0x2A, dispatch('effect', actor))
            self.assertIsNone(dispatch('enemy', actor))
            slot = record(0x2A, phase=phase, parameter=128, size=32)
            slot[2], slot[6], slot[26], slot[27] = step, 1, 34, 26
            fields = observe(0x1928, slot, actor)['pools']['effect']['metrics']
            self.assertNotIn('position', fields)
            self.assertNotIn('lifecycle', fields)
            self.assertEqual(1, fields['windowPhase']['equal'])
            self.assertEqual(1, fields['introFarewell']['equal'])
            self.assertEqual(bool(phase), 'windowExtent' in fields)
            if phase:
                self.assertEqual(1, fields['windowExtent']['equal'])
                slot[27] += 1
                slot[2] ^= 2
                fields = observe(0x1928, slot, actor)['pools']['effect']['metrics']
                self.assertEqual(1, fields['windowExtent']['different'])
                self.assertEqual(1, fields['windowPhase']['different'])
