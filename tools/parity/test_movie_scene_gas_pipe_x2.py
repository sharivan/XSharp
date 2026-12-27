"""X2 $30 owns a native enemy slot even while the gas is not drawn."""
import unittest

from movie_scene_actors import ActorComparison
from test_movie_scene_actors import managed


class GasPipeComparisonTests(unittest.TestCase):
    def setUp(self):
        self.ram = bytearray(8192)
        self.slot = memoryview(self.ram)[0x0D18:0x0D58]
        self.slot[:3] = bytes((1, 2, 2))
        self.slot[4:12] = bytes((0, 100, 0, 192, 100, 0, 0x30, 0x40))
        self.slot[14] = 1
        self.slot[17] = 0x40
        self.slot[19:24] = bytes((1, 0x47, 0xE4, 0x39, 0x80))
        self.slot[39] = 1
        self.slot[52] = 235
        self.control = dict(action='Emitting', remaining=235, releasing=False, presented=True,
                            animationFrame=0, animationRemaining=1, animationScript=0xE447, animationFlags=0)
        self.actor = managed('XSharp.Enemies.X2.GasPipe', visible=False, health=1 << 16,
                             nativeActor=dict(pool='enemy', dispatch=0x30, ownedSlots=[0x0D18],
                                              facingRight=True, controller=self.control))
        self.actor['position'] = [100 << 16, (100 * 256 + 192) << 8]

    def compare(self):
        audit = ActorComparison('x2')
        audit.observe(0, {'pipe': self.actor}, self.ram)
        return audit.report()['pools']['enemy']

    def test_prior_presentation_is_independent_of_this_request_and_script_progress(self):
        metrics = self.compare()['metrics']
        self.assertTrue(all(m['equal'] == 1 for m in metrics.values()))
        self.assertTrue({'gasAction', 'gasTimer', 'presented', 'drawRequested', 'animationScript',
                         'animationRemaining', 'animationFrame', 'animationFlags', 'phase'} <= set(metrics))
        self.slot[14] = 0x81
        self.slot[19] = 2
        self.slot[52] = 234
        self.actor['position'][1] += 1
        metrics = self.compare()['metrics']
        for field in ('drawRequested', 'animationRemaining', 'gasTimer', 'position'):
            self.assertEqual(metrics[field]['different'], 1)
        self.assertEqual(metrics['presented']['equal'], 1)

    def test_initialization_and_wait_do_not_relabel_stale_script_data(self):
        self.slot[1] = 0
        self.actor['state'].update(alive=False, spawning=True)
        self.assertEqual(set(self.compare()['metrics']), {'phase', 'position'})
        self.slot[1] = 2
        self.slot[2] = 0
        self.actor['state'].update(alive=True, spawning=False)
        self.control.update(action='Waiting')
        metrics = self.compare()['metrics']
        self.assertEqual(metrics['gasAction']['equal'], 1)
        self.assertNotIn('animationScript', metrics)
        self.slot[10] = 0x6A
        self.assertEqual(self.compare()['selectorMismatch'], 1)

    def test_queued_ignition_and_retirement_keep_the_gas_script(self):
        self.slot[1:3] = bytes((4, 0))
        self.slot[51] = 2
        self.control.update(action='Igniting', releasing=True)
        metrics = self.compare()['metrics']
        for field in ('phase', 'gasAction', 'gasTimer', 'animationScript'):
            self.assertEqual(metrics[field]['equal'], 1)
        self.control.update(releasing=False)
        self.assertEqual(self.compare()['metrics']['phase']['different'], 1)
