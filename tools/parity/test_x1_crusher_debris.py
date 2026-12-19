import unittest

from x1_crusher_debris import audit_crusher_debris


class CrusherDebrisTests(unittest.TestCase):
    def setUp(self):
        # First two fragments of the six-piece group on Intro update 1196.
        self.frame = memoryview(bytearray(8192))
        self.frame[0x1988:0x19C8] = bytes.fromhex(
            '01010000c00b06007f01120578000080002b06084db320926000800200044000'
            '01010000c00b06007f01120478000080002b060848b32091600000ff80044000')
        self.z = self.frame[0x1988:0x19A8]

        def fragment(slot, variant, vx, vy, image):
            return dict(type='CrusherDebris', effectSlot=slot, Spawning=False, MarkedToRemove=False,
                        x=0x060BC0 << 8, y=383 << 16, sprite=dict(vx=vx << 8, vy=vy << 8, Visible=False),
                        crusherDebris=dict(Variant=variant, Image=image, Timer=120, Gravity=64))

        self.first = fragment(3, 5, 640, 1024, 18)
        self.second = fragment(4, 4, -256, 1152, 17)

    def test_hidden_launch_keeps_fraction_and_signed_speed(self):
        actors = [self.second, self.first]
        self.assertEqual(audit_crusher_debris(actors, self.frame), dict(
            crusherDebrisAllocation=True, crusherDebrisPosition=True, crusherDebrisVelocity=True,
            crusherDebrisTimer=True, crusherDebrisAnimation=True, crusherDebrisVisibility=True))
        control = self.first['crusherDebris']
        for obj, key, metric in [
                (self.first, 'effectSlot', 'Allocation'), (control, 'Variant', 'Allocation'),
                (self.first, 'x', 'Position'), (self.first, 'y', 'Position'),
                (self.second['sprite'], 'vx', 'Velocity'), (self.first['sprite'], 'vy', 'Velocity'),
                (control, 'Gravity', 'Velocity'), (control, 'Image', 'Animation'),
                (control, 'Timer', 'Timer')]:
            with self.subTest(key=key):
                obj[key] += 1
                self.assertFalse(audit_crusher_debris(actors, self.frame)['crusherDebris' + metric])
                obj[key] -= 1

    def test_skipped_draw_leaves_low_bit_set_without_freezing_motion(self):
        self.frame[0x19A8] = 0
        for record, timer, visible in [
                ('01010000400e06407b01120577008180002b06084db3209260008002c0034000', 119, True),
                ('01010000c01006c07701120576000180002b06084db320926000800280034000', 118, False)]:
            self.z[:] = bytes.fromhex(record)
            sprite = self.first['sprite']
            sprite['vy'] -= 64 << 8
            self.first['x'] += sprite['vx']
            self.first['y'] -= sprite['vy']
            self.first['crusherDebris']['Timer'] = timer
            self.assertFalse(audit_crusher_debris([self.first], self.frame)['crusherDebrisVisibility'])
            sprite['Visible'] = visible
            self.assertTrue(all(audit_crusher_debris([self.first], self.frame).values()))

    def test_offscreen_fragment_is_still_present_on_last_odd_tick(self):
        self.frame[0x19A8] = 0
        self.z[:] = bytes.fromhex('01010000403507009c06120501000080002b06084db320926000800240e64000')
        self.first.update(x=0x73540 << 8, y=1692 << 16)
        self.first['sprite']['vy'] = -6592 << 8
        self.first['crusherDebris']['Timer'] = 1
        self.assertTrue(all(audit_crusher_debris([self.first], self.frame).values()))
        self.assertFalse(audit_crusher_debris([], self.frame)['crusherDebrisAllocation'])
        self.z[0] = 0
        self.assertFalse(audit_crusher_debris([self.first], self.frame)['crusherDebrisAllocation'])
        self.first['MarkedToRemove'] = True
        self.assertIsNone(audit_crusher_debris([self.first], self.frame))

    def test_uninitialized_reservation_keeps_only_slot_variant_and_position(self):
        self.frame[0x19A8 + 10] = 0x11  # Crusher chain
        self.z[1] = 0
        self.first.update(Spawning=True, sprite=None, crusherDebris=dict(Variant=5))
        self.assertEqual(audit_crusher_debris([self.first], self.frame),
                         dict(crusherDebrisAllocation=True, crusherDebrisPosition=True))
        self.assertFalse(audit_crusher_debris([self.first] * 2, self.frame)['crusherDebrisAllocation'])
        self.z[10] = 9
        self.assertIsNone(audit_crusher_debris([dict(type='CrusherChain')], self.frame))


if __name__ == '__main__':
    unittest.main()
