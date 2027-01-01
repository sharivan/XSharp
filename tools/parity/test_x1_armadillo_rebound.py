"""B306. Test charged shot exclusion, recoil and radial projectile origins."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_armadillo_rebound as r

BUILD = os.environ.get("XSHARP_TEST_ARMADILLO_BUILD")
DIGEST = "456deaf763702e96f53ec013f631fff4fddc97c9f0a8402ee3e826f33ece2bc5"


class Scope(unittest.TestCase):
    def test_cases_and_source_markers(self):
        cases = set(r.cases())
        self.assertEqual(len(cases), 44)
        self.assertEqual(sum(c.control == 0 for c in cases), 32)
        self.assertTrue(all(c.request == 8 and c.seed == 4 for c in cases if c.control == 2))
        page = r.PAGE.read_text(encoding="utf-8")
        for token in (r.host.BUILD, r.host.REVISION, DIGEST):
            self.assertIn(token, page)

    def test_host_trace_rejects_wrong_slot_column_or_skipped_visit(self):
        row = "80 4 8 0 425 0 3 1 64 -3 64 0 2 0 0 0 0 0 2 0 0 Wait 32 0 0 0 0"
        parsed, _ = r.parse([row])
        self.assertEqual(parsed[r.Case(80, 4, 8, 0, 425)][0].before, r.Record(True, 64, -3, 0, 2))
        for invalid in (row.replace("425 0 3", "425 0 1"), row.replace("425 0 3", "425 1 3")):
            with self.assertRaises(ValueError):
                r.parse([invalid])


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to the private image")
class Rebound(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = r.asm.load_game("X1")
        cls.native = r.native(cls.image)
        if BUILD:
            cls.observed = r.verify(cls.native, r.host.commands(BUILD, r.cases()))

    def test_counter_contact_reload_and_push(self):
        self.assertEqual(sum(map(len, self.native.values())), 2136)
        for start in r.ROOMS:
            for side in (1, -1):
                for req, t, x in ((2, 13, 40), (8, 10, 32)):
                    rows = self.native[r.Case(side * 80, 4, req, 0, start)]
                    self.assertEqual(r.gains(rows), [t])
                    self.assertEqual((rows[t].phase, rows[t].before.x), ("CounterStart", x * side))
                    self.assertEqual((rows[t].gate, rows[t].retained), (1, (side * 14, -3)))
                    self.assertEqual(rows[t + 1].before, r.Record(True, side * 14, -3, 0, 2))
                    self.assertEqual([(v.body, v.push) for v in rows[t:t + 4]],
                                     [(0, 2), (0, 2), (-2 * side, 1), (-4 * side, 0)])
                    self.assertEqual(r.removed(rows), t + 15)
                    self.assertEqual((len(rows) - 1, rows[-1].body, rows[-1].fan), (t + 109, -4 * side, 8))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_CURRENT_BUILD"), "Set XSHARP_TEST_CURRENT_BUILD to a fresh test build")
    def test_current_weapon_pass_matches_guard_recoil_and_launch(self):
        from managed_field_symbols import current_documents
        build = Path(os.environ["XSHARP_TEST_CURRENT_BUILD"]).resolve(strict=True)
        inputs = list(current_documents(build, r.host.SOURCES))
        inputs.extend(" ".join(map(str, case)) for case in self.native)
        lines = r.host.run_control(build, "#define CHECK_RECOVERY\n" + r.host.PROGRAM, inputs,
                                   moq=True, x1_bosses=True)
        observed, weapons = r.parse(lines)
        self.assertEqual(observed.keys(), self.native.keys())
        for case, expected in self.native.items():
            with self.subTest(case=case):
                actual = observed[case]
                self.assertEqual(len(actual), len(expected))
                contacted = False
                for t, (cpu, engine) in enumerate(zip(expected, actual)):
                    contacted |= bool(cpu.gain or cpu.damage)
                    # Stale coordinates before contact and after release belong
                    # to different allocations. Compare only live contact words.
                    if not contacted or not cpu.before.active:
                        cpu = cpu._replace(retained=engine.retained)
                    self.assertEqual(cpu, engine, (case, t, cpu, engine))
                    if cpu.gain:
                        self.assertEqual(weapons[case][t].after, 0)

    def test_pellet_and_failed_guard(self):
        for case, rows in self.native.items():
            if case.seed == 3:
                self.assertEqual((rows[-1].phase, rows[-1].hp, r.gains(rows)), ("HurtStart", 31, []))
            elif not case.request:
                self.assertEqual(r.gains(rows), [9])
                self.assertEqual((rows[-1].phase, rows[-1].fan), (r.guard.FORKS[case.start], 0))

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_ARMADILLO_BUILD to the trusted Release test directory")
    def test_host_repeated_reflections_and_last_overlap(self):
        managed, shots, _ = self.observed
        for side in (1, -1):
            for request, t, counts in ((2, 13, (4, 3, 3)), (8, 10, (4, 4, 3))):
                for dx, count in zip((79, 80, 81), counts, strict=True):
                    case = r.Case(side * dx, 4, request, 0, 425)
                    rows = managed[case]
                    self.assertEqual(r.gains(rows), list(range(t, t + count)))
                    self.assertTrue(shots[case][t + count].overlap)
                    self.assertEqual(rows[t + count].gain, 0)
                    self.assertEqual((rows[-1].fan, rows[-1].body), (8, -4 * count * side))

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_ARMADILLO_BUILD to the trusted Release test directory")
    def test_host_interventions_separate_recoil_and_slot_retention(self):
        managed, _, _ = self.observed
        for start in r.ROOMS:
            for side in (1, -1):
                for req, t in ((2, 13), (8, 10)):
                    rows = managed[r.Case(80 * side, 4, req, 1, start)]
                    self.assertEqual((r.gains(rows), rows[-1].body), ([t], -4 * side))
                    self.assertEqual((rows[t].gate, r.removed(rows)), (0, t + 7))
                controlled = managed[r.Case(side * 80, 4, 8, 2, start)]
                self.assertEqual((controlled[10].gate, controlled[10].retained), (1, (14 * side, -3)))
                self.assertEqual((controlled[11].gate, r.removed(controlled)), (2, 25))

    @unittest.skipUnless(BUILD, "Set XSHARP_TEST_ARMADILLO_BUILD to the trusted Release test directory")
    def test_regeneration(self):
        self.assertEqual(self.observed[2], DIGEST)
        self.assertEqual(sum(map(len, self.observed[0].values())), 3588)
        self.assertEqual(r.render(self.image, self.native, self.observed), r.PAGE.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()
