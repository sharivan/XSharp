"""Offline scene report rendering with synthetic counters. No host or movie needed."""
from copy import deepcopy
import unittest

import summarize_movie_scene as summary


SHA = 'b' * 64
INVENTORY = dict(movies=[dict(movie='Reviewed.bk2', game='x2', inputs=2, movieSha256=SHA),
                         dict(movie='Absent.bk2', game='x1', inputs=50, movieSha256='d' * 64)])


def metric(equal, different, unavailable, frame=None):
    value = dict(equal=equal, different=different, unavailable=unavailable)
    if frame is not None:
        value['firstDifference'] = dict(frame=frame, native='SECRET', managed='/private/path')
    return value


def case(status='compared', key=SHA):
    observed = 3 if status in ('compared', 'managed-only') else 0
    item = dict(movie='private.bk2', movieSha256=key, inputs=2, game='x2', wholeSceneParity=False,
                observedStates=observed, comparedStates=3 if status == 'compared' else 0,
                status=status, reason='SECRET C:\\Users\\name\\file', unmapped=['SECRET'])
    if status == 'compared':
        item.update(sceneSha256='e' * 64, observations=dict(occupiedEnemySlots=5, noUniqueManagedLink=2,
                    linkedPositionsEqual=2, linkedPositionsDifferent=1), metrics=dict(
                        position=metric(1, 2, 0, 0), velocity=metric(1, 1, 1, 1), health=metric(3, 0, 0),
                        camera=metric(1, 1, 1, 2), rng=metric(2, 1, 0, 1),
                        logicCounter=metric(1, 2, 0, 0), image=metric(0, 0, 3),
                        imageTimer=metric(1, 0, 2), bounds=metric(1, 2, 0, 1)))
    return item


def batch(*rows):
    return dict(schema='xsharp-movie-scene-diagnostic-v1', movieCount=len(rows), wholeSceneParity=False,
                movies=list(rows), hostSha256='1' * 64)


def pools():
    return dict(states=3, wholeSceneParity=False, pools=dict(enemy=dict(
        occupied=6, matched=3, unlinked=1, ambiguous=0, unmappedSelector=1, selectorMismatch=1,
        emptyLinked=1, first=dict(unlinked=dict(frame=0), unmappedSelector=dict(frame=1),
                                  selectorMismatch=dict(frame=2), emptyLinked=dict(frame=1)),
        metrics=dict(position=metric(2, 1, 0, 1), routine=metric(0, 1, 1, 0)))))


class SceneSummaryTests(unittest.TestCase):
    def test_layer_differences_are_separate_from_motion_and_missing_graphics_evidence(self):
        row = dict(case(), actorComparison=pools())
        row['metrics']['playerObjPriority'] = metric(2, 1, 0, 0)
        row['actorComparison']['pools']['enemy']['metrics']['objPriority'] = metric(1, 1, 1, 2)
        fields = summary.metrics(row)
        self.assertEqual(fields['Graphics layers', 'playerObjPriority'], '2/3 @0')
        self.assertEqual(fields['Graphics layers', 'enemy OBJ priority'], '1/2 @2 U1')
        self.assertEqual(fields['Graphics layers', 'tile masks and OAM order'], 'unavailable in low WRAM')
        self.assertEqual(summary.metrics(case())['Graphics layers', 'playerObjPriority'], 'not reported')

    def test_frame_zero_denominators_and_public_names(self):
        item = case()
        text = summary.render([], [batch(item)], INVENTORY)
        self.assertIn('Reviewed', text)
        self.assertIn('| 3 | 3 / 3 |', text)
        self.assertNotIn('Absent', text)
        for field in ('1/3 @0', '1/2 @1 U1', '3/3', '1/2 @2 U1', 'logicCounter', 'imageTimer',
                      '0/0 U3', 'bounds', '2/3 @?', 'v1'):
            self.assertIn(field, text)
        for private in ('SECRET', 'C:\\', 'private', 'Users', '%'):
            self.assertNotIn(private, text)

    def test_before_after_join_and_actor_denominators(self):
        old = case()
        new = dict(case(), movie='Another.bk2', actorComparison=pools())
        new['x2PlayerAnimation'] = dict(status='compared', metrics=dict(scriptAddress=metric(2, 1, 0, 2)))
        text = summary.render([batch(old)], [batch(new)], INVENTORY, include_all=True)
        for field in ('Absent', 'not run', 'A1', 'B1', 'enemy', '3/6', 'unlinked 1 @0',
                      'selectorMismatch 1 @2', 'routine', '0/1 @0 U1', 'scriptAddress', '2/3 @2'):
            self.assertIn(field, text)
        self.assertNotIn('Another', text)

    def test_start_must_be_explicit_and_cannot_mask_failed_launch(self):
        failed = dict(case('failed'), startsFromSavestate=False, exitCode=1)
        old = batch(failed)
        new = batch(failed)
        new['launches'] = [dict(movieSha256=SHA, movieStart='PowerOn', exitCode=1, reason='SECRET')]
        text = summary.render([old], [new], INVENTORY)
        self.assertIn('failed', text)
        self.assertIn('| 3 | 0 / 0 |', text)
        self.assertEqual(1, text.count('unsupported start PowerOn'))
        self.assertNotIn('SECRET', text)
        self.assertNotIn('unsupported start', summary.render([], [old], INVENTORY))

    def test_missing_invalid_unknown_and_split_reports(self):
        invalid = dict(movie='PRIVATE.bk2', status='invalid', observedStates=0, comparedStates=0, wholeSceneParity=False)
        a = batch(case('missing'), invalid)
        b = batch(dict(case('managed-only', 'a' * 64), x2PlayerAnimation=dict(status='unsupported', reason='SECRET')))
        c = dict(batch(case(key='c' * 64)), schema='xsharp-movie-scene-diagnostic-v777')
        text = summary.render([], [a, b, c], INVENTORY)
        for field in ('missing', 'invalid', 'managed-only', 'unsupported', 'v777', 'A3'):
            self.assertIn(field, text)
        for private in ('PRIVATE', 'SECRET', '1/3 @0'):
            self.assertNotIn(private, text)

    def test_source_changes_and_queue_only_are_visible(self):
        old = batch(case())
        new = deepcopy(old)
        new['movies'][0]['sceneSha256'] = 'a' * 64
        self.assertIn('reference changed', summary.render([old], [new], INVENTORY))
        queue = dict(status='queue-only', metrics=dict(transferQueue=metric(3, 0, 0), flags=metric(0, 0, 3)))
        text = summary.render([], [batch(dict(case('managed-only'), x2PlayerAnimation=queue))], INVENTORY)
        self.assertIn('queue-only', text)
        self.assertIn('transferQueue', text)
        self.assertIn('3/3', text)

    def test_script_scores_are_specific_to_the_x2_observer(self):
        for game in ('x1', 'x3'):
            with self.subTest(game=game), self.assertRaises(ValueError):
                script = dict(status='compared', metrics=dict(scriptAddress=metric(3, 0, 0)))
                item = dict(case(key='a' * 64), game=game, x2PlayerAnimation=script)
                summary.render([], [batch(item)], INVENTORY)

    def test_script_checks_require_the_recorded_reference_for_each_field(self):
        queue = metric(3, 0, 0)
        unavailable = metric(0, 0, 3)
        for recording, mode, fields in (
                ('managed-only', 'compared', dict(scriptAddress=queue)),
                ('managed-only', 'managed-only', dict(flags=queue)),
                ('managed-only', 'managed-only', dict(transferQueue=queue)),
                ('managed-only', 'queue-only', dict(transferQueue=queue, flags=metric(0, 1, 2, 2))),
                ('managed-only', 'queue-only', dict(flags=unavailable)),
                ('compared', 'queue-only', dict(transferQueue=queue)),
                ('compared', 'managed-only', dict(flags=unavailable))):
            with self.subTest(recording=recording, mode=mode, fields=fields), self.assertRaises(ValueError):
                item = dict(case(recording), x2PlayerAnimation=dict(status=mode, metrics=fields))
                summary.render([], [batch(item)], INVENTORY)

        item = dict(case('managed-only'), x2PlayerAnimation=dict(
            status='managed-only', metrics=dict(flags=unavailable, scriptAddress=unavailable)))
        text = summary.render([], [batch(item)], INVENTORY)
        self.assertIn('0/0 U3', text)
        self.assertNotIn('3/3', text)

    def test_domains_are_never_inferred_from_absent_fields(self):
        old = case()
        del old['metrics']['image']
        del old['metrics']['imageTimer']
        del old['observations']
        old['metrics'].pop('logicCounter')
        new = dict(case('managed-only'), observations=dict(actors=20, logical=6, pending=1))
        text = summary.render([batch(old)], [batch(new)], INVENTORY)
        for field in ('not reported', 'no paired WRAM', 'Player animation', 'X2 script', 'actors 20'):
            self.assertIn(field, text)
        with self.assertRaises(ValueError):
            summary.render([], [dict(batch(old), assisted=True)], INVENTORY)
        with self.assertRaises(ValueError):
            summary.render([], [batch(dict(new, metrics=case()['metrics']))], INVENTORY)

    def test_conflicting_or_untrustworthy_data_rejected(self):
        row = case()
        for change in (dict(inputs=1), dict(game='x1'), dict(wholeSceneParity=True), dict(assisted=True),
                       dict(comparedStates=2), dict(metrics=dict(position=metric(2, 2, 0, 1))),
                       dict(metrics=dict(position=metric(1, 2, 0, 3))),
                       dict(metrics=dict(position=metric(True, 2, 0, 1))),
                       dict(metrics={'C:\\private': metric(3, 0, 0)})):
            with self.subTest(change=change), self.assertRaises(ValueError):
                summary.render([], [batch(dict(row, **change))], INVENTORY)
        with self.assertRaises(ValueError):
            summary.render([], [batch(row), batch(row)], INVENTORY)
        actors = pools()
        actors['pools']['enemy']['matched'] += 1
        with self.assertRaises(ValueError):
            summary.render([], [batch(dict(row, actorComparison=actors))], INVENTORY)


if __name__ == '__main__':
    unittest.main()
