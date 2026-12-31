using XSharp.Engine.Demos;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3AirPoseRequestTests
{
    // Independent movie input. US X3 low WRAM from the preceding
    // rise visit through the next cell, including a wall slide.
    [BizHawkCaptureTheory("XSHARP_TEST_MOVIES")]
    [InlineData("Frost Shield", 88, 25, 153, 153, 153, 26)]
    // The climb loses player admissions starting at 155. Its early
    // release from image 24 changes the transfer key on the first visit.
    [InlineData("Catfish Stage (climbing to body armor)", 58, 24, 25, 25, 25, 26)]
    [InlineData("Catfish Stage (neons to heart tank)", 105, 25, 153, 39, 39, 39)]
    [InlineData("Catfish Stage (begin)", 707, 153, 153, 153, 153, 153)]
    [InlineData("Catfish Stage (heart tank)", 234, 153, 153, 153, 153, 26)]
    [InlineData("Tornado Fang", 1681, 34, 162, 162, 162, 35)]
    public void FallReloadsTheRiseImageBeforeTheNextTransfer(string title, int first, params int[] observed)
    {
        string path = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")!, title + ".bk2");
        var movie = Bk2MovieFile.Read(path);
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            for (int sample = 1; sample < first + observed.Length; sample++)
            {
                game.AdvanceMovieLogic();
                if (sample < first) continue;
                Assert.Equal(sample, game.Demo.Position);
                var armor = game.Player.X3Followers;
                void Check(int address, byte? image, bool? pending)
                {
                    int actual = image.HasValue && pending.HasValue ? image.Value | (pending.Value ? 128 : 0) : -1;
                    Assert.True(observed[sample - first] == actual,
                        $"Sample {sample} / ${address:X4}. Expected ${observed[sample - first]:X2}, observed ${actual:X2}.");
                }
                Check(0x09EF, armor.TransferImage, armor.PlayerPending);
                Assert.Equal(new ushort[] { 0x0AE8, 0x0B28 }, armor.Active.Select(p => p.Address));
                foreach (var part in armor.Active)
                    Check(part.Address + 23, part.Pose.Image, part.Pose.Pending);
            }
        }
        finally
        {
            game.Demo.StopPlayback();
        }
    }
}
