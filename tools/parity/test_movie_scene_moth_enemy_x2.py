"""X2 linked enemy routines stay observable in setup and camera retirement."""
import unittest

from movie_scene_actors import ActorComparison


class MothEnemyRoutineTests(unittest.TestCase):
    def test_retirement_is_a_separate_routine_with_no_live_action(self):
        for name, selector in [('HangedReploid', 0x11), ('GarakutaRobot', 0x16)]:
            for native, observed in [(0, 0), (4, 4), (4, 2)]:
                with self.subTest(name=name, native=native, observed=observed):
                    ram = bytearray(8192)
                    ram[0xD18:0xD1C] = bytes((1, native, 4, 4))
                    ram[0xD22] = selector
                    actor = dict(type='XSharp.Enemies.X2.' + name, visible=False,
                                 position=[0, 0], velocity=[0, 0], health=0, slot=0,
                                 ownedSlots=[0xD18], nativeActor=dict(controller=dict(mode=observed)),
                                 state=dict(alive=bool(observed), spawning=not observed))
                    audit = ActorComparison('x2')
                    audit.observe(0, {'entity:8:1': actor}, ram)
                    metrics = audit.report()['pools']['enemy']['metrics']
                    self.assertEqual(set(metrics), {'position', 'routine'})
                    self.assertEqual(metrics['routine']['different'], int(native != observed))
                    self.assertEqual(metrics['routine']['equal'], int(native == observed))
