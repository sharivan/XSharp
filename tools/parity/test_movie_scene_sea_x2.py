"""Sea Canthller owns linked enemy records even during its graphics wait."""
import struct
import unittest

from movie_scene_actors import ActorComparison
from test_movie_scene_actors import managed


class SeaCanthllerComparisonTests(unittest.TestCase):
    def setUp(self):
        self.ram = bytearray(8192)
        self.body = memoryview(self.ram)[0x0D18:0x0D58]
        self.body[:2] = bytes((1, 2))
        self.body[10] = 0x29
        self.body[39] = 127
        self.body[53] = 8
        self.body[59:61] = bytes((64, 34))
        self.body[63] = 6
        self.part = memoryview(self.ram)[0x0ED8:0x0F18]
        self.part[:4] = bytes((1, 2, 8, 4))
        self.part[10:12] = bytes((0x2A, 1))
        self.part[19] = 16
        struct.pack_into('<H', self.part, 20, 0xCBF9)
        self.part[23] = 0x82
        self.part[39] = 40
        struct.pack_into('<H', self.part, 51, 0x0D18)
        self.actors = {
            'body': managed('XSharp.Enemies.X2.SeaCanthller', health=6 << 16, velocity=[0, 0],
                            nativeActor=dict(pool='enemy', dispatch=0x29, ownedSlots=[0x0D18],
                                             controller=dict(cursor=8, attack=64, attackCooldown=34))),
            'part': managed('XSharp.Enemies.X2.SeaCanthllerPart', health=40 << 16,
                            nativeActor=dict(pool='enemy', dispatch=0x2A, ownedSlots=[0x0ED8],
                                             controller=dict(subtype=1, owner=0x0D18, initialized=True,
                                                             sweepPhase=4, animationRemaining=16,
                                                             animationScript=0xCBF9, animationFlags=0,
                                                             animationFrame=2)))}

    def compare(self):
        audit = ActorComparison('x2')
        audit.observe(0, self.actors, self.ram)
        return audit.report()['pools']['enemy']

    def test_fields_distinguish_part_health_from_body_loss_budget(self):
        report = self.compare()
        self.assertEqual(report['matchedHidden'], 2)
        for name in ('partBudget', 'routeCursor', 'attack', 'attackCooldown', 'subtype',
                     'owner', 'initialized', 'health', 'sweepPhase', 'animationFrame',
                     'animationRemaining', 'animationFlags', 'animationScript'):
            self.assertEqual(report['metrics'][name]['equal'], 1, name)
        self.body[63] = 5
        self.body[60] = 33
        self.part[3] = 2
        self.part[51] = 0x58
        self.part[19] = 15
        self.part[39] = 39
        report = self.compare()
        for name in ('partBudget', 'attackCooldown', 'sweepPhase', 'owner', 'animationRemaining', 'health'):
            self.assertEqual(report['metrics'][name]['different'], 1, name)

    def test_wait_keeps_its_own_coordinates_and_parent_but_no_previous_clock(self):
        self.part[1] = 0
        self.part[4] = 9
        report = self.compare()['metrics']
        self.assertEqual(report['owner']['equal'], 1)
        self.assertEqual(report['position']['different'], 1)
        self.assertEqual(report['initialized']['different'], 1)
        for name in ('health', 'animationScript', 'sweepPhase'):
            self.assertNotIn(name, report)
        self.actors['part']['nativeActor']['controller'] = dict(initialized=False, owner=0x0D18, subtype=1)
        self.assertEqual(self.compare()['metrics']['initialized']['equal'], 1)

    def test_only_live_ownership_with_an_identified_selector_can_supply_a_match(self):
        self.actors['part']['nativeActor']['dispatch'] = None
        self.assertEqual(self.compare()['unmappedSelector'], 1)
        self.actors['part']['nativeActor']['dispatch'] = 0x2A
        self.part[10] = 0x29
        self.assertEqual(self.compare()['selectorMismatch'], 1)
        self.actors['part']['nativeActor']['ownedSlots'] = []
        self.assertEqual(self.compare()['unlinked'], 1)
