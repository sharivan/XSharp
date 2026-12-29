"""X3 small effects are independent of armor and later player corrections."""
import unittest

from movie_scene_actors_x3 import dispatch, measurements

KIND = 'XSharp.Engine.Entities.Effects.ChargingEffect'


class ChargeParticleComparisonTests(unittest.TestCase):
    def test_only_an_owned_type_one_effect_selects_the_reader(self):
        actor = dict(type=KIND, nativeActor=dict(dispatch=1))
        self.assertEqual(1, dispatch('pool0B48', actor))
        for pool in ('effect', 'pool0AE8', 'weapon', 'stage'):
            self.assertIsNone(dispatch(pool, actor))
        for selector in (None, True, 0, '1', 2):
            actor['nativeActor']['dispatch'] = selector
            self.assertIsNone(dispatch('pool0B48', actor))

    def test_integrated_pixels_and_pending_cells_are_compared_before_pushout(self):
        slot = bytearray(32)
        slot[0:2] = bytes((255, 1))
        slot[4:10] = bytes((17, 124, 5, 11, 81, 7))
        slot[10] = 1
        slot[14:20] = bytes((129, 0, 4, 100, 2, 1))
        slot[20:24] = bytes((0xA4, 0xDA, 0x70, 0x89))
        slot[30:32] = bytes((80, 14))
        origin = [1404 << 16 | 17 << 8, 1873 << 16 | 11 << 8]
        actor = dict(type=KIND, state=dict(spawning=False), position=origin, visible=True, nativeActor=dict(
            dispatch=1, particleStage=2, particleImage=9, animationScript=0xDAA4, animationRemaining=1,
            drawFlags=4, facingRight=True, queue=2, chargeSample=80, weapon=14))
        fields = measurements('pool0B48', actor, slot)
        self.assertEqual((origin, origin), fields['position'])
        self.assertEqual((2, 2), fields['particleStage'])
        self.assertEqual((9, 9), fields['particleImage'])
        self.assertEqual((0xDAA4, 0xDAA4), fields['animationScript'])
        self.assertEqual((True, True), fields['drawRequested'])
        self.assertEqual((80, 80), fields['chargeSample'])
        self.assertEqual((14, 14), fields['weapon'])
        self.assertTrue(all(a == b for a, b in fields.values()))
        actor['position'] = [origin[0] + 4 * 65536, origin[1]]
        slot[14] = 1
        slot[23] = 8
        slot[31] = 0
        fields = measurements('pool0B48', actor, slot)
        self.assertNotEqual(*fields['position'])
        self.assertEqual((False, True), fields['drawRequested'])
        self.assertEqual((8, 9), fields['particleImage'])
        self.assertEqual((0, 14), fields['weapon'])
        actor['state']['spawning'] = True
        self.assertEqual({'position'}, set(measurements('pool0B48', actor, slot)))
        actor['state']['spawning'] = False
        slot[1] = 0
        self.assertEqual({'position'}, set(measurements('pool0B48', actor, slot)))


if __name__ == '__main__':
    unittest.main()
