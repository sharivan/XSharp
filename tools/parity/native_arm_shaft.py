"""Measure the first two X2 stocks from gameplay input in the stage-12 shaft."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x2_bank08_arm_shaft import NATIVE, SCENARIOS, shaft_samples


DEST = asm.ROOT / "docs/parity/native-arm-shaft"
FILES = ("XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/PlayerArmFiring.cs",
         "XSharp/Engine/Entities/PlayerBusterCharge.cs", "XSharp/Engine/PlayerX2ArmBuster.cs",
         "XSharp/Engine/Players/SnesBusterChargeControl.cs", "XSharp/Engine/Players/SnesArmFiringControl.cs",
         "XSharp/Engine/Players/X3ArmFiringControl.cs", "XSharpShared/Engine/Collision/CollisionData.cs",
         "XSharp/Engine/Entities/Weapons/X2StoredBuster.cs", "XSharp/Engine/Entities/Weapons/X2PurpleBuster.cs",
         "XSharp/Engine/Entities/Weapons/BusterWeapon.cs", "XSharp/Engine/BaseEngine.cs",
         "XSharp/Engine/Entities/PlayerSpecialWeaponCharge.cs", "XSharpShared/Engine/MegaManX2PhysicsProfile.cs",
         "XSharpShared/Engine/Players/X2/X2ArmBusterControl.cs", "XSharpShared/Engine/Players/X2/X2ArmBusterData.g.cs",
         "XSharp.Tests/PlayerArmFiringTests.cs", "XSharp.Tests/PlayerCaptureTests.cs",
         "XSharp.Tests/PlayerBusterChargeTests.cs", "XSharp.Tests/LadderGapPhysicsTests.cs",
         "XSharp.Tests/ArmorAirDashTests.cs", "tools/parity/test_x2_bank01_pickups.py",
         "tools/parity/test_x2_bank01_buster.py", "tools/parity/test_x2_crab_rematch.py",
         "tools/parity/test_x2_bank08_stored_air.py", "tools/parity/test_x2_bank08_arm_shaft.py",
         "tools/parity/native_arm_shaft.py")
CASES = ["armshaft-%d-%d-%d" % case for case in SCENARIOS]
COMMON = "t x y vx vy facing first second state script remaining".split()
SHOT = "weapon pose shotFacing rootX rootY".split()
MANAGED = [*COMMON, "weapon", "pose", "playerState", "reservedX", "reservedY", "shotFacing", "rootX", "rootY"]
CS_NAME = "X2ArmShaftResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2ArmShaft"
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
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2ArmShaftResearch
{
    public static IEnumerable<object[]> ResearchX2ArmShaftCases()
    {
        for (int stock = 0; stock < 2; stock++)
            for (int left = 0; left < 2; left++)
                for (int mode = 0; mode < 3; mode++)
                    yield return new object[]{stock, left, mode};
    }

    [Theory]
    [MemberData(nameof(ResearchX2ArmShaftCases))]
    public void ResearchX2ArmShaft(int stock, int left, int mode)
    {
        const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
        using var host = new LadderGapPhysicsTests();
        var engine = BaseEngine.Engine;
        var player = (LadderGapPhysicsTests.Probe)typeof(LadderGapPhysicsTests)
            .GetMethod("PrepareEquippedX3Arms", hidden)!.Invoke(host, ["x2"])!;
        engine.EquipArmor(ArmorParts.Legs, null);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        typeof(Player).GetMethod("ApplyConsolePhysics", hidden)!.Invoke(player, [engine.PlayerPhysics]);
        for (int y = 208; y < 320; y += 16)
            foreach (int x in new[] {80, 160})
                engine.World.ForegroundLayout.AddMap((x, y), CollisionData.SOLID);
        for (int x = 80; x <= 160; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 320), CollisionData.SOLID);
        player.Origin = (128, 303);
        player.Direction = Direction.RIGHT;
        player.GetType().GetMethod("ConfirmFloorContact", hidden)!.Invoke(player, null);
        var tick = player.GetType().GetMethod("Tick", hidden)!;
        var charge = typeof(Player).GetProperty("NativeBusterChargeState", hidden)!;
        var arm = typeof(Player).GetProperty("NativeArmFiringState", hidden)!;
        int Unit(FixedSingle value) => value.RawValue >> 8;
        Assert.True(engine.UpdatePlayerPhysicsBeforeActors);
        var attachment = typeof(Player).GetProperty("ArmAttachmentOrigin", hidden)!;
        Vector? spawned = null;
        var rows = new List<int[]>();
        int start = stock == 0 ? -141 : -198;
        Keys side = left == 1 ? Keys.LEFT : Keys.RIGHT;
        for (int t = start; t <= 8; t++)
        {
            Keys input = t < start + 141 || t == 0 && stock == 1 ? Keys.SHOT : Keys.NONE;
            if (t < 0 && t >= (mode == 0 ? -12 : -14))
                input |= side | (t < -1 ? Keys.JUMP : Keys.NONE);
            if (t >= 0)
                input |= mode == 2 ? side : t != 0 ? Keys.JUMP : Keys.NONE;
            tick.Invoke(player, [input, true]);
            if (t < -15) continue;
            var current = (SnesBusterChargeControl.State)charge.GetValue(player)!;
            var active = (SnesArmFiringControl.State)arm.GetValue(player)!;
            var first = stock == 0 ? engine.Entities.OfType<X2StoredBuster>().SingleOrDefault() : null;
            var purple = engine.Entities.OfType<X2PurpleBuster>().SingleOrDefault(p => p.Variant == 0);
            BusterWeapon? weapon = first ?? (BusterWeapon?)purple;
            if (weapon != null && spawned == null)
            {
                Assert.NotNull(weapon.InitialDirection);
                spawned = X2ArmBusterControl.GunOrigin((Vector)attachment.GetValue(player)!,
                    first?.PoseIndex ?? purple!.PoseIndex, weapon.InitialDirection == Direction.RIGHT, weapon.Origin);
            }
            rows.Add([t, Unit(player.Origin.X), Unit(player.Origin.Y) + 640 * 256, Unit(player.Velocity.X), Unit(player.Velocity.Y),
                player.Direction == Direction.RIGHT ? 64 : 0, current.FirstStored, current.SecondStored,
                active.Active ? (active.Second ? 80 : 78) : player.WallJumping ? 16 : player.WallSliding ? 18 : 0,
                active.Script, active.Remaining, first?.WeaponId ?? (purple == null ? 0 : 29),
                first?.PoseIndex ?? purple?.PoseIndex ?? 0, (int)player.State,
                weapon?.Origin.X.Floor() ?? 0, weapon == null ? 0 : weapon.Origin.Y.Floor() + 640,
                weapon?.InitialDirection == Direction.RIGHT ? 64 : 0,
                spawned?.X.Floor() ?? 0, spawned == null ? 0 : spawned.Value.Y.Floor() + 640]);
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"armshaft-{stock}-{left}-{mode}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    return shaft_samples(asm.load_game("X2"))


def check_input(rows, stock, left, mode):
    side = 0x0200 if left else 0x0100
    for r in rows:
        t = r["t"]
        raw = 0x4000 if (stock == 0 and t < 0) or (stock == 1 and t == 0) else 0
        if (-12 if mode == 0 else -14) <= t < 0:
            raw |= side | (0x8000 if t < -1 else 0)
        if t >= 0:
            raw |= side if mode == 2 else 0x8000 if t else 0
        if r["raw"] != raw:
            raise ValueError("Wrong CPU pad sequence")


def launch(rows, stock):
    if (rows[0]["x"], rows[0]["y"], rows[0]["facing"]) != (32768, 241408, 64):
        raise ValueError("Expected the same initial position and facing")
    if (rows[14]["first"], rows[14]["second"], rows[15]["state"]) != (1 - stock, 1, 78 + 2 * stock):
        raise ValueError("Unexpected charge or air state")
    if any(r["facing"] not in (0, 64) or r["state"] not in (0, 16, 18, 78, 80) for r in rows):
        raise ValueError("Invalid orientation or action")
    shot = next((r for r in rows if r["weapon"]), None)
    if not shot or shot["t"] < 0 or shot["weapon"] not in ((29,) if stock else (1, 3)):
        raise ValueError("Expected one root weapon")
    if shot["pose"] not in (48, 54, 132 if stock else 120):
        raise ValueError("Unexpected gun pose")
    if shot["shotFacing"] not in (0, 64) or (shot["rootX"] * 256 > shot["x"]) != bool(shot["shotFacing"]):
        raise ValueError("Initial shot direction and muzzle disagree")
    if any(r["pose"] or r["rootX"] or r["rootY"] for r in rows if r["t"] < shot["t"]):
        raise ValueError("Unexpected muzzle before launch")
    return {k: shot[k] for k in ("t", *SHOT)}


def analyze(samples, observations):
    if set(samples) != set(SCENARIOS) or set(observations) != set(CASES):
        raise ValueError("Expected both walls, both stocks and all three inputs")
    result = {}
    for case, key in zip(SCENARIOS, CASES, strict=True):
        stock, left, mode = case
        cpu = samples[case]
        visits.require_visits([[r[k] for k in NATIVE] for r in cpu], 24, len(NATIVE), first=-15)
        check_input(cpu, stock, left, mode)
        raw = visits.require_visits(observations[key], 24, len(MANAGED), first=-15)
        managed = [dict(zip(MANAGED, r, strict=True)) for r in raw]
        a, b = launch(cpu, stock), launch(managed, stock)
        changes = {}
        for u, v in zip(cpu, managed, strict=True):
            for column in COMMON[1:]:
                if column in ("remaining", "script") and (u["state"] != v["state"] or u["state"] not in (78, 80)):
                    continue
                if u[column] != v[column]:
                    changes.setdefault(column, []).append(u["t"])
        result[key] = dict(stock=stock + 1, side="left" if left else "right",
                           input=("short jump", "wall jump", "hold side")[mode],
                           cpu=a, managed=b, changedLaunch=[k for k in a if a[k] != b[k]],
                           request=[[u["t"], u["request"]] for u in cpu if u["request"]],
                           differentVisits=changes)
    return result


def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    def shot(r):
        return f'{r["t"]} · {r["weapon"]} · {r["pose"]} · ({r["rootX"]}, {r["rootY"]})'
    table = [f'| {r["stock"]} | {r["side"]} | {r["input"]} | {shot(r["cpu"])} | {shot(r["managed"])} |'
             for r in report.values()]
    mismatch = sum(bool(r["changedLaunch"]) for r in report.values())
    text = f"""# X2 arm release beside the first shaft walls

[ROM notes](../native-code/x2/x2-shared-08ae2b.md) ·
[Earlier storage question](../native-code/x2/x2-buster-storage.md) ·
[Isolated kick check](../native-arm-kick/README.md) ·
[CPU test](../../../tools/parity/test_x2_bank08_arm_shaft.py) ·
[Managed test](../../../tools/parity/native_arm_shaft.py) ·
[Comparison](comparison.json)

The launch differs in {mismatch} of {len(report)} input sequences. Each
entry gives **visit · weapon ID · gun pose · (X,Y)** in decimal. Visit
zero is the release of the first stock or a new Y press for the second.
The four shorter approaches agree on the launch.

| Stock | Side | Input | X2 USA | .NET 9 |
| ---: | --- | --- | --- | --- |
{chr(10).join(table)}

## Controller sequence

Use stage 12, checkpoint zero. After 40 neutral gameplay visits at the
start, enable the arm upgrade with $1FD0=2. Begin facing right at
(128,943). Keep the level-one stock by holding Y for 141 visits.

- For stock 1, use the final 14 visits of this hold for the approach.
  Release Y on visit 0.
- For stock 2, release the first shot at rest for 43 neutral visits.
  Take 14 approach visits, then press Y on visit 0 only.
- During the approach hold the indicated direction for all 14 visits
  and B for the first 13. For the shorter control start both buttons
  two visits later. Keep the last approach visit free of B.
- In the jump cases release the direction on visit 0 and hold B from
  visit 1. For the slide cases hold the direction through visit 8 and
  leave B up. No other input is supplied.

## First different actions

The first stock becomes a normal level-one weapon 1 at pose 120 after
a short approach. Near a wall the fresh Jump on visit 1 takes $08:AE2B.
The kick queues request 8 and the next visit enters $08:B79A. That
request selects weapon 3 even with level one. The second stock goes
through $08:AF7D, queues 6 and also launches on visit 2. In the left
case the palette routine has changed Y, the CPU shoots right and the
kick heads left. The managed air scripts retain control until their
ordinary shots on visits 7 or 8.

Holding the direction yields another result. At the end of visit 4 or 5
the CPU sets +$2B to 1 on the right or 2 on the left. The next update
reads that value in +$5E. $08:AE9A or $08:AFEC consumes the stock,
writes +$59 and requests action 18. The following visit passes that byte
through the slide handler to $08:B6E7. The first stock again gives
weapon 3. Both roots have pose 48. In AdvanceNativeArmFiring the engine
emits immediately at the slide request with the airborne poses. The
first stock still yields weapon 1.

The [visit comparison](comparison.json) separates the launch from other
observations. With Left and B together, the CPU retains facing right
for the first jump visit. The host already faces left. They agree one
visit later. When the second action starts without direction on visit 0,
the CPU retains the approach speed for its deferred entry and the host
has cleared it. Neither moves horizontally on that visit. When holding
the side, the two velocity components also differ on the first slide
dispatch. Player positions agree in all four sliding sequences.

## Limits and reproduction

The [CPU rows](native.csv) come from the original map and the
[pad fixture](../../../tools/parity/test_x2_crab_rematch.py). Stage
selection and presentation queues are supplied separately. All inputs
from the start of charging pass through the gameplay loop. No further
writes force the actions or weapon choices.

The [managed rows](managed.csv) use the X2 physics profile with local
walls at X=80 and 160 and a floor at Y=320. Their inner edges are 96
and 160. Add 640 to Y for comparison. The player runs input, animation
and physics. The late-spawn calculation uses the real
X2ArmBusterControl.GunOrigin with ArmAttachmentOrigin and the captured
pose, facing and retained fractions. The two reserved coordinates are
the earlier allocation position. Comparing the later attachment matters
even in the four controls, where the allocation Y is two pixels higher.
This test omits the weapon entity update loop, rendering, hits and
subsequent flight. For stock 2 the fixture filters out the previous
first shot and observes only the purple root.

Columns after the case name in managed.csv are
`{' '.join(MANAGED)}`. Player position and speed use 1/256 pixels,
positive Y down. Shot positions use integer pixels and are compared
only at each side’s first reservation. Facing 64 means right. State is
16 for kick, 18 for slide, 78 or 80 for the airborne arm and zero for
other actions. Compare script and remaining duration while both run
the same air action. Both recordings retain visits −15 through 8.

Run `python -B tools/parity/native_arm_shaft.py` with
`XSHARP_TEST_ROM_X2` configured. Add `--compare-managed` to remeasure
and `--write` to update the recording.
"""
    docs = visits.pack(("X2",), FILES, CASES, observations, report, text, hashes)
    docs["native.csv"] = visits.table(["case", *NATIVE], (
        [key, *(r[k] for k in NATIVE)] for key, case in zip(CASES, SCENARIOS, strict=True)
        for r in samples[case]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
