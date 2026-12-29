"""Compare the retained deck light even outside the camera."""
import unittest

from movie_scene_actors_x3 import GRAVITY_PLATFORM, measurements


class GravityLightComparisonTests(unittest.TestCase):
    def test_the_live_cursor_and_ticks_are_independent_of_position_and_submission(self):
        slot = bytearray(64)
        slot[0:3] = bytes((1, 2, 0))
        slot[10], slot[14] = 0x37, 0
        slot[19:24] = bytes((2, 0x63, 0xA0, 0x73, 0x82))
        actor = dict(type=GRAVITY_PLATFORM, state=dict(spawning=False), position=[0, 0], velocity=[0, 0],
                     visible=False, nativeActor=dict(animationCursor=0xA063, animationFrame=2, animationRemaining=2))
        fields = measurements('enemy', actor, slot)
        self.assertEqual((0xA063, 0xA063), fields['animationCursor'])
        self.assertEqual((2, 2), fields['animationRemaining'])
        self.assertEqual((2, 2), fields['animationFrame'])
        self.assertEqual((False, False), fields['drawRequested'])
        slot[14] = 0x81
        slot[19:24] = bytes((3, 0x84, 0xA0, 0x73, 3))
        fields = measurements('enemy', actor, slot)
        self.assertEqual((0xA084, 0xA063), fields['animationCursor'])
        self.assertEqual((3, 2), fields['animationRemaining'])
        self.assertEqual((3, 2), fields['animationFrame'])
        self.assertEqual((True, False), fields['drawRequested'])
        actor['state']['spawning'] = True
        self.assertEqual({'position'}, set(measurements('enemy', actor, slot)))
        actor['state']['spawning'] = False
        slot[1] = 0
        self.assertEqual({'position'}, set(measurements('enemy', actor, slot)))


if __name__ == '__main__':
    unittest.main()
