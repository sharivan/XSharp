"""Replay the Drill Waying hub death and bit release in two orders of projectile slots."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x3_drill_shaft as cpu


DEST = asm.ROOT / "docs/parity/native-x3-drill-release"
FILES = (
    "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Entities/Weapons/Weapon.cs", "XSharp/Engine/Entities/Weapons/X3WeaponArea.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.cs",
    "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs", "XSharpShared/Engine/Parity/SnesObjectSlotPool.cs",
    "XSharp.Enemies.Common/ContentEnemy.cs", "XSharp.Enemies.X3/Enemies/Functional/DrillWaying.cs",
    "XSharp.Enemies.X3/Enemies/Functional/X3EnemyContact.cs",
    "XSharp.Enemies.X3/Enemies/Functional/X3ProjectileSlots.cs",
    "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/X3DrillWayingReviewTests.cs",
    "XSharp.Tests/X3NotorBangerCombatTests.cs", "XSharp.Tests/X3EnemyVolleySlotTests.cs",
    "XSharp.Tests/X3GansekiCarrierReviewTests.cs", "XSharp.Tests/X3VictoroidCombatTests.cs",
    "tools/parity/test_x3_bank01_pickups.py", "tools/parity/test_x3_drill_shaft.py",
    "tools/parity/native_x3_drill_release.py",
)
ORDERS = {f"drill-{early}-{lag}": (early, lag) for early in (0, 1) for lag in (0, 1)}
CASES = tuple(ORDERS)
COLUMNS = ("t", "earlier", "lag", "hp", "bitY", "bodyHeld", "hubHeld", "bitHeld", "shaftHeld", "free")
CS_NAME = "DrillRelease.cs"
FILTER = "FullyQualifiedName~ResearchX3DrillRelease"
FIXTURE = r"""using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Enemies.X3;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class ResearchX3DrillRelease
{
    [Theory]
    [InlineData(false, 0)]
    [InlineData(false, 1)]
    [InlineData(true, 0)]
    [InlineData(true, 1)]
    public void Record(bool earlier, int lag)
    {
        using var host = new CommonEnemyIntegrationTests();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        object Call(string name, params object[] args) =>
            typeof(CommonEnemyIntegrationTests).GetMethod(name, flags)!.Invoke(host, args)!;
        void Step(DrillWaying body, int count = 1) => Call("StepDrillWaying", body, count);
        DrillWayingPart Activate(DrillWayingPart.Kind kind) => (DrillWayingPart)Call("ActivateDrillPart", kind);
        Call("Floor");
        Call("PrepareVictoroidEffects");
        Call("Target");
        BaseEngine.Engine.UpdatePlayerPhysicsBeforeActors = true;
        Call("Prepare", typeof(DrillWaying));
        var pool = (ContentObjectSlotPool)Call("EnableX3ProjectileSlots", earlier ? 7 : 8);
        var body = (DrillWaying)Call("Spawn", typeof(DrillWaying));
        body.KillOnOffscreen = false;
        var hub = Activate(DrillWayingPart.Kind.Hub);
        if (earlier) pool.Release(2000, (0, 0));
        Step(body, 2);
        var bit = Activate(DrillWayingPart.Kind.Bit);
        var shaft = Activate(DrillWayingPart.Kind.Shaft);
        Assert.Equal(5, pool.FreeCount);
        Assert.Equal(earlier, bit.ControllerPriority < hub.ControllerPriority);
        Assert.True(hub.ControllerPriority < shaft.ControllerPriority);
        Assert.Equal(15, hub.Health.Floor());
        int home = hub.Origin.Y.Floor();
        Assert.Equal(95, home);
        Assert.Equal(home, bit.Origin.Y.Floor());
        var rows = new List<int[]>();
        Step(body, lag);
        var first = (Entity)Call("ArmNotorProbe", hub.Origin, (byte)0);
        var second = (Entity)Call("ArmNotorProbe", hub.Origin, (byte)2);
        int Hits(Entity shot) => (int)shot.GetType().GetProperty("Hits")!.GetValue(shot)!;
        for (int t = -1; t <= 98; t++)
        {
            if (t == 0) first.Kill();
            Step(body);
            if (t <= 0)
            {
                Assert.Equal(1, Hits(first));
                Assert.Equal(t + 1, Hits(second));
            }
            rows.Add([
                t, earlier ? 1 : 0, lag, hub.Health.Floor(),
                bit.MarkedToRemove ? 0 : bit.Origin.Y.Floor() - home,
                body.MarkedToRemove ? 0 : 1, hub.MarkedToRemove ? 0 : 1,
                bit.MarkedToRemove ? 0 : 1, shaft.MarkedToRemove ? 0 : 1, pool.FreeCount
            ]);
        }
        string dir = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(dir, $"drill-{(earlier ? 1 : 0)}-{lag}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    samples = {key: [] for key in CASES}
    for values in cpu.release_rows(asm.load_game("X3")):
        key = f"drill-{values['earlier']}-{values['lag']}"
        samples[key].append([0 if values[c] is None else values[c] for c in COLUMNS])
    return samples


def _check(rows, order):
    visits.require_visits(rows, 100, len(COLUMNS), -1)
    for t, earlier, lag, hp, bit_y, body, hub, bit, shaft, free in rows:
        if (earlier, lag) != order:
            raise ValueError("Wrong slot order or weapon start")
        if any(v not in (0, 1) for v in (body, hub, bit, shaft)):
            raise ValueError("Invalid slot flag")
        if free + hub + bit + shaft != 8:
            raise ValueError("Projectile capacity does not balance")
        if not bit and bit_y:
            raise ValueError("Unexpected position for a released bit")
        if not 0 <= hp <= 15 or not -256 <= bit_y <= 256:
            raise ValueError("Unexpected health or position")


def _releases(rows):
    return {name: next((row[0] for row in rows if not row[index]), None)
            for index, name in enumerate(("body", "hub", "bit", "shaft"), 5)}


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Expected two weapon timings in both orders")
    outcomes = {}
    for key, order in ORDERS.items():
        a, b = samples[key], observations[key]
        _check(a, order)
        _check(b, order)
        differences = []
        fields = {c: [] for c in COLUMNS[3:]}
        for left, right in zip(a, b):
            changed = False
            for i, column in enumerate(COLUMNS[3:], 3):
                if column == "bitY" and not (left[7] and right[7]):
                    continue
                if left[i] != right[i]:
                    fields[column].append(left[0])
                    changed = True
            if changed:
                differences.append(left[0])
        outcomes[key] = dict(nativeRelease=_releases(a), managedRelease=_releases(b),
                             firstDifference=differences[0] if differences else None,
                             count=len(differences),
                             changes={c: dict(first=ts[0], last=ts[-1], count=len(ts))
                                      for c, ts in fields.items() if ts})
    return outcomes


def documents(samples, observations, hashes=None):
    outcomes = analyze(samples, observations)
    count = sum(item["count"] for item in outcomes.values())
    table = []
    for key, (earlier, lag) in ORDERS.items():
        first_slot = "Bit" if earlier else "Hub"
        record = outcomes[key]
        cpu_y, engine_y = samples[key][1][4], observations[key][1][4]
        free = record["changes"].get("free", {}).get("count", 0)
        table.append(f"| {first_slot} | {lag} | {cpu_y} / {engine_y} | "
                     f"{record['nativeRelease']['bit']} / {record['managedRelease']['bit']} | "
                     f"{free} | {record['firstDifference']} |")

    message = f"""# X3 Drill Waying after a lethal hit

The ROM holds all three projectile slots while the base blinks. XSharp
frees the bit during the first two visits after the lethal hit. This allows
another projectile to occupy that slot for **95 or 96 visits** when the
original would still reserve it.

Values separated by a slash give SNES first, then XSharp. The reference
visit k0 is the lethal hit. The first encounter with column zero is k−1.

| First part visited | Delay | Bit Y at k0, px | Bit freed at k | Visits with different capacity | First difference k |
|---|---:|---:|---:|---:|---:|
{chr(10).join(table)}

**{count} of 400** paired visits differ. Both receivers go from 15 to
12 HP at k−1 and to zero at k0. Both free the base at k96, hub at k97 and
shaft at k98. In the hub-first case without a delay, XSharp moves the
bit two pixels upward at k0. The ROM already sees a disabled hub and
suppresses that step. The other three order and timing combinations
agree on position while both records are held.

## Release order

The [bit controller](../native-code/x3/x3-shared-08c461.md) checks the
hub before spin movement and again at `$08:C44C`. When the hub is
disabled, `$08:C461` overwrites the bit's provisional role four with
zero. On every later visit it follows the same wait as the hub. The
terminal signal from the base survives removal on k96. On k97 the
projectile pass consumes the signal and releases two slots. The shaft
changes mode and waits one more visit. Healthy vibration expiry uses
role four and releases the bit on the following visit.

In the measured XSharp controller, `DrillWaying.AdvanceBit` runs the
spin before returning the inverse of `head.Disabled`.
`DrillWayingPart.Retire` then sets a flag for the next part visit.
The lower bit sees the disabled hub one pass later than a higher bit,
which explains the difference between k1 and k2.

## Matched conditions

- **CPU.** `test_x3_drill_shaft.release_rows` supplies stage 7 marker
  10 at (1520, 2224), an original static foreground, a centered camera
  and no active player. The hub starts at Y=2219. Run the ordinary
  projectile and enemy sweeps from t0. For bit-first, reserve the first
  slot at setup and release it before the two linked allocations.
  This delays bit initialization by one sweep. Supply overlapping weapon
  records at `$10D8` and `$1118` on t3 or t4. The lower slot wins and
  becomes ineligible for the next scan. The higher slot kills on t4 or t5.
- **XSharp.** The .NET 9 fixture reuses `CommonEnemyIntegrationTests`
  and `StepDrillWaying` in the original priority order. Keep a stationary
  player away from the hub at (100, 95). Enable the eight-slot projectile
  pool and optionally reserve one slot through hub allocation. Give
  occupied slots the same fractional residues on the CPU side. Use two
  `ArmNotorProbe` weapons at the hub, with native indices 0 and 2. Remove
  the first after its one verified hit. The second lands on the following
  visit. The recorded run used the historical engine and test assemblies.

These are isolated, pre-positioned weapons in separate runtime fixtures.
No flight, live stage input, item drops, pixel output or admission of a
new projectile is inferred. The companion
[shaft study](../native-code/x3/x3-shared-08c582.md) covers the 13 static
placements and an artificial ceiling-free control independently.

Both CSV files omit the header. Each row has a case name followed by
`{", ".join(COLUMNS)}`. The earlier flag is one when the bit runs first.
Delay shifts both hits one visit. Y is the integer displacement from the
initial hub height, positive downward. A released bit uses zero padding
and its position is excluded from the comparison. The free count covers
the eight projectile slots, excluding the enemy base.
"""
    output = visits.pack(("X3",), FILES, CASES, observations, outcomes, message, hashes)
    output["native.csv"] = "".join(
        ",".join(map(str, (key, *row))) + "\n" for key in CASES for row in samples[key])
    return output


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
