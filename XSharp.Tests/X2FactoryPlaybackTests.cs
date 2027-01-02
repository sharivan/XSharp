using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

public sealed partial class NativeEffectLevelTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ChargingOnTheIntroPlatformKeepsOneBeltAndOneCharge(bool originalSlots)
    {
        // First collect the game's own requests. The sandbox is disposed before
        // replay so the silent channel harness owns the singleton again.
        var requests = ReachFactoryPlatform(originalSlots);
        var playback = Prepare(OriginalGame.X2, "canonical-apu-v1",
            ("Song-19", 0x72), ("Common", 1), ("Common", 2), ("Common", 0x23));

        var beltSample = Assert.Single(prepared, cue => cue.Names.Contains("Native/X2/Song-19/72"));
        var explosionSample = Assert.Single(prepared, cue => cue.Names.Contains("Native/X2/Common/23"));

        // The unrestricted roster starts its third batch earlier. Here the
        // lemon hits an airborne Scrambler and its explosion also runs.
        int firstTriple = originalSlots ? 7 : 4;
        const int explosions = 2;
        var impacts = requests.Where(r => r.Command == 0x23).ToArray();
        Assert.Equal(explosions, impacts.Length);
        var shot = Assert.Single(requests, r => r.Command == 1);
        var charge = Assert.Single(requests, r => r.Command == 2);
        Assert.Equal(("Common", (int?)1), (shot.Context, shot.ChannelIndex));
        Assert.Equal(("Player", "Common", (int?)2, 0.5f), (charge.Source, charge.Context, charge.ChannelIndex, charge.CueGain));
        Assert.Equal(shot.Frame + 20, charge.Frame);
        int flight = originalSlots ? 0 : 7;
        Assert.Equal(shot.Frame + flight, impacts[0].Frame);
        Assert.Equal(shot.Frame + flight + 1, impacts[1].Frame);

        int retriggers = 0;
        foreach (var frame in requests.GroupBy(r => r.Frame))
        {
            foreach (var request in frame)
            {
                Assert.Equal(OriginalGame.X2, request.Game);
                Assert.True(playback.Play(request));
            }
            if (frame.All(r => r.Command is 1 or 0x23))
                continue;

            Assert.Equal(charge.Frame - 40 + 8 * retriggers, frame.Key);
            var belts = frame.Where(r => r.Command == 0x72).ToArray();
            Assert.Equal(retriggers >= firstTriple && retriggers < firstTriple + 6 ? 3 : 2, belts.Length);
            Assert.All(belts, belt =>
            {
                Assert.Equal(("Song-19", nameof(AssemblyBelt)), (belt.Context, belt.Source));
                Assert.Null(belt.ChannelIndex);
                Assert.Equal(1, belt.CueGain);
            });
            var machine = Assert.Single(channels.Skip(4), channel => channel.IsPlaying(beltSample));
            retriggers++;
            Assert.Equal(retriggers, machine.Starts);
            Assert.True(machine.ConsoleMuted);
            Assert.Equal(0.25f, machine.Volume * machine.PlaybackGain * machine.CueGain);

            var player = channels[2];
            Assert.Equal(frame.Key >= charge.Frame, player.Playing);
            if (player.Playing)
            {
                Assert.Equal(1, player.Starts);
                Assert.True(player.ConsoleMuted);
                Assert.Equal(0.125f, player.Volume * player.PlaybackGain * player.CueGain);
            }
        }
        Assert.Equal(19, retriggers);
        Assert.Equal(46 + explosions, requests.Count);
        Assert.Equal(1, channels[1].Starts);
        Assert.Equal(2, Assert.Single(channels.Skip(4), c => c.IsPlaying(explosionSample)).Starts);
    }

    private static List<NativeSoundRequest> ReachFactoryPlatform(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, nativeCameraBounds: true);
        stage.LoadX2(0, 1);
        var game = stage.Game;
        var x = game.Player;
        for (int i = 0; i < 500 && !(x.Alive && !x.PlayerSpawning && x.Landed); i++)
            stage.Tick();
        Assert.True(x.Alive && !x.PlayerSpawning && x.Landed);

        var requests = new List<NativeSoundRequest>();
        int previousX = 0, blocked = 0, holdJump = 0;
        // With free slots the Scrambler carries X across the factory sooner.
        // Wait at entry so it crosses the lemon instead of hitting X before
        // the stationary mix can be sampled. Keep a full 19 belt pulses.
        int start = originalSlots ? 1922 : 1962;
        // Clearing the walk restart on side contact shifts the approach.
        // The first stationary pulse is at 1922 and knockback at 2070.
        // Both stationary windows still include 19 pulses and six triples.
        int duration = originalSlots ? 148 : 152;
        for (int tick = 0; tick < start + duration; tick++)
        {
            // The seven Bar Waying bursts now consume their native random draws.
            // Keep the audio fixture deterministic without changing any requests:
            // free slots need the early approach that gives the airborne hit,
            // original slots use the pre-change seed on entry to the conveyor.
            if (tick == (originalSlots ? 1281 : 100))
                game.RNG.UpdateSeed((ushort)(originalSlots ? 19947 : 19706));

            // Leave the checkpoint, clear the three Bar Wayings, drop onto
            // the conveyor and wall jump onto the four-cell platform.
            int worldX = x.PixelOrigin.X.Floor();
            var keys = worldX < 6136 ? Keys.RIGHT : Keys.NONE;
            blocked = previousX == worldX ? blocked + 1 : 0;
            previousX = worldX;
            if (holdJump == 0 && x.Landed && worldX < 6120 &&
                (blocked >= 3 || worldX is >= 5408 and < 5440 or >= 6073 and < 6091))
                holdJump = 21;
            if (x.WallSliding && holdJump == 0 && tick % 7 == 0)
                holdJump = 23;
            if (holdJump > 0)
            {
                keys |= Keys.JUMP;
                holdJump--;
            }
            if ((worldX < 5340 && tick % 14 < 5) || tick >= start + 20)
                keys |= Keys.SHOT;

            if (!originalSlots && tick < 31) keys = Keys.NONE;
            if (tick == start)
                game.NativeSoundRequested += requests.Add;
            stage.Tick(keys);
            if (tick < start)
                continue;
            Assert.True(x.Alive && x.Landed && !x.InputLocked);
            Assert.Equal((6136, 879), (x.PixelOrigin.X.Floor(), x.PixelOrigin.Y.Floor()));
            Assert.Equal((6008, 768), (game.Camera.LeftTop.X.Floor(), game.Camera.LeftTop.Y.Floor()));
            if (tick == start + (originalSlots ? 144 : 146))
                Assert.Contains(game.Entities.OfType<Scrambler>(), robot => robot.Alive && robot.OnConveyor &&
                    robot.PixelOrigin.X.Floor() == 6145 && robot.PixelOrigin.Y.Floor() == 945);
        }
        // The next update in the original roster starts knockback. Do not
        // count that impact as a stationary belt or a charge cancellation.
        if (originalSlots)
        {
            game.NativeSoundRequested -= requests.Add;
            stage.Tick(Keys.SHOT);
            Assert.Equal(PlayerState.TAKING_DAMAGE, x.State);
            Assert.False(x.Landed);
        }
        return requests;
    }
}
