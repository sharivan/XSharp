"""B52. Sample b278f85d effect palettes and compare fresh and restored Sigma bursts."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_defeat_ink import ROWS
from native_probe import Probe
from test_x3_b52_sigma import FORMS, KAISER, WHITE, WINDOW, row


BIN = os.environ.get("XSHARP_TEST_X3_SIGMA_B2_MANAGED")


@unittest.skipUnless(BIN and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires X3 USA and a private b278f85d test build")
class SigmaEffectControls(unittest.TestCase):
    def test_live_classes_select_the_same_row_at_their_shared_tick(self):
        from managed_defeat_palette import read_palettes

        image = asm.load_game("X3")
        p = Probe(image, db=6)
        ordinary, active = ((0, *row(p, addr)[1:]) for addr in ROWS["X3"])
        controls = [(name, visit, True) for _, name, _, _ in FORMS for visit in range(93, 341)]
        controls += [(name, 123 + age, False) for _, name, _, _ in FORMS for age in (0, 154, 162)]
        results = read_palettes(BIN, controls, images={"X3": image})
        indexed = dict(zip(controls, results, strict=True))
        for (name, visit, exploding), result in indexed.items():
            self.assertEqual(result.tick, visit - 123)
            self.assertEqual(result.active, exploding and visit >= 123)
            self.assertTrue(result.words == (active if result.active else ordinary), (name, visit))
            if not result.active:
                self.assertEqual(result.scene, 0)
        for _, name, post, _ in FORMS:
            # Compare both absolute contact-relative visits and aligned task ages.
            differences = [visit for visit in range(93, 341)
                           if indexed[name, visit, True].active != (visit >= post - 1)]
            self.assertEqual(differences, list(range(min(123, post - 1), max(123, post - 1))))
            for age in range(186):
                blue = min(age // 2, 31)
                green = min(max((age - 92) // 2, 0), 31)
                white = age in (70, 71, 80, 81, 90, 91, *WHITE)
                current = indexed[name, 123 + age, True]
                self.assertEqual(current.scene, 0x7FFF if white else blue << 10 | green << 5)
                if age in WINDOW:
                    self.assertTrue(current.active)
                    self.assertTrue(indexed[name, post + age, True].active)

    def test_b278f85d_import_uses_the_transition_bit_but_a_new_kaiser_burst_uses_the_player(self):
        from managed_clock_control import run_control
        from test_x3_defeat_managed import ACTORS, PROGRAM

        cases = []
        for actor, _, _, flags in FORMS:
            for layer in (0, 1):
                for bounded in (0, 1):
                    player = 0x22 | layer << 4
                    attr = 0x34 if actor == KAISER else 0x24 | layer << 4
                    cases.append((13, flags, layer, bounded, player, attr))
        path = Path(BIN).expanduser().resolve(strict=True)
        records = [str(path), *(" ".join(map(str, c)) for c in cases)]
        answers = run_control(path, PROGRAM, records)
        schedules = {line.split()[0]: tuple(map(int, line.split()[1:])) for line in answers[:len(ACTORS)]}
        for _, name, _, _ in FORMS:
            self.assertEqual(schedules[name], (0, 62, 123, 124, 124, 43, 62, 612))
        different = []
        for case, line in zip(cases, answers[len(ACTORS):], strict=True):
            _, flags, layer, bounded, _, attr = case
            *values, game, stage = line.split()
            self.assertEqual((game, stage), ("X3", "13"))
            fields = list(map(int, values))
            native = (attr >> 4) & 1
            self.assertEqual(fields[:4], [layer] * 4)
            self.assertEqual(fields[4:9], [1 - layer, native, native, native, native])
            self.assertEqual(fields[9:], [2, 2, 2, 2, 255, 0, 0, 0, 1, 1])
            if fields[1] != native:
                different.append((flags, layer, bounded))
        self.assertEqual(different, [(1, 0, 0), (1, 0, 1)])


if __name__ == "__main__":
    unittest.main()
