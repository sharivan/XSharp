"""X1 $1B owns a type-2 record after the actor requesting the edit retires."""
import unittest

from movie_scene_actors_x1 import dispatch
from test_movie_scene_actors_x1 import entity, observe, record


EDIT = 'Logical.X1ForegroundEdit'


class X1ForegroundEditTests(unittest.TestCase):
    def test_the_request_owns_the_record_independently_of_the_map_and_boss(self):
        actor = entity(EDIT, visible=None, details=dict(phase=1, mode=0, patch=1))
        self.assertEqual(0x1B, dispatch('event', actor))
        self.assertIsNone(dispatch('item', actor))
        for name in ('Logical.MapPatch', 'XSharp.Bosses.X1.BeeBlader',
                     'XSharp.Bosses.X1.BeeBladerDeck', 'XSharp.Other.X1ForegroundEdit'):
            self.assertIsNone(dispatch('event', entity(name, details=actor['nativeActor'])))

        data = record(0x1B, phase=1, size=16)
        data[4:10] = bytes([0x50, 0x80, 0x0C, 0x0B, 0x50, 2])
        data[12:14] = bytes([1, 0xFA])
        actor['position'] = [3200 << 16, 592 << 16]
        for address in (0x1D08, 0x1D38, 0x1DF8):
            pool = observe(address, data, actor)['pools']['event']
            self.assertEqual((1, 1), (pool['matched'], pool['matchedLogical']))
            self.assertEqual({'lifecycle', 'phase', 'position', 'mode', 'patch'}, set(pool['metrics']))
            self.assertTrue(all(item['equal'] == 1 for item in pool['metrics'].values()))
            # $83:FE75 writes only one byte at +$0C. These three
            # unrelated bytes can survive any number of allocations.
            data[4] ^= 0x4F
            data[7] ^= 0xF9
            data[13] ^= 0x28

    def test_bad_ownership_and_different_live_fields_stay_visible(self):
        actor = entity(EDIT, visible=None, details=dict(phase=0, mode=0, patch=1))
        data = record(0x1B, phase=1, parameter=0x80, size=16)
        data[12] = 2
        data[5] = 1
        pool = observe(0x1D28, data, actor)['pools']['event']
        self.assertEqual(1, pool['matched'])
        for field in ('phase', 'mode', 'patch', 'position'):
            self.assertEqual(1, pool['metrics'][field]['different'])
        data[10] = 0x1A
        self.assertEqual(1, observe(0x1D28, data, actor)['pools']['event']['selectorMismatch'])
        data[0:2] = bytes(2)
        self.assertEqual(1, observe(0x1D28, data, actor)['pools']['event']['emptyLinked'])
