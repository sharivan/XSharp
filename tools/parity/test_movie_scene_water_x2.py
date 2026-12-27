"""X2 water controller and breath clocks in the shared small-effect bank."""
import struct
import unittest

from movie_scene_actors import ActorComparison
from test_movie_scene_actors import managed


class WaterEffectComparisonTests(unittest.TestCase):
    def setUp(self):
        self.ram = bytearray(8192)
        self.band = memoryview(self.ram)[0x1838:0x1858]
        self.band[:2] = bytes((1, 2))
        self.band[10] = 0x20
        struct.pack_into('<H', self.band, 20, 626)
        self.breath = memoryview(self.ram)[0x1878:0x1898]
        self.breath[:2] = bytes((1, 1))
        self.breath[10:12] = bytes((0x0C, 3))
        self.breath[7] = 64
        self.breath[19] = 5
        self.breath[22] = 0x1A
        struct.pack_into('<H', self.breath, 20, 0xC872)
        struct.pack_into('<H', self.breath, 28, 320)
        self.actors = {
            'marker': managed('XSharp.Engine.X2WaterBand', 0x1838, visible=None,
                              nativeActor=dict(dispatch=0x20, waterReference=626)),
            'breath': managed('XSharp.Engine.Entities.Effects.X3WaterSplash', 0x1878, visible=True,
                              nativeActor=dict(dispatch=12, selector=3, breathPhase=16), velocity=[0, -320 << 8])}
        self.actors['breath']['position'][1] = 64 << 8

    def compare(self):
        audit = ActorComparison('x2')
        audit.observe(0, self.actors, self.ram)
        return audit.report()['pools']['effect']

    def test_band_and_bubble_fields_come_from_distinct_records(self):
        report = self.compare()
        self.assertEqual(report['matched'], 2)
        self.assertEqual(report['matchedLogical'], 1)
        self.assertEqual(report['metrics']['position']['equal'], 2)
        for name in ('waterReference', 'subtype', 'velocity', 'breathPhase'):
            self.assertEqual(report['metrics'][name]['equal'], 1, name)
        self.band[20] += 1
        self.breath[19] = 4
        self.breath[7] -= 1
        self.breath[28] += 1
        fields = self.compare()['metrics']
        for name in ('waterReference', 'breathPhase', 'position', 'velocity'):
            self.assertEqual(fields[name]['different'], 1, name)

    def test_pending_invalid_and_unrelated_records_do_not_report_clock_matches(self):
        self.breath[1] = 0
        self.assertNotIn('breathPhase', self.compare()['metrics'])
        self.breath[1] = 1
        self.breath[20] += 1
        self.assertEqual(self.compare()['metrics']['breathPhase']['unavailable'], 1)
        self.breath[11] = 2
        self.assertNotIn('breathPhase', self.compare()['metrics'])
        self.assertEqual(self.compare()['metrics']['subtype']['different'], 1)
        del self.actors['breath']['nativeActor']
        self.assertEqual(self.compare()['unmappedSelector'], 1)
