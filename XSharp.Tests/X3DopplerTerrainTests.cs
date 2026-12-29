using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X3DopplerTerrainTests
{
    [Theory]
    [InlineData(0x36)]
    [InlineData(0x38)]
    [InlineData(0x41)]
    public void DopplerOneTerrainHasItsOwnEnemyRecords(ushort selector)
    {
        var registry = new EnemyContentRegistry();
        registry.RegisterModule(new X3EnemiesModule());
        var actor = registry.GetDefaultActorType(OriginalGame.X3, selector);
        Assert.NotNull(actor);
        Assert.True(typeof(Enemy).IsAssignableFrom(actor));
    }

    [Fact]
    public void DopplerWallUsesOneCompleteVerticalStrip()
    {
        using var bank = typeof(DopplerWall).Assembly.GetManifestResourceStream("Objects/X3/DopplerWall.bin");
        Assert.NotNull(bank);
        using var reader = new BinaryReader(bank);
        var colors = NativeObjectArt.ReadColors(reader);
        var tiles = reader.ReadBytes(24 * 32);
        var pose = Assert.Single(NativeObjectArt.ReadGroup(reader, "Original", 1, tiles, colors, maxHeight: 128, maxWidth: 16).Frames);
        Assert.Equal((16, 128), (pose.Width, pose.Height));
        Assert.Contains(pose.Pixels, color => color != 0);
        Assert.Equal(bank.Length, bank.Position);
    }
}

public partial class CommonEnemyIntegrationTests
{
    private static readonly Lazy<XSharp.Engine.IO.LevelPackage> DopplerStage = new(() => PalettePackage("X3", 10));

    private T PlaceDoppler<T>(ushort selector, Vector origin, ushort subtype = 0) where T : DopplerTerrain
    {
        foreach (var t in new[] { typeof(T), typeof(X3MovieShake),
                     typeof(DopplerTerrain).GetNestedType("Room", BindingFlags.NonPublic)! })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[t.AssemblyQualifiedName!] = new(t) { Called = true };
        if (typeof(T) == typeof(DopplerWall))
        {
            PrepareFacingSprite<DopplerWall>(nameof(DopplerWall), "Original", 1);
            Get<Dictionary<string, int>>("precachedPalettesByName")[nameof(DopplerWall)] = 0;
        }
        var registry = new EnemyContentRegistry();
        registry.RegisterModule(new X3EnemiesModule());
        Assert.True(registry.TryCreate(OriginalGame.X3, selector, engine, subtype, origin, out var actor));
        var strip = Assert.IsType<T>(actor);
        Assert.Equal(selector != 0x36, strip.Respawnable);
        if (engine.UseOriginalObjectSlots)
        {
            Assert.True(CameraEventSpawner.TryReserveX3Enemy(strip));
            Assert.NotEqual(0, strip.CameraEventSlotAddress);
        }
        strip.Spawn();
        strip.NotifySpawn();
        strip.PostSpawn();
        return strip;
    }

    private static void VisitDoppler(DopplerTerrain actor, int count = 1)
    {
        while (count-- > 0)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    private void CheckDopplerMap(int x, int y, int map) =>
        Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", map),
            engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET));

    [Fact]
    public void X3DopplerSpikesTestIntegerDistanceBeforeShakingAndReplacingAllThreeRows()
    {
        EncounterTerrain(DopplerStage.Value, new Box(1120, 1760, 752, 160));
        var player = Target();
        int[] placements = [1184, 1312, 1376, 1504, 1560, 1608, 1752, 1800];
        int[] groups = [3, 3, 4, 3, 4, 5, 4, 3];
        for (ushort i = 0; i < placements.Length; i++)
        {
            int x = placements[i];
            bool narrow = i >= 4;
            int width = narrow ? 3 : 4;
            int[] maps = narrow
                ? [0x1A, 0x28, 0x1B, 0xDC, 0xAE, 0xDF, 0x38, 0x38, 0x38]
                : [0xCC, 0xCD, 0xCE, 0xCF, 0xDC, 0xDD, 0xDE, 0xDF, 0x38, 0x38, 0x38, 0x38];
            var body = PlaceDoppler<DopplerSpikeStrip>(0x36, (x + 0.5, 1808.75), i);
            player.Origin = (x - (narrow ? 50 : 64) + 0.75, 1880);
            VisitDoppler(body, 3);
            Assert.False(body.Visible);
            Assert.Equal(new Vector(x + 0.5, 1808.75), body.Origin);
            player.Origin += (1, 0);
            VisitDoppler(body);
            Assert.False(engine.X3HorizontalImpactActive);
            player.Origin -= (200, 0);
            for (int n = 1; n <= groups[i]; n++)
            {
                VisitDoppler(body, 7);
                Assert.True(engine.X3HorizontalImpactActive);
                Assert.Equal(new Vector(x + 0.5, 1808.75 + 16 * (n - 1)), body.Origin);
                VisitDoppler(body);
                Assert.Equal(new Vector(x + 0.5, 1808.75 + 16 * n), body.Origin);
                for (int k = 0; k < maps.Length; k++)
                    CheckDopplerMap(x - (narrow ? 16 : 24) + 16 * (k % width),
                        1776 + 16 * n + 16 * (k / width), maps[k]);
            }

            var shake = Assert.Single(engine.Entities.OfType<X3MovieShake>(), e => !e.MarkedToRemove);
            for (int n = 0; n < 14; n++) shake.AdvancePulse();
            Assert.True(engine.X3HorizontalImpactActive);
            VisitDoppler(body);
            Assert.False(body.MarkedToRemove);
            shake.AdvancePulse();
            Assert.False(engine.X3HorizontalImpactActive);
            VisitDoppler(body);
            Assert.True(body.MarkedToRemove);
            var done = PlaceDoppler<DopplerSpikeStrip>(0x36, (x, 1808), i);
            VisitDoppler(done, 2);
            Assert.True(done.MarkedToRemove);
        }
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(128, true)]
    [InlineData(255, false)]
    public void X3DopplerStripUsesTheRetainedHighByteOfItsOwnSlot(byte high, bool triggered)
    {
        EncounterTerrain(DopplerStage.Value, new Box(1120, 1760, 112, 160));
        var player = Target();
        player.Origin = (1120, 1912);
        EnableX3ProjectileSlots();
        var body = PlaceDoppler<DopplerSpikeStrip>(0x36, (1184, 1808));
        CameraEventSpawner.X3EnemySlots.Pool.WriteRetainedByte(body.Index, 0x3C, high);
        VisitDoppler(body, 3);
        Assert.Equal(triggered, engine.X3HorizontalImpactActive);
    }

    [Fact]
    public void X3DopplerWallSubmitsBeforeMovementAndPropagatesOnlyToTheFifthBand()
    {
        EncounterTerrain(DopplerStage.Value, new Box(2320, 1120, 224, 688));
        engine.Camera.SetOrigin((2416, 1727), false);
        EnableX3ProjectileSlots();
        var player = Target();
        player.Origin = (2260, 1791);
        var wall = PlaceDoppler<DopplerWall>(0x38, (2360, 1727));
        VisitDoppler(wall);
        Assert.False(wall.Visible);
        VisitDoppler(wall);
        Assert.True(wall.Visible);
        Assert.Equal((byte)2, wall.OriginalObjectPriority);
        Assert.Equal((byte)7, wall.OriginalObjectPalette);
        player.Origin -= (0, 1);
        VisitDoppler(wall);
        Assert.Equal(new Vector(2360, 1727), wall.Origin);
        player.Origin = (2100, 1791);

        for (int i = 0; i < 5; i++)
        {
            int x = i % 2 == 0 ? 2360 : 2504;
            int y = 1727 - i * 128;
            int sign = i % 2 == 0 ? 1 : -1;
            Assert.Equal(sign > 0 ? Direction.RIGHT : Direction.LEFT, wall.Direction);
            Assert.Equal(0xD18 + 64 * i, wall.CameraEventSlotAddress);
            VisitDoppler(wall, 59);
            Assert.Equal(i + 1, engine.Entities.OfType<DopplerWall>().Count());
            Assert.Equal(new Vector(x + sign * 29.5, y), wall.Origin);
            VisitDoppler(wall);
            Assert.Equal(new Vector(x + sign * 30, y), wall.Origin);
            CheckDopplerMap(x, y - 56, 0x80);
            CheckDopplerMap(x + sign * 16, y + 56, 0xB1);
            if (i != 4)
            {
                wall = Assert.Single(engine.Entities.OfType<DopplerWall>(), other => other.Spawning);
                wall.NotifySpawn();
                wall.PostSpawn();
                VisitDoppler(wall, 2);
            }
        }
        Assert.Equal(5, engine.Entities.OfType<DopplerWall>().Count());
        Assert.Equal(10, CameraEventSpawner.X3EnemySlots.Pool.FreeCount);
    }

    [Fact]
    public void X3DopplerWallConsumesItsOneSuccessorAttemptOnAllocationFailure()
    {
        EncounterTerrain(DopplerStage.Value, new Box(2320, 1632, 224, 176));
        EnableX3ProjectileSlots();
        var player = Target();
        player.Origin = (2120, 1660);
        var wall = PlaceDoppler<DopplerWall>(0x38, (2360, 1727));
        var pool = CameraEventSpawner.X3EnemySlots.Pool;
        for (int i = 0; i < 14; i++) Assert.True(pool.TryAllocate(2000+i, out _));
        VisitDoppler(wall, 62);
        Assert.Single(engine.Entities.OfType<DopplerWall>());
        pool.Release(2000, (0.5, 0.75));
        VisitDoppler(wall, 100);
        Assert.Single(engine.Entities.OfType<DopplerWall>());
        Assert.Equal(1, pool.FreeCount);
    }

    [Theory]
    [InlineData(0.0, 256)]
    [InlineData(0.5, 255)]
    public void X3DopplerClosureAndReturnUseSeparateEndpointAndResetVisits(double startFraction, int visits)
    {
        EncounterTerrain(DopplerStage.Value, new Box(2320, 1120, 224, 848));
        var player = Target();
        player.Origin = (2200, 1727);
        var root = PlaceDoppler<DopplerWall>(0x38, (2360 + startFraction, 1727));
        VisitDoppler(root, 2 + visits);
        var child = Assert.Single(engine.Entities.OfType<DopplerWall>(), other => other != root);
        child.NotifySpawn();
        child.PostSpawn();
        VisitDoppler(child, 2);
        Assert.Equal(new Vector(2488, 1727), root.Origin);
        CheckDopplerMap(2472, 1671, 0x80);
        VisitDoppler(root);
        Assert.Equal(new Vector(2488, 1727), root.Origin);
        VisitDoppler(root);
        Assert.False(root.MarkedToRemove);
        CheckDopplerMap(2488, 1671, 0x82);
        CheckDopplerMap(2488, 1783, 0xB3);
        VisitDoppler(root);
        Assert.True(root.MarkedToRemove);

        player.Origin = (2352, 1710);
        VisitDoppler(child);
        Assert.Equal(new Vector(2503.5, 1599), child.Origin);
        player.Origin += (0, 1);
        VisitDoppler(child);
        Assert.Equal(new Vector(2503.5, 1599), child.Origin);
        VisitDoppler(child);
        Assert.True(child.MarkedToRemove);
        var repeated = PlaceDoppler<DopplerWall>(0x38, (2360, 1727));
        VisitDoppler(repeated, 2);
        Assert.True(repeated.MarkedToRemove);

        var outside = PlaceDoppler<DopplerWallReset>(0x41, (2352, 1936));
        VisitDoppler(outside, 2);
        Assert.True(outside.MarkedToRemove);
        player.Origin -= (1, 0);
        var reset = PlaceDoppler<DopplerWallReset>(0x41, (2352.25, 1936.5));
        VisitDoppler(reset);
        for (int i = 0; i < 5; i++)
        {
            VisitDoppler(reset);
            int x = 2360 + 144 * (i % 2);
            int y = 1727 - 128 * i;
            Assert.Equal(new Vector(x + 0.25, y + 0.5), reset.Origin);
            CheckDopplerMap(x, y - 56, i % 2 == 0 ? 0x82 : 0x85);
            CheckDopplerMap(x, y + 56, i % 2 == 0 ? 0xB3 : 0xB4);
        }
        VisitDoppler(reset);
        for (int i = 0; i < 40; i++)
        {
            VisitDoppler(reset);
            int x = 2376 + 16 * (i % 8);
            int y = 1727 - 128 * (i / 8);
            Assert.Equal(new Vector(x + 0.25, y + 0.5), reset.Origin);
            for (int row = 0; row < 8; row++)
                CheckDopplerMap(x, y - 56 + row * 16, 0);
        }
        VisitDoppler(reset);
        Assert.False(reset.MarkedToRemove);
        var again = PlaceDoppler<DopplerWall>(0x38, (2360, 1727));
        VisitDoppler(again, 3);
        Assert.Equal(new Vector(2360.5, 1727), again.Origin);
        VisitDoppler(reset);
        Assert.True(reset.MarkedToRemove);
    }

    private (DopplerWall Wall, X3ContactTarget Player) MovingDopplerWall()
    {
        Floor();
        var player = CreateX3ContactTarget();
        typeof(Sprite).GetField("spriteCollider", BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(player, new SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });
        player.Origin = (16, 128);
        var wall = PlaceDoppler<DopplerWall>(0x38, (160, 128));
        VisitDoppler(wall, 2);
        return (wall, player);
    }

    [Fact]
    public void X3DopplerWallCarriesTheFeetByIntegerMotionBeforeLosingSolidContact()
    {
        var (wall, player) = MovingDopplerWall();
        var top = wall.Origin - (54, 68);
        player.Origin += top - player.Hitbox.MiddleBottom + (0.25, 0.75);
        var start = player.Origin;
        VisitDoppler(wall);
        Assert.Equal(Direction.DOWN, wall.GetPlayerSolidContact(player).BlockingSides);
        Assert.Equal(start, player.Origin);
        VisitDoppler(wall);
        Assert.Equal(start + (1, 0), player.Origin);
        player.NoClip = true;
        VisitDoppler(wall, 2);
        Assert.Equal(start + (1, 0), player.Origin);
        Assert.Equal(Direction.NONE, wall.GetPlayerSolidContact(player).BlockingSides);
        Assert.Empty(player.Contacts);
    }

    [Theory]
    [InlineData(1, 0, Direction.LEFT)]
    [InlineData(7, 0, Direction.LEFT)]
    [InlineData(8, -4, Direction.LEFT_DOWN)]
    public void X3DopplerWallRequiresEightPixelsOfOverlapForVerticalDisplacement(int depth, int dy, Direction expected)
    {
        var (wall, player) = MovingDopplerWall();
        player.Origin += wall.Origin + (11 - depth, 0) - player.Hitbox.LeftMiddle;
        var start = player.Origin;
        VisitDoppler(wall);
        Assert.Equal(start + (System.Math.Min(depth - 1, 4), dy), player.Origin);
        Assert.Equal(expected, wall.GetPlayerSolidContact(player).BlockingSides);
        Assert.Equal(Direction.LEFT, wall.GetPlayerSolidContact(player).WallJumpSide);
        Assert.Empty(player.Contacts);
    }

    [Theory]
    [InlineData(false, false, Direction.NONE, Direction.NONE, false)]
    [InlineData(true, false, Direction.NONE, Direction.NONE, false)]
    [InlineData(true, true, Direction.NONE, Direction.NONE, true)]
    [InlineData(false, true, Direction.RIGHT, Direction.NONE, false)]
    [InlineData(false, false, Direction.RIGHT, Direction.LEFT, true)]
    [InlineData(false, false, Direction.LEFT, Direction.RIGHT, true)]
    public void X3DopplerCrushRequiresLadderContactOrOpposingPreviousContacts(
        bool ladder, bool againstWall, Direction terrain, Direction solid, bool damage)
    {
        var (wall, player) = MovingDopplerWall();
        const BindingFlags fields = BindingFlags.Instance | BindingFlags.NonPublic;
        if (ladder) typeof(Player).GetField("state", fields)!.SetValue(player, PlayerState.LADDER);
        if (againstWall) player.Origin += wall.Origin + (6, 0) - player.Hitbox.LeftMiddle;
        else player.Origin = (240, 128);
        typeof(Player).GetField("originalWallContact", fields)!.SetValue(player, terrain);
        typeof(Player).GetField("solidContactSides", fields)!.SetValue(player, solid);
        Assert.Equal((terrain | solid) == Direction.BOTH_HORIZONTAL, player.HadOpposingWallContacts);
        VisitDoppler(wall);
        if (damage) Assert.Equal(0x7F, Assert.Single(player.Contacts));
        else Assert.Empty(player.Contacts);
    }
}
