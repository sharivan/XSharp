"""B406. Verify campaign load requests and the later-binary replay of the ten-checkpoint package."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import managed_x2_rematch_reload as probe


BUILD = os.environ.get("XSHARP_TEST_X2_RELOAD_BUILD")
LOAD = "c002153285373b4dea4a4434a7ebadc91198fe633a718f99c1f3bb0df87942be"
DEPART = "b92fdf0768b2bc86bcd8e0aedf312f3e1e190178c72272ebe83216e8653871ab"


class Campaign(unittest.TestCase):
    def test_sources_and_input_package(self):
        probe.check_sources()
        self.assertEqual(len(set(probe.ADDITIONAL + probe.host.SOURCES)), 36)
        self.assertEqual(probe.sha256((probe.asm.ROOT / probe.PACKAGE).read_bytes()).hexdigest(), probe.PACKAGE_ID)

    def test_recorded_load_requests(self):
        rows = probe.expected()
        self.assertEqual(len(rows), 10)
        self.assertEqual(probe.host.digest(rows), LOAD)
        self.assertEqual(probe.host.digest(probe.host.expected()), DEPART)
        for row in rows:
            path, config, current, fallback, count, ticks, fades, stage, point, mask, var, done, same, all_eight = row.split()
            self.assertEqual((count, fades, stage, mask, var, done, same), ("10", "61", "12", "0", "4", "True", "True"))
            self.assertEqual(ticks, "388" if path == "normal" else "66")
            self.assertEqual(point, current if current != "-1" else fallback)
            self.assertEqual(all_eight, str(config == "selected"))

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_X2_RELOAD_BUILD for the ten-checkpoint 12d90e3ea host")
    def test_level_loading_with_selected_and_authored_campaigns(self):
        self.assertEqual(probe.host.digest(probe.replay(BUILD)), LOAD)

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_X2_RELOAD_BUILD for the ten-checkpoint 12d90e3ea host")
    def test_later_build_reproduces_the_departure_and_selector_records(self):
        self.assertEqual(probe.check_departure(BUILD), DEPART)

    def test_regenerate(self):
        self.assertEqual(probe.DEST.read_text(encoding="utf-8"), probe.render())


if __name__ == "__main__":
    unittest.main()
