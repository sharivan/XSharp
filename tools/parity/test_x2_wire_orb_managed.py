"""B90. Keep the level action and camera timing checks separate for X2.

The b278f85d private test build excludes X3GravityWellLightTests.cs (CS0103).
"""
from hashlib import sha256
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents
import test_x2_weather_admission as admission

B2 = "b278f85d130287be3f85d863e2b8356148211937"
SOURCES = (
    "XSharp.Gameplay.X2/X2CameraEventScan.cs",
    "XSharp.Gameplay.X2/X2TriggerPlacementBuffer.cs",
    "XSharp.Gameplay.X2/X2NormalStageTasks.cs",
    "XSharp.Tests/X2CameraEventScanTests.cs",
)


class WireActions(admission.WeatherFieldUpdate):
    variable = "XSHARP_TEST_B2_BUILD"
    revision = B2


PROGRAM = r"""
#nullable disable
using XSharp.Gameplay.X2;
using System.Security.Cryptography;
""" + SYMBOL_CHECK + r"""
_ = hidden;
_ = instance;
byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2"));
if (Convert.ToHexString(SHA256.HashData(image)) != Console.ReadLine())
    throw new InvalidDataException("Different X2 image");
while (Console.ReadLine() is string line)
{
    int[] k = line.Split(' ').Select(int.Parse).ToArray();
    var places = new X2TriggerPlacementBuffer(0, (ushort)k[4], k[5] == 1);
    ushort[] links = k.Skip(6).Select(v => (ushort)v).ToArray();
    string result;
    try
    {
        int clocks = X2CameraEventScan.Measure((ushort)k[1], (ushort)k[3], (ushort)k[2], (ushort)k[3],
            image.AsSpan(0x29 * 0x8000, 0x8000), k[0], links, places);
        result = clocks.ToString();
    }
    catch (NotSupportedException ex) when (ex.Message == "This X2 enemy needs another startup routine.")
    {
        result = "startup";
    }
    Console.Write($"{result} {places.OccupiedEnemies} {places.AllocationCount} {places.PendingEnemies.Count}");
    if (places.AllocationCount == 1)
    {
        var attempt=places.Attempt(0);
        Console.Write($" {attempt.Hit} {attempt.Pool} {attempt.Skipped} {attempt.Success}");
    }
    foreach (var item in places.PendingEnemies)
        Console.Write($" {item.Slot} {item.Id} {item.Subtype} {item.X} {item.Y} {item.PlacementAddress}");
    Console.WriteLine();
}
"""


def scans():
    # Basic Movements visits. Stage 1 has a queueable $49 at the same leading edge.
    for previous, mask, skipped in ((446, 3, 2), (447, 3, 2), (446, 3, 2), (447, 5, 1)):
        for queue in (0, 1):
            yield [2, previous, 448, 784, mask, queue], ["startup", mask, 0, 0]
            yield [2, previous, 448, 784, mask, queue, 0xFA2A], [2174, mask, 0, 0]
            yield [2, previous, 448, 784, 0x7FFF, queue], [5448, 0x7FFF, 1, 0, 0, 3, 15, False]
        yield [1, previous, 448, 784, mask, 1], [
            3850+174*skipped, 7, 1, 1, 0, 3, skipped, True, skipped, 0x49, 0, 720, 896, 0xFA1B]
    # Centered crossings of the four distinct markers. Isolate event 72
    # by treating its two co-located neighbors 71 and 73 as already owned.
    for x, y, link, extra, also in (
            (448, 736, 0xFA2A, 0, []), (1184, 752, 0xFA70, 326, []),
            (2880, 224, 0xFB6A, 880, [0xFB65, 0xFB6F]), (4032, 224, 0xFB9C, 0, [])):
        yield [2, x-1, x, y, 0, 1, *also], ["startup", 0, 0, 0]
        yield [2, x-1, x, y, 0, 1, *also, link], [2174+extra, 0, 0, 0]
        yield [2, x-1, x, y, 0x7FFF, 1, *also], [
            5448+extra, 0x7FFF, 1, 0, int(link == 0xFB6A), 3, 15, False]


@unittest.skipUnless(os.getenv("XSHARP_TEST_B2_BUILD") and os.getenv("XSHARP_TEST_ROM_X2"),
                     "Set XSHARP_TEST_B2_BUILD and XSHARP_TEST_ROM_X2")
class WireScan(unittest.TestCase):
    def test_available_busy_and_preclaimed_with_positive_control(self):
        build = Path(os.environ["XSHARP_TEST_B2_BUILD"])
        image = load_game("X2")
        params, expected = zip(*scans())
        records = [*documents(build, SOURCES, revision=B2), sha256(image).hexdigest().upper(),
                   *(" ".join(map(str, values)) for values in params)]
        output = run_control(build, PROGRAM, records, x2_gameplay=True)
        for inputs, line, actual in zip(params, expected, output, strict=True):
            self.assertEqual(actual, " ".join(map(str, line)), inputs)


if __name__ == "__main__":
    unittest.main()
