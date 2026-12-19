import unittest

if __package__:
    from .x1_intro_pulse import audit_hurt_pulses
else:
    from x1_intro_pulse import audit_hurt_pulses


class HurtPulseTests(unittest.TestCase):
    def setUp(self):
        self.frame = bytearray(8192)
        self.frame[0x1968:0x1980] = bytes.fromhex('81010000c0120d007a010b00000000000022ff0464cb6080')
        self.actor = dict(type='X1HurtPulse', MarkedToRemove=False, Spawning=False, effectSlot=2,
                          x=0x0D12C0 << 8, y=0x017A00 << 8, sprite=dict(Visible=False),
                          pulse=dict(Image=0, Remaining=4, Cursor=0xCB64, Flags=0))

    def test_initialization_is_hidden_and_retains_fraction(self):
        self.assertEqual((1, 0, []), audit_hurt_pulses([self.actor], self.frame))
        for obj, field in ((self.actor, 'x'), (self.actor, 'effectSlot'), (self.actor, 'Spawning'),
                           (self.actor['sprite'], 'Visible'), (self.actor['pulse'], 'Image'),
                           (self.actor['pulse'], 'Remaining'), (self.actor['pulse'], 'Cursor'),
                           (self.actor['pulse'], 'Flags')):
            with self.subTest(field=field):
                original = obj[field]
                obj[field] = not original if type(original) is bool else original ^ 1
                self.assertTrue(audit_hurt_pulses([self.actor], self.frame)[2])
                obj[field] = original

    def test_terminal_is_visible_before_release(self):
        self.frame[0x1976:0x1978] = bytes([129, 128])
        self.frame[0x197C:0x1980] = bytes.fromhex('70cb6084')
        self.actor['sprite']['Visible'] = True
        self.actor['pulse'].update(Image=4, Cursor=0xCB70, Flags=128)
        self.assertEqual((1, 1, []), audit_hurt_pulses([self.actor], self.frame))
        for entities in ([], [self.actor] * 2, [dict(self.actor, pulse=None)]):
            self.assertTrue(audit_hurt_pulses(entities, self.frame)[2])
        self.frame[0x1968] = 0
        self.assertTrue(audit_hurt_pulses([self.actor], self.frame)[2])
        self.actor['MarkedToRemove'] = True
        self.assertEqual((0, 0, []), audit_hurt_pulses([self.actor], self.frame))

    def test_distinct_dash_effect_is_excluded(self):
        self.frame[0x1973] = 1
        self.assertEqual((0, 0, []), audit_hurt_pulses([], self.frame))
