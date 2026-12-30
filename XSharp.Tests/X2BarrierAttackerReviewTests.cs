using System.Security.Cryptography;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private BarrierAttacker SpawnBarrierAttacker(ushort placement)
    {
        var definition = Prepare(typeof(BarrierAttacker));
        engine.Camera.SetOrigin(128, 112, false);
        var body = engine.Entities.Create<BarrierAttacker>(
            definition.PlacementParameters(placement, new Vector(132, 100))).Target;
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        return body;
    }

    private static void TickBarrierAttacker(BarrierAttacker body, int count)
    {
        for (int i = 0; i < count; i++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }
    }

    [Theory]
    [InlineData(0, false, 128)]
    [InlineData(0x41, true, 192)]
    [InlineData(0x02, false, 224)]
    [InlineData(0x43, true, 256)]
    public void BarrierAttackerOpensBeforeTheFirstHorizontalStep(ushort placement, bool right, int distance)
    {
        var body = SpawnBarrierAttacker(placement);
        Assert.Equal((ushort) 0, body.Subtype);
        Assert.Equal(right, body.StartsRight);
        Assert.Equal(distance, body.PatrolDistance);
        Assert.Equal(1, body.Layer);
        Assert.False(body.UsesGenericController);
        Assert.Equal(EnemyAttack.None, body.Definition.Profile.Attack);
        Assert.Equal(2, body.Health.Floor());
        Assert.Equal(2, body.ContactDamage.Floor());
        TickBarrierAttacker(body, 16);
        Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(3, body.HitboxPartCount);
        TickBarrierAttacker(body, 1);
        Assert.Equal(1, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(4, body.HitboxPartCount);
        Assert.Equal(body.Origin.X + (right ? 8 : -8), body.GetHitboxPart(2).Center.X);
        TickBarrierAttacker(body, 39);
        Assert.Equal(56, body.ControllerAge);
        Assert.Equal(13, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(BarrierAttacker.Phase.Opening, body.State);
        TickBarrierAttacker(body, 1);
        Assert.Equal(BarrierAttacker.Phase.StartPatrol, body.State);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        TickBarrierAttacker(body, 1);
        int dx = right ? 2 : -2;
        Assert.Equal(new Vector(132, 100), body.Origin);
        Assert.Equal(new Vector(dx, 0), body.Velocity);
        Assert.Equal(2, body.CurrentAnimation.CurrentFrame);
        TickBarrierAttacker(body, 1);
        Assert.Equal(new Vector(132 + dx, 100), body.Origin);
        Assert.Equal(15, body.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    [Theory]
    [InlineData(0, 65, 2)]
    [InlineData(0x40, 64, 260)]
    public void BarrierAttackerTurnsAtOrBeyondRightButStrictlyPastLeft(ushort placement, int steps, int end)
    {
        var body = SpawnBarrierAttacker(placement);
        TickBarrierAttacker(body, 58 + steps - 1);
        int dx = body.StartsRight ? 2 : -2;
        Assert.Equal(new Vector(end - dx, 100), body.Origin);
        Assert.Equal(BarrierAttacker.Phase.Patrolling, body.State);
        TickBarrierAttacker(body, 1);
        Assert.Equal(new Vector(end, 100), body.Origin);
        Assert.Equal(BarrierAttacker.Phase.StartTurn, body.State);
        TickBarrierAttacker(body, 4);
        Assert.Equal(18, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(body.StartsRight ? Direction.RIGHT : Direction.LEFT, body.Direction);
        Assert.Equal(3, body.HitboxPartCount); // No barrier region in the turning pose.
        TickBarrierAttacker(body, 1);
        Assert.Equal(17, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(body.StartsRight ? Direction.LEFT : Direction.RIGHT, body.Direction);
        Assert.Equal(new Vector(dx, 0), body.Velocity);
        TickBarrierAttacker(body, 1);
        Assert.Equal(new Vector(end, 100), body.Origin);
        Assert.Equal(new Vector(-dx, 0), body.Velocity);
        TickBarrierAttacker(body, 1);
        Assert.Equal(new Vector(end - dx, 100), body.Origin);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0x40)]
    public void BarrierAttackerProtectsTheCoreThenClosesAndRearms(ushort placement)
    {
        var body = SpawnBarrierAttacker(placement);
        TickBarrierAttacker(body, 58);
        int sign = body.StartsRight ? 1 : -1;
        var guard = DiskDamageProbe(3);
        guard.Origin = body.Origin + (sign * 4, 15);
        guard.Hit(body);
        Assert.Equal(1, guard.Reflections);
        var lemon = DiskDamageProbe(0);
        lemon.Origin = body.Origin + (sign * 16, 0);
        lemon.Hit(body);
        Assert.Equal(1, lemon.Reflections);
        Assert.Equal(4, body.HitboxPartCount);
        var charged = DiskDamageProbe(3);
        charged.Origin = lemon.Origin;
        charged.Hit(body);
        Assert.Equal(1, charged.Hits);
        Assert.Equal((FixedSingle) 8, charged.LastDamage);
        Assert.Equal(2, body.Health.Floor());
        Assert.Equal(2, body.HitboxPartCount);
        TickBarrierAttacker(body, 1);
        Assert.Equal(BarrierAttacker.Phase.StartRecovery, body.State);
        Assert.Equal(new Vector(132 + 2 * sign, 100), body.Origin);
        TickBarrierAttacker(body, 14);
        Assert.Equal(2, body.HitboxPartCount);
        TickBarrierAttacker(body, 1);
        Assert.Equal(3, body.HitboxPartCount);
        Assert.Equal(2, body.CurrentAnimation.CurrentFrame);
        TickBarrierAttacker(body, 15);
        Assert.Equal(BarrierAttacker.Phase.Holding, body.State);
        TickBarrierAttacker(body, 1);
        Assert.Equal(BarrierAttacker.Phase.Closing, body.State);
        TickBarrierAttacker(body, 59);
        Assert.Equal(BarrierAttacker.Phase.Closing, body.State);
        TickBarrierAttacker(body, 1);
        Assert.Equal(BarrierAttacker.Phase.StartOpening, body.State);
        Assert.Equal(11, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(132 + 2 * sign, 100), body.Origin);
        TickBarrierAttacker(body, 17);
        Assert.Equal(4, body.HitboxPartCount);
        Assert.Equal(1, body.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void BarrierAttackerExposesTheRearCoreWithoutConsumingTheBarrier()
    {
        PrepareEnemyExplosion();
        var body = SpawnBarrierAttacker(0);
        TickBarrierAttacker(body, 58);
        body.SmallHealthDropOdd = body.SmallAmmoDropOdd = 0;
        body.NothingDropOdd = 100;
        var shot = DiskDamageProbe(0);
        shot.Origin = body.Origin + (10, 0);
        shot.Hit(body);
        Assert.Equal(1, shot.Hits);
        Assert.Equal((FixedSingle) 3, shot.LastDamage);
        Assert.True(body.MarkedToRemove);
        Assert.Single(engine.Entities.OfType<ExplosionEffect>());
    }

    [Fact]
    public void BarrierAttackerUnknownDistanceStaysIdle()
    {
        var body = SpawnBarrierAttacker(4);
        TickBarrierAttacker(body, 65);
        Assert.True(body.UsesGenericController);
        Assert.Equal("Idle", body.CurrentAnimationName);
        Assert.Equal(new Vector(132, 100), body.Origin);
    }

    private sealed class BarrierAttackerSourceFactAttribute : FactAttribute
    {
        public BarrierAttackerSourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the pinned local X2 source.";
        }
    }

    [BarrierAttackerSourceFact]
    public void BarrierAttackerReviewedSourceMatchesTheLocalRevision()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal(BarrierAttacker.Data.Art.RomSha1, rom.Sha1);
        Check(0x03A859, 564, "72D8FAD7ABE1A81B4152FA275B3C12528E9418D64C1FC05975228DF649D11F2B");
        Check(0x06D29B, 101, "CF85D8ADBBDDDE389DE69EE6A8C60D04CE39D1016E99C48086162385F96E37B0");
        Check(0x2FC43B, 128, "2A0CE4135959F1A9514C32E21268E573E1DD978C10A441E38E1930E848E1A902");
        Check(0x06F40A, 38, "E7B49A8B4D53D585AC9B3A72614EF1D6BD86D4AF218CB22A1598C6050F411CEF");
        Check(0x06F5D1, 38, "9EEC27E0FBF77B2A87E4A900805381BFD413603363D72B4B4192EEEEC7E2CE77");
        void Check(int address, int length, string hash)
            => Assert.Equal(hash, Convert.ToHexString(SHA256.HashData(rom.Read(address, length))));
    }
}
