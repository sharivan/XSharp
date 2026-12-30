"""The stage's two logical controllers are distinct from a live Rightod."""
import unittest

from movie_scene_actors import ActorComparison
from movie_scene_actors_x2 import dispatch
from test_movie_scene_actors import managed


class RightodControllerComparisonTests(unittest.TestCase):
    def setUp(self):
        self.memory = bytearray(8192)
        self.observer = memoryview(self.memory)[0x18F8:0x1918]
        self.bolt = memoryview(self.memory)[0x0E58:0x0E98]
        self.observer[0] = self.observer[1] = 1
        self.observer[10] = 0x21
        self.bolt[:4] = bytes((1, 2, 0, 2))
        self.bolt[10] = 0x2B
        self.bolt[0x33] = 63
        self.bolt[0x37] = 1
        self.gravity = managed('XSharp.Enemies.X2.X2RightodObserver', 0x18F8, visible=None)
        self.lightning = managed('XSharp.Enemies.X2.X2RightodLightning', visible=None,
                                 nativeActor=dict(ownedSlots=[0x0E58], controller=dict(
                                     step=2, remaining=63, skipped=True)))
        self.audit = ActorComparison('x2')

    def step(self, frame):
        self.audit.observe(frame, {'observer': self.gravity, 'bolt': self.lightning}, self.memory)
        return self.audit.report()['pools']

    def test_waiting_records_are_logical_and_never_match_a_hatchling(self):
        self.bolt[5] = self.bolt[8] = self.bolt[14] = 128
        pools = self.step(0)
        for name in ('enemy', 'effect'):
            self.assertEqual(pools[name]['matchedLogical'], 1)
            self.assertTrue(all(m['equal'] == 1 for m in pools[name]['metrics'].values()))
        self.assertEqual(set(pools['effect']['metrics']), {'initialized'})
        self.assertEqual(set(pools['enemy']['metrics']), {'lightningStep', 'lightningWait', 'lightningSkip'})
        self.assertIsNone(dispatch('enemy', self.gravity))
        self.assertIsNone(dispatch('effect', self.lightning))
        self.bolt[10] = 0x27
        self.assertEqual(self.step(1)['enemy']['selectorMismatch'], 1)

    def test_skip_is_an_exact_byte_and_timer_error_is_independent(self):
        self.bolt[0x37] = 2
        self.bolt[0x33] = 62
        metrics = self.step(0)['enemy']['metrics']
        self.assertEqual(metrics['lightningSkip']['different'], 1)
        self.assertEqual(metrics['lightningWait']['different'], 1)
        self.assertEqual(metrics['lightningStep']['equal'], 1)

    def test_unknown_weather_and_attack_reuse_never_compare_wait_bytes(self):
        controller = self.lightning['nativeActor']['controller']
        controller['step'] = controller['remaining'] = None
        self.step(0)
        controller.update(step=2, remaining=63)
        self.bolt[2] = 4
        metrics = self.step(1)['enemy']['metrics']
        self.assertEqual(metrics['lightningStep']['unavailable'], 2)
        self.assertEqual(metrics['lightningWait']['unavailable'], 2)
        self.assertEqual(metrics['lightningSkip']['equal'], 2)

    def test_setup_step_does_not_compare_a_stale_countdown(self):
        self.bolt[3] = 0
        self.lightning['nativeActor']['controller']['step'] = 0
        metrics = self.step(0)['enemy']['metrics']
        self.assertEqual(metrics['lightningStep']['equal'], 1)
        self.assertEqual(metrics['lightningWait']['unavailable'], 1)

    def test_selection_has_its_own_step_and_compares_no_countdown(self):
        self.bolt[3] = 4
        self.lightning['nativeActor']['controller'].update(phase=0, step=4, remaining=None, attackStep=None)
        metrics = self.step(0)['enemy']['metrics']
        self.assertEqual(metrics['lightningPhase']['equal'], 1)
        self.assertEqual(metrics['lightningStep']['equal'], 1)
        self.assertEqual(metrics['lightningWait']['unavailable'], 1)
        self.assertEqual(metrics['lightningAttackStep']['unavailable'], 1)

    def test_target_distance_and_pointer_remain_separate_from_the_attack_step(self):
        self.bolt[2:4] = bytes((4, 2))
        self.bolt[0x38:0x3C] = bytes((40, 0, 0x18, 0x0D))
        controller = self.lightning['nativeActor']['controller']
        controller.update(phase=4, attackStep=2, target=0x0D18, distance=40, step=None, remaining=None)
        self.step(0)
        self.bolt[0x3A] = 0x98
        self.bolt[0x38] += 1
        metrics = self.step(1)['enemy']['metrics']
        for field in ('lightningTarget', 'lightningDistance'):
            self.assertEqual(metrics[field]['equal'], 1)
            self.assertEqual(metrics[field]['different'], 1)
        self.assertEqual(metrics['lightningAttackStep']['equal'], 2)
        self.assertEqual(metrics['lightningStep']['unavailable'], 2)
        self.assertEqual(metrics['lightningWait']['unavailable'], 2)

    def test_failed_search_does_not_validate_an_old_pointer(self):
        self.bolt[2:4] = bytes((2, 4))
        self.bolt[0x35] = 5
        self.bolt[0x38:0x3C] = bytes((255, 127, 0x18, 0x0D))
        controller = self.lightning['nativeActor']['controller']
        controller.update(phase=2, attackStep=4, target=0x0D18, distance=0x7FFF,
                          hold=6, step=None, remaining=None)
        metrics = self.step(0)['enemy']['metrics']
        self.assertEqual(metrics['lightningDistance']['equal'], 1)
        self.assertEqual(metrics['lightningTarget']['unavailable'], 1)
        self.assertEqual(metrics['lightningHold']['different'], 1)

    def test_only_an_active_receiver_publishes_the_marker_counters(self):
        self.bolt[10] = 0x27
        self.bolt[0x3B:0x3F] = bytes((1, 20, 5, 5))
        self.lightning = managed('XSharp.Enemies.X2.Rightod', nativeActor=dict(pool='enemy', dispatch=0x27,
                                 ownedSlots=[0x0E58], controller=dict(marked=True, block=20, reload=5, divider=5)))
        self.step(0)
        self.bolt[0x3B] = 2
        self.bolt[0x3E] = 4
        self.step(1)
        self.bolt[1] = 0
        metrics = self.step(2)['enemy']['metrics']
        for field in ('lightningMarked', 'lightningDivider'):
            self.assertEqual(metrics[field]['equal'], 1)
            self.assertEqual(metrics[field]['different'], 1)
            self.assertEqual(metrics[field]['unavailable'], 1)
        self.assertEqual(metrics['lightningBlock']['equal'], 2)
        self.assertEqual(metrics['lightningReload']['equal'], 2)

    def test_falling_command_keeps_fractional_motion_and_animation_independent(self):
        self.bolt[2:4] = bytes((4, 4))
        self.bolt[4:10] = bytes((0x66, 0x88, 13, 4, 0x9F, 1))
        self.bolt[14:16] = bytes((0x81, 0x80))
        self.bolt[19:24] = bytes((16, 5, 0xB8, 0x2D, 0x8B))
        self.bolt[28:30] = bytes((0xC0, 0xF2))
        self.bolt[0x37] = 0
        self.bolt[0x38:0x3C] = bytes((40, 0, 0x18, 0x0D))
        self.lightning['position'] = [0xD886600, 0x19F0400]
        controller = self.lightning['nativeActor']['controller']
        controller.update(phase=4, attackStep=4, target=0x0D18, distance=40,
                          step=None, remaining=None, verticalSpeed=-0xD40, skipped=False,
                          animationFrame=11, animationRemaining=16, animationFlags=128,
                          animationScript=0xB805, drawRequested=True)
        self.step(0)
        self.lightning['position'][1] += 1
        self.bolt[19] -= 1
        self.bolt[14] = 1
        self.bolt[28] += 1
        metrics = self.step(1)['enemy']['metrics']
        for field in ('position', 'animationRemaining', 'drawRequested', 'lightningVelocity'):
            self.assertEqual(metrics[field]['equal'], 1)
            self.assertEqual(metrics[field]['different'], 1)
        self.assertEqual(metrics['animationFrame']['equal'], 2)

    def test_end_marker_is_still_an_active_submission_then_the_first_flash_skips_it(self):
        self.bolt[2:4] = bytes((6, 0))
        self.bolt[14:16] = bytes((0x81, 0x80))
        self.bolt[19:24] = bytes((3, 0x2E, 0xB8, 0x2D, 0x8F))
        self.bolt[0x37] = 0
        controller = self.lightning['nativeActor']['controller']
        controller.update(phase=6, attackStep=0, step=None, remaining=None, skipped=False,
                          animationFrame=15, animationRemaining=3, animationFlags=128,
                          animationScript=0xB82E, drawRequested=True)
        self.step(0)
        self.bolt[3] = controller['attackStep'] = 2
        self.bolt[14] = 1
        controller.update(animationFrame=0, drawRequested=False)
        metrics = self.step(1)['enemy']['metrics']
        self.assertEqual(metrics['animationFrame']['equal'], 1)
        self.assertEqual(metrics['animationFrame']['different'], 0)
        self.assertEqual(metrics['drawRequested']['equal'], 1)

    def test_segment_claims_a_stage_record_and_skips_stale_setup_fields(self):
        tail = memoryview(self.memory)[0x1518:0x1548]
        tail[0] = 1
        tail[10:12] = bytes((0x0A, 1))
        actor = managed('XSharp.Enemies.X2.X2RightodTrail', 0x1518, velocity=[0, 8 << 16],
                        nativeActor=dict(pool='stage', dispatch=0x0A, controller=dict(ordinal=1, started=False)))
        self.assertIsNone(dispatch('enemy', actor))
        self.assertEqual(dispatch('stage', actor), 10)
        self.audit.observe(0, {'segment': actor}, self.memory)
        initial = self.audit.report()['pools']['stage']['metrics']
        self.assertEqual(initial['initialized']['equal'], 1)
        self.assertNotIn('animationFrame', initial)
        tail[1], tail[19], tail[22], tail[23], tail[29] = 2, 2, 0x2D, 0x8C, 0xF8
        actor['nativeActor']['controller'].update(started=True, pose=12, duration=2)
        self.audit.observe(1, {'segment': actor}, self.memory)
        tail[11] += 1
        tail[19] -= 1
        tail[14] = 0x81
        self.audit.observe(2, {'segment': actor}, self.memory)
        stage = self.audit.report()['pools']['stage']
        self.assertEqual(stage['matched'], 3)
        for key in ('ordinal', 'drawRequested', 'animationRemaining'):
            self.assertEqual(stage['metrics'][key]['different'], 1)
        for key in ('velocity', 'animationFrame'):
            self.assertEqual(stage['metrics'][key]['equal'], 2)

    def stage_discharge(self):
        self.bolt[2:4] = bytes((4, 4))
        self.bolt[0x37] = 0
        self.bolt[14], self.bolt[17], self.bolt[18] = 0x81, 0x2D, 4
        self.lightning['nativeActor']['controller'].update(
            step=None, remaining=None, skipped=False, phase=4, attackStep=4, imageIndex=9)
        return managed('XSharp.Enemies.X2.X2RightodBoltImage', index=9, visible=True,
                       draw=dict(group='actors', layer=0, order=6))

    def test_lightning_head_uses_the_controller_slot_for_plane_and_queue_order_only(self):
        image = self.stage_discharge()
        other = managed('XSharp.Engine.Entities.Enemies.Scriver', 0xD18, visible=True,
                        draw=dict(group='actors', layer=0, order=3))
        peer = memoryview(self.memory)[0x0D18:0x0D58]
        peer[0], peer[1], peer[10], peer[14], peer[17], peer[18] = 1, 2, 9, 0x81, 0x2D, 4
        self.memory[0xEB] = 2
        self.memory[0x7C0:0x7C4] = bytes.fromhex('580E180D')
        actors = dict(bolt=self.lightning, image=image, peer=other)
        self.audit.observe(0, actors, self.memory)
        image['draw']['order'] = 1
        self.audit.observe(1, actors, self.memory)
        image['draw']['layer'] = -2
        self.audit.observe(2, actors, self.memory)
        audit = self.audit.report()
        counts = audit['sameLayerOrder']
        self.assertEqual((counts['equal'], counts['different']), (1, 1))
        self.assertEqual(counts['firstDifference']['address'], 0xE58)
        rows = audit['pools']['enemy']
        self.assertEqual((rows['matched'], rows['matchedLogical'], rows['ambiguous']), (6, 3, 0))
        self.assertEqual(rows['metrics']['objPriority']['different'], 1)
        self.assertEqual(rows['metrics']['lightningImage']['equal'], 3)
        self.assertEqual(audit['managed']['withoutSlot'], 3)

    def test_lightning_rejects_orphan_duplicate_inactive_wrong_type_and_owned_images(self):
        for case in ('orphan', 'duplicate', 'inactive', 'dead', 'owned', 'wrong', 'missing',
                     'wrong-key', 'boolean', 'two-owners', 'pending', 'null'):
            with self.subTest(case=case):
                image = self.stage_discharge()
                actors = dict(bolt=self.lightning, image=image)
                if case == 'orphan':
                    del actors['image']
                elif case == 'duplicate':
                    actors['other'] = image.copy()
                elif case == 'inactive':
                    image['state']['removing'] = True
                elif case == 'dead':
                    image['state']['alive'] = False
                elif case == 'owned':
                    image['ownedSlots'] = [0x1518]
                elif case == 'wrong':
                    image['type'] = 'XSharp.Enemies.X2.X2RightodTrail'
                elif case == 'missing':
                    del self.lightning['nativeActor']['controller']['imageIndex']
                elif case == 'wrong-key':
                    image['index'] = 8
                elif case == 'boolean':
                    image['index'] = 1
                    self.lightning['nativeActor']['controller']['imageIndex'] = True
                elif case == 'null':
                    self.lightning['nativeActor']['controller'].update(imageIndex=None, drawRequested=True)
                elif case == 'two-owners':
                    actors['second'] = managed(self.lightning['type'], 0xD18, visible=None,
                                               nativeActor=dict(controller=dict(imageIndex=9)))
                else:
                    image['state']['spawning'] = True
                audit = ActorComparison('x2')
                audit.observe(0, actors, self.memory)
                fields = audit.report()['pools']['enemy']['metrics']
                self.assertNotIn('objPriority', fields)
                if case != 'missing':
                    self.assertEqual(fields['lightningImage']['unavailable'], 1)
                else:
                    self.assertNotIn('lightningImage', fields)

    def test_lightning_links_report_hidden_or_misplaced_images_separately(self):
        image = self.stage_discharge()
        image.update(visible=False, draw=None, position=[1, 0])
        self.audit.observe(0, dict(bolt=self.lightning, image=image), self.memory)
        fields = self.audit.report()['pools']['enemy']['metrics']
        self.assertEqual(fields['lightningImage']['different'], 1)
        self.assertEqual(fields['lightningImagePosition']['different'], 1)
        self.assertEqual(fields['objPriority']['unavailable'], 1)

    def test_impact_latch_is_independent_of_attack_duration_and_timer_reload(self):
        self.bolt[0x37] = 0
        control = self.lightning['nativeActor']['controller']
        control.update(phase=6, attackStep=8, skipped=False, step=None, remaining=None,
                       energized=True, struckReceiver=False)
        self.bolt[2:4] = bytes((6, 8))
        self.bolt[0x36] = 1
        self.step(0)
        control.update(struckReceiver=True, phase=0, attackStep=None, step=0)
        self.bolt[2:4] = bytes((0, 0))
        self.bolt[0x34] = 1
        self.step(1)
        self.bolt[3] = 2
        self.bolt[0x34] = 2
        self.bolt[0x36] = 0
        self.step(2)
        self.bolt[1] = 0
        metrics = self.step(3)['enemy']['metrics']
        for key in ('lightningEnergized', 'lightningImpact'):
            self.assertEqual(metrics[key]['equal'], 2)
            self.assertEqual(metrics[key]['different'], 1)
            self.assertEqual(metrics[key]['unavailable'], 1)

    def test_forced_receiver_keeps_the_marker_until_release(self):
        self.bolt[10] = 0x27
        self.bolt[0x3B:0x3F] = bytes((1, 15, 5, 1))
        control = dict(marked=True, block=15, reload=5, divider=1, lightningReaction=0)
        self.lightning = managed('XSharp.Enemies.X2.Rightod', nativeActor=dict(
            pool='enemy', dispatch=0x27, ownedSlots=[0x0E58], controller=control))
        self.step(0)
        self.bolt[1] = 6
        control['lightningReaction'] = 6
        self.step(1)
        self.bolt[1] = 4
        self.step(2)
        self.bolt[1] = 0
        metrics = self.step(3)['enemy']['metrics']
        self.assertEqual(metrics['lightningReaction']['equal'], 2)
        self.assertEqual(metrics['lightningReaction']['different'], 1)
        self.assertEqual(metrics['lightningReaction']['unavailable'], 1)
        self.assertEqual(metrics['lightningMarked']['equal'], 3)
        self.assertEqual(metrics['lightningMarked']['unavailable'], 1)

    def test_retiring_and_dormant_actors_are_not_active_slot_claims(self):
        self.gravity['state']['removing'] = True
        self.lightning['state']['alive'] = False
        pools = self.step(0)
        self.assertEqual(pools['enemy']['unlinked'], 1)
        self.assertEqual(pools['effect']['unlinked'], 1)
        self.assertFalse(self.audit.report()['wholeSceneParity'])


if __name__ == '__main__':
    unittest.main()
