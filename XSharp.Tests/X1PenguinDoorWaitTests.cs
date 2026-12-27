using System.Buffers.Binary;
using System.IO.Compression;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("penguin-ending", 726, 727, 810, 810, 272)]
    [InlineData("penguin-fight", 254, 270, 338, 547, 304)]
    public void PenguinDoorWaitPreservesAirAndGroundCellsUntilTheNextPlayerVisit(
        string fixture, int request, int ground, int close, int release, int shift)
    {
        using var source = new GZipStream(File.OpenRead(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1", fixture + ".bin.gz")), CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        for (int i = 0; i <= request; i++)
            source.ReadExactly(ram);
        FixedSingle Speed(int offset, int sign) => FixedSingle.FromSubpixels(
            sign * BinaryPrimitives.ReadInt16LittleEndian(ram.AsSpan(offset)));
        FixedSingle Y() => FixedSingle.FromSubpixels(
            (BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0xBB0)) - shift) * 256 + ram[0xBAF]);

        // Move the captured floor into the fixture. The two doors have
        // the same inbound Y. Only the second destination requires a fall.
        var player = SolidPlayer("x1-strict");
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        engine.World.ForegroundLayout.AddMap((128, 144), CollisionData.SOLID);
        player.Origin = (136, Y());
        player.InputLocked = true;
        player.Velocity = (Speed(0xBC2, 1), Speed(0xBC4, -1));
        player.StartBossDoorCrossing();
        player.BeginDoorLanding();
        for (int i = request + 1; i <= release; i++)
        {
            // Exercise the player dispatch independently of transfer timing.
            bool interrupted = release != close && (i is >= 339 and <= 342 or 361 or >= 541 and <= 546);
            if (!interrupted)
                player.Tick(Keys.NONE);
            if (i == close)
            {
                player.StopBossDoorCrossing();
                player.RestoreDoorControllerSpeed((FixedSingle.FromSubpixels(885), 0));
                if (release != close)
                    typeof(BaseEngine).GetProperty(nameof(BaseEngine.BossIntroducing))!.SetValue(engine, true);
            }
            if (i == release)
                player.InputLocked = false;
            byte clock = ram[0xB9C];
            source.ReadExactly(ram);
            Assert.Equal(interrupted, ram[0xB9C] == clock);
            Assert.Equal(Y(), player.Origin.Y);
            Assert.Equal(Speed(0xBC2, 1), player.ControllerVelocity.X);
            Assert.Equal(Speed(0xBC4, -1), player.ControllerVelocity.Y);
            Assert.Null(player.X1RequestPresentation);
            if (i < ground)
            {
                Assert.Null(player.X1StandPresentation);
                Assert.Equal(new Player.X1AirPose(ram[0xBBF], ram[0xBBB], "Falling", 4), player.X1AirPresentation);
            }
            else
            {
                Assert.Null(player.X1AirPresentation);
                int index = ram[0xBBF] switch { 0 => 0, 1 => 80, 2 => 84, _ => throw new InvalidDataException() };
                var cursor = BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0xBBC));
                Assert.Equal(new Player.X1StandPose(ram[0xBBF], ram[0xBBB], "Stand", index, cursor),
                    player.X1StandPresentation);
            }
        }
        // Releasing the owner requests idle. Its first visit spends one
        // tick, including when the previous wait still displayed a blink.
        player.Tick(Keys.NONE);
        Assert.Equal(new Player.X1StandPose(0, 79, "Stand", 0, 0xA378), player.X1StandPresentation);
    }

    [Fact]
    public void PenguinDoorWaitUsesIdleAtLowHealthButReturnsToTiredOnRelease()
    {
        var player = SolidPlayer("x1-strict");
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        engine.HealthCapacity = 16;
        player.Health = 2;
        engine.World.ForegroundLayout.AddMap((128, 144), CollisionData.SOLID);
        player.Origin = (136, 127);
        player.InputLocked = true;
        player.StartBossDoorCrossing();
        player.BeginDoorLanding();
        player.Tick(Keys.NONE);
        Assert.Equal(new Player.X1StandPose(0, 80, "Stand", 0, 0xA378), player.X1StandPresentation);
        player.StopBossDoorCrossing();
        player.RestoreDoorControllerSpeed((3, 0));
        player.InputLocked = false;
        player.Tick(Keys.NONE);
        Assert.Equal(new Player.X1StandPose(0x1E, 9, "Tired", 20, 0xA3F2), player.X1StandPresentation);
    }
}
