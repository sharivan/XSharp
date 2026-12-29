"""Stage seven BG3 ownership, from the selected list to both map pages."""

from copy import deepcopy
import hashlib
import os
from pathlib import Path
from struct import unpack
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_object_programs as objects
import native_resource_streams as streams
import test_x2_bank01_rocket as rocket
from test_x2_crab_rematch import run, start
from test_x2_ostrich_blades import checkpoint


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2OstrichSky(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.data = objects.catalogue("X2", cls.image)

    def writes(self, selector):
        # The worker is checked separately. Here the outer task observes one
        # pending visit per request, with the queue drained between yields.
        _, batches = objects.probe_set("X2", self.image, self.data, 7, selector)
        for _, transfers in batches:
            for descriptor in transfers:
                mode, dest, size, source, bank = unpack("<BHHHB", descriptor)
                self.assertEqual((128, 127), (mode, bank))
                if dest < 0x1000:
                    yield dest * 2, size, source

    def test_shaft_uploads_a_repeat_of_the_stage_four_page(self):
        rows = list(self.writes(11))
        self.assertEqual([(0, 896), (4096, 1024), (5120, 1024), (6144, 1024), (7168, 1024)],
                         [(address, size) for address, size, _ in rows])
        self.assertEqual([0, 896, 1920, 2944, 3968], [offset - rows[0][2] for _, _, offset in rows])
        directory = self.data["stages"][7]["selectors"][11]
        load, = [row for row in self.data["loadSets"] if row["address"] == directory]
        banks = [int(r["resource"], 16) for r in load["records"][-3:]]
        self.assertEqual([0x82, 0x83, 0x83], banks)
        page = bytearray()
        for selector, key, size in ((0x3A, banks[0], 896), (0x3C, banks[1], 2048)):
            address = 0x060000 | objects.word(self.image, 0x06F831 + selector)
            worker, _ = streams.probe("X2", self.image, key)
            self.assertEqual(key, worker.byte(address))
            page.extend(worker.byte(0x7F0000 + i) for i in range(size))
        self.assertEqual("03E563824C1B05547715884EC1EBE227540884BFEA302E318678403805B7DE8E",
                         hashlib.sha256(page).hexdigest().upper())

    def test_boarding_preserves_scroll_and_the_first_move_wraps_the_vertical_word(self):
        encounter = rocket.X2Bank01Rocket()
        encounter.image = self.image
        for initial in (0, 1, 8, 0xFFF8):
            with self.subTest(initial=initial):
                p = encounter.prepare()
                p.put(0xBD, 0x50A5, 2)
                p.put(0xBF, initial, 2)
                encounter.board(p, 7784, 4995)
                for index in range(1, 121):
                    rocket.update(p, index)
                    self.assertEqual((0x17, 0x50A5, initial), (p.byte(0xC1), p.word(0xBD), p.word(0xBF)))
                rocket.update(p, 121)
                self.assertEqual((0x17, 0x50A5, (initial - 8) & 0xFFFF),
                                 (p.byte(0xC1), p.word(0xBD), p.word(0xBF)))

    def test_same_stage_retry_clears_the_latch_before_loading_the_destination(self):
        initial = checkpoint(self.image)
        for point, obj, palette in ((3, 0, 2), (1, 2, 1), (2, 9, 4), (0, 1, 0)):
            with self.subTest(point=point):
                p = deepcopy(initial)
                p.put(0x1FB3, 1)
                p.put(0x1FB4, point)
                p.put(0xC1, 0x17)
                p.put(0xBD, 0x50A5, 2)
                p.put(0xBF, 0xE8F8, 2)
                run(p, 0x99AA, stop={0x86CD}, limit=60000)
                self.assertEqual((0x17, 0, 0), (p.byte(0xC1), p.word(0xBD), p.word(0xBF)))
                start(p)
                self.assertEqual((7, point, obj, palette),
                                 (p.byte(0x1FAD), p.byte(0x1FB4), p.byte(0x1F18), p.byte(0x1F1A)))
                self.assertEqual((0x13, 0, 0), (p.byte(0xC1), p.word(0xBD), p.word(0xBF)))

    def test_only_the_storm_sets_own_the_same_pages(self):
        for selector in (0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 12, 13):
            with self.subTest(selector=selector):
                writes = list(self.writes(selector))
                if selector in (8, 9):
                    self.assertEqual([(0, 1024), (4096, 1024), (5120, 1024), (6144, 1024), (7168, 1024)],
                                     [(address, size) for address, size, _ in writes])
                else:
                    self.assertEqual([], writes)


if __name__ == "__main__":
    unittest.main()
