"""X2 armor components belong to X. They never borrow player or enemy slots."""
import unittest

from movie_scene_actors import ActorComparison
from movie_scene_armor_x2 import FOLLOWER, include_followers


class X2ArmorMovieTests(unittest.TestCase):
    def setUp(self):
        self.ram = bytearray(8192)
        self.slot = memoryview(self.ram)[0xB08:0xB28]
        self.slot[0:2] = bytes((2, 1))
        self.slot[4:10] = bytes((3, 0xFF, 0xFF, 17, 0x91, 3))
        self.slot[11], self.slot[14] = 1, 1
        self.slot[16], self.slot[17], self.slot[22], self.slot[23] = 0x5D, 0x62, 0x5E, 0x99
        details = dict(dispatch=0, ordinal=1, part='Body', activation=2, initialization=1, drawGate=1, baseSheet=0x5D,
                       attributes=0x62, sheet=0x5E, image=25, pending=True, scratch18=0, field19=0,
                       submitted=True)
        self.follower = dict(type=FOLLOWER, slot=0xB08, visible=None, state=dict(alive=True, spawning=False, parent=7),
                             position=[-253 << 8, (0x391 << 16) | 17 << 8], nativeActor=details)
        self.key = 'entity:7:1/armor/1'
        self.player = dict(index=7, state=dict(player=dict(x2ArmorFollowers={self.key: self.follower})))

    def pool(self, actors=None, player=None):
        audit = ActorComparison('x2')
        audit.observe(0, include_followers(actors or {}, player or self.player), self.ram)
        return audit.report()['pools']['pool0AE8']

    def test_active_body_keeps_its_second_activation_and_both_fraction_bytes(self):
        result = self.pool()
        self.assertEqual((result['matched'], result['matchedLogical']), (1, 1))
        self.assertEqual(set(result['metrics']),
                         {'position', 'activation', 'initialization', 'ordinal', 'drawGate', 'baseSheet', 'attributes',
                          'sheet', 'image', 'pending', 'scratch18', 'field19', 'submitted'})
        self.assertTrue(all(m['equal'] == 1 for m in result['metrics'].values()))
        self.slot[0] = 1
        self.slot[14] = 0
        self.slot[23] &= 127
        self.follower['position'][0] += 1
        fields = self.pool()['metrics']
        self.assertEqual({k for k, v in fields.items() if v['different']},
                         {'activation', 'drawGate', 'submitted', 'pending', 'position'})
        self.assertEqual(fields['image']['equal'], 1)

    def test_unknown_pose_bits_are_unavailable_even_when_the_native_pose_is_clear(self):
        self.follower['nativeActor'].update(image=None, pending=None)
        self.slot[23] = 0
        metrics = self.pool()['metrics']
        for name in ('image', 'pending'):
            self.assertEqual(metrics[name]['unavailable'], 1)

    def test_no_slot_inference_from_inventory_selector_or_pose(self):
        self.assertEqual(self.pool(player={'state': {'player': {'armorMask': 15}}})['unlinked'], 1)
        self.slot[10] = 6
        self.assertEqual(self.pool()['selectorMismatch'], 1)
        self.slot[10] = 0
        self.slot[0] = 0
        self.assertEqual(self.pool()['emptyLinked'], 1)
        self.slot[0] = 2
        self.assertEqual(self.pool({'entity:10:1': self.follower})['ambiguous'], 1)

    def test_invalid_component_identity_does_not_hide_an_owner_conflict(self):
        for key, value in [('slot', 0xAE8), ('type', 'XSharp.Engine.Entities.Player')]:
            changed = dict(self.follower, **{key: value})
            self.player['state']['player']['x2ArmorFollowers'][self.key] = changed
            with self.assertRaisesRegex(ValueError, 'X2 armor'):
                self.pool()
        self.player['state']['player']['x2ArmorFollowers'][self.key] = self.follower
        with self.assertRaisesRegex(ValueError, 'X2 armor'):
            self.pool({self.key: self.follower})
        self.player['index'] = 8
        with self.assertRaisesRegex(ValueError, 'X2 armor'):
            self.pool()


if __name__ == '__main__':
    unittest.main()
