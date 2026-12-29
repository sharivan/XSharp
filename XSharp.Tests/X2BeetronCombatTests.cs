using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class BeetronProbe : Weapon, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X2;
        public byte NativeWeaponIndex { get; set; }
        public bool UsesOriginalWeaponDamage => true;
        public int Reflections { get; private set; }
        public int Hits { get; private set; }
        public override void Reflect() => Reflections++;
        public void Bind(Player player) => Shooter = player;
        protected override void OnHit(Enemy enemy, FixedSingle damage) => Hits++;
        protected override Box GetHitbox() => new(-4, -4, 8, 8);
    }

    private (Beetron Body, BeetronProbe Shot) PrepareBeetronReceiver(bool spin)
    {
        PrepareX2CameraPool(false);
        PrepareBeetronEffects();
        var body = ApproachBeetron(64, 0);
        if (spin) AdvanceBeetron(body);
        var shot = engine.Entities.Create<BeetronProbe>().Target;
        shot.Bind(engine.Player);
        shot.Alive = true;
        shot.Damage = 1;
        return (body, shot);
    }

    [Theory]
    [InlineData(false, -31, 0, 0, 0)]
    [InlineData(false, -30, 0, 3, 0)]
    [InlineData(false, 56, 0, 3, 0)]
    [InlineData(false, 57, 0, 0, 0)]
    [InlineData(false, 54, 8, 10, 0)]
    [InlineData(true, 44, 8, 2, 0)]
    [InlineData(true, 45, 0, 0, 1)]
    [InlineData(true, 54, 1, 0, 1)]
    [InlineData(true, 63, 3, 0, 1)]
    [InlineData(true, 64, 0, 0, 0)]
    [InlineData(true, 0, 1, 5, 0)]
    [InlineData(true, 0, 3, 8, 0)]
    public void BeetronChecksTheReflectingHornBeforeTheBody(bool spin, int dx, byte column, int damage, int reflections)
    {
        var (body, shot) = PrepareBeetronReceiver(spin);
        shot.NativeWeaponIndex = column;
        shot.Origin = body.PixelOrigin + (dx, 0);
        AdvanceBeetron(body);
        Assert.Equal(reflections, shot.Reflections);
        Assert.Equal(48 - damage, body.Health.Floor());
        Assert.Equal(damage != 0 ? 1 : 0, shot.Hits);
    }

    [Theory]
    [InlineData(-30, -20, false, 54, true)]
    [InlineData(-29, -20, true, 54, false)]
    [InlineData(5, -20, true, 54, false)]
    [InlineData(6, -20, false, 54, true)]
    [InlineData(-12, -33, true, 54, false)]
    [InlineData(-12, -34, false, 54, true)]
    [InlineData(80, 0, false, 58, true)]
    [InlineData(80, 0, false, 59, false)]
    [InlineData(54, 0, false, 58, true)]
    public void BeetronRetainsOnlyADamagingRearProbeForPlayerContact(int x, int y, bool rear, int playerX, bool hurt)
    {
        var (body, shot) = PrepareBeetronReceiver(true);
        shot.Origin = body.PixelOrigin + (x, y);
        engine.Player.Origin = body.PixelOrigin + (playerX, 0);
        AdvanceBeetron(body);
        Assert.Equal(rear ? 45 : 48, body.Health.Floor());
        Assert.Equal(hurt ? 28 : 32, engine.Player.Health.Floor());
    }
}
