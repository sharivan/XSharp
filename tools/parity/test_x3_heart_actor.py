"""The placed Heart Tank has its own selector and a four-image loop."""
import unittest

import movie_scene_actors_x3 as actors


HEART = actors.ENTITIES + 'Items.HeartTank'


def pickup():
    slot = bytearray(48)
    slot[0:2] = bytes([1, 2])
    slot[10:12] = bytes([11, 16])
    slot[14], slot[18], slot[19], slot[23] = 129, 0, 6, 130
    slot[28:30] = bytes([36, 255])
    actor = dict(type=HEART, visible=True, position=[0, 0], velocity=[0, 220 << 8],
                 animation=dict(sequence='HeartTank', frame=27, timer=6),
                 state=dict(spawning=False), nativeActor=dict(queue=0, collected=False))
    return slot, actor


class X3HeartActor(unittest.TestCase):
    def test_heart_uses_its_own_selector_and_initial_coordinates(self):
        slot, actor = pickup()
        self.assertEqual(11, actors.dispatch('stage', actor))
        self.assertIsNone(actors.dispatch('weapon', actor))
        self.assertIsNone(actors.dispatch('effect', actor))
        slot[1] = 0
        self.assertEqual({'position': ([0, 0], [0, 0])}, actors.measurements('stage', actor, slot))

    def test_a_heart_has_no_recovery_size_and_can_retain_speed_before_motion(self):
        slot, actor = pickup()
        fields = actors.measurements('stage', actor, slot)
        self.assertNotIn('large', fields)
        for key, expected in dict(queue=0, animationFrame=2, animationRemaining=6, drawRequested=True,
                                  collected=False, velocity=[0, 220 << 8]).items():
            self.assertEqual((expected, expected), fields[key], key)

    def test_an_unrelated_animation_and_missing_queue_remain_unavailable(self):
        slot, actor = pickup()
        actor.update(animation=dict(sequence='LifeUp', frame=27, timer=6), nativeActor=None)
        fields = actors.measurements('stage', actor, slot)
        for key in ('queue', 'animationFrame', 'animationRemaining', 'collected'):
            self.assertIsNone(fields[key][1], key)

    def test_each_disagreement_survives_the_projection(self):
        slot, actor = pickup()
        slot[2], slot[14], slot[18], slot[19], slot[23] = 6, 1, 2, 5, 131
        fields = actors.measurements('stage', actor, slot)
        for key in ('queue', 'animationFrame', 'animationRemaining', 'drawRequested', 'collected'):
            self.assertNotEqual(*fields[key], key)
