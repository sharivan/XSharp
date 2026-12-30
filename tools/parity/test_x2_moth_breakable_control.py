"""P04. Compare the stage-one breakable policy and the compiled fragment subtype gate."""

import json
import os
from pathlib import Path
import unittest

from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes

SOURCES = (
    "XSharp/Engine/Entities/Objects/Breakable.cs",
    "XSharp.Enemies.X2/X2DebrisMotion.cs",
    "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs",
    "XSharpShared/Math/Fixed/FixedSingle.cs",
    "XSharpShared/Math/Fixed/Geometry/Vector.cs",
)

RULES = Path(__file__).resolve().parents[1] / "levels" / "x2-breakables.json"
PROGRAM = r"""
using XSharp.Enemies.X2;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using System.Text.Json;
#nullable disable
PREAMBLE
#nullable enable

using var input = JsonDocument.Parse(Console.ReadLine()!);
var rules = input.RootElement;
var target = new Breakable {
    StartingHealth = rules.GetProperty("StartingHealth").GetInt32(),
    AcceptedWeapons = rules.GetProperty("AcceptedWeapons").GetString() ?? throw new InvalidDataException(),
    WeaponDamage = rules.GetProperty("WeaponDamage").GetString() ?? throw new InvalidDataException(),
    ReplacementMapOffset = rules.GetProperty("ReplacementMapOffset").GetInt32(),
    ReplaceMapOnBreak = rules.GetProperty("ReplaceMapOnBreak").GetBoolean(),
};
foreach (string variant in new[] { "normal", "charged" })
{
    bool accepts = target.TryResolveWeaponDamage(new("spin_wheel", variant), 100, out var damage);
    Console.WriteLine($"{variant} {accepts} {damage.Floor()} {target.StartingHealth.Floor()} " +
                      $"{target.ReplaceMapOnBreak} {target.ReplacementMapOffset}");
}
foreach (var key in new byte[] { 0x1E, 0x1F, 0x20, 0x9E, 0x9F, 0xA0, 6 })
{
    var motion = new X2DebrisMotion();
    int draws = 0;
    // Stop at the first request. The caller needs a successful type check
    // before it can supply any random value or select an animation.
    try
    {
        motion.Initialize(default, key, () => { draws++; throw new EndOfStreamException(); });
        throw new InvalidOperationException("Expected a draw request or a rejected subtype.");
    }
    catch (ArgumentOutOfRangeException error) when (error.ParamName == "subtype") { }
    catch (EndOfStreamException) { }
    Console.WriteLine($"{key:X2} {draws}");
}
// Isolate the shared controller by injecting the measured integer speeds.
// This direct initializer avoids assigning any of the breakable subtypes.
foreach (var (index, y, fraction, limit, upward) in new[] {
    (7, 920, 8, 792, 1408), (7, 920, 8, 0, 1408), (11, 936, 0, 792, 1024)
})
{
    var pool = new ContentObjectSlotPool(0x1818, 32, 40, true);
    for (int i = 0; i <= index; ++i)
        if (!pool.TryAllocate(i, out _)) throw new InvalidOperationException();
    pool.WriteRetainedWord(index, 0x0C, (ushort)limit);
    pool.Release(index, (0, FixedSingle.FromSubpixels(fraction)));
    if (!pool.TryAllocate(50, out var slot)) throw new InvalidOperationException();
    var motion = new X2DebrisMotion();
    motion.InitializePararoid(slot.ApplyFractions((1400, y)), 3, -512, (short)upward);
    bool reflected = motion.ReflectFromFloor(pool.ReadRetainedWord(50, 0x0C));
    if (reflected) pool.WriteRetainedWord(50, 0x0C, 0);
    if (!motion.Step(1253, 760)) throw new InvalidOperationException();
    var p = motion.Origin;
    var velocity = motion.VelocityY;
    bool alive = motion.Step(1253, 760);
    Console.WriteLine($"{slot.Address:X4} {slot.FractionY} {reflected} {pool.ReadRetainedWord(50, 0x0C)} " +
                      $"{p.X.Floor()} {p.Y.Floor()} {(p.Y.RawValue >> 8) & 255} {velocity} {alive}");
}
"""


@unittest.skipUnless(os.getenv("XSHARP_TEST_CLOCK_BUILD"), "Requires XSharp 999a448e and .NET 9")
class MothBreakableControl(unittest.TestCase):
    def test_damage_and_fragment_gate_are_independent(self):
        policy = RULES.read_bytes()
        self.assertEqual(policy, source_bytes("tools/levels/x2-breakables.json"))
        rules = json.loads(policy)
        row, = [r for r in rules["profiles"] if r["actor"] == 0x64]
        self.assertEqual((row["entry"], row["damageRow"]), ("02D218", "06F727"))
        build = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"])
        rows = run_control(build, PROGRAM.replace("PREAMBLE", SYMBOL_CHECK),
                           [*documents(build, SOURCES), json.dumps(row["properties"])], x2_enemies=True)
        self.assertEqual(rows[:2], ["normal True 1 2 True 1", "charged True 5 2 True 1"])
        self.assertEqual(rows[2:9], ["1E 0", "1F 0", "20 0", "9E 0", "9F 0", "A0 1", "06 1"])

        self.assertEqual(rows[9:], ["18F8 8 True 0 1398 666 248 32016 False",
                                    "18F8 8 False 0 1398 914 184 1360 True",
                                    "1978 0 True 0 1398 666 48 32208 False"])


if __name__ == "__main__":
    unittest.main()
