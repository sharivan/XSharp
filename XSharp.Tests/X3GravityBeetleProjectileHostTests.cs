using XSharp.Bosses.X3;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Body = XSharp.Bosses.X3.GravityBeetleControl;

namespace XSharp.Tests;

public sealed class X3GravityBeetleProjectileHostTests
{
    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    [InlineData(8, false)]
    public void PoolSamplingPreservesTheBodyInputAndNeverClearsTheField(int free, bool full)
    {
        var host = new GravityBeetleProjectiles();
        var input = new Body.Input((640, 48), (512, 0), Wall: true, DashContact: true,
            ProjectilePoolFull: !full, FrameCounter: 255);
        Assert.Equal(input with { ProjectilePoolFull = full }, host.Prepare(input, free));
        Assert.True(host.Prepare(input with { FieldCleared = true }, free).FieldCleared);
    }

    [Fact]
    public void MissingAndFailedRequestsRequireNeitherOwnerNorEngine()
    {
        var host = new GravityBeetleProjectiles();
        Assert.False(host.Launch(null!, null));
        foreach (var kind in Enum.GetValues<Body.ShotKind>())
            Assert.False(host.Launch(null!, new Body.Projectile(kind, (128, 48), (0, -2), false)));
    }

    [Theory]
    [InlineData(80)]
    [InlineData(175)]
    [InlineData(6736)]
    public void DefeatDuringExpansionCannotFreeTheWindowBeforeTheClosingPasses(int center)
    {
        var window = new GravityBeetleFieldWindow();
        for (int tick = 0; tick < 80; tick++)
            Assert.False(window.Advance(center, defeated: true));
        Assert.Equal((0, 0), (window.Expansion, window.Closing));

        var restored = BossSnapshot.Restore(window);
        Assert.False(restored.Advance(center, defeated: true));
        Assert.Equal(76, restored.Closing);
        for (int tick = 1; tick < 76; tick++)
            Assert.False(restored.Advance(center, defeated: true));
        Assert.True(BossSnapshot.Restore(restored).Advance(center, defeated: true));
    }

    [Fact]
    public void WindowWaitsForTheOwnerAfterExpansion()
    {
        var window = new GravityBeetleFieldWindow();
        for (int tick = 0; tick < 300; tick++)
            Assert.False(window.Advance(128, defeated: false));
        Assert.Equal((0, 0), (window.Expansion, window.Closing));
        Assert.False(window.Advance(128, defeated: true));
        Assert.Equal(76, window.Closing);
    }
}

public sealed partial class LadderGapPhysicsTests
{
    public sealed class BeetleSlotProbe : Entity, INativeProjectileContact
    {
        public OriginalGame ProjectileGame { get; set; } = OriginalGame.X3;
        public byte NativeProjectileId => 0x22;
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    [Fact]
    public void NativeAndLegacyOwnersEachOccupyExactlyOneShotSlot()
    {
        engine.UseOriginalObjectSlots = true;
        var host = new GravityBeetleProjectiles();
        var slots = SnesObjectPoolController.X3EnemyProjectiles(engine);
        for (int i = 0; i < 6; i++) Assert.True(slots.Pool.TryAllocate(2000 + i, out _));

        var reserved = engine.Entities.Create<BeetleSlotProbe>().Target;
        Assert.True(slots.TryReserveUntilDeath(reserved, out _));
        reserved.Spawn();
        Assert.False(host.Prepare(default).ProjectilePoolFull);

        var legacy = engine.Entities.Create<BeetleSlotProbe>().Target;
        legacy.Spawn();
        Assert.True(host.Prepare(default).ProjectilePoolFull);
        reserved.Kill();
        Assert.Equal(2, slots.Pool.FreeCount);
        Assert.False(host.Prepare(default).ProjectilePoolFull);
    }

    [Fact]
    public void BeetleSlotsIncludePendingX3ShotsAndReleaseImmediatelyOnKill()
    {
        var host = new GravityBeetleProjectiles();
        var other = engine.Entities.Create<BeetleSlotProbe>().Target;
        other.ProjectileGame = OriginalGame.X2;
        other.Alive = true;
        for (int index = 0; index < 7; index++)
            engine.Entities.Create<BeetleSlotProbe>().Target.Alive = true;
        var last = engine.Entities.Create<BeetleSlotProbe>().Target;
        Assert.False(host.Prepare(default).ProjectilePoolFull);
        last.Spawn();
        Assert.True(host.Prepare(default).ProjectilePoolFull);
        last.Kill();
        Assert.False(host.Prepare(default).ProjectilePoolFull);
    }
}
