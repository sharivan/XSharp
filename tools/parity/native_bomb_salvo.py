"""Compare Bomb Been requests with vacancy and subpixel reuse in the original projectile pool."""
import sys

import annotated_routines as asm
import native_checkpoints as checkpoints
import native_visit_reports as visits
import test_x1_carrier_readers as salvo


DEST = asm.ROOT / "docs/parity/native-bomb-salvo"
FILES = (
    "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/World/World.cs", "XSharp/Engine/X1TransferTiming.cs",
    "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/Entities/Sprite.cs", "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.cs", "XSharp/Engine/Entities/Camera.cs",
    "XSharp/Engine/PlayerProfiles.cs", "XSharp/Engine/Players/PlayerProfile.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs", "XSharp/Engine/Entities/Enemies/BombBeen/BombBeen.cs",
    "XSharp/Engine/Entities/Enemies/BombBeen/BombBeenBomb.cs",
    "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs", "XSharpShared/Engine/Parity/SnesObjectSlotPool.cs",
    "XSharpShared/Engine/Enemies/X1/X1EnemyTerrain.cs", "XSharpShared/Engine/Consts.cs",
    "XSharpShared/Math/Fixed/Geometry/Box.cs",
    "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/NativeEventActivationTests.cs",
    "XSharp.Tests/ImportedFacingTests.cs", "XSharp.Tests/BombBeenCarrierTests.cs", "XSharp.Tests/BombBeenBombTests.cs",
    "tools/parity/native_probe.py", "tools/parity/native_placements.py", "tools/parity/annotated_routines.py",
    "tools/parity/native_checkpoints.py", "tools/parity/native_camera_preload.py", "tools/parity/native_layouts.py", "tools/parity/native_object_programs.py",
    "tools/parity/test_x1_stage_admission.py", "tools/parity/native_x1_stage_composition.py",
    "tools/parity/test_x1_bank81_effects.py", "tools/parity/test_x1_bank81_successors.py",
    "tools/parity/test_x1_bee_capacity.py", "tools/parity/test_x1_carrier_readers.py", "tools/parity/native_bomb_salvo.py",
)
TOPS = (240, 255, 256, 267, 278, 279, 290, 291)
CASES = tuple(f"bomb_{top}" for top in TOPS) + ("bomb_256_clean", "bomb_279_early")
CS_NAME = "BombSalvoResearch.cs"
FILTER = "FullyQualifiedName~ResearchBombSalvo"
COLUMNS = ("age", "ordinal", "slot", "phase", "x", "y", "vx", "vy", "heldSlot")


FIXTURE = r"""using System.Reflection;
using System.Text.Json;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.BombBeen;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class BombSalvoResearch
{
    const BindingFlags Local = BindingFlags.NonPublic | BindingFlags.Instance;
    static readonly Type Host = typeof(CommonEnemyIntegrationTests);
    static T Field<T>(string name) =>
        (T)typeof(BaseEngine).GetField(name, Local)!.GetValue(BaseEngine.Engine)!;

    [Theory]
    [InlineData(256, false, false)]
    [InlineData(256, true, false)]
    [InlineData(240, false, false)]
    [InlineData(255, false, false)]
    [InlineData(267, false, false)]
    [InlineData(278, false, false)]
    [InlineData(279, false, false)]
    [InlineData(279, false, true)]
    [InlineData(290, false, false)]
    [InlineData(291, false, false)]
    public void ResearchBombSalvo(int top, bool clear, bool early)
    {
        using var host = new CommonEnemyIntegrationTests();
        var engine = BaseEngine.Engine;
        typeof(BaseEngine).GetField("playerProfile", Local)!.SetValue(engine, PlayerProfile.X1);
        Assert.Equal(OriginalGame.X1, engine.CurrentGame);
        var world = (World)Activator.CreateInstance(typeof(World), Local, null, [4, 32], null)!;
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, world);
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns<int>(id => new Mock<Scene>(id).Object);
        Host.GetMethod("PrepareEventSpawning", Local)!.Invoke(host, null);
        Host.GetMethod("PrepareEnemyExplosion", Local)!.Invoke(host, null);
        var player = (Player)Host.GetMethod("Target", Local)!.Invoke(host, null)!;
        engine.UseOriginalObjectSlots = true;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.Camera.NoConstraints = true;
        void SetCamera(int y)
        {
            engine.Camera.SetOrigin(4064, y + 128, false);
            Assert.Equal(3936, engine.Camera.Left.Floor());
            Assert.Equal(y, engine.Camera.Top.Floor());
            Assert.Equal(256, engine.Camera.Width.Floor());
            Assert.Equal(224, engine.Camera.Height.Floor());
            Assert.Equal(y + 288, engine.Camera.LiveBoundingBox.Bottom.Floor());
        }
        SetCamera(256);
        player.Origin = (4064, 399);
        // Collision only. The native probe independently checks every cell in
        // this window against the approved stage-zero foreground.
        for (int x = 3984; x <= 4080; x += 16)
            for (int y = 288; y <= 560; y += 16)
                if (x == 3984 && y >= 368 && y <= 400 || x >= 4064 && y >= 368 && y <= 496)
                    world.ForegroundLayout.AddMap((x, y), (CollisionData)(y == 368 ? 0x34 : 0x3B));
        void Fake(Type type, string sheet, string animation, int count) =>
            Host.GetMethod("PrepareFacingSprite", Local)!.MakeGenericMethod(type)
                .Invoke(host, [sheet, animation, count]);
        Fake(typeof(BombBeenBomb), "EmptyBomb", "Guard", 1);
        Fake(typeof(BombBeen), "BombBeen", "Flying", 3);
        var sheet = Field<List<SpriteSheet>>("spriteSheets").Last();
        foreach (var (name, count) in new[] { ("DroppingBombs", 21), ("PostDroppingBombs", 9),
                                              ("BombDropped", 1), ("BombPlanted", 32),
                                              ("BombIdle", 1), ("BombAboutToExplode", 34) })
        {
            var sequence = sheet.AddFrameSquence(name);
            for (int i = 0; i < count; i++)
                sequence.AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        }
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        BombBeen bee = engine.Entities.Create<BombBeen>();
        bee.SpawnOnCameraColumn = true;
        bee.Spawn();
        Host.GetMethod("FinishSpawn", Local)!.Invoke(host, [bee]);
        bee.Origin = (4192, 286);
        bee.Direction = Direction.LEFT;
        var bombs = new List<BombBeenBomb>();
        var rows = new List<int[]>();
        for (int visit = 0; visit <= 294; visit++)
        {
            if (visit == 182)
                SetCamera(top);
            foreach (var shot in bombs)
                if (shot.Spawning)
                    Host.GetMethod("FinishSpawn", Local)!.Invoke(host, [shot]);
            void Release()
            {
                foreach (var shot in bombs)
                    if (shot.Alive && shot.MarkedToRemove)
                        Host.GetMethod("FinishRemoval", Local)!.Invoke(host, [shot]);
            }
            // In one diagnostic only, retire the second projectile before
            // asking the enemy to reserve the next slot. There is no manual
            // release. Its own DoPhysics and Death event must free the slot.
            if (early && visit == 187)
            {
                var outgoing = bombs[1];
                Assert.True(outgoing.Alive && !outgoing.MarkedToRemove);
                Assert.True(pool.TryGetOwnedSlot(outgoing.Index, out _));
                foreach (var step in new[] { "PreThink", "DoFrame", "PostThink" })
                    typeof(Entity).GetMethod(step, Local)!.Invoke(outgoing, null);
                Assert.True(outgoing.MarkedToRemove);
                Assert.False(pool.TryGetOwnedSlot(outgoing.Index, out _));
            }
            // A focused controller pass. The ordinary removal cut follows
            // DoFrame and precedes PostThink, as in FinishGameplayUpdate.
            var actors = bombs.Where(b => b.Alive && !b.MarkedToRemove).Cast<Entity>().Prepend(bee).ToArray();
            foreach (var method in new[] { "PreThink", "DoFrame", "PostThink" })
            {
                foreach (var actor in actors)
                    if (actor.Alive && !actor.MarkedToRemove)
                        typeof(Entity).GetMethod(method, Local)!.Invoke(actor, null);
                if (method == "DoFrame")
                    Release();
            }
            foreach (var shot in engine.Entities.OfType<BombBeenBomb>())
                if (!bombs.Any(existing => ReferenceEquals(shot, existing)))
                {
                    bombs.Add(shot);
                    if (clear && bombs.Count == 3)
                        shot.Origin = shot.Origin.RoundToFloor();
                }
            Assert.True(bee.Alive && !bee.MarkedToRemove);
            rows.Add([visit, -1, 0, bee.OriginalPhase,
                bee.Origin.X.RawValue >> 8, bee.Origin.Y.RawValue >> 8,
                bee.Velocity.X.RawValue >> 8, bee.Velocity.Y.RawValue >> 8, 0]);
            for (int i = 0; i < 3; i++)
            {
                var shot = i < bombs.Count ? bombs[i] : null;
                int owner = shot != null && shot.Alive && pool.TryGetOwnedSlot(shot.Index, out var occupied)
                    ? occupied.Address : 0;
                if (shot == null || !(shot.Spawning || shot.Alive) || shot.MarkedToRemove)
                    rows.Add([visit, i, 0, -1, 0, 0, 0, 0, owner]);
                else
                {
                    Assert.True(pool.TryGetOwnedSlot(shot.Index, out var slot));
                    rows.Add([visit, i, slot.Address, shot.OriginalPhase,
                        shot.Origin.X.RawValue >> 8, shot.Origin.Y.RawValue >> 8,
                        shot.Velocity.X.RawValue >> 8, shot.Velocity.Y.RawValue >> 8, slot.Address]);
                }
            }
        }
        Assert.Equal(3, bombs.Count);
        string suffix = $"bomb_{top}" + (clear ? "_clean" : early ? "_early" : "");
        File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
            suffix + ".json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    """Share the first 182 samples. Each camera trial gets an independent WRAM copy."""
    image = asm.load_game("X1")
    points, _ = checkpoints.resolve(image, checkpoints.LAYOUTS["X1"])
    limits = [(row["index"], row["address"], row["camera"][1], *row["limits"][2:])
              for row in points if row["stage"] == 0 and row["index"] <= 2]
    if limits != [(0, 0x86A7F2, 256, 256, 256), (1, 0x86A80F, 256, 256, 256),
                  (2, 0x86A82C, 256, 256, 256)]:
        raise ValueError("Changed highway camera constraints")
    initial = salvo._prefix(image)
    rows = {f"bomb_{top}": salvo._finish(initial, top=top)[0] for top in TOPS}
    rows["bomb_256_clean"] = salvo._finish(initial, clear=True)[0]
    # The early-removal diagnostic reorders only the managed steps.
    rows["bomb_279_early"] = rows["bomb_279"]
    return rows


def _check(rows):
    if len(rows) != 4*295:
        raise ValueError("Expected four rows per visit from zero through 294")
    for i, row in enumerate(rows):
        if (len(row) != len(COLUMNS) or any(type(v) is not int for v in row)
                or row[:2] != [i//4, i%4 - 1]):
            raise ValueError("Malformed or reordered sample")
        _, ordinal, slot, phase, x, y, vx, vy, held = row
        if slot not in (0, 0x1428, 0x1468, 0x14A8) or held not in (0, 0x1428, 0x1468, 0x14A8):
            raise ValueError("Unexpected child address")
        if ordinal == -1:
            if slot or held or phase not in (2, 4, 6, 8, 10):
                raise ValueError("Invalid body record")
        elif phase == -1:
            if any((slot, x, y, vx, vy)):
                raise ValueError("Absent child has active motion or address")
        elif phase not in (0, 2, 4, 6, 8) or slot == 0 or slot != held:
            raise ValueError("Unreserved projectile")
    for i in range(0, len(rows), 4):
        slots = [r[-1] for r in rows[i:i+4] if r[-1]]
        if len(set(slots)) != len(slots):
            raise ValueError("Two children hold the same address")


def _cuts(rows):
    second = rows[2::4]
    third = rows[3::4]
    return dict(secondExit=next((r[0] for r in second[140:] if r[3] < 0), None),
                thirdRequest=third[187], thirdFirstVisit=third[188],
                wall=next((r for r in third if r[3] == 6), []), thirdEnd=third[-1])


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Unexpected bomb comparison scenarios")
    report = {}
    for case in CASES:
        left, right = samples[case], observations[case]
        _check(left)
        _check(right)
        changed = [(a, b) for a, b in zip(left, right) if a != b]
        report[case] = dict(
            native=_cuts(left), managed=_cuts(right),
            differentRows=len(changed), changedOrdinals=sorted({a[1] for a, _ in changed}),
            firstDifference=changed[0][0][0] if changed else None,
            lastDifference=changed[-1][0][0] if changed else None,
            fields={name: sum(a[i] != b[i] for a, b in changed) for i, name in enumerate(COLUMNS[2:], 2)})
    return report


def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    lines = [
        "# X1 Bomb Been projectile reuse", "",
        "The first stage $00 Bomb Been record is row 57 at $85:84A0. Its right-edge scan claims $0E68 at "
        "(4192,286). The fixed reference camera starts at (3936,256) with a 256 by 224 viewport. "
        "The player stays at (4064,399). Each trial isolates this marker and initializes an empty "
        "eight-slot projectile pool. The original foreground is loaded for the ROM. A collision-only "
        "world in XSharp reproduces the nonzero cells in the checked window X=3984..4095 and Y=288..607.", "",
        "Age 0 ends at the initial $82:9F4B setup. The probe runs $80:D24D up to $80:D2AD on each later "
        "visit with fixed camera and no player step. Clock $0B9C advances once per visit and the seed is "
        "$1234. The controller first pauses at age 90. The three requests at 115, 139 and 187 precede "
        "their initialization visits by one. The first child reaches the floor at 138 and detonates "
        "at 218. The third reaches the wall at 214 and enters its blast at 294.", "",
        "## Matched and changed rows", "",
        "The reviewed stage $00 checkpoint records 0, 1 and 2 at $86:A7F2, $86:A80F and $86:A82C "
        "all set initial, minimum and maximum camera top to 256. The shifted cases deliberately "
        "override those limits at age 182 to test the order of slot operations. The table reports the "
        "first absent sample of the second bomb and the third bomb's request address. The clean control "
        "zeros only the new child's subpixel fractions. The early control advances the outgoing bomb "
        "before the managed carrier on visit 187. The native dispatch order stays fixed.", "",
        "| Trial | Exit ROM | Exit XSharp | Third ROM | Third XSharp | Differing rows of 1180 | First age | Last age |",
        "|---|---:|---:|---:|---:|---:|---:|---:|",
    ]
    for name, result in report.items():
        a, b = result["native"], result["managed"]
        first, last = result["firstDifference"], result["lastDifference"]
        lines.append(f"| {name} | {a['secondExit']} | {b['secondExit']} | "
                     f"${a['thirdRequest'][2]:04X} | ${b['thirdRequest'][2]:04X} | "
                     f"{result['differentRows']} | {first if first is not None else '—'} | "
                     f"{last if last is not None else '—'} |")
    lines += [
        "", "## What changes the reservation", "",
        "On the fixed trace the second bomb retires at age 185. $82:83A3 clears occupancy but leaves "
        "+$04=$80, +$07=$C0 and both velocities. $82:A056 and $82:A05F copy only integer coordinates. "
        "The pending third bomb inherits (4079.5,296.75) and velocity (−384,2880), then selects "
        "(−768,0) on its first dispatch. The clean control changes the wall contact center from "
        "(4004.5,384.5) to (4004,383.75) without changing its visit.", "",
        "The second bomb reaches Y=566.25 on visit 186 and Y=578 on 187 when retained. "
        "The native live-area condition on integer Y excludes the bottom at camera top + 288. "
        "A constant top in 279..290 therefore makes vacancy coincide with the third request. "
        "Both endpoints and the two adjacent outside values are tested. $80:D257 runs the projectile "
        "pass before the enemy pass at $80:D271. The released $1468 contributes half a pixel in X "
        "and zero in Y. The born slot retains (−384,3008) until the next visit.", "",
        "The default managed trial steps PreThink and DoFrame for all actors, completes ordinary "
        "removals and calls PostThink. BombBeen.DropBomb reserves during the body step. "
        "BombBeenBomb.AdvanceFlight retires in Sprite.OnPostThink and Kill invokes the DeathEvent "
        "handler on SnesObjectPoolController. If $1468 is held at reservation, $14A8 is next. The "
        "early control checks the release through that event without editing the pool. A scheduling "
        "comparison should retain the ordinary success and the later vacancy at top 291.", "",
        "## Limits and reproduction", "",
        "These are isolated controller steps with inert animation sequences and no renderer. The "
        "marker, foreground and dispatch come from the reviewed game. Fixed player and camera inputs "
        "are supplied. The shifted camera values exceed the checkpoint constraints. Other objects, "
        "whole-engine ordering, presentation and live damage remain unmeasured. The child pool, "
        "map and timing apply to X1. They give no equivalent behavior claim for X2 or X3.", "",
        "`native.csv` has a header. `managed.csv` uses the same column order without one. The "
        "ordinal is −1 for the carrier and 0..2 for children. An absent child has phase −1 and "
        "a pending child has phase 0. Addresses and phases are decimal. Positions and signed velocities "
        "use 1/256 pixel, with right and down positive. heldSlot tracks ownership independently at "
        "retirement. `comparison.json` records the input hashes, per-field counts and selected samples.", "",
        "Use the approved `XSHARP_TEST_ROM_X1` image for native replay. A fresh managed run needs .NET 9.", "",
        "```sh",
        "python -B tools/parity/native_bomb_salvo.py",
        "python -B tools/parity/native_bomb_salvo.py --compare-managed",
        "python -B -m unittest discover -s tools/parity -p test_native_bomb_salvo.py",
        "```", "",
    ]
    docs = visits.pack(["X1"], FILES, CASES, observations, report, "\n".join(lines), hashes)
    docs["native.csv"] = visits.table(["case", *COLUMNS],
                                      ([name, *row] for name in CASES for row in samples[name]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
