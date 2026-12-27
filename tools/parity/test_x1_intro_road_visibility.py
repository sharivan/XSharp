"""Detached slabs have a narrower display window than their lifetime."""

import unittest

from compare_x1_intro import check_road_draws
from x1_intro_road_visibility import audit_road_draws


class IntroRoadVisibilityTests(unittest.TestCase):
    def setUp(self):
        self.frame = bytearray(8192)

    def actor(self, slot, kind, phase, x=256, y=392, visible=False):
        row = memoryview(self.frame)[slot:slot + 48]
        row[0], row[1], row[10], row[14] = 1, phase, kind, 0x81 if visible else 0
        row[4:7] = (x * 256 + 5).to_bytes(3, 'little')
        row[7:10] = (y * 256 + 7).to_bytes(3, 'little')
        row[39] = 1
        return dict(type='BeeBladerDeck' if kind == 8 else 'HighwayCollapse',
                    x=(x * 256 + 5) << 8, y=(y * 256 + 7) << 8, Spawning=not phase,
                    MarkedToRemove=False, highway=dict(Mode=phase),
                    sprite=dict(Visible=visible, hp=1 << 16, vx=0, vy=0))

    def test_pending_deck_keeps_stale_position_and_hidden_flag(self):
        deck = self.actor(0x1628, 8, 0)
        self.frame[0x1628 + 28:0x1628 + 30] = bytes.fromhex('00 fb')
        deck['sprite']['vy'] = -1280 << 8
        self.assertEqual((1, 0, True), audit_road_draws([deck], self.frame, 8))
        for obj, field in [(deck, 'x'), (deck, 'y'), (deck['sprite'], 'hp'),
                           (deck['sprite'], 'vx'), (deck['sprite'], 'vy')]:
            with self.subTest(field=field):
                obj[field] += 1
                self.assertFalse(audit_road_draws([deck], self.frame, 8)[2])
                obj[field] -= 1
        deck['Spawning'] = False
        self.assertFalse(audit_road_draws([deck], self.frame, 8)[2])
        deck['Spawning'] = True
        deck['sprite']['Visible'] = True
        self.assertEqual((1, 0, False), audit_road_draws([deck], self.frame, 8))
        deck['MarkedToRemove'] = True
        self.assertEqual((1, 0, False), audit_road_draws([deck], self.frame, 8))

    def test_initialized_deck_checks_hp_and_draw_flag(self):
        deck = self.actor(0x1628, 8, 2)
        self.assertEqual((1, 0, True), audit_road_draws([deck], self.frame, 8))
        for obj, field in [(deck, 'x'), (deck, 'y'), (deck['sprite'], 'hp'),
                           (deck['sprite'], 'vx'), (deck['sprite'], 'vy')]:
            with self.subTest(field=field):
                obj[field] += 1
                self.assertFalse(audit_road_draws([deck], self.frame, 8)[2])
                obj[field] -= 1
        self.frame[0x1628 + 14] = 0x81
        self.assertFalse(audit_road_draws([deck], self.frame, 8)[2])
        deck['sprite']['Visible'] = True
        self.assertEqual((1, 1, True), audit_road_draws([deck], self.frame, 8))

    def test_detached_neighbors_cannot_exchange_visibility(self):
        one = self.actor(0x1628, 9, 4)
        two = self.actor(0x1658, 9, 8, x=320, visible=True)
        warning = self.actor(0x1688, 9, 6)
        actors = [two, warning, one]
        self.assertEqual((2, 1, True), audit_road_draws(actors, self.frame, 9))
        one['sprite']['Visible'], two['sprite']['Visible'] = True, False
        self.assertEqual((2, 1, False), audit_road_draws(actors, self.frame, 9))
        one['MarkedToRemove'] = True
        self.assertFalse(audit_road_draws(actors, self.frame, 9)[2])

    def test_lingering_hidden_entities_are_not_ignored(self):
        actor = self.actor(0x1628, 9, 12)
        self.frame[0x1628] = 0
        self.assertEqual((0, 0, False), audit_road_draws([actor], self.frame, 9))
        actor['MarkedToRemove'] = True
        self.assertEqual((0, 0, True), audit_road_draws([actor], self.frame, 9))

    def test_fresh_route_checks_both_decks_and_falling_tail(self):
        result = dict(clips=[])
        for label, occupied, visible in [('beeDeck', 64, 51), ('beeDeck', 57, 44), ('fallingRoad', 262, 223)]:
            exact = {label + 'Present': occupied, label + 'Visible': visible, label + 'DrawState': occupied}
            result['clips'].append(dict(runs=dict(transfers0=dict(exact=exact, firstMismatch={}))))
        check_road_draws(result)
        for clip, actor in enumerate(('beeDeck', 'beeDeck', 'fallingRoad')):
            run = result['clips'][clip]['runs']['transfers0']
            for suffix in ('Present', 'Visible', 'DrawState'):
                run['exact'][actor + suffix] -= 1
                with self.assertRaisesRegex(ValueError, actor):
                    check_road_draws(result)
                run['exact'][actor + suffix] += 1
            run['firstMismatch'][actor + 'DrawState'] = 1
            with self.assertRaisesRegex(ValueError, actor):
                check_road_draws(result)
            run['firstMismatch'].clear()
