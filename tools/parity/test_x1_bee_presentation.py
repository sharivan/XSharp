import unittest
from unittest.mock import patch

import audit_x1_bee_presentation as audit


class BeePresentationTests(unittest.TestCase):
    def test_shadow_oam_accounts_for_both_high_bits_and_rejects_a_missing_piece(self):
        frame = bytearray(8192)
        frame[0x701:0x900:4] = bytes([224]) * 128
        frame[0x70C:0x70E] = bytes([254, 251])
        frame[0x900] = 3 << 6
        self.assertEqual(audit.oam_anchors(frame), {(-2, -5, 16): 1})
        body = dict(type='BeeBlader', Alive=True, Spawning=False, MarkedToRemove=False,
                    x=12 << 16, y=0, sprite=dict(Visible=True, frame=14))
        scene = dict(frame=20, entities=[body])
        definition = {'X1Pieces': {'14': [-14, -5, 16, 243, 0, 8]}}
        with patch.object(audit, 'atlas', return_value=(definition, 0, [])):
            self.assertEqual(audit.check_anchors(None, scene, (0, 0), frame), 1)
            frame[0x900] = 1 << 6
            with self.assertRaisesRegex(ValueError, 'Missing Bee Blader pieces'):
                audit.check_anchors(None, scene, (0, 0), frame)

    def test_last_column_is_visible_only_for_an_admitted_piece(self):
        definition = {'X1Pieces': {'0': [12, 0, 16, 12, 16, 16, 11, 32, 16]}}
        with patch.object(audit, 'atlas', return_value=(definition, 0, [])):
            self.assertEqual(audit.edge_rows('test', 'body', 0, 243), set(range(32, 48)))
            self.assertEqual(audit.edge_rows('test', 'body', 0, 242), set(range(48)))
            self.assertIsNone(audit.edge_rows('test', 'rotor', 3, 242))

    def test_missing_actor_draw_cannot_pass_as_covered_by_a_shot(self):
        state = dict(frame=0, Visible=True, beePalette='x', beeOrder=None)
        body = dict(type='BeeBlader', sprite=state, MarkedToRemove=False, Spawning=False, Alive=True, x=0, y=0)
        pending = dict(body, type='BeeBladerShot', Spawning=True, Alive=False,
                       sprite=dict(Visible=True, frame=None))
        self.assertEqual({}, audit.project(None, dict(entities=[pending]), (0, 0),
                                           orders={}, actors=('BeeBladerShot',)))
        scene = dict(entities=[body], GameplayBrightness=15)
        with patch.object(audit, 'edge_rows', return_value=None), \
                patch.object(audit, 'sprite', return_value=[(0, 0, (42, 0, 0))]):
            with self.assertRaisesRegex(ValueError, 'No render submission'):
                audit.project(None, scene, (0, 0), orders={})
