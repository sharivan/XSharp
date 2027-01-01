"""X3 controller ownership from native actions and independently observed dispatchers."""
import csv
from hashlib import sha256
import json
import os
from pathlib import Path
import unittest
from unittest.mock import patch

import compare_movie_scene as scene


FIXTURES = Path(__file__).resolve().parents[2] / 'docs/parity/x23-movies'


def health_visits():
    with (FIXTURES / 'health-recovery.csv').open(encoding='utf-8') as source:
        previous = 0
        for row in csv.DictReader(source):
            if previous:
                yield {k: int(v) for k, v in row.items()}
            previous = int(row['gate'])


def player(phase='Inactive', upward=False, hold=False):
    return dict(controllerName='FALL', arm=dict(active=False, air=False, second=False),
                x3Dispatch=dict(heartHold=hold, dashPhase=phase, upward=upward, dashGame='X3'))


def compare(state, step, actor, memory=None):
    return scene.x3_controller_fields(state, step, actor, memory).get('controllerFamily')


def heart(release=False, slot=0x1518):
    data = bytearray(scene.SIZE)
    data[0x0A42] = 8
    data[0x1FD4] = data[slot+11] = 0x10
    data[slot+10] = 0x0B
    if release:
        data[slot:slot+4] = bytes([1, 4, 6, 6])
        data[0x0A7B] = 0x88
    else:
        data[slot:slot+4] = bytes([0x81, 2, 6, 2])
        data[0x1F25:0x1F2C] = bytes([1]) * 7
        data[0x1F4F] = 6
        data[0x0A46] = 1
    return data


def recovery(slot=0x1518, *, step=2, remaining=2, hp=19, release=False):
    data = bytearray(scene.SIZE)
    data[0x0A42] = 4
    data[0x09FF], data[0x1FD2] = hp | 0x80, 22
    data[slot+10:slot+12] = bytes([2, 1])  # $00:F4D7, small HP
    data[slot+38:slot+40] = bytes([4, remaining])
    if release:
        data[slot:slot+4] = bytes([1, 4, 6, 4])
        data[0x0A7B] = 0x84
    else:
        data[slot:slot+4] = bytes([0x81, 2, 6, step])
        data[0x1F25:0x1F2C] = bytes([1]) * 7
        data[0x1F4F] = 0x7F
        data[0x0A46] = 1
    return data


class X3DispatchTests(unittest.TestCase):
    def test_health_contact_wait_award_and_queued_release_require_the_health_dispatcher(self):
        actor = player()
        actor['x3Dispatch']['healthHold'] = False
        contact = recovery()
        contact[0x0A7B] = 0x98
        self.assertEqual(compare(8, 2, actor, contact), (('FALL',), 'FALL'))
        self.assertIsNone(compare(0x18, 0, actor, contact))
        actor['x3Dispatch']['healthHold'] = True
        for slot in (0x1518, 0x17E8):
            for data in (recovery(slot), recovery(slot, remaining=1, hp=20),
                         recovery(slot, step=4, remaining=0, hp=21),
                         recovery(slot, step=4, remaining=1, hp=0),
                         recovery(slot, remaining=0, hp=21, release=True)):
                self.assertEqual(compare(0x18, 0, actor, data), (('HEALTH_HOLD',), 'HEALTH_HOLD'))
                self.assertIsNone(compare(0x18, 2, actor, data))
            large = recovery(slot, step=4, remaining=7, hp=22)
            large[slot+11] = 0x80  # Placed large recovery, early HP cap.
            self.assertEqual(compare(0x18, 0, actor, large), (('HEALTH_HOLD',), 'HEALTH_HOLD'))
        self.assertEqual(compare(8, 2, actor), (('FALL',), 'HEALTH_HOLD'))
        self.assertEqual(compare(0x18, 0, actor, heart()), (('HEART_HOLD',), 'HEALTH_HOLD'))
        actor['x3Dispatch']['healthHold'] = False
        self.assertEqual(compare(0x18, 0, actor, recovery()), (('HEALTH_HOLD',), 'FALL'))
        self.assertEqual(compare(0x18, 0, player(), recovery()), (('HEALTH_HOLD',), None))
        old = dict(controllerName='HEALTH_HOLD', freezed=True)
        self.assertEqual(compare(0x18, 0, old, recovery()), (('HEALTH_HOLD',), None))

    def test_health_owner_rejects_ammo_stale_and_conflicting_items_and_invalid_timing(self):
        for release, corruptions in (
                (False, ((0x1518, 1), (0x1519, 4), (0x151A, 4), (0x151B, 6),
                         (0x1522, 1), (0x153E, 0), (0x153E, 5), (0x153F, 3), (0x153F, 0),
                         (0x1F4F, 6), (0x1F2B, 0), (0x0A46, 0), (0x0A7B, 0x98))),
                (True, ((0x1518, 0x81), (0x1519, 2), (0x151B, 2), (0x1522, 1),
                        (0x0A7B, 0), (0x0A42, 6), (0x0A46, 1), (0x1F25, 1), (0x1F4F, 0x7F)))):
            base = recovery(release=release, remaining=0 if release else 2)
            for offset, value in corruptions:
                damaged = base.copy()
                damaged[offset] = value
                with self.subTest(release=release, offset=hex(offset), value=value):
                    self.assertIsNone(compare(0x18, 0, player(), damaged))
            base[0x1548:0x1578] = base[0x1518:0x1548]
            self.assertIsNone(compare(0x18, 0, player(), base))
        ambiguous = recovery()
        ambiguous[0x1548:0x1578] = ambiguous[0x1518:0x1548]
        ambiguous[0x1548+10] = 1  # The ammo handler also uses latch $7F.
        self.assertIsNone(compare(0x18, 0, player(), ambiguous))
        for value in (None, 0, 'True', True):
            actor = player(hold=True)
            actor['x3Dispatch']['healthHold'] = value
            with self.assertRaises(ValueError):
                compare(0x18, 0, actor, recovery())

    def test_health_owner_requires_a_possible_countdown_and_budget(self):
        # Zero HP selects step 4 before any decrement. A due award
        # resets the interval and spends at least one point of the budget.
        for invalid in (recovery(hp=0), recovery(step=4, hp=22), recovery(step=4, hp=20, remaining=1)):
            self.assertIsNone(compare(0x18, 0, player(), invalid))
        for hp, remaining in ((21, 0), (22, 1)):
            invalid = recovery(step=4, hp=hp, remaining=remaining)
            invalid[0x153E] = 3
            self.assertIsNone(compare(0x18, 0, player(), invalid))
        death = recovery(step=4, hp=0)
        death[0x153E] = 1
        self.assertEqual(compare(0x18, 0, player(), death), (('HEALTH_HOLD',), None))

    def test_synthetic_owner_covers_the_five_published_hp_windows(self):
        visits = list(health_visits())
        self.assertEqual(37, len(visits))
        self.assertEqual({349, 763, 3962, 4035, 4363}, {r['start'] for r in visits})
        actor = player('Dash', upward=True)
        actor['arm'].update(active=True, air=True)
        actor['x3Dispatch']['healthHold'] = True
        for row in visits:
            with self.subTest(frame=row['frame']):
                remaining, hp = row['remaining'], row['hp']
                due = not remaining or hp == row['capacity']
                data = recovery(step=4 if due else 2, remaining=remaining, hp=hp, release=not row['gate'])
                data[0x1523] = int(remaining <= 2)
                data[0x153E] = 4 if due else 4 - ((row['frame'] - row['start']) % 4)
                self.assertEqual(compare(0x18, 0, actor, data), (('HEALTH_HOLD',), 'HEALTH_HOLD'))

    @unittest.skipUnless(os.environ.get('XSHARP_TEST_X3_CAPTURES'), 'private X3 captures')
    def test_original_health_owner_across_the_five_published_hp_windows(self):
        name = 'Frost Shield'
        manifest = json.loads((FIXTURES / 'movies.json').read_text(encoding='utf-8'))
        entry = next(m for m in manifest if m['movie'] == name + '.bk2')
        data = memoryview((Path(os.environ['XSHARP_TEST_X3_CAPTURES']) / name / 'scene-memory.bin').read_bytes())
        self.assertEqual(entry['scene_sha256'], sha256(data).hexdigest().upper())
        self.assertEqual((entry['inputs'] + 1) * scene.SIZE, len(data))
        for row in health_visits():
            frame = row['frame']
            ram = data[frame * scene.SIZE:(frame + 1) * scene.SIZE]
            with self.subTest(frame=frame):
                self.assertEqual((row['hp'], row['remaining'], row['gate']), (ram[0x9FF] & 127, ram[0x153F], ram[0x1F25]))
                self.assertEqual(compare(ram[0x9DA], ram[0x9DB], player(), ram), (('HEALTH_HOLD',), None))

    def test_full_x3_measurement_path_adds_only_the_effective_action(self):
        data = bytearray(scene.SIZE)
        data[0x9D9:0x9DC] = bytes([2, 0x54, 1])
        actor = dict(state=dict(alive=True, player=player('Dash')), position=[0, 0], health=0)
        row = dict(camera=None, player=actor, other=dict(rng=0, level=dict(stage=0)))
        with patch.object(scene.movie_scene_globals, 'measurements', return_value={}), \
                patch.object(scene, 'managed_pose', return_value=(None, None)):
            result = scene.measurements('x3', data, row)
            self.assertEqual(result.get('controllerFamily'), (('AIR_DASH',), 'AIR_DASH'))
            self.assertNotIn('rawStateFamily', result)
            self.assertNotIn('controllerFamily', scene.measurements('x2', data, row))
            data[0x9D9] = 0
            self.assertNotIn('controllerFamily', scene.measurements('x3', data, row))

    def test_horizontal_upward_and_both_recovery_handlers_are_distinct(self):
        actions = ((0x54, 'Dash', False, 'AIR_DASH'), (0x56, 'Recovery', False, 'AIR_DASH_RECOVERY'),
                   (0x68, 'Dash', True, 'UPWARD_DASH'), (0x6A, 'Recovery', True, 'UPWARD_DASH_RECOVERY'))
        for action, phase, upward, name in actions:
            for step in (0, 1):
                with self.subTest(action=action, step=step):
                    actor = player(phase, upward)
                    self.assertEqual(compare(action, step, actor), ((name,), name))
                    for other, mode, axis, expected in actions:
                        if other != action:
                            self.assertEqual(compare(action, step, player(mode, axis)), ((name,), expected))
            self.assertIsNone(compare(action, 2, player(phase, upward)))
        for action in (0x52, 0x55, 0x58, 0x66, 0x69, 0x6C):
            self.assertIsNone(compare(action, 0, player('Dash')))

    def test_legacy_clocks_and_poses_cannot_stand_in_for_dash_or_the_heart_owner(self):
        old = dict(controllerName='FALL', dashImage=46, armorImage=28, x3DashTicks=1, freezed=True)
        for state, name in ((0x54, 'AIR_DASH'), (0x56, 'AIR_DASH_RECOVERY'), (0x68, 'UPWARD_DASH'),
                            (0x6A, 'UPWARD_DASH_RECOVERY'), (0x18, 'HEART_HOLD')):
            self.assertEqual(compare(state, 0, old, heart()), ((name,), None))
        self.assertEqual(compare(8, 2, player(upward=True)), (('FALL',), 'FALL'))
        self.assertEqual(compare(0x54, 1, player()), (('AIR_DASH',), 'FALL'))
        actor = player('Dash')
        actor['x3Dispatch']['dashGame'] = 'X2'
        self.assertEqual(compare(0x54, 1, actor), (('AIR_DASH',), None))

    def test_first_and_second_air_shots_require_an_active_air_controller(self):
        for action, second, name in ((0x4E, False, 'AIR_ARM_FIRST'), (0x50, True, 'AIR_ARM_SECOND')):
            actor = dict(controllerName='FALL', arm=dict(active=True, air=True, second=second))
            for step in (0, 2):
                self.assertEqual(compare(action, step, actor), ((name,), name))
            self.assertEqual(compare(action, 0, dict(controllerName='FALL')), ((name,), None))
            for change in (dict(active=False), dict(air=False), dict(second=not second)):
                changed = dict(actor, arm={**actor['arm'], **change})
                expected, actual = compare(action, 0, changed)
                self.assertEqual(expected, (name,))
                self.assertNotIn(actual, expected)
            for step in (1, 3, 4):
                self.assertIsNone(compare(action, step, actor))
        for state in (0x49, 0x4D, 0x4F, 0x52):
            self.assertIsNone(compare(state, 0, actor))

    def test_ground_arm_ownership_needs_the_active_shot_and_matching_phase(self):
        for state, second, name in ((0x4A, False, 'GROUND_ARM_FIRST'), (0x4C, True, 'GROUND_ARM_SECOND')):
            actor = dict(controllerName='STAND', arm=dict(active=True, air=False, second=second))
            for step in (0, 2):
                self.assertEqual(compare(state, step, actor), ((name,), name))
                self.assertNotIn('rawStateFamily', scene.x3_controller_fields(state, step, actor))
                self.assertEqual(compare(state, step, dict(controllerName=name)), ((name,), None))
                for change in (dict(active=False), dict(air=True), dict(second=not second)):
                    wrong = dict(actor, arm={**actor['arm'], **change})
                    self.assertNotEqual(compare(state, step, wrong)[1], name)
            for step in (1, 3, 4):
                self.assertIsNone(compare(state, step, actor))
            self.assertEqual(compare(0, 0, actor), (('STAND',), name))

    @unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X3'), 'Requires X3 USA')
    def test_both_ground_arm_dispatches_keep_the_marker_on_the_idle_request(self):
        import annotated_routines as asm
        from test_x3_arm_exit import D, launch, tick
        image = asm.load_game('X3')
        for state, address, visits, marker in ((0x4A, 0x0493FC, 17, 85), (0x4C, 0x049481, 28, 90)):
            cpu = launch(image)
            cpu.put(D + 2, state)
            actor = dict(controllerName='STAND', arm=dict(active=True, air=False, second=state == 0x4C))
            for n in range(visits):
                action, step = cpu.byte(D + 2), cpu.byte(D + 3)
                self.assertEqual((action, step), (state, 2 if n else 0))
                expected, actual = compare(action, step, actor)
                self.assertIn(actual, expected)
                player_trace, _ = tick(cpu, n)
                self.assertIn(address, player_trace)
            self.assertEqual((cpu.byte(D + 2), cpu.byte(D + 3), cpu.byte(D + 23) & 127), (0, 0, marker))
            actor['arm']['active'] = False
            self.assertEqual(compare(0, 0, actor), (('STAND',), 'STAND'))

    def test_hold_needs_the_owning_tank_and_a_matching_native_phase(self):
        actor = player(hold=True)
        for slot in (0x1518, 0x17E8):
            for step in (2, 4, 6):
                data = heart(slot=slot)
                data[slot+3] = step
                self.assertEqual(compare(0x18, 0, actor, data), (('HEART_HOLD',), 'HEART_HOLD'))
        self.assertEqual(compare(0x18, 0, player(), heart()), (('HEART_HOLD',), 'FALL'))
        self.assertIsNone(compare(0x18, 0, actor))
        self.assertIsNone(compare(0x18, 2, actor, heart()))
        for offset, value in ((0x1518, 1), (0x1519, 4), (0x151A, 4), (0x151B, 0), (0x1522, 6),
                              (0x1523, 0), (0x1FD4, 8), (0x1F4F, 0), (0x1F2B, 0), (0x0A46, 0), (0x0A7B, 0x98)):
            data = heart()
            data[offset] = value
            with self.subTest(offset=offset):
                self.assertIsNone(compare(0x18, 0, actor, data))
        duplicate = heart()
        duplicate[0x1548:0x1578] = duplicate[0x1518:0x1548]
        self.assertIsNone(compare(0x18, 0, actor, duplicate))

    def test_contact_precedes_the_hold_and_release_still_has_the_old_action(self):
        contact = heart()
        contact[0x0A7B] = 0x98
        self.assertEqual(compare(8, 2, player(), contact), (('FALL',), 'FALL'))
        data = heart(release=True)
        self.assertEqual(compare(0x18, 0, player(hold=True), data), (('HEART_HOLD',), 'HEART_HOLD'))
        # $04:D10A may save all eight bits of an already pending request.
        queued = data.copy()
        queued[0x0A42] = 0x88
        self.assertEqual(compare(0x18, 0, player(hold=True), queued), (('HEART_HOLD',), 'HEART_HOLD'))
        for offset, value in ((0x1518, 0x81), (0x1519, 2), (0x151B, 4), (0x0A7B, 0),
                              (0x0A42, 6), (0x0A46, 1), (0x1F25, 1), (0x1F4F, 6)):
            damaged = data.copy()
            damaged[offset] = value
            with self.subTest(offset=offset):
                self.assertIsNone(compare(0x18, 0, player(hold=True), damaged))

    def test_managed_priority_is_independent_of_the_expected_action_and_keeps_raw_state(self):
        actor = player('Dash', upward=True)
        actual = scene.x3_controller_fields(8, 2, actor)
        self.assertEqual(actual['rawStateFamily'], (('FALL',), 'FALL'))
        self.assertEqual(actual['controllerFamily'], (('FALL',), 'UPWARD_DASH'))
        actor['arm'].update(active=True, air=False, second=True)
        self.assertEqual(compare(0x68, 1, actor), (('UPWARD_DASH',), 'GROUND_ARM_SECOND'))
        actor['arm']['air'] = True
        self.assertEqual(compare(0x68, 1, actor), (('UPWARD_DASH',), 'AIR_ARM_SECOND'))
        actor['x3Dispatch']['heartHold'] = True
        self.assertEqual(compare(0x50, 2, actor), (('AIR_ARM_SECOND',), 'HEART_HOLD'))
        self.assertEqual(scene.x3_controller_fields(0x10, 0, dict(controllerName='WALL_SLIDE', wallJumpAge=1)),
                         scene.controller_fields(scene.X3[0x10], dict(controllerName='WALL_SLIDE', wallJumpAge=1)))
        self.assertNotIn(0x68, scene.X2)
        self.assertNotIn(0x54, scene.X1)

    def test_partial_or_untyped_observations_do_not_identify_an_action(self):
        broken = player('Dash')
        del broken['x3Dispatch']['upward']
        with self.assertRaises(ValueError):
            compare(0x54, 1, broken)
        for field, value in (('upward', 1), ('heartHold', 0), ('dashPhase', 'Unknown')):
            actor = player('Dash')
            actor['x3Dispatch'][field] = value
            with self.subTest(field=field), self.assertRaises(ValueError):
                compare(0x54, 1, actor)
        actor = player()
        actor['arm'].update(active=True, air=True, second=0)
        with self.assertRaises(ValueError):
            compare(0x4E, 2, actor)


if __name__ == '__main__':
    unittest.main()
