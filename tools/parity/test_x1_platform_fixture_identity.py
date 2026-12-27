"""Portable fixture checks run without the native execution schedule."""
import unittest

import native_x1_platform_tables as hover


class PlatformFixtureIdentity(unittest.TestCase):
    def test_git_and_windows_newlines_describe_the_same_rows(self):
        lf = b"tick,speed\n1,-20\n"
        self.assertEqual(hover.fixture_digest(lf), hover.fixture_digest(lf.replace(b"\n", b"\r\n")))
        self.assertNotEqual(hover.fixture_digest(lf), hover.fixture_digest(lf.replace(b"-20", b"-21")))
