"""Type-3 scenery requests have no enemy HP, attack, or draw state."""
import unittest

from movie_scene_actors import ActorComparison
from test_movie_scene_actors import managed


class VolcanoTransferComparisonTests(unittest.TestCase):
    def setUp(self):
        self.ram = bytearray(8192)
        self.slot = memoryview(self.ram)[0x0D18:0x0D58]
        self.slot[:2] = bytes((1, 2))
        self.slot[4:12] = bytes((24, 112, 5, 72, 128, 6, 2, 4))
        self.slot[19] = 7
        self.slot[23] = 2
        self.state = dict(phase='Cycling', page=2, remaining=7, pending=False)
        self.actor = managed('XSharp.Enemies.X2.X2VolcanoTransfer', visible=None,
                             nativeActor=dict(pool='enemy', dispatch=2, ownedSlots=[0x0D18],
                                              controller=self.state))
        self.actor['position'] = [(1392 * 256 + 24) * 256, (1664 * 256 + 72) * 256]

    def compare(self):
        audit = ActorComparison('x2')
        audit.observe(0, {'transfer': self.actor}, self.ram)
        return audit.report()['pools']['enemy']

    def test_clock_request_and_marker_are_independent(self):
        pool = self.compare()
        self.assertEqual(pool['matchedLogical'], 1)
        metrics = pool['metrics']
        self.assertEqual(set(metrics), {'position', 'transferPhase', 'transferPage',
                                        'transferRemaining', 'transferPending'})
        self.assertTrue(all(metric['equal'] == 1 for metric in metrics.values()))
        self.actor['position'][1] -= 1
        self.slot[23] = 0x82
        self.slot[19] = 6
        changed = self.compare()['metrics']
        self.assertEqual(changed['transferPage']['equal'], 1)
        for key in ('position', 'transferPending', 'transferRemaining'):
            self.assertEqual(changed[key]['different'], 1)

    def test_duplicate_admission_ignores_stale_timer_and_requires_same_slot(self):
        self.slot[1] = 0
        self.actor['state'].update(alive=False, spawning=True)
        self.state.update(phase='Pending')
        metrics = self.compare()['metrics']
        self.assertEqual(set(metrics), {'position', 'transferPhase'})
        self.assertEqual(metrics['transferPhase']['equal'], 1)
        self.slot[10] = 0x22
        self.assertEqual(self.compare()['selectorMismatch'], 1)

    def test_delayed_release_keeps_last_countdown(self):
        self.slot[1] = 4
        self.state.update(phase='Releasing')
        self.assertEqual(self.compare()['metrics']['transferRemaining']['equal'], 1)
