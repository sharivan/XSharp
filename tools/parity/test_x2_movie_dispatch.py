"""Native controller identity and the retained state name are separate observations."""
import csv
import json
import unittest

import compare_movie_player as player
import compare_movie_scene as scene
from verified_movies import ROOT


class X2MovieDispatchTests(unittest.TestCase):
    @staticmethod
    def observe(state, sub, name, age, game='x2'):
        data = bytearray(8192)
        data[0x9D9:0x9DC] = bytes((2, state, sub))
        controller = dict(controllerName=name, wallJumpAge=age)
        row = dict(camera=None, other=dict(level=dict(stage=2), rng=0, timing={}),
                   player=dict(state=dict(alive=True, player=controller), animation=None,
                               health=0, position=[0, 0]))
        observed = scene.measurements(game, data, row)
        if game == 'x2':
            sample = dict(stage=2, state=state, substate=sub, health=0, x=0, y=0, vx=0, vy=0)
            csv_fields = player.measurements(sample, row, ready=False)
            if observed.get('controllerFamily') != csv_fields.get('controllerFamily'):
                raise AssertionError('Scene and player-only readers disagree about the same X2 dispatcher')
        return observed

    def test_gap_first_kick_uses_the_live_controller_before_the_state_name_changes(self):
        # Two independent existing fixtures. Read only the engine state and kick
        # age from the control CSV. Native state/substate come from the wall trace.
        directory = ROOT / 'XSharp.Tests/Fixtures/X2'
        trace = json.loads((directory / 'gap-first-wall-slide.json').read_text(encoding='utf-8-sig'))['trace']
        with (directory / 'player-animation-control-gap.csv').open(encoding='utf-8-sig', newline='') as stream:
            controls = {int(row['frame']): row for row in csv.DictReader(stream) if 122 <= int(row['frame']) <= 138}
        names = {6: 'GOING_UP', 12: 'WALL_SLIDE', 13: 'WALL_JUMP'}
        metrics = {name: dict(equal=0, different=0, unavailable=0)
                   for name in ('controllerFamily', 'rawStateFamily')}
        for sample in trace:
            frame = sample['frame']
            if frame in controls:
                control = controls[frame]
                age = int(control['wall_age'])
                self.assertEqual(age > 0, control['wall_jump'] == '1')
                observed = self.observe(sample['state'], sample['substate'], names[int(control['after'])], age)
                scene.score(metrics, frame, observed)
        self.assertEqual(metrics['controllerFamily']['equal'], 17)
        self.assertEqual(metrics['rawStateFamily']['different'], 2)
        self.assertEqual(metrics['rawStateFamily']['firstDifference']['frame'], 125)

    def test_expected_state_does_not_choose_the_managed_dispatch_or_supply_an_image(self):
        for age in (1, 2):
            result = self.observe(0x12, 2, 'WALL_SLIDE', age)
            self.assertEqual(result['controllerFamily'], (('WALL_SLIDE',), 'WALL_JUMP'))
            self.assertEqual(result['rawStateFamily'], (('WALL_SLIDE',), 'WALL_SLIDE'))
            self.assertIsNone(result['image'][1])
            self.assertIsNone(result['imageTimer'][1])
            # Catfish (neons to heart tank) 49..50. The player still reports
            # WALL_SLIDE, but the dispatched kick is already 10/00 then 10/02.
            x3 = self.observe(0x10, 2 * (age - 1), 'WALL_SLIDE', age, 'x3')
            self.assertEqual(x3['controllerFamily'], (('WALL_JUMP',), 'WALL_JUMP'))
            self.assertEqual(x3['rawStateFamily'], (('WALL_JUMP',), 'WALL_SLIDE'))
            # The expected dispatcher must not influence the managed result.
            other = self.observe(0x12, 2, 'WALL_SLIDE', age, 'x3')
            self.assertEqual(other['controllerFamily'], (('WALL_SLIDE',), 'WALL_JUMP'))
            self.assertEqual(other['rawStateFamily'], (('WALL_SLIDE',), 'WALL_SLIDE'))
        for age in (0, 3, 14):
            self.assertEqual(self.observe(0x10, 2, 'WALL_SLIDE', age)['controllerFamily'][1], 'WALL_SLIDE')
        for age in (True, -1, '1'):
            with self.assertRaises(ValueError):
                self.observe(0x10, 0, 'WALL_SLIDE', age)

    def test_x2_landing_ladders_and_teleport_share_the_reviewed_player_families(self):
        for state, sub, name in ((0x0A, 2, 'LAND'), (0x24, 0, 'PRE_LADDER_CLIMB'),
                                 (0x26, 2, 'TOP_LADDER_CLIMB'), (0x28, 2, 'TOP_LADDER_DESCEND'),
                                 (0x2A, 0, 'LADDER'), (0x22, 0, 'SPAWN'), (0x22, 4, 'SPAWN_END')):
            self.assertEqual(self.observe(state, sub, name, 0)['controllerFamily'], ((name,), name))
        self.assertNotIn('controllerFamily', self.observe(0x22, 6, 'SPAWN_END', 0))
        self.assertNotIn('controllerFamily', self.observe(0x2A, 0, 'LADDER', 0, 'x3'))
