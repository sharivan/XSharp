"""P01. Isolate the three CX4 retirement boundaries in XSharp at 999a448e."""
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
import native_x2_moth_slope as slope

PROGRAM = r"""
using System.Text.Json;
using XSharp.Engine.Parity;

string? line;
while ((line = Console.ReadLine()) != null)
{
    var input = JsonSerializer.Deserialize<Input>(line)!;
    var clock = new SnesNtscCpuClock(input.Origin, 0, 225, input.Odd);
    clock.AdvanceCpuWork(input.Write);
    long begin = clock.MasterCycles - clock.HorizontalMasterCycles;
    string result;
    try
    {
        long ready = Cx4DeviceTiming.Completion(clock, input.Ticks, followsPageRead: true);
        result = (ready - begin).ToString();
    }
    catch (NotSupportedException ex) when (ex.Message.Contains("exact coprocessor phase"))
    {
        result = "phase";
    }
    Console.WriteLine($"{begin} {clock.HorizontalMasterCycles} {result}");
}
record Input(long Origin, bool Odd, long Write, int Ticks);
"""


@unittest.skipUnless(os.environ.get("XSHARP_TEST_CLOCK_BUILD"), "Requires .NET 9 and the 999a448e test build")
class CompiledSlopeRetirement(unittest.TestCase):
    def test_marginal_commands_and_neighbors(self):
        data = json.loads(slope.DEST.with_suffix(".json").read_bytes())["playback"]
        phase = slope.moth.vblank_phase(1, data["origin"])
        records, expected = [], []
        for i, origin, offset, ticks, trigger, _, _ in data["marginal"]:
            current = phase.at(i)
            self.assertEqual(origin, current.origin)
            for delta in (-1, 0, 1):
                command = slope.timing(current, offset, ticks+delta)
                self.assertEqual(command.trigger, trigger)
                issued = offset+522+(command.page_reads-1)*slope.RETRY
                begin = slope.cx.stamp(current, issued)-trigger
                records.append(json.dumps(dict(Origin=origin, Odd=current.odd, Write=issued, Ticks=ticks+delta)))
                result = "phase" if delta == 0 else str(1364*command.lines)
                expected.append(f"{begin} {trigger} {result}")
        self.assertEqual(len(expected), 9)
        actual = run_control(Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]), PROGRAM, records)
        self.assertEqual(actual, expected)


if __name__ == "__main__":
    unittest.main()
