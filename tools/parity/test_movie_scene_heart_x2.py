"""X2 heart slots may retain an earlier floor fraction and velocity."""
import struct
import unittest

from movie_scene_actors import ActorComparison


class HeartTankTraceTests(unittest.TestCase):
    def test_heart_uses_its_own_selector_and_signed_speed_in_the_stage_bank(self):
        data = bytearray(8192)
        start = 0x1518
        data[start] = 1
        data[start+1] = 2
        data[start+10] = 0x0B
        data[start+11] = 0x80
        data[start+14] = 0x80
        data[start+4:start+10] = bytes((0, 16, 0, 164, 55, 3))
        struct.pack_into('<hh', data, start+26, 0, -385)
        actor = dict(type='XSharp.Engine.Entities.Items.HeartTank', slot=start,
                     position=[16 << 16, (823 * 256 + 164) << 8], velocity=[0, 385 << 8],
                     visible=True, state=dict(alive=True, spawning=False, hiddenNext=False))

        def sample():
            audit = ActorComparison('x2')
            audit.observe(0, {'entity:7:1': actor}, data)
            return audit.report()['pools']['stage']

        matched = sample()
        self.assertEqual(1, matched['matched'])
        self.assertEqual({'position', 'velocity', 'drawRequested'}, set(matched['metrics']))
        for counts in matched['metrics'].values():
            self.assertEqual(1, counts['equal'])

        actor['position'][1] -= 1
        actor['velocity'][1] += 1
        actor['state']['hiddenNext'] = True
        for counts in sample()['metrics'].values():
            self.assertEqual(1, counts['different'])
        data[start+10] = 2
        self.assertEqual(1, sample()['selectorMismatch'])
        data[start+10] = 0x0B
        data[start+1] = 0
        self.assertNotIn('drawRequested', sample()['metrics'])


if __name__ == '__main__':
    unittest.main()
