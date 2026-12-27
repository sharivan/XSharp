using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.X3;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class MovieSceneActorsX3Tests
{
    private static JsonElement Describe(Entity actor) =>
        JsonSerializer.SerializeToElement(MovieSceneActors.Describe(OriginalGame.X3, actor),
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

    [Theory]
    [InlineData(false, false, 0x0D, 0, 0)]
    [InlineData(true, false, 0x16, 0, 360)]
    [InlineData(true, true, 0x21, 12, 180)]
    public void ShieldUsesActorDispatchAndControllerClockWithoutAdvancing(
        bool charged, bool detached, int dispatch, int phase, int timer)
    {
        var weapon = new X3FrostShieldWeapon { Alive = true, Charged = charged, Detached = detached };
        var before = Describe(weapon);
        Assert.Equal(dispatch, before.GetProperty("dispatch").GetInt32());
        Assert.Equal(JsonValueKind.Null, before.GetProperty("routine").ValueKind);
        // Initialize the numerical control only. The sprite has no sheet or animation.
        var field = typeof(X3FrostShieldWeapon).GetField(charged ? "charge" : "normal",
            BindingFlags.NonPublic | BindingFlags.Instance)!;
        if (charged)
            ((X3ChargedFrostShieldControl)field.GetValue(weapon)!).Begin((100, 110), true, detached);
        else
            ((X3FrostShieldControl)field.GetValue(weapon)!).Begin((100, 110), true, 0, true);
        var state = Describe(weapon);
        Assert.Equal(2, state.GetProperty("routine").GetInt32());
        Assert.Equal(phase, state.GetProperty("phase").GetInt32());
        Assert.Equal(timer, state.GetProperty("timer").GetInt32());
        Assert.True(state.GetProperty("animationRemaining").GetInt32() > 0);
        Assert.Equal(state.GetRawText(), Describe(weapon).GetRawText());
    }

    [Fact]
    public void DynamicPropertySelectorEncodesAxisAndProperty()
    {
        var trigger = new ChangeDynamicPropertyTrigger
        {
            Alive = true, Property = DynamicProperty.PALETTE, Forward = 2, Backward = 4,
            Orientation = SplitterTriggerOrientation.VERTICAL
        };
        Assert.Equal(0x17, Describe(trigger).GetProperty("dispatch").GetInt32());
        trigger.Orientation = SplitterTriggerOrientation.HORIZONTAL;
        Assert.Equal(0x1A, Describe(trigger).GetProperty("dispatch").GetInt32());
    }

    [Fact]
    public void EnemyControllerFieldsComeFromTheOptionalActors()
    {
        var crab = new Crablaster { Alive = true };
        var gun = new HeadGunner { Alive = true };
        var sensor = new Trapper { Alive = true };
        Assert.Equal(crab.ActionCode, Describe(crab).GetProperty("action").GetInt32());
        Assert.Equal(gun.AttackTicks, Describe(gun).GetProperty("attackTicks").GetInt32());
        Assert.Equal(sensor.ScanTicks, Describe(sensor).GetProperty("scanTicks").GetInt32());
        Assert.Equal(1, Describe(new CrablasterShot { Alive = true, Side = 0 }).GetProperty("variant").GetInt32());
        Assert.Equal(0, Describe(new CrablasterShot { Alive = true, Side = -1 }).GetProperty("variant").GetInt32());
    }
}
