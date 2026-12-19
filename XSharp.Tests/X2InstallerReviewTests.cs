using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2InstallerReviewTests
{
    [Fact]
    public void EntranceRequiresPassingTheGateAndDoesNotIntegrateTheSetupUpdates()
    {
        var motion = new InstallerMotion();
        motion.Reset(InstallerPattern.EntranceStack, (1816, 424));
        motion.Advance(1760);
        Assert.Equal(InstallerPhase.Waiting, motion.Phase);
        motion.Advance(1761);
        Assert.Equal(InstallerPhase.Preparing, motion.Phase);
        Assert.Equal(Vector.NULL_VECTOR, motion.Velocity);
        motion.Advance(1760);
        Assert.Equal(InstallerPhase.Right, motion.Phase);
        Assert.Equal(new Vector(1816, 424), motion.Origin);
        Assert.Equal(new Vector(2.5, 0), motion.Velocity);

        for (int move = 0; move < 64; move++)
            motion.Advance(1760);
        Assert.Equal(new Vector(1976, 424), motion.Origin);
        Assert.Equal(InstallerPhase.Right, motion.Phase);
        motion.Advance(1760);
        Assert.Equal(new Vector(1976.5, 424), motion.Origin);
        Assert.Equal(InstallerPhase.StartPause, motion.Phase);
        for (int wait = 0; wait < 8; wait++)
        {
            motion.Advance(1760);
            Assert.Equal(InstallerPhase.Pausing, motion.Phase);
            Assert.Equal(new Vector(1976.5, 424), motion.Origin);
        }
        motion.Advance(1760);
        Assert.Equal(InstallerPhase.Preparing, motion.Phase);
        motion.Advance(1760);
        Assert.Equal(new Vector(0, 2), motion.Velocity);
        Assert.Equal(new Vector(1976.5, 424), motion.Origin);
        motion.Advance(1760);
        Assert.Equal(new Vector(0, 2.25), motion.Velocity);
        Assert.Equal(new Vector(1976.5, 426.25), motion.Origin);

        for (int move = 1; move < 13; move++)
            motion.Advance(1760);
        Assert.Equal(new Vector(1976.5, 472.75), motion.Origin);
        Assert.Equal(InstallerPhase.Falling, motion.Phase);
        motion.Advance(1760);
        Assert.Equal(new Vector(1976.5, 472.25), motion.Origin);
        Assert.Equal(new Vector(0, 5.5), motion.Velocity);
        Assert.Equal(InstallerPhase.StartLock, motion.Phase);
        Assert.Equal(0, motion.Frame);

        for (int update = 0; update <= 10; update++)
        {
            var result = motion.Advance(1760);
            Assert.Equal(update == 0, result.Impact);
            Assert.False(result.Replaced);
            Assert.Equal(3 + System.Math.Min(4, update / 2), motion.Frame);
            Assert.Equal(new Vector(1976.5, 472.25), motion.Origin);
        }
        Assert.True(motion.Advance(1760).Replaced);
        Assert.Equal(InstallerPhase.Preparing, motion.Phase);
        Assert.Equal(0, motion.Frame);
        Assert.Equal(new Vector(2072.5, 328.25), motion.Origin);
    }

    [Fact]
    public void BreakablePairUsesItsOwnOriginAndStopsLeftOnEquality()
    {
        var motion = new InstallerMotion();
        motion.Reset(InstallerPattern.BreakablePair, (100, 100));
        Assert.True(motion.Breakable);
        Assert.Equal(new Vector(260, 100), motion.Origin);
        motion.Advance(84);
        Assert.Equal(InstallerPhase.Waiting, motion.Phase);
        motion.Advance(85);
        motion.Advance(85);
        Assert.Equal(new Vector(-2.5, 0), motion.Velocity);
        for (int move = 0; move < 63; move++)
            motion.Advance(85);
        Assert.Equal(new Vector(102.5, 100), motion.Origin);
        Assert.Equal(InstallerPhase.Left, motion.Phase);
        motion.Advance(85);
        Assert.Equal(new Vector(100, 100), motion.Origin);
        Assert.Equal(InstallerPhase.StartLock, motion.Phase);
    }

    [Theory]
    [InlineData(InstallerPattern.EntranceStack, 1816, 424, 1760, 2024, 376, 5, true)]
    [InlineData(InstallerPattern.TallStack, 2120, 328, 2072, 2216, 328, 5, true)]
    [InlineData(InstallerPattern.SplitPair, 2312, 280, 2320, 2328, 392, 2, false)]
    [InlineData(InstallerPattern.BreakablePair, 2424, 392, 2408, 2376, 392, 2, true)]
    [InlineData(InstallerPattern.RightSlide, 2648, 296, 2696, 2744, 392, 1, false)]
    [InlineData(InstallerPattern.LeftSlidePair, 2648, 296, 2696, 2792, 392, 2, true)]
    [InlineData(InstallerPattern.TwinStacks, 2968, 296, 2912, 3320, 616, 7, false)]
    [InlineData(InstallerPattern.LowerLeft, 6568, 1304, 6480, 6488, 1640, 1, false)]
    [InlineData(InstallerPattern.LowerRight, 6616, 1304, 6656, 6696, 1640, 1, false)]
    [InlineData(InstallerPattern.LowerExit, 7080, 1464, 7004, 6984, 1640, 1, false)]
    public void EachRouteLocksAllBlocksAndOnlyEarlyRoutesRetireAtTheExit(
        InstallerPattern pattern, int x, int y, int gate, int endX, int endY, int count, bool breakable)
    {
        var motion = new InstallerMotion();
        motion.Reset(pattern, (x, y));
        motion.Advance(gate);
        Assert.Equal(InstallerPhase.Waiting, motion.Phase);
        int locks = 0, replacements = 0;
        for (int step = 0; step < 1000 && motion.Phase != InstallerPhase.Installed; step++)
        {
            var result = motion.Advance(gate + 1);
            if (result.Impact)
                locks++;
            if (result.Replaced)
                replacements++;
        }
        Assert.Equal(count, locks);
        Assert.Equal(count - 1, replacements);
        Assert.Equal(InstallerPhase.Installed, motion.Phase);
        Assert.Equal(endX, motion.Origin.X.Floor());
        Assert.Equal(endY, motion.Origin.Y.Floor());
        Assert.Equal(breakable, motion.Breakable);
        Assert.Equal(Vector.NULL_VECTOR, motion.Velocity);
        Assert.Equal(0, motion.Frame);
        motion.Advance(0xE1F);
        Assert.Equal(InstallerPhase.Installed, motion.Phase);
        motion.Advance(0xE20);
        Assert.Equal(x < 0xE20 ? InstallerPhase.Retired : InstallerPhase.Installed, motion.Phase);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X2InstallerMovesOnlyOnceAndLeavesAnIndependentSolidWhenTheNextBlockStarts()
    {
        Prepare(typeof(Installer));
        var player = Target();
        player.Origin = (44, 20);
        var actor = (Installer) Spawn(typeof(Installer));
        Assert.False(actor.UsesGenericController);
        Assert.True(actor.IgnoreShots);
        Assert.Equal(0, actor.ContactDamage.Floor());
        void Step()
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        Step();
        Assert.Equal(new Vector(100, 100), actor.Origin);
        player.Origin = (45, 20);
        Step();
        Step();
        Step();
        Assert.Equal(new Vector(102.5, 100), actor.Origin);
        Assert.Equal("Original", actor.CurrentAnimationName);
        for (int step = 0; step < 120 && engine.Entities.OfType<Installer>().Count() == 1; step++)
            Step();
        var placed = Assert.Single(engine.Entities.OfType<Installer>(), other => other != actor);
        placed.CreateResources();
        placed.NotifySpawn();
        placed.PostSpawn();
        Assert.Equal(new Vector(260.5, 148.25), placed.Origin);
        Assert.Equal(new Vector(356.5, 4.25), actor.Origin);
        Assert.True(placed.IgnoreShots);
        Assert.Equal(XSharp.Engine.Collision.CollisionData.SOLID, placed.CollisionData);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        player.Origin = (1900, 20);
        Step();
        Assert.True(actor.MarkedToRemove);
    }

    [Fact]
    public void X2InstallerLeavesShotReceiversWithTheHealthRemainingAtInstallation()
    {
        Prepare(typeof(Installer));
        Target().Origin = (345, 20);
        Installer actor = engine.Entities.Create<Installer>(new
        {
            Origin = new Vector(360, 300),
            Pattern = InstallerPattern.BreakablePair
        });
        actor.Spawn();
        actor.CreateResources();
        actor.NotifySpawn();
        actor.PostSpawn();
        Assert.True(actor.AcceptShots);
        Assert.Equal(new Vector(520, 300), actor.Origin);
        actor.Health = 13;
        for (int step = 0; step < 78; step++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        var placed = Assert.Single(engine.Entities.OfType<Installer>(), other => other != actor);
        placed.CreateResources();
        placed.NotifySpawn();
        placed.PostSpawn();
        Assert.Equal(InstallerPattern.InstalledBreakable, placed.Pattern);
        Assert.True(placed.AcceptShots);
        Assert.Equal(13, placed.Health.Floor());
        Assert.Equal(new Vector(360, 300), placed.Origin);
        Assert.Equal(Vector.NULL_VECTOR, placed.Velocity);
        Assert.Equal(new Vector(248, 140), actor.Origin);
    }

    [Theory]
    [InlineData(3, InstallerPattern.BreakablePair)]
    [InlineData(5, InstallerPattern.LeftSlidePair)]
    [InlineData(0x80, InstallerPattern.InstalledBreakable)]
    [InlineData(0x40, InstallerPattern.Inactive)]
    public void X2InstallerTranslatesTheEventIntoANamedPattern(int source, InstallerPattern expected)
    {
        var definition = Prepare(typeof(Installer));
        ContentEnemyRegistration.Register(engine.Content, OriginalGame.X2, [definition]);
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x39, engine, (ushort) source, (100, 100), out var result));
        var installer = Assert.IsType<Installer>(result);
        Assert.Equal(expected, installer.Pattern);
        Assert.Equal((ushort) 0, installer.Subtype);
    }
}
