"""X2 $11 owns the only link to the type 1 $0F slot."""
import struct
import unittest

from movie_scene_actors import ActorComparison


def actor(name, address, **details):
    return dict(type='XSharp.Enemies.X2.' + name, visible=False,
                position=[0, 0], velocity=[0, 0], health=0, slot=0,
                ownedSlots=[address], nativeActor=dict(facingRight=False, controller=details),
                state=dict(alive=True, spawning=False))


class ReploidSupportTests(unittest.TestCase):
    def setUp(self):
        self.memory = bytearray(8192)
        self.memory[0xD18:0xD1B] = bytes((1, 2, 2))
        self.memory[0xD22] = 0x11
        struct.pack_into('<H', self.memory, 0xD18 + 0x36, 0x1858)
        self.body = actor('HangedReploid', 0xD18, state=2, step=0, support=0x1858)
        slot = memoryview(self.memory)[0x1858:0x1878]
        slot[0], slot[1], slot[10] = 1, 2, 0x0F
        slot[4:10] = bytes((123, 210, 0, 65, 112, 0))
        slot[14], slot[19], slot[23] = 0x81, 2, 0x99
        struct.pack_into('<H', slot, 20, 0xAE4D)
        struct.pack_into('<HHBB', slot, 26, 120, 1024, 0, 6)
        self.support = actor('HangedReploidSupport', 0x1858, anchorY=120, remaining=6,
                             verticalStep=1024, animationFlags=0, animationRemaining=2,
                             animationFrame=25, animationScript=0xAE4D)
        self.support.update(visible=True, position=[(210 * 256 + 123) << 8, (112 * 256 + 65) << 8])

    def pools(self):
        audit = ActorComparison('x2')
        audit.observe(0, {'entity:8:1': self.body, 'entity:9:1': self.support}, self.memory)
        return audit.report()['pools']

    def test_link_sway_clock_and_vertical_anchor_are_independent(self):
        pools = self.pools()
        self.assertEqual(pools['enemy']['metrics']['support']['equal'], 1)
        self.assertEqual(pools['effect']['matched'], 1)
        fields = pools['effect']['metrics']
        self.assertEqual(set(fields), {'position', 'drawRequested', 'facingRight', 'anchorY',
                                       'verticalStep', 'supportRemaining', 'animationRemaining',
                                       'animationFrame', 'animationFlags', 'animationScript'})
        self.assertTrue(all(metric['equal'] == 1 for metric in fields.values()))
        self.body['nativeActor']['controller']['support'] = 0x1838
        self.support['position'][0] += 1
        self.support['nativeActor']['controller'].update(remaining=5, verticalStep=1025, anchorY=119)
        pools = self.pools()
        self.assertEqual(pools['enemy']['metrics']['support']['different'], 1)
        for key in ('position', 'anchorY', 'verticalStep', 'supportRemaining'):
            self.assertEqual(pools['effect']['metrics'][key]['different'], 1, key)

    def test_pending_owner_does_not_read_stale_link_or_manufacture_child_ownership(self):
        self.memory[0xD18 + 2] = 0
        self.support['ownedSlots'] = []
        pools = self.pools()
        self.assertNotIn('support', pools['enemy']['metrics'])
        self.assertEqual(pools['effect']['unlinked'], 1)
        self.support['ownedSlots'] = [0x1858]
        self.memory[0x1858 + 10] = 0x31
        self.assertEqual(self.pools()['effect']['selectorMismatch'], 1)
