"""X2 rematch pause admission, delayed decisions, held Start and menu dispatch."""
import os
from pathlib import Path
import unittest

import linux_x2_intro_pause as live
import native_x2_intro_pause as study
import managed_x2_intro_pause as host


class Visits(unittest.TestCase):
    def test_edge_can_span_a_wait(self):
        self.assertEqual([(t, study.sample(t), study.decision(t)) for t in range(491)
                          if study.sample(t) != study.decision(t)], [(33, 2351, 2381), (482, 2830, 2879)])
        self.assertEqual(study.sample(34), 2382)
        self.assertEqual(study.sample(483), 2880)
        self.assertEqual(live.WAITS, {2352: 2382, 2381: 2382, 2831: 2880, 2879: 2880})

    def test_transition_and_meter(self):
        self.assertEqual(study.phase(31), (0, 0, 0))
        self.assertEqual(study.phase(32), (0, 2, 0))
        self.assertEqual(study.phase(206), (0, 6, 4))
        self.assertEqual(study.phase(481), (0, 6, 14))
        self.assertEqual(study.phase(482), (2, 4, 0))
        self.assertEqual(study.phase(483), (2, 4, 4))
        self.assertEqual([study.meter(t) for t in (417, 418, 448, 480, 481, 482)], [0, 129, 144, 160, 32, 32])
        self.assertEqual(len(study.calendar().splitlines()), 19)

    def test_reject_incomplete_trace_and_unquoted_path(self):
        with self.assertRaises(ValueError):
            live.check([])
        with self.assertRaises(ValueError):
            live.render(Path("]]"))

    def test_all_rooms_and_the_stag_wait(self):
        self.assertEqual(len(host.SOURCES), 29)
        self.assertEqual(host.expected(5, False)["after"], (True, True, False, True))
        self.assertEqual(host.expected(5, True)["after"], (True, True, True, False))
        self.assertEqual(host.expected(8, False)["restored"], (True, True, True, False))
        with self.assertRaises(ValueError):
            host.expected(1, True)
        with self.assertRaises(ValueError):
            host.compare([])
        with self.assertRaises(ValueError):
            host.compare(["8 False before False False False True"]*2)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_B403_BUILD"), "Pinned Release build")
    def test_managed(self):
        self.assertEqual(host.run(Path(os.environ["XSHARP_TEST_B403_BUILD"])), 80)

    def test_page(self):
        self.assertEqual(study.DEST.read_text(encoding="utf-8"), study.render())

    @unittest.skipUnless(os.getenv("XSHARP_TEST_B403_PAIR"), "Private BizHawk logs")
    def test_repeated_cold_starts(self):
        base = Path(os.environ["XSHARP_TEST_B403_PAIR"])
        self.assertEqual(live.compare(base/"cold1", base/"cold2")[:2], (3005, live.RECEIPT))

@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Private X2 USA revision")
class Original(unittest.TestCase):
    def test_instructions(self):
        study.decode(study.asm.load_game("X2"))

    def test_raw_start_on_every_visit(self):
        study.replay(study.asm.load_game("X2"))


if __name__ == "__main__":
    unittest.main()
