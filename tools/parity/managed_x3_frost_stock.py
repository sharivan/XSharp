"""Compare only the compiled X3 held-charge transfer with the switch boundaries."""
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes

BUILD = "ce0f310a6cdcdf87e155493f6df2f85840e8997f"
COMPARE = "654638a98a8a6a4031a8850a92b484a1a6c2c5a3"
SOURCES = (
    "XSharp/Engine/Players/SnesBusterChargeControl.cs",
    "XSharp/Engine/Players/X3BusterChargeControl.cs",
    "XSharp/Engine/Entities/PlayerWeaponChargeSwitch.cs",
    "XSharpShared/Engine/Players/SnesChargePalette.cs",
    "XSharp.Tests/X3IdleWeaponSwitchTests.cs",
)
PROGRAM = r"""
#nullable disable
using XSharp.Engine.Players;
""" + SYMBOL_CHECK + r"""
while (Console.ReadLine() is string line)
{
    byte[] f = line.Split(' ').Select(byte.Parse).ToArray();
    var control = new X3BusterChargeControl();
    control.Restore(new(f[0], f[1], f[2], f[3], f[4], f[5], f[6], f[7]));
    var next = control.TransferHeldCharge(control.Snapshot, wasSpecial: true, special: f[8] != 0,
        arms: true, canStoreSaber: false);
    control.Restore(next);
    var v = control.Snapshot;
    Console.WriteLine(string.Join(" ", new byte[] { v.Counter, v.Phase, v.PaletteLevel, v.PaletteTimer,
        v.PaletteIndex, v.FirstStored, v.SecondStored, v.SaberStored }));
}
"""


def managed(build, cases):
    directory = Path(build).expanduser().resolve(strict=True)
    for path in SOURCES:
        if source_bytes(path, revision=BUILD) != source_bytes(path, revision=COMPARE):
            raise ValueError("Different field control source " + path)
    commands = list(documents(directory, SOURCES, revision=BUILD))
    for initial, special in cases:
        if len(initial) != 8 or type(special) is not bool:
            raise ValueError("Expected eight charge bytes and a special flag")
        commands.append(" ".join(map(str, (*initial, int(special)))))
    result = [list(map(int, row.split())) for row in run_control(directory, PROGRAM, commands)]
    if len(result) != len(cases) or any(len(row) != 8 for row in result):
        raise ValueError("Incomplete compiled charge observations")
    return result
