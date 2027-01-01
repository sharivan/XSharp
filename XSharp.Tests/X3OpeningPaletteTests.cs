using System.Buffers.Binary;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3OpeningPaletteTests
{
    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Catfish Stage (begin)", 243)]
    [InlineData("Catfish Stage (begin)", 32)]
    public void TheExposedRowAllocatesBothSmallEffectsBeforeTheirFirstDispatch(string title, int stop)
    {
        string root = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!, title);
        var movie = Bk2MovieFile.Read(Path.Combine(root, "recording.bk2"));
        using var observations = File.OpenRead(Path.Combine(root, "scene-memory.bin"));
        using var stage = new PackagedStage(true);
        var start = MovieSceneTrace.RequireStartup(movie);
        Assert.True(start.LoadingCheckpoint);
        stage.LoadMovie(start);
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        var slots = SnesObjectPoolController.GetOrCreate(game, 0x1818, 32, 40).Pool;
        try
        {
            var ram = new byte[8192];
            for (int frame = 0; frame <= stop; frame++)
            {
                if (frame > 0) game.AdvanceMovieLogic();
                observations.ReadExactly(ram);
                Assert.Equal(frame, game.Demo.Position);
                Assert.Equal(BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0x1E60)), game.Camera.Top.Floor());
                for (ushort address = 0x1818; address < 0x1878; address += 32)
                {
                    Assert.Equal(ram[address] != 0, slots.TryGetOwner(address, out int index));
                    if (ram[address] == 0) continue;
                    var actor = Assert.IsType<PaletteAnimation>(game.Entities[index]);
                    Assert.True(actor.Alive && !actor.MarkedToRemove);
                    Assert.Equal(address, actor.CameraEventSlotAddress);
                    Assert.Equal($"animations/palette-{ram[address + 11]:X2}.json", actor.Program);
                    Assert.Equal(BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address + 5)), actor.Origin.X.Floor());
                    Assert.Equal(BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address + 8)), actor.Origin.Y.Floor());
                    Assert.Equal(ram[address + 1] switch
                    {
                        0 => -1,
                        2 => 0,
                        4 => ram[address + 19],
                        _ => throw new InvalidDataException("Unknown opening palette phase.")
                    }, actor.Remaining);
                }
            }
        }
        finally { game.Demo.StopPlayback(); }

        // Cancelling partway through the fill returns to the checkpoint
        // view. Both placements are eligible again, with no pending gaps.
        if (stop < start.ReadyFrames)
        {
            Assert.Equal(start.CameraY, game.Camera.Top.Floor());
            Assert.True(slots.TryGetOwner(0x1818, out int first));
            Assert.True(slots.TryGetOwner(0x1838, out int second));
            Assert.NotEqual(first, second);
            Assert.False(slots.TryGetOwner(0x1858, out _));
        }
    }
}
