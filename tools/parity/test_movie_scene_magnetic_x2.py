"""X2 scenery owns a small emitter and a separate, non-drawing enemy task."""
import unittest

from movie_scene_actors import ActorComparison
from test_movie_scene_actors import managed


class MagneticTransferTests(unittest.TestCase):
    def setUp(self):
        self.ram = bytearray(8192)
        self.slot = memoryview(self.ram)[0x0DD8:0x0E18]
        self.slot[:2] = bytes((1, 2))
        self.slot[4:12] = bytes((0x90, 128, 0, 0xC0, 112, 0, 2, 7))
        self.slot[19] = 2
        self.slot[23] = 0x80
        self.task = managed('XSharp.Enemies.X2.X2MagneticTransfer', visible=None,
                            nativeActor=dict(pool='enemy', dispatch=2, ownedSlots=[0xDD8],
                                             controller=dict(phase='Cycling', page=0, remaining=2, pending=True)))
        self.task['position'] = [(128 * 256 + 0x90) * 256, (112 * 256 + 0xC0) * 256]

    def observe(self, actor, bank):
        audit = ActorComparison('x2')
        audit.observe(0, {'task': actor}, self.ram)
        return audit.report()['pools'][bank]

    def test_variant_does_not_share_the_volcano_schedule(self):
        pool = self.observe(self.task, 'enemy')
        self.assertEqual(pool['matchedLogical'], 1)
        fields = pool['metrics']
        self.assertEqual(set(fields), {'position', 'transferPhase', 'transferVariant',
                                       'transferPage', 'transferRemaining', 'transferPending'})
        self.assertTrue(all(metric['equal'] == 1 for metric in fields.values()))
        self.slot[11] = 4
        self.slot[23] = 1
        self.slot[19] = 1
        changed = self.observe(self.task, 'enemy')['metrics']
        for key in ('transferVariant', 'transferPage', 'transferRemaining', 'transferPending'):
            self.assertEqual(changed[key]['different'], 1)

    def test_small_owner_keeps_its_own_fraction_and_emission_clock(self):
        small = memoryview(self.ram)[0x1878:0x1898]
        small[:2] = bytes((1, 2))
        small[4:11] = bytes((0, 128, 0, 0x40, 112, 0, 0x1B))
        small[17] = 5
        field = managed('XSharp.Engine.Entities.Logical.MagneticField', visible=None,
                        nativeActor=dict(pool='effect', dispatch=0x1B, ownedSlots=[0x1878],
                                         controller=dict(emissionDelay=5)))
        field['position'] = [128 * 65536, (112 * 256 + 0x40) * 256]
        pool = self.observe(field, 'effect')
        self.assertEqual(pool['matchedLogical'], 1)
        self.assertTrue(all(pool['metrics'][key]['equal'] == 1
                            for key in ('position', 'initialized', 'emissionDelay')))
        small[17] = 4
        self.assertEqual(self.observe(field, 'effect')['metrics']['emissionDelay']['different'], 1)
