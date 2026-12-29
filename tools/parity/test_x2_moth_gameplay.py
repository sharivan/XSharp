"""P01/G08. Check both continuous Moth routes and the interrupted CPU boundaries."""

import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_moth_gameplay as game
from native_probe import C, Probe
from native_x3_frost_post import Trace


def receipt():
    return json.loads(game.DEST.with_suffix(".json").read_bytes())


class GameplayTests(unittest.TestCase):
    def test_slope_decoder_bus_cycles(self):
        for op in ("CLC", "SEC", "TXA"):
            self.assertEqual(game.sampling(op, "i", 14), (6, True))
        for shape in (("JMP", "w", 24), ("ASL", "d", 38), ("PEA", "w", 40), ("PHA", "i", 30),
                      ("ADC", "d", 32), ("CMP", "l", 48), ("PHP", "i", 22), ("JSR", "w", 46)):
            self.assertEqual(game.sampling(*shape), (8, False))
        for shape in (("SEC", "i", 16), ("ASL", "a", 14), ("JSR", "J", 62)):
            with self.assertRaises(ValueError):
                game.sampling(*shape)

    def test_rebuild_page_and_reject_changed_evidence(self):
        self.assertEqual(game.render(receipt()), game.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for path in (("MN", "edges", 0, 3), ("MN", "edges", 1, 4), ("MB", "edges", 1, 2),
                     ("MN", "selected", 0, 2), ("MB", "lists", 0, 1), ("MN", "meters", 0, 1),
                     ("MB", "dma", "general"), ("MN", "sites", "008105"), ("MB", "kinds", "retained")):
            changed = receipt()
            ref = changed
            for name in path[:-1]:
                ref = ref[name]
            ref[path[-1]] += 2
            with self.subTest(path=path), self.assertRaises(ValueError):
                game.verify(changed)
        for key in ("MN", "MB"):
            for name in receipt()[key]["totals"]:
                changed = receipt()
                changed[key]["totals"][name] += 2
                with self.subTest(key=key, name=name), self.assertRaises(ValueError):
                    game.verify(changed)

    def test_no_double_counting_at_189_and_no_missing_early_dma(self):
        def checks():
            return [json.loads(m.DEST.with_suffix(".json").read_bytes())
                    for m in (game, game.boot, game.ready, game.moth)]
        game.check_join(*checks())
        for path in ((0, "MN", "dma", "oam"), (0, "MB", "selected", 0, 5), (1, "lowBytes"),
                     (2, "selected", -1, -1), (3, "cases", "MB", "proof", "callbacks")):
            inputs = checks()
            dest = inputs
            for k in path[:-1]:
                dest = dest[k]
            dest[path[-1]] += 2
            with self.subTest(path=path), self.assertRaises(ValueError):
                game.check_join(*inputs)

    def test_both_interrupted_tasks_and_decoder_post(self):
        rows = {r[0]: r for r in receipt()["MN"]["selected"]}
        self.assertEqual(rows[483][8:], [333586, None, None, None, None, None])
        self.assertEqual(rows[484][4:9], [None]*5)
        self.assertEqual(rows[484][9:13], [8958, 19354, 42212, 53138])
        self.assertEqual(rows[490][12]+1132-game.hold.WINDOW, 4)
        self.assertEqual(rows[491][1:], ["00817E", 120, 5338]+[None]*9+[8824])
        self.assertEqual(rows[494][1:5], ["00B31E", 118, 19638, 22102])
        self.assertEqual(rows[495][1:5], ["00B319", 142, 15252, 18292])

    def test_short_line_position_and_refresh_are_reversible(self):
        for odd in (False, True):
            phase = game.Phase(189, 2295668720, odd)
            for line in (0, 15, 16, 36, 37, 261):
                for h in (0, 530, 534, 538, 1318):
                    offset = 1324*line+h-4*int(odd and line > 15)
                    self.assertEqual(game.elapsed(phase, game.cx.stamp(phase, offset)), offset)
        with self.assertRaises(ValueError):
            game.elapsed(phase, phase.origin+548)
        with self.assertRaises(ValueError):
            game.sampling("JSL", "l", 62)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Supply X2 USA")
class GameplayCpuTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = game.moth.asm.load_game("X2")

    def crossing(self, start, edge, *, wide=False):
        p = Probe(self.image, db=6, m=16 if wide else 8, ix=16, a=0x164)
        p._ram.update({0x7E0000+i: 0 for i in range(8192)})
        p.trace = game.TraceGame(p, None)
        p.trace.edge = edge
        p.run(start, stop=game.Until(p.trace, -1), limit=3)
        return p

    def test_crossing_store_finishes_after_the_low_wram_sample(self):
        p = self.crossing(0xB2ED, 2, wide=True)
        self.assertEqual((p.pc, p.trace.poll), (0xB2EF, (0xB2ED, -2, 22, 30)))
        self.assertEqual(p.trace.sample[0xFB:0xFD], bytes(2))
        self.assertEqual(p.word(0xFB), 0x164)

    def test_implied_read_replaces_the_last_idle_on_the_accepted_step_only(self):
        p = self.crossing(0xB31C, 6)
        self.assertEqual(p.trace, [0xB31C, 0xB31D])
        self.assertEqual((p.pc, p.x, p.y, p.trace.elapsed), (0xB31E, 1, 1, 30))
        self.assertEqual(p.trace.poll, (0xB31D, 8, 16, 24))

    def test_unequal_comparison_can_flip_carry_without_changing_clocks(self):
        result = []
        for value in (0, 0x2000, 0x201):
            p = Probe(self.image, db=6, m=16, ix=16, a=0x201)
            p.trace = Trace(p)
            p.put(0x7FD000, value, 2)
            p.run(0xB2F7, stop=(0xB2FE,), limit=4)
            result.append((p.trace.elapsed, bool(p.p & C)))
        self.assertEqual(result, [(78, True), (78, False), (70, True)])


@unittest.skipUnless(os.getenv("XSHARP_TEST_MOTH_PAIRS") and os.getenv("XSHARP_TEST_SCENE_DIR"),
                     "Supply private Moth captures and scene root")
class GameplayReplay(unittest.TestCase):
    def test_calculate_before_reading_later_observations(self):
        actual = game.evidence(Path(os.environ["XSHARP_TEST_MOTH_PAIRS"]), Path(os.environ["XSHARP_TEST_SCENE_DIR"]))
        game.verify(actual)
        self.assertEqual(actual, receipt())


if __name__ == "__main__":
    unittest.main()
