"""Actor comparisons use synthetic, consecutive movie states only."""
import struct
import unittest

import movie_scene_actors as actors
from movie_scene_actor_fields import position


def managed(name, address=0, *, visible=False, alive=True, spawning=False, **extra):
    return dict(type=name, slot=address, position=[0, 0], visible=visible,
                state=dict(alive=alive, spawning=spawning), **extra)


LOGIC = 'XSharp.Engine.Entities.Logical.'
ENEMY = 'XSharp.Engine.Entities.Enemies.'
GAMEPLAY = 'XSharp.Gameplay.X2.'


class ActorComparisonTests(unittest.TestCase):
    def setUp(self):
        self.memory = bytearray(8192)
        self.records = []
        self.audit = actors.ActorComparison('x2', self.records.append)
        self.target = managed(LOGIC + 'ItemTracerTarget', 0x1818, visible=None)

    def native(self, address, selector, routine=2):
        slot = memoryview(self.memory)[address:address+64]
        slot[0] = 1
        slot[1] = routine
        slot[10] = selector
        return slot

    def run_frame(self, frame, *entities):
        self.audit.observe(frame, {f'entity:{i}:1': a for i, a in enumerate(entities)}, self.memory)

    def pool(self, name):
        return self.audit.report()['pools'][name]

    def test_rear_objects_use_the_plane_below_lower_map_tiles(self):
        slot = self.native(0xD18, 9)
        slot[14] = 0x80
        slot[17] = 0x1D
        actor = managed(ENEMY + 'Scriver', 0xD18, visible=True, draw=dict(group='actors', layer=-1, order=2))
        from movie_scene_actor_fields import validate_draw
        validate_draw(actor)
        self.run_frame(0, actor)
        self.assertEqual(self.pool('enemy')['metrics']['objPriority']['equal'], 1)

    def test_lowest_object_is_distinct_from_priority_one_even_without_bg3(self):
        slot = self.native(0xD18, 9)
        slot[14] = 0x80
        slot[17] = 0x09
        actor = managed(ENEMY + 'Scriver', 0xD18, visible=True, draw=dict(group='actors', layer=-2, order=3))
        from movie_scene_actor_fields import validate_draw
        validate_draw(actor)
        self.run_frame(0, actor)
        slot[17] = 0x19
        self.run_frame(1, actor)
        self.assertEqual(self.pool('enemy')['metrics']['objPriority']['equal'], 1)

    def test_obj_priority_follows_only_a_visible_initialized_unique_owner(self):
        slot = self.native(0xD18, 9)
        sprite = managed(ENEMY + 'Scriver', 0xD18, visible=True, draw=dict(group='actors', layer=0, order=2))
        slot[14] = 0x80
        slot[0x11] = 0xE6
        self.run_frame(0, sprite)
        slot[0x11] = 0x36
        self.run_frame(1, sprite)
        self.run_frame(2, dict(sprite, visible=False))
        self.run_frame(3, dict(sprite, draw=None))
        self.run_frame(4, sprite, sprite)
        self.run_frame(5, dict(sprite, state=dict(spawning=True, alive=False)))
        slot[1] = 0
        self.run_frame(6, sprite)
        slot[1] = 2
        slot[10] = 10
        self.run_frame(7, sprite)
        slot[10] = 9
        slot[14] = 0
        self.run_frame(8, sprite)
        slot[14] = 0x80
        slot[1] = 4
        self.run_frame(9, sprite)
        metric = self.pool('enemy')['metrics']['objPriority']
        self.assertEqual([metric[k] for k in ('equal', 'different', 'unavailable')], [1, 2, 5])
        first = metric['firstDifference']
        self.assertEqual((first['frame'], first['address'], first['native'], first['managed']), (1, 0xD18, 3, 2))
        self.assertEqual(self.records[1]['fields']['objPriority']['status'], 'different')
        self.assertEqual(self.records[4]['fields'], {})
        self.assertEqual(self.records[7]['fields'], {})
        self.assertEqual(self.records[8]['fields']['objPriority']['status'], 'unavailable')
        self.assertEqual(self.records[9]['fields']['objPriority']['status'], 'different')

    def test_unknown_mismatched_and_reused_slots_never_count_as_position_matches(self):
        slot = self.native(0x1818, 0x33)
        self.run_frame(0, self.target)
        self.run_frame(1, managed('Other.ItemTracerTarget', 0x1818))
        self.run_frame(2)
        self.run_frame(3, self.target, self.target.copy())
        slot[10] = 0x3B
        self.run_frame(4, self.target)
        slot[0] = 0
        self.run_frame(5, self.target)
        effect = self.pool('effect')
        self.assertEqual(effect['occupied'], 5)
        for key in ('selectorMismatch', 'unmappedSelector', 'unlinked', 'ambiguous', 'matched', 'emptyLinked'):
            self.assertEqual(effect[key], 1, key)
        self.assertEqual(effect['metrics']['position']['equal'], 1)
        self.assertEqual(effect['first']['selectorMismatch']['frame'], 0)
        self.assertEqual([r['frame'] for r in self.records], list(range(6)))
        self.assertEqual(self.audit.report()['states'], 6)
        self.assertFalse(self.audit.report()['wholeSceneParity'])

    def test_logical_target_and_palette_both_use_fractional_coordinates(self):
        slot = self.native(0x1818, 0x3B)
        slot[4:10] = bytes((255, 8, 1, 128, 4, 0))
        self.target['position'] = [0x108FF00, 0x48000]
        p = managed(LOGIC + 'PaletteAnimation', 0x1838, visible=None,
                    nativeActor=dict(program=3, instruction=0x8005, remaining=6))
        pal = self.native(0x1838, 0x33, 4)
        pal[11] = 3
        pal[19] = 6
        struct.pack_into('<H', pal, 20, 0x8005)
        self.run_frame(0, self.target, p)
        self.target['position'][0] -= 1
        pal[19] = 5
        self.run_frame(1, self.target, p)
        del p['nativeActor']
        self.run_frame(2, p)
        effect = self.pool('effect')
        self.assertEqual(effect['matchedLogical'], 5)
        m = effect['metrics']
        self.assertEqual(m['position']['equal'], 4)
        self.assertEqual(m['position']['firstDifference']['managed'][0], 0x108FEFF)
        self.assertEqual(m['paletteRemaining']['different'], 1)
        self.assertEqual(m['paletteInstruction']['unavailable'], 1)
        self.assertEqual(m['paletteProgram']['equal'], 2)

    def test_no_nearest_position_fallback_no_duplicate_claims_and_no_dormant_evidence(self):
        self.native(0x1818, 0x3B)
        self.native(0x1838, 0x3B)
        self.run_frame(0, managed(self.target['type']), managed(self.target['type'], 0x1818, alive=False))
        self.run_frame(1, dict(self.target, ownedSlots=[0x1838]))
        self.run_frame(2, dict(self.target, ownedSlots=[0x1818]))
        self.run_frame(3, dict(self.target, slot=0, nativeActor=dict(ownedSlots=[0x1818])))
        effect = self.pool('effect')
        self.assertEqual(effect['matched'], 2)
        self.assertEqual(effect['ambiguous'], 2)
        self.assertEqual(effect['unlinked'], 4)
        self.assertEqual(self.audit.report()['managed']['conflictingSlots'], 1)

    def test_nonplayer_pool_boundaries_and_invisible_pending_or_removed_owners(self):
        for name, start, end, size in actors.profile('x2').POOLS:
            self.native(start, 0)
            self.native(end - size, 0)
        self.native(0x9D8, 0)
        self.run_frame(0)
        for name, start, end, size in actors.profile('x2').POOLS:
            self.assertEqual(self.pool(name)['occupied'], min(2, (end - start)//size), name)
        self.assertEqual(len(self.audit.report()['pools']), 9)
        self.assertNotIn(0x9D8, [record['address'] for record in self.records])
        self.native(0xD18, 9, 0)
        owner = managed(ENEMY + 'Scriver', alive=False, spawning=True, nativeActor=dict(ownedSlots=[0xD18]))
        self.run_frame(1, owner)
        self.run_frame(2, dict(owner, state=dict(alive=True, spawning=False, removing=True)))
        enemy = self.pool('enemy')
        self.assertEqual(enemy['matchedHidden'], 1)
        self.assertEqual(enemy['matchedPending'], 1)
        self.assertEqual(enemy['metrics']['initialized']['equal'], 1)
        self.assertNotIn('velocity', enemy['metrics'])

    def test_cancelled_pending_owners_cannot_claim_or_obscure_a_reused_slot(self):
        self.native(0x1818, 0x3B)
        cancelled = dict(self.target, state=dict(alive=False, spawning=True, removing=True))
        self.run_frame(0, cancelled)
        self.run_frame(1, cancelled, self.target)
        effect = self.pool('effect')
        self.assertEqual(effect['unlinked'], 1)
        self.assertEqual(effect['ambiguous'], 0)
        self.assertEqual(effect['matchedLogical'], 1)
        self.assertEqual(effect['matchedPending'], 0)
        self.assertEqual(self.audit.report()['managed']['inactiveWithSlot'], 2)

    def test_optional_removal_flag_must_be_boolean_when_present(self):
        self.native(0x1818, 0x3B)
        for value in (None, 0, 1, 'false'):
            with self.subTest(value=value), self.assertRaises(ValueError):
                state = dict(self.target['state'], removing=value)
                actor = dict(self.target, state=state)
                actors.ActorComparison('x2').observe(0, {'entity:1:1': actor}, self.memory)

    def test_bad_managed_metadata_never_becomes_equality(self):
        self.native(0x1818, 0x3B)
        for key, value in (('ownedSlots', [True]), ('ownedSlots', [0x2000]),
                           ('ownedSlots', '1818'), ('nativeActor', [])):
            with self.subTest(key=key, value=value), self.assertRaises(ValueError):
                self.run_frame(0, dict(self.target, **{key: value}))
        self.assertEqual(position(self.target, bytes(32)), ([0, 0], [0, 0]))

    def test_signed_subpixels_including_negative_positions_use_full_managed_precision(self):
        slot = self.native(0xD18, 9)
        slot[4:7] = b'\xff\xff\xff'
        owner = managed(ENEMY+'Scriver', 0xD18)
        owner['position'][0] = -256
        self.assertEqual(position(owner, slot), ([-256, 0], [-256, 0]))


if __name__ == '__main__':
    unittest.main()
