import unittest

from compare_x1_intro import SIZE, audit_vile_flash, check_vile_flashes


class VileFlashTests(unittest.TestCase):
    def setUp(self):
        self.frame = memoryview(bytearray(SIZE))
        self.native = self.frame[0x1928:0x1948]
        # First combat hit. The slot is initialized but still invisible.
        self.native[:] = bytes.fromhex('01010000d0421d0020012c0da80e010000290002edc34fa30000000000010000')
        self.flash = dict(type='IntroArmorFlash', effectSlot=0, Spawning=False, MarkedToRemove=False,
                          x=0x1D42D0 << 8, y=288 << 16, sprite=dict(Visible=False, frame=35),
                          vileFlash=dict(ScriptAddress=0xC3ED, Frame=35, Remaining=2, Flags=0))

    def test_hidden_initialization_covers_slot_fractions_and_full_animation(self):
        self.assertEqual(audit_vile_flash([self.flash], self.frame), dict(
            vileFlashAllocation=True, vileFlashPosition=True, vileFlashAnimation=True,
            vileFlashVisibility=True))
        for obj, key, metric in [
                (self.flash, 'effectSlot', 'Allocation'), (self.flash, 'Spawning', 'Allocation'),
                (self.flash, 'x', 'Position'), (self.flash, 'y', 'Position'),
                (self.flash['sprite'], 'Visible', 'Visibility'), (self.flash['sprite'], 'frame', 'Animation'),
                *((self.flash['vileFlash'], k, 'Animation') for k in self.flash['vileFlash'])]:
            with self.subTest(key=key):
                before = obj[key]
                obj[key] = before + 1
                self.assertFalse(audit_vile_flash([self.flash], self.frame)['vileFlash' + metric])
                obj[key] = before

    def test_overlapping_flashes_cannot_exchange_coordinates_or_duplicate_slots(self):
        other = dict(self.flash, effectSlot=1, x=0x1D4240 << 8)
        self.frame[0x1948:0x1968] = self.native
        self.frame[0x1948 + 4] = 64
        self.assertTrue(all(audit_vile_flash([other, self.flash], self.frame).values()))
        self.assertFalse(audit_vile_flash([other, other], self.frame)['vileFlashAllocation'])
        other['x'], self.flash['x'] = self.flash['x'], other['x']
        result = audit_vile_flash([other, self.flash], self.frame)
        self.assertTrue(result['vileFlashAllocation'])
        self.assertFalse(result['vileFlashPosition'])

    def test_rescue_record_and_final_flag_are_scored_until_retirement(self):
        self.native[0] = 0
        rescue = self.frame[0x1968:0x1988]
        rescue[:] = bytes.fromhex('01010000b0691d09be012c0da80e000000290002edc34fa30000681210f97800')
        self.flash.update(effectSlot=2, x=0x1D69B0 << 8, y=0x1BE09 << 8)
        self.assertTrue(all(audit_vile_flash([self.flash], self.frame).values()))
        rescue[14], rescue[15], rescue[20], rescue[21], rescue[23] = 0x81, 0x80, 0x0B, 0xC4, 0xA7
        self.flash['vileFlash'].update(ScriptAddress=0xC40B, Frame=39, Flags=128)
        self.flash['sprite'].update(Visible=True, frame=39)
        self.assertTrue(all(audit_vile_flash([self.flash], self.frame).values()))
        self.flash['MarkedToRemove'] = True
        self.assertFalse(any(audit_vile_flash([self.flash], self.frame).values()))
        rescue[0] = 0
        self.assertIsNone(audit_vile_flash([self.flash], self.frame))
        self.flash['MarkedToRemove'] = False
        self.assertFalse(any(audit_vile_flash([self.flash], self.frame).values()))

    def test_pending_slot_has_no_script_and_other_selectors_are_unrelated(self):
        self.native[1] = 0
        self.flash.update(Spawning=True, sprite=None, vileFlash=None)
        self.assertTrue(all(audit_vile_flash([self.flash], self.frame).values()))
        self.native[11] = 12
        self.assertIsNone(audit_vile_flash([], self.frame))

    def test_gate_rejects_both_rescue_and_combat_drift(self):
        run = dict(exact=dict(vileFlashPresent=69, vileFlashAllocation=69,
                              vileFlashPosition=69, vileFlashAnimation=69, vileFlashVisibility=69),
                   firstMismatch={})
        check_vile_flashes(run)
        run['exact']['vileFlashPosition'] = 68
        for t in (691, 1547):
            run['firstMismatch']['vileFlashPosition'] = t
            with self.assertRaisesRegex(ValueError, 'vileFlashPosition'):
                check_vile_flashes(run)


if __name__ == '__main__':
    unittest.main()
