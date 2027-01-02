using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using Enemy = XSharp.Engine.Entities.Enemies.Enemy;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    public sealed class CartReceiver : Enemy
    {
        public int Column { get; private set; } = -1;
        protected override Box GetHitbox() => new(-4, -4, 8, 8);
        protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
        {
            if (attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X1 } hit)
                Column = hit.NativeWeaponIndex;
            return base.OnTakeDamage(attacker, ref damage);
        }
        public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;
    }

    [Theory]
    [InlineData(-1, 0, 2)]
    [InlineData(1, 0, 2)]
    [InlineData(-1, 1, 0)]
    [InlineData(1, 1, 0)]
    public void ParkedMineCartSpikesUseBothInclusiveOuterEdges(int side, int gap, int damage)
    {
        var cart = PlaceMineCart(1774, 2394);
        PrepareEnemyExplosion();
        Get<Dictionary<string, int>>("precachedSoundsByName")["X Hurt"] = 0;
        for (int i = 0; i < 4; i++) StepCart(cart);
        var player = engine.Player;
        var edge = side < 0 ? player.Hitbox.Right : player.Hitbox.Left;
        player.Origin += new Vector(cart.Origin.X + side * (31 + gap) - edge,
            cart.Origin.Y + 1 - player.Hitbox.Center.Y);
        StepCart(cart);
        Assert.Equal(32 - damage, player.Health.Floor());
        StepCart(cart);
        Assert.Equal(32 - damage, player.Health.Floor());
    }

    [Fact]
    public void MineCartDeckRemainsSafeAboveTheSpikes()
    {
        var cart = BoardCart(100, 175);
        for (int i = 0; i < 8; i++) StepCart(cart);
        Assert.Equal(32, engine.Player.Health.Floor());
    }

    [Fact]
    public void MineCartAttackFollowsTheEmptyMovingCartAndHonorsEnemyProtection()
    {
        var cart = BoardCart(100, 175);
        engine.Player.Origin = (60, 80);
        var type = typeof(CartReceiver);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        CartReceiver receiver = engine.Entities.Create<CartReceiver>();
        receiver.Origin = (140, 175);
        receiver.Alive = true;
        receiver.Health = 150;
        receiver.Invincible = true;
        receiver.UpdatePartition(true);
        for (int i = 0; i < 18; i++) StepCart(cart);
        Assert.Equal(150, receiver.Health);
        receiver.Invincible = false;
        StepCart(cart);
        Assert.Equal(0x1B, receiver.Column);
        Assert.Equal(23, receiver.Health);
        receiver.Origin = (130, 145);
        receiver.UpdatePartition(true);
        StepCart(cart);
        Assert.Equal(23, receiver.Health);
    }

    [X1RomFact]
    public void MineCartSourceChecksTheAttackAndCrashAnimation()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal(MineCart.Data.Art.RomSha1, rom.Sha1, ignoreCase: true);
        Assert.Equal(Convert.FromHexString("A91B9D0A00"), rom.Read(0x889BD3, 5));
        Assert.Equal(Convert.FromHexString("A9368520A9C08521"), rom.Read(0x81A766, 8));
        Assert.Equal(new byte[] { 0, 0, 24, 11 }, rom.Read(0x86C036, 4));
        Assert.Equal(127, rom.Number(0x86EF7D + 0x1B, 1));
        Assert.Equal(Convert.FromHexString("020000050007158008FDFF"), rom.Read(0xAFC194, 11));
    }

    [Theory]
    [InlineData(0, 8)]
    [InlineData(20, 2)]
    [InlineData(22, 0)]
    public void MineCartCrashReachesTheBrokenImageBeforeEjectingFragmentsAndFalling(int occupied, int count)
    {
        var cart = BoardCart(128, 175);
        PrepareFacingSprite<MineCartDust>("TombotDust", "Expand", 6);
        PrepareFacingSprite<X1SmallExplosionEffect>("Explosion", "Explosion", 8);
        for (int i = 0; i < occupied; i++)
            engine.SpawnX1ImpactExplosion((30, 30));
        var type = typeof(MineCartFragment);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        int draws = 0;
        engine.RNG.UpdateSeed(0x0109);
        engine.RNG.Advanced += (_, _) => draws++;
        engine.World.ForegroundLayout.AddMap((144, 176), CollisionData.SOLID2);
        StepCart(cart);
        Assert.Equal(CollisionData.SOLID, cart.CollisionData);
        Assert.Equal(0, draws);
        StepCart(cart); // $88:9A67 consumes the previous visit's collision.
        Assert.Equal(CollisionData.NONE, cart.CollisionData);
        Assert.Equal(16, draws);
        draws = 0;
        var dust = engine.Entities.OfType<MineCartDust>().ToArray();
        Assert.Equal(8, dust.Length);
        Assert.All(dust, effect =>
        {
            Assert.InRange(effect.Origin.X.Floor(), 150, 157);
            Assert.InRange(effect.Origin.Y.Floor(), 167, 198);
        });
        for (int i = 0; i < 8; i++)
        {
            StepCart(cart);
            Assert.False(cart.MarkedToRemove);
            Assert.Equal(i < 2 ? 0 : i < 7 ? 7 : 8, cart.CurrentAnimation.CurrentFrame);
        }
        var impact = cart.Origin;
        Assert.Equal(occupied + 1, engine.Entities.OfType<X1SmallExplosionEffect>().Count());
        Assert.Empty(engine.Entities.OfType<MineCartFragment>());
        StepCart(cart);
        Assert.Equal(2 * count, draws);
        var pieces = engine.Entities.OfType<MineCartFragment>().OrderBy(f => f.NativeSlot).ToArray();
        Assert.Equal(count, pieces.Length);
        int[] images = [10, 10, 12, 12, 11, 10, 11, 9];
        for (int i = 0; i < pieces.Length; i++)
        {
            var fragment = pieces[i];
            Assert.Equal(occupied + 9 + i, fragment.NativeSlot);
            FinishSpawn(fragment);
            Assert.False(fragment.Visible);
            Assert.Equal(images[i], fragment.CurrentAnimation.CurrentFrame);
            Assert.Equal(impact.RoundToFloor(), fragment.Origin);
            Assert.Contains(fragment.InitialVx, new short[] { 256, 768, -256, -512 });
            Assert.Contains(fragment.InitialVy, new short[] { 768, 1280, 384, 512 });
            fragment.Control.Advance(0, 0);
            Assert.Equal(impact.RoundToFloor() + new Vector(FixedSingle.FromSubpixels(fragment.InitialVx),
                FixedSingle.FromSubpixels(64 - fragment.InitialVy)), fragment.Control.Origin);
        }
        Assert.Equal(impact, cart.Origin);
        StepCart(cart);
        Assert.Equal(impact + new Vector(1, -3.75), cart.Origin);
        Assert.False(cart.MarkedToRemove);
    }
}
