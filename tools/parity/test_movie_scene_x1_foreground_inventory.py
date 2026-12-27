"""An X1 terrain request can retain a value that looks like a placement pointer."""
import unittest

from movie_scene_x1_inventory import snapshot
from test_movie_scene_x1_coverage import check
from test_movie_scene_x1_inventory import actor


class X1ForegroundInventoryTests(unittest.TestCase):
    def setUp(self):
        self.raw = bytearray(8192)
        self.address = 0x1D38
        # Relative origin (3280, 544), mode zero, patch two. The earlier
        # lock left $50, $0B and $FA in the unused bytes.
        self.raw[self.address:self.address+16] = bytes.fromhex('0101000050d00c0b20021b0002fa0000')

    def slot(self):
        return snapshot(self.raw)['slots'][self.address]

    def test_relative_edit_is_independent_of_the_former_camera_record(self):
        for number in (1, 2):
            self.raw[self.address+12] = number
            slot = self.slot()
            self.assertEqual('X1ForegroundEdit', slot['family'])
            self.assertEqual([3280 << 16, 544 << 16], slot['position'])
            self.assertEqual((0, number, False), (slot['mode'], slot['patch'], slot['pending']))
            self.assertIsNone(slot['placementIndex'])
            self.assertNotIn('placementPointer', slot)
        self.raw[0x1F18] = 1
        self.raw[self.address+1] = 0
        self.assertTrue(self.slot()['pending'])
        self.assertTrue(self.slot()['sleeping'])
        self.raw[self.address] = 0
        self.assertFalse(self.slot()['occupied'])
        self.assertEqual(0xFA02, self.slot()['retained']['word0C'])

    def test_map_listeners_and_spatial_coincidence_never_establish_ownership(self):
        listener = actor(8, 'Logical.MapPatch')
        listener['visible'] = None
        listener['position'] = [3280 << 16, 544 << 16]
        report = check(self.raw, listener)
        self.assertEqual(1, report['nativeOutcomes']['missingManaged'])
        request = actor(9, 'Logical.X1ForegroundEdit', self.address)
        request['visible'] = None
        request['position'] = listener['position']
        request['nativeActor'] = dict(phase=1, mode=0, patch=2)
        report = check(self.raw, listener, request)
        self.assertEqual(1, report['nativeOutcomes']['matched'])
        for key in ('selector', 'position', 'mode', 'phase', 'patch'):
            self.assertEqual(1, report['variables']['X1ForegroundEdit'][key]['equal'])
        request['nativeActor']['patch'] = 1
        report = check(self.raw, listener, request)
        self.assertEqual(1, report['variables']['X1ForegroundEdit']['patch']['different'])

    def test_unreviewed_commands_keep_their_raw_status_only(self):
        for offset, value in ((1, 2), (11, 0x80), (12, 3)):
            before = self.raw[self.address+offset]
            self.raw[self.address+offset] = value
            slot = self.slot()
            self.assertTrue(slot['occupied'])
            self.assertIsNone(slot['family'])
            self.assertIsNone(slot['position'])
            self.assertIsNone(slot['placementIndex'])
            self.raw[self.address+offset] = before
