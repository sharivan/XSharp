"""X1 player clocks and the active dispatcher on the retained Iceless scene."""
import gzip
import unittest

import compare_movie_scene as scene


class X1IcelessMovieTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        path = scene.ROOT / 'docs/parity/iceless/native/scene.bin.gz'
        cls.ram = gzip.decompress(path.read_bytes())

    def slot(self, frame):
        start = 8192 * frame + 0xBA8
        return self.ram[start:start + 128]

    @staticmethod
    def pose(sequence, frame, cell, timer, **player):
        actor = dict(state=dict(player=player), animation=dict(
            sequence=sequence, frame=frame, cell=cell, timer=timer))
        return scene.managed_pose(actor, 'x1')

    def assert_pose(self, index, *args, **kwargs):
        slot = self.slot(index)
        self.assertEqual(self.pose(*args, **kwargs), (slot[0x17], slot[0x13]), index)

    def test_paused_ladder_climb_and_terminal_marker(self):
        for index in range(54):
            self.assert_pose(index, 'LadderMoving', 0, 90, 8, x1=dict(ladderTicks=None))
        for index in range(54, 67):
            frame = min(max(index - 58, 0), 7)
            self.assert_pose(index, 'TopLadderClimbing', frame, 97 + frame // 4, 4 - frame % 4,
                             x1=dict(ladderTicks=255 if index == 66 else None))
        self.assert_pose(67, 'Stand', 1, 8, 79, request=dict(image=73, ticks=255))
        self.assertEqual(self.pose('LadderMoving', 1, 90, 7, x1=dict(ladderTicks=None)), (71, 7))
        self.assertEqual(self.pose('LadderMoving', 1, 91, 7, x1=dict(ladderTicks=None)), (None, None))
        self.assertEqual(self.pose('LadderMoving', 1, 90, 7), (None, None))

    def test_script_countdown_survives_row_changes(self):
        self.assert_pose(73, 'PreWalking', 0, 36, 5, request=dict(image=0, ticks=74))
        for frame in range(1, 5):
            self.assert_pose(73 + frame, 'PreWalking', frame, 36, 5 - frame, x1=dict(preWalkTicks=8 - frame))
        self.assert_pose(78, 'Walking', 1, 38, 2, request=dict(image=81, ticks=4))
        self.assert_pose(81, 'PreDashing', 1, 73, 2, dashImage=54, x1=dict(dashTicks=1))
        self.assert_pose(112, 'Jumping', 1, 59, 2, dashImage=56, x1=dict(dashTicks=1))
        self.assert_pose(123, 'WallSliding', 0, 79, 5, request=dict(image=25, ticks=3))
        self.assert_pose(129, 'WallSliding', 6, 80, 5, wall=dict(image=40, ticks=6))
        self.assert_pose(324, 'Landing', 1, 69, 1, landing=dict(image=28, ticks=2))
        self.assert_pose(327, 'Stand', 1, 8, 79, request=dict(image=29, ticks=3))

    def test_active_dispatcher_and_raw_state_are_separate(self):
        for frame, name in ((0, 'LADDER'), (53, 'TOP_LADDER_CLIMB'), (81, 'PRE_DASH'),
                            (111, 'DASH'), (123, 'WALL_SLIDE'), (318, 'GOING_UP')):
            slot = self.slot(frame)
            observed = scene.x1_controller_fields(slot[2], slot[3], dict(controllerName=name, x1=dict(heartHold=False)))
            self.assertIn(name, observed['controllerFamily'][0])
            self.assertEqual(observed['controllerFamily'], observed['rawStateFamily'])
        for frame, name in ((129, 'WALL_SLIDE'), (151, 'FALL'), (175, 'FALL'), (206, 'FALL')):
            for age in (1, 2):
                slot = self.slot(frame + age - 1)
                observed = scene.x1_controller_fields(slot[2], slot[3], dict(controllerName=name, wallJumpAge=age))
                self.assertEqual(observed['controllerFamily'], (('WALL_JUMP',), 'WALL_JUMP'))
                self.assertEqual(observed['rawStateFamily'], (('WALL_JUMP',), name))
        for frame in range(229, 318):
            slot = self.slot(frame)
            dispatch = self.ram[8192 * frame + 0x1F13:8192 * frame + 0x1F19]
            observed = scene.x1_controller_fields(slot[2], slot[3], dict(controllerName='GOING_UP', x1=dict(heartHold=True)), dispatch)
            self.assertEqual(observed['controllerFamily'], (('HEART_HOLD',), 'HEART_HOLD'))
            self.assertEqual(observed['rawStateFamily'], (('HEART_HOLD',), 'GOING_UP'))

    def test_active_controller_counters_reuse_distinct_saved_bytes(self):
        samples = {
            'x1ActionTimer': [(54, 3), (57, 0), (74, 4), (77, 1), (130, 3), (133, 0),
                              (134, 8), (141, 1), (324, 3), (326, 1)],
            'x1DashTimer': [(81, 31), (111, 1)],
            'x1SlideTimer': [(124, 7), (128, 3)],
            'x1WalkingResume': [(0, 0), (129, 0), (418, 0)],
        }
        for field, cells in samples.items():
            for frame, ticks in cells:
                name = field[2].lower() + field[3:]
                controller = dict(x1=dict(timers={name: ticks}))
                self.assertEqual(scene.x1_timer_fields(self.slot(frame), controller), {field: (ticks, ticks)})
        bad = dict(x1=dict(timers=dict(dashTimer=30)))
        self.assertEqual(scene.x1_timer_fields(self.slot(81), bad), {'x1DashTimer': (31, 30)})
        self.assertEqual(scene.x1_timer_fields(self.slot(81), {}), {})
        self.assertEqual(scene.x1_timer_fields(self.slot(81), dict(x1=dict(timers=dict(actionTimer=None)))), {})
        for value in (False, -1, 256):
            with self.assertRaisesRegex(ValueError, 'timer'):
                scene.x1_timer_fields(self.slot(81), dict(x1=dict(timers=dict(actionTimer=value))))

    def test_held_state_can_be_checked_independently_of_the_active_dispatcher(self):
        controller = dict(controllerName='GOING_UP', x1=dict(heartHold=True))
        for frame in range(229, 318):
            slot = self.slot(frame)
            dispatch = self.ram[8192 * frame + 0x1F13:8192 * frame + 0x1F19]
            observed = scene.x1_controller_fields(slot[2], slot[3], controller, dispatch, slot[0x6A])
            self.assertEqual(observed['x1SavedControllerFamily'], (('JUMP', 'GOING_UP'), 'GOING_UP'))
        observed = scene.x1_controller_fields(6, 2, controller, bytes(6), 6)
        self.assertNotIn('x1SavedControllerFamily', observed)
        observed = scene.x1_controller_fields(0x18, 2, controller, bytes([1]) * 6, 8)
        self.assertEqual(observed['x1SavedControllerFamily'], (('FALL',), 'GOING_UP'))

    def test_kick_substate_is_checked_separately_from_action_and_age(self):
        for frame, step in ((129, 0), (130, 2), (133, 2), (134, 4), (141, 4), (151, 0), (206, 0)):
            slot = self.slot(frame)
            player = dict(controllerName='WALL_JUMP', x1=dict(kickSubstate=step))
            observed = scene.x1_controller_fields(slot[2], slot[3], player)
            self.assertEqual(observed['rawStateFamily'], (('WALL_JUMP',), 'WALL_JUMP'))
            self.assertEqual(observed['x1WallKickSubstate'], (step, step))
        player = dict(controllerName='WALL_JUMP', wallJumpAge=1, x1=dict(kickSubstate=2))
        self.assertEqual(scene.x1_controller_fields(16, 0, player)['x1WallKickSubstate'], (0, 2))
        self.assertNotIn('x1WallKickSubstate', scene.x1_controller_fields(6, 2, player))
        self.assertNotIn('x1WallKickSubstate', scene.x1_controller_fields(16, 0, dict(wallJumpAge=1)))
        for invalid in (True, -1, 256):
            player['x1']['kickSubstate'] = invalid
            with self.assertRaisesRegex(ValueError, 'substate'):
                scene.x1_controller_fields(16, 2, player)

    def test_hold_and_saved_action_can_fail_independently(self):
        dispatch = bytes([1]) * 6
        player = dict(controllerName='HEART_HOLD', x1=dict(heartHold=True, savedControllerName='GOING_UP'))
        observed = scene.x1_controller_fields(0x18, 2, player, dispatch, 6)
        self.assertEqual(observed['rawStateFamily'], (('HEART_HOLD',), 'HEART_HOLD'))
        self.assertEqual(observed['x1SavedControllerFamily'], (('JUMP', 'GOING_UP'), 'GOING_UP'))
        player['x1']['savedControllerName'] = 'FALL'
        wrong = scene.x1_controller_fields(0x18, 2, player, dispatch, 6)
        self.assertEqual(wrong['x1SavedControllerFamily'], (('JUMP', 'GOING_UP'), 'FALL'))
        player['x1']['savedControllerName'] = None
        self.assertIsNone(scene.x1_controller_fields(0x18, 2, player, dispatch, 6)['x1SavedControllerFamily'][1])
        player['controllerName'] = 'GOING_UP'
        player['x1']['savedControllerName'] = 'GOING_UP'
        wrong = scene.x1_controller_fields(0x18, 2, player, dispatch, 6)
        self.assertEqual(wrong['rawStateFamily'], (('HEART_HOLD',), 'GOING_UP'))

    def test_reference_state_does_not_select_the_managed_dispatcher(self):
        dry = scene.x1_controller_fields(0x18, 2, dict(controllerName='GOING_UP', x1=dict(heartHold=False)), bytes([1]) * 6)
        self.assertEqual(dry['controllerFamily'], (('HEART_HOLD',), 'GOING_UP'))
        late = scene.x1_controller_fields(6, 2, dict(controllerName='GOING_UP', x1=dict(heartHold=True)))
        self.assertEqual(late['controllerFamily'][1], 'HEART_HOLD')
        self.assertNotIn('HEART_HOLD', late['controllerFamily'][0])
        self.assertEqual(scene.x1_controller_fields(0x18, 2, dict(controllerName='GOING_UP'), bytes([1]) * 6), {})
        self.assertEqual(scene.x1_controller_fields(0x18, 2, dict(controllerName='GOING_UP', x1=dict(heartHold=True)), bytes(6)), {})
        self.assertEqual(scene.x1_controller_fields(0x18, 4, dict(controllerName='GOING_UP')), {})


if __name__ == '__main__':
    unittest.main()
