"""X1 door and victory dispatch, including older partial exports."""
import unittest

from compare_movie_scene import x1_controller_fields


def controlled(action, step, scripted, raw='STAND'):
    return x1_controller_fields(action, step, {'controllerName': raw, 'x1': {'scripted': scripted}})


class ScriptActionTests(unittest.TestCase):
    def test_old_and_partial_exports_cannot_be_classified_by_pose_or_movement(self):
        for action, step, movement in ((28, 2, 'DASH'), (30, 4, 'STAND'), (26, 4, 'WALK'), (24, 0, 'TELEPORTING')):
            self.assertEqual(x1_controller_fields(action, step, {'controllerName': movement}), {})
            self.assertEqual(controlled(action, step, None, movement), {})
            self.assertEqual(controlled(action, step, {'step': step}, movement), {})
            self.assertEqual(controlled(action, step, {'action': action}, movement), {})

    def test_script_owner_does_not_replace_the_exposed_movement_state(self):
        for action, step, label in ((28, 2, 'DOOR_SCROLL'), (30, 0, 'WAIT_REQUEST'),
                                    (30, 2, 'WAIT_AIR'), (30, 4, 'WAIT_GROUND'), (26, 0, 'EXIT_REQUEST'),
                                    (26, 4, 'EXIT_WALK'), (26, 6, 'EXIT_CENTERED'), (26, 8, 'EXIT_WAIT'),
                                    (26, 10, 'EXIT_POSE'), (26, 12, 'EXIT_DEPART'), (26, 14, 'EXIT_RISE'),
                                    (24, 0, 'EXIT_GONE')):
            with self.subTest(label=label):
                actual = controlled(action, step, {'action': action, 'step': step})
                self.assertEqual(actual, {'controllerFamily': ((label,), label)})

    def test_action_and_substate_mismatches_survive_even_when_movement_matches(self):
        for a, s, actual in ((30, 2, 'WAIT_AIR'), (26, 8, 'EXIT_WAIT')):
            fields = controlled(30, 4, {'action': a, 'step': s})
            self.assertEqual((('WAIT_GROUND',), actual), fields['controllerFamily'])
        fields = controlled(4, 2, {'action': 28, 'step': 2}, 'WALK')
        self.assertEqual((('WALK',), 'DOOR_SCROLL'), fields['controllerFamily'])
        self.assertEqual((('WALK',), 'WALK'), fields['rawStateFamily'])
        self.assertEqual(controlled(28, 0, {'action': 28, 'step': 2}), {})


if __name__ == '__main__':
    unittest.main()
