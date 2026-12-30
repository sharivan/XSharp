"""Synthetic slot records for the two Sole Solar links and the released charge pointer."""
import struct
import unittest

from movie_scene_actors import ActorComparison
from movie_scene_actors_x2 import dispatch, measurements
from test_movie_scene_actors import managed


BODY = 'XSharp.Enemies.X2.SoleSolar'
LINK = 'XSharp.Enemies.X2.SoleSolarLink'


class SolarActorComparisonTests(unittest.TestCase):
    def setUp(self):
        self.memory = bytearray(8192)
        self.body = memoryview(self.memory)[0x0D18:0x0D58]
        self.stem = memoryview(self.memory)[0x1818:0x1838]
        self.charge = memoryview(self.memory)[0x1838:0x1858]
        self.body[0] = self.stem[0] = self.charge[0] = 1
        self.body[1] = self.body[11] = 2
        self.body[10] = 0x1A
        self.stem[1] = self.charge[1] = 1
        self.stem[10] = self.charge[10] = 0x10
        struct.pack_into('<HH', self.body, 0x33, 0x1818, 0x1838)
        self.actors = {}

        def register(key, slot, kind, index, address, right, flags, wait, cursor, frame, **extra):
            slot[14] = 0x81
            slot[15] = flags
            slot[17] = 0x40 if right else 0
            slot[19] = wait
            struct.pack_into('<H', slot, 20, cursor)
            slot[22] = 0x15
            slot[23] = frame | 0x80
            details = dict(pool='enemy' if kind == BODY else 'effect', dispatch=slot[10], facingRight=right,
                           controller=dict(animationFlags=flags, animationFrame=frame, animationRemaining=wait,
                                           animationScript=cursor, **extra))
            self.actors[key] = managed(kind, address, visible=True, index=index, nativeActor=details)

        register('head', self.body, BODY, 0, 0x0D18, True, 0, 39, 0xB09C, 7, routine=2, homingBurst=True,
                 stemIndex=1, chargeIndex=2, releasedChargeAddress=0)
        register('stem', self.stem, LINK, 1, 0x1818, False, 0x80, 8, 0xB168, 35, charge=False)
        register('spark', self.charge, LINK, 2, 0x1838, True, 0, 1, 0xB173, 38, charge=True)
        self.control = self.actors['head']['nativeActor']['controller']

    def pools(self):
        audit = ActorComparison('x2')
        audit.observe(0, self.actors, self.memory)
        return audit.pools

    def test_live_links_are_distinct_and_animation_is_independent(self):
        pools = self.pools()
        self.assertEqual(pools['effect']['matched'], 2)
        for pool in ('enemy', 'effect'):
            self.assertTrue(all(m['equal'] == pools[pool]['matched'] for m in pools[pool]['metrics'].values()))
        self.assertEqual(pools['enemy']['metrics']['solarStem']['equal'], 1)
        self.assertEqual(pools['enemy']['metrics']['solarCharge']['equal'], 1)
        self.stem[19] -= 1
        self.body[14] &= 127
        self.actors['head']['visible'] = False
        pools = self.pools()
        self.assertEqual(pools['enemy']['metrics']['drawRequested']['equal'], 1)
        self.assertEqual(pools['effect']['metrics']['animationRemaining']['different'], 1)
        self.assertEqual(pools['effect']['metrics']['animationFrame']['equal'], 2)

    def test_duplicate_ownership_and_wrong_roles_cannot_resolve_a_live_link(self):
        self.actors['duplicate'] = self.actors['stem'].copy()
        self.assertEqual(self.pools()['enemy']['metrics']['solarStem']['unavailable'], 1)
        del self.actors['duplicate']
        for invalid in (0, 2, 99, True, None):
            with self.subTest(index=invalid):
                self.control['stemIndex'] = invalid
                self.assertEqual(self.pools()['enemy']['metrics']['solarStem']['unavailable'], 1)
        self.control['stemIndex'] = 1
        self.actors['stem']['state']['removing'] = True
        self.assertEqual(self.pools()['enemy']['metrics']['solarStem']['unavailable'], 1)
        self.actors['stem']['state']['removing'] = False
        self.actors['stem']['type'] = 'XSharp.Enemies.X2.X2EnemyExplosion'
        self.assertEqual(self.pools()['enemy']['metrics']['solarStem']['unavailable'], 1)

    def test_slot_reuse_keeps_the_pointer_without_claiming_the_new_occupant(self):
        self.body[1] = self.control['routine'] = 4
        self.control.update(chargeIndex=-1, releasedChargeAddress=0x1838)
        del self.actors['spark']
        self.charge[:2] = bytes(2)
        self.assertEqual(self.pools()['enemy']['metrics']['solarCharge']['equal'], 1)
        self.charge[:2] = bytes((1, 1))
        self.charge[10] = 0x2B
        pools = self.pools()
        self.assertEqual(pools['enemy']['metrics']['solarCharge']['equal'], 1)
        self.assertEqual(pools['effect']['matched'], 1)
        self.control['releasedChargeAddress'] = 0x1858
        self.assertEqual(self.pools()['enemy']['metrics']['solarCharge']['different'], 1)
        for invalid in (0x1839, 0x0D18, True):
            self.control['releasedChargeAddress'] = invalid
            self.assertEqual(self.pools()['enemy']['metrics']['solarCharge']['unavailable'], 1)
        self.control['releasedChargeAddress'] = 0
        self.assertEqual(self.pools()['enemy']['metrics']['solarCharge']['different'], 1)
        struct.pack_into('<H', self.body, 0x35, 0)
        self.assertEqual(self.pools()['enemy']['metrics']['solarCharge']['equal'], 1)

    def test_old_trace_and_foreign_selectors_remain_unclassified(self):
        del self.actors['head']['nativeActor']['controller']
        self.assertEqual(set(measurements('enemy', self.actors['head'], self.body)), {'position'})
        self.assertNotIn('solarStem', self.pools()['enemy']['metrics'])
        child = self.actors['spark']
        self.assertIsNone(dispatch('enemy', child))
        self.assertIsNone(dispatch('effect', managed(LINK)))
        child['nativeActor']['dispatch'] = 0x11
        self.assertIsNone(dispatch('effect', child))
        child['nativeActor']['dispatch'] = 0x10
        child['nativeActor']['pool'] = 'stage'
        self.assertIsNone(dispatch('effect', child))

    def test_link_and_body_metadata_cannot_claim_a_foreign_selector(self):
        head = self.actors['head']
        for selector in (True, 0x21, 26.0):
            head['nativeActor']['dispatch'] = selector
            self.assertIsNone(dispatch('enemy', head))
        head['nativeActor']['dispatch'] = 0x1A
        self.actors['spark']['nativeActor']['controller']['charge'] = False
        self.assertEqual(self.pools()['effect']['metrics']['solarChargeRole']['different'], 1)
        self.assertEqual(self.pools()['enemy']['metrics']['solarCharge']['unavailable'], 1)
        self.charge[22] = 0x16
        self.assertEqual(self.pools()['effect']['metrics']['solarChargeRole']['unavailable'], 1)

    def test_pending_links_have_no_animation_and_opening_visits_have_no_spark(self):
        spark = self.actors['spark']
        spark['state'].update(alive=False, spawning=True)
        self.charge[1] = 0
        fields = measurements('effect', spark, self.charge)
        self.assertEqual(set(fields), {'position', 'initialized'})
        self.assertEqual(fields['initialized'], (False, False))
        self.control.update(chargeIndex=-1)
        struct.pack_into('<H', self.body, 0x35, 0)
        self.assertEqual(self.pools()['enemy']['metrics']['solarCharge']['equal'], 1)
