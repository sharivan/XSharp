"""B99. Match the X3 air clock to two ordinary pickup callbacks and a no-item run."""
import argparse
from dataclasses import dataclass
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents
import native_x3_refill_jump as native
from test_x2_health_managed import PROGRAM as WALK

REVISION = "ce0f310a6cdcdf87e155493f6df2f85840e8997f"
TARGET = "8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b"
SOURCES = (
    "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp.Tests/PlayerArmFiringTests.cs",
    "XSharp.Tests/PlayerBusterChargeTests.cs",
    "XSharp.Tests/ArmorAirDashTests.cs",
    "XSharpShared/Engine/MegaManX3PhysicsProfile.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/FrameAdmission.cs",
    "XSharp/Engine/Entities/Items/SmallHealthRecover.cs",
    "XSharp/Engine/Entities/Items/BigHealthRecover.cs",
    "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/PlayerX3HeartTank.cs",
    "XSharp/Engine/Entities/PlayerX1AirPresentation.cs",
)
DEST = native.DEST.with_name("b99-x3-rising-comparison.md")


def program():
    """Reuse the floor and clocks of the walking control. Replace its horizontal movement with B."""
    imports = WALK[WALK.index("using XSharp."):WALK.index("string directory")]
    setup = WALK[WALK.index("var type ="):WALK.index("    player.Origin =")]
    setup = setup.replace("const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;", "")
    loop = WALK[WALK.index("        engine.BeginEntityUpdateFrame();"):WALK.index("        int image =")]
    preamble = SYMBOL_CHECK.replace("Console.ReadLine()", "Console.ReadLine()!").replace(
        "meta.DebugMetadataHeader.Id", "meta.DebugMetadataHeader!.Id")
    preamble = "\n".join(line for line in preamble.splitlines() if not line.startswith("const BindingFlags hidden"))
    return imports + preamble + "\n" + setup + r"""
    player.Origin = new Vector(102, player.Origin.Y);
    player.Direction = Direction.RIGHT;
    var start = player.Origin;
    var script = typeof(Player).GetProperty("JumpScriptAge", instance)!;
    int contact = int.Parse(fields[4]), free = int.Parse(fields[5]);
    string policy = fields[6];
    for (int t = -10; t <= total; t++)
    {
        bool held = policy switch {
            "hold" => true, "early" => t <= contact, "release" => t < free,
            "fresh" => t <= contact || t >= free, "later" => t <= free,
            _ => throw new InvalidDataException()
        };
        Keys buttons = t >= 0 && held ? Keys.JUMP : Keys.NONE;
""" + loop.replace("if (t == 0 &&", "if (t == contact &&") + r"""
        var cell = player.AirPresentation;
        var d = player.Origin - start;
        Console.WriteLine($"{amount} {policy} {t} {player.State} {block} {engine.Freezing} " +
            $"{(int)player.Health} {d.X.RawValue} {d.Y.RawValue} {player.Velocity.Y.RawValue} " +
            $"{script.GetValue(player)} {cell?.Image ?? 255} {cell?.Ticks ?? 255}");
    }
}
"""


def run(directory):
    directory = directory.resolve(strict=True)
    commands = list(documents(directory, SOURCES, revision=REVISION))
    commands.append("x3 4 0 12 0 0 hold")
    for gain, contact, free in ((2, 6, 16), (8, 5, 39)):
        for policy in native.POLICIES:
            commands.append(f"x3 4 {gain} {free+3} {contact} {free} {policy}")
    return run_control(directory, program(), commands)


@dataclass(frozen=True)
class Frame:
    state: str
    blocked: bool
    frozen: bool
    hp: int
    dx: int
    dy: int
    vy: int
    age: int
    image: int
    ticks: int

    @property
    def pose(self):
        return self.image, self.ticks


def parse(lines):
    result = {}
    for line in lines:
        amount, policy, visit, state, blocked, frozen, *numbers = line.split()
        key = int(amount), policy, int(visit)
        if key in result or not {blocked, frozen} <= {"False", "True"} or len(numbers) != 7:
            raise ValueError("Unexpected managed visit or clock")
        result[key] = Frame(state, blocked == "True", frozen == "True", *map(int, numbers))
    return result


def compare(control, runs, compiled):
    """Compare elapsed player visits. The ROM stores upward-positive speeds in 8.8."""
    expected = {(0, "hold"): (None, None, control), **runs}
    keys = {(g, p, t) for (g, p), (_, _, steps) in expected.items() for t in steps}
    if compiled.keys() != keys:
        raise ValueError("Incomplete comparison")
    differences = {}
    for (g, p), (contact, release, steps) in expected.items():
        mismatches = []
        for t, visit in steps.items():
            row = compiled[g, p, t]
            blocked = bool(g and contact < t <= release)
            if (row.blocked, row.frozen) != (blocked, bool(visit.frozen)):
                raise ValueError(f"Different freeze at {g}/{p}/{t}")
            if t < 0:
                continue
            velocity = (visit.vy ^ 0x8000) - 0x8000
            if (row.hp, row.dx, row.dy, row.vy) != (
                    visit.hp, 0, (visit.y - 1711 * 256) * 256, -velocity * 256):
                raise ValueError(f"Different award or movement at {g}/{p}/{t}")
            if t and visit.pose[1:] != row.pose:
                mismatches.append(t)
        differences[g, p] = tuple(mismatches)
    return differences


def observe(build):
    control, runs = native.measure(native.asm.load_game("X3"))
    rows = parse(run(build))
    return runs, rows, compare(control, runs, rows)


def render(runs, rows, differences):
    report = []
    for gain in native.SIZES:
        contact, release, held = runs[gain, "hold"]
        for n, policy, label in ((contact, "hold", "Contact"), (release, "hold", "Release"),
                                 (release+1, "hold", "Hold B"), (release+2, "hold", "Hold B again"),
                                 (release+1, "early", "B up")):
            a = runs[gain, policy][2][n]
            b = rows[gain, policy, n]
            report.append(f"| {gain} | {label} | {n} | `{a.move:04X}` | `{b.state}` | {b.age} | "
                          f"{a.pose[1]},{a.pose[2]} | {b.image},{b.ticks} |")
    count = sum(t >= 0 for _, _, t in rows)
    images = sum(t > 0 for _, _, t in rows)
    changed = sum(map(len, differences.values()))
    return f"""# B99 · X3 jump recovery in a compiled player

**The first different field is the rising image.** In the XSharp
`{REVISION[:9]}` control, keeping B down resumes the interrupted
cell. The [X3 USA player](b99-x3-rising-refill.md) restarts its
jump script at `$3F:CF03`. Horizontal position, vertical displacement,
speed, HP, award visits and the first free update agree.

## Motion and image are separate observations

Read the native action and step at `$09DA` as a little-endian word.
Managed state names are recorded independently. `Age` is the managed
`JumpScriptAge`, including its retained value after the switch to
`FALL`. Both pose columns show decimal image and remaining ticks.

| Gain | Sample | Visit | ROM action | XSharp state | Age | ROM pose | XSharp pose |
| ---: | --- | ---: | --- | --- | ---: | --- | --- |
{chr(10).join(report)}

The ROM sets action `$18` during the hold. The managed player keeps
`JUMP` while the engine blocks updates. On the release visit both
unfreeze with the prior pose still held. On the following visit
`JUMP` can therefore be the expected state while the pose differs.
The small-item control reaches `GOING_UP` at 17, the large at 41.
Action `$0206` continues in the ROM at those visits. The managed
no-pickup run also changes its state at age 8 and matches every
sampled air cell. The state name alone cannot diagnose this error.

With B held throughout or pressed again on the first free visit,
all four resumed samples differ for each size. Releasing one visit
later leaves only the first sample different. Releasing during
the freeze or on the first free visit gives matching fall cells
on all four. Across the ten pickup runs and one no-item run, motion
and HP agree on {count} samples from launch. There are {changed} different
image/timer pairs among {images} samples from visit 1. Visit 0 prepares
the jump and has no managed air cell.

## Reproduction and limits

Use the pinned X3 image and inputs of the [native control](b99-x3-rising-refill.md).
Start each compiled player on the equipped fixture's flat floor at
X=102, remove armor, set 4/16 HP, supply ten neutral visits, then
jump. Invoke the real item callback after the player at the native
contact, visit 6 or 5. Each visit processes the engine's frame and
screen clocks. Held updates push keys only. Compare managed signed
16.16 motion with native 8.8 displacement from launch and reverse
the vertical speed sign. This isolates the recovery after contact.
The item trajectory, overlap, full engine scheduler and final
rendered frame remain outside the compiled comparison.

The script checks three assembly IDs against their portable PDBs
and {len(SOURCES)} source hashes at `{REVISION}`.
At `{TARGET[:9]}` the
[recovery handler](https://github.com/sharivan/XSharp/blob/{TARGET}/XSharp/Engine/Entities/PlayerX3HeartTank.cs#L14-L33)
and [air pose selector](https://github.com/sharivan/XSharp/blob/{TARGET}/XSharp/Engine/Entities/PlayerX1AirPresentation.cs#L81-L104)
are unchanged. [Player.cs](https://github.com/sharivan/XSharp/blob/{TARGET}/XSharp/Engine/Entities/Player.cs#L427-L435)
has intervening edits for walls, doors and dialogue and retains
the same age expression. Only the earlier build ran here. Keep
the velocity test independent when checking a presentation fix.

Set `XSHARP_TEST_ROM_X3` and `XSHARP_TEST_X3_REFILL_BUILD` to the
private ROM and trusted Release net9.0 test directory. With .NET 9
on PATH and the build commit available locally, run
`python -B tools/parity/managed_x3_refill_jump.py`. Add `--write` to
regenerate. SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
"""


def main():
    import os
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    options = parser.parse_args()
    result = render(*observe(Path(os.environ["XSHARP_TEST_X3_REFILL_BUILD"])))
    if options.write:
        DEST.write_text(result, encoding="utf-8")
    elif DEST.read_text(encoding="utf-8") != result:
        raise SystemExit("Stale X3 air clock comparison")
    print("Checked ten pickup runs and the no-item control")


if __name__ == "__main__":
    main()
