"""Validate retained camera links against the original placement and rectangle directories."""
import os
import unittest

import annotated_routines as asm
import native_camera_locks as locks
import native_placements as placements
from movie_scene_actors_x3 import lock_marker
from movie_scene_event_links import marker
from native_x3_catfish_scenes import BEGIN, CLIMB, FROST, HEART, NEONS, TORNADO, load_scene, word

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


class CameraSourceLinks(unittest.TestCase):
    def verify(self, game, stages):
        streams = placements.decode_directory(asm.load_game(game), placements.DIRECTORIES[game])
        counts = [0, 0]
        for stage, (_, _, rows) in enumerate(streams[:stages]):
            for row in rows:
                lock = (row.kind, row.selector) == (2, 0)
                if not lock and not (game == "X2" and (row.kind, row.selector, row.parameter) == (0, 4, 128)):
                    continue
                point = marker(game, stage, 0xFA02 + 5 * row.index, row.kind, row.selector, row.parameter)
                self.assertEqual([row.x << 16, row.y << 16], point, (stage, row.index))
                counts[0 if lock else 1] += 1
        return counts

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires US X2")
    def test_x2_placement_receipts_still_cover_camera_regions_and_lives(self):
        self.assertEqual([312, 19], self.verify("X2", 13))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3")
    def test_x3_placement_receipts_cover_both_doppler_routes(self):
        self.assertEqual([405, 0], self.verify("X3", 15))

    @unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3 and Catfish captures")
    def test_resident_slots_retain_the_link_after_the_camera_words_change(self):
        image = asm.load_game("X3")
        streams = placements.decode_directory(image, placements.DIRECTORIES["X3"])
        tables, rows, _, _ = locks.decode(image, locks.LAYOUTS["X3"])
        for name, fresh, resident in ((BEGIN, 8, 1574), (CLIMB, 6, 2788), (NEONS, 14, 2738),
                                      (HEART, 2, 1710), (FROST, 0, 0), (TORNADO, 0, 629)):
            counts = [0, 0]
            scene = load_scene(ROOT, name)
            for n in range(len(scene)):
                memory = scene.sample(n)
                stage = memory[0x1FAE]
                for d in range(0x1D18, 0x1E18, 16):
                    if not memory[d] or memory[d+10]:
                        continue
                    index, extra = divmod(word(memory, d+12) - 0xFA02, 5)
                    self.assertTrue(index >= 0 and extra == 0)
                    event = streams[stage][2][index]
                    self.assertEqual((2, 0, memory[d+11]), (event.kind, event.selector, event.parameter))
                    if memory[d+1] == 0:
                        self.assertEqual((event.x, event.y), (word(memory, d+5), word(memory, d+8)))
                        counts[0] += 1
                    else:
                        pointer = rows[tables[stage]][event.parameter]
                        self.assertEqual(pointer & 65535, word(memory, d+4))
                        self.assertEqual([event.x << 16, event.y << 16], lock_marker(memory, d), (name, n, d))
                        counts[1] += 1
            self.assertEqual([fresh, resident], counts, name)
