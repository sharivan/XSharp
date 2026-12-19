using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public class X2RightodReviewTests
{
    private static readonly Vector Home = new(0xC00, 100);
    private static readonly Vector East = new(0xC80, 100);

    private static RightodMotion Open()
    {
        var body = new RightodMotion();
        for (int tick = 0; tick < 56; tick++)
            body.Step(Home, East, RightodWeather.Rain);
        Assert.Equal(RightodPhase.Opening, body.Phase);
        Assert.Equal(58, body.Frame);
        body.Step(Home, East, RightodWeather.Rain);
        Assert.Equal(RightodPhase.Hunting, body.Phase);
        Assert.Equal(55, body.Frame);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        return body;
    }

    [Fact]
    public void TheSeedWaitsForWeatherBeforeAdvancingItsOpeningScript()
    {
        var body = new RightodMotion();
        for (int i = 0; i < 80; i++)
            body.Step(Home, East, RightodWeather.Dormant);
        Assert.Equal(RightodPhase.Waiting, body.Phase);
        Assert.Equal(60, body.Frame);
        body.Step(Home, East, RightodWeather.Clear);
        Assert.Equal(RightodPhase.Opening, body.Phase);
        for (int i = 0; i < 47; i++)
            body.Step(Home, East, RightodWeather.Clear);
        Assert.Equal(60, body.Frame);
        body.Step(Home, East, RightodWeather.Clear);
        Assert.Equal(58, body.Frame);
    }

    [Theory]
    [InlineData(0xB87, false)]
    [InlineData(0xB88, true)]
    [InlineData(0x12EF, true)]
    [InlineData(0x12F0, false)]
    public void OnlyTheNativeWeatherCorridorAllowsPursuit(int x, bool inside)
    {
        var body = Open();
        body.Step((x, 100), (x + 100, 100), RightodWeather.Clear);
        if (inside)
        {
            Assert.Equal(RightodPhase.Hunting, body.Phase);
            Assert.Equal(new Vector(1.5, 0), body.Velocity);
            return;
        }
        Assert.Equal(RightodPhase.Leaving, body.Phase);
        Assert.False(body.Moving);
        body.Step(Home, East, RightodWeather.Clear);
        Assert.False(body.Moving);
        body.Step(Home, East, RightodWeather.Clear);
        Assert.True(body.Moving);
        Assert.Equal(new Vector(0, -2), body.Velocity);
    }

    [Fact]
    public void PursuitReaimsAfterFifteenUpdatesEvenDuringTheRainTransition()
    {
        var body = Open();
        body.Step(Home, East, RightodWeather.Rain);
        for (int i = 0; i < 14; i++)
            body.Step(Home, (0xB90, 100), RightodWeather.Rain);
        Assert.Equal(new Vector(1.5, 0), body.Velocity);
        body.Step(Home, (0xB90, 100), RightodWeather.Rain);
        Assert.Equal(new Vector(-1.5, 0), body.Velocity);
        for (int i = 16; i < 35; i++)
            body.Step(Home, East, RightodWeather.Rain);
        Assert.False(body.Charged);
        Assert.Equal(74, body.Frame);
        body.Step(Home, East, RightodWeather.Rain);
        Assert.True(body.Charged);
        Assert.Equal(22, body.Frame);
    }

    [Fact]
    public void DiagonalSpeedUsesTheSignedQuarterSubtraction()
    {
        var body = Open();
        body.Step(Home, (0xB80, 228), RightodWeather.Clear);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(-270), FixedSingle.FromSubpixels(270)), body.Velocity);
    }

    [Fact]
    public void TwentyDirectionChangesReleaseTheLeechAndGravityStartsOnTheSeventeenthLaunchUpdate()
    {
        var body = Open();
        body.Step(Home, Home, RightodWeather.Clear, canAttach: true);
        Assert.False(body.Moving);
        for (int tick = 1; tick < 20; tick++)
            body.Step(Home, Home, RightodWeather.Clear, struggled: true);
        Assert.True(body.Attached);
        body.Step(Home, Home, RightodWeather.Clear, struggled: true);
        Assert.Equal(RightodPhase.Releasing, body.Phase);
        for (int i = 0; i < 16; i++)
        {
            body.Step(Home, Home, RightodWeather.Clear, facingRight: true);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(-361), FixedSingle.FromSubpixels(-361)), body.Velocity);
        }
        body.Step(Home, Home, RightodWeather.Clear);
        Assert.Equal(FixedSingle.FromSubpixels(-297), body.Velocity.Y);
        body.Land();
        Assert.Equal(RightodPhase.Recovering, body.Phase);
        Assert.False(body.Attached);
    }

    [Fact]
    public void ReleasingAnUnchargedLeechRequiresFoldingAndSixtyRecoveryTicks()
    {
        var body = Open();
        body.Step(Home, Home, RightodWeather.Clear, canAttach: true);
        body.Step(Home, null, RightodWeather.Clear);
        body.Step(Home, null, RightodWeather.Clear);
        Assert.Equal(RightodPhase.Thrown, body.Phase);
        body.Land();
        body.Step(Home, East, RightodWeather.Clear);
        body.Step(Home, East, RightodWeather.Clear);
        Assert.Equal(59, body.Frame);
        for (int i = 0; i < 38; i++)
            body.Step(Home, East, RightodWeather.Clear);
        Assert.Equal(RightodPhase.Recovering, body.Phase);
        body.Step(Home, East, RightodWeather.Clear);
        Assert.Equal(60, body.Frame);
        for (int i = 0; i < 59; i++)
            body.Step(Home, East, RightodWeather.Clear);
        Assert.Equal(RightodPhase.Cooling, body.Phase);
        body.Step(Home, East, RightodWeather.Clear);
        Assert.Equal(RightodPhase.Resting, body.Phase);
        body.Step(Home, East, RightodWeather.Dormant);
        Assert.Equal(RightodPhase.Resting, body.Phase);
        body.Step(Home, East, RightodWeather.Clear);
        Assert.Equal(RightodPhase.Seed, body.Phase);
    }

    [Fact]
    public void StruggleWindowExpiresBeforeTheLastInputIsCounted()
    {
        var body = Open();
        body.Step(Home, Home, RightodWeather.Clear, canAttach: true);
        for (int i = 1; i <= 128; i++)
            body.Step(Home, Home, RightodWeather.Clear, struggled: i <= 19 || i == 128);
        Assert.True(body.Attached);
        for (int i = 1; i < 20; i++)
            body.Step(Home, Home, RightodWeather.Clear, struggled: true);
        Assert.True(body.Attached);
        body.Step(Home, Home, RightodWeather.Clear, struggled: true);
        Assert.Equal(RightodPhase.Releasing, body.Phase);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X2RightodReviewAlignsTheNewSeedToTheGround()
    {
        Prepare(typeof(Rightod));
        Floor();
        var enemy = engine.Entities.Create<Rightod>(new { Origin = new Vector(100, 182) }).Target;
        enemy.Spawn();
        enemy.CreateResources();
        enemy.NotifySpawn();
        enemy.PostSpawn();
        Assert.Equal(new Vector(100, 179), enemy.Origin);
        Assert.Equal(60, enemy.CurrentAnimation.CurrentFrame);
        Assert.False(enemy.MarkedToRemove);
    }

    [Fact]
    public void X2RightodReviewUsesItsOwnFramesAndDoesNotInvokeTheGenericGrabOrBeam()
    {
        Prepare(typeof(Rightod));
        var enemy = (Rightod) Spawn(typeof(Rightod));
        Assert.False(enemy.UsesGenericController);
        Assert.False(enemy.Definition.Profile.Grab);
        Assert.Equal(EnemyAttack.None, enemy.Definition.Profile.Attack);
        Assert.Equal("Original", enemy.CurrentAnimationName);
        Assert.True(enemy.ReflectCrystalHunter);
        Assert.Equal(1, (int) enemy.Health);
        Assert.Equal(0, (int) enemy.ContactDamage);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }
}
