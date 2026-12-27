"""Requested and effective X1 bounds are independent during actor-owned camera pins."""
import struct
import unittest

from movie_scene_globals import measurements


def fixed(*positions):
    return [n << 16 for n in positions]


class CameraPinTests(unittest.TestCase):
    def setUp(self):
        self.scene = bytearray(8192)
        self.scene[0x1E49] = 2
        struct.pack_into('<6H', self.scene, 0x1E56, 130, 163, 192, 197, 163, 163)
        struct.pack_into('<4H', self.scene, 0x1E68, 176, 126, 192, 448)
        self.view = dict(bounds=fixed(130, 176, 419, 672),
                         requestedBounds=fixed(163, 176, 419, 672),
                         state=dict(size=fixed(256, 224), unconstrained=False, focus=None),
                         transition=dict(left=None, right=None, top=192 << 16, bottom=421 << 16))
        self.row = dict(other=dict(level=dict(game='X1', stage=0), timing={}),
                        player=None, camera=self.view)

    def read(self):
        return measurements('x1', self.scene, self.row)

    def test_actor_target_and_published_horizontal_limits_are_both_compared(self):
        rows = self.read()
        target = fixed(163, 176, 419, 672)
        effective = fixed(130, 192, 419, 421)
        self.assertEqual(rows['requestedBounds'], (target, target))
        self.assertEqual(rows['bounds'], (effective, effective))
        self.view['requestedBounds'][0] -= 1
        self.assertNotEqual(*self.read()['requestedBounds'])
        self.assertEqual(self.read()['bounds'], (effective, effective))
        self.view['requestedBounds'][0] += 1
        self.view['bounds'][0] += 1
        self.assertNotEqual(*self.read()['bounds'])
        self.assertEqual(self.read()['requestedBounds'], (target, target))

    def test_missing_target_does_not_infer_a_pin_from_the_effective_right_edge(self):
        self.view['requestedBounds'] = None
        self.assertNotEqual(*self.read()['requestedBounds'])
        self.assertEqual(*self.read()['bounds'])

    def test_missing_published_pair_cannot_be_filled_from_the_actor_target(self):
        self.view['bounds'] = None
        self.assertNotIn('bounds', self.read())
        self.assertEqual(*self.read()['requestedBounds'])
