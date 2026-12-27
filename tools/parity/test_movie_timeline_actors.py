"""Independent synthetic masks for the partial timeline actor checks."""
from copy import deepcopy
import hashlib
from io import BytesIO
import unittest
from unittest.mock import patch

import check_movie_timelines as gate
import movie_timeline_actors as actors
from movie_scene_actors_x1 import POOLS


def pair(value):
    return dict(native=value, managed=value, status='equal')


class ActorTimelineTests(unittest.TestCase):
    def setUp(self):
        # Two slots with a shared selector. Both the owner type and field mask change
        # within this stream. Swapping a timer cannot be detected by aggregate counts.
        a, b = 0x0E68, 0x0EA8
        data = bytearray(8192)
        data[a] = data[b] = 1
        data[a+10] = data[b+10] = 17
        self.memory = bytes(data) * 2
        links = f'0:{a}:17:0\n0:{b}:17:1\n1:{a}:17:0\n1:{b}:17:1\n'
        mask = dict(count=4, owners={'Enemy': '0,2', 'Logic': '1,3'}, hidden='0', logical='1,3',
                    pending='0', fields={'x': '*', 'timer': '0,3'})
        self.case = dict(movie='fixture.bk2', game='x1', states=2, stage='X1/07', checkpoint=0,
                         sceneSha256=hashlib.sha256(self.memory).hexdigest(),
                         actors=dict(occupied=4, measured=6, linksSha256=hashlib.sha256(links.encode()).hexdigest(),
                                     selectors={'enemy/11': mask}))
        level = dict(game='X1', physics='x1-strict', player='x1-strict', buster='x1-strict', stage=7,
                     checkpoint=0, originalSlots=True, x1TransferTiming=True)
        self.rows, self.events = [], []
        for frame in range(2):
            entities, events = {}, []
            for i, (address, kind) in enumerate(((a, 'Enemy'), (b, 'Logic'))):
                key = f'entity:{i}:1'
                pending = frame == i == 0
                state = dict(alive=not pending, spawning=pending)
                entities[key] = dict(slot=address, type=kind, visible=None if i else not pending, state=state)
                fields = {'x': pair(41)}
                if frame == i:
                    fields['timer'] = pair(3)
                events.append(dict(frame=frame, pool='enemy', address=address, type=kind, key=key,
                                   nativeSelector=17, managedSelector=17, outcome='matched', fields=fields))
            self.rows.append(dict(entities=entities, other=dict(level=level), assisted=False, complete=False))
            self.events.append(events)
        pools = {name: dict(start=start, endExclusive=end, stride=stride, occupied=0, matched=0, matchedHidden=0,
                            matchedLogical=0, matchedPending=0, unlinked=0, ambiguous=0, unmappedSelector=0,
                            selectorMismatch=0, emptyLinked=0, metrics={}) for name, start, end, stride in POOLS}
        self.pool = pools['enemy']
        self.pool.update(occupied=4, matched=4, matchedPending=1, matchedLogical=2, matchedHidden=1,
                         metrics=dict(x=dict(equal=4, different=0, unavailable=0),
                                      timer=dict(equal=2, different=0, unavailable=0)))
        self.result = dict(wholeSceneParity=False, sceneSha256=self.case['sceneSha256'], actorComparison=dict(
            wholeSceneParity=False, states=2, managed=dict(eligible=6, withoutSlot=2), pools=pools))

    def replay(self, receipt=None):
        scan = actors.Scan(self.case, BytesIO(self.memory))
        for frame, row in enumerate(self.rows):
            scan.events.extend(self.events[frame])
            scan.observe(frame, row)
        return scan.finish(self.result, receipt or self.result)

    def test_scope_joins_by_movie_digest_and_never_drops_an_opted_in_case(self):
        cases = gate.cases()
        selected = [c for c in cases if 'actors' in c]
        self.assertEqual([(c['movie'], c['states'], c['actors']['occupied'], c['actors']['measured'])
                          for c in selected], [('Kuwanger Stage (elevator).bk2', 1574, 4594, 45651),
                                               ('Moth Stage (slope jumps).bk2', 569, 5767, 53078),
                                               ('X1 Intro Stage (cars before Vile).bk2', 490, 4696, 33060),
                                               ('X1 Intro Stage (Jamminger area).bk2', 350, 941, 10446)])
        for case in selected:
            actors.Scan(case, BytesIO())
        raw = gate.scene.document(gate.FIXTURE)['cases']
        wrong = deepcopy(raw)
        next(c for c in wrong if c['movie'] == selected[0]['movie'])['sceneSha256'] = '0' * 64
        for rows in (wrong, [c for c in raw if c['movie'] != selected[0]['movie']]):
            with self.assertRaises(ValueError):
                actors.attach(rows)
        fixture = gate.scene.document(actors.FIXTURE)
        for change in (dict(wholeSceneParity=True), dict(cases=fixture['cases'][:1]),
                       dict(cases=[fixture['cases'][0]] * len(fixture['cases'])),
                       dict(cases=[dict(fixture['cases'][0], pools=['enemy']), *fixture['cases'][1:]])):
            with patch.object(gate.scene, 'document', return_value={**fixture, **change}), self.assertRaises(ValueError):
                actors.attach(deepcopy(raw))

    def test_intro_jamminger_reservations_precede_the_active_measurements(self):
        cases = [c for c in gate.cases() if c['movie'] == 'X1 Intro Stage (Jamminger area).bk2' and 'actors' in c]
        self.assertEqual(len(cases), 1)
        scan = actors.Scan(cases[0], BytesIO())
        rows = scan.expected['enemy/36']
        self.assertEqual(len(rows), 215)
        self.assertEqual([i for i, row in enumerate(rows) if row[2]], [0, 15, 35, 47, 70])
        self.assertEqual(sum('quadrant' in row[3] for row in rows), 65)
        for owner, _, pending, fields in rows:
            self.assertEqual(owner, 'XSharp.Engine.Entities.Enemies.Jamminger')
            if pending:
                # Velocity and the old script can survive a vacant slot.
                self.assertEqual(fields, {'lifecycle', 'position'})
            else:
                self.assertLessEqual({'lifecycle', 'position', 'phase', 'subphase', 'velocity', 'visible',
                                      'pendingContact', 'image', 'imageTimer', 'animationCursor'}, fields)

    def test_timeline_replay_runs_both_observers_on_the_same_frames(self):
        identity = dict(movie=self.case['movie'], game='x1', movieSha256='a' * 64, inputs=1, startsFromSavestate=True)
        self.case.update(movieSha256=identity['movieSha256'], fields=['position'])
        launch = dict(identity, profile='x1-strict', stage='X1/07', checkpoint=0, movieStart='CoreState',
                      exitCode=0, x1TransferTiming=True, originalGroundJumps=False)
        self.result.update(identity, status='compared', traceSha256='b' * 64, observedStates=2, comparedStates=2,
                           metrics=dict(position=dict(equal=2, different=0, unavailable=0)))
        report = dict(movies=[self.result], launches=[launch])

        def compare(*args, observer, actor_observer):
            for frame, row in enumerate(self.rows):
                for event in self.events[frame]:
                    actor_observer(event)
                observer(frame, row)
            return self.result

        root = gate.FIXTURE.parent
        with patch.object(gate.scene, 'inspect_movie', return_value=identity), \
                patch.object(gate.scene, 'reference', return_value=('native', self.case['sceneSha256'])), \
                patch.object(gate.scene, 'open_binary', return_value=BytesIO(self.memory)), \
                patch.object(gate.scene, 'compare', side_effect=compare) as replay:
            result = gate.check_case(self.case, root, root, report, [identity], [])
        replay.assert_called_once()
        summary = result['actors']
        self.assertEqual((summary['occupied'], summary['measuredEqual']), (4, 6))
        self.assertEqual((summary['matchedHidden'], summary['matchedLogical'], summary['matchedPending']), (1, 2, 1))
        self.assertIs(summary['wholeSceneParity'], False)

    def test_additional_measurements_are_separate_and_must_be_reported(self):
        self.events[0][1]['fields']['timer'] = dict(native=5, managed=4, status='different')
        self.events[1][0]['fields']['phase'] = dict(native=1, managed=None, status='unavailable')
        self.events[1][1]['fields']['phase'] = pair(True)
        with self.assertRaises(ValueError):
            self.replay()
        self.pool['metrics']['timer']['different'] = 1
        self.pool['metrics']['phase'] = dict(equal=1, different=0, unavailable=1)
        summary = self.replay()
        self.assertIs(summary['wholeSceneParity'], False)
        self.assertEqual(summary['measuredEqual'], 6)
        self.assertEqual(summary['additional'], dict(equal=1, different=1, unavailable=1))

    def test_link_only_observation_cannot_hide_a_field_or_a_lost_owner(self):
        scope = self.case['actors']
        scope.update(pools=['enemy'], measured=5)
        mask = scope['selectors']['enemy/11']
        mask['fields']['x'] = '0,2-3'
        self.events[0][1]['fields'].clear()
        self.pool['metrics']['x']['equal'] = 3
        with self.assertRaises(ValueError):
            self.replay()
        mask['linkOnly'] = '1'
        self.assertEqual(self.replay()['linkOnly'], ['enemy/11 frame 0 slot 0x0ea8'])
        mask['linkOnly'] = '1,3'
        with self.assertRaises(ValueError):
            self.replay()
        mask['linkOnly'] = '1'
        self.events[0].pop()
        with self.assertRaisesRegex(ValueError, 'actor link'):
            self.replay()

    def test_link_only_is_limited_to_nonpending_logical_slots_in_partial_inventories(self):
        scope = self.case['actors']
        scope['measured'] = 5
        mask = scope['selectors']['enemy/11']
        mask['linkOnly'] = '1'
        mask['fields']['x'] = '0,2-3'
        with self.assertRaisesRegex(ValueError, 'Full actor inventories'):
            actors.Scan(self.case, BytesIO())
        scope['pools'] = ['enemy']
        for change in (dict(logical='3'), dict(pending='0,1')):
            with self.subTest(change=change), self.assertRaisesRegex(ValueError, 'Incomplete actor mask'):
                actors.expand({**mask, **change})

    def test_same_totals_at_the_wrong_slot_do_not_pass(self):
        first, second = self.events[0]
        second['fields']['timer'] = first['fields'].pop('timer')
        with self.assertRaisesRegex(ValueError, 'timer'):
            self.replay()

    def test_typed_equality_and_availability_are_checked_independently(self):
        field = self.events[0][0]['fields']['timer']
        for expected, actual, status in ((1, True, 'equal'), (2, 3, 'different'), (3, None, 'unavailable'),
                                         (2, 3, 'equal'), (3, 3, 'different')):
            field.update(native=expected, managed=actual, status=status)
            with self.subTest(status=status, actual=actual), self.assertRaises(ValueError):
                self.replay()

    def test_every_active_owner_and_visibility_class_must_still_match(self):
        event = self.events[0][0]
        for change in (dict(outcome='ambiguous'), dict(claims=2), dict(managedSelector=18), dict(nativeSelector=16),
                       dict(frame=False), dict(key='entity:1:1'), dict(type='Other'), dict(outcome='unlinked')):
            self.events[0][0] = {**event, **change}
            with self.subTest(change=change), self.assertRaises(ValueError):
                self.replay()
        self.events[0][0] = event
        row = self.rows[0]['entities']
        original = row[event['key']]
        for change in (dict(visible=True), dict(visible=None), dict(ownedSlots=[0x0EA8]),
                       dict(state=dict(spawning=False, alive=True)), dict(state=dict(spawning=True, removing=True))):
            row[event['key']] = {**original, **change}
            with self.subTest(change=change), self.assertRaises(ValueError):
                self.replay()
        row[event['key']] = original
        row['entity:1:1']['visible'] = False
        with self.assertRaises(ValueError):
            self.replay()

    def test_missing_duplicate_and_extra_links_fail(self):
        first, second = self.events[0]
        for changed in ([first], [first, first, second], [first, second, {**second, 'address': 0x0EE8}]):
            self.events[0] = changed
            with self.assertRaises(ValueError):
                self.replay()

    def test_slot_reuse_is_bound_to_relative_owner_lifetimes(self):
        self.assertEqual(self.replay()['occupied'], 4)
        row = self.rows[1]['entities']
        row['entity:0:2'] = row.pop('entity:0:1')
        self.events[1][0]['key'] = 'entity:0:2'
        with self.assertRaises(ValueError):
            self.replay()

    def test_pool_filter_keeps_unlinked_native_slots_visible(self):
        item = 0x1628
        memory = bytearray(self.memory)
        memory[item], memory[item+10] = 1, 7
        self.memory = bytes(memory)
        self.case['sceneSha256'] = self.result['sceneSha256'] = hashlib.sha256(self.memory).hexdigest()
        self.events[0].append(dict(frame=0, pool='item', address=item, nativeSelector=7,
                                   outcome='unlinked', claims=0, fields={}))
        self.result['actorComparison']['pools']['item'].update(occupied=1, unlinked=1)
        with self.assertRaises(ValueError):
            self.replay()
        self.case['actors']['pools'] = ['enemy']
        result = self.replay()
        self.assertIs(result['wholeSceneParity'], False)
        self.assertEqual(result['protectedPools'], ['enemy'])
        self.assertEqual(result['occupied'], 4)
        self.assertEqual(result['excludedPools']['item']['unlinked'], 1)
        self.assertNotIn('enemy', result['excludedPools'])
        for stale in (0, True):
            changed = deepcopy(self.result)
            changed['actorComparison']['pools']['item']['unlinked'] = stale
            with self.subTest(stale=stale), self.assertRaises(ValueError):
                self.replay(changed)
        event = self.events[1][0]
        for change in (dict(pool='item'), dict(address=item)):
            self.events[1][0] = {**event, **change}
            with self.subTest(change=change), self.assertRaises(ValueError):
                self.replay()
        self.events[1][0] = event
        del self.events[1][0]['fields']['x']
        with self.assertRaises(ValueError):
            self.replay()

    def test_pool_filter_keeps_unverified_fields_out_of_the_totals(self):
        item = 0x1628
        memory = bytearray(self.memory)
        memory[item], memory[item+10] = 1, 7
        self.memory = bytes(memory)
        self.case['sceneSha256'] = self.result['sceneSha256'] = hashlib.sha256(self.memory).hexdigest()
        self.case['actors']['pools'] = ['enemy']
        self.rows[0]['entities']['other'] = dict(slot=item, type='Item', visible=False,
                                                 state=dict(alive=True, spawning=False))
        self.events[0].append(dict(frame=0, pool='item', address=item, nativeSelector=7, managedSelector=7,
                                   key='other', type='Item', outcome='matched', fields={
                                       'x': dict(native=4, managed=5, status='different'),
                                       'y': dict(native=2, managed=None, status='unavailable')}))
        actors = self.result['actorComparison']
        actors['managed']['eligible'] += 1
        actors['pools']['item'].update(occupied=1, matched=1, matchedHidden=1,
                                       metrics=dict(x=dict(equal=0, different=1, unavailable=0),
                                                    y=dict(equal=0, different=0, unavailable=1)))
        result = self.replay()
        self.assertEqual(result['measuredEqual'], 6)
        self.assertEqual(result['matchedHidden'], 1)
        self.assertEqual(result['excludedPools']['item']['matchedHidden'], 1)
        self.assertEqual(result['excludedPools']['item']['fields'], dict(equal=0, different=1, unavailable=1))
        self.rows[0]['entities']['other']['ownedSlots'] = [0x0E68]
        with self.assertRaises(ValueError):
            self.replay()

    def test_unknown_pool_or_malformed_selector_is_rejected_before_replay(self):
        mask = self.case['actors']['selectors']['enemy/11']
        for label in ('missing/11', 'enemy/1', 'enemy/011', 'enemy/G1', 'enemy/11/22'):
            self.case['actors']['selectors'] = {label: mask}
            with self.subTest(label=label), self.assertRaises(ValueError):
                actors.Scan(self.case, BytesIO())

    def test_pool_filter_cannot_drop_or_invent_an_actor_group(self):
        for pools in ([], ['enemy', 'enemy'], ['item'], ['enemy', 'missing'], ['enemy', 'item'], [{}], 'enemy', None):
            self.case['actors']['pools'] = pools
            with self.subTest(pools=pools), self.assertRaises(ValueError):
                self.replay()

    def test_incomplete_or_misreported_scans_fail_closed(self):
        for change in (dict(matchedLogical=1), dict(matchedPending=True), dict(emptyLinked=1), dict(occupied=5)):
            receipt = deepcopy(self.result)
            receipt['actorComparison']['pools']['enemy'].update(change)
            with self.subTest(change=change), self.assertRaises(ValueError):
                self.replay(receipt)
        self.memory += bytes(1)
        with self.assertRaises(ValueError):
            self.replay()


if __name__ == '__main__':
    unittest.main()
