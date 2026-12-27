"""The descriptive slot census must not replace the typed actor comparison."""
from collections import Counter
import unittest

import compare_movie_scene as scene
from movie_scene_actors import ActorComparison


def actor(slot=0, **fields):
    return dict(type='XSharp.Enemies.X2.DiskBoy08', slot=slot, position=[0, 0], visible=False,
                state=dict(alive=True, spawning=False), **fields)


class EnemyCensusTests(unittest.TestCase):
    def test_owned_slot_can_match_position_without_matching_a_selector(self):
        data = bytearray(scene.SIZE)
        data[0xD18] = 1
        actors = {'a': actor(nativeActor={'ownedSlots': [0xD18]})}
        totals = Counter()
        scene.inventory(actors, data, 'x2', totals)
        self.assertEqual(totals['linkedPositionsEqual'], 1)
        self.assertEqual(totals['noUniqueManagedLink'], 0)

        comparison = ActorComparison('x2')
        comparison.observe(0, actors, data)
        enemies = comparison.report()['pools']['enemy']
        self.assertEqual(enemies['selectorMismatch'], 1)
        self.assertEqual(enemies['matched'], 0)
        self.assertFalse(enemies['metrics'])

    def test_pending_claims_count_once_and_outgoing_owners_stay_in_the_census(self):
        for game, first in (('x1', 0xE68), ('x2', 0xD18), ('x3', 0xD58)):
            with self.subTest(game=game):
                data = bytearray(scene.SIZE)
                data[first] = data[first+64] = 1
                old = actor(first)
                old['state']['removing'] = True
                new = actor(first, ownedSlots=[first], nativeActor={'ownedSlots': [first]})
                new['state'].update(alive=False, spawning=True)
                second = actor(ownedSlots=[first+64])
                second['position'] = [0, 256]
                actors = dict(old=old, new=new, second=second)
                totals = Counter()
                scene.inventory(actors, data, game, totals)
                self.assertEqual(totals, dict(actors=3, logical=0, hiddenSprites=3, pending=1,
                                 occupiedEnemySlots=2, linkedPositionsEqual=1, linkedPositionsDifferent=1))
                managed = Counter()
                scene.inventory(actors, None, game, managed)
                self.assertEqual(managed, dict(actors=3, logical=0, hiddenSprites=3, pending=1))

    def test_multiple_claims_and_multiple_owners_are_ambiguous(self):
        data = bytearray(scene.SIZE)
        data[0xD18] = data[0xD58] = data[0xD98] = 1
        actors = dict(conflict=actor(0xD18, nativeActor={'ownedSlots': [0xD58]}),
                      first=actor(0xD98), second=actor(ownedSlots=[0xD98]),
                      stale=actor(nativeActor={'ownedSlots': [0xDD8]}))
        totals = Counter()
        scene.inventory(actors, data, 'x2', totals)
        self.assertEqual(totals, dict(actors=4, logical=0, hiddenSprites=4, pending=0,
                         occupiedEnemySlots=3, noUniqueManagedLink=3, linksToEmptySlots=1))
