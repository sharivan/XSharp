"""Owned encounter shots retain speed even during hidden and non-moving states."""
import unittest

from test_movie_scene_actors_x1 import entity, observe, record


class EncounterShotMovieTests(unittest.TestCase):
    def test_stun_aim_retains_velocity_while_attached_and_checks_both_timers(self):
        actor = entity('XSharp.Enemies.X1.IntroStunShot', pending=True)
        actor.update(velocity=[4 << 16, 5 << 16], health=3 << 16)
        slot = record(0x16, phase=0)
        slot[27], slot[29], slot[39] = 4, 251, 3
        metrics = observe(0x1428, slot, actor)['pools']['child']['metrics']
        for name in ('velocity', 'visible', 'health'):
            self.assertEqual(1, metrics[name]['equal'])
        self.assertNotIn('imageTimer', metrics)
        actor.update(velocity=[-501 << 8, 99 << 8], health=1 << 16, nativeActor=dict(remaining=2))
        actor['state'].update(spawning=False, alive=True)
        slot[1], slot[19], slot[39] = 1, 2, 1
        slot[26:30] = bytes.fromhex('0b fe 9d ff')
        for step, sequence, image in ((0, 'Stun', 53), (2, 'Shock', 55)):
            slot[2], slot[23] = step, 128 | image
            actor['animation'] = dict(sequence=sequence, frame=0)
            metrics = observe(0x1428, slot, actor)['pools']['child']['metrics']
            for name in ('step', 'image', 'imageTimer', 'velocity', 'visible', 'health'):
                self.assertEqual(1, metrics[name]['equal'])
            slot[27] ^= 1
            slot[19] ^= 1
            metrics = observe(0x1428, slot, actor)['pools']['child']['metrics']
            for name in ('velocity', 'imageTimer'):
                self.assertEqual(1, metrics[name]['different'])
            slot[27] ^= 1
            slot[19] ^= 1

    def test_rescue_shot_resolves_its_shooter_and_checks_hidden_retirement(self):
        actor = entity('XSharp.Enemies.X1.IntroRescueShot', pending=True, details=dict(source=0xEE8, phase=0, step=0))
        slot = record(0x1C, phase=0)
        slot[12:14] = bytes.fromhex('e8 0e')
        slot[27] = 6
        actor['velocity'] = [6 << 16, 0]
        fields = observe(0x1228, slot, actor)['pools']['shot']['metrics']
        for name in ('phase', 'step', 'velocity', 'source', 'visible'):
            self.assertEqual(1, fields[name]['equal'])
        self.assertNotIn('imageTimer', fields)
        actor.update(animation=dict(frame=6), velocity=[5 << 16, 0])
        actor['state'].update(spawning=False, alive=True)
        actor['nativeActor'].update(phase=8, step=6, remaining=1)
        slot[1], slot[2], slot[19], slot[23], slot[27] = 8, 6, 1, 6, 5
        fields = observe(0x1228, slot, actor)['pools']['shot']['metrics']
        for name in ('phase', 'step', 'image', 'imageTimer', 'velocity', 'source', 'visible'):
            self.assertEqual(1, fields[name]['equal'])
        actor['nativeActor'].update(source=None, step=4)
        fields = observe(0x1228, slot, actor)['pools']['shot']['metrics']
        self.assertEqual(1, fields['source']['unavailable'])
        self.assertEqual(1, fields['step']['different'])
