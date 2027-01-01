using System.Buffers.Binary;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3StageTaskAdmissionTests
{
    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 for pose packets and component counts.";
        }
    }

    [Fact]
    public void ExtraWorkCanExhaustTheSamePost()
    {
        byte[] state = X3FrostCorridorTests.SetupCrossing();
        state.AsSpan(0xA1, 8).Clear();
        state[0x9D3] = state[0x9D4] = 0;
        const long edge = 225 * 1364;
        Assert.False(X3TaskReturnClock.MustDiscard(edge, state.ToArray(), 150000, 8000));
        Assert.True(X3TaskReturnClock.MustDiscard(edge, state.ToArray(), 308000, 8000));
        Assert.Throws<ArgumentException>(() => X3TaskReturnClock.MustDiscard(edge + 2, state, 150000, 8000));
        Assert.Throws<NotSupportedException>(() => Cx4SpriteWork.MinimumCycles(16, 10, 112, 96, 0));
    }

    [SourceFact]
    public void ReviewedImageBoundsAndTransferPacketsMatchTheirDirectories()
    {
        byte[] source = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        var bank = source.AsSpan(5 * 0x8000, 0x8000);
        for (byte pose = 0; pose < 128; pose++)
        {
            var packets = X3StageTaskClock.PoseUploads(pose);
            if (!packets.IsEmpty)
            {
                const int table = 0xCE45 - 0x8000;
                int record = table + BinaryPrimitives.ReadUInt16LittleEndian(bank[(table + pose * 2)..]);
                for (int i = 0; i < packets.Length; i++, record += 6)
                {
                    Assert.Equal(bank[record], packets[i] * 2);
                    Assert.Equal(i == packets.Length - 1, bank[record + 5] >= 128);
                }
            }
            for (int sheet = 0; sheet < 256; sheet++)
            {
                int count = X3StageTaskClock.Components(sheet, pose);
                if (count == 0) continue;
                var data = Cx4SpriteWork.ComponentData(source, (byte)sheet, pose);
                Assert.Equal(count, data[0]);
                for (int k = 0; k < count; k++)
                {
                    int dy = (sbyte)data[3 + 4 * k];
                    int size = (data[1 + 4 * k] & 32) == 0 ? 8 : 16;
                    Assert.InRange(dy, -32, 21);
                    Assert.InRange(-dy - size, -32, 21);
                }
                for (int axes = 0; axes <= 3; axes++)
                {
                    int mirrors = count * ((axes & 1) + (axes >> 1));
                    var command = Cx4SpriteWork.Measure(source, 100, 16,
                        [new((byte)sheet, pose, (byte)(axes << 6), 120)]);
                    Assert.Equal(count, command.Accepted);
                    Assert.Equal(command.DeviceCycles, Cx4SpriteWork.MinimumCycles(16, 1, count, count, mirrors));
                    Assert.True(command.DeviceCycles > Cx4SpriteWork.MinimumCycles(16, 1, count, 0, mirrors));
                }
            }
        }
    }

    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Frost Shield")]
    public void UnassistedTaskWaitRetainsPlayerAndWeaponsUntilTheNextAdmission(string title)
    {
        string root = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!, title);
        var movie = Bk2MovieFile.Read(Path.Combine(root, "recording.bk2"));
        using var observations = File.OpenRead(Path.Combine(root, "scene-memory.bin"));
        using var stage = new PackagedStage(true);
        stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            Assert.Equal(0, game.Demo.CapturedHolds);
            var ram = new byte[8192];
            int Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address));
            int Position(int offset) => BinaryPrimitives.ReadInt32LittleEndian(ram.AsSpan(offset)) & 0xFFFFFF;
            var held = new List<int>();
            for (int n = 1; n <= 2904; n++)
            {
                long frame = game.FrameCounter;
                game.AdvanceMovieLogic();
                Assert.Equal(n, game.Demo.Position);
                if (n < 13) continue;
                if (game.FrameCounter == frame)
                {
                    held.Add(n);
                    Assert.NotNull(game.Demo.X3TaskWork);
                }
                if (n == 734)
                    Assert.Equal(new X3StageTaskClock.Work(278198, 8899, 14, 0), game.Demo.X3TaskWork);
                observations.Position = n * ram.Length;
                observations.ReadExactly(ram);
                var player = game.Player;
                Assert.True((ram[0x9CB], ram[0x9CC]) == (player.X3TaskCounter, player.X3LogicCounter),
                    $"Display {n}. Expected task {ram[0x9CB]}, logic {ram[0x9CC]}. Observed {player.X3TaskCounter}, {player.X3LogicCounter}.");
                if (n < 721) continue;
                Assert.Equal(Word(0x9D6), game.RNG.Value);
                Assert.Equal((Position(0x9DC), Position(0x9DF)), (player.Origin.X.RawValue >> 8, player.Origin.Y.RawValue >> 8));
                Assert.Equal(((short)Word(0x9F2), -(short)Word(0x9F4)), (player.Velocity.X.RawValue >> 8, player.Velocity.Y.RawValue >> 8));
                Assert.Equal((Word(0x1E5D), Word(0x1E60)), (game.Camera.Left.Floor(), game.Camera.Top.Floor()));
                if (n > 829) continue;
                var charge = player.NativeBusterChargeState;
                Assert.Equal((ram[0xA2F], ram[0xA30], ram[0xA32], ram[0xA33]),
                    (charge.Counter, charge.Phase, charge.PaletteTimer, charge.PaletteLevel));
                Assert.Equal(ram[0x9EF] & 127, player.X3Followers.TransferImage!.Value);
                var shots = game.Entities.OfType<SnesObjectPoolController>().Single(p => p.StartAddress == 0x10D8).Pool;
                for (ushort slot = 0x10D8; slot < 0x1318; slot += 64)
                {
                    Assert.Equal(ram[slot] != 0, shots.TryGetOwner(slot, out int owner));
                    if (ram[slot] == 0) continue;
                    var shot = Assert.IsType<X3FrostShieldWeapon>(game.Entities[owner]);
                    var state = shot.TraceController!.Value;
                    Assert.Equal((ram[slot + 1], ram[slot + 2], (int)ram[slot + 58], ram[slot + 23] & 127),
                        (state.Routine, state.Phase, state.Timer, (int)state.Image));
                    Assert.Equal((Position(slot + 4), Position(slot + 7)), (shot.Origin.X.RawValue >> 8, shot.Origin.Y.RawValue >> 8));
                    Assert.Equal(((short)Word(slot + 26), -(short)Word(slot + 28)),
                        (shot.Velocity.X.RawValue >> 8, shot.Velocity.Y.RawValue >> 8));
                }
            }
            Assert.Equal(new[] { 734, 757, 762, 778, 781, 784, 788, 790, 792, 794, 796, 801, 805, 817 }, held);
        }
        finally { game.Demo.StopPlayback(); }
    }
}
