"""X3 movement and saved motion stay separate from the active item dispatcher."""
import unittest

import compare_movie_scene as scene
from test_movie_scene_controller_x3 import heart, player, recovery


def saved(actor, row, state=0x18, step=0):
    return scene.x3_controller_fields(state, step, actor, row).get('x3SavedControllerFamily')


class SavedMovement(unittest.TestCase):
    def test_teleport_request_motion_and_contact_end_have_separate_families(self):
        for step, expected in ((0, 'SPAWN'), (2, 'SPAWN'), (4, 'SPAWN_END')):
            actor = player() | dict(controllerName=expected)
            fields = scene.x3_controller_fields(0x22, step, actor)
            self.assertEqual(((expected,), expected), fields['controllerFamily'])
            self.assertEqual(((expected,), expected), fields['rawStateFamily'])
            self.assertNotIn('x3SavedControllerFamily', fields)
        for step in (1, 3, 5, 6):
            self.assertEqual({}, scene.x3_controller_fields(0x22, step, player()))

    def test_both_items_keep_the_saved_movement_through_release(self):
        for active in (True, False):
            actor = player(hold=True)
            row = heart(release=not active)
            self.assertEqual((('FALL',), 'FALL'), saved(actor, row))
            actor['controllerName'] = 'WALK'
            self.assertEqual((('FALL',), 'WALK'), saved(actor, row))
            row = recovery(release=not active, remaining=2 if active else 0)
            actor['x3Dispatch'].update(heartHold=False, healthHold=True)
            self.assertEqual((('WALK',), 'WALK'), saved(actor, row))
            row[0xA42] = 0x94
            if not active:
                row[0xA7B] = 0x94
            self.assertEqual((('PRE_DASH', 'DASH'), 'WALK'), saved(actor, row))
            self.assertNotIn('rawStateFamily', scene.x3_controller_fields(0x18, 0, actor, row))

    def test_a_stale_saved_action_or_unknown_owner_stays_unavailable(self):
        actor = player(hold=True)
        for state, step in ((8, 2), (0x18, 2), (0x1E, 4), (0x54, 1), (0x4E, 0)):
            self.assertIsNone(saved(actor, heart(), state, step))
        self.assertIsNone(saved(actor, None))
        self.assertEqual((('FALL',), None), saved(player(), heart()))
        self.assertEqual((('FALL',), None), saved(dict(controllerName='FALL'), heart()))
        wrong_owner = player()
        wrong_owner['x3Dispatch']['healthHold'] = True
        fields = scene.x3_controller_fields(0x18, 0, wrong_owner, heart())
        self.assertEqual((('HEART_HOLD',), 'HEALTH_HOLD'), fields['controllerFamily'])
        self.assertEqual((('FALL',), None), fields['x3SavedControllerFamily'])
        missing = player(hold=True)
        del missing['controllerName']
        self.assertEqual((('FALL',), None), saved(missing, heart()))
        for changed in (0x18, 0x54, 0x7F):
            row = heart()
            row[0xA42] = changed
            self.assertIsNone(saved(actor, row))
        row = heart()
        row[0x1548:0x1578] = row[0x1518:0x1548]
        self.assertIsNone(saved(actor, row))

    def test_score_observes_the_retained_state_and_keeps_failures(self):
        key = 'x3SavedControllerFamily'
        counts = {key: dict(equal=0, different=0, unavailable=0)}
        for n, value in enumerate(('DASH', 'PRE_DASH', 'JUMP', None)):
            scene.score(counts, n, {key: (('PRE_DASH', 'DASH'), value)})
        self.assertEqual((2, 1, 1), tuple(counts[key][k] for k in ('equal', 'different', 'unavailable')))
        self.assertEqual(2, counts[key]['firstDifference']['frame'])
