"""Iceless platform lifecycle tests use the retained read-only reference and synthetic host snapshots."""
import gzip
from pathlib import Path
import unittest

from run_x1_validated_replay import verify_actors, verify_volley, verify_small_effects, verify_heart, verify_splitters, verify_player_pose


class IcelessPlatformTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        source = Path(__file__).resolve().parents[2] / 'docs/parity/iceless/native/scene.bin.gz'
        cls.scene = gzip.decompress(source.read_bytes())

    def test_top_climb_holds_its_second_cell_through_the_idle_request(self):
        player = dict(air=None, WallJumpAge=0, dash=None, request=None, stand=None, walk=None,
                      sequence='TopLadderClimbing', state='TOP_LADDER_CLIMB')
        sample = dict(playerState=player)
        for frame, tick in ((54, 0), (61, 3), (62, 4), (66, 7)):
            player['tick'] = tick
            self.assertEqual('climb', verify_player_pose(frame, sample, self.scene))
            player['tick'] = tick ^ 4
            with self.subTest(frame=frame), self.assertRaisesRegex(ValueError, 'climb'):
                verify_player_pose(frame, sample, self.scene)

        pose = dict(Image=0x49, Sequence='TopLadderClimbing', Index=4)
        player.update(state='STAND', sequence='Stand', tick=1, request=pose)
        self.assertEqual('request', verify_player_pose(67, sample, self.scene))
        for bad in (None, dict(pose, Image=0), dict(pose, Sequence='Stand'), dict(pose, Index=0)):
            player['request'] = bad
            with self.subTest(bad=bad), self.assertRaisesRegex(ValueError, 'climb'):
                verify_player_pose(67, sample, self.scene)
        player.update(request=None, stand=dict(Image=0, Ticks=79))
        self.assertEqual('stand', verify_player_pose(68, sample, self.scene))

    def test_ladder_poses_and_preparation_are_checked_even_when_the_state_changes(self):
        player = dict(air=None, WallJumpAge=0, dash=None, request=None, stand=None, slide=None, walk=None)
        sample = dict(playerState=player)
        for frame, state, sequence, tick, kind in (
                (0, 'LADDER', 'LadderMoving', 0, 'ladder'),
                (53, 'TOP_LADDER_CLIMB', 'LadderMoving', 0, 'ladder'),
                (74, 'PRE_WALK', 'PreWalking', 1, 'prewalk'),
                (77, 'PRE_WALK', 'PreWalking', 4, 'prewalk')):
            player.update(state=state, sequence=sequence, tick=tick)
            self.assertEqual(kind, verify_player_pose(frame, sample, self.scene))
            player['sequence'] = 'Stand'
            with self.subTest(frame=frame), self.assertRaisesRegex(ValueError, 'ladder|pre-walk'):
                verify_player_pose(frame, sample, self.scene)

    def test_slide_and_kick_cover_the_request_initialization_and_impulse(self):
        player = dict(air=None, WallJumpAge=0, dash=None, request=None, stand=None, walk=None, slide=None)
        sample = dict(playerState=player)
        player['request'] = dict(Image=0x19, Sequence='GoingUp', Index=0)
        self.assertEqual('request', verify_player_pose(123, sample, self.scene))
        player['request'] = None
        for frame, image, index in ((124, 0x27, 0), (128, 0x27, 0), (129, 0x28, 5)):
            player['slide'] = dict(Image=image, Sequence='WallSliding', Index=index)
            self.assertEqual('slide', verify_player_pose(frame, sample, self.scene))
            player['slide']['Index'] = 11
            with self.subTest(frame=frame), self.assertRaisesRegex(ValueError, 'slide'):
                verify_player_pose(frame, sample, self.scene)
        player['slide'] = None
        for frame, age, image, ticks in ((130, 2, 0x2A, 3), (133, 5, 0x2B, 255), (134, 6, 0x2B, 255),
                                         (141, 13, 0x2B, 248), (151, 1, 0x1A, 3), (175, 1, 0x19, 1)):
            player.update(WallJumpAge=age, air=dict(Image=image, Ticks=ticks))
            self.assertEqual('air', verify_player_pose(frame, sample, self.scene))
            player['air']['Ticks'] -= 1
            with self.subTest(frame=frame), self.assertRaisesRegex(ValueError, 'timer'):
                verify_player_pose(frame, sample, self.scene)

    def test_landing_uses_the_three_tick_cell_and_the_held_idle_request(self):
        player = dict(air=None, WallJumpAge=0, dash=None, request=None, stand=None, walk=None)
        sample = dict(playerState=player)
        for frame, image, index, ticks, cursor in (
                (324, 0x1C, 0, 2, 0xA3DC), (325, 0x1C, 0, 1, 0xA3DC), (326, 0x1D, 2, 3, 0xA3DF)):
            pose = dict(Image=image, Ticks=ticks, Cursor=cursor, Sequence='Landing', Index=index)
            player['landing'] = pose
            self.assertEqual('landing', verify_player_pose(frame, sample, self.scene))
            for field in ('Image', 'Index', 'Ticks', 'Cursor'):
                with self.subTest(frame=frame, field=field), self.assertRaisesRegex(ValueError, 'landing'):
                    player['landing'] = dict(pose, **{field: pose[field] + 1})
                    verify_player_pose(frame, sample, self.scene)
        player.update(landing=None, request=dict(Image=0x1D, Sequence='Landing', Index=2))
        self.assertEqual('request', verify_player_pose(327, sample, self.scene))

    def test_rising_cell_starts_full_after_kicks_but_counts_immediately_on_fall(self):
        for frame, ticks in ((142, 4), (164, 4), (188, 4), (219, 4), (146, 3), (229, 2), (318, 2)):
            player = dict(air=dict(Image=0x19, Ticks=ticks), WallJumpAge=14 if ticks == 4 else 0,
                          dash=None, request=None, stand=None, walk=None)
            sample = dict(playerState=player)
            self.assertEqual(verify_player_pose(frame, sample, self.scene), 'air')
            for replacement, field in ((dict(Image=0x19, Ticks=ticks - 1), 'timer'),
                                       (dict(Image=0x18, Ticks=ticks), 'image')):
                player['air'] = replacement
                with self.subTest(frame=frame, field=field), self.assertRaisesRegex(ValueError, field):
                    verify_player_pose(frame, sample, self.scene)
            if player['WallJumpAge']:
                player['air'] = None
                with self.assertRaisesRegex(ValueError, 'exit pose'):
                    verify_player_pose(frame, sample, self.scene)

    def splitter(self, frame):
        events = []
        if frame >= 122:
            events.append(dict(slot=0x1D08, type='ChangeDynamicPropertyTrigger', Alive=frame > 122,
                               Spawning=frame == 122, x=1534, y=920,
                               line=dict(property='OBJECT_TILE', Forward=7, Backward=8, orientation='VERTICAL')))
        return dict(controllers=events, objectTile=7, backgroundTile=0, palette=1)

    def test_splitter_lifecycle_survives_collection(self):
        self.assertEqual(sum(verify_splitters(i, self.splitter(i), self.scene) for i in range(419)), 297)

    def test_resource_selectors_match_even_before_spawn_and_during_the_freeze(self):
        for frame in (0, 121, 122, 123, 229, 318, 418):
            for field, value in (('objectTile', 4), ('backgroundTile', 1), ('palette', 0)):
                sample = self.splitter(frame)
                sample[field] = value
                with self.subTest(frame=frame, field=field), self.assertRaisesRegex(ValueError, field):
                    verify_splitters(frame, sample, self.scene)

    def test_splitter_rejects_early_late_duplicate_misplaced_or_inverted_events(self):
        for frame, other in ((121, 122), (122, 121), (122, 123), (123, 122), (418, 121)):
            with self.subTest(frame=frame, other=other), self.assertRaisesRegex(ValueError, str(frame)):
                verify_splitters(frame, self.splitter(other), self.scene)
        for field in ('duplicate', 'slot', 'x', 'y', 'line'):
            sample = self.splitter(319)
            event = sample['controllers'][0]
            if field == 'duplicate':
                sample['controllers'].append(dict(event))
            elif field == 'line':
                event[field].update(Forward=8, Backward=7)
            else:
                event[field] += 1
            with self.subTest(field=field), self.assertRaisesRegex(ValueError, '319'):
                verify_splitters(319, sample, self.scene)

    def heart(self, frame):
        host = dict(freezing=str(229 <= frame <= 317), health_capacity=str(16 + (frame >= 313) + (frame >= 317)))
        if frame < 159 or frame > 318:
            return dict(actors=[]), host
        x = 1618
        y = {162: 874 + 55 / 256, 163: 871 + 110 / 256}.get(frame, 874 if frame < 162 else 871 + 220 / 256)
        active = frame >= 160
        actor = dict(type='HeartTank', nativeSlot=0x1628, Alive=active, Spawning=not active, MarkedToRemove=False,
                     Visible=163 <= frame <= 229, x=x, y=y, vx=0,
                     vy=0 if frame < 163 else 55 / 256 if frame == 163 else 110 / 256,
                     hitbox=dict(left=x-6, top=y-8, right=x+6, bottom=y+8),
                     heart=dict(Collected=frame >= 229, frame=min(66, max(0, frame - 162)) % 44))
        return dict(actors=[actor]), host

    def test_heart_admission_settling_and_all_suspended_updates(self):
        count = 0
        for frame in range(419):
            sample, host = self.heart(frame)
            count += verify_heart(frame, sample, self.scene, host)
        self.assertEqual(160, count)

    def test_rejects_a_late_draw_an_early_release_and_incorrect_frozen_states(self):
        for frame in (159, 160, 162, 163, 164, 206, 228, 229, 230, 308, 309, 313, 317, 318):
            fields = ['nativeSlot', 'Alive', 'Spawning', 'MarkedToRemove', 'x', 'y', 'vx', 'vy', 'type']
            if frame > 159:
                fields.extend(['Visible', 'heart.frame', 'heart.Collected', 'hitbox.top'])
            for key in fields:
                with self.subTest(frame=frame, key=key):
                    sample, host = self.heart(frame)
                    actor = sample['actors'][0]
                    if '.' in key:
                        section, key = key.split('.')
                        actor = actor[section]
                    old = actor[key]
                    actor[key] = 'SubTankItem' if key == 'type' else not old if isinstance(old, bool) else old + 1 / 256
                    with self.assertRaises(ValueError):
                        verify_heart(frame, sample, self.scene, host)
            for key in ('freezing', 'health_capacity'):
                with self.subTest(frame=frame, key=key):
                    sample, host = self.heart(frame)
                    host[key] = str(host[key] != 'True') if key == 'freezing' else '20'
                    with self.assertRaises(ValueError):
                        verify_heart(frame, sample, self.scene, host)
            with self.assertRaises(ValueError):
                verify_heart(frame, dict(actors=[]), self.scene, self.heart(frame)[1])
        with self.assertRaises(ValueError):
            verify_heart(319, self.heart(318)[0], self.scene, self.heart(319)[1])

    def small_effects(self, frame):
        actors = []
        for address in range(0x1928, 0x1D08, 32):
            start = frame * 8192 + address
            row = self.scene[start:start + 32]
            if not row[0]:
                continue
            kind = {49: "X1DashDust", 11: "X1MovementFlash", 16: "X1MovementFlash", 9: "TurnCannonSmoke"}[row[10]]
            actor = dict(type=kind, nativeSlot=address, Alive=True, Spawning=False, MarkedToRemove=False,
                         Visible=bool(row[14] & 128), x=int.from_bytes(row[4:7], 'little') / 256,
                         y=int.from_bytes(row[7:10], 'little') / 256)
            anim = dict(Image=row[23] & 127, Cursor=int.from_bytes(row[20:22], 'little'), Remaining=row[19])
            if kind == "X1MovementFlash":
                actor['movementEffect'] = dict(anim, WallKick=row[10] == 16, Flags=row[15])
            else:
                actor['smoke'] = anim
            if kind == "X1DashDust":
                actor['vy'] = -int.from_bytes(row[28:30], 'little', signed=True) / 256
            actors.append(actor)
        return dict(actors=actors)

    def test_every_small_slot_including_hidden_initializers_and_vacancies(self):
        checks = [verify_small_effects(f, self.small_effects(f), self.scene) for f in range(419)]
        self.assertEqual(217, sum(checks))

    def test_effects_cannot_claim_the_wrong_slot_height_or_animator(self):
        for frame in (83, 84, 85, 87, 98, 130, 132, 207, 399, 418):
            data = self.small_effects(frame)
            for i in range(len(data['actors'])):
                keys = ['nativeSlot', 'x', 'y', 'Alive', 'Spawning', 'MarkedToRemove', 'Visible']
                if 'vy' in data['actors'][i]:
                    keys.append('vy')
                for key in keys:
                    with self.subTest(frame=frame, index=i, key=key):
                        sample = self.small_effects(frame)
                        actor = sample['actors'][i]
                        value = actor[key]
                        actor[key] = not value if isinstance(value, bool) else value + 1 / 256
                        with self.assertRaises(ValueError):
                            verify_small_effects(frame, sample, self.scene)
                name = 'movementEffect' if 'movementEffect' in data['actors'][i] else 'smoke'
                for key in data['actors'][i][name]:
                    sample = self.small_effects(frame)
                    sample['actors'][i][name][key] += 1
                    with self.assertRaises(ValueError):
                        verify_small_effects(frame, sample, self.scene)

    def test_attachment_is_not_allowed_to_outlive_its_terminal_flag(self):
        sample = self.small_effects(99)
        sample['actors'].append(self.small_effects(98)['actors'][1])
        with self.assertRaises(ValueError):
            verify_small_effects(99, sample, self.scene)

    def sample(self, frame):
        actors = []
        for address, kind in ((0xE68, 'BoomerKuwangerElevator'), (0xEA8, 'HoverPlatform'), (0xEE8, 'TurnCannon')):
            start = frame * 8192 + address
            raw = self.scene[start:start + 64]
            if raw[0]:
                actors.append(dict(type=kind, nativeSlot=address, nativePhase=raw[2],
                                   Alive=bool(raw[1]), Spawning=not raw[1], MarkedToRemove=False,
                                   x=int.from_bytes(raw[4:7], 'little') / 256,
                                   y=int.from_bytes(raw[7:10], 'little') / 256,
                                   vx=int.from_bytes(raw[26:28], 'little', signed=True) / 256,
                                   vy=-int.from_bytes(raw[28:30], 'little', signed=True) / 256,
                                   direction='RIGHT' if raw[17] & 64 else 'LEFT'))
        if frame >= 318:
            turning = frame < 367
            actors[-1]['cannon'] = dict(state='TURNING_TO_SHOT_DIAGONALLY' if turning else 'SHOOTING_DIAGONALLY',
                                         animation='TurningToShotDiagonallyMobile' if turning else 'ShootingDiagonallyMobile',
                                         frame=frame - (318 if turning else 367))
        return dict(frame=frame, actors=actors)

    def test_cannon_must_not_advance_again_after_selecting_its_image(self):
        for frame in (318, 325, 333, 341, 349, 357, 365, 366, 367, 398, 399, 403, 404, 418):
            sample = self.sample(frame)
            sample['actors'][2]['cannon']['frame'] += 1
            with self.subTest(frame=frame), self.assertRaisesRegex(ValueError, 'cannon animation'):
                verify_actors(frame, sample, self.scene)

    def volley(self, frame):
        sample = self.sample(frame)
        for slot in (0x1428, 0x1468, 0x1928, 0x1948):
            offset = frame * 8192 + slot
            raw = self.scene[offset:offset + 32]
            if not raw[0] or raw[10] not in (0x27, 9):
                continue
            smoke = raw[10] == 9
            entry = dict(type='TurnCannonSmoke' if smoke else 'TurnCannonShot', nativeSlot=slot,
                         Alive=bool(raw[1]), Spawning=not raw[1], MarkedToRemove=False,
                         x=int.from_bytes(raw[4:7], 'little') / 256, y=int.from_bytes(raw[7:10], 'little') / 256,
                         vx=int.from_bytes(raw[26:28], 'little', signed=True) / 256,
                         vy=-int.from_bytes(raw[28:30], 'little', signed=True) / 256)
            if smoke:
                entry['smoke'] = dict(Image=raw[23] & 127, Remaining=raw[19],
                                      Cursor=int.from_bytes(raw[20:22], 'little'))
            sample['actors'].append(entry)
        return sample

    def test_both_muzzles_are_active_while_both_projectiles_are_still_pending(self):
        for frame in range(419):
            verify_volley(frame, self.volley(frame), self.scene)
        actors = self.volley(399)['actors'][-4:]
        self.assertEqual([(s['Alive'], s['x'], s['y']) for s in actors],
                         [(False, 1430.1875, 724.84375), (False, 1448.25, 724.53125),
                          (True, 1427, 721.5), (True, 1451, 721.75)])

    def test_wrong_projectile_phase_movement_speed_or_fraction_fails(self):
        for frame, slot in ((399, 0x1428), (400, 0x1428), (401, 0x1468), (416, 0x1468),
                            (399, 0x1928), (418, 0x1948)):
            for key in ('Alive', 'Spawning', 'nativeSlot', 'x', 'y', *(() if slot >= 0x1928 else ('vx', 'vy'))):
                data = self.volley(frame)
                actor = next(a for a in data['actors'] if a['nativeSlot'] == slot)
                actor[key] = not actor[key] if isinstance(actor[key], bool) else actor[key] + 1 / 256
                with self.subTest(frame=frame, slot=slot, key=key), self.assertRaisesRegex(ValueError, str(frame)):
                    verify_volley(frame, data, self.scene)

    def test_rejects_late_smoke_and_lingering_offscreen_shots(self):
        for frame, slot in ((399, 0x1928), (401, 0x1428), (417, 0x1468)):
            data = self.volley(frame)
            if frame == 399:
                data['actors'] = [a for a in data['actors'] if a['nativeSlot'] != slot]
            else:
                data['actors'].extend(a for a in self.volley(frame - 1)['actors'] if a['nativeSlot'] == slot)
            with self.subTest(frame=frame), self.assertRaisesRegex(ValueError, str(frame)):
                verify_volley(frame, data, self.scene)

    def test_smoke_image_timer_and_cursor_must_match_for_each_barrel(self):
        for key in ('Image', 'Remaining', 'Cursor'):
            for index in (-2, -1):
                data = self.volley(417)
                data['actors'][index]['smoke'][key] += 1
                with self.subTest(key=key, index=index), self.assertRaisesRegex(ValueError, 'animation'):
                    verify_volley(417, data, self.scene)

    def test_complete_lift_occupancy_platform_release_turnaround_and_pause(self):
        for frame in range(419):
            verify_actors(frame, self.sample(frame), self.scene)
        for frame, x in ((229, 1462.2109375), (317, 1462.2109375), (318, 1462.2109375),
                         (335, 1487.7109375), (336, 1487.2109375), (368, 1439.2109375), (418, 1439.2109375)):
            self.assertEqual(x, self.sample(frame)['actors'][1]['x'])

    def test_lift_slot_phase_position_and_uninterrupted_occupancy_are_required(self):
        for frame in (0, 229, 318, 418):
            for field, value in (('x', 1409), ('y', 2767), ('nativePhase', 0),
                                 ('nativeSlot', 0xEA8), ('Alive', False), ('MarkedToRemove', True)):
                sample = self.sample(frame)
                sample['actors'][0][field] = value
                with self.subTest(frame=frame, field=field), self.assertRaisesRegex(ValueError, str(frame)):
                    verify_actors(frame, sample, self.scene)

    def test_rejects_early_missing_still_pending_or_duplicate_actors(self):
        for frame, index, action in ((228, 1, 'early'), (229, 1, 'missing'), (317, 1, 'release'),
                                     (317, 2, 'early'), (318, 1, 'pending'), (318, 2, 'pending'),
                                     (319, 1, 'duplicate'), (336, 2, 'missing'), (418, 0, 'duplicate')):
            sample = self.sample(frame)
            actors = sample['actors']
            if action == 'early':
                actors.append(self.sample(frame + 1)['actors'][index])
            elif action == 'missing':
                actors.pop(index)
            elif action == 'duplicate':
                actors.append(dict(actors[index]))
            else:
                actors[index].update(Alive=action == 'release', Spawning=action == 'pending')
            with self.subTest(frame=frame, action=action), self.assertRaisesRegex(ValueError, str(frame)):
                verify_actors(frame, sample, self.scene)

    def test_platform_and_cannon_keep_independent_fractional_positions_and_slots(self):
        for frame in (229, 317, 318, 319, 335, 336, 337, 368, 369, 418):
            for index in ((1,) if frame < 318 else (1, 2)):
                for field in ('x', 'y', 'nativeSlot', 'type'):
                    sample = self.sample(frame)
                    actor = sample['actors'][index]
                    actor[field] = 'Other' if field == 'type' else 0 if field == 'nativeSlot' else int(actor[field])
                    with self.subTest(frame=frame, index=index, field=field), self.assertRaisesRegex(ValueError, str(frame)):
                        verify_actors(frame, sample, self.scene)

    def test_queued_moving_and_paused_platforms_keep_their_own_speed(self):
        for frame in (229, 317, 318, 335, 336, 368, 369, 418):
            for field in ('vx', 'vy'):
                sample = self.sample(frame)
                sample['actors'][1][field] += 1 / 256
                with self.subTest(frame=frame, field=field), self.assertRaisesRegex(ValueError, 'velocity'):
                    verify_actors(frame, sample, self.scene)

    def test_cannon_reverses_at_336_and_keeps_facing_during_pause(self):
        for frame, wrong in ((318, 'RIGHT'), (335, 'RIGHT'), (336, 'LEFT'), (369, 'LEFT'), (418, 'LEFT')):
            sample = self.sample(frame)
            sample['actors'][2]['direction'] = wrong
            with self.subTest(frame=frame), self.assertRaisesRegex(ValueError, 'TurnCannon'):
                verify_actors(frame, sample, self.scene)

    def test_wrong_frame_or_slot_reuse_fails_even_if_correct_actor_remains(self):
        with self.assertRaisesRegex(ValueError, 'frame'):
            verify_actors(319, self.sample(318), self.scene)
        sample = self.sample(340)
        sample['actors'].append(dict(sample['actors'][0], type='Other'))
        with self.assertRaisesRegex(ValueError, '340'):
            verify_actors(340, sample, self.scene)


if __name__ == '__main__':
    unittest.main()
