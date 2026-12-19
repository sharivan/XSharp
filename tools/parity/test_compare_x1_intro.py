import json
import unittest

from compare_x1_intro import SIZE, audit_trace, compare


class IntroTests(unittest.TestCase):
    def setUp(self):
        self.scene = bytearray(2 * SIZE)
        self.native = [None, dict(x=256, y=512, vx=0, vy=0, state=0, camera_x=1, camera_y=2, health=132, rng=3)]
        self.row = dict(frame=1, x65536=65536, y65536=131072, vx65536=0, vy65536=0,
                        cameraX=1, cameraY=2, hp=4, rng=3, state='STAND', alive='True', actors='')
        self.trace = dict(clip=3, frame=1, entities=[])

    def score(self):
        return compare([self.row], self.native, self.scene, 1, 1, iter([json.dumps(self.trace)]), 3)

    def test_no_rounding_or_unavailable_player_match(self):
        self.assertEqual(1, self.score()['exact']['motionCameraHP'])
        self.row['x65536'] += 1
        self.assertEqual(0, self.score()['exact']['motion'])
        self.row.update(x65536=65536, state='DYING')
        self.assertEqual(0, self.score()['exact']['motion'])

    def test_player_controller_checks_fall_even_with_exact_motion(self):
        self.native[1]['state'] = 6
        self.row['state'] = 'GOING_UP'
        self.assertEqual(1, self.score()['exact']['playerController'])
        self.native[1]['state'] = 8
        self.assertEqual(1, self.score()['exact']['motionCameraHP'])
        self.assertEqual(1, self.score()['firstMismatch']['playerController'])
        self.row['state'] = 'FALL'
        self.assertEqual(1, self.score()['exact']['playerController'])
        self.native[1]['state'] = 0x1E
        self.row['state'] = 'STAND'
        self.assertEqual(0, self.score()['exact']['playerController'])
        self.row['state'] = 'ENCOUNTER_HOLD'
        self.assertEqual(1, self.score()['exact']['playerController'])
        self.native[1]['state'] = 0xFF
        self.assertEqual(0, self.score()['exact']['playerController'])

    def test_invisible_actor_and_logic_are_retained(self):
        actor = dict(type='Jamminger', MarkedToRemove=False, x=256, y=0, phase=2, subphase=0,
                     sprite=dict(Visible=False, vx=0, vy=0, frame=0, hp=0))
        self.trace['entities'] = [actor, dict(type='Trigger', sprite=None)]
        self.scene[0xE68:0xE68+11] = bytes([1, 2, 0, 0, 1, 0, 0, 0, 0, 0, 0x36])
        self.assertEqual((1, 1, True, True), audit_trace(self.trace, 3, 1, self.scene))
        actor['phase'] = 4
        self.assertFalse(audit_trace(self.trace, 3, 1, self.scene)[-1])

    def test_unmatched_duplicate_and_empty_actor_sets(self):
        self.assertNotIn('actorsPresent', self.score()['exact'])
        self.scene[SIZE+0xE68] = 1
        self.scene[SIZE+0xE68+10] = 0x36
        self.row['actors'] = 'Jamminger:0:0;Jamminger:0:0'
        self.assertEqual(0, self.score()['exact']['actorRoster'])

    def test_carrier_tracks_the_invisible_transfer_and_ignores_uninitialized_slot_bytes(self):
        index = SIZE + 0xE68
        self.scene[index:index+11] = bytes([1, 0, 0, 0, 40, 1, 0, 152, 2, 0, 0x1A])
        carrier = dict(type='RoadAttackerCarrier', MarkedToRemove=False, x=296*256, y=664*256, sprite=None)
        self.trace['entities'] = [carrier]
        self.assertNotIn('carrierPresent', self.score()['exact'])
        self.scene[index+2] = 2
        self.assertEqual(1, self.score()['exact']['carrierPosition'])
        carrier['y'] += 1
        self.assertEqual(1, self.score()['firstMismatch']['carrierPosition'])
        carrier['y'] -= 1
        self.scene[index+1:index+3] = bytes([2, 0])
        self.assertEqual(1, self.score()['exact']['carrierPosition'])
        carrier['MarkedToRemove'] = True
        self.assertEqual(1, self.score()['firstMismatch']['carrierPosition'])

    def test_player_shots_include_fractions_impact_and_pending_removal(self):
        index = SIZE + 0x1228
        self.scene[index:index+11] = bytes([1, 8, 0, 0, 192, 196, 22, 0, 122, 1, 1])
        shot = dict(type='BusterSemiCharged', MarkedToRemove=False,
                    x=5828*65536+192*256, y=378*65536, sprite=None)
        self.trace['entities'] = [shot]
        self.assertEqual(1, self.score()['exact']['busterPositions'])
        shot['x'] += 1
        self.assertEqual(1, self.score()['firstMismatch']['busterPositions'])
        shot['x'] -= 1
        shot['type'] = 'BusterLemon'
        self.assertEqual(0, self.score()['exact']['busterPositions'])
        self.scene[index] = 0
        self.assertEqual(0, self.score()['exact']['busterPositions'])
        shot['MarkedToRemove'] = True
        self.assertNotIn('busterPresent', self.score()['exact'])

    def test_road_shell_hidden_frame_and_fraction(self):
        index = SIZE + 0xE68
        self.scene[index:index+11] = bytes([1, 2, 0, 0, 40, 1, 0, 152, 2, 0, 0x12])
        self.scene[index+23] = 0x9D
        shell = dict(type='RoadAttackerBody', MarkedToRemove=False, x=296*256, y=664*256,
                     sprite=dict(Visible=False, frame=29))
        self.trace['entities'] = [shell]
        self.assertEqual(1, self.score()['exact']['roadShellsSample'])
        shell['sprite']['Visible'] = True
        self.assertEqual(1, self.score()['firstMismatch']['roadShellsSample'])
        self.scene[index+14] = 0x81
        self.assertEqual(1, self.score()['exact']['roadShellsSample'])
        shell['sprite']['frame'] = 28
        self.assertEqual(0, self.score()['exact']['roadShellsSample'])
        shell['sprite']['frame'] = 29
        shell['y'] -= 1
        self.assertEqual(0, self.score()['exact']['roadShellsSample'])

    def test_road_shot_fraction_and_initialization(self):
        index = SIZE + 0x1428
        self.scene[index:index+11] = bytes([1, 0, 0, 0, 40, 1, 0, 152, 2, 0, 10])
        shot = dict(type='RoadAttackerShot', MarkedToRemove=False, Spawning=True,
                    x=296*256, y=664*256, sprite=dict(Visible=True, vx=0))
        self.trace['entities'] = [shot]
        self.assertEqual(1, self.score()['exact']['roadShotsSample'])
        self.scene[index+1] = 2
        self.scene[index+27] = 252
        self.assertEqual(1, self.score()['firstMismatch']['roadShotsSample'])
        shot['Spawning'] = False
        self.assertEqual(0, self.score()['exact']['roadShotsSample'])
        shot['sprite']['vx'] = -4*65536
        self.assertEqual(1, self.score()['exact']['roadShotsSample'])
        shot['x'] -= 1
        self.assertEqual(0, self.score()['exact']['roadShotsSample'])

    def test_reordered_trace_fails(self):
        self.trace['frame'] = 0
        with self.assertRaisesRegex(ValueError, 'Out-of-order'):
            self.score()
