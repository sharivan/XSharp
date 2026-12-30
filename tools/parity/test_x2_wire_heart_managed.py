"""B90. Compare three isolated weather clocks during one observed Heart Tank acquisition.

The b278f85d private test build excludes X3GravityWellLightTests.cs (CS0103).
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents
from test_x2_wire_heart import refresh, wire
from test_x2_wire_weather_managed import fields


B2 = "b278f85d130287be3f85d863e2b8356148211937"
SOURCES = (
    "XSharp/Engine/Entities/X2WeatherSlots.cs",
    "XSharp.Gameplay.X2/X2WeatherSelection.cs",
    "XSharp.Gameplay.X2/X2WeatherTransition.cs",
    "XSharp.Gameplay.X2/WeatherSelectionController.cs",
)

PROGRAM = r"""
#nullable disable
using XSharp.Gameplay.X2;
""" + SYMBOL_CHECK + r"""
_ = hidden;
int[] Read() => Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
var initial = Read();
var ram = new byte[8192];
const int d = 0x1878;
ram[d] = 1;
ram[d+1] = 2;
ram[d+10] = 0x19;
ram[0x09CC] = (byte)initial[1];
ram[0x09DA] = (byte)initial[2];
ram[0x1F53] = (byte)initial[3];
int[] cells = [2, 3, 11, 15, 16, 20, 21, 30, 31];
for (int i=0; i<cells.Length; i++) ram[d+cells[i]] = (byte)initial[4+i];
var admitted = X2WeatherTransition.Restore(ram);
var skipped = X2WeatherTransition.Restore(ram);
var aligned = X2WeatherTransition.Restore(ram);
var last = typeof(X2WeatherTransition).GetField("previousLogic",instance);
static string Low(X2WeatherTransition t) => $"{t.AppliedWeather ?? 255} {t.Action} {t.Phase} {t.Transition} {t.Hold} {t.Toggle} {t.RowTimer}";
for (int t=1; t<=6842; t++)
{
    int[] v=Read();
    if (v[0]!=t || !X2WeatherSelection.TrySelect(v[1],v[2],()=>0,out byte candidate,out byte region))
        throw new InvalidDataException("Unexpected weather input");
    byte logic=(byte)v[3];
    if (v[4]!=0)
    {
        admitted.Advance(region,candidate,logic);
        if (v[5]==0)
        {
            skipped.Advance(region,candidate,logic);
            aligned.Advance(region,candidate,logic);
        }
        else
        {
            // Synthetic control. Retain the proven logic tick while the owner is gated.
            last.SetValue(aligned,logic);
        }
    }
    if (Low(admitted)!=Low(skipped) || Low(admitted)!=Low(aligned))
        throw new InvalidDataException($"Different visible state at {t}");
    Console.WriteLine($"{region} {candidate} {Low(admitted)} {admitted.TimingControls?.Queue.Timer ?? 0} {skipped.TimingControls?.Queue.Timer ?? 0} {aligned.TimingControls?.Queue.Timer ?? 0}");
}
"""


@unittest.skipUnless(os.getenv("XSHARP_TEST_B2_BUILD") and os.getenv("XSHARP_TEST_SCENE_DIR"),
                     "Set XSHARP_TEST_B2_BUILD and XSHARP_TEST_SCENE_DIR")
class WeatherHeartControl(unittest.TestCase):
    def test_stable_low_state_and_high_timer_divergence(self):
        build = Path(os.environ["XSHARP_TEST_B2_BUILD"])
        samples = wire.slope.frames(Path(os.environ["XSHARP_TEST_SCENE_DIR"]), wire.reference(wire.BASIC))
        actual, _, _ = refresh(samples, 579)
        records, before = fields(samples)
        lines = [*documents(build, SOURCES, revision=B2), records[0]]
        lines.extend(f"{line} {ram[0x1F29]}" for line, ram in zip(records[1:], samples[:-1], strict=True))
        replies = run_control(build, PROGRAM, lines, x2_gameplay=True)
        changed = []
        for t, (response, expected) in enumerate(zip(replies, before, strict=True), 1):
            values = list(map(int, response.split()))
            aligned = actual[t] if t >= 1890 else 0
            self.assertEqual(values[:10], expected, t)
            self.assertEqual(values[10:], [aligned if t < 3795 else 0, aligned], t)
            if values[9] != aligned:
                changed.append(t)
        self.assertEqual(changed, list(range(3706, 6843)))


if __name__ == "__main__":
    unittest.main()
