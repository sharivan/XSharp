using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Escanail CreateEscanail(ushort variant = 0)
    {
        var data = Prepare(typeof(Escanail));
        var piece = typeof(EscanailShellPiece);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[piece.AssemblyQualifiedName!] = new(piece) { Called = true };
        var body = (Escanail) ContentEnemyRegistration.Create(engine, data, variant, (100, 100));
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        body.KillOnOffscreen = false;
        return body;
    }

    private static void StepEscanail(Escanail body, int count)
    {
        for (int i = 0; i < count; i++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }
    }

    [Theory]
    [InlineData(0x00, Direction.LEFT, -1)]
    [InlineData(0x0F, Direction.LEFT, -1)]
    [InlineData(0x40, Direction.RIGHT, 1)]
    public void EscanailMirrorsTheWallAndPlatformOnlyOnce(ushort variant, Direction direction, int side)
    {
        var body = CreateEscanail(variant);
        Assert.Equal((ushort) 0, body.Subtype);
        Assert.Equal(direction, body.Direction);
        Assert.Equal(body.Origin + (12 * side, -1), body.Hitbox.Center);
        Assert.Equal(body.Hitbox, body.CollisionBox);

        body.Hurt(body, 8);
        Assert.Equal(body.Origin + (16 * side, 0), body.Hitbox.Center);
        Assert.Equal(body.Hitbox, body.CollisionBox);
        Assert.Equal(CollisionData.SOLID, body.CollisionData);
        Assert.Equal(0, body.ContactDamage.Floor());
        StepEscanail(body, 1);
        Assert.Equal(3, body.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(1, 62, false)]
    [InlineData(7, 56, false)]
    [InlineData(8, 55, true)]
    [InlineData(9, 54, true)]
    public void EscanailUsesTheTaggedHpBoundaryAndEmitsBothShellPiecesOnce(int damage, int remaining, bool detached)
    {
        var body = CreateEscanail(0x40);
        body.Hurt(body, damage);
        Assert.Equal(remaining, body.Health.Floor());
        Assert.Equal(detached ? CollisionData.SOLID : CollisionData.NONE, body.CollisionData);
        Assert.Equal(detached ? 0 : 1, body.ContactDamage.Floor());
        var pieces = engine.Entities.OfType<EscanailShellPiece>().ToArray();
        if (!detached)
        {
            Assert.Empty(pieces);
            return;
        }

        Assert.Equal(2, pieces.Length);
        foreach (var piece in pieces)
        {
            piece.CreateResources();
            piece.NotifySpawn();
            piece.PostSpawn();
            Assert.Equal(body.Origin, piece.Origin);
            Assert.Equal(Direction.RIGHT, piece.Direction);
            Assert.Equal(new Vector(-2, -3), piece.Velocity); // Seed 1 selects entry zero in both tables.
            Assert.False(piece.Visible);
        }
        Assert.Equal(new[] { 16, 17 }, pieces.Select(piece => piece.CurrentAnimation.CurrentFrame).Order().ToArray());
        body.Hurt(body, 1);
        Assert.Equal(2, engine.Entities.OfType<EscanailShellPiece>().Count());
    }

    public sealed class EscanailAttack : Sprite, INativeWeaponAttack
    {
        public byte NativeWeaponIndex { get; set; }
        public OriginalGame WeaponGame => OriginalGame.X3;
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    [Fact]
    public void EscanailUsesReceiverTwoBeforeShellLossAndReceiverOneAfterwards()
    {
        var body = CreateEscanail();
        var attack = engine.Entities.Create<EscanailAttack>().Target;
        attack.Spawn();
        attack.NotifySpawn();
        attack.PostSpawn();
        attack.Hurt(body, 1);
        Assert.Equal(60, body.Health.Floor());
        Assert.Equal(CollisionData.NONE, body.CollisionData);
        attack.NativeWeaponIndex = 1;
        StepEscanail(body, 16);
        attack.Hurt(body, 1);
        Assert.Equal(60, body.Health.Floor());
        StepEscanail(body, 1);
        attack.Hurt(body, 1);
        Assert.Equal(55, body.Health.Floor());
        Assert.Equal(CollisionData.SOLID, body.CollisionData);
        StepEscanail(body, 2);
        attack.Hurt(body, 1);
        Assert.Equal(55, body.Health.Floor());
        Assert.Equal(2, engine.Entities.OfType<EscanailShellPiece>().Count());
    }

    [Fact]
    public void EscanailStoresNewVelocityOnTheTurnAndMovesOnTheFollowingUpdate()
    {
        var body = CreateEscanail();
        var start = body.Origin;
        StepEscanail(body, 119);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        StepEscanail(body, 1);
        Assert.Equal(start, body.Origin);
        Assert.Equal(new Vector(0, 1), body.Velocity);
        StepEscanail(body, 1); // The missing support terminates descent.
        Assert.Equal(start + (0, 1), body.Origin);
        StepEscanail(body, 119);
        Assert.Equal(start + (0, 1), body.Origin);
        Assert.Equal(new Vector(0, 1), body.Velocity);
        StepEscanail(body, 1);
        Assert.Equal(new Vector(0, -0.25), body.Velocity);
        Assert.Equal(start + (0, 1), body.Origin);
        StepEscanail(body, 1);
        Assert.Equal(start + (0, 0.75), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
    }
}
