using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3CatfishCapsuleWaitTests
{
    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Catfish Stage (climbing to body armor)")]
    public void TheWindowPublishesEachSignalAfterTheHologramHasRun(string title)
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
            int windowStates = 0;
            for (int n = 1; n < 1364; n++)
            {
                game.AdvanceMovieLogic();
                Assert.Equal(n, game.Demo.Position);
                observations.Position = n * ram.Length;
                observations.ReadExactly(ram);
                var player = game.Player;
                Assert.Equal((Word(0x1E5D), Word(0x1E60)), (game.Camera.Left.Floor(), game.Camera.Top.Floor()));
                Assert.Equal(((short)Word(0x9F2), -(short)Word(0x9F4)),
                    (player.Velocity.X.RawValue >> 8, player.Velocity.Y.RawValue >> 8));
                if (n < 920) continue;
                var capsule = game.Entities.OfType<ArmorCapsule>().Single(e => e.Alive);
                var hologram = game.Entities.OfType<X3ArmorCapsuleHologramEffect>().SingleOrDefault(e => e.Alive);
                Assert.Equal(ram[0xD98] != 0, hologram != null);
                if (n is 921 or 1314)
                    Assert.Equal(0, player.CurrentAnimation.CurrentFrame);
                if (n is >= 921 and <= 1313)
                {
                    Assert.Equal((byte)(ram[0x9EF] & 127), capsule.WaitImage);
                    Assert.Equal(ram[0x9EB], capsule.WaitState!.Value.Remaining);
                }
                if (ram[0x1858] != 0 && ram[0x1862] == 0x2A)
                {
                    var hud = capsule.Dialogue;
                    Assert.NotNull(hud);
                    Assert.Equal(0x1858, hud.CameraEventSlotAddress);
                    Assert.NotNull(hud.WindowState);
                    if (ram[0x1859] == 1)
                        Assert.Equal((ram[0x1872], ram[0x1873]),
                            (hud.WindowState.Value.HalfWidth, hud.WindowState.Value.HalfHeight));
                    windowStates++;
                }
                if (hologram != null)
                {
                    Assert.Equal((ram[0xDA6] & 128) != 0, hologram.Visible);
                    if (n == 1057)
                        Assert.Equal(X3ArmorCapsuleHologramControl.Phase.WaitForDialogue, hologram.ControlState!.Value.Phase);
                    if (n == 1274)
                        Assert.Equal(X3ArmorCapsuleHologramControl.Phase.SpeakingFirst, hologram.ControlState!.Value.Phase);
                }
            }
            Assert.Equal(310, windowStates);
        }
        finally { game.Demo.StopPlayback(); }
    }
}
