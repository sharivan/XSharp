"""Independent BG2 controls for the X2 movie comparator, using synthetic rows only."""
import copy
import struct
import unittest

import test_compare_movie_scene as fixtures


class X2BackgroundTests(unittest.TestCase):
    keys = ('x2BackgroundMode', 'x2BackgroundScroll', 'x2BackgroundOffset')

    def setUp(self):
        self.case = fixtures.SceneComparisonTests()
        self.case.setUp()
        self.addCleanup(self.case.doCleanups)
        self.case.fixture('x2')
        self.followers = []
        for frame, row in enumerate(self.case.rows):
            base = 8192 * frame
            self.case.samples[base + 0xD0:base + 0xD3] = bytes((2, 4, 2 if frame == 0 else 4))
            self.case.samples[base + 0x1E99] = 2
            struct.pack_into('<H', self.case.samples, base + 0x1E9D, 64)
            struct.pack_into('<Hhh', self.case.samples, base + 0x1EA0, 136 + 16 * frame, -32, 128)
            actor = row['entities']['entity:4:1']
            actor.update(type='XSharp.Engine.Entities.Logical.BackgroundFollow',
                         state=dict(alive=True, spawning=False, removing=False),
                         nativeActor=dict(enabled=True, selected=True, backgroundVisible=True, mode='Half',
                                          rising=False, scroll=[64 << 16, (136 + 16 * frame) << 16],
                                          offset=[-32 << 16, 128 << 16]))
            self.followers.append(actor)

    def metrics(self):
        self.case.write()
        result = self.case.compare()
        self.assertFalse(result['wholeSceneParity'])
        return result['metrics']

    def install_direct(self):
        records = []
        for row, actor in zip(self.case.rows, self.followers):
            info = actor['nativeActor']
            direct = {k: copy.deepcopy(info[k]) for k in ('mode', 'scroll', 'offset')}
            row['other']['globals'] = dict(logicCounter=None, taskCounter=None, brightness=15, healthCapacity=16 << 16,
                                           inventory=None, chargeMapped=False, x2DirectBackground=direct)
            records.append(direct)
        return records

    def test_direct_checkpoint_projection_compares_all_three_fields(self):
        records = self.install_direct()
        for row in self.case.rows:
            del row['entities']['entity:4:1']
        records[1]['scroll'][1] += 1 << 16
        records[2]['offset'][0] = 0
        stats = self.metrics()
        self.assertEqual(stats[self.keys[0]]['equal'], 3)
        self.assertEqual(stats[self.keys[1]]['firstDifference']['frame'], 1)
        self.assertEqual(stats[self.keys[2]]['firstDifference']['frame'], 2)

    def test_a_conflicting_owner_cannot_borrow_the_direct_projection(self):
        self.install_direct()
        stats = self.metrics()
        for key in self.keys:
            self.assertEqual(stats[key]['unavailable'], 3)

    def test_malformed_direct_projection_is_rejected(self):
        records = self.install_direct()
        records[0]['offset'] = [False, 0]
        with self.assertRaisesRegex(ValueError, 'Invalid X2 background observation'):
            self.metrics()

    def test_each_field_can_diverge_without_changing_the_foreground_metric(self):
        metrics = self.metrics()
        for key in self.keys:
            self.assertEqual(metrics[key]['equal'], 3)
        self.followers[0]['nativeActor']['mode'] = 'Full'
        self.followers[1]['nativeActor']['scroll'][1] += 1
        self.followers[2]['nativeActor']['offset'][0] = 32 << 16
        metrics = self.metrics()
        self.assertEqual(metrics['camera']['equal'], 3)
        for frame, key in enumerate(self.keys):
            self.assertEqual(metrics[key]['firstDifference']['frame'], frame)
            self.assertEqual(metrics[key]['equal'], 2)
        self.assertEqual(metrics[self.keys[2]]['firstDifference']['native'], [-32 << 16, 128 << 16])

    def test_historical_missing_duplicate_and_scripted_ownership_are_unavailable(self):
        self.followers[0].pop('nativeActor')
        self.case.rows[1]['entities']['entity:7:1'] = copy.deepcopy(self.followers[1])
        self.followers[2]['nativeActor']['selected'] = False
        metrics = self.metrics()
        for key in self.keys:
            self.assertEqual(metrics[key]['unavailable'], 3)
            self.assertEqual(metrics[key]['different'], 0)

    def test_unrelated_task_stage_or_mode_does_not_claim_a_secondary_camera(self):
        self.case.samples[0xD1] = 2
        self.case.samples[8192 + 0x1FAD] = 1
        self.case.samples[2 * 8192 + 0x1E99] = 0xFE
        metrics = self.metrics()
        for key in self.keys:
            self.assertEqual(metrics[key]['unavailable'], 3)

    def test_dormant_disabled_and_retiring_controls_do_not_claim_pixels(self):
        self.followers[0]['state']['spawning'] = True
        self.followers[1]['nativeActor']['enabled'] = False
        self.followers[2]['state']['removing'] = True
        metrics = self.metrics()
        for key in self.keys:
            self.assertEqual(metrics[key]['unavailable'], 3)

    def test_held_and_rising_pages_do_not_claim_tracking_offsets(self):
        for i, selector in enumerate((0x0C, 6)):
            self.case.samples[8192 * i + 0x1E99] = selector
            self.followers[i]['nativeActor'].update(mode='Hold', rising=bool(i))
        self.case.samples[2 * 8192 + 0x1EAA] = 12
        metrics = self.metrics()
        self.assertEqual(metrics[self.keys[0]]['equal'], 3)
        self.assertEqual(metrics[self.keys[1]]['equal'], 3)
        self.assertEqual(metrics[self.keys[2]]['unavailable'], 3)

    def test_malformed_present_values_do_not_coerce_to_pixels(self):
        self.followers[1]['nativeActor']['offset'] = [False, 128 << 16]
        with self.assertRaisesRegex(ValueError, 'X2 background'):
            self.metrics()

    def test_setup_and_tracking_preserve_the_preceding_foreground(self):
        for frame, row in enumerate(self.case.rows):
            base = 8192 * frame
            if frame:
                self.case.samples[base + 0x1E59] = 2
            struct.pack_into('<HH', self.case.samples, base + 0x1E7A, 96 + frame, 512)
            row['camera']['state'] = dict(size=[256 << 16, 224 << 16], previousScroll=[(96 + frame) << 16, 512 << 16])
        self.case.rows[1]['camera']['state']['previousScroll'][0] += 1
        score = self.metrics()['x2PreviousScroll']
        self.assertEqual(score['equal'], 2)
        self.assertEqual(score['firstDifference']['frame'], 1)

    def test_prior_registers_need_a_supported_mode_and_a_present_pair(self):
        for row in self.case.rows:
            row['camera']['state'] = dict(size=[256 << 16, 224 << 16], previousScroll=[0, 0])
        self.case.samples[0xD3] = 2
        self.case.samples[8192 + 0x1E59] = 4
        self.case.samples[16384 + 0x1E59] = 2
        del self.case.rows[2]['camera']['state']['previousScroll']
        self.assertEqual(self.metrics()['x2PreviousScroll']['unavailable'], 3)
        self.case.rows[2]['camera']['state']['previousScroll'] = [False, 0]
        with self.assertRaisesRegex(ValueError, 'X2 previous camera scroll'):
            self.metrics()
