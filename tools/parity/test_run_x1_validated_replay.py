import copy
import csv
from pathlib import Path
import unittest
from unittest.mock import patch

from run_x1_validated_replay import verify_contract


class ValidatedReplayContractTests(unittest.TestCase):
    def setUp(self):
        self.rows = [dict.fromkeys(("dy", "dvx", "dvy", "y_residue", "vx_residue", "vy_residue", "dx", "x_residue"), "0")
                     for _ in range(419)]
        source = Path(__file__).resolve().parents[2] / 'docs/parity/iceless/native/frames.csv'
        with source.open(encoding='utf-8-sig') as stream:
            for row, sample in zip(self.rows, csv.DictReader(stream), strict=True):
                row.update(frame=sample['frame'], alive='True', render_camera_x=sample['camera_x'],
                           render_camera_y=sample['camera_y'])
                for key in ('x', 'y', 'vx', 'vy', 'camera_x', 'camera_y', 'rng', 'health'):
                    row['original_' + key] = row['xsharp_' + key] = sample[key]
        self.report = dict(nativeCadenceAssistance=False, heldUpdates=0, playFromState=True, muted=True,
                           automaticWholeSceneParity=False, diagnostics=dict(traceActors=True),
                           timingAssistance=dict(enabled=False, heldUpdates=0), completeMovie=True,
                           configuration=dict(playerProfile='x1-strict', physicsProfile='x1-strict',
                                              busterProfile='x1-strict', originalObjectSlots=True),
                           firstComparedFrame=0, lastComparedFrame=418, comparedInputFrames=418, exactFrames=419,
                           exactMotion=418, exactPosition=418, exactVelocity=418, exactCamera=418,
                           exactRenderCamera=418, exactRng=418)

    def test_full_recording_accepts_every_matching_frame_including_zero(self):
        verify_contract(self.rows, self.report)

    def test_every_validated_axis_and_fraction_remains_required(self):
        for key in ("dx", "dy", "dvx", "dvy", "x_residue", "y_residue", "vx_residue", "vy_residue"):
            with self.subTest(key=key):
                rows = copy.deepcopy(self.rows)
                rows[418][key] = "1"
                with self.assertRaisesRegex(ValueError, "regressed"):
                    verify_contract(rows, self.report)

    def test_rng_health_and_source_assisted_holds_are_not_accepted(self):
        for key in ("xsharp_rng", "xsharp_health"):
            with self.subTest(key=key):
                rows = copy.deepcopy(self.rows)
                rows[200][key] = "15"
                with self.assertRaisesRegex(ValueError, "regressed"):
                    verify_contract(rows, self.report)
        for report in (dict(self.report, nativeCadenceAssistance=True), dict(self.report, heldUpdates=1),
                       dict(self.report, timingAssistance=dict(enabled=True, heldUpdates=0)),
                       dict(self.report, timingAssistance=dict(enabled=False, heldUpdates=1))):
            with self.assertRaisesRegex(ValueError, "cadence"):
                verify_contract(self.rows, report)

    def test_platform_carry_requires_exact_x_and_both_cameras_from_frame_zero(self):
        for frame in (0, 318, 319, 336, 418):
            for key in ('dx', 'x_residue', 'xsharp_camera_x', 'xsharp_camera_y', 'render_camera_x', 'render_camera_y'):
                with self.subTest(frame=frame, key=key), patch.dict(self.rows[frame], {key: '-256' if key == 'dx' else '1'}):
                    with self.assertRaisesRegex(ValueError, str(frame)):
                        verify_contract(self.rows, self.report)

    def test_reordered_rows_and_altered_source_columns_are_rejected(self):
        for fields in (dict(frame='318'), dict(original_health='1', xsharp_health='1'),
                       dict(original_rng='1', xsharp_rng='1'), dict(alive='False'),
                       dict(original_camera_x='1', xsharp_camera_x='1', render_camera_x='1')):
            with self.subTest(fields=fields), patch.dict(self.rows[319], fields):
                with self.assertRaisesRegex(ValueError, '319'):
                    verify_contract(self.rows, self.report)

    def test_requires_unassisted_saved_start_and_consistent_report(self):
        for key, value in (('playFromState', False), ('muted', False), ('automaticWholeSceneParity', True),
                           ('diagnostics', dict(traceActors=False)), ('exactCamera', 318),
                           ('exactRenderCamera', 318), ('exactPosition', 318), ('completeMovie', False)):
            with self.subTest(key=key), self.assertRaises(ValueError):
                verify_contract(self.rows, dict(self.report, **{key: value}))

    def test_missing_input_result_is_rejected(self):
        with self.assertRaisesRegex(ValueError, "418"):
            verify_contract(self.rows[:-1], self.report)


if __name__ == "__main__":
    unittest.main()
