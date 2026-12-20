using System.Reflection;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void OnlyTheCaptorCanReleaseIntoFallOrAwardEnergy()
    {
        var owner = Captor();
        var intruder = Captor();
        var player = CapturePlayer();
        player.Velocity = (3, -2);
        Assert.True(player.TryCapture(owner));
        Assert.False(player.DamageCapturedWithEnergy(intruder, 1, out _));
        Assert.False(player.ReleaseCaptureIntoFall(intruder));
        Assert.True(player.DamageCapturedWithEnergy(owner, 1, out var energyCue));
        Assert.Null(energyCue);
        Assert.Equal((FixedSingle)15, player.Health);
        Assert.True(player.ReleaseCaptureIntoFall(owner));
        Assert.False(player.IsCaptured);
        Assert.True(player.Falling);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
    }

    [Fact]
    public void AuthorizedCapturedDamageDebitsHpWithoutHurtPoseKnockbackOrAudio()
    {
        var owner=Captor();var player=CapturePlayer();
        Assert.True(player.TryCapture(owner));
        player.SetCapturedPose(owner,(160,96),true,true);
        var sounds=new List<XSharp.Engine.Sound.NativeSoundRequest>();engine.NativeSoundRequested+=sounds.Add;
        var damage=typeof(Player).GetMethod("DamageCaptured",BindingFlags.Public|BindingFlags.Instance);
        Assert.NotNull(damage);
        var state=player.CurrentStateID;
        Assert.True((bool)damage.Invoke(player,[owner,(FixedSingle)2])!);
        Assert.Equal((FixedSingle)14,player.Health);
        Assert.Equal(state,player.CurrentStateID);
        Assert.Equal(Vector.NULL_VECTOR,player.Velocity);
        Assert.True(player.IsCaptured);Assert.False(player.Visible);Assert.False(player.TakingDamage);
        Assert.Empty(sounds);
    }
    [Theory]
    [InlineData(true)] [InlineData(false)]
    public void CapturedDamageCannotBypassGodModeOrNoClip(bool god)
    {
        var owner=Captor();var player=CapturePlayer();Assert.True(player.TryCapture(owner));
        if(god)player.GodMode=true;else player.NoClip=true;
        Assert.False(player.DamageCaptured(owner,2));Assert.Equal((FixedSingle)16,player.Health);
        player.Tick(XSharp.Engine.Keys.NONE);Assert.False(player.IsCaptured);
    }
    [Fact]
    public void CapturedDamageRequiresTheLiveOwnerAndLethalDamageRestoresVisibilityBeforeDeath()
    {
        var owner=Captor();var intruder=Captor();var player=CapturePlayer();
        Assert.True(player.TryCapture(owner));player.SetCapturedPose(owner,(160,96),true,false);
        Assert.False(player.DamageCaptured(intruder,2));Assert.Equal((FixedSingle)16,player.Health);
        Assert.False(player.DamageCaptured(owner,0));
        Assert.True(player.DamageCaptured(owner,16));Assert.True(player.Dying);
        Assert.False(player.IsCaptured);Assert.True(player.Visible);Assert.False(player.Static);
    }
}
