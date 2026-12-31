"""ENG-20261231-01. Separate retained fractions from later X3 pool membership."""
import os
from pathlib import Path
import unittest

import managed_x3_frost_piece as fx


class Structure(unittest.TestCase):
    def test_time_and_coordinate_conversions(self):
        self.assertEqual(fx.world(166912, 69632), (0x78C00, 0x49000))
        self.assertEqual(fx.short(0x48730), "0487.30")
        self.assertEqual((-16 * sum(range(1, 25))) & 255, 0x40)

    def test_trace_never_advances_a_fragment(self):
        for token in ("Activate(", "Advance(", "TryAllocate(", "Release(", "WriteRetained", "SetValue("):
            self.assertNotIn(token, fx.TRACE)
        self.assertIn('GetField("native", instance)', fx.TRACE)

    def test_history_filters_owner_and_time(self):
        rows = [fx.Change(t, "effects", s, 1, 1, 0, y, "X3DashDust")
                for t, s, y in ((3029, 0x1978, 0), (3034, 0x1958, 0x20), (3036, 0x1978, 0x60))]
        self.assertEqual(fx.history(rows, 0x1978, 3030, 3040), [(3036, "X3DashDust", 0, 0x60)])


@unittest.skipUnless(all(os.getenv(key) for key in ("XSHARP_TEST_X3_FROST_PIECES",
                     "XSHARP_TEST_ROM_X3", "XSHARP_TEST_X3_CAPTURES",
                     "XSHARP_TEST_X3_FROST_INITIAL_WRAM")), "Requires the private Frost profile and .NET 9 build")
class ManagedPieces(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene, cls.visits, cls.changes = fx.run(Path(os.environ["XSHARP_TEST_X3_FROST_PIECES"]))
        cls.host, cls.native = fx.compare(cls.scene, cls.visits, cls.changes)

    def test_full_precision_before_integer(self):
        for t, y, recorded in ((3166, 0x490A0, 0x49020), (3167, 0x48BD0, 0x48B50), (3168, 0x48730, 0x486B0)):
            self.assertEqual(fx.world(*self.host[t][0x1978])[1], y)
            self.assertEqual(fx.world(*self.native[t][0x1978])[1], recorded)

    def test_released_dust_preserves_the_delta(self):
        for slot, birth, free, start, end in ((0x1978, 3036, 3061, 96, 160), (0x1998, 3040, 3065, 48, 112)):
            trace = fx.history(self.changes, slot, 3030, 3166)
            self.assertEqual([(t, name, y) for t, name, _, y in trace],
                             [(birth, "X3DashDust", start), (free, "-", end), (3166, "X3FrostFragment", end)])

    def test_shell_reservations_and_adjacent_explosion(self):
        for t in (3019, 3140):
            owners = [r.kind for r in self.changes if r.t == t and r.header]
            self.assertEqual(owners, ["CrablasterShellPiece"]*4)
        self.assertEqual(fx.history(self.changes, 0x1938, 2974, 2995),
                         [(2974, "X3SmallExplosionEffect", 0, 176), (2995, "-", 0, 176)])

    def test_next_slot_selection(self):
        self.assertEqual(fx.history(self.changes, 0x18F8, 3160, 3191),
                         [(3162, "X3GroundDashSpark", 96, 64), (3170, "-", 96, 64),
                          (3191, "X3FrostFragment", 96, 64)])
        self.assertEqual((len(self.host[3251]), len(self.native[3251])), (2, 3))

    def test_report(self):
        self.assertEqual(fx.DEST.read_text(encoding="utf-8"), fx.render(self.scene, self.visits, self.changes))


if __name__ == "__main__":
    unittest.main()
