using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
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
    public void IceDeVouxSpikeLandingSkipsTheReboundAndRetiresOnTheZeroDispatch()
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
        TickIceDeVoux(body, 120);
        Assert.Equal(impact, body.Origin);
        Assert.Equal(0, body.Timer);
        Assert.False(body.MarkedToRemove);
        TickIceDeVoux(body);
        Assert.True(body.MarkedToRemove);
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
