using XSharp.Bosses.X3;
using static XSharp.Bosses.X3.GravityBeetleControl;
using static XSharp.Bosses.X3.GravityBeetlePose;
using Xunit;

namespace XSharp.Tests;

public class X3GravityBeetlePoseTests
{
    private static readonly Input Left = new((16, 152));

    [Fact]
    public void PlacementSelectsTheFallingPoseOneUpdateBeforeDrawingIt()
    {
        var body = new GravityBeetleControl((192, 152));
        Assert.Equal(-1, BodyFrame(body));
        body.Tick(Left with { PlayerGrounded = true, EntryBlocked = true });
        Assert.Equal(-1, BodyFrame(body));
        body.Tick(Left with { PlayerGrounded = true });
        Assert.Equal(7, body.Pose);
        Assert.Equal(-1, BodyFrame(body));

        body.Tick(Left);
        Assert.Equal(254, body.FrameTicks);
        Assert.Equal(7, BodyFrame(body));

        // A long descent can wrap the same script back to 255 without hiding the body.
        Advance(body, 254);
        Assert.Equal(Phase.Descending, body.State);
        Assert.Equal(255, body.FrameTicks);
        Assert.Equal(7, BodyFrame(body));
    }

    [Fact]
    public void FieldTurnsTwiceThenReusesTheReleasePoseWithoutAnotherMarker()
    {
        var body = ChooseAttack(seed: 1, damage: 17);
        Assert.Equal(Phase.GravityField, body.State);
        Assert.Equal(5, body.Script);
        Assert.Equal(0, BodyFrame(body));

        Advance(body, 18);
        for (int age = 18; age < 58; age++)
        {
            Assert.Equal(27 + (age - 18) / 2 % 10, BodyFrame(body));
            body.Tick(Left);
        }
        Assert.Equal(3, BodyFrame(body));
        Advance(body, 8);
        Assert.Equal(18, BodyFrame(body));
        Assert.True(body.ReleaseMarker);
        Assert.Equal(ShotKind.Field, body.Tick(Left).Shot!.Value.Kind);

        Advance(body, 5);
        Assert.Equal(37, BodyFrame(body));
        Advance(body, 36);
        Assert.Equal(18, BodyFrame(body));
        Assert.False(body.ReleaseMarker);
        Assert.Null(body.Tick(Left).Shot);
    }

    [Fact]
    public void DashStopChangesItsImageWhileStillInTheSamePhase()
    {
        var body = ChooseAttack(seed: 0, damage: 0);
        Advance(body, 69);
        Assert.Equal(24, BodyFrame(body));
        body.Tick(Left);
        Assert.Equal(25, BodyFrame(body));
        body.Tick(Left with { Wall = true });
        Assert.Equal(20, BodyFrame(body));
        Advance(body, 3);
        Assert.Equal(Phase.DashStop, body.State);
        Assert.Equal(19, BodyFrame(body));
    }

    [Theory]
    [InlineData(5, Phase.Stunned, 253)]
    [InlineData(32, Phase.Defeated, 254)]
    public void WeaknessAndDefeatShareAnImageButOnlyDefeatFreezesItsClock(
        int damage, Phase state, int remaining)
    {
        var body = Ready();
        body.Tick(Left with { Hit = new ResolvedHit(0x14, damage) });
        Assert.Equal(state, body.State);
        Assert.Equal(254, body.FrameTicks);
        Assert.Equal(20, BodyFrame(body));
        body.Tick(Left);
        Assert.Equal(remaining, body.FrameTicks);
        Assert.Equal(20, BodyFrame(body));
    }

    private static GravityBeetleControl Ready()
    {
        var body = new GravityBeetleControl((192, 152)) { RandomSeed = 1 };
        body.Tick(Left with { PlayerGrounded = true });
        Advance(body, 8 + 61);
        body.Tick(Left with { Grounded = true, ResolvedOrigin = (208, 152) });
        Advance(body, 20 + 88 + 1 + 66);
        Assert.Equal(Phase.Ready, body.State);
        return body;
    }

    private static GravityBeetleControl ChooseAttack(ushort seed, int damage)
    {
        var body = Ready();
        body.Tick(Left with { Hit = damage > 0 ? new ResolvedHit(1, damage) : null });
        Advance(body, 48);
        body.Tick(Left with { Grounded = true, ResolvedOrigin = (128, 152) });
        Advance(body, 17);
        body.RandomSeed = seed;
        body.Tick(Left);
        return body;
    }

    private static void Advance(GravityBeetleControl body, int count)
    {
        for (int i = 0; i < count; i++)
            body.Tick(Left);
    }
}
