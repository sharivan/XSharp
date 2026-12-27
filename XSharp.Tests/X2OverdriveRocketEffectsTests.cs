using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class RocketClock : Entity, ILogicClockSource
    {
        public byte LogicCounter { get; set; }
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    // X2 USA $01:CC61, $01:CD10 and $08:E10B. The original white.csv rows
    // start with $1234 after braking. Only the rocket is stepped from here.
    [Theory]
    [InlineData(1, 16, 36, 0xC6AB, "26262326")]
    [InlineData(0, 15, 33, 0xC4AB, "262623")]
    [InlineData(254, 16, 36, 0xC6AB, "23232326")]
    public void OverdriveRocketWhiteRequestsUseTheLayoutClockAndTransferBeforeTheLastCue(
        int firstTick, int effects, int draws, int finalSeed, string commands)
    {
        PrepareEventSpawning();
        PrepareFacingSprite<ExplosionEffect>("Explosion", "Explosion", 9);
        Set("cameraConstraints", new List<Vector>());
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!.SetValue(engine, new FadingControl());
        foreach (var type in new[] { typeof(OverdriveRocket), typeof(RocketClock) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new PrecacheAction(type) { Called = true };
        var player = Target();
        player.Origin = (7822, 4972);
        engine.Camera.SetOrigin(7679 + 128, 4864 + 128, false);
        var clock = engine.Entities.Create<RocketClock>().Target;
        var rocket = engine.Entities.Create<OverdriveRocket>().Target;
        clock.Alive = rocket.Alive = true;
        var rider = new OverdriveRocketControl.Input(7784, 4972, 7680, 1, OnLaunchPad: true);
        rocket.Control.Initialize((7424, 5040));
        for (int i = 0; i < 1 + 33 + 1 + 120 + 511; i++) rocket.Control.Advance(rider);
        Assert.Equal(OverdriveRocketControl.State.Whitening, rocket.Control.Mode);
        rocket.Origin = rocket.Control.Origin;

        var think = typeof(OverdriveRocket).GetMethod("OnThink", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var expected = new RNG(0x1234);
        engine.RNG.UpdateSeed(0x1234);
        int actualDraws = 0;
        engine.RNG.Advanced += (_, _) => actualDraws++;
        var cues = new List<byte>();
        engine.NativeSoundRequested += request =>
        {
            // $01:CC95 installs the arena coordinates before the final masked call.
            Assert.Equal(rocket.Control.Visible ? new Vector(7822, 4972) : new Vector(6127, 96), player.Origin);
            Assert.Equal(expected.Value, engine.RNG.Value);
            cues.Add(request.Command);
        };
        var positions = new List<Vector>();
        for (int visit = 1; visit <= 64; visit++)
        {
            clock.LogicCounter = unchecked((byte)(firstTick + visit - 1));
            bool command = visit >= 3 && clock.LogicCounter % 16 == 0;
            int previousCues = cues.Count;
            if (command) expected.NextValue();
            think.Invoke(rocket, null);
            Assert.Equal(previousCues + (command ? 1 : 0), cues.Count);
            if (visit >= 3 && clock.LogicCounter % 4 == 0)
                positions.Add(new Vector(7808 - 32 + (expected.NextValue() & 63),
                    2686 - 64 + (expected.NextValue() & 127)));
            Assert.Equal(expected.Value, engine.RNG.Value);
            Assert.Equal(positions, engine.Entities.OfType<ExplosionEffect>().Select(effect => effect.Origin));
            Assert.Equal(visit < 64, rocket.BackgroundVisible);
            Assert.Equal(visit < 64, rocket.ControlsBackground);
        }
        Assert.Equal(Convert.FromHexString(commands), cues);
        Assert.Equal(effects, positions.Count);
        Assert.Equal(draws, actualDraws);
        Assert.Equal(finalSeed, engine.RNG.Value);
        Assert.Equal(new Vector(6127, 96), player.Origin);
        Assert.Equal(new Vector(5984, 0), engine.Camera.LeftTop);
    }
}
