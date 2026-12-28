using System.Text.Json.Nodes;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)] // Penguin demo
    [InlineData(true)]  // X1 movie comparison
    public void PenguinCaveFirstBatFallsToOneNormalLemonAfterTheNearMiss(bool nativeSlots)
    {
        engine.PlayerProfile = PlayerProfile.X1Strict;
        engine.UseOriginalObjectSlots = nativeSlots;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)8);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.World))!.SetValue(engine, new World(8, 8));
        Set("partition", new Partition<Entity>(new Box(0, 0, 2048, 2048), 8, 8));
        PrepareEventSpawning();
        Prepare(typeof(BattonBone));
        PrepareBusterSheet();
        PrepareEnemyExplosion();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        engine.Content.RegisterModule(new X1EnemiesModule());
        var player = Target();
        player.Direction = Direction.RIGHT;
        player.Origin = (1504.78125, 1151.078125);

        // Isolate event 14 ($2D/$81) from the shipped demo and enter its camera column.
        var package = LevelPackage.Read(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Penguin.xlevel"));
        var home = new Vector(1637, 1104);
        var placement = Assert.Single(package.Entries["entities/entities.json"].EnumerateArray(),
            e => e.GetProperty("ClassName").GetString() == "original_object" &&
                 JsonLevelLoader.Position(e.GetProperty("Properties").GetProperty("origin")) == home);
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(JsonNode.Parse(placement.GetRawText()));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var apply in LevelEntityLoader.Prepare(LevelPackage.Read(archive)))
            apply(engine);
        var bat = Assert.Single(engine.Entities.OfType<BattonBone>());
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.SetOrigin(1375 + 128, 1024 + 128, false);
        scanner.OnCameraUpdated();
        Assert.False(bat.Spawning);
        engine.Camera.SetOrigin(1376 + 128, 1024 + 128, false);
        scanner.OnCameraUpdated();
        Assert.True(bat.Spawning);
        engine.spawnedEntities.Remove(bat);
        FinishSpawn(bat);
        Assert.Equal(nativeSlots ? 0x0E68 : 0, bat.CameraEventSlotAddress);
        Assert.True(bat.LimitVerticalPursuit && bat.OwnsWeaponCollisionPass);
        Assert.Equal((FixedSingle)2, bat.Health);

        // docs/parity/penguin-stage-cave/native/scene.bin.gz, local samples 187..205.
        // Supply the first aim target and let the controller unfold and dive on its own.
        engine.Camera.SetOrigin(1445 + 128, 1024 + 128, false);
        player.Origin = (1548.84375, 1140.078125);
        for (int i = 0; i < 48 && bat.Origin == home; i++)
            TickRecoveryActor(bat);
        Assert.Equal(new Vector(1636.10546875, 1104.4453125), bat.Origin);
        for (int frame = 188; frame <= 201; frame++)
            TickRecoveryActor(bat);

        // $87:A2B0 decrements a clock separate from the first aim.
        // The child is allocated from the small-effect pool on visit 8.
        var wing = Assert.Single(engine.Entities.OfType<BattonBoneTrail>());
        Assert.Equal(new Vector(1629, 1107), wing.Origin);
        Assert.Equal(0, wing.NativeSlot);

        // Start at the captured $1228 launch position, including its retained fraction.
        // The weapon and receiver supply their own damage, velocity and hitboxes.
        player.Origin = (1569.40625, 1101.41015625);
        var launch = new Vector(1594.75, 1093);
        var lemon = Assert.IsType<BusterLemon>(engine.ShootLemon(player, launch, false, 34).Target);
        engine.spawnedEntities.Remove(lemon);
        FinishSpawn(lemon);
        lemon.Origin = launch;
        var hits = new List<FixedSingle>();
        bat.TakeDamageEvent += (_, attacker, damage) =>
        {
            Assert.Same(lemon, attacker);
            hits.Add(damage);
        };
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        void Advance()
        {
            clock.SetValue(engine, engine.FrameCounter + 1);
            TickRecoveryActor(lemon);
            TickRecoveryActor(bat);
        }

        for (int frame = 202; frame <= 204; frame++)
            Advance();
        Assert.Equal(new Vector(1608.25, 1093), lemon.Origin);
        Assert.Equal(new Vector(1620.8984375, 1112.015625), bat.Origin);
        Assert.False(lemon.CanHit(bat)); // Integer X separation 12, combined half-width 11.
        Assert.Empty(hits);
        Assert.Equal((FixedSingle)2, bat.Health);
        Assert.Equal(LemonState.SHOOTING, lemon.State);

        // frames.csv, local 204. The game advances once before the actors.
        // The lethal contact then consumes a second draw from drop row 1.
        engine.RNG.UpdateSeed(19215);
        engine.RNG.NextValue();
        Advance();
        Assert.Equal(new Vector(1613.25, 1093), lemon.Origin);
        Assert.Equal(new Vector(1620.00390625, 1112.4609375), bat.Origin);
        Assert.Equal((FixedSingle)2, Assert.Single(hits));
        Assert.Equal(FixedSingle.ZERO, bat.Health);
        Assert.True(bat.MarkedToRemove);
        Assert.False(bat.KilledOnOffscreen);
        var second = Assert.Single(engine.Entities.OfType<BattonBoneTrail>(), effect => effect != wing);
        Assert.Equal(new Vector(1622, 1111), second.Origin);
        Assert.Equal(1, second.NativeSlot);
        Assert.False(wing.MarkedToRemove || second.MarkedToRemove);
        Assert.Equal(LemonState.EXPLODING, lemon.State);
        Assert.Equal((ushort)42389, engine.RNG.Value);
    }
}
