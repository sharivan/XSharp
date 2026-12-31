"""Check the compiled player pose request and transfer against the original controller."""
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
from managed_x3_frost_stock import BUILD
from native_x3_frost_carry import fp, require

COMPARE = "78be450ea58391343df487a277d8339b13e9d38e"

SOURCES = ("XSharpShared/Engine/Parity/X3ActorDispatchClock.cs",
           "XSharpShared/Engine/Parity/X3ActorDisplayClock.cs",
           "XSharp.Tests/X3ActorDispatchClockTests.cs",
           "XSharp.Tests/X3ActorDisplayClockTests.cs")
PROGRAM = r"""
#nullable disable
using XSharp.Engine.Parity;
""" + SYMBOL_CHECK + r"""
_ = instance;
_ = hidden;
var bank = Convert.FromHexString(Console.ReadLine());
if (bank.Length != 32768) throw new InvalidDataException();
while (Console.ReadLine() is string line)
{
    var values = line.Split(' ').Select(int.Parse).ToArray();
    if (values.Length != 6) throw new InvalidDataException();
    var gate = new X3PlayerPoseGate((byte)values[0], (byte)values[1], (byte)values[2], (byte)values[3]);
    var transfer = new X3PoseTransfer(0x09D8, false, gate.Pose, (ushort)values[0],
        (byte)values[4], (byte)values[5]);
    int clocks = 0;
    if (gate.Requested) transfer = transfer.Advance(bank, out clocks);
    Console.WriteLine(string.Join(" ", new int[] { gate.Requested ? 1 : 0, gate.CpuMasterCycles,
        clocks, transfer.Pose, transfer.Cursor, transfer.Units }));
}
"""


def managed(image, build, rows):
    directory = Path(build).expanduser().resolve(strict=True)
    for path in SOURCES:
        require(source_bytes(path, revision=BUILD) == source_bytes(path, revision=COMPARE),
                "Different compiled comparison source "+path)
    commands = list(documents(directory, SOURCES, revision=BUILD))
    commands.append(fp.asm.read(image, 0x058000, 32768).hex())
    for table, *args in rows:
        require(0x8000 <= table <= 0xffff and len(args) == 5 and all(0 <= a <= 255 for a in args),
                "Invalid pose boundary")
        commands.append(" ".join(map(str, [table, *args])))
    result = [list(map(int, line.split())) for line in run_control(directory, PROGRAM, commands)]
    require(len(result) == len(rows) and all(len(row) == 6 for row in result), "Incomplete pose results")
    return result
