"""B96 and B98. Check the 999a448e compiled setters separately from the pure defeat-effect function."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control

PARAROID_IL = r"""var assembly = Assembly.LoadFrom(Path.Combine(directory, "XSharp.Enemies.X2.dll"));
Type Actor(string suffix) => assembly.GetType("XSharp.Enemies.X2.PararoidS38"+suffix, true)!;
var instructions = typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static)
    .Where(f => f.FieldType == typeof(OpCode)).Select(f => (OpCode)f.GetValue(null)!)
    .ToDictionary(c => unchecked((ushort)c.Value));

List<(string Code, string Member, int Value)> Read(string suffix, string name)
{
    var method = Actor(suffix).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!;
    var data = method.GetMethodBody()!.GetILAsByteArray()!;
    var rows = new List<(string, string, int)>();
    for (int i = 0; i < data.Length;)
    {
        ushort op = data[i++];
        if (op == 0xFE)
            op = (ushort)(0xFE00 + data[i++]);
        var code = instructions[op];
        int length = code.OperandType switch
        {
            OperandType.InlineNone => 0,
            OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1,
            OperandType.InlineVar => 2,
            OperandType.InlineI8 or OperandType.InlineR => 8,
            OperandType.InlineSwitch => 4 + 4 * BitConverter.ToInt32(data, i),
            _ => 4
        };
        string member = "";
        int value = length == 4 ? BitConverter.ToInt32(data, i) : length == 1 ? data[i] : 0;
        if (code.OperandType is OperandType.InlineMethod or OperandType.InlineField)
        {
            var target = method.Module.ResolveMember(value, method.DeclaringType!.GetGenericArguments(),
                                                     method.GetGenericArguments())!;
            member = target.DeclaringType!.Name+"."+target.Name;
        }
        rows.Add((code.Name!, member, value));
        i += length;
    }
    return rows;
}

foreach (var (suffix, name) in new[] {("", "OnBreak"), ("", "UpdateController"),
    ("Arena", "BeginDefeat"), ("Arena", "AdvanceDefeat"), ("Armor", "OnBreak"), ("CenterVisual", "Advance")})
{
    var rows = Read(suffix, name);
    var site = (suffix == "" ? "Body" : suffix) + "." + name;
    for (int i = 1; i < rows.Count; i++)
    {
        var (code, member, _) = rows[i];
        if (member == "Sprite.set_Visible")
            Console.WriteLine($"{site} Visible {rows[i-1].Code} {rows[i-1].Value}");
        if (code == "stfld" && rows[i-1].Code == "ldc.i4" &&
            (member.EndsWith(".defeatRemaining") || member.EndsWith(".detachmentRemaining")))
            Console.WriteLine($"{site} counter {rows[i-1].Code} {rows[i-1].Value}");
        if (member == "PararoidS38Arena.AdvanceDefeat")
            Console.WriteLine($"{site} after {rows[i+1].Code}");
    }
}

"""

PROGRAM = r"""
using System.Reflection;
using System.Reflection.Emit;
using XSharp.Math.Fixed.Geometry;

var directory = Path.GetFullPath(Environment.GetEnvironmentVariable("XSHARP_TEST_CLOCK_BUILD")!);
""" + PARAROID_IL + r"""// Execute the pure function with four possible offset pairs at every byte clock.
var effect = Actor("Arena").GetMethod("DefeatEffect", BindingFlags.Static | BindingFlags.NonPublic)!;
int emitted = 0;
for (int tick = 0; tick <= 255; ++tick)
for (int pair = 0; pair < 4; ++pair)
{
    int calls = 0;
    ushort Draw() => ++calls switch
    {
        1 => 0, 2 => (ushort)((pair & 1) * 16), 3 => (ushort)((pair >> 1) * 16),
        _ => throw new InvalidOperationException("Unexpected fourth draw")
    };
    Vector origin = (2899.75, 382.25);
    var result = ((byte, Vector?))effect.Invoke(null, [origin, (byte)tick, (Func<ushort>)Draw])!;
    var expected = new Vector(2895 + 16 * (pair & 1), 382 + 16 * (pair >> 1));
    if ((tick & 15) == 0)
    {
        if (calls != 3 || result.Item2 != expected)
            throw new InvalidOperationException("Wrong defeat offset");
        emitted++;
    }
    else if (calls != 0 || result.Item2 != null)
        throw new InvalidOperationException("Unexpected defeat event");
}
Console.WriteLine($"effects {emitted}");
"""


@unittest.skipUnless(os.getenv("XSHARP_TEST_CLOCK_BUILD"), "Supply .NET 9 and the 999a448e XSharp.Tests build")
class Blink(unittest.TestCase):
    def test_compiled_defeat_setter_and_all_tick_and_offset_pairs(self):
        rows = run_control(Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]), PROGRAM, [])
        self.assertEqual(rows, [
            "Body.OnBreak Visible ldc.i4.0 0",
            "Body.UpdateController after ret",
            "Body.UpdateController Visible ldc.i4.1 0",
            "Arena.BeginDefeat counter ldc.i4 180",
            "Armor.OnBreak counter ldc.i4 225",
            "CenterVisual.Advance Visible ldarg.s 4",
            "effects 64",
        ])


if __name__ == "__main__":
    unittest.main()
