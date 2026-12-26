"""Replay the airborne X2 arm controller with a fresh Jump edge near either wall."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x2_bank08_stored_air import NATIVE, SCENARIOS, arm_kick_samples


DEST = asm.ROOT / "docs/parity/native-arm-kick"
FILES = ("XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/PlayerArmFiring.cs",
         "XSharp/Engine/Entities/PlayerBusterCharge.cs", "XSharp/Engine/PlayerX2ArmBuster.cs",
         "XSharp/Engine/Players/SnesBusterChargeControl.cs", "XSharp/Engine/Players/SnesArmFiringControl.cs",
         "XSharp/Engine/Players/X3ArmFiringControl.cs", "XSharpShared/Engine/Collision/CollisionData.cs",
         "XSharp/Engine/Entities/Weapons/X2StoredBuster.cs", "XSharp/Engine/Entities/Weapons/X2PurpleBuster.cs",
         "XSharp.Tests/PlayerArmFiringTests.cs", "XSharp.Tests/PlayerCaptureTests.cs",
         "XSharp.Tests/PlayerBusterChargeTests.cs", "XSharp.Tests/LadderGapPhysicsTests.cs",
         "XSharp.Tests/ArmorAirDashTests.cs", "tools/parity/test_x2_bank01_pickups.py",
         "tools/parity/test_x2_bank01_buster.py", "tools/parity/test_x2_bank08_player.py",
         "tools/parity/test_x2_bank08_spikes.py", "tools/parity/test_x2_bank08_stored_air.py",
         "tools/parity/native_arm_kick.py")
CASES = ["armkick-%d-%d-%d" % case for case in SCENARIOS]
MANAGED = "t x y vx vy facing first second state script remaining weapon pose playerState".split()
CS_NAME = "X2ArmKickResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2ArmKick"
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

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2ArmKickResearch
{
    [Theory]
    [InlineData(0, 0, 1)]
    [InlineData(0, 1, 0)]
    [InlineData(0, 1, 1)]
    [InlineData(0, 2, 1)]
    [InlineData(1, 0, 1)]
    [InlineData(1, 1, 0)]
    [InlineData(1, 1, 1)]
    [InlineData(1, 2, 1)]
    public void ResearchX2ArmKick(int stock, int wall, int jump)
    {
        const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
        using var host = new LadderGapPhysicsTests();
        var engine = BaseEngine.Engine;
        var player = (LadderGapPhysicsTests.Probe)typeof(LadderGapPhysicsTests)
            .GetMethod("PrepareEquippedX3Arms", hidden)!.Invoke(host, ["x2"])!;
        engine.EquipArmor(ArmorParts.Legs, null);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        typeof(Player).GetMethod("ApplyConsolePhysics", hidden)!.Invoke(player, [engine.PlayerPhysics]);
        if (wall != 0)
            engine.World.ForegroundLayout.AddMap((wall == 1 ? 112 : 144, 192), CollisionData.SOLID);
        player.GetType().GetMethod("ClearFloorContact", hidden)!.Invoke(player, null);
        player.GetType().GetMethod("Fall", hidden)!.Invoke(player, null);
        player.Origin = (136, 192);
        player.Velocity = Vector.NULL_VECTOR;
        player.Direction = Direction.RIGHT;
        var tick = player.GetType().GetMethod("Tick", hidden)!;
        var charge = typeof(Player).GetProperty("NativeBusterChargeState", hidden)!;
        var arm = typeof(Player).GetProperty("NativeArmFiringState", hidden)!;
        var levels = new SnesBusterChargeControl.State(0, 0, 0, 0, 0, stock == 0 ? (byte)2 : (byte)0, 2);
        player.RestoreNativeBusterCharge(levels);
        var control = new X2ArmFiringControl();
        control.Begin(stock == 1, true);
        typeof(Player).GetMethod("RestoreNativeArmFiring", hidden)!.Invoke(player, [control.Snapshot]);
        int Unit(FixedSingle value) => value.RawValue >> 8;
        var rows = new List<int[]>();
        for (int t = 0; t < 9; t++)
        {
            tick.Invoke(player, [jump != 0 && t != 0 ? Keys.JUMP : Keys.NONE, true]);
            if (t == 0)
            {
                Assert.Equal(wall == 0 ? Direction.NONE : wall == 1 ? Direction.LEFT : Direction.RIGHT,
                    player.GetWallJumpDir());
                Assert.Equal(wall != 0, player.CanWallJump);
            }
            var current = (SnesBusterChargeControl.State)charge.GetValue(player)!;
            var active = (SnesArmFiringControl.State)arm.GetValue(player)!;
            var first = engine.Entities.OfType<X2StoredBuster>().SingleOrDefault();
            var purple = engine.Entities.OfType<X2PurpleBuster>().SingleOrDefault(p => p.Variant == 0);
            rows.Add([t, Unit(player.Origin.X), Unit(player.Origin.Y), Unit(player.Velocity.X), Unit(player.Velocity.Y),
                player.Direction == Direction.RIGHT ? 64 : 0, current.FirstStored, current.SecondStored,
                active.Active ? (active.Second ? 80 : 78) : player.State == PlayerState.WALL_JUMP ? 16 : 0,
                active.Script, active.Remaining, first?.WeaponId ?? (purple == null ? 0 : 29),
                first?.PoseIndex ?? purple?.PoseIndex ?? 0, (int)player.State]);
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"armkick-{stock}-{wall}-{jump}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    return arm_kick_samples(asm.load_game("X2"))


def launch(rows, stock):
    initial = (78, 0xA3A0, 1, 49216, 64, 2) if stock == 0 else (80, 0xA3C8, 2, 49152, 0, 0)
    if tuple(rows[0][k] for k in ("state", "script", "remaining", "y", "vy", "first")) != initial:
        raise ValueError("Wrong entry clock or stock")
    if any((rows[0]["x"] != 34816, rows[0]["vx"], rows[0]["facing"] != 64, rows[0]["second"] != 2)):
        raise ValueError("Wrong initial position, direction or second stock")
    if any(r["state"] not in (0, 16, 78, 80) or r["facing"] not in (0, 64) for r in rows):
        raise ValueError("Invalid action or direction")
    shots = [r for r in rows if r["weapon"]]
    if not shots or [r["t"] for r in shots] != list(range(shots[0]["t"], 9)):
        raise ValueError("Missing or interrupted reservation")
    if any(r["pose"] for r in rows[:shots[0]["t"]]):
        raise ValueError("Pose without a shot")
    if (len({(r["weapon"], r["pose"]) for r in shots}) != 1
            or shots[0]["weapon"] != (29 if stock else 3)
            or shots[0]["pose"] not in (54, 132 if stock else 120)):
        raise ValueError("Unexpected weapon or pose")
    return dict(t=shots[0]["t"], weapon=shots[0]["weapon"], pose=shots[0]["pose"])


def analyze(samples, observations):
    if set(samples) != set(SCENARIOS) or set(observations) != set(CASES):
        raise ValueError("Expected every stock, wall and input control")
    result = {}
    for case, key in zip(SCENARIOS, CASES, strict=True):
        stock, wall, jump = case
        cpu = samples[case]
        visits.require_visits([[r[k] for k in NATIVE] for r in cpu], 9, len(NATIVE), first=0)
        if [v["t"] for v in cpu if v["jump"]] != ([1] if jump else []):
            raise ValueError("Unexpected CPU jump edge")
        raw = visits.require_visits(observations[key], 9, len(MANAGED), first=0)
        managed = [dict(zip(MANAGED, r, strict=True)) for r in raw]
        a, b = launch(cpu, stock), launch(managed, stock)
        changes = {}
        for u, v in zip(cpu, managed, strict=True):
            for column in MANAGED[1:-1]:
                if column in ("remaining", "script") and (u["state"] != v["state"] or u["state"] not in (78, 80)):
                    continue
                if u[column] != v[column]:
                    changes.setdefault(column, []).append(u["t"])
        result[key] = dict(stock=stock + 1, wall=("none", "left", "right")[wall], jump=bool(jump),
                           cpu=a, managed=b, state1=[cpu[1]["state"], managed[1]["state"]],
                           request1=cpu[1]["request"], vx6=[cpu[6]["vx"], managed[6]["vx"]],
                           differentVisits=changes)
    return result


def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    def both(pair):
        return " / ".join(str(k) for k in pair)
    table = []
    for r in report.values():
        a, b = r["cpu"], r["managed"]
        button = "B" if r["jump"] else "—"
        table.append(f'| {r["stock"]} | {r["wall"]} | {button} | {both(r["state1"])} | '
                     f'{a["t"]} / {b["t"]} | {a["pose"]} / {b["pose"]} | {both(r["vx6"])} |')
    text = f"""# X2 jumping during an airborne stored shot

[ROM notes](../native-code/x2/x2-shared-08ae2b.md) ·
[CPU test](../../../tools/parity/test_x2_bank08_stored_air.py) ·
[.NET test](../../../tools/parity/native_arm_kick.py) ·
[Comparison](comparison.json)

Enter the requested air script at visit 0. Hold B from visit 1 in the
Jump cases. Leave both horizontal buttons clear throughout. Pairs show
ROM / C#. Action 16 is the wall kick. Actions 78 and 80 are the first
and second airborne shots. Velocity is in 1/256 pixels per visit.

| Stock | Wall | Button | Action at 1 | Reservation visit | Gun pose | Horizontal speed at 6 |
| ---: | --- | --- | --- | --- | --- | --- |
{chr(10).join(table)}

## First changed decision

At visit 1 the CPU checks a fresh Jump edge at $08:AE25 or $08:AF77.
With a side cell in range it requests the kick immediately. The stock
is cleared and +$59 holds 8 or 6. No weapon exists yet. On the next
visit the new action passes that request to $08:B79A. The allocated
weapon has pose 54. Visit 6 sets the impulse and visit 7 first moves X.

In the recorded managed run, GetWallJumpDir and CanWallJump already
recognize the expected wall after visit 0. AdvanceNativeArmFiring checks
side contact against held directions. With no horizontal input, the
Jump edge reaches SnesArmFiringControl.Step in the air. The active
script continues. Its ordinary emission at visit 7 or 8 uses pose 120
or 132. The four controls without a wall or without Jump agree on all
compared visits.

## Which direction survives the call

At a left wall, the side search returns Y=$40. For the first shot this
reaches $08:BA47 unchanged. Its exclusive OR stores zero in +$4F, so
the kick eventually moves right. With the second stock pending, the
palette restore through $08:BD51 and $01:8011 returns Y=0. The same
exclusive OR stores $40. Both walls then give negative horizontal
velocity. Clearing that stock in the input or setting the spent marker
prevents the restore. These controls preserve the side result.

## Reproduction and limits

- Start at (136,192) with zero velocity and facing right. Both stocks
  are at level 2 for the first script. Only the second remains for the
  second script. Install arm equipment and the normal X2 air limits.
  The injected wall is one 16-pixel solid cell at (112,192) or (144,192).
  The [CPU fixture](native.csv) sets up the foreground lookup and enters
  the player dispatcher. The [C# fixture](managed.csv) uses a device-free
  player, real armor and the production X2 physics profile. It restores
  the corresponding air controller from Begin and steps player input,
  animation and physics.
- Compare player coordinates and velocity in 1/256 pixels, positive
  axes right and down, orientation bit, stocks, normalized action, weapon
  identifier and pose. Compare script address and remaining duration
  while both sides run the same air script. Inspect the managed state
  number separately. Columns after the case name in managed.csv are
  `{' '.join(MANAGED)}`.
- No weapon flight, full terrain correction, ordinary entry from a stage
  route, display timing or live input capture is included. Additional
  CPU tests use the static stage 9 map for the side spike samples. Those
  use separate positions and do not enter this comparison.

Run `python -B tools/parity/native_arm_kick.py` with
`XSHARP_TEST_ROM_X2` configured. Add `--compare-managed` to remeasure
the .NET 9 player and `--write` to update the recording.
"""
    docs = visits.pack(("X2",), FILES, CASES, observations, report, text, hashes)
    docs["native.csv"] = visits.table(["case", *NATIVE], (
        [key, *(r[k] for k in NATIVE)] for key, case in zip(CASES, SCENARIOS, strict=True)
        for r in samples[case]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
