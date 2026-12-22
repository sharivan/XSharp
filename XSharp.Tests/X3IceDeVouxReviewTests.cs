using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Enemy DeVouxShellActor() => Assert.Single(engine.Entities.OfType<Enemy>(),
        s => !s.MarkedToRemove && s is INativeProjectileContact { NativeProjectileId: 0x13, ExcludeFromShieldScan: true });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DeVouxFullPoolPreventsInitialShellAndSilentlyRetiresBody(bool falling)
    {
        var pool = EnableX3ProjectileSlots(0);
        var body = SpawnIceDeVoux((ushort) (falling ? 0x80 : 0));
        Assert.False(body.Visible);
        Assert.True(body.IgnoreShots);
        TickIceDeVoux(body);
        Assert.True(body.MarkedToRemove);
        Assert.True(body.KilledOnOffscreen);
        Assert.Equal(0, pool.FreeCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DeVouxHangingShellOccupiesARecordAndTracksTheIntegerShake(bool iwan)
    {
        var pool = EnableX3ProjectileSlots(1);
        DeVoux body = iwan ? PlaceIwanDeVoux(0) : SpawnIceDeVoux();
        var player = engine.Player ?? Target();
        player.Origin = body.Origin + (50, 0);
        CompleteSpawns();
        var shell = DeVouxShellActor();
        Assert.Equal(0, pool.FreeCount);
        Assert.Equal(-93, shell.ControllerPriority);
        Assert.Equal((FixedSingle) 10, body.Health);
        Assert.Equal((FixedSingle) 9, shell.Health);
        Assert.Equal(2, body.CurrentAnimation.CurrentFrame);
        TickIceDeVoux(shell);
        Assert.False(shell.Visible);
        for (int i = 0; i <= 30; i++)
        {
            var beforeShake = body.PixelOrigin;
            TickIceDeVoux(body);
            TickIceDeVoux(shell);
            Assert.True(shell.Visible);
            Assert.Equal(beforeShake + (0.25, 0.75), shell.Origin);
            Assert.Equal(i < 30 ? 0 : 6, shell.ContactDamage.Floor());
            Assert.Equal(0, shell.CurrentAnimation.CurrentFrame);
            Assert.True(body.IgnoreShots);
            if (i == 3) body.Hurt(shell, 9);
            Assert.Equal((FixedSingle) 9, shell.Health);
        }
        TickIceDeVoux(shell, 5);
        Assert.Equal(1, shell.CurrentAnimation.CurrentFrame);
        TickIceDeVoux(shell, 42);
        Assert.Equal(0, shell.CurrentAnimation.CurrentFrame);
        TickIceDeVoux(shell, 2);
        Assert.Equal(1, shell.CurrentAnimation.CurrentFrame);
        TickIceDeVoux(shell, 2);
        Assert.Equal(0, shell.CurrentAnimation.CurrentFrame);
        body.Kill();
        TickIceDeVoux(shell);
        Assert.False(shell.MarkedToRemove);
        Assert.Equal(0, pool.FreeCount);
        TickIceDeVoux(shell);
        Assert.True(shell.MarkedToRemove);
        Assert.Equal(1, pool.FreeCount);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void DeVouxShardsCompeteWithReplacementShellAndHoldTheirSlotsWhileSettling(int free)
    {
        var pool = EnableX3ProjectileSlots(free);
        var body = SpawnIceDeVoux(0x80);
        PrepareVictoroidEffects();
        body.NothingDropOdd = 100;
        body.SmallHealthDropOdd = body.SmallAmmoDropOdd = 0;
        CompleteSpawns();
        var shell = DeVouxShellActor();
        TickIceDeVoux(shell, 2);
        body.Hurt(shell, 12);
        Assert.Equal(DeVouxState.Shattering, body.State);
        Assert.Equal(10, body.Health.Floor());
        Assert.Equal(free - 1, pool.FreeCount);
        TickIceDeVoux(shell);
        Assert.False(shell.MarkedToRemove);
        TickIceDeVoux(shell);
        Assert.True(shell.MarkedToRemove);
        Assert.Equal(free, pool.FreeCount);
        Assert.Equal(48, body.Timer);
        body.Hurt(body, 2);
        TickIceDeVoux(body, 48);
        Assert.Equal(3, body.CurrentAnimation.CurrentFrame);
        TickIceDeVoux(body, 2);
        Assert.Equal(4, body.CurrentAnimation.CurrentFrame);
        TickIceDeVoux(body, 30);
        CompleteSpawns();
        var pieces = engine.Entities.OfType<DeVouxShard>().OrderBy(x => x.ControllerPriority).ToArray();
        Assert.Equal(System.Math.Min(4, free), pieces.Length);
        for (int i = 0; i < pieces.Length; i++)
        {
            var piece = pieces[i];
            var origin = new Vector((i % 2 == 0 ? 388 : -188) + 0.25, (i < 2 ? 388 : -188) + 0.75);
            TickIceDeVoux(piece);
            Assert.False(piece.Visible);
            Assert.Equal(origin, piece.Origin);
            TickIceDeVoux(piece);
            Assert.False(piece.Visible);
            Assert.Equal(origin + piece.Velocity, piece.Origin);
            TickIceDeVoux(piece, 65);
            Assert.True(piece.Visible);
            Assert.Equal(0, piece.ContactDamage.Floor());
            Assert.Equal(5, piece.CurrentAnimation.CurrentFrame);
            TickIceDeVoux(piece, 14);
        }
        TickIceDeVoux(body, 80);
        Assert.Equal(0, pool.FreeCount);
        if (free == 5)
        {
            Assert.Equal(DeVouxState.ChoosingDirection, body.State);
            Assert.Equal(8, body.Health.Floor());
            Assert.True(body.IgnoreShots);
            CompleteSpawns();
            Assert.Equal(9, DeVouxShellActor().Health.Floor());
        }
        else
        {
            Assert.False(body.MarkedToRemove);
            TickIceDeVoux(body);
            Assert.True(body.MarkedToRemove);
            Assert.False(body.KilledOnOffscreen);
        }
        foreach (var piece in pieces)
        {
            TickIceDeVoux(piece, 2);
            Assert.False(piece.MarkedToRemove);
            TickIceDeVoux(piece);
            Assert.True(piece.MarkedToRemove);
        }
        Assert.Equal(pieces.Length, pool.FreeCount);
    }

    [Fact]
    public void DeVouxShellFadesOnSpikesAndReleasesBeforeTheCore()
    {
        Floor();
        engine.World.ForegroundLayout.AddMap((96, 160), CollisionData.LETHAL_SPIKE);
        var pool = EnableX3ProjectileSlots(1);
        var body = SpawnIceDeVoux(0x80);
        PrepareVictoroidEffects();
        CompleteSpawns();
        var shell = DeVouxShellActor();
        TickIceDeVoux(shell);
        for (int i = 0; i < 30 && body.State == DeVouxState.Falling; i++)
        {
            TickIceDeVoux(body);
            TickIceDeVoux(shell);
            Assert.Equal(body.PixelOrigin + (0.25, 0.75), shell.Origin);
        }
        Assert.Equal(DeVouxState.OnSpikes, body.State);
        Assert.Equal(0, shell.ContactDamage.Floor());
        Assert.True(shell.IgnoreShots);
        for (int i = 32; i > 0; i--)
        {
            TickIceDeVoux(shell);
            TickIceDeVoux(body);
            Assert.Equal(i is 32 or 28 or 24 or 20 or 16 or 8, shell.Visible);
            Assert.Equal((i & 1) == 0, body.Visible);
        }
        TickIceDeVoux(shell);
        Assert.Equal(0, pool.FreeCount);
        TickIceDeVoux(shell);
        Assert.Equal(1, pool.FreeCount);
        Assert.False(body.MarkedToRemove);
        Assert.Equal(88, body.Timer);
    }

    [Fact]
    public void DeVouxDetachedShardFallsOnlyIfSubmittedAndReleasesOnTheNextPass()
    {
        var pool = EnableX3ProjectileSlots(1);
        var body = SpawnIceDeVoux(0x80);
        CompleteSpawns();
        var shell = DeVouxShellActor();
        TickIceDeVoux(shell, 2);
        body.Hurt(shell, 9);
        TickIceDeVoux(shell, 2);
        TickIceDeVoux(body, 80);
        CompleteSpawns();
        var shard = Assert.Single(engine.Entities.OfType<DeVouxShard>());
        TickIceDeVoux(shard);
        shard.Origin = engine.WorldCameraLeftTop + (150, 100);
        body.Kill();
        TickIceDeVoux(shard);
        Assert.Equal(Vector.NULL_VECTOR, shard.Velocity);
        Assert.Equal(0, shard.ContactDamage.Floor());
        TickIceDeVoux(shard);
        Assert.Equal(FixedSingle.FromSubpixels(64), shard.Velocity.Y);
        var outside = engine.WorldCameraLeftTop + (100, 256);
        shard.Origin = outside;
        TickIceDeVoux(shard);
        Assert.False(shard.Visible);
        Assert.Equal(outside, shard.Origin);
        Assert.Equal(0, pool.FreeCount);
        TickIceDeVoux(shard);
        Assert.Equal(1, pool.FreeCount);
    }

    private IceDeVoux SpawnIceDeVoux(ushort placement = 0)
    {
        Prepare(typeof(IceDeVoux));
        var shard = typeof(DeVouxShard);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[shard.AssemblyQualifiedName!] = new(shard) { Called = true };
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)2);
        engine.Content.RegisterModule(new X3EnemiesModule());
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x29, engine, placement, (100, 100), out var actor));
        var body = Assert.IsType<IceDeVoux>(actor);
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        body.KillOnOffscreen = false;
        return body;
    }

    private static void TickIceDeVoux(Sprite sprite, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            sprite.PreThink();
            sprite.DoFrame();
            sprite.PostThink();
        }
    }

    [Fact]
    public void IceDeVouxHangingIgnoresHitsAndTestsOnlyHorizontalDistance()
    {
        var player = Target();
        player.Origin = (228, 300);
        var body = SpawnIceDeVoux();
        Assert.False(body.UsesGenericController);
        Assert.Equal(DeVouxState.Hanging, body.State);
        Assert.Equal(0, body.ContactDamage.Floor());
        body.Hurt(body, 9);
        Assert.Equal(10, body.Health.Floor());
        TickIceDeVoux(body);
        Assert.Equal(DeVouxState.Hanging, body.State);
        player.Origin = (227, 300);
        TickIceDeVoux(body);
        Assert.Equal(30, body.Timer);
        TickIceDeVoux(body, 29);
        Assert.Equal(DeVouxState.Shaking, body.State);
        Assert.Equal(new Vector(100, 102), body.Origin);
        Assert.True(body.IgnoreShots);
        TickIceDeVoux(body);
        Assert.Equal(DeVouxState.Falling, body.State);
        Assert.Equal(new Vector(100, 100), body.Origin);
        Assert.Equal("Move", body.CurrentAnimationName);
        Assert.Equal(6, body.ContactDamage.Floor());
        Assert.Equal(9, body.Health.Floor());
        TickIceDeVoux(body);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(64)), body.Velocity);
    }

    [Theory]
    [InlineData(1, 7, 128)]
    [InlineData(1, 8, -128)]
    [InlineData(-1, -7, -128)]
    [InlineData(-1, -8, 128)]
    public void IceDeVouxLandingDefersAimAndReboundsWithSourceSpeeds(int dx, int dy, int horizontal)
    {
        Floor();
        var player = Target();
        var body = SpawnIceDeVoux(0x80);
        for (int i = 0; i < 30 && body.State == DeVouxState.Falling; i++)
            TickIceDeVoux(body);
        Assert.Equal(DeVouxState.ChoosingDirection, body.State);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        var landing = body.Origin;
        body.CheckTouchingEntities = false;
        player.Origin = landing + (dx, dy);
        TickIceDeVoux(body);
        Assert.Equal(DeVouxState.Bouncing, body.State);
        Assert.Equal(landing, body.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(horizontal), 0), body.Velocity);
        TickIceDeVoux(body);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-896)), body.Velocity);
        TickIceDeVoux(body);
        Assert.Equal(FixedSingle.FromSubpixels(-864), body.Velocity.Y);
    }

    [Fact]
    public void IceDeVouxSpikeLandingChecksTheBurstAtZeroThenReleasesWithoutDrops()
    {
        Floor();
        engine.World.ForegroundLayout.AddMap((96, 160), CollisionData.LETHAL_SPIKE);
        var body = SpawnIceDeVoux(0x80);
        for (int i = 0; i < 30 && body.State == DeVouxState.Falling; i++)
            TickIceDeVoux(body);
        Assert.Equal(DeVouxState.OnSpikes, body.State);
        Assert.Equal(120, body.Timer);
        Assert.True(body.IgnoreShots);
        Assert.Equal(0, body.ContactDamage.Floor());
        var impact = body.Origin;
        PrepareVictoroidEffects();
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        for (int i = 8; i < 128; i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long) i);
            TickIceDeVoux(body);
        }
        Assert.Equal(7 * 3, draws);
        Assert.Equal(7, engine.Entities.OfType<X3SmallExplosionEffect>().Count());
        Assert.Equal(impact, body.Origin);
        Assert.Equal(0, body.Timer);
        Assert.False(body.MarkedToRemove);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 128L);
        TickIceDeVoux(body);
        Assert.Equal(8 * 3, draws);
        Assert.False(body.MarkedToRemove);
        Assert.False(body.Visible);
        var effects = engine.Entities.OfType<X3SmallExplosionEffect>().ToArray();
        Assert.Equal(8, effects.Length);
        Assert.All(effects, effect =>
        {
            var delta = effect.Origin - impact.RoundToFloor();
            Assert.True(delta.X == -4 || delta.X == 28);
            Assert.True(delta.Y == -4 || delta.Y == 28);
        });
        TickIceDeVoux(body);
        Assert.True(body.MarkedToRemove);
        Assert.Equal(8 * 3, draws);
        Assert.Empty(engine.Entities.OfType<DeVouxFragment>());
    }

    [Fact]
    public void IceDeVouxReturningShardsFallHarmlesslyWhenTheOwnerDisappears()
    {
        var body = SpawnIceDeVoux(0x80);
        body.Hurt(body, 9);
        TickIceDeVoux(body, 80);
        var shard = engine.Entities.OfType<DeVouxShard>().First();
        shard.NotifySpawn();
        shard.PostSpawn();
        Assert.Equal(0x13, shard.NativeProjectileId);
        body.Kill();
        TickIceDeVoux(shard);
        Assert.Equal(0, shard.ContactDamage.Floor());
        Assert.Equal(Vector.NULL_VECTOR, shard.Velocity);
        Assert.True(shard.KillOnOffscreen);
        shard.KillOnOffscreen = false;
        TickIceDeVoux(shard);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(64)), shard.Velocity);
    }

    [Fact]
    public void IceDeVouxShellAbsorbsExcessDamageAndReformsWithoutHealingTheCore()
    {
        var body = SpawnIceDeVoux(0x80);
        body.Hurt(body, 8);
        Assert.Equal(1, body.Health.Floor());
        body.Hurt(body, 5);
        Assert.Equal(DeVouxState.Shattering, body.State);
        Assert.Equal(10, body.Health.Floor());
        Assert.Equal(2, body.ContactDamage.Floor());
        Assert.Equal(48, body.Timer);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        body.Hurt(body, 2);
        var origin = body.Origin;
        TickIceDeVoux(body, 47);
        Assert.Equal(1, body.Timer);
        TickIceDeVoux(body);
        Assert.Equal(32, body.Timer);
        Assert.Equal("Attack", body.CurrentAnimationName);
        TickIceDeVoux(body, 31);
        Assert.Empty(engine.Entities.OfType<DeVouxShard>());
        TickIceDeVoux(body);
        Assert.Equal(80, body.Timer);
        var shards = engine.Entities.OfType<DeVouxShard>().ToArray();
        Assert.Equal(4, shards.Length);
        foreach (var piece in shards)
        {
            piece.CreateResources();
            piece.NotifySpawn();
            piece.PostSpawn();
            Assert.Equal(288, (piece.Origin.X - origin.X).Abs.Floor());
            Assert.Equal(288, (piece.Origin.Y - origin.Y).Abs.Floor());
            Assert.Equal(2, piece.ContactDamage.Floor());
            var before = piece.Origin;
            TickIceDeVoux(piece, 65);
            Assert.Equal(before + piece.Velocity * 65, piece.Origin);
            Assert.Equal(2, piece.ContactDamage.Floor());
            TickIceDeVoux(piece);
            Assert.Equal(0, piece.ContactDamage.Floor());
            TickIceDeVoux(piece, 15);
            Assert.False(piece.MarkedToRemove);
            TickIceDeVoux(piece);
            Assert.True(piece.MarkedToRemove);
        }
        TickIceDeVoux(body, 79);
        Assert.Equal(1, body.Timer);
        Assert.Equal(origin, body.Origin);
        TickIceDeVoux(body);
        Assert.Equal(DeVouxState.ChoosingDirection, body.State);
        Assert.Equal(9, body.Health.Floor());
        body.Hurt(body, 9);
        Assert.Equal(8, body.Health.Floor());
        Assert.False(body.MarkedToRemove);
    }
}
