import unittest

from x1_password_screen import PasswordScreenAudit, audit_password_screen


def fixture(age):
    # A different clock origin, choices, images and positions from the movie.
    memory = bytearray(8192)
    memory[0xBA6:0xBA8] = (4567).to_bytes(2, 'little')
    memory[0x1F9B] = 4
    memory[0xB9E] = (250 + age) % 256
    ready = age >= 29
    phase = 4 if age >= 60 else 2 if age >= 4 else 0
    brightness = min(15, (age - 28) // 2) if age >= 30 else 0
    memory[0xB3] = brightness if brightness else 128
    choices = list(range(12)) if phase else [0] * 12
    if phase:
        memory[0x1E48:0x1E50] = bytes([1, phase, 0, 0, 3, 0, 0, 3])
        memory[0x1E54:0x1E60] = bytes(choices)
        memory[0x1F11:0x1F13] = bytes([6, 6] if ready else [4, 4])
    slots = []
    for i in range(12 if ready else 0):
        x, y = 55 + i % 4 * 48, 34 + i // 4 * 48
        slots.append(dict(digit=i % 10, figure=12 - i, flipped=i % 2 == 0, palette=i % 8,
                          digitX=x, digitY=y, figureX=x + 7, figureY=y + 21))
        figure, digit = 0x1838 - i * 48, 0x1928 + i * 32
        for offset in (digit, figure):
            memory[offset + 11] = i
            memory[offset + 14] = 0x81
        memory[figure + 1] = 2
        memory[figure + 5] = x + 7
        memory[figure + 8] = y + 21
        memory[figure + 17] = 0x38 if i % 2 else 0x78
        memory[figure + 22:figure + 24] = bytes([0x4D, 128 + 12 - i])
        memory[digit + 1] = 1
        memory[digit + 5] = x
        memory[digit + 8] = y
        memory[digit + 17] = 0x30 + 2 * (i % 8)
        memory[digit + 22:digit + 24] = bytes([0x55, 128 + i % 10])
    screen = dict(Age=age, Phase=phase, Ready=ready, ForcedBlank=brightness == 0,
                  Brightness=brightness, AcceptsInput=phase == 4, Finished=False,
                  MusicRequested=age == 4, choices=choices, slots=slots)
    kinds = ['Camera', 'X1PasswordHUD'] + ['X1PasswordSlotHUD'] * 12
    entities = [dict(type=kind, Alive=age > 0, Spawning=age == 0, MarkedToRemove=False) for kind in kinds]
    row = dict(x65536='', y65536='', vx65536='', vy65536='', hp='', state='', alive='False',
               cameraX='0', cameraY='0', rng='4567', actors='')
    return memory, dict(password=screen, entities=entities), row


class PasswordScreenTests(unittest.TestCase):
    def test_sequence_includes_teardown_upload_fade_and_controller_without_realigning(self):
        audit = PasswordScreenAudit()
        for age in range(186):
            with self.subTest(age=age):
                self.assertEqual((True, True), audit(*fixture(age)))

    def test_teleport_is_not_teardown_and_one_sided_menu_fails_on_either_side(self):
        memory, sample, row = fixture(0)
        memory[0xBA9] = 2
        self.assertEqual((True, False), audit_password_screen(memory, sample, row))
        sample['password'] = None
        self.assertEqual((True, False), audit_password_screen(memory, sample, row))
        sample['entities'] = [{'type': 'Player'}]
        self.assertEqual((False, True), audit_password_screen(memory, sample, row))
        memory[0xBA9] = 0
        self.assertEqual((True, False), audit_password_screen(memory, sample, row))
        memory[0x1F9B] = 0
        self.assertEqual((False, True), audit_password_screen(memory, sample, row))

    def test_clock_age_and_music_are_checked_on_held_frames(self):
        for key in ('clock', 'age', 'music'):
            audit = PasswordScreenAudit()
            for age in range(6):
                memory, sample, row = fixture(age)
                if age == 5:
                    if key == 'clock':
                        memory[0xB9E] -= 1
                    elif key == 'age':
                        sample['password']['Age'] += 1
                    else:
                        sample['password']['MusicRequested'] = True
                self.assertEqual((True, age != 5), audit(memory, sample, row), key)

    def test_zeroed_player_is_not_absent_and_map_state_must_be_gone(self):
        for key in fixture(0)[2]:
            memory, sample, row = fixture(0)
            row[key] = '0' if not row[key] else '1'
            self.assertEqual((True, False), audit_password_screen(memory, sample, row), key)
        for actor in ('Player', 'CameraLockTrigger', 'X1PasswordSlotHUD'):
            memory, sample, row = fixture(0)
            sample['entities'].append(dict(type=actor, Alive=True, Spawning=False, MarkedToRemove=False))
            self.assertEqual((True, False), audit_password_screen(memory, sample, row), actor)
        for address in (0xBA8, 0xE68, 0x1228, 0x1628, 0x1D08):
            memory, sample, row = fixture(0)
            memory[address] = 1
            self.assertEqual((True, False), audit_password_screen(memory, sample, row), address)

    def test_no_missing_hud_or_late_spawn(self):
        for key in ('missing', 'MarkedToRemove', 'Spawning'):
            memory, sample, row = fixture(1)
            if key == 'missing':
                sample['entities'].pop()
            else:
                sample['entities'][-1][key] = True
            self.assertEqual((True, False), audit_password_screen(memory, sample, row), key)

    def test_controller_state_choices_and_fade_checked_even_before_slots(self):
        for key in fixture(6)[1]['password']:
            memory, sample, row = fixture(6)
            del sample['password'][key]
            self.assertEqual((True, False), audit_password_screen(memory, sample, row), key)
        for address in (0xB3, 0x1E49, 0x1E54, 0x1E5F):
            memory, sample, row = fixture(45)
            memory[address] ^= 1
            self.assertEqual((True, False), audit_password_screen(memory, sample, row), address)

    def test_each_visible_slot_and_both_native_bank_orders(self):
        for index in range(12):
            for key in fixture(60)[1]['password']['slots'][index]:
                memory, sample, row = fixture(60)
                sample['password']['slots'][index][key] ^= 1
                self.assertEqual((True, False), audit_password_screen(memory, sample, row), (key, index))
        for offset in (0x1628, 0x1928):
            for field in (1, 11, 14, 22):
                memory, sample, row = fixture(60)
                memory[offset + field] ^= 128 if field == 14 else 1
                self.assertEqual((True, False), audit_password_screen(memory, sample, row), (offset, field))


if __name__ == '__main__':
    unittest.main()
