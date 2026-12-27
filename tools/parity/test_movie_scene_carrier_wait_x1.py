"""A carrier can acquire the player before it pins the camera or starts idle."""
import unittest

from compare_movie_scene import x1_controller_fields


class X1CarrierWaitTests(unittest.TestCase):
    address = 0x0E68 + 3*64

    def sample(self, request=False):
        data = bytearray(8192)
        # X has no enemy-style occupancy byte. Its controller is live at +1.
        data[0xBA8:0xBAC] = bytes((0, 2, 0x1E, 0 if request else 4))
        data[0xC16] = 0x1E
        a = self.address
        data[a:a+4] = bytes((1, 2, 10, 4))
        data[a+10], data[a+14], data[a+0x33] = 0x1A, 2, 60 if request else 59
        data[0x1E5E:0x1E62] = bytes((0, 1, 0, 2 if request else 1))
        host = {'type': 'XSharp.Enemies.X1.RoadAttackerCarrier', 'slot': a, 'ownedSlots': [a],
                'state': {'alive': True, 'spawning': False, 'removing': False},
                'nativeActor': {'playerHold': 'Request' if request else 'Waiting'}}
        return data, host

    @staticmethod
    def observe(data, host):
        controller = {'controllerName': 'STAND', 'inputLocked': True, 'x1': {'capsuleDispatch': None}}
        return x1_controller_fields(data[0xBAA], data[0xBAB], controller, data=data, entities={'carrier': host})

    def test_request_and_wait_use_distinct_commands_and_preserve_raw_state(self):
        for request, expected in ((True, 'CARRIER_WAIT_REQUEST'), (False, 'CARRIER_WAIT')):
            data, host = self.sample(request)
            result = self.observe(data, host)
            self.assertEqual(((expected,), expected), result['controllerFamily'])
            self.assertEqual(((expected,), 'STAND'), result['rawStateFamily'])
            host['nativeActor']['playerHold'] = 'Waiting' if request else 'Request'
            self.assertNotEqual(expected, self.observe(data, host)['controllerFamily'][1])

    def test_inactive_or_unrelated_native_records_never_identify_a_wait(self):
        a = self.address
        for offset, value in ((0xBA9, 0), (0xC16, 0), (0xBAB, 2), (0x1F7A, 1), (a, 0), (a+1, 0),
                              (a+2, 6), (a+3, 2), (a+10, 0x19), (a+14, 1), (a+0x33, 0), (0x1E60, 2)):
            data, host = self.sample()
            data[offset] = value
            self.assertNotIn('controllerFamily', self.observe(data, host), hex(offset))
        data, host = self.sample(True)
        data[a+0x33] = 59
        self.assertNotIn('controllerFamily', self.observe(data, host))

    def test_legacy_unknown_and_observed_absence_are_distinct(self):
        data, host = self.sample()
        host['nativeActor'].clear()
        self.assertEqual((('CARRIER_WAIT',), None), self.observe(data, host)['controllerFamily'])
        host['nativeActor']['playerHold'] = None
        self.assertEqual((('CARRIER_WAIT',), 'STAND'), self.observe(data, host)['controllerFamily'])
        host['nativeActor']['playerHold'] = 'Waiting'
        host['state']['removing'] = True
        self.assertEqual((('CARRIER_WAIT',), 'STAND'), self.observe(data, host)['controllerFamily'])
        host['state']['removing'] = False
        host['ownedSlots'] = []
        self.assertEqual((('CARRIER_WAIT',), 'STAND'), self.observe(data, host)['controllerFamily'])

    def test_late_release_and_bad_commands_remain_visible(self):
        data, host = self.sample()
        data[0xBAA:0xBAC] = bytes((0, 0))
        self.assertEqual((('STAND',), 'CARRIER_WAIT'), self.observe(data, host)['controllerFamily'])
        host['nativeActor']['playerHold'] = True
        with self.assertRaisesRegex(ValueError, 'X1 carrier'):
            self.observe(data, host)
