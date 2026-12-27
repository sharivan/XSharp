"""Compare X2 Slidame wall kick admission after field movement and terrain replacement."""

import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_slidame_kick as cpu


DEST = asm.ROOT / "docs/parity/native-slidame-kick"
FILES = ("XSharp.Enemies.X2/Enemies/Functional/Slidame.cs",
         "XSharp.Enemies.X2/Enemies/Functional/SlidameSideDevice.cs",
         "XSharp.Enemies.X2/Enemies/Functional/SlidameFieldContact.cs",
         "XSharp.Enemies.X2/Enemies/Functional/SlidameTerrain.cs",
         "XSharp.Enemies.X2/X2ActorDispatcher.cs", "XSharp/Engine/Entities/Player.cs",
         "XSharp/Engine/Entities/PlayerSolidContacts.cs", "XSharp/Engine/PlayerSolidContacts.cs",
         "XSharp/Engine/Entities/Sprite.cs", "XSharp/Engine/World/Layout.cs",
         "XSharp/Engine/World/LayoutMapChanges.cs", "XSharpShared/Engine/MegaManX2PhysicsProfile.cs",
         "XSharpShared/Engine/Collision/CollisionData.cs", "XSharp.Tests/LadderGapPhysicsTests.cs",
         "XSharp/Engine/Entities/SnesObjectPoolController.cs",
         "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs",
         "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/SlidameControlTests.cs",
         "tools/parity/native_probe.py", "tools/parity/native_layouts.py", "tools/parity/native_placements.py",
         "tools/parity/test_x2_bank01_pickups.py", "tools/parity/test_x2_bank02_actors.py",
         "tools/parity/test_x2_slidame_pressure.py", "tools/parity/test_x2_slidame_exit.py",
         "tools/parity/test_x2_slidame_defeat.py", "tools/parity/test_x2_slidame_contact.py",
         "tools/parity/test_x2_bank08_spikes.py", "tools/parity/test_x2_slidame_kick.py",
         "tools/parity/native_slidame_kick.py")
TRIALS = {f"slidame-kick-{t}-{side}-{dx}": (t, side, dx) for t, side, dx in cpu.CASES}
CASES = tuple(TRIALS)
FIELDS = "visit right distance fieldX startX beforeX beforeY afterX afterY solidMask kick".split()
CS_NAME = "X2SlidameKickResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2SlidameKick"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2SlidameKickResearch
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    public static IEnumerable<object[]> Scenarios()
    {
        foreach (int t in new[] { 181, 196, 213, 232 })
            foreach (int right in new[] { 0, 1 })
                foreach (int delta in new[] { 12, 17, 18 })
                    yield return [t, right, delta];
    }

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void ResearchX2SlidameKick(int hit, int right, int delta)
    {
        using var physics = new LadderGapPhysicsTests();
        var host = BaseEngine.Engine;
        using var fixture = new CommonEnemyIntegrationTests();
        var type = fixture.GetType();
        var engine = (BaseEngine)type.GetField("engine", Hidden)!.GetValue(fixture)!;
        object? Call(string name, params object?[] args) => type.GetMethod(name, Hidden)!.Invoke(fixture, args);
        engine.UseOriginalObjectSlots = true;
        foreach (var name in new[] { "spriteSheets", "spriteSheetsByName" })
        {
            var field = typeof(BaseEngine).GetField(name, Hidden)!;
            field.SetValue(engine, field.GetValue(host));
        }
        var actions = typeof(BaseEngine).GetField("precacheActions", Hidden)!;
        var precache = (System.Collections.IDictionary)actions.GetValue(engine)!;
        foreach (System.Collections.DictionaryEntry a in (System.Collections.IDictionary)actions.GetValue(host)!)
            precache[a.Key] = a.Value;
        var world = (World)Activator.CreateInstance(typeof(World), Hidden, null, [4, 28], null)!;
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, world);
        Call("Floor");
        Call("SetSlidamePackage", 0, 21);
        for (int i = 1; i <= 5; i++)
            world.ForegroundLayout.GetMapByID(i).CollisionData = CollisionData.SOLID;
        var body = (Slidame)Call("SpawnSlidame", (ushort)0, new Vector(6528, 688))!;
        LadderGapPhysicsTests.Probe player = engine.Entities.Create<LadderGapPhysicsTests.Probe>(new { Origin = new Vector(6455, 688) });
        var api = player.GetType();
        api.GetMethod("Prepare", Hidden)!.Invoke(player, [PlayerPhysicsProfile.MegaManX2]);
        Call("Set", "player", engine.Entities.GetReferenceTo((Player)player));
        player.Origin = (6455, 688);
        typeof(Player).GetProperty("NoClip")!.SetValue(player, true);
        engine.Camera.LeftTop = (6400, 560);
        world.ForegroundLayout.AddMap((6432, 400), CollisionData.SOLID);
        world.ForegroundLayout.AddMap((6608, 400), CollisionData.SOLID);
        for (int y = 528; y <= 560; y += 16)
            world.ForegroundLayout.AddMap((6608, y), CollisionData.SOLID);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int t = 0; t < hit; t++)
        {
            clock.SetValue(engine, (long)t + 51);
            Call("AdvanceSlidameEncounter", body);
        }
        clock.SetValue(engine, (long)hit + 51);
        var fields = engine.Entities.Where(f => f.GetType().Name == "SlidameField" && f.Origin.Y.Floor() == 551)
            .OrderBy(f => f.Origin.X.RawValue).ToArray();
        Assert.Equal(2, fields.Length);
        int fx = fields[right].Origin.X.Floor();
        int x = fx + delta * (1 - 2 * right);
        typeof(Player).GetProperty("NoClip")!.SetValue(player, false);
        api.GetMethod("ClearFloorContact", Hidden)!.Invoke(player, null);
        api.GetMethod("Fall", Hidden)!.Invoke(player, null);
        player.Origin = (x, 551);
        player.Velocity = Vector.NULL_VECTOR;
        player.Direction = right == 0 ? Direction.LEFT : Direction.RIGHT;
        var refresh = typeof(Player).GetMethod("RefreshSolidContacts", Hidden)!;
        var tick = api.GetMethod("Tick", Hidden)!;
        Assert.True(player.CheckCollisionWithWorld && player.CheckCollisionWithSolidSprites);
        refresh.Invoke(player, null);
        tick.Invoke(player, [Keys.NONE, true]);
        int beforeX = player.Origin.X.Floor();
        int beforeY = player.Origin.Y.Floor();
        Call("AdvanceSlidameEncounter", body);
        clock.SetValue(engine, (long)hit + 52);
        refresh.Invoke(player, null);
        int mask = 0;
        for (int y = 528; y <= 560; y += 16)
        {
            int row = 0;
            for (int col = 0; col <= 10; col++)
            {
                var material = world.ForegroundLayout.GetMapFrom((6448 + col * 16, y))?.CollisionData ?? CollisionData.NONE;
                Assert.True(material is CollisionData.NONE or CollisionData.SOLID);
                if (material == CollisionData.SOLID)
                    row |= 1 << col;
            }
            if (y != 528)
                Assert.Equal(mask, row);
            mask = row;
        }
        int px = player.Origin.X.Floor();
        int py = player.Origin.Y.Floor();
        tick.Invoke(player, [Keys.JUMP, true]);
        int[] sample = [hit, right, delta, fx, x, beforeX, beforeY, px, py, mask, player.WallJumping ? 1 : 0];
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"slidame-kick-{hit}-{right}-{delta}.json"),
            JsonSerializer.Serialize(new[] { sample }));
    }
}
"""


def native():
    samples = cpu.kick_samples(asm.load_game("X2"))
    return {case: samples[key] for case, key in TRIALS.items()}


def _check(key, rows):
    visit, side, delta = TRIALS[key]
    row, = visits.require_visits(rows, 1, len(FIELDS), first=visit)
    if (row[1:3] != [side, delta] or row[4] != row[3] + delta*(1-2*side)
            or any(x not in range(65536) for x in row[3:9])
            or row[9] not in range(2048) or row[10] not in (0, 1)):
        raise ValueError(f"Invalid contact sample in {key}")
    return row


def analyze(samples, measured):
    if any(set(data) != set(CASES) for data in (samples, measured)):
        raise ValueError("Incomplete Slidame kick scenarios")
    report = {}
    for key in CASES:
        cpu_row, managed = _check(key, samples[key]), _check(key, measured[key])
        differences = [k for k, a, b in zip(FIELDS, cpu_row, managed, strict=True) if a != b]
        report[key] = dict(cpu=dict(zip(FIELDS, cpu_row, strict=True)), managed=dict(zip(FIELDS, managed, strict=True)),
                           differences=differences)
    return report


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    changed = sum("kick" in r["differences"] for r in report.values())
    other = sum("beforeY" in r["differences"] for r in report.values())
    table = []
    for t in cpu.TIMES:
        for side in (0, 1):
            keys = [key for key, pair in TRIALS.items() if pair[:2] == (t, side)]
            left = [samples[k][0] for k in keys]
            right = [measured[k][0] for k in keys]
            words = ("no", "yes")
            kicks = [f"{words[a[10]]} / {words[b[10]]}" for a, b in zip(left, right, strict=True)]
            table.append(f"| {t} | {'right' if side else 'left'} | {left[0][3]} | "
                         f"{left[0][9]:03X} / {right[0][9]:03X} | " + " | ".join(kicks) + " |")
    marks = "\n".join(table)
    text = f"""# X2 Slidame and the next wall jump

The player starts falling at Y=551 on the inward side of an active middle field. Jump is pressed
one logic update later. Admission differs in {changed} of {len(CASES)} cases. The paired entries give
CPU / managed. Distance is from the moving field center in whole pixels before correction.
The [individual observations](comparison.json) include positions before and after each field scan.

| Contact visit | Field | Center X | Solid mask | 12 pixels | 17 pixels | 18 pixels |
|---:|---|---:|---|---|---|---|
{marks}

## Why the spacing matters

At 12 pixels the [field](../native-code/x2/x2-pool-f59a-03.md) moves the player four pixels.
At 17 pixels the inclusive overlap has depth one and no displacement is necessary. Both positions
still overlap on the second pass, [the contact publisher](../native-code/x2/x2-service-08d651.md).
The left field gives $0A04=$C2 and the right gives $81. At 18 pixels there is no contact.

The next player update merges the byte into +$5E and reads +$2C on fresh Jump in the falling action.
$08:98F9 reaches $08:BA47 directly and requests action $10. The clear at $08:9493 follows that decision.
$00:CEA8 clears the byte again before the field scan can renew it. Holding Jump without a new edge
does not enter this path.

Removing just the two high bits at the update boundary lets the CPU use the regular terrain test.
This control still jumps after visits 181 and 213. After 196 and 232 it stays in action $08.
In those latter cases the fields have advanced beyond the last column of solid cells. At distance
17 the only difference needed to distinguish the routes is the published contact, even when
the player does not move on impact.

## Managed control and limits

The fixture runs the Slidame controller, the real field resolver, Player.RefreshSolidContacts
and LadderGapPhysicsTests.Probe.Tick with the X2 physics profile and both world and sprite collisions
enabled. SlidameField.Step applies the displacement and accumulates directions for the crush check.
The field has no IPlayerSolidContactSource implementation to supply a wall for the next jump.
Player.GetWallJumpDir can still find solid tiles at the shorter spacings. A useful regression is to
preserve field contacts through the next player update, probe both sides and check that an 18-pixel
separation still requires the normal terrain route.

The Intro placement is (6528,688), with camera (6400,560) and initial player marker (6455,688).
Visit zero is admission with clock low byte 51. Both sides follow the encounter through placement
of the moving fields. Each case then places an airborne player with zero speed, runs a neutral
update with the fields and requests Jump on the next one. The CPU runs $00:CE73 twice. The managed
fixture supplies an imported-package identifier, terrain stops, a fixed outside column and the
field maps with material $3B. Three rows at Y=528,544,560 have equal collision masks. Bit zero
represents X=6448 and bit ten X=6608. The tests compare these masks after terrain replacement.

The managed player already differs by one vertical pixel before the field update in {other} cases.
These have 12-pixel starts near a solid column. The raw comparison retains this positional difference
separately from the jump decision. The setup tests controlled entry and immediate jump admission,
leaving natural approach, subsequent jump motion and visual timing open.

Use `python -B tools/parity/native_slidame_kick.py` with the pinned X2 USA image. Add
`--compare-managed` to run the temporary assembly. The fresh, held and cleared-contact controls
are in `tools/parity/test_x2_slidame_kick.py`.
"""
    return visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
