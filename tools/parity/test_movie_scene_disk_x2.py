"""Disk Boy $20 reservation and controller projections. Synthetic slots only."""
import struct
import unittest

from movie_scene_actors import ActorComparison
from movie_scene_actors_x2 import DISK


class DiskProjectileTests(unittest.TestCase):
    def setUp(self):
        self.memory = bytearray(8192)
        self.slot = memoryview(self.memory)[0x1358:0x1398]
        self.slot[0], self.slot[10], self.slot[17] = 1, 0x20, 0x40
        self.slot[4:10] = bytes((64, 0xFD, 0xFF, 120, 37, 1))
        self.slot[22] = 0x7D
        struct.pack_into('<H', self.slot, 0x37, 0x0D98)
        self.control = dict(owner=0x0D98, animationTable=0x2FF2BC)
        self.actor = dict(type=DISK, position=[-3 * 65536 + (64 << 8), (293 << 16) + (120 << 8)],
                          slot=0, visible=False, state=dict(alive=False, spawning=True),
                          nativeActor=dict(ownedSlots=[0x1358], controller=self.control, facingRight=True))

    def compare(self):
        audit = ActorComparison('x2')
        audit.observe(0, {'disk': self.actor}, self.memory)
        self.assertFalse(audit.report()['wholeSceneParity'])
        return audit.report()['pools']['projectile']

    def active(self):
        self.slot[1], self.slot[2], self.slot[14] = 2, 2, 0x81
        self.slot[19:24] = bytes((2, 0x50, 0xF3, 0x7D, 0x96))
        struct.pack_into('<hhBBHhh', self.slot, 0x1A, 1000, 8, 8, 24, 0xD5EB, -7, 293)
        self.slot[38], self.slot[39], self.slot[58] = 2, 2, 52
        self.actor.update(visible=True, health=2 << 16, velocity=[1000 << 8, -8 << 8],
                          animation=dict(sequence='Original', frame=22))
        self.actor['state'].update(alive=True, spawning=False)
        self.control.update(state=2, lifetime=52, gravity=8, brake=24, reference=[-7, 293],
                            contactDamage=2 << 16, hitbox=[-8 << 16, -4 << 16, 16 << 16, 8 << 16],
                            animation=dict(scriptAddress=0xF350, frame=22, remaining=2, flags=0))

    def test_reservation_owns_a_raw_body_pointer_and_retained_xy_before_first_motion(self):
        self.slot[26:32] = bytes((1, 2, 3, 4, 5, 6))  # Previous actor's velocity and acceleration.
        result = self.compare()
        self.assertEqual(result['matchedPending'], 1)
        metrics = result['metrics']
        self.assertEqual(set(metrics), {'position', 'routine', 'owner', 'facingRight', 'drawRequested', 'assembly'})
        self.assertTrue(all(field['equal'] == 1 for field in metrics.values()), metrics)
        self.actor['position'][1] += 1
        self.slot[0x37], self.slot[17], self.slot[14] = 0x18, 0, 0x80
        metrics = self.compare()['metrics']
        for name in ('position', 'owner', 'facingRight', 'drawRequested'):
            self.assertEqual(metrics[name]['different'], 1, name)

    def test_inherited_assembly_requires_the_reviewed_animation_table(self):
        self.slot[22] = 0x7C
        self.assertEqual(self.compare()['metrics']['assembly']['different'], 1)
        self.control['animationTable'] += 2
        self.assertEqual(self.compare()['metrics']['assembly']['unavailable'], 1)

    def test_controller_compares_brake_gravity_prior_xy_damage_native_and_display_frames(self):
        self.active()
        metrics = self.compare()['metrics']
        self.assertTrue(all(field['equal'] == 1 for field in metrics.values()), metrics)
        self.assertNotIn('wait', metrics)
        self.slot[0x1E], self.slot[0x1F], self.slot[0x22], self.slot[0x26] = 0, 0, 4, 1
        self.slot[0x0E] = 1
        self.control['hitbox'][0] += 1
        self.actor['animation']['frame'] = 23
        metrics = self.compare()['metrics']
        for name in ('gravity', 'brake', 'reference', 'contactDamage', 'hitbox', 'drawRequested', 'displayedFrame'):
            self.assertEqual(metrics[name]['different'], 1, name)
        self.assertEqual(metrics['animationFrame']['equal'], 1)
        self.slot[0x20] = 0
        self.assertEqual(self.compare()['metrics']['hitbox']['unavailable'], 1)

    def test_pointer_survives_body_reuse_and_aimed_flight_retains_the_expired_wait(self):
        self.active()
        self.memory[0x0D98] = 1
        self.memory[0x0D98+10] = 0x11
        self.slot[2], self.slot[0x39] = 6, 0
        self.control.update(state=6, wait=0)
        metrics = self.compare()['metrics']
        self.assertEqual(metrics['owner']['equal'], 1)
        self.assertEqual(metrics['wait']['equal'], 1)
        self.slot[0x39] = 1
        del self.control['owner']
        metrics = self.compare()['metrics']
        self.assertEqual(metrics['wait']['different'], 1)
        self.assertEqual(metrics['owner']['unavailable'], 1)
