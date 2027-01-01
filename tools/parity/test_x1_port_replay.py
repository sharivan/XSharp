"""Preserve the boundary between X1 port samples and actual movie input."""
import hashlib
import unittest

from movie_scene_actors_x1 import POOLS
import x1_port_replay as port


class PortReplayTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.report = port.scene.document(port.OUTPUT)

    def test_retained_digests_overlap_and_controls(self):
        self.assertIs(self.report['wholeSceneParity'], False)
        self.assertEqual(self.report['byFieldOrder'], list(port.COUNTS))
        self.assertEqual(self.report['modeledInitialPlacements'], {'walls': [22, 25, 28]})
        self.assertEqual(self.report['controlledInputs'], {'capsule': 662})
        self.assertEqual(self.report['excludedResetStates'], {'ride': 15})
        self.assertEqual(set(self.report['routes']), set(port.ROUTES))
        expected = dict(walls=1150, iceless=419, opening=3830, capsule=1610, ride=5413)
        for key, route in self.report['routes'].items():
            with self.subTest(route=key):
                raw = port.capture(key)
                self.assertEqual(route['clips'], list(port.ROUTES[key]))
                self.assertEqual(route['states'], expected[key])
                self.assertEqual(route['sceneSha256'], hashlib.sha256(raw).hexdigest())
                pad = port.inputs(raw, key)
                self.assertEqual(len(pad), route['states'])
                self.assertIsNone(pad[0])
                self.assertIn('partial savestate import', route['unmapped'])
                self.assertIn('remaining global state', route['unmapped'])
                if key == 'capsule':
                    self.assertEqual(pad[946], pad[947])
                    self.assertNotEqual(pad[947], 0)
                    self.assertEqual(pad[948:1609], [0] * 661)

    def test_layers_cover_each_submitted_owner_and_keep_unavailable_visits_separate(self):
        for key, player, actors, unavailable in (
            ('iceless', 419, 259, 848), ('walls', 1150, 176, 1160),
            ('opening', 3702, 11417, 3929), ('capsule', 1610, 5274, 1323),
            ('ride', 5111, 17575, 9495),
        ):
            route = self.report['routes'][key]
            with self.subTest(route=key):
                layers = route['layers']
                self.assertEqual(layers['byField']['player'], [player, 0, route['states'] - player])
                self.assertEqual(layers['equal'], player + actors)
                self.assertEqual(layers['unavailable'], unavailable + route['states'] - player)
                self.assertEqual((layers['different'], layers['firstDifference']), (0, {}))
                for i, field in enumerate(port.COUNTS):
                    self.assertEqual(layers[field], sum(v[i] for v in layers['byField'].values()))
        ride = self.report['routes']['ride']['layers']['byField']
        self.assertEqual(ride['enemy'], [3834, 0, 7428])
        self.assertEqual(ride['effect'], [8296, 0, 1977])
        self.assertEqual(ride['item'], [1999, 0, 36])

    def test_penguin_children_keep_the_parent_and_animation_on_the_last_dispatch(self):
        children = self.report['routes']['ride']['pools']['child']
        self.assertEqual((children['occupied'], children['matched'], children['emptyLinked']), (2394, 2394, 0))
        self.assertEqual((children['fields']['equal'], children['fields']['different']), (32811, 0))
        counts = children['fields']['byField']
        for field in ('position', 'lifecycle'):
            self.assertEqual(counts[field], [2394, 0, 0])
        for field in ('bossLink', 'phase', 'parameter'):
            self.assertEqual(counts[field], [1230 + 1092 + 47, 0, 0])
        for field in ('image', 'imageTimer', 'animationCursor', 'animationFlags', 'visible'):
            self.assertEqual(counts[field], [2356, 0, 0])
        self.assertEqual(counts['queue'], [2332, 0, 0])

    def test_same_plane_order_counts_pairs_without_reusing_old_pointer_lists(self):
        for key, expected in {
                'iceless': (298, 0, 220, None),
                'walls': (176, 0, 88, None),
                'opening': (25625, 0, 7618, None),
                'capsule': (6097, 0, 15284, None),
                'ride': (42090, 0, 23338, None),
        }.items():
            with self.subTest(route=key):
                counts = self.report['routes'][key]['order']
                self.assertEqual(tuple(counts[k] for k in port.COUNTS), expected[:3])
                self.assertEqual(counts.get('firstDifference', {}).get('frame'), expected[3])
                self.assertLess(counts['firstUnavailable']['frame'], self.report['routes'][key]['states'])

    def test_ordinary_sweep_is_only_a_prediction_for_empty_lists(self):
        for key, result in self.report['routes'].items():
            with self.subTest(route=key):
                self.assertEqual(result['sweepProjection'], dict(consistent=result['order']['unavailable'],
                                                                inverted=0, excluded=0))

    def test_sweep_does_not_consume_old_pointers_or_replace_a_measured_result(self):
        memory = bytearray(port.scene.SIZE * 2)
        low, high, enemy = 0x1228, 0x1268, 0x0E68
        projection = port.SweepProjection(memory)
        memory[0x960:0x964] = bytes.fromhex('68 12 28 12')
        projection(0, low, high, 0, 1)  # measured, never included
        projection(0, low, high, None, 1)
        projection(0, high, low, None, 0)
        projection(0, enemy, high, None, 0)  # enemy sweep follows all shots
        projection(1, low, high, None, 0)
        self.assertEqual(projection.counts, dict(consistent=3, inverted=1, excluded=0,
                                                firstInversion=dict(frame=1, address=low, peer=high)))
        memory[0xE8] = 1
        projection(0, low, high, None, 1)
        memory[0xE8] = 33
        projection(0, low, high, None, 1)
        memory[0xE8] = 0
        projection(0, low, high, None, None)
        projection(0, low + 1, high, None, 1)
        projection(0, low, 0xBA8, None, 1)
        memory[low + 18] = 2
        projection(0, low, high, None, 1)
        memory[low + 18] = memory[high + 18] = 0x0C
        projection(0, low, high, None, 1)
        memory[low + 18], memory[high + 18] = 0xFF, 0x0A
        projection(0, low, high, None, 1)
        self.assertEqual(projection.counts['excluded'], 7)
        self.assertEqual(projection.counts['consistent'], 4)

    def test_opening_bat_trails_keep_their_slots_and_animation_clocks(self):
        route = self.report['routes']['opening']
        effects = route['pools']['effect']
        self.assertEqual((effects['occupied'], effects['matched'], effects['unlinked']), (5532, 5532, 0))
        self.assertEqual(effects['firstMismatch'], {})
        self.assertEqual((effects['selectorMismatch'], effects['emptyLinked']), (0, 0))
        self.assertEqual(effects['fields']['different'], 0)
        for field in ('image', 'imageTimer', 'animationCursor', 'animationFlags'):
            self.assertEqual(effects['fields']['byField'][field], [3918 + 18 + 127, 0, 0])
        self.assertEqual(route['layers']['byField']['effect'], [4036, 0, 1369])
        # READY belongs to the stage task, including the blink. Its +$0E
        # does not imply that the HUD submitted a visible object tile.
        for field in ('enabled', 'delay'):
            self.assertEqual(effects['fields']['byField'][field], [127, 0, 0])
        raw = port.capture('opening')
        for sample in range(128):
            start = sample * 8192 + 0x1CE8
            self.assertEqual(raw[start], int(sample < 127))
            if sample < 127:
                self.assertEqual(raw[start + 10:start + 12], bytes((10, 0)))

    def test_every_occupied_record_has_one_owner_and_one_selector(self):
        total = 0
        for name, route in self.report['routes'].items():
            for pool, values in route['pools'].items():
                with self.subTest(route=name, pool=pool):
                    total += values['occupied']
                    self.assertEqual(values['matched'], values['occupied'])
                    self.assertEqual(values['emptyLinked'], 0)
                    self.assertEqual(values['fields']['different'], 0)
                    self.assertEqual(values['fields']['unavailable'], 0)
        self.assertEqual(total, 71099)
        owners = [values for route in self.report['routes'].values() for values in route['pools'].values()]
        self.assertEqual(sum(item['fields']['equal'] for item in owners), 553703)
        enemies = self.report['routes']['opening']['pools']['enemy']['fields']['byField']
        for key in ('actionTimer', 'regenerationTimer'):
            self.assertEqual(enemies[key], [441, 0, 0])
        shots = self.report['routes']['ride']['pools']['shot']['fields']['byField']
        for key in ('animationCursor', 'animationFlags', 'imageTimer'):
            self.assertEqual(shots[key], [318, 0, 0])
        effects = self.report['routes']['ride']['pools']['effect']['fields']
        self.assertEqual(effects['byField']['source'], [6 + 22, 0, 0])
        self.assertEqual(effects['byField']['position'], [10273, 0, 0])
        self.assertEqual(effects['byField']['animationCursor'], [7669, 0, 0])

    def test_each_hardware_button_has_its_own_host_bit(self):
        for i, button in enumerate('B Y Select Start Up Down Left Right A X L R'.split()):
            with self.subTest(button=button):
                raw = bytearray(2 * port.scene.SIZE)
                for address in (0xA7, 0xAB):
                    start = port.scene.SIZE + address
                    raw[start:start + 2] = (0x8000 >> i).to_bytes(2, 'little')
                self.assertEqual(port.inputs(raw, 'iceless'), [None, port.scene.BUTTONS[button]])

    def test_truncation_corrupt_edges_and_unexpected_takeover_are_rejected(self):
        for offset in (0xA9, 0xAB, 0x1F48):
            with self.subTest(offset=offset), self.assertRaises(ValueError):
                raw = bytearray(2 * port.scene.SIZE)
                raw[port.scene.SIZE + offset] = 1
                port.inputs(raw, 'iceless')
        with self.assertRaises(ValueError):
            port.inputs(bytes(port.scene.SIZE - 1), 'iceless')

    def test_every_pool_and_observation_is_accounted_for(self):
        for key, route in self.report['routes'].items():
            with self.subTest(route=key):
                pools = route['pools']
                self.assertEqual(set(pools), {name for name, *_ in POOLS})
                for pool in pools.values():
                    self.assertEqual(pool['occupied'], sum(pool[k] for k in port.OUTCOMES))
                    self.assertEqual(set(pool['firstMismatch']),
                                     {k for k in (*port.OUTCOMES[1:], 'emptyLinked') if pool[k]})
                self.assertEqual(len(route['globals']['byField']), 52)
                for values in route['globals']['byField'].values():
                    self.assertEqual(sum(values), route['states'])
                for group in [route['globals'], *(p['fields'] for p in pools.values())]:
                    by_field = group['byField']
                    for i, field in enumerate(port.COUNTS):
                        self.assertEqual(group[field], sum(v[i] for v in by_field.values()))
                    self.assertEqual(set(group['firstDifference']), {k for k, v in by_field.items() if v[1]})
                    for t in group['firstDifference'].values():
                        self.assertIn(t, range(route['states']))

    def test_kuwanger_heart_and_wall_control_keep_the_exact_observed_fields(self):
        for key, states, checks, occupied, fields in (
            ('iceless', 419, 17011, 1404, 8089), ('walls', 1150, 46068, 3546, 18645)
        ):
            route = self.report['routes'][key]
            player, pools = route['globals'], route['pools'].values()
            self.assertEqual((checks, 0), (player['equal'], player['different']))
            for field in ('motionCameraHealthRng', 'controllerFamily', 'image', 'imageTimer',
                          'bounds', 'requestedBounds', 'weaponMask', 'weaponEnergy'):
                self.assertEqual(player['byField'][field], [states, 0, 0])
            self.assertEqual(sum(p['occupied'] for p in pools), occupied)
            self.assertEqual(sum(p['matched'] for p in pools), occupied)
            self.assertEqual(sum(p['emptyLinked'] for p in pools), 0)
            self.assertEqual([sum(p['fields'][k] for p in pools) for k in port.COUNTS], [fields, 0, 0])

    def test_effective_and_requested_capsule_limits_cover_the_same_samples(self):
        for name, active, not_initialized in [('opening', 3702, 128), ('capsule', 1610, 0)]:
            metrics = self.report['routes'][name]['globals']['byField']
            self.assertEqual(metrics['requestedBounds'], [active, 0, not_initialized])
            self.assertEqual(metrics['bounds'], metrics['requestedBounds'])
            self.assertEqual(metrics['camera'], [active + not_initialized, 0, 0])

    def test_capsule_matches_each_occupied_slot_and_every_published_actor_field(self):
        route = self.report['routes']['capsule']
        pools = route['pools']
        self.assertEqual(9916, sum(p['occupied'] for p in pools.values()))
        for p in pools.values():
            self.assertEqual(p['occupied'], p['matched'])
            self.assertEqual(0, p['emptyLinked'])
        self.assertEqual([sum(p['fields'][k] for p in pools.values()) for k in port.COUNTS], [65336, 0, 0])
        for pool, fields in [('enemy', dict(phase=2896, animationCursor=2892, blinkRemaining=730, portrait=1203,
                                            reward=83, renderedImage=2710)),
                             ('effect', dict(windowPhase=655, windowExtent=653, growth=2778, targetY=2778,
                                             renderedImage=8))]:
            for key, count in fields.items():
                self.assertEqual(pools[pool]['fields']['byField'][key], [count, 0, 0], (pool, key))
        player = route['globals']['byField']
        self.assertEqual(player['controllerFamily'], [1610, 0, 0])

    def test_capsule_requests_and_active_actions_preserve_raw_player_state(self):
        for key, equal, unavailable in [('opening', 3702, 128), ('capsule', 1610, 0)]:
            with self.subTest(route=key):
                player = self.report['routes'][key]['globals']
                self.assertEqual(player['byField']['rawStateFamily'], [equal, 0, unavailable])
                self.assertEqual(player['firstDifference'], {})

    def test_released_capsule_hands_both_fractions_to_following_enemies_and_boss(self):
        pool = self.report['routes']['ride']['pools']['enemy']
        self.assertEqual(pool['occupied'], 11262)
        self.assertEqual(pool['matched'], pool['occupied'])
        self.assertEqual(pool['emptyLinked'], 0)
        self.assertEqual(pool['firstMismatch'], {})
        self.assertEqual([pool['fields'][key] for key in port.COUNTS], [106210, 0, 0])
        for name, count in dict(position=11262, lifecycle=11262, velocity=2548, animationCursor=5511,
                                imageTimer=5912, health=10905, phase=8782).items():
            self.assertEqual(pool['fields']['byField'][name], [count, 0, 0], name)

    def test_both_doors_preserve_live_locks_and_pending_graphics_until_the_event_pass(self):
        pool = self.report['routes']['ride']['pools']['event']
        self.assertEqual(pool['occupied'], 6569)
        self.assertEqual(pool['matched'], pool['occupied'])
        self.assertEqual(pool['emptyLinked'], 0)
        self.assertEqual(pool['firstMismatch'], {})
        self.assertEqual([pool['fields'][key] for key in port.COUNTS], [32122, 0, 0])
        for name, count in dict(lifecycle=6569, phase=6569, region=2296, position=4283,
                                forward=3947, backward=3947, side=3859, activation=326, target=326).items():
            self.assertEqual(pool['fields']['byField'][name], [count, 0, 0], name)

    def test_shared_item_slots_follow_the_marker_pickups_and_both_vertical_doors(self):
        pool = self.report['routes']['ride']['pools']['item']
        self.assertEqual(pool['occupied'], 4613)
        self.assertEqual(pool['matched'], 4613)
        self.assertEqual(pool['emptyLinked'], 0)
        self.assertEqual(pool['fields']['different'], 0)
        self.assertEqual(pool['fields']['unavailable'], 0)
        for name, count in dict(eventLink=2578, anchor=768, entrySpeed=768, velocity=247,
                                animationFrame=213, collected=242, bossLink=1788, pullRequest=1787,
                                travelTicks=1787, stormDirection=1787).items():
            self.assertEqual(pool['fields']['byField'][name], [count, 0, 0], name)

    def test_ride_release_supplies_no_extra_player_protection(self):
        values = self.report['routes']['ride']['globals']
        self.assertEqual(values['byField']['invincibilityTimer'], [3689, 0, 1724])
        self.assertNotIn('invincibilityTimer', values['firstDifference'])

    def test_victory_sets_the_clear_bit_without_refilling_and_fades_in_discrete_steps(self):
        values = self.report['routes']['ride']['globals']
        for key in ('weaponMask', 'brightness'):
            self.assertEqual(values['byField'][key], [5413, 0, 0], key)
        self.assertEqual(values['byField']['weaponEnergy'], [563, 0, 4850])

    def test_ride_player_action_agrees_independently_of_the_effective_controller(self):
        values = self.report['routes']['ride']['globals']
        self.assertEqual(values['byField']['rawStateFamily'], [3675, 0, 1738])
        self.assertEqual(values['firstDifference'], {})


if __name__ == '__main__':
    unittest.main()
