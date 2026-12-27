"""Visible X2 ladder artwork and animation clocks in managed movie rows."""
import unittest

from compare_movie_scene import managed_pose


class X2LadderPoseTests(unittest.TestCase):
    @staticmethod
    def sample(sequence, frame, cell, timer, *, game='x2', marker=None, **extra):
        player = dict(ladderTicks=marker, **extra)
        return managed_pose(dict(state=dict(player=player), animation=dict(
            sequence=sequence, frame=frame, cell=cell, timer=timer)), game)

    def test_movement_tracks_the_actual_atlas_cell_and_countdown(self):
        start = 0
        for cell, duration, image in zip(range(90, 96), (8, 3, 3, 8, 3, 3), (71, 70, 69, 68, 69, 70)):
            for elapsed in range(duration):
                with self.subTest(cell=cell, elapsed=elapsed):
                    self.assertEqual(self.sample('LadderMoving', start + elapsed, cell, duration - elapsed),
                                     (image, duration - elapsed))
            start += duration
        # Deliberately inconsistent clock. The reader must expose the discrepancy.
        self.assertEqual(self.sample('LadderMoving', 0, 90, 2), (71, 2))

    def test_mount_clock_is_independent_of_the_frozen_atlas(self):
        for ticks in (6, 1, 255, None):
            self.assertEqual(self.sample('PreLadderClimbing', 0, 89, 8, marker=ticks), (67, ticks))

    def test_top_cells_reverse_and_controller_marker_outlasts_last_atlas_tick(self):
        for sequence, first, images in (('TopLadderClimbing', 97, (72, 73)),
                                        ('TopLadderDescending', 99, (73, 72))):
            for frame in range(8):
                timer, index = 4 - frame % 4, frame // 4
                self.assertEqual(self.sample(sequence, frame, first + index, timer), (images[index], timer))
            self.assertEqual(self.sample(sequence, 7, first + 1, 1, marker=255), (images[1], 255))

    def test_only_the_reviewed_sheet_and_game_are_mapped(self):
        for game in ('x1', 'x3'):
            self.assertEqual(self.sample('LadderMoving', 0, 90, 8, game=game), (None, None))
        for sequence, frame, cell in (('ShootLadder', 0, 96), ('LadderMoving', 0, None),
                                      ('LadderMoving', 0, 94), ('TopLadderClimbing', 8, 98)):
            self.assertEqual(self.sample(sequence, frame, cell, 8), (None, None))
        self.assertEqual(self.sample('LadderMoving', 0, 90, 8, request=dict(image=27)), (27, None))

    def test_ground_request_retains_the_measured_outgoing_timer(self):
        for sequence, image, ticks in (('Jumping', 0, 41), ('ShootJumping', 50, 2), ('Stand', 5, 1)):
            self.assertEqual(self.sample(sequence, 0, 1, 1, groundRequest=dict(image=image, ticks=ticks)),
                             (image, ticks))

    def test_rendered_request_overrides_the_next_controller_atlas(self):
        for sequence, image, ticks in (('Falling', 71, 4), ('Stand', 73, 255), ('Falling', 25, 3)):
            self.assertEqual(self.sample(sequence, 0, 1, 1, ladderRequest=dict(image=image, ticks=ticks)),
                             (image, ticks))

    def test_old_trace_without_the_top_marker_cannot_supply_the_terminal_clock(self):
        animation = dict(sequence='TopLadderDescending', frame=7, cell=100, timer=1, animating=False)
        actor = dict(state=dict(player={}), animation=animation)
        self.assertEqual(managed_pose(actor, 'x2'), (72, None))
        animation['animating'] = True
        self.assertEqual(managed_pose(actor, 'x2'), (72, 1))
        # Climb leaves the atlas running on the last frame in both phases.
        animation.update(sequence='TopLadderClimbing', cell=98)
        self.assertEqual(managed_pose(actor, 'x2'), (73, None))
        actor['state']['player']['ladderTicks'] = None
        self.assertEqual(managed_pose(actor, 'x2'), (73, 1))


if __name__ == '__main__':
    unittest.main()
