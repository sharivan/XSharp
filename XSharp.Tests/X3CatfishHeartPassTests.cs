using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Logical;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3CatfishHeartPassTests
{
    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Catfish Stage (heart tank)")]
    public void FinalContactAndRestrictedPassesKeepTheArmorAndPaletteClocks(string title)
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
            int pieces = 0, palettes = 0;
            for (int n = 1; n < 482; n++)
            {
                game.AdvanceMovieLogic();
                Assert.Equal(n, game.Demo.Position);
                observations.Position = n * ram.Length;
                observations.ReadExactly(ram);
                foreach (var part in game.Player.X3Followers.Active)
                {
                    int d = part.Address;
                    Assert.Equal((Word(d + 5) * 256 + ram[d + 4], Word(d + 8) * 256 + ram[d + 7]),
                        (part.X >> 8, part.Y >> 8));
                    pieces++;
                }
                foreach (var effect in game.Entities.OfType<PaletteAnimation>().Where(actor => actor.Alive))
                {
                    int d = effect.CameraEventSlotAddress;
                    Assert.InRange(d, 0x1818, 0x1D17);
                    Assert.Equal(0x33, ram[d + 10]);
                    Assert.Equal(ram[d + 19], effect.Remaining);
                    Assert.Equal(Word(d + 20), BaseEngine.X3PaletteStarts[ram[d + 11]] + 3 * effect.AnimationFrame);
                    palettes++;
                }
            }
            Assert.Equal(962, pieces);
            Assert.Equal(962, palettes);
        }
        finally { game.Demo.StopPlayback(); }
    }
}
