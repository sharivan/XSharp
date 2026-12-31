"""Guard the Hornet report and its isolated managed comparison."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x3_hornet_orbit as h


class Controller(unittest.TestCase):
    def test_no_incomplete_duplicate_or_shifted_results(self):
        path = {(1, 1, 0, 254): (0, 2, 3)}
        line = "F 1 1 0 254 0 2 3"
        h.compare([line], path, {})
        for lines in ([], [line, line], [line[:-1] + "4"]):
            with self.assertRaises(ValueError):
                h.compare(lines, path, {})

    @unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "X3 USA required")
    def test_page_from_execution(self):
        image = h.asm.load_game("X3")
        self.assertEqual(h.PAGE.read_text(encoding="utf-8"), h.render(image, *h.samples(image)))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3") and os.getenv("XSHARP_TEST_HORNET_ASSEMBLIES"),
                         "Pinned assemblies, symbols and X3 required")
    def test_flight_and_dispatch(self):
        h.verify_source()
        h.compare(h.compiled(os.environ["XSHARP_TEST_HORNET_ASSEMBLIES"]), *h.samples(h.asm.load_game("X3")))
