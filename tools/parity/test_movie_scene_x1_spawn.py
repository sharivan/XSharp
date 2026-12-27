"""Synthetic X1 player dispatch, beam and touchdown observations."""
import unittest

import compare_movie_scene as scene
import test_compare_movie_scene as comparison


class X1PlayerDispatchTests(unittest.TestCase):
    def setUp(self):
        self.case = comparison.SceneComparisonTests()
        self.addCleanup(self.case.doCleanups)
        self.case.setUp()

    def sample(self, frame, native, dispatched):
        self.case.samples[frame * scene.SIZE + 0xBA9] = native
        row = self.case.rows[frame]
        row['other']['timing']['dispatched'] = dispatched
        row['player']['state'].update(invincible=False, direction=1)
        row['player']['timers'] = dict(invincibility=0)
        return row

    def compare(self):
        self.case.write()
        return self.case.compare()['metrics']

    def test_ready_including_zero_keeps_the_live_placeholder_out_of_player_scores(self):
        for frame, ready in enumerate((1, 0, -1)):
            row = self.sample(frame, 0 if ready >= 0 else 2, ready < 0)
            row['other']['timing']['ready'] = ready
            row['player']['visible'] = True
        metrics = self.compare()
        self.assertEqual(dict(equal=3, different=0, unavailable=0, bothInactive=2, bothActive=1),
                         metrics['x1PlayerActive'])
        for field in ('position', 'velocity', 'health', 'controllerFamily', 'rawStateFamily', 'image',
                      'imageTimer', 'motionCameraHealthRng', 'invincibilityTimer', 'x1Facing'):
            self.assertEqual(dict(equal=1, different=0, unavailable=2, firstUnavailable=0), metrics[field], field)
        for field in ('camera', 'rng', 'stage', 'checkpoint'):
            self.assertEqual(3, metrics[field]['equal'])

    def test_one_sided_dispatch_never_compares_the_placeholders_matching_coordinates(self):
        self.sample(0, 2, False)
        self.sample(1, 0, True)
        self.sample(2, 2, True)['player'] = None
        metrics = self.compare()
        self.assertEqual(dict(equal=0, different=3, unavailable=0, nativeOnly=2, managedOnly=1,
                              firstDifference=dict(frame=0, native=True, managed=False)), metrics['x1PlayerActive'])
        for field in ('position', 'motionCameraHealthRng', 'image', 'invincibilityTimer', 'x1Facing'):
            self.assertEqual(3, metrics[field]['unavailable'], field)

    def test_no_actor_in_either_trace_is_an_inactive_pair_only(self):
        self.sample(0, 0, True)['player'] = None
        self.sample(1, 0, True)['player']['state']['alive'] = False
        self.sample(2, 2, True)['player']['state']['alive'] = False
        metrics = self.compare()
        self.assertEqual(2, metrics['x1PlayerActive']['bothInactive'])
        self.assertEqual(1, metrics['x1PlayerActive']['nativeOnly'])
        self.assertEqual(3, metrics['position']['unavailable'])

    def test_legacy_trace_and_unknown_native_phase_do_not_establish_dispatch(self):
        self.case.rows[0]['other']['timing']['ready'] = -1
        self.sample(1, 1, False)
        self.sample(2, 1, True)
        metrics = self.compare()
        self.assertEqual(3, metrics['x1PlayerActive']['unavailable'])
        self.assertEqual(1, metrics['position']['equal'])  # Existing legacy observation survives.

    def test_actual_touchdown_mismatch_survives_even_with_matching_controller(self):
        for frame in range(3):
            row = self.sample(frame, 2, True)
            offset = frame * scene.SIZE + 0xBA8
            self.case.samples[offset+2:offset+4] = bytes((0x22, 4))
            self.case.samples[offset+0x17] = (61, 61, 66)[frame]
            self.case.samples[offset+0x13] = (2, 1, 1)[frame]
            row['player']['state']['player'].update(controllerName='SPAWN_END', stand=None)
            row['player']['animation'] = dict(sequence='SpawnEnd', frame=frame+2, cell=frame+2, timer=1)
        metrics = self.compare()
        self.assertEqual(3, metrics['controllerFamily']['equal'])
        self.assertEqual(2, metrics['image']['different'])
        self.assertEqual(dict(frame=1, native=61, managed=66), metrics['image']['firstDifference'])
        self.assertEqual(dict(frame=0, native=2, managed=1), metrics['imageTimer']['firstDifference'])

    def test_non_boolean_dispatch_is_invalid_even_during_ready(self):
        for invalid in (None, 0, 1, 'false'):
            with self.subTest(value=invalid), self.assertRaises(ValueError):
                self.sample(0, 0, invalid)
                self.compare()


class X1SpawnPoseTests(unittest.TestCase):
    @staticmethod
    def pose(sequence, frame, cell, timer, *, controller='SPAWN_END', game='x1', **extra):
        x = dict(controllerName=controller, **extra)
        return scene.managed_pose(dict(state=dict(player=x), animation=dict(
            sequence=sequence, frame=frame, cell=cell, timer=timer)), game)

    def test_only_reviewed_teleport_substates_identify_the_controller(self):
        for substate, name in ((0, 'SPAWN'), (2, 'SPAWN'), (4, 'SPAWN_END')):
            values = scene.x1_controller_fields(0x22, substate, dict(controllerName='STAND'))
            for field in ('controllerFamily', 'rawStateFamily'):
                self.assertEqual(((name,), 'STAND'), values[field])
        self.assertFalse(scene.x1_controller_fields(0x22, 6, dict(controllerName='SPAWN_END')))

    def test_static_beam_has_no_native_countdown_in_the_legacy_atlas(self):
        self.assertEqual((60, None), self.pose('Spawn', 0, 0, 1, controller='SPAWN'))

    def test_touchdown_uses_the_actual_cell_and_sheet_clock_without_a_frame_shift(self):
        for frame, (cell, image, timer) in enumerate(zip(
                (2, 2, 3, 4, 5, 6, 7, 7, 7), (61, 61, 66, 65, 64, 63, 62, 62, 62),
                (2, 1, 1, 1, 1, 1, 3, 2, 1)), 1):
            self.assertEqual((image, timer), self.pose('SpawnEnd', frame, cell, timer))
        self.assertEqual((61, None), self.pose('SpawnEnd', 2, 2, None))
        self.assertEqual((66, 2), self.pose('SpawnEnd', 3, 3, 2))

    def test_unknown_sheets_and_conflicting_atlas_cells_cannot_establish_a_pose(self):
        for frame, cell in ((True, 2), (0, 1), (1, False), (3, 2), (7, None), (10, 7)):
            self.assertEqual((None, None), self.pose('SpawnEnd', frame, cell, 1))
        self.assertEqual((None, None), self.pose('Spawn', 0, 0, 1))
        self.assertEqual((None, None), self.pose('Spawn', 1, 0, 1, controller='SPAWN'))
        self.assertEqual((None, None), self.pose('SpawnEnd', 3, 3, 1, controller='STAND'))
        for game in ('x2', 'x3'):
            self.assertEqual((None, None), self.pose('SpawnEnd', 3, 3, 1, game=game))

    def test_invalid_sheet_timers_cannot_impersonate_a_native_hold(self):
        for timer in (True, 0, 255, '1'):
            with self.subTest(timer=timer), self.assertRaises(ValueError):
                self.pose('SpawnEnd', 9, 7, timer)

    def test_explicit_rendered_pose_takes_priority_over_the_running_sheet(self):
        beam = dict(image=60, ticks=255, sequence='Spawn', index=0, cursor=0xA345)
        self.assertEqual((60, 255), self.pose('Spawn', 0, 0, 1, controller='SPAWN', landing=beam))
        for index, (image, ticks) in enumerate(zip((61, 61, 66, 65, 64, 63, 62, 62),
                                                   (2, 1, 1, 1, 1, 1, 1, 255)), 1):
            landing = dict(image=image, ticks=ticks, sequence='SpawnEnd', index=index)
            self.assertEqual((image, ticks), self.pose('SpawnEnd', index+1, min(index+1, 7), 1, landing=landing))

    def test_declared_image_without_a_confirming_rendered_cell_cannot_score_a_match(self):
        override = dict(image=61, ticks=2, sequence='SpawnEnd', index=1)
        for change in (dict(index=3), dict(sequence='Stand'), dict(index=True), dict(index=None)):
            with self.subTest(change=change):
                self.assertEqual((None, None), self.pose('SpawnEnd', 2, 2, 1, landing=dict(override, **change)))
        for ticks in (True, 0, 256):
            with self.subTest(ticks=ticks), self.assertRaises(ValueError):
                self.pose('SpawnEnd', 2, 2, 1, landing=dict(override, ticks=ticks))


if __name__ == '__main__':
    unittest.main()
