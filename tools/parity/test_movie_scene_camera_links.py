"""Guard placement links after X3 camera slots replace their coordinates."""
import struct
import unittest
from unittest.mock import patch

import movie_scene_event_links as placements
from movie_scene_actors import ActorComparison
from movie_scene_actors_x3 import LOCK
from movie_scene_event_links_x2 import life_marker, lock_marker
from test_movie_scene_actors_x3 import managed


ADDRESS = 0x1D18


def lock():
    memory = bytearray(8192)
    memory[0x1FAE] = 5
    struct.pack_into('<H', memory, 0x1E60, 1280)
    struct.pack_into('<BBxxHHHBBH', memory, ADDRESS, 1, 2, 0xEA10, 1600, 1216, 0, 14, 0xFAC0)
    return memory


def marker(memory, position=(1408, 1664)):
    actor = managed(LOCK, ADDRESS, visible=None)
    actor['position'] = [x << 16 for x in position]
    rows = []
    comparison = ActorComparison('x3', observer=rows.append)
    comparison.observe(0, {'lock': actor}, memory)
    return next(row for row in rows if row['address'] == ADDRESS)['fields']['marker']


class CameraLinks(unittest.TestCase):
    def test_consumed_marker_uses_slot_link_independently_of_the_actors_origin(self):
        self.assertEqual('equal', marker(lock())['status'])
        mismatch = marker(lock(), (1409, 1664))
        self.assertEqual('different', mismatch['status'])
        self.assertEqual([1408 << 16, 1664 << 16], mismatch['native'])

    def test_the_placement_must_still_agree_with_the_selector_and_margins(self):
        for offset, value in ((0, 129), (1, 4), (2, 2), (3, 1), (5, 0), (6, 0), (8, 0),
                              (11, 13), (12, 0xC1), (12, 0xBB), (13, 0), (13, 0xFF)):
            with self.subTest(offset=offset, value=value):
                memory = lock()
                memory[ADDRESS + offset] = value
                self.assertEqual('unavailable', marker(memory)['status'])
        memory = lock()
        memory[0x1FAE] = 255
        self.assertEqual('unavailable', marker(memory)['status'])

    def test_a_second_active_claim_on_the_link_is_ambiguous(self):
        memory = lock()
        memory[ADDRESS+16:ADDRESS+32] = memory[ADDRESS:ADDRESS+16]
        self.assertEqual('unavailable', marker(memory)['status'])
        memory[ADDRESS+16] = 0
        self.assertEqual('equal', marker(memory)['status'])

    def test_the_uninitialized_slot_still_uses_its_own_words(self):
        memory = lock()
        memory[ADDRESS+1] = 0
        for i, point in ((5, 333), (8, 444)):
            struct.pack_into('<H', memory, ADDRESS+i, point)
        self.assertEqual('equal', marker(memory, (333, 444))['status'])

    def test_x2_keeps_its_own_rectangle_bounds_and_life_subtype(self):
        self.assertEqual([96 << 16, 864 << 16], lock_marker(1, 0, 0xFA02, 0xEE6F))
        self.assertIsNone(lock_marker(1, 0, 0xFA02, 0xEA10))
        memory = bytearray(8192)
        memory[0x1FAD], memory[0x1523] = 1, 128
        struct.pack_into('<H', memory, 0x1524, 0xFA34)
        self.assertEqual([848 << 16, 688 << 16], life_marker(memory, 0x1518))
        memory[0x1523] = 0
        self.assertIsNone(life_marker(memory, 0x1518))

    def test_an_unverified_source_stream_cannot_supply_a_marker(self):
        for game in ("X2", "X3"):
            with self.subTest(game=game), patch.object(placements, '_streams', return_value={5: '0' * 64}):
                with self.assertRaisesRegex(ValueError, 'Unverified'):
                    placements._markers.__wrapped__(game, 5)

    def test_two_doppler_routes_choose_different_indices_for_the_same_region(self):
        for stage, index in ((11, 9), (14, 8)):
            with self.subTest(stage=stage):
                point = placements.marker('X3', stage, 0xFA02 + 5 * index, 2, 0, 2)
                self.assertEqual([896 << 16, 1152 << 16], point)
                self.assertIsNone(placements.marker('X3', stage, 0xFA02 + 5 * index, 2, 0, 3))
