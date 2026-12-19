using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ScramblerReviewTests
{
    private static readonly Vector Target = new(300, 365);
    private static CollisionData Air(Vector _) => CollisionData.NONE;
    private static ushort NoDraw() => throw new InvalidOperationException("Unexpected random draw.");

    [Fact]
    public void BodyAttackUsesTheNativeFrameListAndOneHitPoint()
    {
        Assert.Equal(0x0A, Scrambler.Data.Art.EventId);
        Assert.Equal(1, Scrambler.Data.Profile.Health);
        Assert.Equal(1, Scrambler.Data.Profile.Damage);
        Assert.Equal(EnemyAttack.None, Scrambler.Data.Profile.Attack);
        Assert.True(Scrambler.Data.HasNativeAnimation);
    }

    [Fact]
    public void OrdinarySpawnsStopAtThreeAndThePlacementFlagIsDecodedAtImport()
    {
        Assert.True(Scrambler.AcceptPopulation(2));
        Assert.False(Scrambler.AcceptPopulation(3));
        var decode = Scrambler.Data.PlacementParameters;
        object ordinary = decode(0, Target);
        object special = decode(0x40, Target);
        var flag = ordinary.GetType().GetProperty(nameof(Scrambler.BypassPopulationLimit))!;
        Assert.False(Assert.IsType<bool>(flag.GetValue(ordinary)));
        Assert.True(Assert.IsType<bool>(flag.GetValue(special)));
    }

    [Fact]
    public void FiveDebrisPiecesUseGroupSixAndTwoDrawsEach()
    {
        Assert.Equal(new[] { 19, 19, 18, 18, 17 }, Enumerable.Range(1, 5).Reverse().Select(ScramblerFragment.FrameFor));
        var values = new Queue<ushort>(new ushort[] { 14, 2 });
        Assert.Equal(new Vector(2, -4), ScramblerFragment.Launch(values.Dequeue));
        Assert.Empty(values);
    }

    [Fact]
    public void AllocationRetriesAndTheVisibilityGateUsesThePreviousDrawWindow()
    {
        var m = new ScramblerMotion((100.25, 200.5));
        m.Advance((100, 264), false, false, NoDraw, Air);
        Assert.Equal((0, 0, 15), ((int)m.State, (int)m.Step, (int)m.Animation.Remaining));
        m.Advance((100, 264), false, true, NoDraw, Air);
        Assert.Equal(2, m.State);
        m.Advance((100, 264), false, false, NoDraw, Air);
        Assert.Equal(new Vector(0, -1), m.Velocity);
        m.Advance((100, 128), false, false, NoDraw, Air);
        Assert.Equal(2, m.Step);
        m.Advance((100, 128), true, false, NoDraw, Air);
        Assert.Equal(4, m.Step);
        Assert.Equal(new Vector(100.25, 200.5), m.Origin);
        // Equality still moves. The target sampled at setup remains fixed.
        m.Advance((100, 128), true, false, NoDraw, Air);
        Assert.Equal(new Vector(100.25, 199.5), m.Origin);
        m.Advance((100, 128), true, false, NoDraw, Air);
        Assert.Equal(4, m.State);
        Assert.Equal(new Vector(100.25, 199.5), m.Origin);
    }

    private static ScramblerMotion BeforeDive()
    {
        var m = new ScramblerMotion((300, 300));
        for (int i = 0; i < 24; i++)
            m.Advance(Target, true, true, NoDraw, Air);
        return m;
    }

    [Fact]
    public void OpeningMarkerIsObservedBeforeAdvanceAndLaunchDoesNotAlsoIntegrate()
    {
        var m = BeforeDive();
        Assert.Equal(4, m.Animation.Frame);
        Assert.Equal(32, m.Animation.Remaining);
        Assert.Equal(2, m.Step);
        Assert.Equal(new Vector(300, 294.375), m.Origin);
        Assert.False(m.Expanded);
        m.Advance(Target, true, true, NoDraw, Air);
        Assert.Equal(4, m.Step);
        Assert.Equal(31, m.Animation.Remaining);
        Assert.Equal(new Vector(300, 295.25), m.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(20), FixedSingle.FromSubpixels(1663)), m.Velocity);
        Assert.True(m.Expanded);
        m.Advance(Target, true, true, NoDraw, Air);
        Assert.Equal(FixedSingle.FromSubpixels(1599), m.Velocity.Y);
        Assert.Equal(new Vector(300, 295.25) + m.Velocity, m.Origin);
    }

    [Theory]
    [InlineData(0, 0, 0, 20, 1663)]
    [InlineData(64, 64, 0, 264, 1642)]
    [InlineData(-64, 64, 0, -264, 1642)]
    [InlineData(384, 64, 383, 1176, 1176)]
    [InlineData(384, 64, 384, -1176, 1176)]
    [InlineData(-384, 64, -384, -1176, 1176)]
    [InlineData(-384, 64, -385, 1176, 1176)]
    public void BallisticSearchAndAsymmetricAnchorLimits(int dx, int dy, int offset, int x, int y)
    {
        Assert.Equal((x, y), ScramblerMotion.Aim(dx, dy, offset));
    }

    [Theory]
    [InlineData(false, 8)]
    [InlineData(true, 6)]
    public void ContactAloneAddsTwoSpinCyclesBeforeClosing(bool touched, int state)
    {
        var m = BeforeDive();
        m.Advance(Target, true, true, NoDraw, Air);
        if (touched)
            m.RegisterContact();
        for (int i = 0; i < 100 && m.State == 4; i++)
            m.Advance(Target, true, true, NoDraw, Air);
        Assert.Equal(state, m.State);
        if (touched)
        {
            for (int i = 0; i < 95; i++)
                m.Advance(Target, true, true, NoDraw, Air);
            Assert.Equal(6, m.State);
            Assert.Equal(1, m.Animation.Remaining);
            Assert.True(m.Animation.EndMarker);
            m.Advance(Target, true, true, NoDraw, Air);
            Assert.Equal(8, m.State);
        }
        for (int i = 0; i < 46; i++)
            m.Advance(Target, true, true, NoDraw, Air);
        Assert.Equal(2, m.Animation.Id);
        Assert.True(m.Expanded);
        int draws = 0;
        m.Advance(Target, true, true, () => { draws++; return 0x90; }, Air);
        Assert.Equal(1, draws);
        Assert.Equal(32, m.Wait);
        Assert.False(m.Expanded);
        Assert.Equal((FixedSingle)0.25, m.Velocity.X);
        for (int i = 0; i < 31; i++)
            m.Advance(Target, true, true, NoDraw, Air);
        Assert.Equal(1, m.Wait);
        Assert.Equal(8, m.State);
        m.Advance(Target, true, true, NoDraw, Air);
        Assert.Equal(4, m.State);
        Assert.Equal(0, m.Step);
    }

    [Fact]
    public void SolidCeilingStopsTheInitialClimbAndKeepsItsFractions()
    {
        var m = new ScramblerMotion((80.25, 108.5));
        for (int i = 0; i < 4; i++)
            m.Advance((80, 128), true, true, NoDraw, p => p.Y < 80 ? CollisionData.SOLID : CollisionData.NONE);
        Assert.Equal(4, m.State);
        Assert.Equal(new Vector(80.25, 108.5), m.Origin);
    }

    [Fact]
    public void DamageZonesUseTheNarrowStemAndCrossbarOnlyAfterLaunch()
    {
        var m = BeforeDive();
        Assert.False(m.Overlaps(new Box(320, 290, 1, 1)));
        Assert.True(m.Overlaps(new Box(300, 290, 1, 1)));
        m.Advance(Target, true, true, NoDraw, Air);
        Assert.True(m.Overlaps(new Box(320, 290, 1, 1)));
        Assert.True(m.Overlaps(new Box(300, 276, 1, 1)));
        Assert.False(m.Overlaps(new Box(320, 276, 1, 1)));
    }

    [Fact]
    public void RotorFollowsIntegerCoordinatesThenRisesIndependently()
    {
        var rotor = new ScramblerRotorMotion((90.5, 100.25));
        Assert.Equal(16, rotor.Animation.Frame);
        rotor.Advance((101.25, 108.5));
        Assert.Equal(new Vector(101.5, 108.25), rotor.Origin);
        Assert.Equal(15, rotor.Animation.Frame);
        rotor.Advance(null);
        Assert.Equal(new Vector(101.5, 108.25), rotor.Origin);
        Assert.Equal(Vector.NULL_VECTOR, rotor.Velocity);
        rotor.Advance(null);
        Assert.Equal(new Vector(101.5, 108.1875), rotor.Origin);
        Assert.Equal(new Vector(0, -0.0625), rotor.Velocity);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X2ScramblerReviewTests_SpawnsOneRotorAndBreaksIntoFiveFragmentsWithoutFiring()
    {
        Prepare(typeof(Scrambler));
        var explosion = new MemorySheet();
        var sequence = explosion.AddFrameSquence("Explosion");
        sequence.AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["Explosion"] = sheets.Count;
        sheets.Add(explosion);
        var body = Assert.IsType<Scrambler>(Spawn(typeof(Scrambler)));
        body.SmallHealthDropOdd = body.SmallAmmoDropOdd = body.BigHealthDropOdd = body.BigAmmoDropOdd = body.LifeUpDropOdd = 0;
        body.NothingDropOdd = 100;
        Assert.False(body.UsesGenericController);
        for (int update = 0; update < 8; update++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }
        Assert.Single(engine.Entities.OfType<ScramblerRotor>());
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        body.Break();
        Assert.True(body.MarkedToRemove);
        Assert.Single(engine.Entities.OfType<ExplosionEffect>());
        Assert.Equal(5, engine.Entities.OfType<ScramblerFragment>().Count());
    }
}
