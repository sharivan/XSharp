using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareX2Launch(string weapon, bool bounded = true)
    {
        var player = PrepareX2WeaponSlots(bounded, weapon);
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        engine.PlayerBuster = BusterProfile.X2;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        var weapons = new Sheet();
        Weapon.AddSequences(weapons);
        names["X Weapons"] = sheets.Count;
        sheets.Add(weapons);
        return player;
    }

    private static void CompleteX2LaunchMotion(Player player, Weapon shot)
    {
        // Player collision already resolved at (100,100). The weapon pass reads
        // the integrated position, even if the player's animation has changed.
        player.State = PlayerState.STAND;
        typeof(Player).GetField("armMotionIntegrated", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, true);
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(player, new Vector(112.5, 103.25));
        shot.NotifySpawn();
        shot.PostSpawn();
    }

    [Theory]
    [InlineData(BaseEngine.SpinWheelWeaponId, false)]
    [InlineData(BaseEngine.SpinWheelWeaponId, true)]
    [InlineData(BaseEngine.StrikeChainWeaponId, false)]
    [InlineData(BaseEngine.StrikeChainWeaponId, true)]
    [InlineData(BaseEngine.SpeedBurnerWeaponId, false)]
    public void X2WeaponLaunchRetainsFallPhaseUntilTheWeaponPass(string id, bool charged)
    {
        var player = PrepareX2Launch(id);
        int energy = engine.GetWeaponEnergy(id);
        var slots = engine.X2WeaponPool().Pool;
        Assert.True(slots.TryAllocate(1000, out _));
        slots.Release(1000, new Vector(0.25, 0.75));
        foreach (var direction in new[] { Direction.LEFT, Direction.RIGHT })
        foreach (int age in new[] { 0, 3, 4, 7, 8, 11 })
        {
            Assert.True(engine.TrySetWeaponEnergy(id, energy));
            player.SetFiringPose(PlayerState.FALL, direction, 0);
            typeof(Player).GetField("x1FallGunAge", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, (byte)age);
            Assert.True(engine.TryFireSelectedWeapon(player, charged));
            var shot = Assert.Single(engine.Entities.OfType<Weapon>(), w => !w.MarkedToRemove);
            CompleteX2LaunchMotion(player, shot);
            Assert.Equal(new Vector(112.25 + (direction == Direction.RIGHT ? 25 : -25), 103.75 - 8 + age / 4), shot.Origin);
            shot.Kill();
        }
    }

    [Fact]
    public void X2WeaponLaunchSamplesJumpFlagsWithoutSlotLimits()
    {
        var player = PrepareX2Launch(BaseEngine.SpeedBurnerWeaponId, bounded: false);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        foreach (var direction in new[] { Direction.LEFT, Direction.RIGHT })
        foreach (int age in new[] { 0, 3, 4, 7, 8, 11 })
        {
            player.SetFiringPose(PlayerState.JUMP, direction, 0);
            typeof(Player).GetField("jumping", flags)!.SetValue(player, true);
            typeof(Player).GetField("immediateWalkingJump", flags)!.SetValue(player, false);
            typeof(Player).GetField("jumpingFrames", flags)!.SetValue(player, age + 1);
            Assert.Equal((byte)(2 + 2 * (age / 4)), player.CaptureX2GunPose());
            Assert.True(engine.TryFireSelectedWeapon(player, false));
            var shot = Assert.Single(engine.Entities.OfType<Weapon>(), w => !w.MarkedToRemove);
            CompleteX2LaunchMotion(player, shot);
            Assert.Equal(new Vector(112 + (direction == Direction.RIGHT ? 25 : -25), 103 - (age < 4 ? 6 : 8)), shot.Origin);
            shot.Kill();
        }
    }

    [Theory]
    [InlineData(PlayerWeaponKind.Lemon)]
    [InlineData(PlayerWeaponKind.SemiCharged)]
    [InlineData(PlayerWeaponKind.Charged)]
    public void X2WeaponLaunchBusterSharesLastSlotWithSpecialWeapons(PlayerWeaponKind kind)
    {
        var player = PrepareX2Launch(BaseEngine.SpeedBurnerWeaponId);
        engine.TrySelectWeapon(null!);
        var slots = engine.X2WeaponPool().Pool;
        for (int i = 0; i < 9; i++) Assert.True(slots.TryAllocate(1000 + i, out _));
        void Fire()
        {
            if (kind == PlayerWeaponKind.Lemon) player.ShootLemon();
            else if (kind == PlayerWeaponKind.SemiCharged) player.ShootSemiCharged();
            else player.ShootCharged();
        }
        player.SetFiringPose(PlayerState.GOING_UP, Direction.LEFT, 0);
        Fire();
        Assert.Empty(engine.Entities.OfType<Weapon>());
        Assert.Equal(0, player.shots);
        slots.Release(1008, new Vector(0.25, 0.75));
        Fire();
        var shot = Assert.Single(engine.Entities.OfType<Weapon>());
        Assert.True(slots.TryGetOwnedSlot(shot.Index, out var slot));
        Assert.Equal(0x12D8, slot.Address);
        CompleteX2LaunchMotion(player, shot);
        Assert.Equal(new Vector(87.25, 95.75), shot.Origin);
        shot.Kill();
        Assert.Equal(1, slots.FreeCount);
        Assert.True(engine.TrySelectWeapon(BaseEngine.SpeedBurnerWeaponId));
        Assert.True(engine.TryFireSelectedWeapon(player, false));
        Assert.Equal(0, slots.FreeCount);
    }

    [Theory]
    [InlineData(PlayerState.WALL_SLIDE, 0, 48, false, 18, -9)]
    [InlineData(PlayerState.WALL_SLIDE, 4, 48, false, 18, -9)]
    [InlineData(PlayerState.WALL_SLIDE, 5, 48, true, 18, -9)]
    [InlineData(PlayerState.WALL_SLIDE, 6, 50, true, 15, -5)]
    [InlineData(PlayerState.WALL_SLIDE, 11, 50, true, 15, -5)]
    [InlineData(PlayerState.WALL_SLIDE, 12, 52, true, 19, -2)]
    [InlineData(PlayerState.WALL_JUMP, 4, 54, false, 15, -5)]
    [InlineData(PlayerState.WALL_JUMP, 6, 56, false, 18, -9)]
    [InlineData(PlayerState.LADDER, 0, 68, false, 16, -6)]
    public void X2WeaponLaunchUsesContactPoseBeforeAdvanceAndFacingAfterAdvance(
        PlayerState state, int age, byte pose, bool reverse, int dx, int dy)
    {
        var player = PrepareX2Launch(BaseEngine.SpeedBurnerWeaponId);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        PlayerWeaponController controller = engine.Entities.Create<PlayerWeaponController>();
        controller.Spawn();
        controller.NotifySpawn();
        controller.PostSpawn();
        var create = typeof(PlayerWeaponController).GetMethod("Create", flags)!;
        foreach (var side in new[] { Direction.RIGHT, Direction.LEFT })
        {
            void Prepare()
            {
                player.SetFiringPose(state, side, 0);
                typeof(Player).GetField("wallSlideFrameCounter", flags)!.SetValue(player, age);
                typeof(Player).GetField("wallJumpFrameCounter", flags)!.SetValue(player, age);
                typeof(Player).GetProperty(nameof(Player.WallJumping))!.SetValue(player, state == PlayerState.WALL_JUMP);
            }
            var facing = reverse ? side.Oposite() : side;
            var expected = new Vector(112 + (facing == Direction.RIGHT ? dx : -dx), 103 + dy);
            Prepare();
            Assert.True(engine.TrySelectWeapon(BaseEngine.SpeedBurnerWeaponId));
            Assert.Equal(player.Origin.RoundToFloor() + (facing == Direction.RIGHT ? dx : -dx, dy), player.SpecialWeaponGunOrigin);
            Assert.True(engine.TryFireSelectedWeapon(player, false));
            var special = Assert.Single(engine.Entities.OfType<X2SpeedBurnerWeapon>(), w => !w.MarkedToRemove);
            CompleteX2LaunchMotion(player, special);
            Assert.Equal(facing, special.Direction);
            Assert.Equal(expected, special.Origin);
            special.Kill();

            Prepare();
            engine.TrySelectWeapon(null!);
            player.ShootLemon();
            var lemon = Assert.Single(engine.Entities.OfType<BusterLemon>(), w => !w.MarkedToRemove);
            CompleteX2LaunchMotion(player, lemon);
            Assert.Equal(facing, lemon.Direction);
            Assert.Equal(expected, lemon.Origin);
            lemon.Kill();

            Prepare();
            var native = Assert.IsType<NativeBuster>(create.Invoke(controller, [player, PlayerWeaponKind.Lemon, false]));
            Assert.Equal(pose, native.PoseIndex);
            Assert.Equal(facing == Direction.RIGHT, native.FacingRight);
            native.Spawn();
            native.Kill();
        }
    }

    [Fact]
    public void X2WeaponLaunchNativeBusterImportsAndReusesNinthSharedSlot()
    {
        var player = PrepareX2Launch(BaseEngine.SpinWheelWeaponId);
        PlayerWeaponController controller = engine.Entities.Create<PlayerWeaponController>();
        controller.Spawn();
        controller.NotifySpawn();
        controller.PostSpawn();
        var memory = new byte[8192];
        for (int i = 0; i < 8; i++) memory[0x10D8 + 64 * i] = 1;
        memory[0x12DC] = 192;
        controller.ImportInitialState(memory);
        var slots = engine.X2WeaponPool().Pool;
        Assert.Equal(1, slots.FreeCount);
        var create = typeof(PlayerWeaponController).GetMethod("Create", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var shot = Assert.IsType<NativeBuster>(create.Invoke(controller, [player, PlayerWeaponKind.Lemon, false]));
        Assert.Equal(0x12D8, shot.NativeSlotAddress);
        shot.Spawn();
        Assert.False(engine.TryFireSelectedWeapon(player, false));
        shot.Kill();
        Assert.Equal(1, slots.FreeCount);
    }
}
