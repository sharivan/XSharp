"""Synthetic X1 Intro teardown, loading and menu dispatch tests."""
import unittest

import compare_movie_scene as scene
import test_compare_movie_scene as comparison
from test_x1_password_screen import fixture


def stage(age):
    data, sample, _ = fixture(age)
    data[0x1FA0] = 0x16
    data[0x1F81] = 2
    data[0x1F9A] = 16
    data[0xB9C] = 0xDF
    data[0xB9B] = 70
    entities = {}
    for index, actor in enumerate(sample['entities'][1:], 2):
        entities[f'entity:{index}:1'] = dict(type='XSharp.Engine.Entities.HUD.' + actor['type'], index=index,
            visible=True, slot=0, position=[0, 0], state=dict(alive=actor['Alive'], spawning=actor['Spawning'],
                                                             removing=actor['MarkedToRemove']))
    screen = {k[0].lower() + k[1:]: v for k, v in sample['password'].items()}
    for i, slot in enumerate(screen['slots']):
        slot.update(slot=i, index=i + 3)
    values = dict(x1Password=screen, brightness=screen['brightness'], healthCapacity=16 << 16,
                  logicCounter=0xDF, taskCounter=70, inventory=None, chargeMapped=False)
    row = dict(player=None, entities=entities, camera=dict(position=[0, 0], foreground=[0, 256 << 16]),
               other=dict(globals=values, triggers={}, rng=4567, level=dict(stage=0, game='X1', checkpoint=2),
                          timing=dict(engineFrame=5)))
    return data, row


def timeline():
    from movie_scene_x1_password import PasswordComparison
    history = PasswordComparison()
    data, row = stage(0)
    data[0xBA9] = 2
    data[0xB9E] -= 1
    row['other']['globals']['x1Password'] = None
    row['entities'] = {}
    history.observe(0, row, data, scene.score)
    return history


class X1PasswordMovieTests(unittest.TestCase):
    def test_direct_page_is_no_longer_a_camera_after_the_clear(self):
        data, row = stage(4)
        row['camera']['state'] = dict(size=[256 << 16, 224 << 16], unconstrained=False, focus=None)
        observed = scene.measurements('x1', data, row)
        for key in ('camera', 'bounds', 'requestedBounds', 'x1PreviousScroll', 'position'):
            self.assertNotIn(key, observed)
        self.assertEqual((2, 2), observed['checkpoint'])
        self.assertEqual((0xDF, 0xDF), observed['logicCounter'])
        self.assertEqual((70, 70), observed['taskCounter'])
        self.assertEqual((0, 0), observed['brightness'])
        self.assertEqual((4567, 4567), observed['rng'])

    def test_exit_request_does_not_hide_a_gameplay_camera(self):
        for address, replacement in ((0xBA9, 2), (0x1F9B, 0), (0x1F7A, 4), (0x1F7B, 1), (0x1FA0, 0)):
            data, row = stage(0)
            data[address] = replacement
            self.assertIn('camera', scene.measurements('x1', data, row), hex(address))
        data, row = stage(0)
        self.assertIn('camera', scene.measurements('x2', data, row))

    def test_sequence_keeps_pending_huds_setup_uploads_fade_and_all_twelve_owners(self):
        history = timeline()
        for age in range(186):
            data, row = stage(age)
            history.observe(1 + age, row, data, scene.score)
        report = history.report()
        self.assertFalse(report['wholeSceneParity'])
        self.assertEqual(186, report['states'])
        for key in ('presence', 'age', 'phase', 'choices', 'videoClock', 'musicRequested', 'controller',
                    'slotOwners', 'slotPairs', 'teardown', 'viewport'):
            self.assertEqual(186, report['metrics'][key]['equal'], key)
        self.assertEqual(157, report['populatedStates'])

    def test_stale_map_actors_and_wrong_slot_owners_are_independent(self):
        data, row = stage(60)
        row['entities']['entity:99:1'] = dict(state=dict(alive=False, spawning=False, removing=False),
                                               type='XSharp.Engine.Entities.Triggers.CameraLockTrigger')
        screen = row['other']['globals']['x1Password']
        screen['slots'][2]['index'] = screen['slots'][0]['index']
        history = timeline()
        history.observe(1, row, data, scene.score)
        metrics = history.report()['metrics']
        self.assertEqual(1, metrics['teardown']['different'])
        self.assertEqual(1, metrics['slotOwners']['different'])
        self.assertEqual(1, metrics['slotPairs']['equal'])

    def test_each_bank_and_its_pending_storage_are_checked(self):
        for age, offset in ((0, 0x192B), (29, 0x1629), (30, 0x1838 + 17), (60, 0x1928 + 23)):
            data, row = stage(age)
            data[offset] ^= 0x40 if offset == 0x1838 + 17 else 1
            history = timeline()
            history.observe(1, row, data, scene.score)
            self.assertEqual(1, history.report()['metrics']['slotPairs']['different'], hex(offset))

    def test_first_missing_and_extra_managed_screens_are_visible(self):
        data, row = stage(0)
        row['other']['globals'].pop('x1Password')
        row['entities'] = {}
        history = timeline()
        history.observe(1, row, data, scene.score)
        metrics = history.report()['metrics']
        self.assertEqual(1, metrics['presence']['different'])
        self.assertEqual(1, metrics['age']['unavailable'])
        data, row = stage(0)
        data[0xBA9] = 2
        history.observe(2, row, data, scene.score)
        self.assertEqual(2, metrics['presence']['different'])

    def test_leaked_inactive_password_widget_is_not_a_successful_gameplay_teardown(self):
        data, row = stage(0)
        data[0xBA9] = 2
        row['other']['globals']['x1Password'] = None
        widget = row['entities']['entity:3:1']
        widget['state'].update(alive=False, spawning=False)
        row['entities'] = {'entity:3:1': widget}
        history = timeline()
        history.observe(1, row, data, scene.score)
        self.assertEqual(1, history.report()['metrics']['presence']['different'])

    def test_the_video_byte_measures_accepted_input_intervals(self):
        data, row = stage(0)
        history = timeline()
        history.observe(2, row, data, scene.score)
        self.assertEqual(1, history.report()['metrics']['videoClock']['different'])

    def test_a_removing_widget_cannot_count_as_a_live_slot_owner(self):
        data, row = stage(61)
        row['entities']['entity:4:1']['state']['removing'] = True
        history = timeline()
        history.observe(1, row, data, scene.score)
        self.assertEqual(1, history.report()['metrics']['slotOwners']['different'])

    def test_held_music_edge_and_age_are_not_inferred_from_the_managed_screen(self):
        history = timeline()
        for age in range(7):
            data, row = stage(age)
            if age == 5:
                screen = row['other']['globals']['x1Password']
                screen['age'] = 4
                screen['musicRequested'] = True
                data[0xB9E] -= 1
            history.observe(1 + age, row, data, scene.score)
        metrics = history.report()['metrics']
        self.assertEqual(1, metrics['age']['different'])
        self.assertEqual(1, metrics['musicRequested']['different'])
        self.assertEqual(2, metrics['videoClock']['different'])

    def test_not_enough_history_or_unsupported_controller_cannot_pass(self):
        from movie_scene_x1_password import PasswordComparison
        history = PasswordComparison()
        data, row = stage(60)
        data[0x1E49] = 6
        history.observe(0, row, data, scene.score)
        metrics = history.report()['metrics']
        self.assertEqual(1, metrics['phase']['different'])
        self.assertEqual(1, metrics['age']['unavailable'])
        self.assertEqual(1, metrics['controller']['unavailable'])

    def test_typed_choices_and_digit_values_reject_boolean_aliases(self):
        data, row = stage(60)
        screen = row['other']['globals']['x1Password']
        screen['choices'][0] = False
        screen['slots'][0]['digit'] = False
        history = timeline()
        history.observe(1, row, data, scene.score)
        metrics = history.report()['metrics']
        self.assertEqual(1, metrics['choices']['different'])
        self.assertEqual(1, metrics['slotPairs']['different'])

    def test_full_diagnostic_keeps_every_sample_and_counts_the_menu_separately(self):
        test = comparison.SceneComparisonTests()
        self.addCleanup(test.doCleanups)
        test.setUp()
        test.samples[0x1F7A] = test.rows[0]['other']['level']['stage'] = 0
        test.samples[0x1F9B], test.samples[0x1FA0], test.samples[0xB9E] = 4, 0x16, 249
        for index in (1, 2):
            data, row = stage(index - 1)
            # Replacing the gameplay actors with HUD widgets reuses their indices.
            for key in test.rows[0]['entities']:
                actor = row['entities'].pop(key)
                row['entities'][f'entity:{actor["index"]}:2'] = actor
            test.rows[index].update(row)
            test.samples[index * 8192:(index + 1) * 8192] = data
        test.write()
        result = test.compare()
        self.assertFalse(result['wholeSceneParity'])
        self.assertEqual(3, result['comparedStates'])
        self.assertEqual(2, result['x1Password']['states'])
        self.assertEqual(2, result['x1Password']['metrics']['controller']['equal'])
        self.assertEqual(2, result['metrics']['camera']['unavailable'])
        self.assertEqual(3, result['metrics']['checkpoint']['equal'])


if __name__ == '__main__':
    unittest.main()
