"""Magnetic scrap: two vertical limits, one signed speed and no X speed."""
import unittest

from movie_scene_actors import ActorComparison
from test_movie_scene_actors import managed


class MagneticScrapTests(unittest.TestCase):
    def setUp(self):
        self.ram = bytearray(8192)
        self.slot = memoryview(self.ram)[0x1858:0x1878]
        self.slot[:2] = bytes((1, 2))
        self.slot[10:15] = bytes((0x1A, 1, 0x78, 0, 0x80))
        self.slot[26:32] = bytes((0x4A, 1, 8, 0xFC, 0, 0xFC))
        self.control = dict(kind='Large', upward=False, initialized=True, speed=-1016,
                            target=-1024, upperY=120, lowerY=330)
        self.scrap = managed('XSharp.Engine.Entities.Effects.MagneticScrap', 0x1858, visible=True,
                             nativeActor=dict(pool='effect', dispatch=0x1A, controller=self.control))

    def observe(self):
        audit = ActorComparison('x2')
        audit.observe(0, {'scrap': self.scrap}, self.ram)
        return audit.report()['pools']['effect']

    def test_speed_target_and_bounds_are_independent_signed_and_unsigned_fields(self):
        pool = self.observe()
        self.assertEqual(pool['matched'], 1)
        metrics = pool['metrics']
        self.assertEqual(set(metrics), {'routine', 'position', 'scrapSubtype', 'drawRequested',
                                        'upperY', 'lowerY', 'upwardSpeed', 'targetSpeed'})
        self.assertTrue(all(m['equal'] == 1 for m in metrics.values()))
        self.slot[11] = 0x81
        self.slot[12] += 1
        self.slot[26] += 1
        self.slot[28] += 1
        self.slot[30] += 1
        changed = self.observe()['metrics']
        for key in ('scrapSubtype', 'upperY', 'lowerY', 'upwardSpeed', 'targetSpeed'):
            self.assertEqual(changed[key]['different'], 1)

    def test_earlier_slot_has_not_sampled_its_speed_and_must_not_draw(self):
        self.control['initialized'] = False
        self.slot[1] = 0
        self.slot[14] = 0
        metrics = self.observe()['metrics']
        self.assertEqual(metrics['drawRequested']['different'], 1)
        self.assertEqual(metrics['routine']['equal'], 1)
        self.assertNotIn('upwardSpeed', metrics)
        self.assertNotIn('targetSpeed', metrics)

    def test_heavy_projectile_does_not_acquire_a_small_slot_selector(self):
        self.scrap['nativeActor']['pool'] = 'projectile'
        self.assertEqual(self.observe()['unmappedSelector'], 1)
