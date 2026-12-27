"""Regression checks for X1's rescue NPC. WRAM velocity is positive upwards."""

import unittest

from compare_x1_intro import check_zero_motion
from x1_intro_zero import audit_zero


class IntroZeroTests(unittest.TestCase):
    def setUp(self):
        self.frame = bytearray(8192)
        self.slot = memoryview(self.frame)[0xEE8:0xF28]
        self.slot[0:4] = bytes((1, 2, 2, 2))
        self.slot[4:7] = (7159 * 256 + 64).to_bytes(3, 'little')
        self.slot[7:10] = (423 * 256 + 240).to_bytes(3, 'little')
        self.slot[10], self.slot[22], self.slot[23] = 0x33, 0x53, 0x81
        self.slot[26:28] = (1024).to_bytes(2, 'little')
        self.sprite = dict(zeroSequence='Intro', frame=1, Visible=False, vx=4 << 16, vy=0)
        self.ally = dict(type='Zero', Alive=True, Spawning=False, MarkedToRemove=False,
                         x=7159 * 65536 + 64 * 256, y=423 * 65536 + 240 * 256, sprite=self.sprite)

    def errors(self, held=None):
        checks = audit_zero([self.ally], self.frame, held)
        return {k for k, ok in checks.items() if not ok}

    def test_hidden_actor_checks_fractional_bits_and_stored_velocity(self):
        self.assertEqual(set(), self.errors())
        for obj, prop, metric in [(self.ally, 'x', 'zeroPosition'), (self.ally, 'y', 'zeroPosition'),
                                  (self.sprite, 'vx', 'zeroVelocity'), (self.sprite, 'vy', 'zeroVelocity')]:
            with self.subTest(prop=prop):
                obj[prop] += 1
                self.assertEqual({metric}, self.errors())
                obj[prop] -= 1
        self.sprite['Visible'] = True
        self.assertEqual({'zeroVisibility'}, self.errors())

    def test_pending_spawn_and_occupied_retirement(self):
        self.slot[1] = self.slot[2] = self.slot[3] = self.slot[23] = 0
        self.ally.update(Spawning=True, Alive=False)
        self.sprite.update(zeroSequence=None, frame=None)
        self.assertEqual(set(), self.errors())
        self.slot[1] = 2  # $88:A39C finishes before the first $88:A567 charge update.
        self.assertIn('zeroOccupancy', self.errors())
        self.ally.update(Spawning=False, Alive=True)
        self.assertIn('zeroPresentation', self.errors())
        self.sprite.update(zeroSequence='Intro', frame=0)
        self.assertEqual(set(), self.errors())
        self.slot[1:4] = bytes((4, 8, 4))
        self.slot[23] = 17
        self.slot[28:30] = (2726).to_bytes(2, 'little')
        self.sprite.update(zeroSequence='Intro', frame=17, vy=2726 << 8)
        self.assertEqual(set(), self.errors())
        self.ally['MarkedToRemove'] = True
        self.assertIn('zeroOccupancy', self.errors())
        self.slot[0] = 0
        self.assertIsNone(audit_zero([self.ally], self.frame))
        self.ally['MarkedToRemove'] = False
        self.assertIn('zeroOccupancy', self.errors())

    def test_multiple_actors_or_recycled_display_cannot_match(self):
        self.assertFalse(audit_zero([self.ally, self.ally], self.frame)['zeroOccupancy'])
        self.assertFalse(audit_zero([], self.frame)['zeroOccupancy'])
        held = self.frame.copy()
        held[0xEE8 + 10] = 0x3C
        self.assertIn('zeroPresentation', self.errors(held))

    def test_upload_holds_image_and_visibility_but_not_motion(self):
        self.slot[14], self.slot[23] = 0x81, 18
        held = self.frame.copy()
        self.slot[14], self.slot[23] = 0, 4
        self.sprite.update(Visible=True, frame=18)
        self.assertEqual(set(), self.errors(held))
        self.assertEqual({'zeroPresentation', 'zeroVisibility'}, self.errors())
        self.slot[26] += 1
        self.assertEqual({'zeroVelocity'}, self.errors(held))

    def test_fresh_replay_requires_both_runs_and_rejects_initial_ghost(self):
        fields = ('zeroOccupancy', 'zeroPosition', 'zeroVelocity', 'zeroVisibility')
        runs = {name: dict(exact=dict.fromkeys(fields, 1417), firstMismatch={})
                for name in ('transfers0', 'transfers6')}
        runs['transfers6']['initial'] = dict(exact={})
        result = dict(clips=[None] * 6 + [dict(runs=runs)])
        check_zero_motion(result)
        for name, run in runs.items():
            for field in fields:
                with self.subTest(name=name, field=field):
                    del run['exact'][field]
                    with self.assertRaisesRegex(ValueError, field):
                        check_zero_motion(result)
                    run['exact'][field] = 1417
                    run['firstMismatch'][field] = 1303
                    with self.assertRaisesRegex(ValueError, field):
                        check_zero_motion(result)
                    run['firstMismatch'].clear()
        runs['transfers6']['initial']['exact']['zeroPresent'] = 1
        with self.assertRaisesRegex(ValueError, 'initial'):
            check_zero_motion(result)
