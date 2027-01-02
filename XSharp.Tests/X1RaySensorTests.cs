using System.Security.Cryptography;
using System.Text.Json;
using Moq;
using Moq.Protected;
using XSharp.Enemies.Common;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Hoganmer;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Sound;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void RaySensorsPrepareAllDynamicallyAllocatedActorTypes()
    {
        var field = EntityAssetDependencies.For(typeof(RayField));
        Assert.Contains(typeof(RayFieldBeam), field);
        Assert.Contains(typeof(Hoganmer), field);
        Assert.Contains(typeof(RayTrapLaser), EntityAssetDependencies.For(typeof(RayTrap)));
    }

    [Theory]
    [InlineData(typeof(RayField), 760, 190, "3E4A77107C19415BD160DF9F477E71FDAC31B9B7695E5CD67533FB86FFD2FE9B")]
    [InlineData(typeof(RayTrap), 192, 72, "009325F06213F7E119E8B3D8211F3C430136F47AD839E48D4D68F672413C77AE")]
    public void RaySensorAtlasesUseTheTransferredTiles(Type type, int width, int height, string expected)
    {
        var mock = Mock.Get(engine);
        var textures = new List<LevelReaderTests.MemoryTexture>();
        Set("precachedPalettes", new List<Palette>());
        LevelReaderTests.PrepareMemoryGraphics(mock, textures);
        mock.Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<bool>(), ItExpr.IsAny<bool>())
            .Returns(() => new MemorySheet());
        using var image = new LevelReaderTests.MemoryTexture(width, height, Format.A8R8G8B8);
        mock.Setup(e => e.CreateImageTextureFromStream(It.IsAny<Stream>(), true)).Returns((Stream input, bool _) =>
        {
            var rgba = RgbSheetReader.ReadRgba(input, width, height);
            for (int y = 0; y < height; y++)
                Buffer.BlockCopy(rgba, y * width * 4, image.Bytes, y * image.Pitch, width * 4);
            return image;
        });
        try
        {
            var definition = type == typeof(RayField) ? RayField.Data : RayTrap.Data;
            EnemyDefinition.Precache(definition);
            using var sheet = engine.GetSpriteSheetByName(definition.Key);
            Assert.Equal(definition.Art.Frames.Length, sheet.GetFrameSequence("Original").Count);
            var palette = definition.Art.Palette;
            var colors = palette.Select(c => new Color(c[0], c[1], c[2], c[3])).ToArray();
            colors[0] = Color.Transparent;
            Assert.Equal(colors, Enumerable.Range(0, 16).Select(engine.GetPaletteByName(definition.Key).GetColor));
            // Original assembled palette indices, left-facing and row-major.
            // $86:F1B7 maps resource $67 in two spans and $68 in one.
            var indices = new List<byte>();
            foreach (var frame in definition.Art.Frames)
                for (int y = frame.Top; y < frame.Top + frame.Height; y++)
                    for (int x = frame.Left; x < frame.Left + frame.Width; x++)
                    {
                        int p = image.Pitch * y + 4 * x;
                        var pixel = image.Bytes.AsSpan(p, 4);
                        int index = pixel[3] == 0 ? 0 : Array.IndexOf(colors, new Color(pixel[0], pixel[1], pixel[2], pixel[3]));
                        indices.Add(checked((byte)index));
                    }
            Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(indices.ToArray())));
        }
        finally
        {
            foreach (var texture in textures) texture.Dispose();
        }
    }

    [Theory]
    [InlineData(1, 1, 0)]
    [InlineData(1, -1, 0)]
    [InlineData(0x12, 0, 1)]
    [InlineData(0x12, 0, -1)]
    [InlineData(4, 1, 0)]
    [InlineData(4, 0, 1)]
    public void RaySensorUsesInclusiveIntegerEdges(int subtype, int dx, int dy)
    {
        var field = SpawnReviewedRayField(subtype);
        if (field.DelayedCharge) TickRayFieldActor(field, 19);
        var beam = StartRayFieldBeam(field);
        var player = Target();
        player.Origin = beam.Origin;
        TickRayFieldActor(beam, 8);
        var box = player.Hitbox;
        // Test the short axis. For a cross, move away from the other strip.
        var target = beam.Origin + (dx * (3 + box.Width.Floor() / 2), dy * (3 + box.Height.Floor() / 2)) +
            (dy * 27, dx * 27);
        player.Origin += target - box.Center + (dx, dy);
        TickRayFieldActor(beam, 1);
        Assert.False(beam.MarkedToRemove);
        player.Origin += (-dx + 0.875, -dy + 0.875);
        TickRayFieldActor(beam, 1);
        Assert.True(beam.MarkedToRemove);
        Assert.Equal(32, player.Health.Floor());
    }

    [Fact]
    public void RaySensorTogglesBeforeARejectedEnemySlotRequest()
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        var field = SpawnReviewedRayField(8);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15).Pool;
        for (int i = 0; i < 15; i++)
            Assert.True(pool.TryAllocate(1000 + i, out _));
        TickRayFieldActor(field, 33);
        Assert.Empty(engine.Entities.OfType<RayFieldBeam>());
        pool.Release(1006, (44.75, 54.125));
        TickRayFieldActor(field, 83);
        var beam = Assert.Single(engine.Entities.OfType<RayFieldBeam>());
        Assert.True(pool.TryGetOwnedSlot(beam.Index, out var slot));
        Assert.Equal(0x0FE8, slot.Address);
        Assert.Equal(field.Origin + (0.75, 0.125), beam.Origin);
        Assert.Equal(1, beam.Kind);
        beam.Kill();
        Assert.Equal(1, pool.FreeCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RaySensorBroadcastAndTrapRetryUseSeparateEnemyAndProjectilePools(bool special)
    {
        PrepareEventSpawning();
        Floor();
        engine.UseOriginalObjectSlots = true;
        PrepareFacingSprite<Hoganmer>("Hoganmer", "Idle", 1);
        foreach (string name in new[] { "Attacking", "PostAttacking" })
            engine.GetSpriteSheetByName("Hoganmer").AddFrameSquence(name)
                .AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var field = SpawnReviewedRayField(special ? 0x21 : 1);
        var beam = StartRayFieldBeam(field);
        Prepare(typeof(RayTrap));
        var trap = (RayTrap)Spawn(typeof(RayTrap));
        Assert.True(trap.ReflectShots);
        Assert.True(field.IgnoreShots);
        Assert.True(beam.IgnoreShots);
        var shot = new Mock<Weapon>();
        shot.Object.Alive = true;
        shot.Object.Hurt(field, 1);
        shot.Object.Hurt(beam, 1);
        shot.Verify(w => w.Reflect(), Times.Never);
        Assert.True(shot.Object.Alive && !shot.Object.MarkedToRemove);
        var hp = trap.Health;
        shot.Object.Hurt(trap, 1);
        shot.Verify(w => w.Reflect(), Times.Once);
        Assert.Equal(hp, trap.Health);
        trap.Origin = (160.25, 100.75);
        var player = Target();
        player.Origin = field.Origin;
        var projectiles = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        for (int i = 0; i < 8; i++)
            Assert.True(projectiles.TryAllocate(1000 + i, out _));
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        TickRayFieldActor(beam, 9);
        Assert.True(beam.MarkedToRemove);
        TickRayFieldActor(trap, 34);
        Assert.Empty(requests);
        Assert.Empty(engine.Entities.OfType<RayTrapLaser>());
        projectiles.Release(1002, (20.5, 25.875));
        TickRayFieldActor(trap, 33);
        Assert.Empty(engine.Entities.OfType<RayTrapLaser>());
        TickRayFieldActor(trap, 1);
        if (special)
        {
            Assert.Empty(engine.Entities.OfType<RayTrapLaser>());
            var specialActor = Assert.Single(engine.Entities.OfType<Hoganmer>());
            Assert.Equal(field.Origin + (48, -64), specialActor.Origin);
            Assert.True(specialActor.Spawning);
            field.Trip();
            Assert.Single(engine.Entities.OfType<Hoganmer>());
            Assert.Empty(requests);
        }
        else
        {
            Assert.Empty(engine.Entities.OfType<Hoganmer>());
            var laser = Assert.Single(engine.Entities.OfType<RayTrapLaser>());
            Assert.Equal(0x55, Assert.Single(requests).Command);
            Assert.True(projectiles.TryGetOwnedSlot(laser.Index, out var slot));
            Assert.Equal(0x14A8, slot.Address);
            Assert.Equal(new Vector(160.5, 100.875), laser.Origin);
            laser.Kill();
            Assert.True(projectiles.HasFree);
        }
    }

    [Theory]
    [InlineData(-32, 1, true)]
    [InlineData(-33, 1, false)]
    [InlineData(287, 1, true)]
    [InlineData(288, 1, false)]
    [InlineData(50, -16, true)]
    [InlineData(50, -17, false)]
    [InlineData(50, 239, true)]
    [InlineData(50, 240, false)]
    public void RayTrapUsesThePostMovementViewForFlight(int x, int y, bool survives)
    {
        Prepare(typeof(RayTrap));
        Floor();
        var origin = engine.WorldCameraLeftTop;
        var shot = engine.Entities.Create<RayTrapLaser>().Target;
        shot.Kind = 6;
        shot.Facing = x < 0 ? Direction.LEFT : Direction.RIGHT;
        shot.LaunchVelocity = (x < 0 ? -16 : 16, 0);
        shot.Origin = origin + (x, y) - shot.LaunchVelocity;
        shot.Spawn();
        shot.NotifySpawn();
        shot.PostSpawn();
        TickRayFieldActor(shot, 1);
        Assert.Equal(origin + (x, y), shot.Origin);
        Assert.Equal(survives, !shot.MarkedToRemove);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RaySensorOriginalObjectPlacementRunsBothRegisteredActors(bool explicitGame)
    {
        PrepareEventSpawning();
        engine.Content.RegisterModule(new X1EnemiesModule());
        Prepare(typeof(RayField));
        Prepare(typeof(RayTrap));
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X1";
        var entities = fixture["entities/entities.json"].AsArray();
        foreach ((int id, int subtype) in new[] { (0x42, 0x12), (0x44, 0) })
        {
            var properties = JsonSerializer.SerializeToNode(new { id, subid = subtype, origin = new { x = 800, y = 640 } })!;
            if (explicitGame) properties["game"] = "X1";
            entities.Add(new System.Text.Json.Nodes.JsonObject { ["ClassName"] = "original_object", ["Properties"] = properties });
        }
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var create in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) create(engine);
        var field = Assert.Single(engine.Entities.OfType<RayField>());
        Assert.Equal(RayFieldPattern.Horizontal, field.Pattern);
        Assert.True(field.DelayedCharge);
        var trap = Assert.Single(engine.Entities.OfType<RayTrap>());
        Assert.True(field.SpawnOnNear && trap.SpawnOnNear);
        Assert.Equal(field.Origin, trap.Origin);
    }
}
