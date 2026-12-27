using System.Buffers.Binary;
using System.IO.Compression;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private void PrepareX1MotionDoor()
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG());
        engine.PlayerProfile = PlayerProfile.X1Strict;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        PrepareVictorySound();
        Set("precachedSounds", new List<PrecachedSound>
        {
            new("Door Opening", "fixture"), new("Door Closing", "fixture")
        });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Door Opening"] = 0, ["Door Closing"] = 1 });
    }

    [Fact]
    public void PenguinDoorMotionWaitsForTheFirstIntegrationEvenAtTheDestination()
    {
        PrepareX1MotionDoor();
        var player = SolidPlayer("x1-strict");
        var door = PrepareRoomCrossing(OriginalGame.X1, player, Vector.NULL_VECTOR);
        door.Style = BossDoorStyle.Standard;
        door.Origin = (256, 128);
        var camera = engine.Camera;
        engine.NoCameraConstraints = false;
        engine.CameraConstraintsBox = new Box(264, 0, 256, 224);
        camera.Size = (256, 224);
        camera.NoConstraints = true;
        camera.SetOrigin((392, 128), false);
        var start = player.Origin = new Vector(300, 128);
        door.State = BossDoorState.OPEN;
        door.OnPlayerCrossing(0);
        camera.PostThink();

        Assert.Equal(BossDoorState.OPEN, door.State);
        Assert.Equal(start, player.Origin);
        var step = new Vector(FixedSingle.FromSubpixels(116), 0);
        Assert.Equal(step, player.DoorMotion);
        player.Tick(Keys.NONE);
        door.OnPlayerCrossing(1);
        Assert.Equal(start + step, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.DoorMotion);
        Assert.Equal(BossDoorState.CLOSING, door.State);
    }

    [Fact]
    public void PenguinDoorMotionLeavesCustomFarEdgesOnTheAuthoredPath()
    {
        var player = SolidPlayer("x1-strict");
        var door = PrepareRoomCrossing(OriginalGame.X1, player, Vector.NULL_VECTOR);
        door.Style = BossDoorStyle.Standard;
        door.Origin = (248, 128);
        door.MaximumScroll = 440;
        var camera = engine.Camera;
        engine.NoCameraConstraints = false;
        engine.CameraConstraintsBox = new Box(0, 0, 256, 224);
        camera.Size = (256, 224);
        camera.NoConstraints = true;
        camera.SetOrigin((128, 128), false);
        door.OnStartPlayerCrossing();
        Assert.Equal(new Box(256, 0, 440, 224), engine.CameraConstraintsBox);
        Assert.Equal(Vector.NULL_VECTOR, player.DoorMotion);
    }

    [Theory]
    [InlineData("penguin-fight", 84, 0x1628, true)]
    [InlineData("penguin-ending", 556, 0x1688, false)]
    public void PenguinDoorMotionFollowsThePreviousLimitsAndIntegratesThroughEquality(
        string fixture, int contact, int slot, bool dash)
    {
        using var source = new GZipStream(File.OpenRead(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1", fixture + ".bin.gz")), CompressionMode.Decompress);
        var ram = new byte[8192];
        for (int frame = 0; frame <= contact; frame++)
            source.ReadExactly(ram);
        int Word(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(offset));
        FixedSingle Speed(int offset, int sign) =>
            FixedSingle.FromSubpixels(sign * BinaryPrimitives.ReadInt16LittleEndian(ram.AsSpan(offset)));
        FixedSingle Position(int offset) => FixedSingle.FromSubpixels((Word(offset + 1) << 8) | ram[offset]);
        Box Request() => new(Word(0x1E5E), Word(0x1E68),
            Word(0x1E60) + 256 - Word(0x1E5E), Word(0x1E6E) + 224 - Word(0x1E68));

        // Only the incoming state is supplied. Keep the real room dimensions
        // and subpixels, including the first door's retained downward speed.
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.World))!.SetValue(engine, new World(3, 32));
        Set("partition", new Partition<Entity>(new Box(0, 0, 8192, 768), 3, 32));
        PrepareX1MotionDoor();
        var player = SolidPlayer("x1-strict");
        if (dash)
            player.Dash(Direction.RIGHT, player.Physics.DashDuration - 1 - ram[0xBFA]);
        else
            for (int tick = 0; tick < 8; tick++)
                player.Tick(Keys.NONE);
        player.Origin = (Position(0xBAC), Position(0xBAF));
        var door = PrepareRoomCrossing(OriginalGame.X1, player, new Vector(Speed(0xBC2, 1), Speed(0xBC4, -1)));
        door.Style = BossDoorStyle.Standard;
        door.FinalSound = (ram[slot + 0xB] & 0x80) != 0;
        door.Origin = (Word(slot + 5), Word(slot + 8));
        int edge = door.Origin.X.Floor() + 8;
        for (int x = edge; x < edge + 64; x += 16)
            engine.World.ForegroundLayout.AddMap((x, dash ? 448 : 416), CollisionData.SOLID);
        var camera = engine.Camera;
        engine.NoCameraConstraints = false;
        engine.CameraConstraintsBox = Request();
        camera.Size = (256, 224);
        camera.NoConstraints = true;
        camera.SetOrigin((Word(0x1E4D) + 128, Word(0x1E50) + 128), false);

        // The panel's animation selects OPEN before the first crossing
        // dispatch. The player pass precedes that dispatch and the camera.
        const int opening = 52;
        int moving = 0;
        for (int visit = 0; visit <= opening + 119; visit++)
        {
            if (visit != 0)
                player.Tick(Keys.RIGHT | Keys.DASH);
            if (visit == opening - 1)
                door.State = BossDoorState.OPEN;
            else if (visit >= opening && door.State == BossDoorState.OPEN)
                door.OnPlayerCrossing(visit - opening);
            camera.PostThink();

            if (visit != 0)
                source.ReadExactly(ram);
            int frame = contact + visit;
            Assert.Equal((frame, new Vector(Position(0xBAC), Position(0xBAF))), (frame, player.Origin));
            Assert.Equal((frame, new Vector(Speed(0xBC2, 1), Speed(0xBC4, -1))), (frame, player.ControllerVelocity));
            Assert.Equal((frame, new Vector(Word(0x1E4D), Word(0x1E50))), (frame, camera.LeftTop));
            Assert.Equal((frame, new Vector(Word(0x1E6A), Word(0x1E6C))), (frame, camera.PreviousScroll));
            Assert.Equal((frame, Request()), (frame, engine.CameraConstraintsBox));
            Assert.True(player.CrossingBossDoor && player.InputLocked);
            Assert.Equal(ram[0xBAA] == 0x18, player.State == PlayerState.DOOR_HOLD);
            Assert.Equal(ram[slot + 1] == 8, door.State == BossDoorState.CLOSING);
            if (ram[0xBAA] == 0x1C)
            {
                Assert.Equal(new Vector(Speed(0xBC2, 1), 0), player.DoorMotion);
                Assert.True(player.DoorMotion.X > 0);
                moving++;
            }
            else
                Assert.Equal(Vector.NULL_VECTOR, player.DoorMotion);
            if (visit >= opening)
            {
                var follow = camera.FollowSnapshot;
                Assert.Equal((frame, (int?)Word(0x1E56), (int?)Word(0x1E58)), (frame, follow.Left, follow.Right));
                Assert.Equal((FixedSingle?)Word(0x1E5A), follow.Top);
                Assert.Equal((FixedSingle?)(Word(0x1E5C) + 224), follow.Bottom);
            }
        }
        Assert.Equal(118, moving);
        Assert.Equal(BossDoorState.CLOSING, door.State);
        Assert.Equal(dash, player.Falling);
    }
}
