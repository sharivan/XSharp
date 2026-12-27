"""X1 mounted player dispatch and the independently animated pilot."""
import unittest

import compare_movie_scene as scene
import test_compare_movie_scene as comparison


class X1RideArmorSceneTests(unittest.TestCase):
    def setUp(self):
        self.case = comparison.SceneComparisonTests()
        self.addCleanup(self.case.doCleanups)
        self.case.setUp()
        for frame, row in enumerate(self.case.rows):
            base = frame * scene.SIZE
            slot, body = base + 0xBA8, base + 0xE18
            data = self.case.samples
            data[slot+2:slot+4] = bytes((0x2C, 1))
            data[slot+0x13:slot+0x18] = bytes((4-frame, 0x67, 0xD1, 0x6A, 0))
            data[slot+0x20:slot+0x22] = bytes((0x56, 0xBB))
            data[body:body+4] = bytes((1, 2, 2, 1))
            data[body+0x0A] = 0x40
            data[body+0x20:body+0x22] = bytes((0x42, 0xBB))
            player = row['player']
            player.update(index=1, visible=False)
            player['state']['player'].update(mounted=5, inputLocked=True,
                                             controllerName='GOING_UP', stand=dict(image=0, ticks=4-frame))
            state = dict(spawning=False, alive=True, removing=False)
            # Body and pilot have distinct clocks. The one-tick sheet cell
            # does not supply the native countdown.
            details = dict(mounted=True, rider=1, pilot=6, pilotScript=dict(image=0, remaining=4-frame, cursor=0xD167))
            body = dict(index=5, type='XSharp.Objects.X1.RideArmor', state=state.copy(), position=[10, 20],
                        visible=True, slot=0, nativeActor=details)
            pilot = dict(index=6, type='XSharp.Objects.X1.RideArmorRider', state=state.copy(), position=[10, 20],
                         visible=True, slot=0, animation=dict(sequence='Original', frame=0, cell=0, timer=1, visible=True))
            row['entities'].update({'entity:5:1': body, 'entity:6:1': pilot})
        self.row = self.case.rows[0]
        self.player = self.row['player']['state']['player']
        self.body = self.row['entities']['entity:5:1']
        self.pilot = self.row['entities']['entity:6:1']

    def observe(self):
        return scene.measurements('x1', self.case.samples[:scene.SIZE], self.row)

    def report(self):
        self.case.write()
        return self.case.compare()['metrics']

    def test_actual_controller_and_pilot_clock_do_not_relabel_the_raw_player(self):
        metrics = self.report()
        for key in ('controllerFamily', 'position', 'velocity', 'health', 'image', 'imageTimer', 'x1RideArmorCursor'):
            self.assertEqual(3, metrics[key]['equal'], key)
        self.assertEqual(3, metrics['rawStateFamily']['different'])
        self.assertEqual('GOING_UP', metrics['rawStateFamily']['firstDifference']['managed'])

    def test_report_real_early_pilot_change_even_when_the_hidden_pose_would_match(self):
        self.body['nativeActor']['pilotScript'].update(image=1, remaining=8, cursor=0xD16C)
        self.pilot['animation'].update(frame=1, cell=1)
        metrics = self.report()
        self.assertEqual(dict(frame=0, native=0, managed=1), metrics['image']['firstDifference'])
        self.assertEqual(dict(frame=0, native=4, managed=8), metrics['imageTimer']['firstDifference'])
        self.assertEqual(dict(frame=0, native=0xD167, managed=0xD16C), metrics['x1RideArmorCursor']['firstDifference'])

    def test_old_rows_prove_mount_but_have_no_pilot_link_or_clock(self):
        self.body['nativeActor'] = None
        fields = self.observe()
        self.assertEqual((('RIDE_ARMOR',), 'RIDE_ARMOR'), fields['controllerFamily'])
        self.assertNotIn('image', fields)
        self.assertNotIn('imageTimer', fields)

    def test_standalone_player_observation_cannot_project_the_hidden_stand_pose(self):
        self.assertEqual((None, None), scene.managed_pose(self.row['player'], 'x1'))
        self.assertEqual((0, 4), scene.managed_pose(self.row['player'], 'x2'))

    def test_native_sheet_and_player_identity_are_checked_independently(self):
        self.case.samples[0xBBE] = 0
        fields = self.observe()
        self.assertIn('controllerFamily', fields)
        self.assertNotIn('image', fields)
        self.case.samples[0xBBE] = 0x6A
        self.row['player']['index'] = True
        self.assertNotIn('controllerFamily', self.observe())

    def test_dismount_restores_the_on_foot_pose_even_with_a_surviving_vehicle(self):
        self.case.samples[0xBAA:0xBAC] = bytes((6, 0))
        self.case.samples[0xBBF] = 23
        self.row['player']['visible'] = True
        self.player.update(mounted=None, inputLocked=False, controllerName='JUMP', stand=None,
                           air=dict(image=23, ticks=4))
        fields = self.observe()
        self.assertEqual((23, 23), fields['image'])
        self.assertEqual((4, 4), fields['imageTimer'])
        self.assertEqual((('JUMP', 'GOING_UP'), 'JUMP'), fields['rawStateFamily'])
        self.assertNotIn('x1RideArmorCursor', fields)

    def test_an_independent_capsule_owner_is_not_a_second_vehicle_dispatch(self):
        self.player['x1'] = dict(capsuleDispatch='Grounded')
        fields = self.observe()
        self.assertNotIn('controllerFamily', fields)
        self.assertNotIn('image', fields)
        self.assertEqual((('RIDE_ARMOR',), 'GOING_UP'), fields['rawStateFamily'])

    def test_native_capsule_and_live_managed_mount_are_different_dispatchers(self):
        self.case.samples[0xBAA:0xBAC] = bytes((0x1E, 4))
        self.case.samples[0xE68:0xE6C] = bytes((1, 2, 6, 1))
        self.case.samples[0xE72] = 0x4D
        # The open shell outlives its message. Only a running hologram
        # with subtype zero identifies this phase as the dialogue wait.
        self.assertNotIn('controllerFamily', self.observe())
        self.case.samples[0xEA8:0xEAA] = bytes((1, 2))
        self.case.samples[0xEB2:0xEB4] = bytes((0x5C, 0))
        fields = self.observe()
        self.assertEqual((('CAPSULE_WAIT',), 'RIDE_ARMOR'), fields['controllerFamily'])
        self.assertEqual((('CAPSULE_WAIT',), 'GOING_UP'), fields['rawStateFamily'])
        self.assertNotIn('image', fields)

    def test_missing_or_conflicting_vehicle_cannot_score_a_controller_match(self):
        for update in (dict(rider=4), dict(mounted=False)):
            with self.subTest(update=update):
                prior = self.body['nativeActor']
                self.body['nativeActor'] = dict(prior, **update)
                self.assertNotIn('controllerFamily', self.observe())
                self.body['nativeActor'] = prior
        self.body['state']['removing'] = True
        self.assertNotIn('controllerFamily', self.observe())
        self.body['state']['removing'] = False
        self.body['slot'] = 0xE68
        self.assertNotIn('controllerFamily', self.observe())

    def test_pending_hidden_or_wrong_pilot_cannot_use_a_matching_sheet_or_placeholder(self):
        for changes in (dict(state=dict(alive=False, spawning=True)), dict(visible=False),
                        dict(type='XSharp.Enemies.X1.ArmorSoldierPilot'), dict(slot=0xE68),
                        dict(animation=dict(self.pilot['animation'], cell=1)),
                        dict(animation=dict(self.pilot['animation'], frame=1, cell=1))):
            with self.subTest(changes=changes):
                self.row['entities']['entity:6:1'] = dict(self.pilot, **changes)
                fields = self.observe()
                self.assertIn('controllerFamily', fields)
                self.assertNotIn('image', fields)
                self.assertNotIn('imageTimer', fields)
        self.row['entities']['entity:6:1'] = self.pilot
        self.body['nativeActor']['pilot'] = 7
        self.assertNotIn('image', self.observe())

    def test_mount_disagreement_never_compares_images_from_different_sheets(self):
        self.player.update(mounted=None, controllerName='STAND')
        self.case.samples[scene.SIZE+0xBAA] = 0
        metrics = self.report()
        self.assertEqual(2, metrics['controllerFamily']['different'])
        self.assertEqual(2, metrics['image']['unavailable'])
        self.assertEqual(2, metrics['imageTimer']['unavailable'])

    def test_unreviewed_native_registration_and_missing_managed_link_are_unavailable(self):
        for offset in (0xBAB, 0xBC8, 0xE18, 0xE19, 0xE22, 0xE38):
            prior, self.case.samples[offset] = self.case.samples[offset], 0
            fields = self.observe()
            self.assertNotIn('controllerFamily', fields, hex(offset))
            self.assertNotIn('image', fields, hex(offset))
            self.case.samples[offset] = prior
        del self.player['mounted']
        self.assertNotIn('controllerFamily', self.observe())
        self.assertNotIn('image', self.observe())

    def test_damaged_metadata_cannot_be_coerced_to_an_index_or_clock(self):
        for target, field, invalid in ((self.player, 'mounted', True), (self.body['nativeActor'], 'rider', True),
                                       (self.body['nativeActor'], 'pilot', 6.0),
                                       (self.body['nativeActor']['pilotScript'], 'remaining', True),
                                       (self.body['nativeActor']['pilotScript'], 'remaining', 0),
                                       (self.body['nativeActor']['pilotScript'], 'image', False)):
            prior, target[field] = target[field], invalid
            with self.subTest(field=field, invalid=invalid), self.assertRaises(ValueError):
                self.observe()
            target[field] = prior


if __name__ == '__main__':
    unittest.main()
