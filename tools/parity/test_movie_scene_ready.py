"""Partial READY ownership for all three stage tasks, without a movie."""
import unittest

from movie_scene_actors import ActorComparison
from movie_scene_actors_x1 import dispatch, measurements
from movie_scene_ready import include_ready


def record(selector, phase, size):
    data = bytearray(size)
    data[0], data[1], data[10] = 1, phase, selector
    return data


class ReadyLinkTests(unittest.TestCase):
    def test_ready_uses_the_stage_clock_without_claiming_a_sprite_entity(self):
        actors = {}
        active = dict(slot=0x1CE8, initialized=True, enabled=True, position=[128 << 16, 112 << 16],
                      delay=0, image=12, remaining=8, cursor=0xAFC1, flags=128)
        self.assertIs(actors, include_ready('x1', actors, {'ready': 1}))
        self.assertIs(actors, include_ready('x1', actors, {'ready': 0, 'readyTask': None}))
        merged = include_ready('x1', actors, dict(ready=1, readyTask=active))
        self.assertFalse(actors)
        owner, = merged.values()
        self.assertEqual(0x0A, dispatch('effect', owner))
        slot = record(0x0A, phase=1, size=32)
        slot[5], slot[8], slot[14], slot[15] = 128, 112, 0x81, 0x80
        slot[19:24] = bytes.fromhex('08 c1 af 19 8c')
        fields = measurements('effect', owner, slot)
        for key in ('position', 'lifecycle', 'enabled', 'delay', 'image', 'imageTimer',
                    'animationCursor', 'animationFlags'):
            self.assertEqual(*fields[key], key)
        slot[19] = 7
        self.assertEqual((7, 8), measurements('effect', owner, slot)['imageTimer'])
        slot[1] = 0
        waiting = dict(active, initialized=False, enabled=False)
        pending, = include_ready('x1', actors, dict(ready=164, readyTask=waiting)).values()
        self.assertEqual({'lifecycle': ([False, True], [False, True])}, measurements('effect', pending, slot))
        slot[1] = 1
        self.assertNotIn('image', measurements('effect', pending, slot))
        for bad in (dict(active, enabled=1), dict(active, slot=0x1CC8), dict(active, image=True),
                    dict(active, position=[0, None])):
            with self.assertRaises(ValueError):
                include_ready('x1', actors, dict(ready=1, readyTask=bad))
        with self.assertRaises(ValueError):
            include_ready('x1', merged, dict(ready=1, readyTask=active))
        with self.assertRaises(ValueError):
            include_ready('x1', actors, dict(ready=0, readyTask=active))

    def test_competing_claims_and_wrong_selector_cannot_fill_a_gap(self):
        for game, slot in (('x1', 0x1CE8), ('x2', 0x1CF8), ('x3', 0x1CF8)):
            with self.subTest(game=game):
                memory = bytearray(8192)
                active = dict(slot=slot, initialized=False, enabled=False, position=[0, 0],
                              delay=0, image=0, remaining=0, cursor=0, flags=0)
                timing = dict(ready=164, readyTask=active)
                owners = include_ready(game, {}, timing)
                comparison = ActorComparison(game)
                comparison.observe(0, owners, memory)
                memory[slot:slot+32] = record(0x19, 0, 32)
                comparison.observe(1, owners, memory)
                memory[slot+10] = 0x0A
                comparison.observe(2, {}, memory)
                comparison.observe(3, owners, memory)
                collision = include_ready(game, {'entity:1:1': next(iter(owners.values()))}, timing)
                comparison.observe(4, collision, memory)
                pool = comparison.report()['pools']['effect']
                for outcome in ('emptyLinked', 'selectorMismatch', 'unlinked', 'matched', 'ambiguous',
                                'matchedLogical', 'matchedPending'):
                    self.assertEqual(1, pool[outcome], outcome)
                self.assertEqual(['lifecycle'], list(pool['metrics']))

    def test_blank_cell_can_be_enabled_without_proving_a_draw(self):
        for game, pointer in (('x2', 0xC7F8), ('x3', 0xAAEB)):
            with self.subTest(game=game):
                memory = bytearray(8192)
                slot = record(10, 1, 32)
                slot[14], slot[19], slot[23] = 0x81, 8, 0x8D
                slot[20:22] = pointer.to_bytes(2, 'little')
                memory[0x1CF8:0x1D18] = slot
                active = dict(slot=0x1CF8, initialized=True, enabled=True, position=[0, 0],
                              delay=0, image=13, remaining=8, cursor=pointer, flags=0)
                timing = dict(ready=97, readyTask=active)
                comparison = ActorComparison(game)
                comparison.observe(0, include_ready(game, {}, timing), memory)
                memory[0x1CF8+20] ^= 4
                comparison.observe(1, include_ready(game, {}, timing), memory)
                fields = comparison.report()['pools']['effect']['metrics']
                self.assertEqual(2, fields['enabled']['equal'])
                self.assertEqual(2, fields['image']['equal'])
                self.assertEqual(1, fields['animationCursor']['different'])
                self.assertNotIn('objPriority', fields)
