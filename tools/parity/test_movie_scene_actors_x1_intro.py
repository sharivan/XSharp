"""Intro observations use unique ownership and the content's own dispatcher fields."""

import unittest

from movie_scene_actors_x1 import dispatch
from test_movie_scene_actors_x1 import entity, observe, record


BOSS = 'XSharp.Bosses.X1.'
ROAD = 'XSharp.Enemies.X1.HighwayCollapseEffect'
PIECE = BOSS + 'HighwayImpactDebris'


class IntroMovieSceneTests(unittest.TestCase):
    def test_selectors_are_pool_and_class_specific(self):
        for pool, name, identity, code in (
                ('child', BOSS + 'BeeBladerShot', {}, 0x0D),
                ('item', BOSS + 'BeeBladerDeck', {}, 8),
                ('effect', ROAD, {'debris': False}, 0x22),
                ('effect', ROAD, {'debris': True}, 0x23),
                ('effect', PIECE, {'kind': 0x24}, 0x24),
                ('effect', PIECE, {'kind': 0x25}, 0x25)):
            actor = entity(name, details=identity)
            self.assertEqual(code, dispatch(pool, actor))
            self.assertIsNone(dispatch('enemy', actor))
            self.assertIsNone(dispatch(pool, entity('XSharp.Other.' + name.split('.')[-1], details=identity)))
        for identity in ({}, {'debris': 0}, {'kind': 0x25}, {'debris': 'true'}):
            self.assertIsNone(dispatch('effect', entity(ROAD, details=identity)))
        for kind in (None, True, 0x23, 0x26, 36.0, '37'):
            self.assertIsNone(dispatch('effect', entity(PIECE, details=dict(kind=kind))))

    def test_reserved_deck_checks_signed_stale_words_and_does_not_submit(self):
        deck = entity(BOSS + 'BeeBladerDeck', pending=True, details=dict(phase=0, parameter=2))
        data = record(8, phase=0, parameter=2, size=48)
        data[4:10] = bytes.fromhex('00 70 0a d4 68 02')
        data[28:30] = bytes.fromhex('00 fb')
        data[39] = 1
        deck.update(position=[2672 << 16, (616 << 16) + (212 << 8)], velocity=[0, 1280 << 8], health=1 << 16)
        pool = observe(0x1628, data, deck)['pools']['item']
        self.assertEqual(1, pool['matchedPending'])
        fields = pool['metrics']
        self.assertEqual({'phase', 'position', 'velocity', 'health', 'lifecycle', 'visible', 'parameter'}, set(fields))
        self.assertTrue(all(m['equal'] == 1 for m in fields.values()))
        deck['nativeActor']['parameter'] = 0
        self.assertEqual(1, observe(0x1628, data, deck)['pools']['item']['metrics']['parameter']['different'])
        deck['nativeActor']['parameter'] = None
        self.assertEqual(1, observe(0x1628, data, deck)['pools']['item']['metrics']['parameter']['unavailable'])
        deck['nativeActor']['parameter'] = 2
        deck.update(position=[3312 << 16, 424 << 16], velocity=[0, 0], health=0, visible=True)
        fields = observe(0x1628, data, deck)['pools']['item']['metrics']
        for field in ('position', 'velocity', 'health', 'visible'):
            self.assertEqual(1, fields[field]['different'])

    def test_deck_initialization_and_hidden_fall_still_check_gravity(self):
        for phase, gravity in ((2, 56), (4, 0)):
            deck = entity(BOSS + 'BeeBladerDeck', details=dict(phase=phase, gravity=gravity, parameter=0))
            deck.update(health=1 << 16, animation=dict(frame=0))
            data = record(8, phase=phase, size=48)
            data[30], data[39] = gravity, 1
            fields = observe(0x1628, data, deck)['pools']['item']['metrics']
            for field in ('phase', 'gravity', 'image', 'health', 'visible'):
                self.assertEqual(1, fields[field]['equal'])
            data[30] ^= 1
            fields = observe(0x1628, data, deck)['pools']['item']['metrics']
            self.assertEqual(1, fields['gravity']['different'])

    def test_round_reservation_flight_impact_and_missile_have_distinct_contracts(self):
        for phase, frame in ((0, None), (2, 13), (4, 5)):
            actor = entity(BOSS + 'BeeBladerShot', details=dict(missile=False, phase=phase),
                           pending=not phase, visible=bool(phase))
            data = record(0x0D, phase=phase)
            data[14], data[23], data[39] = 0x81 if phase else 0, frame or 77, 1 if phase else 4
            actor.update(health=data[39] << 16, animation=dict(frame=frame))
            fields = observe(0x1428, data, actor)['pools']['child']['metrics']
            for field in ('phase', 'velocity', 'visible', 'parameter', 'health'):
                self.assertEqual(1, fields[field]['equal'])
            self.assertEqual(bool(phase), 'image' in fields)
            if phase:
                self.assertEqual(1, fields['image']['equal'])
            actor['visible'] = not actor['visible']
            fields = observe(0x1428, data, actor)['pools']['child']['metrics']
            self.assertEqual(1, fields['visible']['different'])
        missile = entity(BOSS + 'BeeBladerShot', details=dict(missile=True))
        data = record(0x0D, phase=6, parameter=0x0D)
        fields = observe(0x1428, data, missile)['pools']['child']['metrics']
        self.assertEqual(1, fields['parameter']['equal'])
        self.assertNotIn('phase', fields)
        data[11] = 0
        fields = observe(0x1428, data, missile)['pools']['child']['metrics']
        self.assertEqual(1, fields['parameter']['different'])

    def test_road_and_its_moving_chip_keep_the_same_presentation_bytes(self):
        road = entity('XSharp.Enemies.X1.HighwayCollapse',
                      details=dict(mode=4, delay=0, attributes=0x2E, palette=0x40))
        chip = entity(ROAD, details=dict(debris=True, phase=1, variant=4, attributes=0x2E, palette=0x40,
                                         sheet=0x37, image=2, remaining=7, cursor=0xBEAA, flags=128, gravity=72))
        for name, actor, address, data in (
                ('item', road, 0x1658, record(9, phase=4, size=48)),
                ('effect', chip, 0x1948, record(0x23, phase=1, parameter=4, size=32))):
            data[17], data[24] = 0x2E, 0x40
            data[15], data[19], data[22], data[23], data[30] = 128, 7, 0x37, 0x82, 72
            data[20:22] = bytes.fromhex('aa be')
            fields = observe(address, data, actor)['pools'][name]['metrics']
            for field, offset in (('attributes', 17), ('palette', 24), ('visible', 14)):
                self.assertEqual(1, fields[field]['equal'])
                data[offset] ^= 0x80
                wrong = observe(address, data, actor)['pools'][name]['metrics']
                self.assertEqual(1, wrong[field]['different'])
                data[offset] ^= 0x80

    def test_hidden_effects_still_check_script_and_slot_data(self):
        for code, name, identity in ((0x22, ROAD, dict(debris=False)), (0x23, ROAD, dict(debris=True)),
                                     (0x24, PIECE, dict(kind=0x24)), (0x25, PIECE, dict(kind=0x25))):
            details = dict(identity, phase=1, variant=1, attributes=40, sheet=54, image=5,
                           remaining=1, cursor=0xBE89, flags=128, gravity=64, palette=0)
            actor = entity(name, details=details)
            actor['animation'] = dict(frame=5)
            data = record(code, phase=1, parameter=1, size=32)
            data[14], data[15], data[17] = 1, 128, 40
            data[19:24] = bytes.fromhex('01 89 be 36 85')
            data[30] = 64
            pool = observe(0x1928, data, actor)['pools']['effect']
            self.assertEqual(1, pool['matchedHidden'])
            for field in ('phase', 'parameter', 'velocity', 'gravity', 'sheet', 'image', 'imageTimer',
                          'animationCursor', 'animationFlags', 'attributes', 'visible'):
                self.assertEqual(1, pool['metrics'][field]['equal'])
            data[20] ^= 1
            fields = observe(0x1928, data, actor)['pools']['effect']['metrics']
            self.assertEqual(1, fields['animationCursor']['different'])
            data[10] ^= 1
            self.assertEqual(1, observe(0x1928, data, actor)['pools']['effect']['selectorMismatch'])
