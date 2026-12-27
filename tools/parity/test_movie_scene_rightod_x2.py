"""The stage's two logical controllers are distinct from a live Rightod."""
import unittest

from movie_scene_actors import ActorComparison
from movie_scene_actors_x2 import dispatch
from test_movie_scene_actors import managed


class RightodControllerComparisonTests(unittest.TestCase):
    def setUp(self):
        self.memory = bytearray(8192)
        self.observer = memoryview(self.memory)[0x18F8:0x1918]
        self.bolt = memoryview(self.memory)[0x0E58:0x0E98]
        self.observer[0] = self.observer[1] = 1
        self.observer[10] = 0x21
        self.bolt[:4] = bytes((1, 2, 0, 2))
        self.bolt[10] = 0x2B
        self.bolt[0x33] = 63
        self.bolt[0x37] = 1
        self.gravity = managed('XSharp.Enemies.X2.X2RightodObserver', 0x18F8, visible=None)
        self.lightning = managed('XSharp.Enemies.X2.X2RightodLightning', visible=None,
                                 nativeActor=dict(ownedSlots=[0x0E58], controller=dict(
                                     step=2, remaining=63, skipped=True)))
        self.audit = ActorComparison('x2')

    def step(self, frame):
        self.audit.observe(frame, {'observer': self.gravity, 'bolt': self.lightning}, self.memory)
        return self.audit.report()['pools']

    def test_waiting_records_are_logical_and_never_match_a_hatchling(self):
        self.bolt[5] = self.bolt[8] = self.bolt[14] = 128
        pools = self.step(0)
        for name in ('enemy', 'effect'):
            self.assertEqual(pools[name]['matchedLogical'], 1)
            self.assertTrue(all(m['equal'] == 1 for m in pools[name]['metrics'].values()))
        self.assertEqual(set(pools['effect']['metrics']), {'initialized'})
        self.assertEqual(set(pools['enemy']['metrics']), {'lightningStep', 'lightningWait', 'lightningSkip'})
        self.assertIsNone(dispatch('enemy', self.gravity))
        self.assertIsNone(dispatch('effect', self.lightning))
        self.bolt[10] = 0x27
        self.assertEqual(self.step(1)['enemy']['selectorMismatch'], 1)

    def test_skip_is_an_exact_byte_and_timer_error_is_independent(self):
        self.bolt[0x37] = 2
        self.bolt[0x33] = 62
        metrics = self.step(0)['enemy']['metrics']
        self.assertEqual(metrics['lightningSkip']['different'], 1)
        self.assertEqual(metrics['lightningWait']['different'], 1)
        self.assertEqual(metrics['lightningStep']['equal'], 1)

    def test_unknown_weather_and_attack_reuse_never_compare_wait_bytes(self):
        controller = self.lightning['nativeActor']['controller']
        controller['step'] = controller['remaining'] = None
        self.step(0)
        controller.update(step=2, remaining=63)
        self.bolt[2] = 4
        metrics = self.step(1)['enemy']['metrics']
        self.assertEqual(metrics['lightningStep']['unavailable'], 2)
        self.assertEqual(metrics['lightningWait']['unavailable'], 2)
        self.assertEqual(metrics['lightningSkip']['equal'], 2)

    def test_setup_step_does_not_compare_a_stale_countdown(self):
        self.bolt[3] = 0
        self.lightning['nativeActor']['controller']['step'] = 0
        metrics = self.step(0)['enemy']['metrics']
        self.assertEqual(metrics['lightningStep']['equal'], 1)
        self.assertEqual(metrics['lightningWait']['unavailable'], 1)

    def test_retiring_and_dormant_actors_are_not_active_slot_claims(self):
        self.gravity['state']['removing'] = True
        self.lightning['state']['alive'] = False
        pools = self.step(0)
        self.assertEqual(pools['enemy']['unlinked'], 1)
        self.assertEqual(pools['effect']['unlinked'], 1)
        self.assertFalse(self.audit.report()['wholeSceneParity'])


if __name__ == '__main__':
    unittest.main()
