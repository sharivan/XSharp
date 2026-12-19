import unittest

from x1_intro_dialogue import audit_dialogue, expected_text, expected_window


WARNING = 'BC4F5863077281FEB1EA0496DED1087B82C3504D8CFBD7B4B0B52B513AE15510'
FAREWELL = 'A93029AAEFD90D17931D437BFE0D6C8134C4D84EFA392261320FA92BD9ABC6D8'
SLOT = 0x1928 + 4 * 32


def word(m, offset, value):
    m[offset:offset + 2] = value.to_bytes(2, 'little')


def window(farewell=False):
    m = bytearray(8192)
    h = 48 if farewell else 40
    m[SLOT:SLOT + 11] = bytes([1, 1, 0, 0, 128, h + 32, int(not farewell), 88, h, 0, 42])
    m[0x1F2C] = 128
    m[SLOT + 26:SLOT + 28] = bytes([25, 25])
    return m, dict(window=dict(Stage=0, Phase=2, IntroFarewell=farewell, HalfWidth=25, HalfHeight=25), text=None)


def text(farewell=False, ret=0xE79A, base=0xCB1E, y=11):
    m, a = window(farewell)
    m[SLOT + 2] = 2
    m[SLOT + 26:SLOT + 28] = m[SLOT + 7:SLOT + 9]
    a['window'].update(Phase=3, HalfWidth=88, HalfHeight=m[SLOT + 8])
    m[0x60:0x62] = bytes([2, 1])
    word(m, 0x64, 0x1FA)
    word(m, 0x68, base)
    m[0x1FC] = y
    word(m, 0x1FE, ret)
    m[0x6F] = 4
    m[0x1F32] = m[SLOT + 6]
    m[0x1F3C] = 1
    a['text'] = dict(ProgramSha256=FAREWELL if farewell else WARNING, Phase=3, Position=33,
                     WaitRemaining=1, CharacterDelay=4, BatchRemaining=0, ScrollOffset=0,
                     LastRenderedScroll=0, ScrollRows=0, Visible=1, Mouth=0)
    return m, a


class IntroDialogueTests(unittest.TestCase):
    def test_missing_extra_and_duplicate_window(self):
        m, a = window()
        self.assertTrue(expected_window(m))
        self.assertFalse(expected_text(m))
        self.assertEqual([], audit_dialogue(m, a))
        self.assertTrue(audit_dialogue(m, None))
        m[SLOT + 32:SLOT + 64] = m[SLOT:SLOT + 32]
        self.assertTrue(audit_dialogue(m, a))
        m = bytearray(8192)
        self.assertFalse(expected_window(m))
        self.assertEqual([], audit_dialogue(m, None))
        self.assertTrue(audit_dialogue(m, a))

    def test_window_all_fields_and_no_early_text(self):
        for key in window()[1]['window']:
            m, a = window()
            del a['window'][key]
            self.assertTrue(audit_dialogue(m, a), key)
        m, a = window()
        a['text'] = text()[1]['text']
        self.assertTrue(audit_dialogue(m, a))
        m, a = window()
        m[SLOT + 8] = 48
        self.assertTrue(audit_dialogue(m, a))

    def test_startup_wait_ignores_previous_task_workspace(self):
        m, a = text(True, 0xE6B8, 0xCB58, 37)
        m[0x1F3D] = 1
        m[0xBE] = 72
        a['text'].update(Position=0, Phase=1, Visible=0, CharacterDelay=1, BatchRemaining=1)
        self.assertTrue(expected_text(m))
        self.assertEqual([], audit_dialogue(m, a))
        a['text']['WaitRemaining'] = 2
        self.assertTrue(audit_dialogue(m, a))

    def test_character_wait_uses_saved_y_and_countdown(self):
        m, a = text()
        self.assertEqual([], audit_dialogue(m, a))
        for key in a['text']:
            changed = dict(a['text'])
            del changed[key]
            self.assertTrue(audit_dialogue(m, dict(a, text=changed)), key)
        for address in (0x61, 0x1FC, 0x1FE, 0x6F, 0x1F36, 0x1F3D):
            m[address] ^= 1
            self.assertTrue(audit_dialogue(m, a), hex(address))
            m[address] ^= 1

    def test_last_five_warning_glyphs_leave_three_in_start_batch(self):
        m, a = text(False, 0xE803, 0xCB54, 3)
        m[0x1F36] = 3
        m[0x1F3D] = 1
        a['text'].update(Position=71, Phase=4, BatchRemaining=3, Mouth=1)
        self.assertEqual([], audit_dialogue(m, a))
        a['text'].update(Position=72, BatchRemaining=2)
        self.assertTrue(audit_dialogue(m, a))
        # A second wait without confirmation returns from a different JSR.
        word(m, 0x1FE, 0xE81A)
        a['text'].update(Position=71, BatchRemaining=3)
        self.assertEqual([], audit_dialogue(m, a))

    def test_scroll_row_tail_and_delay_before_and_after_fetching_argument(self):
        m, a = text(True, 0xE8D2, 0xC917, 2)
        m[0x1F36] = 3
        m[0x1F3C] = 3
        a['text'].update(Visible=3, BatchRemaining=3)
        for ret, phase, y, rows, scroll, mouth, delay in (
                (0xE8D2, 7, 2, 1, 54, 1, 1), (0xE918, 8, 2, 1, 56, 1, 1),
                (0xE928, 9, 2, 0, 56, 0, 1), (0xE931, 5, 3, 0, 56, 1, 1),
                (0xE941, 6, 4, 0, 56, 1, 30)):
            word(m, 0x1FE, ret)
            m[0x1FC] = y
            m[0x1F3A] = rows
            m[0x1F3D] = mouth
            m[0x61] = delay
            word(m, 0xBE, scroll)
            word(m, 0x1F38, scroll & ~7)
            a['text'].update(Phase=phase, Position=52+y, ScrollRows=rows, ScrollOffset=scroll,
                             LastRenderedScroll=scroll & ~7, Mouth=mouth, WaitRemaining=delay)
            self.assertEqual([], audit_dialogue(m, a), hex(ret))

    def test_finished_task_precedes_closing_and_retirement(self):
        m, a = text(True, 0xE6EB, 0xCB01, 0x84)
        m[0x60:0x62] = bytes(2)
        m[0x1F36] = 2
        m[0x1F3C:0x1F3E] = bytes([0, 1])
        word(m, 0xBE, 456)
        word(m, 0x1F38, 456)
        a['text'].update(Phase=10, Position=473, BatchRemaining=2, WaitRemaining=0, Mouth=1, Visible=0,
                         ScrollOffset=456, LastRenderedScroll=456)
        self.assertFalse(expected_text(m))
        self.assertEqual([], audit_dialogue(m, a))
        self.assertTrue(audit_dialogue(m, dict(a, text=None)))
        m[SLOT + 2] = 4
        self.assertTrue(audit_dialogue(m, a))
        a['window']['Phase'] = 4
        self.assertEqual([], audit_dialogue(m, a))
        m[SLOT + 2] = 6
        m[SLOT + 26:SLOT + 28] = bytes(2)
        a['window'].update(Phase=5, HalfWidth=0, HalfHeight=0)
        self.assertTrue(audit_dialogue(m, a))
        m[0x1F2C] = 0
        self.assertEqual([], audit_dialogue(m, a))
        m[SLOT] = 0
        self.assertTrue(audit_dialogue(m, a))
        self.assertEqual([], audit_dialogue(m, None))


if __name__ == '__main__':
    unittest.main()
