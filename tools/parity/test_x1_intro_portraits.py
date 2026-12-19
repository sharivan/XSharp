import unittest
from copy import deepcopy

from x1_intro_portraits import audit_portraits, expected_portraits


class IntroPortraitTests(unittest.TestCase):
    def setUp(self):
        self.frame = memoryview(bytearray(0x2000))

    def actor(self, slot, speaker, phase, x, y, image=0, remaining=0, cursor=0, flags=0):
        return dict(type='IntroDialoguePortrait', Alive=True, Spawning=False, MarkedToRemove=False,
                    x=x << 8, y=y << 8, sprite=dict(Visible=bool(phase), frame=image),
                    portrait=dict(slot=slot, speaker=speaker, phase=phase, image=image,
                                  remaining=remaining, cursor=cursor, flags=flags))

    def test_hidden_warning_has_position_and_a_stale_script(self):
        # Sample 988. The old actor left +$0E = 1 and +$17 = $9F.
        self.frame[0x0EE8:0x0F00] = bytes.fromhex(
            '01 02 00 00 40 e3 1c f0 58 01 3c 01 97 fb 01 80 70 38 06 04 6b b2 7a 9f')
        warning = self.actor(0x0EE8, 1, 0, 0x1CE340, 0x0158F0)
        self.assertEqual((1, 0), expected_portraits(self.frame))
        self.assertEqual([], audit_portraits(self.frame, [warning]))
        self.assertIn('missing', ' '.join(audit_portraits(self.frame, [])))
        for field, value in [('x', 0x1CE30000), ('y', 0x01580000), ('Spawning', True),
                             ('Alive', False), ('MarkedToRemove', True), ('sprite', {'Visible': True})]:
            with self.subTest(field=field):
                self.assertTrue(audit_portraits(self.frame, [dict(warning, **{field: value})]))

    def test_warning_animation_flags_and_little_endian_pointer(self):
        # Sample 1081. The pointer uses +$14 and +$15. Flags use +$0F.
        self.frame[0x0EE8:0x0F00] = bytes.fromhex(
            '01 02 01 00 40 e3 1c f0 58 01 3c 01 97 fb 81 80 70 38 06 08 4d d8 7a 04')
        warning = self.actor(0x0EE8, 1, 1, 0x1CE340, 0x0158F0, 4, 8, 0xD84D, 0x80)
        self.assertEqual((1, 1), expected_portraits(self.frame))
        self.assertEqual([], audit_portraits(self.frame, [warning]))
        for field in warning['portrait']:
            with self.subTest(field=field):
                bad = deepcopy(warning)
                bad['portrait'][field] += 1
                errors = ' '.join(audit_portraits(self.frame, [bad]))
                self.assertIn('0EE8', errors)
                if field != 'slot':
                    self.assertIn(field, errors)

    def test_two_speakers_are_keyed_by_slot_even_while_zero_waits(self):
        # Sample 2292. Zero holds the former armor slot, X starts speaking.
        self.frame[0x0EA8:0x0EC0] = bytes.fromhex(
            '01 02 00 00 bc 13 1d 44 68 01 3c 02 88 19 00 00 71 3c 06 08 f6 c6 7a 9b')
        self.frame[0x0F28:0x0F40] = bytes.fromhex(
            '01 02 02 00 00 93 1c 00 68 01 3c 00 68 0e 81 00 6f 72 06 08 25 d8 7a 00')
        x = self.actor(0x0F28, 0, 2, 0x1C9300, 0x016800, 0, 8, 0xD825)
        zero = self.actor(0x0EA8, 2, 0, 0x1D13BC, 0x016844)
        self.assertEqual((2, 1), expected_portraits(self.frame))
        self.assertEqual([], audit_portraits(self.frame, [x, zero]))
        self.assertTrue(audit_portraits(self.frame, [x]))
        self.assertIn('duplicate', ' '.join(audit_portraits(self.frame, [zero, x, zero])))
        x['portrait']['slot'], zero['portrait']['slot'] = 0x0EA8, 0x0F28
        self.assertTrue(audit_portraits(self.frame, [x, zero]))

    def test_release_ignores_stale_records_but_rejects_a_live_extra(self):
        # +$0A and +$0B survive release. Ignore other object banks too.
        self.frame[0x0EA8:0x0EC0] = bytes.fromhex(
            '01 02 01 00 bc 13 1d 44 68 01 3c 02 88 19 81 00 71 3c 06 06 57 d8 7a 05')
        zero = self.actor(0x0EA8, 2, 1, 0x1D13BC, 0x016844, 5, 6, 0xD857)
        self.assertEqual([], audit_portraits(self.frame, [zero]))
        self.frame[0x1228:0x1240] = self.frame[0x0EA8:0x0EC0]
        self.frame[0x0EA8] = 0
        self.assertEqual((0, 0), expected_portraits(self.frame))
        self.assertIn('extra', ' '.join(audit_portraits(self.frame, [zero])))
        self.assertTrue(audit_portraits(self.frame, [dict(zero, portrait=None)]))
        self.assertTrue(audit_portraits(self.frame, [dict(zero, portrait={})]))
        self.assertEqual([], audit_portraits(self.frame, [dict(zero, MarkedToRemove=True),
                                                       dict(type='Player', portrait=None)]))
