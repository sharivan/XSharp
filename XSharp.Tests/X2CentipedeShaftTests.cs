using System.Runtime.InteropServices;
using System.Security.Cryptography;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (LadderGapPhysicsTests.Probe Player, T[] Blocks) LoadCentipedeBlocks<T>(
        bool limited, Box area, Vector focus, ushort id, params int[] markers) where T : ContentEnemy
    {
        PrepareX2EncounterPlayer();
        PrepareX2CameraPool(limited);
        Prepare(typeof(T));
        var package = X2EncounterTerrain("05", area);
        // Seed the forward object graphics selector active at these markers.
        var events = package.Entries["events/native.json"];
        int load = events.EnumerateArray().Take(markers.Min())
            .Where(e => e.GetProperty("type").GetInt32() == 2 && e.GetProperty("id").GetInt32() == 0x15)
            .Select(e => e.GetProperty("subtype").GetInt32() & 15).LastOrDefault();
        SetCentipedeObjectBank(load);
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = engine.World.ForegroundLayout.BoundingBox;
        engine.Camera.SetOrigin(focus, false);
        var player = NewX2EncounterPlayer();
        player.Origin = focus;
        var blocks = new List<T>();
        foreach (int marker in markers)
        {
            var row = events[marker];
            Assert.Equal(3, row.GetProperty("type").GetInt32());
            Assert.Equal(id, row.GetProperty("id").GetUInt16());
            Vector origin = (row.GetProperty("x").GetInt32(), row.GetProperty("y").GetInt32());
            Assert.True(engine.Content.TryCreate(OriginalGame.X2, id, engine,
                row.GetProperty("subtype").GetUInt16(), origin, out var actor));
            var block = Assert.IsType<T>(actor);
            block.CreateResources();
            blocks.Add(block);
        }
        engine.CompleteGameplaySpawns();
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        Assert.All(blocks, block => Assert.True(block.Spawning));
        engine.CompleteGameplaySpawns();
        Assert.All(blocks, block => Assert.True(block.Alive && block.Visible));
        return (player, blocks.ToArray());
    }

    private void SetCentipedeObjectBank(int id) =>
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!.SetValue(engine,
            engine.CurrentResourceState with { ObjectTile = id });

    private (LadderGapPhysicsTests.Probe Player, Blecker[] Blocks) LoadBleckerRecess(bool limited)
    {
        var (player, blocks) = LoadCentipedeBlocks<Blecker>(limited,
            new Box(6112, 1152, 480, 448), (6351, 1328), 0x37, 103, 104);
        Assert.Equal(new Vector(6320, 1328), blocks[0].Origin);
        Assert.Equal(new Vector(6382, 1328), blocks[1].Origin);
        return (player, blocks);
    }

    [Theory]
    [InlineData(1628, true)]
    [InlineData(1629, false)]
    public void BleckerShaftEntranceDistinguishesTheBlockFromTheWallAbove(int x, bool admitted)
    {
        var (player, blocks) = LoadCentipedeBlocks<Blecker>(true,
            new Box(1440, 32, 384, 480), (1640, 368), 0x37, 28);
        var block = Assert.Single(blocks);
        Assert.Equal(new Vector(1598, 382), block.Origin);
        FallAtX2Encounter(player, (x, 390), Direction.LEFT);
        void Step(Keys keys)
        {
            player.RefreshSolidContacts();
            player.Tick(keys, true);
            TickBlecker(block);
        }
        Step(Keys.NONE);
        Assert.Equal(admitted ? Direction.LEFT : Direction.NONE, engine.GetPlayerSolidContact(player, new EntitySet<Sprite>()).WallJumpSide);
        Step(Keys.JUMP);
        Assert.Equal(admitted, player.WallJumping);
        for (int i = 0; i < 6; i++)
            Step(Keys.JUMP);
        Assert.Equal(admitted ? new Vector(1629, 385) : new Vector(1629, 399), player.PixelOrigin);
        for (int i = 0; i < 9; i++)
            Step(Keys.JUMP);
        Assert.Equal(admitted ? new Vector(1638, 353) : new Vector(1629, 428), player.PixelOrigin);
    }

    [Fact]
    public void BleckerShaftFourKicksReachTheUpperWalkway()
    {
        var (player, blocks) = LoadCentipedeBlocks<Blecker>(true,
            new Box(1440, 32, 384, 480), (1640, 368), 0x37, 28);
        var block = Assert.Single(blocks);
        FallAtX2Encounter(player, (1628, 390), Direction.LEFT);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var stateHash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        int[] position = new int[2];
        int[] state = new int[5];
        for (int tick = 0; tick <= 125; tick++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)tick);
            Keys held = tick == 0 ? Keys.NONE : tick < 81 && tick / 27 % 2 == 0 ? Keys.RIGHT : Keys.LEFT;
            if (tick is not (0 or 27 or 54 or 81))
                held |= Keys.JUMP;
            player.RefreshSolidContacts();
            player.Tick(held, true);
            TickBlecker(block);
            if (tick is 1 or 28 or 55 or 82)
                Assert.True(player.WallJumping);
            position[0] = player.PixelOrigin.X.Floor();
            position[1] = player.PixelOrigin.Y.Floor();
            hash.AppendData(MemoryMarshal.AsBytes(position.AsSpan()));
            // Convert 16.16 to the CPU's eight fractional bits, with positive Y down.
            state[0] = player.Origin.X.RawValue >> 8;
            state[1] = player.Origin.Y.RawValue >> 8;
            state[2] = player.Velocity.X.RawValue >> 8;
            state[3] = player.Velocity.Y.RawValue >> 8;
            state[4] = player.State switch
            {
                PlayerState.WALK => 4,
                PlayerState.GOING_UP => 6,
                PlayerState.FALL => 8,
                PlayerState.WALL_JUMP => 16,
                _ => -1
            };
            stateHash.AppendData(MemoryMarshal.AsBytes(state.AsSpan()));
        }
        Assert.Equal(new Vector(1600, 175), player.PixelOrigin);
        Assert.True(player.Landed);
        Assert.Equal("865D224CA011FA70AB9254055A12BB8A53E73110E4DEFB34598FE3E9000CA751",
            Convert.ToHexString(hash.GetHashAndReset()));
        Assert.Equal("5DAE048F4D4F165026F61B22AC697411C91D5BFEBF8866C3F489718A3B00E717",
            Convert.ToHexString(stateHash.GetHashAndReset()));
    }

    [Theory]
    [InlineData(6350, Direction.LEFT, true)]
    [InlineData(6351, Direction.NONE, true)]
    [InlineData(6352, Direction.RIGHT, true)]
    [InlineData(6343, Direction.LEFT, false)]
    [InlineData(6351, Direction.NONE, false)]
    [InlineData(6359, Direction.RIGHT, false)]
    public void BleckerShaftWallKickNeedsNoSolidPenetration(int x, Direction wall, bool limited)
    {
        var (player, blocks) = LoadBleckerRecess(limited);
        FallAtX2Encounter(player, (x, 1328), wall == Direction.LEFT ? Direction.LEFT : Direction.RIGHT);
        player.RefreshSolidContacts();
        player.Tick(Keys.NONE, true);
        foreach (var block in blocks)
            TickBlecker(block);
        Assert.Equal(x, player.Origin.X.Floor());
        var contact = engine.GetPlayerSolidContact(player, new EntitySet<Sprite>());
        Assert.Equal(Direction.NONE, contact.BlockingSides);
        Assert.Equal(wall, contact.WallJumpSide);
        player.RefreshSolidContacts();
        player.Tick(Keys.JUMP, true);
        Assert.Equal(wall != Direction.NONE, player.WallJumping);
    }

    [Theory]
    [InlineData(10, 784, 287, 288, 41, 431)]
    [InlineData(27, 1486, 334, 336, 41, 479)]
    [InlineData(28, 1598, 382, 384, 33, 463)]
    [InlineData(103, 6320, 1328, 1328, 41, 1471)]
    public void BleckerShaftLaunchKeepsTheSubpixelAndOpensOnTheFloor(
        int index, int x, int y, int ceiling, int visits, int floor)
    {
        var (player, blocks) = LoadCentipedeBlocks<Blecker>(true,
            new Box((x & ~15) - 160, (y & ~15) - 128, 320, 352), (x, y), 0x37, index);
        player.NoClip = true;
        player.Origin = (x + 90, y);
        var body = Assert.Single(blocks);
        body.SignalRelease();
        TickBlecker(body, 2);
        Assert.Equal(BleckerPhase.Falling, body.Phase);
        Assert.Equal(new Vector(x, y), body.Origin);
        TickBlecker(body);
        Assert.Equal(new Vector(x, ceiling + 0.25), body.Origin);
        Assert.Equal(new Vector(0, -1.75), body.Velocity);
        TickBlecker(body, 7);
        Assert.Equal(new Vector(x, ceiling), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        TickBlecker(body, visits - 9);
        Assert.Equal(BleckerPhase.Falling, body.Phase);
        TickBlecker(body);
        Assert.Equal(BleckerPhase.Opening, body.Phase);
        Assert.Equal(new Vector(x, floor + 0.25), body.Origin);
        Assert.Equal(3, body.CurrentAnimation.CurrentFrame);
        TickBlecker(body, 37);
        Assert.Equal(BleckerPhase.Firing, body.Phase);
        Assert.Equal(11, body.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(96)]
    [InlineData(112)]
    [InlineData(128)]
    public void BleckerShaftFloorAllowanceIncludesBothOuterProbes(int tileX)
    {
        Prepare(typeof(Blecker));
        Floor();
        engine.World.ForegroundLayout.AddMap((tileX, 160), CollisionData.SOLID);
        var actor = (Blecker)Spawn(typeof(Blecker));
        actor.Origin = (120, 136);
        actor.SignalRelease();
        TickBlecker(actor, 2 + 16);
        Assert.Equal(BleckerPhase.Falling, actor.Phase);
        Assert.Equal(138, actor.PixelOrigin.Y.Floor());
        TickBlecker(actor);
        Assert.Equal(BleckerPhase.Opening, actor.Phase);
        Assert.Equal(new Vector(120, 143.25), actor.Origin);
    }

    [Fact]
    public void BleckerShaftCorrectsBeforeTheWideProbeAndReleasesAfterTheAlarm()
    {
        var (player, blocks) = LoadBleckerRecess(true);
        var left = blocks[0];
        foreach (var (dx, dy, pushX, pushY, solid, wall) in new[]
        {
            (30, -30, 0, 0, Direction.NONE, Direction.NONE),
            (30, -29, 0, 0, Direction.NONE, Direction.LEFT),
            (30, 31, 0, 0, Direction.NONE, Direction.LEFT),
            (30, 32, 0, 0, Direction.NONE, Direction.NONE),
            (22, 0, 0, 0, Direction.LEFT, Direction.LEFT),
            (21, 0, 1, 0, Direction.LEFT, Direction.LEFT),
            (0, -29, 0, 0, Direction.DOWN, Direction.RIGHT),
            (0, 31, 0, 1, Direction.UP, Direction.NONE),
            (0, 0, -6, 0, Direction.RIGHT, Direction.RIGHT)
        })
        {
            var start = left.Origin + (dx + 0.25, dy + 0.75);
            FallAtX2Encounter(player, start, Direction.RIGHT);
            TickBlecker(left);
            Assert.Equal(start + (pushX, pushY), player.Origin);
            var contact = engine.GetPlayerSolidContact(player, new EntitySet<Sprite>());
            Assert.Equal(solid, contact.BlockingSides);
            Assert.Equal(wall, contact.WallJumpSide);
        }
        player.NoClip = true;
        TickBlecker(left);
        Assert.Equal(default, engine.GetPlayerSolidContact(player, new EntitySet<Sprite>()));
        FallAtX2Encounter(player, left.Origin + (30, 0), Direction.LEFT);
        left.SignalRelease();
        TickBlecker(left);
        Assert.Equal(BleckerPhase.Releasing, left.Phase);
        Assert.Equal(CollisionData.SOLID, left.CollisionData);
        Assert.Equal(Direction.LEFT, engine.GetPlayerSolidContact(player, new EntitySet<Sprite>()).WallJumpSide);
        TickBlecker(left);
        Assert.Equal(BleckerPhase.Falling, left.Phase);
        Assert.Equal(CollisionData.NONE, left.CollisionData);
        Assert.Equal(default, engine.GetPlayerSolidContact(player, new EntitySet<Sprite>()));
    }
}
