"""Weapon $07 and its independent receiver in the X2 enemy pool."""
import unittest

from movie_scene_actors import ActorComparison
from test_movie_scene_actors import managed


class CrystalHunterTests(unittest.TestCase):
    def setUp(self):
        self.ram = bytearray(8192)
        self.slot = memoryview(self.ram)[0x10D8:0x1118]
        self.slot[:2] = bytes((1, 8))
        self.slot[10] = 7
        self.slot[14] = 0x80
        self.slot[17] = 64
        self.slot[19:24] = bytes((16, 0x6C, 0xBA, 0x10, 3))
        self.slot[26:30] = bytes((0x40, 3, 0, 0))
        self.slot[48] = 1
        self.slot[56:58] = bytes((0x18, 0x0D))
        self.ram[0xD18:0xD1A] = bytes((1, 2))
        self.ram[0xD22] = 0x49
        self.body = managed('XSharp.Enemies.X2.DiskBoy08', 0xD18, index=37)
        self.control = dict(phase='Capture', captureStarted=False, impactPending=False, receiverExcluded=True,
                            receiverIndex=37, receiverType=self.body['type'], reflectionCooldown=0,
                            contact=0, expiry=0, animationRemaining=16, animationFlags=0,
                            animationScript=0xBA6C, animationFrame=3)
        self.shot = managed('XSharp.Engine.Entities.Weapons.X2CrystalHunterWeapon', visible=True,
                            ownedSlots=[0x10D8], velocity=[0x340 * 256, 0],
                            nativeActor=dict(pool='weapon', dispatch=7, facingRight=True, controller=self.control))

    def observe(self):
        audit = ActorComparison('x2')
        audit.observe(0, {'body': self.body, 'shot': self.shot}, self.ram)
        return audit.report()['pools']['weapon']

    def test_capture_request_precedes_formation_and_uses_the_bound_receiver(self):
        pool = self.observe()
        self.assertEqual(pool['matched'], 1)
        metrics = pool['metrics']
        for key in ('position', 'velocity', 'facingRight', 'routine', 'action', 'receiver',
                    'animationFrame', 'animationScript', 'animationFlags', 'animationRemaining',
                    'drawRequested', 'receiverExcluded'):
            self.assertEqual(metrics[key]['equal'], 1, key)
        self.slot[2] = 2
        self.assertEqual(self.observe()['metrics']['action']['different'], 1)
        self.control['captureStarted'] = True
        self.slot[56] = 0x58
        changed = self.observe()['metrics']
        self.assertEqual(changed['action']['equal'], 1)
        self.assertEqual(changed['receiver']['different'], 1)
        self.body['index'] = 99
        self.assertEqual(self.observe()['metrics']['receiver']['unavailable'], 1)

    def test_settled_contact_and_expiry_have_independent_sources(self):
        self.slot[2] = 8
        self.slot[43] = 0x44
        self.slot[58] = 90
        self.control.update(phase='Settled', contact=4, expiry=90)
        metrics = self.observe()['metrics']
        self.assertEqual(metrics['floorContact']['equal'], 1)
        self.assertEqual(metrics['expiry']['equal'], 1)
        self.slot[43] = 0x40
        self.slot[58] = 89
        changed = self.observe()['metrics']
        self.assertEqual(changed['floorContact']['different'], 1)
        self.assertEqual(changed['expiry']['different'], 1)

    def test_lethal_impact_and_simple_retirement_differ_before_release(self):
        self.slot[1] = 6
        self.control.update(phase='Retired', impactPending=True)
        fields = self.observe()['metrics']
        self.assertEqual(fields['routine']['equal'], 1)
        self.assertNotIn('receiver', fields)
        self.control['impactPending'] = False
        self.assertEqual(self.observe()['metrics']['routine']['different'], 1)
