"""Independent X2 camera-event ownership and placement checks."""
import struct
import unittest

from movie_scene_actors import ActorComparison
from movie_scene_actors_x2 import LOCK, CROSSING
from test_movie_scene_actors_x2 import entity


class X2EventTests(unittest.TestCase):
    def compare(self, actor, record, stage=1):
        address = 0x1D28
        ram = bytearray(8192)
        ram[0x1FAD] = stage
        ram[address:address + 16] = record
        actor['ownedSlots'] = [address]
        audit = ActorComparison('x2')
        audit.observe(0, {'entity:7:1': actor}, ram)
        return audit.report()['pools']['event']

    def test_active_lock_recovers_marker_from_native_row_not_cached_bounds(self):
        # $02:EB51 caches the rectangle at +4. These placements share one
        # rectangle and parameter. Only the link to the source row differs.
        actor = entity(LOCK)
        actor['position'] = [1232 << 16, 640 << 16]
        slot = bytearray.fromhex('0102000098F0C003400200013EFA0000')
        self.assertEqual(self.compare(actor, slot, 2)['metrics']['marker']['equal'], 1)
        slot[12] += 5
        marker = self.compare(actor, slot, 2)['metrics']['marker']
        self.assertEqual(marker['different'], 1)
        self.assertEqual(marker['firstDifference']['native'], [1232 << 16, 896 << 16])
        slot[12] += 1
        self.assertEqual(self.compare(actor, slot, 2)['metrics']['marker']['unavailable'], 1)
        slot[12] -= 1
        self.assertEqual(self.compare(actor, slot, 1)['metrics']['marker']['unavailable'], 1)
        slot[11] += 1
        self.assertEqual(self.compare(actor, slot, 2)['metrics']['marker']['unavailable'], 1)

    def test_native_marker_and_active_lock_phase_are_independent(self):
        slot = bytearray.fromhex('010200007BEF3804B8020006F2FA0000')
        actor = entity(LOCK)
        actor['position'] = [1952 << 16, 800 << 16]
        actor['state'] = dict(alive=False, spawning=True)
        fields = self.compare(actor, slot)['metrics']
        self.assertEqual(fields['marker']['equal'], 1)
        self.assertEqual(fields['phase']['different'], 1)
        slot[1] = 0
        struct.pack_into('<H', slot, 5, 1953)
        struct.pack_into('<H', slot, 8, 800)
        fields = self.compare(actor, slot)['metrics']
        self.assertEqual(fields['phase']['equal'], 1)
        self.assertEqual(fields['marker']['different'], 1)

    def test_pending_line_has_no_observed_side_yet(self):
        slot = bytearray.fromhex('010000007B000903800117011FFB0000')
        actor = entity(CROSSING, dispatch=0x17, forward=1, backward=0, side=None)
        actor.update(position=[2304 << 16, 384 << 16], state=dict(alive=False, spawning=True))
        fields = self.compare(actor, slot)['metrics']
        self.assertTrue(all(field['equal'] == 1 for field in fields.values()))
        actor['nativeActor']['side'] = 0
        self.assertEqual(self.compare(actor, slot)['metrics']['side']['different'], 1)
        del actor['nativeActor']['side']
        self.assertEqual(self.compare(actor, slot)['metrics']['side']['unavailable'], 1)
        slot[1] = 2
        actor.update(state=dict(alive=True, spawning=False))
        actor['nativeActor']['side'] = None
        self.assertEqual(self.compare(actor, slot)['metrics']['side']['unavailable'], 1)
        actor['nativeActor']['side'] = 0
        self.assertEqual(self.compare(actor, slot)['metrics']['side']['equal'], 1)

    def test_checkpoint_still_requires_owned_slot_and_matching_dispatch(self):
        actor = entity('XSharp.Engine.Entities.Triggers.CheckpointTriggerOnce', activation='PastX', target=1)
        actor['position'] = [2688 << 16, 384 << 16]
        slot = bytearray.fromhex('010100007B800A0380010B012EFB0000')
        fields = self.compare(actor, slot)['metrics']
        for field in ('marker', 'phase', 'activation', 'target'):
            self.assertEqual(fields[field]['equal'], 1, field)
        slot[11] = 0xC2
        fields = self.compare(actor, slot)['metrics']
        self.assertEqual(fields['activation']['firstDifference']['native'], 'AtOrBeforeY')
        self.assertEqual(fields['target']['different'], 1)
        slot[10] = 0
        self.assertEqual(self.compare(actor, slot)['selectorMismatch'], 1)
        actor['slot'] = 0x1D18
        self.assertEqual(self.compare(actor, slot)['ambiguous'], 1)


if __name__ == '__main__':
    unittest.main()
