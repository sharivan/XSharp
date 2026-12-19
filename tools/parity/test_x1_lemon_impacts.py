import unittest

from x1_lemon_impacts import audit_lemon_impacts


class LemonImpactTests(unittest.TestCase):
    def setUp(self):
        # TAScar update 99. Both allocations inherited fractions from old owners.
        self.frame = memoryview(bytearray(8192))
        self.frame[0x1928:0x1968] = bytes.fromhex(
            '0101000000da16207b0109010bfb81000024ff025aae17810000681200077800'
            '01010000c0d8163c7901090100fa81000024ff0457ae17800000a812a0f77800')
        self.first = dict(type='X1LemonImpact', MarkedToRemove=False, Spawning=False,
                          effectSlot=0, sourceShot=0x1268, x=0x16DA00 << 8, y=0x017B20 << 8,
                          FrameCounter=4, sprite=dict(frame=5, Visible=True))
        self.second = dict(type='X1LemonImpact', MarkedToRemove=False, Spawning=False,
                           effectSlot=1, sourceShot=0x12A8, x=0x16D8C0 << 8, y=0x01793C << 8,
                           FrameCounter=0, sprite=dict(frame=1, Visible=True))

    def test_slot_position_and_originating_shot_are_independent(self):
        actors = [self.second, self.first]
        self.assertEqual(audit_lemon_impacts(actors, self.frame), dict(
            lemonImpactAllocation=True, lemonImpactPosition=True,
            lemonImpactSource=True, lemonImpactAnimation=True))
        self.first['y'] = 379 << 16
        self.assertFalse(audit_lemon_impacts(actors, self.frame)['lemonImpactPosition'])
        self.first['y'] += 32 << 8
        self.second['x'] = 5848 << 16
        self.assertFalse(audit_lemon_impacts(actors, self.frame)['lemonImpactPosition'])
        self.first['sourceShot'], self.second['sourceShot'] = self.second['sourceShot'], self.first['sourceShot']
        self.assertFalse(audit_lemon_impacts(actors, self.frame)['lemonImpactSource'])
        self.first['effectSlot'] = 1
        self.assertFalse(audit_lemon_impacts(actors, self.frame)['lemonImpactAllocation'])

    def test_animation_uses_age_and_post_render_cursor_even_on_last_draw(self):
        self.frame[0x1928] = 0
        z = self.frame[0x1948:0x1968]
        for age, (image, timer, cursor) in enumerate([
                (0, 4, 1), (0, 3, 2), (0, 2, 3), (0, 1, 4),
                (1, 2, 5), (1, 1, 6), (2, 2, 6)]):
            z[23], z[19], z[20] = 128 + image, timer, 0x57 + 3 * image
            z[15] = 128 if image == 2 else 0
            self.second['FrameCounter'] = age
            self.second['sprite']['frame'] = cursor
            self.assertTrue(audit_lemon_impacts([self.second], self.frame)['lemonImpactAnimation'])
        for index in (14, 15, 19, 20, 22, 23):
            z[index] ^= 128 if index == 14 else 1
            self.assertFalse(audit_lemon_impacts([self.second], self.frame)['lemonImpactAnimation'])
            z[index] ^= 128 if index == 14 else 1
        z[14] = 0
        self.second['sprite']['Visible'] = False
        self.assertTrue(audit_lemon_impacts([self.second], self.frame)['lemonImpactAnimation'])
        self.second['FrameCounter'] -= 1
        self.assertFalse(audit_lemon_impacts([self.second], self.frame)['lemonImpactAnimation'])

    def test_missing_duplicate_and_extra_effects_cannot_pass(self):
        for actors in ([], [self.first], [self.first, self.first],
                       [self.first, dict(self.second, MarkedToRemove=True)]):
            self.assertFalse(any(audit_lemon_impacts(actors, self.frame).values()))
        self.frame[0x1928 + 11] = 0x80  # Same kind, moving boss smoke.
        self.frame[0x1948 + 10] = 0x22
        self.assertIsNone(audit_lemon_impacts([dict(type='X1BossSmoke')], self.frame))
        self.assertFalse(any(audit_lemon_impacts([self.second], self.frame).values()))

    def test_reserved_slot_checks_source_and_position_before_animation(self):
        self.frame[0x1928] = self.frame[0x1949] = 0
        self.assertFalse(audit_lemon_impacts([self.second], self.frame)['lemonImpactAllocation'])
        self.second.update(Spawning=True, sprite=None)
        self.assertTrue(all(audit_lemon_impacts([self.second], self.frame).values()))
        self.second['sourceShot'] = 0
        self.assertFalse(audit_lemon_impacts([self.second], self.frame)['lemonImpactSource'])


if __name__ == '__main__':
    unittest.main()
