using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3CatfishClimbTaskTests
{
    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Catfish Stage (climbing to body armor)")]
    public void TheOrbitAndCapsuleSweepCanBlockTheNextPost(string title)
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
            byte[] ram = new byte[8192];
            ushort Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address));
            int Position(int address) => BinaryPrimitives.ReadInt32LittleEndian(ram.AsSpan(address)) & 0xFFFFFF;
            var held = new List<int>();
            // The work published at display n belongs to the previous
            // completed actor sweep. Include both sides of each hold.
            var fronts = new Dictionary<int, int>
            {
                [148] = 212400, [149] = 211482, [150] = 263258, [153] = 225032, [154] = 276818,
                [156] = 214078, [157] = 215754, [158] = 241570, [159] = 208978, [160] = 277946,
                [186] = 189142, [187] = 191722, [189] = 205660, [190] = 199514, [191] = 270716
            };
            for (int n = 1; n <= 236; n++)
            {
                long previous = game.FrameCounter;
                game.AdvanceMovieLogic();
                Assert.Equal(n, game.Demo.Position);
                if (game.FrameCounter == previous) held.Add(n);
                if (fronts.TryGetValue(n - 1, out int expected))
                {
                    var work = game.Demo.X3TaskWork;
                    Assert.NotNull(work);
                    Assert.Equal(expected, work.Value.Front);
                    if (n is 155 or 161 or 192)
                    {
                        var command = n switch
                        {
                            155 => (19, 13166, 0),
                            161 => (18, 11082, 0),
                            _ => (19, 10185, 0)
                        };
                        Assert.Equal(command, (work.Value.Records, work.Value.Device, work.Value.PoseBytes));
                    }
                }
                observations.Position = n * ram.Length;
                observations.ReadExactly(ram);
                var player = game.Player;
                Assert.True((ram[0x9CB], ram[0x9CC]) == (player.X3TaskCounter, player.X3LogicCounter),
                    $"Display {n}. Expected task {ram[0x9CB]}, logic {ram[0x9CC]}. Observed {player.X3TaskCounter}, {player.X3LogicCounter}.");
                Assert.Equal((Position(0x9DC), Position(0x9DF)), (player.Origin.X.RawValue >> 8, player.Origin.Y.RawValue >> 8));
                Assert.Equal(((short)Word(0x9F2), -(short)Word(0x9F4)),
                    (player.Velocity.X.RawValue >> 8, player.Velocity.Y.RawValue >> 8));
                Assert.Equal(Word(0x9D6), game.RNG.Value);
                foreach (var part in player.X3Followers.Active)
                    Assert.Equal((ram[part.Address + 23] & 128) != 0, part.Pose.Pending);
                Assert.Equal((Word(0x1E5D), Word(0x1E60)), (game.Camera.Left.Floor(), game.Camera.Top.Floor()));
            }
            Assert.Equal(new[] { 155, 161, 192 }, held);
        }
        finally { game.Demo.StopPlayback(); }
    }

}
