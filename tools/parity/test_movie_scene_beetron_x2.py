"""Stag's two Beetron companions share an effect selector but use different clocks."""
import unittest

from movie_scene_actors import ActorComparison
from test_movie_scene_actors import managed


class WaitingBeetronComparisonTests(unittest.TestCase):
    def setUp(self):
        self.ram = bytearray(8192)
        self.ram[0x0D58] = 1
        self.ram[0x0D5A] = 4
        self.ram[0x0D62] = 0x22
        self.ram[0x0D7F] = 48
        self.ram[0x0D8E:0x0D92] = bytes((24, 26, 56, 26))
        self.body = managed('XSharp.Enemies.X2.Beetron', visible=False, health=48 << 16,
                            nativeActor=dict(pool='enemy', dispatch=0x22, ownedSlots=[0x0D58],
                                             controller=dict(waiting=True, firstLink=0x1A18, secondLink=0x1A38)))
        self.actors = {'parent': self.body}
        for address, cell, remaining in ((0x1A18, 12, 7), (0x1A38, 20, 2)):
            row = memoryview(self.ram)[address:address+32]
            row[:3] = bytes((1, 1, 12))
            row[10] = 0x10
            row[19] = remaining
            row[23] = cell | 128
            self.actors[str(address)] = managed('XSharp.Enemies.X2.X2BeetronCompanion', address,
                visible=None, nativeActor=dict(controller=dict(tracking=False, cell=cell, remaining=remaining)))

    def compare(self):
        audit = ActorComparison('x2')
        audit.observe(0, self.actors, self.ram)
        return audit.report()['pools']

    def test_wait_uses_two_distinct_links_and_two_clocks(self):
        result = self.compare()
        self.assertEqual(result['enemy']['matchedHidden'], 1)
        self.assertEqual(result['effect']['matchedLogical'], 2)
        self.assertEqual(result['enemy']['metrics']['secondLink']['equal'], 1)
        self.assertEqual(result['effect']['metrics']['idleCell']['equal'], 2)
        self.assertEqual(result['effect']['metrics']['idleRemaining']['equal'], 2)
        self.ram[0x0D90] = 0x18
        self.ram[0x1A4B] = 1
        result = self.compare()
        self.assertEqual(result['enemy']['metrics']['secondLink']['different'], 1)
        self.assertEqual(result['effect']['metrics']['idleRemaining']['different'], 1)

    def test_tracking_no_longer_compares_the_idle_cell(self):
        self.ram[0x1A3B] = 1
        result = self.compare()['effect']['metrics']
        self.assertEqual(result['tracking']['different'], 1)
        self.assertEqual(result['idleCell']['equal'], 1)

    def test_active_cells_counts_and_draw_requests_vary_independently(self):
        for address, cell, remaining, drawn in ((0x1A18, 17, 2, True), (0x1A38, 26, 1, False)):
            row = memoryview(self.ram)[address:address+32]
            row[3] = 1
            row[14] = 0x81 if drawn else 0
            row[19] = remaining
            row[23] = cell | 128
            actor = self.actors[str(address)]
            actor['visible'] = drawn
            actor['nativeActor']['controller'].update(tracking=True, cell=cell, remaining=remaining)
        pool = self.compare()['effect']
        self.assertEqual(pool['matchedHidden'], 1)
        for name in ('tracking', 'activeCell', 'activeRemaining', 'drawRequested'):
            self.assertEqual(pool['metrics'][name]['equal'], 2)
        self.ram[0x1A18+23] ^= 1
        self.ram[0x1A38+19] += 1
        self.ram[0x1A38+14] = 0x81
        fields = self.compare()['effect']['metrics']
        self.assertEqual(fields['tracking']['equal'], 2)
        for name in ('activeCell', 'activeRemaining', 'drawRequested'):
            self.assertEqual(fields[name]['different'], 1)
            self.assertEqual(fields[name]['equal'], 1)

    def test_logical_only_active_links_retain_the_original_partial_comparison(self):
        for address in (0x1A18, 0x1A38):
            self.ram[address + 3] = 1
            self.actors[str(address)]['nativeActor']['controller'].update(tracking=True, cell=None, remaining=None)
        pool = self.compare()['effect']
        self.assertEqual(pool['matchedLogical'], 2)
        self.assertEqual(pool['metrics']['tracking']['equal'], 2)
        self.assertNotIn('idleCell', pool['metrics'])
        self.assertNotIn('activeCell', pool['metrics'])
        self.assertNotIn('drawRequested', pool['metrics'])
