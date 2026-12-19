import unittest

from x1_highway import audit_highway


class HighwayTests(unittest.TestCase):
    def setUp(self):
        self.frame = memoryview(bytearray(0x2000))

    def plate(self, address=0x1658, x=3984, y=386, mode=2, delay=0, speed=0):
        z = self.frame[address:address+48]
        z[0], z[1], z[10], z[31], z[47] = 1, mode, 9, 48, delay
        z[4:7] = (x * 256).to_bytes(3, 'little')
        z[7:10] = (y * 256).to_bytes(3, 'little')
        z[28:30] = speed.to_bytes(2, 'little', signed=True)
        return dict(type='HighwayCollapse', x=x << 16, y=y << 16, Spawning=not mode,
                    MarkedToRemove=False, sprite=dict(vy=speed * 256, Visible=False),
                    highway=dict(Mode=mode, Delay=delay) if mode else None)

    def test_only_live_object_pool_roads_count(self):
        actor = self.plate()
        self.frame[0x1658] = 0
        self.plate(0x1428)  # Crusher head, same id in the projectile pool.
        self.plate(0x1928)  # Small effect.
        self.plate(0x1628)
        self.frame[0x1628+10] = 8  # Bee Blader deck, same pool.
        self.assertIsNone(audit_highway([dict(type='HighwayCar')], self.frame))
        self.assertFalse(audit_highway([actor], self.frame)['highwayState'])
        actor['MarkedToRemove'] = True
        self.assertIsNone(audit_highway([actor], self.frame))
        self.frame[0x1658] = 1
        self.assertFalse(audit_highway([actor], self.frame)['highwayCount'])

    def test_reused_record_compares_fractional_position_even_before_initialization(self):
        actor = self.plate(0x18F8, mode=0, delay=24, speed=-1968)
        self.frame[0x18F8+4], self.frame[0x18F8+7] = 64, 112
        actor.update(x=actor['x'] + 16384, y=actor['y'] + 28672, sprite=None)
        self.assertTrue(all(audit_highway([actor], self.frame).values()))
        for axis in ('x', 'y'):
            wrong = dict(actor)
            wrong[axis] -= 1
            self.assertFalse(audit_highway([wrong], self.frame)['highwayPosition'])
        self.frame[0x18F8+1] = 2
        self.assertFalse(audit_highway([actor], self.frame)['highwayAllocation'])

    def test_warning_release_and_gravity_are_independent_of_visibility(self):
        for mode, delay, speed in [(2, 30, 0), (2, 1, 0), (4, 0, 0), (4, 0, -48)]:
            with self.subTest(mode=mode, delay=delay, speed=speed):
                actor = self.plate(mode=mode, delay=delay, speed=speed)
                self.assertTrue(all(audit_highway([actor], self.frame).values()))
                actor['sprite']['vy'] += 256
                self.assertFalse(audit_highway([actor], self.frame)['highwayVelocity'])
                actor['sprite']['vy'] -= 256
                for key in ('Mode', 'Delay'):
                    actor['highway'][key] += 1
                    result = audit_highway([actor], self.frame)
                    self.assertFalse(result['highwayControl'])
                    self.assertFalse(result['highwayState'])
                    actor['highway'][key] -= 1
                actor['highway'] = None
                self.assertFalse(audit_highway([actor], self.frame)['highwayState'])

    def test_same_counts_but_swapped_neighbors_are_not_equivalent(self):
        center = self.plate(0x1628, x=4528, y=354, mode=6, delay=30)
        neighbor = self.plate(0x1658, x=4656, y=354, mode=6)
        self.assertTrue(audit_highway([neighbor, center], self.frame)['highwayState'])
        center['highway'], neighbor['highway'] = neighbor['highway'], center['highway']
        result = audit_highway([center, neighbor], self.frame)
        self.assertTrue(result['highwayCount'])
        self.assertTrue(result['highwayPosition'])
        self.assertFalse(result['highwayState'])

    def test_two_identical_actors_are_not_a_single_match(self):
        actor = self.plate(0x1628)
        self.plate(0x1658)
        self.assertFalse(audit_highway([actor], self.frame)['highwayState'])
        self.assertTrue(audit_highway([actor, actor], self.frame)['highwayState'])


if __name__ == '__main__':
    unittest.main()
