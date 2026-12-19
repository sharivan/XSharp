import unittest

from x1_bee_rotor import audit_bee_rotor


class BeeRotorTests(unittest.TestCase):
    def setUp(self):
        # Second Bee Blader, initialized before following its parent.
        self.frame = memoryview(bytearray(8192))
        self.z = self.frame[0x1928:0x1948]
        self.z[:] = bytes.fromhex('01020000000000a000001f00680e00000028ff0176be36800000281240067800')
        self.control = dict(Phase=2, OwnerAddress=0x0E68, Gravity=0, Image=0, SoundTimer=0)
        self.actor = dict(type='BeeBladerRotor', MarkedToRemove=False, Spawning=False,
                          effectSlot=0, beeRotor=self.control, x=0, y=0xA0 << 8,
                          sprite=dict(vx=0, vy=0, Visible=False))

    def score(self):
        return audit_bee_rotor([self.actor], self.frame)

    def test_reserved_slot_keeps_coordinates_and_owner_but_not_old_animation(self):
        self.z[1] = self.control['Phase'] = 0
        self.z[11] = self.z[22] = 0xFF
        self.actor.update(Spawning=True, sprite=None)
        self.assertEqual(self.score(), dict(beeRotorAllocation=True, beeRotorPosition=True))
        self.actor['y'] = 0
        self.assertFalse(self.score()['beeRotorPosition'])
        self.control['OwnerAddress'] += 64
        self.assertFalse(self.score()['beeRotorAllocation'])
        self.control['OwnerAddress'] -= 64
        self.actor['effectSlot'] = 1
        self.assertFalse(self.score()['beeRotorAllocation'])

    def test_hidden_first_dispatch_and_visible_sound_wrap(self):
        self.assertEqual(self.score(), dict(beeRotorAllocation=True, beeRotorPosition=True,
                                           beeRotorAnimation=True, beeRotorSoundClock=True))
        self.assertFalse(audit_bee_rotor([], self.frame)['beeRotorAllocation'])
        self.z[:] = bytes.fromhex('0102000000730da068011f00680e81800028ff017fbe36830000281240067800')
        self.actor.update(x=0x0D7300 << 8, y=0x0168A0 << 8)
        self.actor['sprite']['Visible'] = True
        self.control['Image'] = 3
        self.assertTrue(all(self.score().values()))
        self.control['SoundTimer'] = 5
        self.assertFalse(self.score()['beeRotorSoundClock'])
        self.assertTrue(self.score()['beeRotorAnimation'])
        for index in (14, 15, 19, 20, 22, 23):
            self.z[index] ^= 128 if index == 14 else 1
            self.assertFalse(self.score()['beeRotorAnimation'])
            self.z[index] ^= 128 if index == 14 else 1

    def test_selected_art_frame_cannot_lag_motion(self):
        self.actor['sprite']['frame'] = 1
        self.assertFalse(self.score()['beeRotorAnimation'])
        self.actor['sprite']['frame'] = 0
        self.assertTrue(self.score()['beeRotorAnimation'])

    def test_detachment_compares_velocity_before_first_displacement(self):
        self.z[:] = bytes.fromhex('0104000000210da062011f05680e81000028ff0176be36800000000000022000')
        self.actor.update(x=0x0D2100 << 8, y=0x0162A0 << 8)
        self.actor['sprite'].update(Visible=True, vy=512 << 8)
        self.control.update(Phase=4, SoundTimer=5, Gravity=32)
        self.assertTrue(all(self.score().values()))
        self.control['Phase'] = 2
        self.assertFalse(self.score()['beeRotorAllocation'])
        self.assertFalse(self.score()['beeRotorReleaseMotion'])
        self.control['Phase'] = 4
        for obj, key in [(self.control, 'Gravity'), (self.actor['sprite'], 'vx'), (self.actor['sprite'], 'vy')]:
            obj[key] += 1
            self.assertFalse(self.score()['beeRotorReleaseMotion'])
            obj[key] -= 1
        self.z[:] = bytes.fromhex('0104000000210d8060011f00680e81000028ff0179be36810000000020022000')
        self.actor['sprite']['vy'] = 544 << 8
        self.control.update(SoundTimer=0, Image=1)
        self.assertFalse(self.score()['beeRotorPosition'])
        self.actor['y'] -= 544 << 8
        self.assertTrue(all(self.score().values()))

    def test_slot_reuse_duplicate_and_removal(self):
        self.frame[0x1CE8:0x1D08] = self.z
        self.z[10] = 9
        self.actor['effectSlot'] = 30
        self.assertTrue(all(self.score().values()))
        self.assertFalse(audit_bee_rotor([self.actor] * 2, self.frame)['beeRotorAllocation'])
        self.actor['MarkedToRemove'] = True
        self.assertFalse(self.score()['beeRotorAllocation'])
        self.frame[0x1CE8] = 0
        self.assertIsNone(self.score())
        self.actor['MarkedToRemove'] = False
        self.assertFalse(self.score()['beeRotorAllocation'])


if __name__ == '__main__':
    unittest.main()
