"""Compare X2 wall-slide movement and dust where a static water surface reaches the wall."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x2_bank08_slide_water import NATIVE, SCENARIOS, wall_samples


DEST = asm.ROOT / "docs/parity/native-wall-water"
FILES = ("XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/Sprite.cs",
         "XSharp/Engine/Collision/SpriteCollider.cs", "XSharp/Engine/RNG.cs",
         "XSharpShared/Engine/MegaManX2PhysicsProfile.cs", "XSharpShared/Engine/Collision/CollisionData.cs",
         "XSharp.Gameplay.X2/PlayerWeaponController.cs", "XSharp.Gameplay.X2/X2WallSlideDustControl.cs",
         "XSharp.Tests/LadderGapPhysicsTests.cs", "XSharp.Tests/PlayerArmFiringTests.cs",
         "XSharp.Tests/PlayerCaptureTests.cs", "XSharp.Tests/PlayerBusterChargeTests.cs",
         "XSharp.Tests/ArmorAirDashTests.cs", "tools/parity/test_x2_bank08_player.py",
         "tools/parity/test_x2_bank01_pickups.py", "tools/parity/test_x2_bank08_spikes.py",
         "tools/parity/test_x2_bank08_slide_water.py", "tools/parity/native_wall_water.py")
CASES = ["wallwater-%d-%d" % case for case in SCENARIOS]
COMPARED = "t x y vx vy slide wet requestedX requestedY rng dustX dustY facing".split()
MANAGED = [*COMPARED, "playerState"]
CS_NAME = "X2WallWaterResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2WallWater"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

using XSharp.Gameplay.X2;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class WallWaterResearch
{
    public static IEnumerable<object[]> Scenarios()
    {
        foreach (int right in new[] { 0, 1 })
            foreach (int y in new[] { 160, 167, 168, 169, 170, 171, 172, 173, 174, 175, 176 })
                yield return [right, y];
    }

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void ResearchX2WallWater(int right, int y)
    {
        const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
        using var host = new LadderGapPhysicsTests();
        var engine = BaseEngine.Engine;
        var player = (LadderGapPhysicsTests.Probe)typeof(LadderGapPhysicsTests)
            .GetMethod("PrepareEquippedX3Arms", hidden)!.Invoke(host, ["x2"])!;
        engine.EquipArmor(ArmorParts.Legs, null);
        engine.EquipArmor(ArmorParts.Arms, null);
        typeof(Player).GetMethod("ApplyConsolePhysics", hidden)!.Invoke(player, [engine.PlayerPhysics]);
        for (int row = 112; row < 256; row += 16)
            engine.World.ForegroundLayout.AddMap((right == 1 ? 144 : 112, row), CollisionData.SOLID);
        for (int row = 192; row < 256; row += 16)
            engine.World.ForegroundLayout.AddMap((128, row), row == 192 ? CollisionData.WATER_SURFACE : CollisionData.WATER);
        player.GetType().GetMethod("ClearFloorContact", hidden)!.Invoke(player, null);
        player.GetType().GetMethod("Fall", hidden)!.Invoke(player, null);
        player.Origin = (136, y);
        player.Velocity = Vector.NULL_VECTOR;
        player.Direction = right == 1 ? Direction.RIGHT : Direction.LEFT;
        var tick = player.GetType().GetMethod("Tick", hidden)!;
        var control = new X2WallSlideDustControl();
        var random = (RNG)typeof(RNG).GetConstructor(hidden, null, [typeof(ushort)], null)!.Invoke([(ushort)35201]);
        int Unit(FixedSingle value) => value.RawValue >> 8;
        var rows = new List<int[]>();
        for (int t = 1; t <= 13; t++)
        {
            tick.Invoke(player, [right == 1 ? Keys.RIGHT : Keys.LEFT, true]);
            var slide = player.State == PlayerState.WALL_SLIDE;
            var birth = control.Step(slide, player.Underwater, (byte)(117 + t), player.RequestedPhysicsOrigin,
                player.WallSlideDirection == Direction.RIGHT, true, random.NextValue);
            rows.Add([t, Unit(player.Origin.X), Unit(player.Origin.Y), Unit(player.Velocity.X), Unit(player.Velocity.Y),
                slide ? 1 : 0, player.Underwater ? 1 : 0, Unit(player.RequestedPhysicsOrigin.X), Unit(player.RequestedPhysicsOrigin.Y),
                random.Value, birth?.Origin.X.Floor() ?? 0, birth?.Origin.Y.Floor() ?? 0,
                birth?.FacingRight == true ? 1 : 0, (int)player.State]);
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"wallwater-{right}-{y}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    return wall_samples(asm.load_game("X2"))


def describe(rows):
    for r in rows:
        if any(r[k] not in (0, 1) for k in ("slide", "wet", "facing")):
            raise ValueError("Expected binary slide, wet and particle direction")
        if r["rng"] not in range(65536):
            raise ValueError("Expected a 16-bit RNG state")
    return dict(wet=next((r["t"] for r in rows if r["wet"]), None),
                slide=next((r["t"] for r in rows if r["slide"]), None),
                particle=[[r[k] for k in ("t", "dustX", "dustY", "facing")] for r in rows if r["dustX"]],
                rng11=rows[10]["rng"], vy12=rows[11]["vy"])


def analyze(samples, observations):
    if set(samples) != set(SCENARIOS) or set(observations) != set(CASES):
        raise ValueError("Expected both walls and every starting height")
    report = {}
    for case, key in zip(SCENARIOS, CASES, strict=True):
        right, y = case
        cpu = samples[case]
        visits.require_visits([[r[k] for k in NATIVE] for r in cpu], 13, len(NATIVE))
        measured = visits.require_visits(observations[key], 13, len(MANAGED))
        managed = [dict(zip(MANAGED, row, strict=True)) for row in measured]
        changes = {}
        for a, b in zip(cpu, managed, strict=True):
            for k in COMPARED:
                if a[k] != b[k]:
                    changes.setdefault(k, []).append(a["t"])
        report[key] = dict(right=bool(right), y=y, cpu=describe(cpu), managed=describe(managed),
                           differentVisits=changes)
    return report


def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    table = []
    for r in report.values():
        cpu, managed = r["cpu"], r["managed"]
        side = "Right" if r["right"] else "Left"
        def pair(k):
            return " / ".join("—" if v[k] is None else str(v[k]) for v in (cpu, managed))
        def dust(v):
            return ", ".join(f"({x},{y})" for _, x, y, _ in v["particle"]) or "—"
        changes = r["differentVisits"]
        first = next(iter(changes), None)
        change = f"{first} at {changes[first][0]}" if first else "—"
        table.append(f'| {side} | {r["y"]} | {pair("wet")} | {dust(cpu)} / {dust(managed)} | '
                     f'{pair("rng11")} | {pair("vy12")} | {change} |')
    text = f"""# X2 static water and wall-slide dust

[Terrain](../native-code/x2/x2-shared-08d0f1.md) ·
[Particle](../native-code/x2/x2-shared-08c182.md) ·
[CPU fixture](../../../tools/parity/test_x2_bank08_slide_water.py) ·
[.NET fixture](../../../tools/parity/native_wall_water.py) ·
[Input hashes and differences](comparison.json)

Hold the direction toward a wall while falling. The first visit starts
with zero velocity at X=136 and the indicated integer Y. The 16-pixel
surface tile starts at (128,192). Both sides request a slide on visit 3.
Pairs show X2 USA / historical .NET. The speed column uses 1/256 pixels
per update, positive down. A dash in a data column means no event in
13 visits.

| Wall | Start Y | First wet visit | Dust origin | Seed on 11 | Speed on 12 | First different field |
| --- | ---: | --- | --- | --- | --- | --- |
{chr(10).join(table)}

## What changes first

At Y=169 both sides reach Y=170.5 on visit 3. The CPU's late terrain
pass samples the surface at integer 170+22 and sets bit 0 of $0A48.
The managed player's Underwater remains false. Position, requested
position, velocity and slide activity still agree through visit 11.

The CPU reaches $08:C171 after the eighth slide hold decrement on
visit 11. The retained wet bit prevents both slot allocation and the
random draw. With the same logical counter 128, the managed controller
requests dust at (122,182) or (151,182) and changes seed 35201 to 39965.
The discrepancy occurs at starting Y=169..174 on both sides. At Y=175
both suppress dust despite different first wet visits.

The wet terrain path also writes $FF00 to $0A39, the saved wall speed
at player offset +$61. At Y=169 the first descent on visit 12 uses one
pixel in the ROM and two in the C# run. At Y=168 both emit on 11 and
descend two pixels on 12. The CPU's surface contact on 12 changes the
next descent to one pixel. Both Y=160 controls agree on every compared
field. The starts at Y=176 already overlap water on the first visit.
The supplied CPU state begins dry, so this last pair is sensitive to
initialization.

## Scope and reproduction

- The test wall is a solid column at X=112 or 144, from Y=112 through
  255. Static water fills X=128..143 from Y=192 through 255, with class
  $0E on top and $0D below. The player has the X2 movement profile and
  no armor. Dynamic water is absent.
- [CPU visits](native.csv) enter $00:CE73 with $09CC=117, a falling
  player, shape $A153, no prior water mark and no active objects.
  $00:CF12 records the requested coordinates before the terrain pass.
  The static water flag after that pass is wet. The column oldWet
  records what the action could test earlier in the same visit.
  The tests also repeat the 168/169 boundary on the unmodified stage
  03 and 10 foregrounds using translated starts. Those are CPU
  controls outside this table.
- [Managed visits](managed.csv) drive the historical player through
  input, animation and physics. X2WallSlideDustControl.Step receives
  the resulting slide state, Underwater, requested position and wall
  side. Count the first update as 118 and assume a free small slot.
  The test calls the controller directly. It checks emission requests
  and their RNG cost, excluding live entity allocation and rendering.
  Sampling ends before the host's separate age-11 generic slide effect.
- Managed columns are `{' '.join(MANAGED)}`. Positions and velocities
  use 1/256 pixels. Particle coordinates are integer pixels on the
  birth visit only. Facing is 1 for a right-facing particle. The raw
  state IDs are shown separately from the normalized slide flag.
  Controller and terrain timing under full scene load remain open.

Run `python -B tools/parity/native_wall_water.py` with
`XSHARP_TEST_ROM_X2` set. Use `--compare-managed` to measure the .NET 9
player again. Add `--write` to refresh the recording.
"""
    docs = visits.pack(("X2",), FILES, CASES, observations, report, text, hashes)
    docs["native.csv"] = visits.table(["case", *NATIVE], (
        [key, *(r[k] for k in NATIVE)] for key, case in zip(CASES, SCENARIOS, strict=True)
        for r in samples[case]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
