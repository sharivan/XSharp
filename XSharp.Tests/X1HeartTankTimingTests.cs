using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class PlayerWeaponSchedulingTests
{
    private void PrepareScreenClock()
    {
        var fading=typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!;
        if(fading.GetValue(engine)==null)fading.SetValue(engine,Activator.CreateInstance(fading.PropertyType));
        if(engine.RNG==null)typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine,new RNG());
    }
    private void AdvanceScreenClock()
    {
        PrepareScreenClock();
        typeof(BaseEngine).GetMethod("HandleScreenEffects",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(engine,null);
    }

    [Theory]
    [InlineData(1)] [InlineData(2)] [InlineData(4)] [InlineData(84)]
    public void ExplicitFreezeClockCompletesOnItsExactFollowingUpdate(int count)
    {
        int calls=0;
        engine.FreezeForUpdates(count,()=>calls++);
        for(int update=1;update<=count;update++)
        {
            Assert.True(engine.Freezing);
            AdvanceScreenClock();
            Assert.Equal(update==count?1:0,calls);
        }
        Assert.False(engine.Freezing);
        Assert.Throws<ArgumentOutOfRangeException>(()=>engine.FreezeForUpdates(0));
        Assert.Throws<ArgumentOutOfRangeException>(()=>engine.FreezeForUpdates(-1));
    }

    [Fact]
    public void LegacyFreezeAndIndefiniteFreezeKeepTheirExistingCounterConvention()
    {
        int calls=0;engine.Freeze(4,()=>calls++);
        for(int i=0;i<4;i++)AdvanceScreenClock();
        Assert.Equal(0,calls);Assert.True(engine.Freezing);
        AdvanceScreenClock();Assert.Equal(1,calls);Assert.False(engine.Freezing);
        engine.Freeze(0);
        for(int i=0;i<20;i++)AdvanceScreenClock();
        Assert.True(engine.Freezing);
    }

    [Fact]
    public void NativeX1HeartTicksAt84And88ThenRestoresActorsAndRngOn89WithoutMovingPlayer()
    {
        engine.PlayerProfile=PlayerProfile.X1Strict;
        Assert.True(engine.PlayerProfile.UseOriginalX1HeartTankTiming);
        player.Health=11;
        engine.HealthCapacity=16;
        PrepareScreenClock();
        using var trace=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/X1/iceless-heart.json")));
        var frames=trace.RootElement.GetProperty("frames").EnumerateArray().ToArray();
        engine.RNG.UpdateSeed((ushort)frames.Single(r=>r.GetProperty("frame").GetInt32()==229).GetProperty("rng").GetInt32());
        int draws=0;engine.RNG.Advanced+=(_,_)=>draws++;
        player.State = PlayerState.GOING_UP;
        player.Velocity = (-2, -1);
        var velocity = player.Velocity;
        engine.StartHeartTankAcquiring();
        Assert.Equal(PlayerState.HEART_HOLD, player.State);
        Assert.Equal(PlayerState.GOING_UP, player.X1SavedController);
        for(int update=1;update<=89;update++)
        {
            engine.BeginEntityUpdateFrame();
            engine.RNG.NextValue();
            AdvanceScreenClock();
            Assert.Equal(update<84?11:update<88?12:13,(int)player.Health);
            Assert.Equal(update<84?16:update<88?17:18,engine.HealthCapacity);
            Assert.Equal(update<89,engine.Freezing);
            Assert.Equal(update < 89 ? PlayerState.HEART_HOLD : PlayerState.GOING_UP, player.State);
            Assert.Equal(update < 89 ? (PlayerState?)PlayerState.GOING_UP : null, player.X1SavedController);
            Assert.Equal(velocity, player.Velocity);
            var native=frames.Single(r=>r.GetProperty("frame").GetInt32()==229+update);
            Assert.Equal(native.GetProperty("health").GetInt32(),(int)player.Health);
            Assert.Equal((ushort)native.GetProperty("rng").GetInt32(),engine.RNG.Value);
        }
        Assert.Equal(90,draws);
        engine.AdvanceEntityControllers(false);
        engine.CompleteEntityPostThink(player);
        Assert.Equal(0,player.Updates);
        Assert.Equal(new[]{"enemy"},order);
        order.Clear();
        engine.BeginEntityUpdateFrame();
        engine.AdvanceEntityControllers(false);
        Assert.Equal(1,player.Updates);
        Assert.Equal(new[]{"player","enemy"},order);
    }

    [Theory]
    [InlineData(31,12)] [InlineData(32,11)]
    public void NativeHeartRespectsTheOriginalCapacityLimit(int capacity,int expectedHealth)
    {
        engine.PlayerProfile=PlayerProfile.X1Strict;
        engine.HealthCapacity=capacity;player.Health=11;
        player.State = PlayerState.FALL;
        engine.StartHeartTankAcquiring();
        for(int i=0;i<84;i++)AdvanceScreenClock();
        Assert.Equal(expectedHealth,(int)player.Health);
        Assert.Equal(32,engine.HealthCapacity);
        if (capacity == 31)
        {
            Assert.Equal(PlayerState.HEART_HOLD, player.State);
            Assert.Equal(PlayerState.FALL, player.X1SavedController);
            AdvanceScreenClock();
        }
        Assert.Equal(PlayerState.FALL, player.State);
        Assert.Null(player.X1SavedController);
    }

    [Fact]
    public void X1ItemTimingIsNotEnabledByOtherPlayerBundles()
    {
        foreach(var p in new[]{PlayerProfile.Custom,PlayerProfile.X1,PlayerProfile.X2,PlayerProfile.X3})
            Assert.False(p.UseOriginalX1HeartTankTiming);
    }
}
