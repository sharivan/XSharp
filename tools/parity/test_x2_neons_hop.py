"""Native X2 USA controls for the first live Reploid hop and the stage clock."""
import importlib.util
import os
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_neons_release as release
import native_x2_neons_reploid as actor
from native_x2_neons_reploid import R


class ProbeTrace(actor.Trace):
    def append(self, pc):
        if pc == 0x08CB6F:
            self.p.probes.append(tuple(self.p.word(R + 5 + 3 * i) + ((self.p.byte(R + 0x29 + i) + 128) % 256 - 128)
                                       for i in range(2)))
        super().append(pc)


def project(cpu, px):
    cpu.probes = []
    for k in (5, 8):
        cpu.put(R + 0x22 + k - 5, cpu.word(R + k), 2)
    with patch.object(actor, "Trace", ProbeTrace):
        return actor.project(cpu, 700 if px == 812 else 685, 682, px, 788)


def ready(image, px):
    cpu = actor.marker(image)
    for _ in range(17):
        project(cpu, px)
    return cpu


def cell(cpu, x, y):
    page = cpu.byte(0x7EE800 + (x >> 8) + 32 * (y >> 8))
    return 0x7E2800 + 512 * page + 32 * ((y >> 4) & 15) + 2 * ((x >> 4) & 15)


MOVIE = Path(os.environ.get("XSHARP_TEST_MOVIES", "")) / "Moth Stage (begin with neons).bk2"


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
class ReploidHop(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = actor.asm.load_game("X2")

    def test_both_headings_through_the_apex_and_first_landing(self):
        for px, x, edge, costs in (
            (812, 645, 650, [25656, 25656, 25656, 25656, 26338, 25656, 25722, 27316, 27334, 27258, 27940, 27258, 22444]),
            (575, 642, 637, [25710, 25710, 25710, 25710, 26392, 25710, 25776, 27370, 27388, 27312, 27994, 27312, 27312]),
        ):
            with self.subTest(px=px):
                cpu = ready(self.image, px)
                self.assertEqual(project(cpu, px), costs[0])
                self.assertEqual(cpu.probes, [(edge, 925), (edge, 913), (edge, 937), (x, 909), (x-5, 909), (x+5, 909)])
                self.assertEqual([project(cpu, px) for _ in range(12)], costs[1:])
                self.assertEqual(cpu.byte(R + 3), 12 if px == 812 else 10)

    def test_one_solid_cell_changes_the_axes_and_preserves_fractions(self):
        for px, edge, row, clocks, contact, x, y in (
            (812, 650, 925, 19274, 1, 634, 925), (812, 650, 937, 26036, 1, 634, 925),
            (575, 637, 925, 19286, 2, 645, 925), (575, 637, 937, 26132, 2, 645, 925),
            (812, 645, 909, 19264, 8, 645, 928), (575, 645, 909, 19366, 8, 642, 928),
        ):
            with self.subTest(px=px, row=row):
                cpu = ready(self.image, px)
                self.assertEqual(actor.material(cpu, 663, 944), 0x3B)
                cpu.put(cell(cpu, edge, row), cpu.word(cell(cpu, 663, 944)), 2)
                self.assertEqual(project(cpu, px), clocks)
                self.assertEqual((cpu.byte(R + 43), cpu.word(R + 5), cpu.word(R + 8)), (contact, x, y))
                self.assertEqual((cpu.byte(R + 4), cpu.byte(R + 7)), (128, 192))
                self.assertEqual((cpu.word(R + 26), cpu.word(R + 28)), (0, 448))

    @unittest.skipUnless(MOVIE.is_file() and importlib.util.find_spec("compression"), "Needs the private BK2 and Python 3.14")
    def test_neons_prefix_is_inside_the_verified_release_stream(self):
        route = release.route
        self.assertEqual(route.full.live.digest(MOVIE).upper(), route.full.live.reference("MN")["movie_sha256"].upper())
        cpu, phase, pc, offset, pads = route.start(self.image, MOVIE, "MN")
        cpu.last = release.END
        cpu.visits = {}
        cpu.trace = release.Capture(cpu, None)
        rows = list(route.game.advance(cpu, phase, pc, offset, pads[:cpu.last-route.FIRST+1]))
        self.assertEqual(release.digest_rows(rows), release.read()["dispatch"])
        self.assertEqual(release.ex.digests(rows)["535"], [
            "2b3ac1aeba4608ee22d0de9ec62c6b6e2002e50552ac7b74eb96800852782c7d",
            "b89eacd229f2729c1aad22f010f3bf4d40398a0c3a5976a53caf7543769d4571"
        ])


if __name__ == "__main__":
    unittest.main()
