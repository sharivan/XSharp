"""A held, hidden or uninitialized X3 follower retains its own component."""
import unittest

from movie_scene_actors import ActorComparison
from movie_scene_armor_x3 import FOLLOWER, include_followers


class X3ArmorMovieTests(unittest.TestCase):
    def setUp(self):
        self.ram = bytearray(8192)
        self.address = 0xB28
        self.slot = memoryview(self.ram)[self.address:self.address + 32]
        self.slot[0], self.slot[1] = 0x80, 1
        self.slot[4:10] = bytes((3, 0xFF, 0xFF, 17, 0x91, 3))
        self.slot[11], self.slot[14] = 2, 1
        self.slot[16], self.slot[17], self.slot[22], self.slot[23] = 0x35, 0x62, 0x37, 0x99
        self.details = dict(dispatch=0, ordinal=2, part='Legs', activation=0x80, initialization=1, drawGate=1,
                            baseSheet=0x35, attributes=0x62, sheet=0x37, image=25, pending=True, scratch18=0,
                            field19=0, submitted=True)
        self.follower = dict(type=FOLLOWER, slot=self.address, visible=None, nativeActor=self.details,
                             state=dict(alive=True, spawning=False, parent=7),
                             position=[-253 << 8, (0x391 << 16) | 17 << 8])
        self.key = 'entity:7:1/armor/2'
        self.slots = {self.key: self.follower}
        self.player = dict(index=7, state=dict(player=dict(x3ArmorFollowers=self.slots)))

    def report(self, player=None, actors=None):
        audit = ActorComparison('x3')
        audit.observe(0, include_followers(actors or {}, player or self.player), self.ram)
        return audit.report()['pools']['pool0AE8']

    def test_alternate_assembly_and_full_byte_flags_are_measured_for_the_actual_owner(self):
        row = self.report()
        self.assertEqual((row['matched'], row['matchedLogical']), (1, 1))
        self.assertEqual(set(row['metrics']),
                         {'position', 'activation', 'initialization', 'ordinal', 'drawGate', 'baseSheet', 'attributes',
                          'sheet', 'image', 'pending', 'scratch18', 'field19', 'submitted'})
        self.assertTrue(all(field['equal'] == 1 for field in row['metrics'].values()))
        self.slot[14], self.slot[16], self.slot[22], self.slot[23] = 0, 0x5D, 0x5F, 25
        self.follower['position'][1] -= 1
        self.assertEqual({k for k, v in self.report()['metrics'].items() if v['different']},
                         {'drawGate', 'submitted', 'baseSheet', 'sheet', 'position', 'pending'})

    def test_suppressed_and_initializing_records_do_not_lose_their_old_coordinates(self):
        for control in (0, 0xFF):
            self.slot[1], self.slot[14] = control, 0
            self.details.update(initialization=control, drawGate=0, submitted=False, image=None, pending=None)
            fields = self.report()['metrics']
            for name in ('position', 'activation', 'initialization', 'drawGate', 'submitted'):
                self.assertEqual(1, fields[name]['equal'])
            self.assertEqual(1, fields['image']['unavailable'])
            self.assertEqual(1, fields['pending']['unavailable'])

    def test_no_cross_game_or_inventory_binding_and_no_backfill_from_the_native_selector(self):
        old = {'state': {'player': {'x2ArmorFollowers': self.slots, 'armorMask': 15}}}
        self.assertEqual(1, self.report(old)['unlinked'])
        self.slot[10] = 3
        self.assertEqual(1, self.report()['selectorMismatch'])
        self.details['dispatch'] = 3
        self.assertEqual(1, self.report()['unmappedSelector'])
        self.details['dispatch'] = False
        self.assertEqual(1, self.report()['unmappedSelector'])
        self.slot[0] = 0
        self.assertEqual(1, self.report()['emptyLinked'])

    def test_component_identity_includes_the_game_slot_ordinal_and_parent(self):
        for key, value in [('slot', 0xAE8), ('type', 'XSharp.Engine.Players.X2ArmorFollower')]:
            self.slots[self.key] = dict(self.follower, **{key: value})
            with self.assertRaisesRegex(ValueError, 'X3 armor'):
                self.report()
        self.slots[self.key] = self.follower
        self.assertEqual(1, self.report(actors={'other': self.follower})['ambiguous'])
        self.player['index'] = 8
        with self.assertRaisesRegex(ValueError, 'X3 armor'):
            self.report()


if __name__ == '__main__':
    unittest.main()
