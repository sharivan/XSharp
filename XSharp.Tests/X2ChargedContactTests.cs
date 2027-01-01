using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private sealed class BurnerTarget : Enemy
    {
        protected override void OnCreate() { }
        public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;
    }

    private sealed class WheelBlock : Breakable
    {
        protected override void OnCreate() { }
        public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;
    }

    private Enemy ChargedTarget(bool block, int hp)
    {
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",
            BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!;
        var type = block ? typeof(WheelBlock) : typeof(BurnerTarget);
        actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Enemy target = block ? engine.Entities.Create<WheelBlock>().Target : engine.Entities.Create<BurnerTarget>().Target;
        target.Alive = true;
        target.Health = hp;
        return target;
    }

    [Theory]
    [InlineData(false, 1, 2, false, true)]
    [InlineData(false, 2, 2, false, true)]
    [InlineData(false, 3, 2, false, false)]
    [InlineData(false, 1, 2, true, false)]
    [InlineData(true, 2, 5, false, true)]
    [InlineData(true, 5, 5, false, true)]
    [InlineData(true, 6, 5, false, false)]
    [InlineData(true, 2, 0, false, false)]
    public void ChargedWheelContactContinuesThroughDestroyedReceivers(bool block, int hp, int damage,
        bool shielded, bool pierces)
    {
        var player = PrepareX2Launch(BaseEngine.SpinWheelWeaponId, bounded: false);
        var shot = engine.Entities.Create<X2SpinWheelWeapon>(new
        {
            PlayerOwner = player, Origin = player.Origin, Charged = true, FragmentNumber = 3
        }).Target;
        shot.Spawn();
        shot.NotifySpawn();
        shot.PostSpawn();
        AdvanceSpecialSlot(shot);
        Assert.True(shot.ChargedState.CanDamage);
        var target = ChargedTarget(block, hp);
        target.Invincible = shielded;
        var position = shot.Origin;
        // As in Enemy.OnTakeDamage, notify with resolved damage before the HP debit.
        shot.NotifyHit(target, damage);
        AdvanceSpecialSlot(shot);
        Assert.Equal(pierces, shot.ChargedState.Alive);
        Assert.Equal(pierces, shot.ChargedState.CanDamage);
        if (!pierces) return;
        Assert.Equal(position + new Vector(4, 0), shot.Origin);
        shot.NotifyHit(ChargedTarget(!block, 1), 1);
        AdvanceSpecialSlot(shot);
        Assert.Equal(position + new Vector(8, 0), shot.Origin);
        Assert.True(shot.ChargedState.CanDamage);
        shot.NotifyHit(ChargedTarget(block, 8), 1);
        AdvanceSpecialSlot(shot);
        Assert.False(shot.ChargedState.Alive);
    }

    [Fact]
    public void SpeedBurnerContactChargedReleaseLeavesTheOutgoingAirRowInPlace()
    {
        var player = PrepareX2Launch(BaseEngine.SpeedBurnerWeaponId);
        player.Origin = (128, 100);
        player.ClearFloorContact();
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        player.AscendingJump(10);
        player.PushKeys(Keys.JUMP | Keys.SHOT);
        player.RestoreNativeBusterCharge(new(150, 8, 1, 1, 6, 1, 1), 4);
        player.Tick(Keys.JUMP);
        var shot = Assert.Single(engine.Entities.OfType<X2SpeedBurnerWeapon>());
        Assert.True(shot.Charged);
        Assert.False(player.Shooting);
        Assert.Equal((byte)0x19, player.AirPresentation?.Image);
    }

    private (Probe, X2SpeedBurnerWeapon) LaunchBurnerInAir(bool left, int previousDashAge = 0)
    {
        var player = PrepareX2Launch(BaseEngine.SpeedBurnerWeaponId, bounded: false);
        player.Origin = (128, 100);
        player.ClearFloorContact();
        if (previousDashAge > 0)
            player.Dash(left ? Direction.LEFT : Direction.RIGHT, previousDashAge);
        player.SetFiringPose(PlayerState.FALL, left ? Direction.LEFT : Direction.RIGHT, 0);
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var shot = Assert.Single(engine.Entities.OfType<X2SpeedBurnerWeapon>());
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.True(shot.ControlsPlayer(player));
        return (player, shot);
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 0)]
    [InlineData(false, 1)]
    [InlineData(true, 1)]
    [InlineData(false, 3)]
    [InlineData(true, 10)]
    public void SpeedBurnerContactKeepsTheActiveDashImageInAir(bool left, int previousDashAge)
    {
        var (player, shot) = LaunchBurnerInAir(left, previousDashAge);
        for (int step = 0; step < 24; step++)
        {
            player.Tick(Keys.NONE, true);
            AdvanceSpecialSlot(shot);
            Assert.True(shot.Burning);
            // $5E enters the regular dash script. Both captured launches
            // start on $36 and advance through two $37 entries before $38.
            Assert.Equal(step < 3 ? "PreDashing" : "Dashing", player.HorizontalDashSequence);
            byte expected = step == 0 ? (byte)0x36 : step < 3 ? (byte)0x37 : (byte)0x38;
            Assert.Equal(expected, player.HorizontalDashPresentation?.Image);
            Assert.Equal((byte)(step >= 3 && (step & 1) == 1 ? 2 : 1),
                player.HorizontalDashPresentation?.Ticks);
        }
        var last = player.Origin;
        player.Tick(Keys.NONE, true);
        Assert.False(shot.Burning);
        Assert.Equal(last + (FixedSingle.FromSubpixels(left ? -0x475 : 0x475), 0), player.Origin);
        Assert.Equal((byte)0x38, player.HorizontalDashPresentation?.Image);
        Assert.Equal((byte)2, player.HorizontalDashPresentation?.Ticks);
        player.Tick(Keys.NONE, true);
        Assert.NotEqual((byte)0x38, player.HorizontalDashPresentation?.Image);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SpeedBurnerContactLosesProtectionAfterSubmersion(bool backInAir)
    {
        var (player, shot) = LaunchBurnerInAir(false);
        PrepareHurtSound();
        var enemy = ChargedTarget(false, 32);
        engine.World.ForegroundLayout.AddMap((64, 96), CollisionData.WATER);
        player.Origin = (64, 100);
        player.Tick(Keys.NONE);
        AdvanceSpecialSlot(shot);
        Assert.False(shot.Visible);
        if (backInAir)
        {
            player.Origin = (112, 100);
            player.Tick(Keys.NONE);
            AdvanceSpecialSlot(shot);
            Assert.True(shot.Visible);
        }
        Assert.True(shot.Burning);
        var hp = player.Health;
        enemy.Origin = player.Origin;
        enemy.Hurt(player, 2);
        Assert.Equal(hp - 2, player.Health);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SpeedBurnerContactSkipsASurvivingEnemyOnlyDuringTheDash(bool left)
    {
        var (player, shot) = LaunchBurnerInAir(left);
        PrepareHurtSound();
        var enemy = ChargedTarget(false, 32);
        player.Tick(Keys.NONE);
        var hp = player.Health;
        for (int i = 0; i < 3; i++)
        {
            AdvanceSpecialSlot(shot);
            enemy.Origin = player.Origin;
            enemy.Hurt(player, 2);
            Assert.Equal(hp, player.Health);
            Assert.True(shot.ControlsPlayer(player));
            Assert.False(player.TakingDamage);
            player.Tick(Keys.NONE);
        }
        player.Tick(left ? Keys.RIGHT : Keys.LEFT);
        Assert.False(shot.Burning);
        enemy.Hurt(player, 2);
        Assert.Equal(hp - 2, player.Health);
    }
}
