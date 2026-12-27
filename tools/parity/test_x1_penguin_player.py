import gzip
from pathlib import Path
import unittest

from audit_x1_penguin_player import controller_slots, mapped_actors, player_pose, record, state_category, vehicle_shake

ROOT = Path(__file__).resolve().parents[2] / 'docs' / 'parity'


def scene(clip, frame):
    with gzip.open(ROOT / ('penguin-stage-' + clip) / 'native' / 'scene.bin.gz') as stream:
        stream.seek(frame * 8192)
        return stream.read(8192)


class PenguinPlayerTests(unittest.TestCase):
    def test_walk_firing_wrap_uses_the_shot_row_and_remaining_ticks(self):
        for frame, index in [(186, 19), (187, 22), (188, 22), (189, 22), (190, 0), (193, 1)]:
            ram = scene('begin', frame)
            player = dict(walk=index, Shooting=frame >= 187, walkTimer=ram[0xBBB])
            self.assertEqual(player_pose(player), ('walk', ram[0xBBF], ram[0xBBB]))
        with self.assertRaises(ValueError):
            player_pose(dict(walk=2, Shooting=False, walkTimer=1))

    def test_slide_request_and_kick_do_not_use_the_background_animation_clock(self):
        for frame, state, age, key in [
            (1025, 'WALL_SLIDE', 0, 'request'), (1028, 'WALL_SLIDE', 1, 'slide'),
            (1029, 'WALL_SLIDE', 2, 'air'), (1033, 'WALL_JUMP', 6, 'air'),
            (1041, 'GOING_UP', 14, 'air')
        ]:
            ram = scene('cave', frame)
            player = dict(state=state, WallJumpAge=age, tick=0)
            player[key] = dict(Image=ram[0xBBF], Ticks=ram[0xBBB])
            self.assertEqual(state_category(player), ram[0xBAA])
            self.assertEqual(player_pose(player),
                             (key, ram[0xBBF], ram[0xBBB] if key == 'air' else None))
        self.assertEqual(player_pose(dict(tick=0)), (None, None, None))

    def test_prewalk_yields_to_the_request_and_landing_uses_the_controller_clock(self):
        player = dict(state='PRE_WALK', sequence='PreWalking', Shooting=False, tick=1)
        self.assertEqual(player_pose(player), ('prewalk', scene('begin', 160)[0xBBF], None))
        player['request'] = dict(Image=0)
        self.assertEqual(player_pose(player), ('request', scene('begin', 159)[0xBBF], None))
        for frame, image, ticks in ((320, 0x1C, 2), (321, 0x25, 1), (322, 0x26, 3)):
            player = dict(state='LAND', landing=dict(Image=image, Ticks=ticks), tick=1)
            ram = scene('post-capsule', frame)
            self.assertEqual(player_pose(player), ('landing', ram[0xBBF], ram[0xBBB]))

    def test_ride_shake_is_separate_from_tracking_and_dismount_is_immediate(self):
        for frame, pixels in ((83, 0), (84, 2), (85, 0), (162, 2), (169, 0)):
            self.assertEqual(vehicle_shake(scene('ride-armor', frame)), pixels)
        player = dict(state='STAND', WallJumpAge=0)
        actors = [dict(type='RideArmorRider', Alive=False, Spawning=True, MarkedToRemove=False),
                  dict(type='Player', Visible=False)]
        self.assertEqual(state_category(player, actors), scene('post-capsule', 663)[0xBAA])
        actors[0].update(Alive=True, Spawning=False)
        self.assertEqual(state_category(player, actors), scene('ride-armor', 140)[0xBAA])
        actors[0]['MarkedToRemove'] = True
        actors[1]['Visible'] = True
        player['state'] = 'JUMP'
        self.assertEqual(state_category(player, actors), scene('ride-armor', 141)[0xBAA])

    def test_invisible_bat_spawning_activation_multiplicity_and_subpixels(self):
        bat = dict(type='BattonBone', Alive=False, Spawning=True, MarkedToRemove=False,
                   Visible=False, x=1637, y=1104)
        before, active, diving = [scene('cave', frame) for frame in (157, 158, 191)]

        def compare(ram, *actors):
            original, host, _, _ = mapped_actors(ram, actors)
            return original == host

        self.assertTrue(compare(before, bat))
        self.assertFalse(compare(before, bat, bat))
        self.assertFalse(compare(active, bat))
        bat.update(Alive=True, Spawning=False)
        self.assertTrue(compare(active, bat))
        bat.update(x=1632.52734375, y=1106.2265625)
        self.assertTrue(compare(diving, bat))
        bat['x'] += 1 / 65536
        self.assertFalse(compare(diving, bat))

    def test_active_axe_max_uses_the_lumberjack_instead_of_the_placement_origin(self):
        ram = scene('begin', 294)
        body = dict(type='AxeMaxLumberjack', parent=8, x=501, y=1146,
                    Alive=True, Spawning=False, MarkedToRemove=False)
        root = dict(body, type='AxeMax', Index=8, x=469, y=1160)
        original, host, _, _ = mapped_actors(ram, [root, body])
        self.assertEqual(original['AxeMax', True, 501 * 256, 1146 * 256], 1)
        self.assertEqual(host['AxeMax', True, 501 * 256, 1146 * 256], 1)
        self.assertEqual(host.total(), 1)
        body['x'] -= 1
        _, moved, _, _ = mapped_actors(ram, [root, body])
        self.assertNotEqual(moved, host)
        # On death the slot reverts to the base while logs still regenerate.
        original, host, _, _ = mapped_actors(scene('begin', 365), [root])
        self.assertEqual((original & host).total(), 1)

    def test_nonvisual_controller_slots_include_pending_allocations(self):
        self.assertEqual(controller_slots(scene('cave', 48)), [(0x1D08, False, True)])
        self.assertEqual(controller_slots(scene('cave', 49)), [(0x1D08, True, False)])

    def test_an_unmapped_pose_is_neither_a_match_nor_a_difference(self):
        metrics = {}
        record(metrics, 'image', 0, 0, None)
        record(metrics, 'image', 1, 0, 0)
        record(metrics, 'image', 2, 0, 1)
        record(metrics, 'image', 3, 0, 2)
        image = metrics['image']
        self.assertEqual((image['exact'], image['different'], image['unmapped']), (1, 2, 1))
        self.assertEqual(image['firstDifference'], dict(frame=2, original=0, xsharp=1))
        self.assertEqual(image['firstUnmapped'], 0)


if __name__ == '__main__':
    unittest.main()
