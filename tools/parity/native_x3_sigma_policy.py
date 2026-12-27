"""Compare two isolated X3 Sigma damage policies and test event admission separately."""
from copy import deepcopy
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x3_sigma_hits as cpu


DEST = asm.ROOT / "docs/parity/native-x3-sigma-policy"
FILES = (
    "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/Content/EnemyContentRegistry.cs",
    "XSharp/Engine/IO/LevelPackage.cs", "XSharp/Engine/IO/JsonLevelLoader.cs",
    "XSharpShared/Engine/Consts.cs", "XSharp.Bosses.X3/Module.cs",
    "XSharp.Enemies.X3/Module.cs", "XSharp.Enemies.X3/Roster.cs",
    "XSharp/Engine/Entities/Sprite.cs", "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Boss.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Sigma/CapSigma.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Sigma/KaiserSigma.cs",
    "XSharp/Engine/Entities/Weapons/Weapon.cs", "XSharp/Engine/Entities/Weapons/BusterWeapon.cs",
    "XSharp/Engine/Entities/Weapons/NativeX3Buster.cs", "XSharp/Engine/Entities/Weapons/X3BusterWeapon.cs",
    "XSharp.Tests/LevelPackageTests.cs", "XSharp.Tests/LadderGapPhysicsTests.cs",
    "tools/parity/test_x3_boss_defeat.py", "tools/parity/test_x3_sigma_defeat.py",
    "tools/parity/test_x3_sigma_hits.py", "tools/parity/native_x3_sigma_policy.py",
)
ACTORS = {"sigma_5e": cpu.CAP, "sigma_5f": cpu.KAISER}
CASES = tuple(ACTORS)
WEAPONS = (0, 1, 3, 6)
CS_NAME = "SigmaPolicy.cs"
FILTER = "FullyQualifiedName~ResearchX3SigmaPolicy"
FIXTURE = r"""using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Enemies.Bosses.Sigma;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class ResearchX3SigmaPolicy
{
    [Theory]
    [InlineData(0x5E)]
    [InlineData(0x5F)]
    public void Record(int actor)
    {
        const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
        const BindingFlags module = BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public;
        using var host = new LadderGapPhysicsTests();
        var engine = BaseEngine.Engine;
        var fixture = (Dictionary<string, JsonNode>)typeof(LevelPackageTests).GetMethod("Fixture", module)!
            .Invoke(null, [false, false])!;
        fixture["level.json"]!["game"] = "X3";
        fixture["level.json"]!["stageId"] = 13;
        using var archive = (MemoryStream)typeof(LevelPackageTests).GetMethod("Archive", module)!.Invoke(null, [fixture])!;
        var package = LevelPackage.Read(archive);
        var loaderType = typeof(BaseEngine).Assembly.GetType("XSharp.Engine.IO.JsonLevelLoader", true)!;
        var loader = Activator.CreateInstance(loaderType, hidden | BindingFlags.Public, null, [package, null], null);
        typeof(BaseEngine).GetField("customLevel", hidden)!.SetValue(engine, loader);
        Assert.Equal(OriginalGame.X3, engine.CurrentGame);
        Assert.True(Consts.ENABLE_ENEMIES);
        engine.Content.RegisterModule(new XSharp.Enemies.X3.X3EnemiesModule());
        engine.Content.RegisterModule(new XSharp.Bosses.X3.X3BossesModule());
        var listed = engine.Content.RegisteredObjects.Where(e => e.Game == engine.CurrentGame).ToArray();
        Assert.Contains(listed, e => e.EventId == 0x46);
        Assert.Contains(listed, e => e.EventId == 0x18);
        // Stop for review if a new module binds this actor. Only $5E is a placement.
        Assert.DoesNotContain(listed, e => e.EventId == actor);
        Assert.False(engine.Content.TryCreate(engine.CurrentGame, (ushort)actor, engine, 0, (1984, 2576), out var found));
        Assert.Null(found);
        Assert.Null(engine.AddObjectEvent((ushort)actor, 0, (1984, 2576)));

        var rows = new List<int[]>();
        foreach (byte weapon in new byte[] { 0, 1, 3, 6 })
        {
            Boss body = actor == 0x5E ? new CapSigma() : new KaiserSigma();
            var shot = new NativeX3Buster { WeaponId = weapon };
            Assert.Equal(weapon, shot.NativeWeaponIndex);
            Assert.True(body.AcceptShots);
            Assert.False(body.Invincible || body.NoClip || body.Exploding);
            var accept = body.GetType().GetMethod("OnTakeDamage", hidden)!;
            Assert.Equal(typeof(Boss), accept.DeclaringType);
            object[] args = [shot, (FixedSingle)17];
            bool accepted = (bool)accept.Invoke(body, args)!;
            var damage = (FixedSingle)args[1];
            Assert.Equal((FixedSingle)damage.Floor(), damage);
            rows.Add([rows.Count, actor, shot.NativeWeaponIndex, accepted ? 1 : 0, damage.Floor()]);
        }
        File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
            "sigma_" + actor.ToString("x2") + ".json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    """Isolate the receiver with an equal rectangle for all eight probes."""
    image = asm.load_game("X3")
    samples = {}
    for key, actor in ACTORS.items():
        base = cpu.prepare_sigma(image, actor)
        samples[key] = []
        for i, weapon in enumerate(WEAPONS):
            p = deepcopy(base)
            cpu.contact(p, weapon, clock=1, hp=32)
            path = cpu.primary(p)
            accept = 0x04CF44 in path
            reflect = 0x04CFEC in path
            cost = 32 - (p.byte(cpu.BODY + 0x27) & 63)
            if accept == reflect or accept != (cost > 0) or p.byte(cpu.BLADE + 1) != (8 if accept else 4):
                raise ValueError("Expected a surviving numerical hit or a reflection")
            samples[key].append([i, actor, weapon, int(accept), cost])
    return samples


def _check(rows, actor):
    visits.require_visits(rows, len(WEAPONS), 5, 0)
    for i, target, weapon, accepted, damage in rows:
        if target != actor or weapon != WEAPONS[i]:
            raise ValueError("Wrong receiver or weapon selector")
        if accepted not in (0, 1) or not 0 <= damage <= 32 or (not accepted and damage):
            raise ValueError("Invalid buster result")


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Expected one policy matrix for each Sigma form")
    outcomes = {}
    for key, actor in ACTORS.items():
        a, b = samples[key], observations[key]
        _check(a, actor)
        _check(b, actor)
        changes = [x[2] for x, y in zip(a, b) if x[3:] != y[3:]]
        outcomes[key] = dict(actor=actor, count=len(a), changedWeapons=changes,
                             reflectedWeapons=[r[2] for r in a if not r[3]],
                             acceptedDelta=[x[2] for x, y in zip(a, b) if x[3] != y[3]],
                             damageDelta=[x[2] for x, y in zip(a, b) if x[3] == y[3] and x[4] != y[4]],
                             registryEntry=False, tryCreate=False, addObjectReturnedActor=False)
    return outcomes


def documents(samples, observations, hashes=None):
    outcomes = analyze(samples, observations)
    count = sum(len(info["changedWeapons"]) for info in outcomes.values())
    table = []
    for key, name in (("sigma_5e", "Cap"), ("sigma_5f", "Kaiser")):
        for x, y in zip(samples[key], observations[key]):
            native_value = str(x[4]) if x[3] else "Reflected"
            managed_value = str(y[4]) if y[3] else "Rejected"
            table.append(f"| {name} | `${x[2]:02X}` | {native_value} | {managed_value} |")

    message = f"""# X3 Sigma buster response

The inherited receiver and the CPU differ in **{count} of 8** controlled
contacts. The managed receivers were constructed solely for this test.
Neither X3 content module registers a Sigma actor for these IDs in the
measured build, and the engine fallback returns no actor.

| Receiver | Weapon ID | SNES HP removed | XSharp base policy |
|---|---|---:|---:|
{chr(10).join(table)}

## Two independent checks

1. **Admission.** The .NET fixture registers the X3 enemies and bosses
   modules on an engine with a synthetic X3 stage 13 package and enemies
   enabled. The registry includes controls `$18` and `$46`. It has no entry
   for `$5E` or `$5F`. For subtype zero at (1984, 2576), `TryCreate` returns
   false and `AddObjectEvent` returns null in both cases. Only `$5E` occurs as
   placement 30. The `$5F` query checks a hypothetical direct entry. In the
   ROM the first form hands off to Kaiser. A new registration deliberately
   stops the fixture so the bound controller can be reviewed separately.
2. **Receiver.** Fresh `CapSigma` and `KaiserSigma` instances use
   `Boss.OnTakeDamage`. Pass an unspawned `NativeX3Buster` of each ID
   and initial damage 17 as a sentinel. Record the return value and the
   integral damage passed back by reference. The method runs with shots
   accepted and the receiver vulnerable. No player equipment selection,
   projectile flight, life-bar update or stage combat is simulated here.

## Native controls

The [damage-row study](../native-code/x3/x3-shared-05953b.md) supplies
each of the four weapon IDs in the same overlapping box. Cap omits
the opening shield allocation at `$05:94A4`. The primary
actor pass starts at 32 HP, uses rows `$1F` and `$20`, and stops the
comparison before the linked slots. A reflection requires `$04:CFEC`
and projectile mode 4. A numerical hit requires `$04:CF44` and mode 8.

A separate room test, `test_no_arms_release_straddles_the_charge_threshold`,
checks the exposed body with real projectiles. This setup deliberately
skips the `$2C/00` shield and cannot predict a guarded opening. The first pellet scores
one point at visit 19. Release Shot on 81 or 82 to produce ID 1 or 3
and remove one or two more points at visit 103 or 98, respectively.
The equal-box matrix makes no travel or feasibility claim for ID 6 or
for Kaiser. These are receiver policy differences, with no measured
managed Sigma battle.

Both CSV files have no header. Each line gives case, zero-based trial,
actor, weapon, accepted (0 or 1) and HP units. Trial numbers identify
independent contacts. The original managed sample used .NET 9 and the
research test fixture linked to existing test and engine assemblies.
"""
    output = visits.pack(("X3",), FILES, CASES, observations, outcomes, message, hashes)
    output["native.csv"] = "".join(
        ",".join(map(str, (key, *row))) + "\n" for key in CASES for row in samples[key])
    return output


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
