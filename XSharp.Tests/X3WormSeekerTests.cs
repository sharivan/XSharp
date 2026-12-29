using System.Reflection;
using System.Security.Cryptography;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class PreviousWormProjectile : Enemy, IEnemyProjectile
    {
        protected override byte? OriginalObjectQueue => 4;
    }

    [Fact]
    public void X3WormSeekerProjectileInheritsThePreviousSlotQueue()
    {
        var pool = EnableX3ProjectileSlots();
        var type = typeof(PreviousWormProjectile);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var previous = engine.Entities.Create<PreviousWormProjectile>().Target;
        var bank = SnesObjectPoolController.X3EnemyProjectiles(engine);
        bank.ReserveX3Projectile(previous);
        previous.Spawn();
        previous.NotifySpawn();
        previous.PostSpawn();
        previous.Origin = (80.25, 64.5);
        previous.Kill();
        Assert.True(pool.TryAllocate(5000, out var slot));
        Assert.Equal(0x1318, slot.Address);
        Assert.Equal(4, pool.ReadRetainedByte(5000, 0x12));
    }

    [Fact]
    public void X3WormSeekerIsThePlacedHeadWithAnExitLatch()
    {
        engine.Content.RegisterModule(new X3EnemiesModule());
        var head = engine.Content.GetDefaultActorType(OriginalGame.X3, 0x27);
        Assert.NotNull(head);
        Assert.Equal("WormSeeker", head.Name);
        Assert.True(typeof(Enemy).IsAssignableFrom(head));
        Assert.True(typeof(IX3RoomDoorLock).IsAssignableFrom(head));
    }

    private WormSeeker StartWorm(int projectileSlots = 8, int linkSlots = 5)
    {
        Floor();
        engine.Camera.LeftTop = (0, 0);
        for (int y = 0; y < 192; y += 16)
        {
            engine.World.ForegroundLayout.AddMap((0, y), CollisionData.SOLID);
            engine.World.ForegroundLayout.AddMap((240, y), CollisionData.SOLID);
        }
        PrepareFacingSprite<WormSeeker>(nameof(WormSeeker), "Original", 21);
        PrepareEnemyExplosion();
        foreach (var type in new[] { typeof(WormSeekerLink), typeof(WormSeekerShot),
            typeof(ProjectionTarget), typeof(X3MovieShake) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var player = engine.Entities.Create<ProjectionTarget>().Target;
        player.Alive = true;
        player.Health = 32;
        player.Origin = (26, 175);
        player.CheckTouchingEntities = false;
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        engine.Content.RegisterModule(new X3EnemiesModule());
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x27, engine, 0, (208, 112), out var placed));
        var head = Assert.IsType<WormSeeker>(placed);
        head.Spawn();
        head.NotifySpawn();
        head.PostSpawn();
        EnableX3ProjectileSlots(projectileSlots);
        ReserveCarrierRecords(linkSlots);
        ReserveCarrierRecords(0, effects: true);
        StepGansekiCarrier(head);
        Assert.False(((IX3RoomDoorLock)head).BlocksRoomDoor);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!
            .SetValue(engine, new LevelResourceState(1, 0, 0));
        StepGansekiCarrier(head);
        Assert.True(((IX3RoomDoorLock)head).BlocksRoomDoor);
        Assert.True(player.InputLocked);
        Assert.True(head.ControlsPlayer(player));
        StepGansekiCarrier(head, 59);
        Assert.Equal(WormSeeker.Phase.Delay, head.Action);
        StepGansekiCarrier(head, 20);
        Assert.Equal(WormSeeker.Phase.Loading, head.Action);
        Assert.True(player.InputLocked);
        StepGansekiCarrier(head);
        Assert.False(player.InputLocked);
        Assert.Equal(WormSeeker.Phase.Winding, head.Action);
        Assert.Equal(new Vector(224, 16), head.PixelOrigin);
        Assert.False(head.CheckTouchingEntities);
        return head;
    }

    private WormSeekerLink[] WormLinks() => engine.Entities.OfType<WormSeekerLink>()
        .Where(l => !l.MarkedToRemove).OrderBy(l => l.Ordinal).ToArray();

    private void AdvanceWorm(WormSeeker head, int visits)
    {
        for (int i = 0; i < visits; i++)
        {
            var links = WormLinks();
            StepGansekiCarrier(head);
            foreach (var link in links) StepGansekiCarrier(link);
            CompleteSpawns();
        }
    }

    [Fact]
    public void X3WormSeekerFiveLinksReadTheTrailWithIndependentDelaysAndBehindTheHead()
    {
        var head = StartWorm();
        AdvanceWorm(head, 14);
        Assert.Empty(WormLinks());
        AdvanceWorm(head, 1);
        for (int n = 1; n <= 5; n++)
        {
            if (n > 1) AdvanceWorm(head, 13);
            var current = WormLinks();
            Assert.Equal(n, current.Length);
            Assert.Equal(0, current[^1].Reader);
            Assert.False(current[^1].Visible);
            Assert.Equal(new Vector(224, 19), current[^1].PixelOrigin);
            Assert.Equal(0, current[^1].GetSpawnPriority([head]));
            if (n > 1) Assert.Equal(0, current[^1].GetSpawnPriority([current[^2]]));
        }
        // 22677, the first double launch in the boot-to-room recording.
        AdvanceWorm(head, 35);
        var links = WormLinks();
        Assert.Equal(new Vector(176, 67), head.PixelOrigin);
        Assert.Equal(51, head.PathIndex);
        Assert.Equal(102, head.Writer);
        Assert.Equal(new[] { 87, 74, 61, 48, 35 }, links.Select(l => l.Reader));
        Assert.Equal(new Vector[] { (187, 66), (197, 62), (203, 57), (211, 50), (216, 42) },
            links.Select(l => l.PixelOrigin));
        Assert.All(links, link =>
        {
            Assert.True(link.Visible);
            Assert.True(link.CheckTouchingEntities);
            Assert.Equal<byte?>(6, link.ReleasedQueue);
            Assert.Equal<byte?>(2, link.OriginalObjectPriority);
            Assert.Equal<byte?>(4, link.OriginalObjectPalette);
        });
        AdvanceWorm(head, 90);
        Assert.Equal(new Vector(132, 24), head.PixelOrigin);
        Assert.True(head.Visible);
        AdvanceWorm(head, 1);
        Assert.Equal(new Vector(132, 22), head.PixelOrigin);
        Assert.False(head.Visible);
        Assert.True(head.CheckTouchingEntities);
        AdvanceWorm(head, 190);
        Assert.Equal(95, head.Writer);
        Assert.Equal(new[] { 80, 67, 54, 41, 28 }, links.Select(l => l.Reader));
        Assert.Equal(Direction.RIGHT, links[0].Direction);
        Assert.Equal(Direction.LEFT, links[2].Direction);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 2)]
    [InlineData(2, 5)]
    public void X3WormSeekerRespectsBothPoolsAndNeverDuplicatesALaunch(int shots, int links)
    {
        var head = StartWorm(shots, links);
        AdvanceWorm(head, 101);
        Assert.Equal(links, WormLinks().Length);
        Assert.Empty(engine.Entities.OfType<WormSeekerShot>());
        AdvanceWorm(head, 2);
        var pair = engine.Entities.OfType<WormSeekerShot>().OrderBy(s => s.CameraEventSlotAddress).ToArray();
        Assert.Equal(shots, pair.Length);
        if (shots > 0) Assert.False(pair[0].Second);
        if (shots == 2)
        {
            Assert.True(pair[1].Second);
            Assert.Equal(0, pair[1].GetSpawnPriority([pair[0]]));
            Assert.Equal(-1, pair[0].GetSpawnPriority([pair[1]]));
        }
    }

    [Fact]
    public void X3WormSeekerProjectilesKeepTheWallAndFloorPenetrationAndSplitOnFirstBounce()
    {
        var head = StartWorm();
        var pool = SnesObjectPoolController.X3EnemyProjectiles(engine).Pool;
        for (int i = 0; i < 2; i++)
        {
            Assert.True(pool.TryAllocate(5000 + i, out _));
            pool.WriteRetainedByte(5000 + i, 0x12, (byte)(4 - 2 * i));
        }
        pool.Release(5000, (120 / 256.0, 204 / 256.0));
        pool.Release(5001, (172 / 256.0, 248 / 256.0));
        AdvanceWorm(head, 102);
        var pair = engine.Entities.OfType<WormSeekerShot>().OrderBy(s => s.CameraEventSlotAddress).ToArray();
        Assert.Equal(2, pair.Length);
        Assert.Equal<byte?>(4, pair[0].ReleasedQueue);
        Assert.Equal<byte?>(2, pair[1].ReleasedQueue);
        Assert.Equal(-1, pair[1].GetSpawnPriority([pair[0]]));
        foreach (var shot in pair)
        {
            StepGansekiCarrier(shot);
            Assert.False(shot.Visible);
            Assert.Equal(new Vector(176, 67), shot.PixelOrigin);
            StepGansekiCarrier(shot, 32);
            Assert.True(shot.Visible);
            Assert.Equal(new Vector(148, 183), shot.PixelOrigin);
            Assert.Equal(new Vector(-0.875, 7.5), shot.Velocity);
            Assert.Equal(8, shot.Remaining);
            Assert.Equal(6, X3ProjectileTerrain.CheckContacts(engine.World.ForegroundLayout, shot.Origin,
                shot.Velocity + (0, 0.25), new(-5, -5, 10, 10), 0));
            StepGansekiCarrier(shot);
            Assert.Equal(7, shot.Remaining);
            Assert.Equal(new Vector(147, 191), shot.PixelOrigin);
            // At 22712 OAM contains the post-step center from update
            // 22711. The NMI delay applies to both body and shots.
            Assert.Equal(Vector.NULL_VECTOR, shot.CurrentAnimation.Offset);
        }
        Assert.Equal(new Vector(0.875, -7.75), pair[0].Velocity);
        Assert.Equal(new Vector(-0.875, -5.8125), pair[1].Velocity);
        StepGansekiCarrier(pair[0]);
        StepGansekiCarrier(pair[1]);
        Assert.Equal(new Vector(148, 184), pair[0].PixelOrigin);
        Assert.Equal(new Vector(146, 186), pair[1].PixelOrigin);

        // Keep the first slot through the eighth impact, then release on
        // its next dispatch. A lone wall hit flips only the horizontal axis.
        var first = pair[0];
        StepGansekiCarrier(first, 134 - 35);
        Assert.Equal(new Vector(235, 94), first.PixelOrigin);
        Assert.Equal(new Vector(-0.875, 2.25), first.Velocity);
        Assert.Equal(5, first.Remaining);
        StepGansekiCarrier(first, 370 - 134);
        Assert.Equal(new Vector(28, 191), first.PixelOrigin);
        Assert.Equal(0, first.Remaining);
        Assert.False(first.MarkedToRemove);
        Assert.False(first.CheckTouchingEntities);
        StepGansekiCarrier(first);
        Assert.True(first.MarkedToRemove);
        Assert.True(pool.TryAllocate(5002, out var next));
        Assert.Equal(0x1318, next.Address);
        Assert.Equal(4, pool.ReadRetainedByte(5002, 0x12));
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(1, 5)]
    [InlineData(2, 30)]
    [InlineData(3, 9)]
    [InlineData(6, 5)] // Dash pellet
    public void X3WormSeekerUsesDifferentHeadAndLinkReceiversAndAllowsHitsDuringTheFlash(int column, int damage)
    {
        var head = StartWorm();
        AdvanceWorm(head, 69);
        var link = WormLinks()[0];
        var hit = new GansekiMineAttack(OriginalGame.X3, (byte)column) { Alive = true };
        hit.Hurt(link, 1);
        Assert.Equal(64, link.Health.Floor());
        hit.Hurt(head, 1);
        Assert.Equal(64 - damage, head.Health.Floor());
        Assert.Equal<byte?>(0, head.OriginalObjectPalette);
        Assert.Equal(96, head.Flash);
        engine.Player.AlignX3LogicClock(10);
        StepGansekiCarrier(head);
        Assert.Equal<byte?>(4, head.OriginalObjectPalette);
        Assert.Equal(95, head.Flash);
        hit.Hurt(head, 1);
        Assert.Equal(64 - 2 * damage, head.Health.Floor());
        Assert.Equal(96, head.Flash);
    }

    [Fact]
    public void X3WormSeekerKeepsExitClosedThroughAll674DefeatVisitsAndRetiresLinksAt582()
    {
        var head = StartWorm();
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!.SetValue(engine, new FadingControl());
        PrepareVictoroidEffects();
        PrepareFacingSprite<BossDefeatSmoke>("Smoke", "Smoke", 24);
        foreach (var type in new[] { typeof(SmallHealthRecover), typeof(BigHealthRecover), typeof(SmallAmmoRecover),
            typeof(BigAmmoRecover), typeof(LifeUp) }) PrepareDropSheet(type);
        AdvanceWorm(head, 102);
        var pair = engine.Entities.OfType<WormSeekerShot>().ToArray();
        foreach (var shot in pair) StepGansekiCarrier(shot, 2);
        var links = WormLinks();
        Assert.Equal(5, links.Length);
        var position = head.Origin;
        engine.Player.Hurt(head, 64);
        Assert.Equal(WormSeeker.Phase.Defeat, head.Action);
        Assert.False(head.CheckTouchingEntities);
        foreach (var link in links)
        {
            StepGansekiCarrier(link);
            Assert.False(link.CheckTouchingEntities);
        }
        var music = new List<(OriginalGame Game, byte Command)>();
        engine.NativeMusicRequested += (game, command) => music.Add((game, command));
        var advanceHost = typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.NonPublic | BindingFlags.Instance)!;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int visit = 1; visit <= 674; visit++)
        {
            clock.SetValue(engine, (long)visit);
            advanceHost.Invoke(engine, null);
            if (visit <= 2)
            {
                foreach (var shot in pair)
                {
                    StepGansekiCarrier(shot);
                    Assert.Equal(visit == 2, shot.MarkedToRemove);
                }
            }
            StepGansekiCarrier(head);
            foreach (var link in links)
            {
                if (visit is < 32 or >= 92 and <= 582) StepGansekiCarrier(link);
                Assert.Equal(visit >= 582, link.MarkedToRemove);
            }
            Assert.Equal(visit is >= 32 and < 674, engine.Player.InputLocked);
            Assert.Equal(visit is >= 92 and < 674, head.ControlsPlayer(engine.Player));
            Assert.Equal(visit < 582, head.Visible);
            Assert.Equal(visit < 674, ((IX3RoomDoorLock)head).BlocksRoomDoor);
            Assert.Equal(visit == 674, head.MarkedToRemove);
            Assert.Equal(position, head.Origin);
            if (visit < 674)
            {
                Assert.Empty(music);
                Assert.Empty(engine.Entities.OfType<Item>());
            }
        }
        Assert.Single(engine.Entities.OfType<Item>());
        Assert.Equal((OriginalGame.X3, (byte)0x1C), Assert.Single(music));
    }

    // Active visits 22576..24272, with an isolated RNG seed giving the
    // same decision sequence as the recorded route. No position injection.
    [Fact]
    public void X3WormSeekerMatchesTheRecordedSweepThroughBothTurnsAndAllTrailWraps()
    {
        var head = StartWorm(projectileSlots: 0);
        engine.RNG.UpdateSeed(525);
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        for (int visit = 0; visit < 1697; visit++)
        {
            AdvanceWorm(head, 1);
            writer.Write((byte)(head.Action switch
            {
                WormSeeker.Phase.Winding => 0,
                WormSeeker.Phase.Rising => 2,
                WormSeeker.Phase.Diving => 4,
                _ => throw new InvalidOperationException()
            }));
            writer.Write((byte)(head.LowerPath ? 176 : 0));
            writer.Write((byte)head.Turn);
            writer.Write((ushort)head.PathIndex);
            WriteBody(head, head.Writer);
            foreach (var link in WormLinks()) WriteBody(link, link.Reader);
        }
        var digest = SHA256.HashData(stream.ToArray());
        Assert.Equal("0AF9F7487E58D875668992B562447CA228D25E9A46C964F172EE3A316AD77EF5", Convert.ToHexString(digest));

        void WriteBody(WormSeekerPart part, int cursor)
        {
            writer.Write((byte)part.PixelOrigin.X.Floor());
            writer.Write((short)part.PixelOrigin.Y.Floor());
            writer.Write((byte)((part.Visible ? 128 : 0) | (part.CheckTouchingEntities ? 1 : 0)));
            writer.Write((byte)(part.Direction == Direction.RIGHT ? 64 : 0));
            writer.Write(part.ReleasedQueue.Value);
            writer.Write((byte)part.Pose);
            writer.Write((ushort)cursor);
        }
    }

    // Independent RGB555 reference from BSNES VRAM/CGRAM, including
    // all five neck transfers and both alternate palette users.
    [Theory]
    [InlineData(0, 2, "0F7D74AD37BA898CA3920F59E9A1EC06CA69337987F3636B358E2E259B6F189F")]
    [InlineData(2, 7, "4C402CA0D9B060A20348FA046222419C399A91CC26948F747C58EFF0FFD5922E")]
    [InlineData(7, 18, "513AEE072114075E6A1F6B3EE50427DA2A4E6F3013D529FF723B0220C0CA21A7")]
    [InlineData(18, 21, "0DECC66C5BF8F6510FE9D6D89B8DF8BE7D8B2A59872770F9B784080A5259C0C6")]
    public void X3WormSeekerComposesOriginalTilesInBothPalettes(int first, int end, string expected)
    {
        using var stream = typeof(WormSeeker).Assembly.GetManifestResourceStream("Objects/X3/WormSeeker.bin");
        Assert.NotNull(stream);
        var group = NativeObjectArt.ReadTransfers(stream, 21, 256, 18);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var canvas = new int[96 * 96];
        foreach (var frame in group.Frames[first..end])
        {
            Array.Clear(canvas);
            for (int y = 0; y < frame.Height; y++)
                Array.Copy(frame.Pixels, y * frame.Width, canvas, (48 - frame.Y + y) * 96 + 48 - frame.X, frame.Width);
            hash.AppendData(System.Runtime.InteropServices.MemoryMarshal.AsBytes(canvas.AsSpan()));
        }
        Assert.Equal(expected, Convert.ToHexString(hash.GetHashAndReset()));
    }

    [Theory]
    [InlineData(94, 92, 240, 80, 1)] // Wall at center height
    [InlineData(94, 92, 240, 96, 1)] // Lower side sample, no floor
    [InlineData(94, 96, 240, 80, 1)] // Upper side sample, no ceiling
    [InlineData(94, 92, 224, 96, 4)]
    [InlineData(94, 96, 224, 80, 8)]
    [InlineData(0, -1, 240, 0, 5)] // Restoring Y = 0 leaves Z set
    public void X3WormSeekerVerticalProbeNormallyStopsAfterTheCenter(int y, int oldY, int tileX, int tileY, int expected)
    {
        Floor();
        var layout = engine.World.ForegroundLayout;
        layout.AddMap((tileX, tileY), CollisionData.SOLID);
        var flags = X3ProjectileTerrain.CheckContacts(layout, (234, oldY), (1, y - oldY), new(-5, -5, 10, 10), 0);
        Assert.Equal(expected, flags);
    }
}
