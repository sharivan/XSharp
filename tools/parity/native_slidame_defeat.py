"""Compare X2 Slidame's item roll, late fragment draws and slot admission on lethal damage."""

import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_slidame_defeat as cpu


DEST = asm.ROOT / "docs/parity/native-slidame-defeat"
FILES = ("XSharp.Enemies.X2/Enemies/Functional/Slidame.cs",
         "XSharp.Enemies.X2/Enemies/Functional/SlidameSideDevice.cs",
         "XSharp.Enemies.X2/Enemies/Functional/SlidameFieldContact.cs",
         "XSharp.Enemies.X2/Enemies/Functional/SlidameTerrain.cs",
         "XSharp.Enemies.X2/X2ActorDispatcher.cs", "XSharp.Enemies.X2/X2EnemyDebris.cs",
         "XSharp.Enemies.X2/X2DebrisMotion.cs", "XSharp/Engine/RNG.cs",
         "XSharp/Engine/Entities/Sprite.cs", "XSharp/Engine/Entities/Enemies/Enemy.cs",
         "XSharp/Engine/Entities/SnesObjectPoolController.cs",
         "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs",
         "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/SlidameControlTests.cs",
         "tools/parity/native_probe.py", "tools/parity/native_layouts.py", "tools/parity/native_placements.py",
         "tools/parity/test_x2_bank01_pickups.py", "tools/parity/test_x2_bank02_actors.py",
         "tools/parity/test_x2_slidame_pressure.py", "tools/parity/test_x2_slidame_exit.py",
         "tools/parity/test_x2_slidame_defeat.py", "tools/parity/native_slidame_defeat.py",
         "docs/enemies/native/slidame-encounter-source.json")
CASES = tuple(f"slidame-hit-{key}" for key in cpu.TRIALS)
FIELDS = ("visit seed budget alive visible hp requests fragments items finalSeed explosions".split()
          + [f"{k}{i}" for i in range(5) for k in ("kind", "vx", "up")])
CS_NAME = "X2SlidameDefeatResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2SlidameDefeat"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2SlidameDefeatResearch
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    [Theory]
    [InlineData("rise", 22, 27942, 38, false)]
    [InlineData("rise-step", 22, 27942, 38, true)]
    [InlineData("moving", 193, 8800, 38, false)]
    [InlineData("moving-step", 193, 8800, 38, true)]
    [InlineData("roll189", 22, 187, 38, false)]
    [InlineData("roll190", 22, 188, 38, false)]
    [InlineData("roll231", 22, 229, 38, false)]
    [InlineData("roll232", 22, 230, 38, false)]
    [InlineData("none", 22, 188, 0, false)]
    [InlineData("one", 22, 188, 1, false)]
    [InlineData("two", 22, 188, 2, false)]
    [InlineData("six", 22, 188, 6, false)]
    [InlineData("full", 22, 188, 38, false)]
    public void ResearchX2SlidameDefeat(string key, int hit, int seed, int budget, bool step)
    {
        using var fixture = new CommonEnemyIntegrationTests();
        var type = fixture.GetType();
        var engine = (BaseEngine)type.GetField("engine", Hidden)!.GetValue(fixture)!;
        object? Call(string name, params object?[] args) => type.GetMethod(name, Hidden)!.Invoke(fixture, args);
        engine.UseOriginalObjectSlots = true;
        var world = (World)Activator.CreateInstance(typeof(World), Hidden, null, [4, 28], null)!;
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, world);
        Call("Floor");
        Call("SetSlidamePackage", 0, 21);
        var body = (Slidame)Call("SpawnSlidame", (ushort)0, new Vector(6528, 688))!;
        var player = (Sprite)Call("Target")!;
        player.GetType().GetProperty("NoClip")!.SetValue(player, true);
        player.Origin = (6455, 688);
        engine.Camera.LeftTop = (6400, 560);
        world.ForegroundLayout.AddMap((6432, 400), CollisionData.SOLID);
        world.ForegroundLayout.AddMap((6608, 400), CollisionData.SOLID);
        Call("PrepareSlidameDestruction");
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++)
            if (i < 2 || i >= budget + 2)
                Assert.True(pool.TryAllocateAt(10000 + i, i, out _));
        if (key == "full")
        {
            var fields = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
            for (int i = 0; i < 16; i++)
                Assert.True(fields.TryAllocateAt(20000 + i, i, out _));
        }
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int t = 0; t < hit; t++)
        {
            clock.SetValue(engine, (long)t + 51);
            Call("AdvanceSlidameEncounter", body);
        }
        clock.SetValue(engine, (long)hit + 51);
        // The rising overlap is post-motion. The anchored hit still precedes both active devices.
        if (hit == 22) Call("AdvanceSlidameEncounter", body);
        Assert.Equal(6528, body.Origin.X.Floor());
        Assert.Equal(hit == 22 ? 630 : 410, body.Origin.Y.Floor());
        int cues = 0;
        engine.NativeSoundRequested += r => { if (r.Command == 0x23) cues++; };
        engine.RNG.UpdateSeed((ushort)seed);
        if (step) engine.RNG.NextValue();
        player.Hurt(body, 1);
        Call("AdvanceSlidameEncounter", body);
        var parts = engine.Entities.OfType<X2EnemyDebris>().OrderBy(f => f.Index).ToArray();
        int Raw(FixedSingle v) => (int)(v.RawValue >> 8);
        int explosions = engine.Entities.Count(e => e.GetType().Name == "X2EnemyExplosion");
        var row = new List<int> { hit, seed, budget, body.Alive && !body.MarkedToRemove ? 1 : 0,
            body.Visible ? 1 : 0, (int)body.Health, cues, parts.Length, engine.Entities.OfType<Item>().Count(),
            engine.RNG.Value, explosions };
        for (int i = 0; i < 5; i++)
        {
            if (i >= parts.Length)
            {
                row.AddRange([0, 0, 0]);
                continue;
            }
            var f = parts[i];
            Assert.Equal(body.PixelOrigin, f.PixelOrigin);
            row.AddRange([f.FragmentSubtype, Raw(f.Velocity.X), -Raw(f.Velocity.Y)]);
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"slidame-hit-{key}.json"), JsonSerializer.Serialize(new[] { row }));
    }
}
"""


def native():
    return {f"slidame-hit-{key}": rows for key, rows in cpu.samples(asm.load_game("X2")).items()}


def _checked(case, rows):
    tick, seed, budget = cpu.TRIALS[case.removeprefix("slidame-hit-")]
    row, = visits.require_visits(rows, 1, len(FIELDS), first=tick)
    count = row[7]
    if (row[1:3] != [seed, budget] or any(row[i] not in (0, 1) for i in (3, 4, 8, 10))
            or row[5] not in range(128) or row[6] not in range(4) or row[9] not in range(65536)
            or count not in range(6) or count + row[10] > budget or any(row[11 + 3 * count:])):
        raise ValueError(f"Invalid Slidame defeat inputs or counts for {case}")
    for i in range(11, 11 + 3 * count, 3):
        if row[i] not in (6, 7) or any(v not in range(-32768, 32768) for v in row[i+1:i+3]):
            raise ValueError(f"Invalid fragment in {case}")
    return row


def analyze(samples, measured):
    if any(set(data) != set(CASES) for data in (samples, measured)):
        raise ValueError("Incomplete Slidame defeat cases")
    report = {}
    for case in CASES:
        a, b = _checked(case, samples[case]), _checked(case, measured[case])
        report[case] = dict(cpu=dict(zip(FIELDS, a, strict=True)),
                            managed=dict(zip(FIELDS, b, strict=True)),
                            differences=[k for k, x, y in zip(FIELDS, a, b, strict=True) if x != y])
    return report


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    table = []
    for case, result in report.items():
        a, b = samples[case][0], measured[case][0]
        def first(row):
            return f"({row[12]}, {row[13]})" if row[7] else "—"
        key = case.removeprefix("slidame-hit-")
        table.append(f"| {key} | {a[0]} | {a[1]} | {a[2]} | {a[10]} / {b[10]} | {a[7]} / {b[7]} | "
                     f"{a[8]} / {b[8]} | {first(a)} / {first(b)} | {a[9]} / {b[9]} |")
    marks = "\n".join(table)
    matched = sum(not row["differences"] for row in report.values())
    changed = sum("finalSeed" in row["differences"] for row in report.values())
    drops = sum("items" in row["differences"] for row in report.values())
    text = f"""# X2 Slidame on lethal damage

Complete agreement occurs in {matched} of {len(CASES)} controlled hits. Final RNG state differs in {changed} cases and
item count differs in {drops}. Each pair below gives CPU / managed. Fragment velocities are signed 8.8 raw
units per update with up positive. The [full rows](comparison.json) also retain all five fragment triples,
command requests, allocation of the body slot, body submission or managed visibility, and remaining HP.

| Case | Visit | Initial seed | Free small | Explosion | Fragments | Items | First (X, up) | Final seed |
|---|---:|---:|---:|---:|---:|---:|---|---:|
{marks}

## Order of operations

The [body](../native-code/x2/x2-actor-slidame.md) calls the weapon scanner after movement. Lethal damage
requests command $23 and attempts one small explosion. Then $01:AD64..AD82 attempts three subtype 6
fragments plus two subtype 7 fragments when phase differs from 6. These calls reserve slots.
At $01:AD88 the body asks for [drop row 2](../native-code/x2/x2-shared-08e07f.md). The draw at $08:DFFA
runs even on a miss or when all 16 field slots are occupied. Rolls 0..189 give nothing, 190..231 select
ID $02 subtype $02 and 232..255 select ID $02 subtype $00. $01:AD8E leaves the body in phase 10,
hidden and still allocated. Only the later small-object scan draws twice per admitted fragment,
at $01:F0C5 and $01:F0D2.

Slidame.OnBreak hides the body, calls EmitDestruction, and returns false. Sprite.Break consequently skips
Enemy.OnBroke and its generic DropItems call. X2ActorDispatcher.SpawnExplosion and QueueSlidameFragments
handle the visual and the fragment requests. X2EnemyDebris.InitializeNative uses the shared RNG.
The two step controls advance that RNG once before managed damage, keeping the same CPU reference.
They isolate a draw from the separate admission of a pickup. A correction can check the row, coordinates,
slot class and draw order together while preserving the delayed teardown of the devices.

## Controlled inputs

Visit zero starts the Intro placement at (6528, 688), with player (6455, 688), camera (6400, 560) and
clock low byte 51. The rising hit at visit 22 is at (6528, 630), the anchored hit at 193 at (6528, 410).
The CPU runs field, body and small-object scans with a prepared type 1 weapon at the post-motion center.
The host uses the original slot pool, two occupied small records for the attachments, a stationary target,
solid stops, and direct lethal Hurt. At 22 it first advances the rising body, then dispatches destruction
on the same host clock. At 193 it applies the hit before the anchored devices update. Free small counts
exclude the attachments. The full case blocks all field slots. This tests the destruction path with
controlled contact, capacity and initial seed. Actual player attacks and the full gameplay schedule
remain separate measurements.

The [archived fragment observations](../../enemies/native/slidame-encounter-source.json) give seeds
at fragment initialization. The CPU regression separately sets those seeds **after** the item roll and
checks every birth position, velocity and post-fragment seed. The table deliberately places those same
integers **before** damage in the rise and moving cases to distinguish the two boundaries.
The first device pair after the moving hit uses its own archived seed. That teardown has no body roll.

Run `python -B tools/parity/native_slidame_defeat.py` to verify the recorded comparison with the
project X2 USA image. Add `--compare-managed` for a fresh test assembly. The bounded CPU cases are in
`tools/parity/test_x2_slidame_defeat.py`.
"""
    return visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
