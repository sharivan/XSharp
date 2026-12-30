"""P01. Separate the saved player work from the remaining phase at the ninth column."""
import json
import os
from pathlib import Path
import unittest

from managed_clock_control import run_control
import native_x2_moth_ready as ready
from native_x3_frost_post import Trace
from native_probe import Probe
from native_x3_poll_clock import Phase, USABLE

BUDGET = 262*USABLE
# Reference with the palette in the 999a448e approach. The initial
# admitted pass has already started at V1,H0. Display 477 is even.
EVEN = 225*1364+6*262*1364-3*4
ODD = 2400734446-122
PROGRAM = """
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
foreach (var (origin, odd) in new[] { (225L*1364+6*262*1364-3*4, false), (2400734446L-122, true) })
{
    for (int shift = 0; shift < 54; shift += 2)
    {
        var clock = new SnesNtscCpuClock(origin-400+shift, 1364-400+shift, 224, odd);
        var loader = new X2ObjectGraphicsLoader();
        loader.Queue.Append([new(0,0,0,512), new(0,0,0,384)]);
        var result = X2NormalPlayerAdmission.Run(clock, loader, 0xC100, 0xC100, 7832,
            [64,128,32,8,4,1], [64,64,64,64]);
        long start = clock.MasterCycles-origin;
        clock.AdvanceCpuWork(odd ? 304090 : 298236);
        Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new long[] {
            odd ? 1 : 0, shift, result.InterruptedLoad ? 0x8103 : 0x8100, result.NmiEntry!.Value-origin,
            result.Controller.IntrinsicMasterCycles, start, clock.Scanline, clock.HorizontalMasterCycles }));
    }
}
"""


def receipt():
    data = json.loads((ready.live.DEST/"p01-moth-interrupt.json").read_bytes())
    return data["cpu"], next(item for item in data["intervals"] if item["frame"] == 483)


def remaining(line, horizontal):
    # Both callback clocks are after refresh, on a regular line.
    return (225-line)*1364-horizontal-(224-line)*40


class FirstHold(unittest.TestCase):
    def test_direction_palette_and_phase_have_different_owners(self):
        work, row = receipt()
        self.assertEqual((work["directionDelta"], work["paletteDelta"]), (136, 5718))
        self.assertEqual(row["mainNet"]-298236, row["playerNet"]-21204)
        self.assertEqual(row["playerNet"]-21204, work["total"])
        base = 25890+52+3524
        live = 25898+52+22+3524
        self.assertEqual((base, live), (29466, 29496))
        before, after = BUDGET-base-298236, BUDGET-4-live-row["mainNet"]
        self.assertEqual((before, after), (remaining(210, 714), remaining(214, 1306)))
        self.assertEqual((before, after, before-after), (19186, 13298, 5888))
        self.assertEqual(before-after-work["total"], 8+22+4)
        self.assertEqual(ODD+BUDGET-4+262*40+112, row["clock"])

    def test_interrupt_window_samples_not_instruction_starts(self):
        # Measured CPU work from CF49 to DD15. The final fetch of
        # LDY #$0001 starts 16 clocks after the opcode callback.
        base = remaining(210, 714)
        def stacked(delay):
            at = 13292-(base-delay)
            if at-8 >= 6:  # preceding STA direct, final data write
                return 0xDD15
            if at+16 >= 6:
                return 0xDD18
            return None
        self.assertEqual([stacked(n) for n in (5882, 5884, 5888, 5906, 5908)],
                         [None, 0xDD18, 0xDD18, 0xDD18, 0xDD15])
        work, row = receipt()
        self.assertIsNone(stacked(work["total"]))
        self.assertEqual(stacked(work["total"]+34), row["saved"])
        self.assertEqual(13292+24+94-13298, 112)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
    def test_word_load_is_three_slow_fetches(self):
        p = Probe(ready.moth.asm.load_game("X2"), db=6, m=16, ix=16)
        p.trace = Trace(p)
        p.run(0xDD13, stop=(0xDD18,), limit=3)
        self.assertEqual((p.trace, p.trace.start[0xDD15], p.trace.elapsed, p.y), ([0xDD13, 0xDD15], 32, 56, 1))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_CLOCK_BUILD"), "Optional XSharp 999a448e test build")
    def test_two_fields_all_27_phases_at_the_compiled_entry(self):
        lines = run_control(os.environ["XSHARP_TEST_CLOCK_BUILD"], PROGRAM, [], x2_gameplay=True)
        self.assertEqual(len(lines), 54)
        chosen, actual = [], []
        for index, line in enumerate(lines):
            odd, n, pc, vector, work, start, v, h = json.loads(line)
            self.assertEqual((odd, n//2, n % 2, work), (index//27, index % 27, 0, 3524))
            self.assertEqual((pc, vector), ready.interrupt(-400+n+22+24+14+22))
            phase = Phase(483, ODD if odd else EVEN, bool(odd))
            if not odd and (v, h) == (210, 714):
                self.assertEqual(start, ready.cx.stamp(phase, 29466)-phase.origin)
                chosen.append((pc, vector))
            if odd and (pc, vector) == (0x8103, 122):
                self.assertEqual(start, ready.cx.stamp(phase, 29496)-phase.origin)
                actual.append((v, h))
        self.assertEqual(chosen, [(0x8100, 114), (0x8100, 120)])
        self.assertEqual(actual, [(214, 1306)])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_MOTH_PAIRS"), "Optional paired Moth observations")
    def test_neons_hook_positions_in_both_runs(self):
        for mode in ready.live.MODES:
            path = Path(os.environ["XSHARP_TEST_MOTH_PAIRS"])/"MN"/mode/"beam.csv"
            events = ready.moth.grouping(ready.live.events(path, "MN"))
            phase = Phase(483, ODD, True)
            for pc, offset in [(0x7E2000, 122), (0x7E2042, 25898), (0x8105, 26020), (0xCE75, 29496),
                               (0xCF49, 333586)]:
                row = ready.live.single(events[483], 483, pc)
                self.assertEqual(row["cycles"], ready.cx.stamp(phase, offset))
                self.assertTrue(phase.matches(row))
            after = ready.live.single(events[484], 484, ready.moth.VECTOR)
            self.assertEqual((after["stacked"], after["cycles"]-phase.at(484).origin), (0xDD18, 112))


if __name__ == "__main__":
    unittest.main()
