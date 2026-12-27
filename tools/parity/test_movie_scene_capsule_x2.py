"""Ownership, typed controller state, and retained fractions for X2 $4D/$4E."""
import unittest

from movie_scene_actors import ActorComparison
from test_movie_scene_actors import managed


class CapsuleComparisonTests(unittest.TestCase):
    def setUp(self):
        self.ram = bytearray(8192)
        self.slot = memoryview(self.ram)[0x0D18:0x0D58]
        self.slot[:4] = bytes((1, 2, 6, 1))
        self.slot[4:12] = bytes((0, 64, 6, 192, 130, 4, 0x4D, 0))
        self.slot[14] = 0x81
        self.slot[19:24] = bytes((6, 0x8A, 0xD7, 0x88, 10))
        self.control = dict(phase='Open', animation=2, entry=0, animationRemaining=6)
        self.actor = managed('XSharp.Engine.Entities.Objects.ArmorCapsule', 0x0D18, visible=True,
                             nativeActor=dict(pool='enemy', dispatch=0x4D, ownedSlots=[0x0D18],
                                              controller=self.control))
        self.actor.update(position=[1600 << 16, (1154 * 256 + 192) << 8], animation=dict(frame=10))

    def compare(self):
        audit = ActorComparison('x2')
        audit.observe(0, {'capsule': self.actor}, self.ram)
        return audit.report()['pools']['enemy']

    def test_open_script_disambiguates_same_image_and_requires_real_ownership(self):
        pool = self.compare()
        metrics = pool['metrics']
        self.assertTrue({'position', 'phase', 'capsulePhase', 'animationScript', 'animationRemaining',
                         'animationFrame', 'drawRequested'} <= set(metrics))
        self.assertTrue(all(m['equal'] == 1 for m in metrics.values()))
        self.slot[20], self.slot[23] = 0x93, 9
        self.control.update(entry=1)
        self.actor['animation']['frame'] = 9
        self.actor['position'][1] += 1
        metrics = self.compare()['metrics']
        self.assertEqual(metrics['animationScript']['different'], 1)
        self.assertEqual(metrics['animationFrame']['equal'], 1)
        self.assertEqual(metrics['position']['different'], 1)
        self.actor.update(nativeActor=None)
        self.assertEqual(self.compare()['unmappedSelector'], 1)

    def test_walkout_cursor_and_countdown_survive_dispatch_holds(self):
        self.slot[2:4] = bytes((8, 14))
        self.slot[59:61] = bytes((21, 1))
        self.control.update(phase='Acquiring', acquisition='Walkout', remaining=0,
                            walkoutEntry=7, walkoutRemaining=1)
        metrics = self.compare()['metrics']
        for field in ('capsulePhase', 'acquisition', 'acquisitionTimer', 'walkoutCursor', 'walkoutRemaining'):
            self.assertEqual(metrics[field]['equal'], 1)
        self.control.update(walkoutEntry=6, walkoutRemaining=0)
        metrics = self.compare()['metrics']
        for field in ('walkoutCursor', 'walkoutRemaining'):
            self.assertEqual(metrics[field]['different'], 1)

    def test_pending_and_idle_setup_do_not_compare_stale_script_data(self):
        self.slot[1:4] = bytes((0, 0, 0))
        self.actor['state'].update(alive=False, spawning=True)
        self.assertEqual(set(self.compare()['metrics']), {'position', 'phase'})
        self.slot[1:4] = bytes((2, 2, 0))
        self.slot[14] = 0
        self.actor.update(visible=False)
        self.actor['state'].update(alive=True, spawning=False)
        self.control.update(phase='Idle', animation=-1)
        metrics = self.compare()['metrics']
        self.assertEqual(metrics['capsulePhase']['equal'], 1)
        self.assertNotIn('animationScript', metrics)

    def test_overlay_has_separate_startup_and_direction_specific_cells(self):
        self.actor.update(type='XSharp.Engine.Entities.Effects.X2ArmorCapsuleOverlayEffect', visible=False)
        self.actor['nativeActor'].update(dispatch=0x4E)
        self.slot[10:12] = bytes((0x4E, 2))
        self.slot[2:4] = bytes((0, 1))
        self.slot[14] = 0
        self.control.update(part='Body', outbound=True, phase='StartAnimation')
        metrics = self.compare()['metrics']
        self.assertEqual(metrics['overlayPhase']['equal'], 1)
        self.assertNotIn('animationScript', metrics)
        self.slot[2], self.slot[14] = 1, 0x81
        self.slot[19:24] = bytes((4, 0x91, 0xD8, 0x8F, 9))
        self.actor.update(visible=True, animation=dict(frame=29))
        self.control.update(phase='Animate', entry=0, remaining=4)
        metrics = self.compare()['metrics']
        for field in ('part', 'outbound', 'overlayPhase', 'animationScript', 'animationRemaining', 'animationFrame'):
            self.assertEqual(metrics[field]['equal'], 1)
        self.control.update(outbound=False)
        self.assertEqual(self.compare()['metrics']['outbound']['different'], 1)
