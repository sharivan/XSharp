using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3HeartTankReentersFallBeforeAcceptingAnotherShot(bool held)
    {
        var player = PrepareEquippedX3Arms();
        engine.PlayerProfile = PlayerProfile.X3;
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
        engine.HealthCapacity = player.Health = 20;
        Set("aliveEntities", new EntitySet<Entity>());
        var fading = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!;
        if (fading.GetValue(engine) == null)
            fading.SetValue(engine, Activator.CreateInstance(fading.PropertyType));
        if (engine.RNG == null)
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG());
        var screen = typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.Instance | BindingFlags.NonPublic)!;

        // Catfish heart 114..204. Translate away from the wall and preserve
        // the subpixels, outgoing terminal fall speed and dash carry.
        player.ClearFloorContact();
        player.Fall();
        player.Direction = Direction.RIGHT;
        player.Origin = new Vector(FixedSingle.FromSubpixels(37559), FixedSingle.FromSubpixels(42095));
        player.Velocity = (0, 5);
        player.SetAirSpeed(FixedSingle.FromSubpixels(885));
        player.RestoreNativeBusterCharge(new(201, 10, 1, 2, 6, 2, 2), 4);
        player.PushKeys(Keys.SHOT);
        var input = Keys.RIGHT | (held ? Keys.SHOT : Keys.NONE);
        var origin = player.Origin;
        engine.StartHeartTankAcquiring();
        for (int visit = 1; visit <= 90; visit++)
        {
            engine.BeginEntityUpdateFrame();
            screen.Invoke(engine, null);
            if (visit <= 89)
            {
                player.PushKeys(input);
                Assert.True(engine.Freezing || engine.IsPlayerUpdateHeld(player));
                Assert.Equal(origin, player.Origin);
                Assert.Equal(new Vector(0, 5), player.Velocity);
            }
            else
            {
                Assert.False(engine.Freezing || engine.IsPlayerUpdateHeld(player));
                player.Tick(input);
            }
        }
        var displacement = new Vector(FixedSingle.FromSubpixels(885), FixedSingle.FromSubpixels(64));
        Assert.Equal(displacement, player.Velocity);
        Assert.Equal(origin + displacement, player.Origin);
        Assert.True(player.AirPresentation is { Image: 0x19, Ticks: 3 });
        Assert.Equal(new SnesBusterChargeControl.State(201, held ? (byte)10 : (byte)0, 1, 2, 4,
            held ? (byte)2 : (byte)0, 2), player.NativeBusterChargeState);
        Assert.False(player.NativeArmFiringState.Active);
        Assert.Empty(engine.Entities.OfType<BusterWeapon>());
        engine.BeginEntityUpdateFrame();
        screen.Invoke(engine, null);
        Assert.False(engine.ResumingX3HeartTank);
        player.Tick(held ? Keys.RIGHT : Keys.RIGHT | Keys.SHOT);
        Assert.True(player.NativeArmFiringState.Active);
        Assert.Equal(!held, player.NativeArmFiringState.Second);
    }
}
