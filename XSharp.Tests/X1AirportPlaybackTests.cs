using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public sealed partial class NativeEffectLevelTests
{
    [Theory]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(false, false)]
    [InlineData(false, true)]
    public void AirportPelletQueuesOneWindowSoundEvenWithOffscreenDebris(bool originalSlots, bool right)
    {
        var cue = ShootAirportWindow(originalSlots, right);
        var playback = Prepare(OriginalGame.X1, "canonical-apu-v1", ("Common", 0x1B));
        Assert.True(playback.Play(cue));
        var channel = Assert.Single(channels, c => c.Playing);
        Assert.True(channel.ConsoleMuted);
        Assert.Equal(1, channel.Starts);
        Assert.Same(Assert.Single(prepared), channel.Stream.Source);
    }

    private static NativeSoundRequest ShootAirportWindow(bool originalSlots, bool right)
    {
        using var stage = new PackagedStage(originalSlots, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX1(5, 0);
        var game = stage.Game;
        for (int i = 0; i < 500 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        for (int i = 0; i < 120; i++)
            stage.Tick();

        // Move from READY to a firing position and let the camera scanner
        // create the actual pane. Only the east window is near the shards.
        game.Camera.FocusOn = null!;
        game.Camera.NoConstraints = true;
        game.Camera.StopMoving();
        game.Camera.LeftTop = (right ? 1750 : 1200, 512);
        game.Player.Origin = right ? (1852, 605) : (1356, 638);
        game.Player.SetStandState(Direction.RIGHT);
        game.Entities.OfType<CameraEventSpawner>().Single().RestartScan();
        game.CompleteGameplaySpawns();

        var requests = new List<NativeSoundRequest>();
        game.NativeSoundRequested += requests.Add;
        for (int t = 0; t < 24; t++)
        {
            stage.Tick(t is >= 5 and < 15 ? Keys.SHOT : Keys.NONE);
            if (t == 11)
                Assert.Equal(right, Assert.Single(game.Entities.OfType<X1AirportShatter>()).Visible);
        }
        var pane = requests.Where(r => r.Source == typeof(X1AirportGlass).FullName).ToArray();
        Assert.Equal(new[] { 0x11, 0x1B }, pane.Select(r => (int)r.Command));
        Assert.Equal(pane[0].Frame, pane[1].Frame);
        Assert.Equal("Common", pane[1].Context);
        return pane[1];
    }
}
