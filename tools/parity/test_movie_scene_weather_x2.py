"""Separate native owners from X2's non-rendering weather helpers."""
import unittest

from movie_scene_actors import ActorComparison
from movie_scene_actors_x2 import dispatch
from test_movie_scene_actors import managed


class X2WeatherActorsTests(unittest.TestCase):
    def setUp(self):
        self.memory = bytearray(8192)
        self.owner = memoryview(self.memory)[0x18B8:0x18D8]
        self.owner[:4] = bytes((1, 2, 0, 4))
        self.owner[10] = 0x19
        self.owner[16] = 24
        self.owner[30] = 11
        self.owner[31] = 13
        self.helper = memoryview(self.memory)[0x1358:0x1398]
        self.helper[0] = 1
        self.helper[10] = 0x19
        self.helper[0x37:0x39] = bytes((0xB8, 0x18))
        self.events = []
        self.audit = ActorComparison('x2', self.events.append)
        self.controller = managed('XSharp.Gameplay.X2.WeatherSelectionController', 0x18B8,
                                  visible=None, nativeActor=dict(region=24, action=0, phase=4,
                                                                transition=11, hold=13))
        self.wind = managed('XSharp.Enemies.X2.X2WeatherHelper', visible=None, nativeActor=dict(
            ownedSlots=[0x1358], controller=dict(owner=0x18B8, response=0)))

    def observe(self, frame=0):
        self.audit.observe(frame, {'weather': self.controller, 'wind': self.wind}, self.memory)
        return self.audit.report()['pools']

    def test_logical_actors_do_not_compare_recycled_coordinates_or_draw_requests(self):
        # The projectile's +01 byte can stay zero for its entire lifetime.
        self.helper[5] = self.owner[8] = 64
        pools = self.observe()
        self.assertIsNone(dispatch('projectile', self.controller))
        self.assertIsNone(dispatch('effect', self.wind))
        for pool in (pools['effect'], pools['projectile']):
            self.assertEqual((pool['matched'], pool['matchedLogical'], pool['matchedPending']), (1, 1, 0))
            self.assertTrue(all(field['equal'] == 1 for field in pool['metrics'].values()))
        self.assertEqual(set(pools['effect']['metrics']), {
            'weatherAction', 'weatherPhase', 'weatherRegion', 'weatherTransition', 'weatherHold'})
        self.assertEqual(set(pools['projectile']['metrics']), {'owner', 'response'})
        self.assertFalse(self.audit.report()['wholeSceneParity'])

    def test_unavailable_queue_does_not_take_the_candidate_or_global_byte(self):
        self.controller['nativeActor'] = dict(candidate=0, appliedWeather=1, region=3)
        self.helper[0x38] = 0x1C
        self.helper[0x28] = 0xA5
        pools = self.observe()
        effect = pools['effect']['metrics']
        self.assertEqual(effect['weatherRegion']['different'], 1)
        for field in ('weatherAction', 'weatherPhase', 'weatherTransition', 'weatherHold'):
            self.assertEqual(effect[field]['unavailable'], 1)
        self.assertEqual(pools['projectile']['metrics']['owner']['firstDifference']['native'], 0x1CB8)
        self.assertEqual(pools['projectile']['metrics']['response']['different'], 1)

    def test_pending_or_inactive_owners_never_fabricate_queue_matches(self):
        self.owner[1] = 0
        effect = self.observe()['effect']
        self.assertTrue(all(m['unavailable'] == 1 for m in effect['metrics'].values()))
        self.controller['state']['alive'] = False
        self.wind['state']['removing'] = True
        pools = self.observe(1)
        for name in ('effect', 'projectile'):
            self.assertEqual(pools[name]['unlinked'], 1)
            self.assertEqual(pools[name]['matchedLogical'], 1)

    def test_map_only_weather_cannot_satisfy_a_slot_by_selector(self):
        self.controller['slot'] = 0
        self.wind['nativeActor']['ownedSlots'] = []
        pools = self.observe()
        for name in ('effect', 'projectile'):
            self.assertEqual(pools[name]['matched'], 0)
            self.assertEqual(pools[name]['unlinked'], 1)


if __name__ == '__main__':
    unittest.main()
