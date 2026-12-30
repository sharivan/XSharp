using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareX3InterruptedArm(bool second, byte tier, bool nearWall = false, string profile = "x3")
    {
        var player = PrepareEquippedX3Arms(profile);
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
        for (int y = 208; y <= 320; y += 16)
            engine.World.ForegroundLayout.AddMap((nearWall ? 240 : 192, y), CollisionData.SOLID);
        player.ClearFloorContact();
        player.Fall();
        player.Origin = (nearWall ? 228 : 214, 250);
        player.Direction = Direction.LEFT;
        player.ResolvedWallContact = nearWall ? Direction.NONE : Direction.LEFT;
        player.SetAirSpeed(FixedSingle.FromSubpixels(885));
        player.Velocity = (FixedSingle.FromSubpixels(-885), FixedSingle.FromSubpixels(second ? 320 : 64));
        var control = new X3ArmFiringControl();
        control.Begin(second, true);
        byte outgoing = second ? (byte)0x5F : (byte)0x5C;
        for (int i = 0; i < 20 && (control.Image != outgoing || !control.ChecksAirContact); i++)
            control.Step(false, false, false);
        Assert.Equal(outgoing, control.Image);
        Assert.False(control.Emitted);
        player.RestoreNativeArmFiring(control.Snapshot);
        player.RestoreNativeBusterCharge(new(0, 0, 1, 2, 4, second ? (byte)0 : tier, tier));
        player.PushKeys(Keys.LEFT | (second ? Keys.SHOT | Keys.DASH : Keys.NONE));
        return player;
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void X3InterruptedArmDebitsBeforeSlideAndUsesTheIncomingGunEvenWhenContactIsLost(byte tier)
    {
        // Catfish climb 455..457. The slide request retains the outgoing
        // image and speed. The next action launches before requesting fall.
        var player = PrepareX3InterruptedArm(false, tier);
        var origin = player.Origin;
        var velocity = player.Velocity;
        player.Tick(Keys.LEFT);
        Assert.True(player.WallSliding);
        Assert.False(player.NativeArmFiringState.Active);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(velocity, player.Velocity);
        Assert.True(player.TryGetNativeArmorPose(out var pose));
        Assert.Equal(new NativeArmorPose(OriginalGame.X3, false, 0x5C), pose);
        Assert.Equal(0, player.NativeBusterChargeState.FirstStored);
        Assert.Equal(tier, player.NativeBusterChargeState.SecondStored);
        Assert.Empty(engine.Entities.OfType<BusterWeapon>());
        Assert.Equal(0, player.shots);
        player.Tick(Keys.LEFT);
        Assert.True(player.Falling);
        Assert.True(player.MovementRequestPresentation is { Image: 0x2C });
        Assert.Equal(origin, player.Origin);
        Assert.Equal(new Vector(-1, 2), player.Velocity);
        var core = Assert.Single(engine.Entities.OfType<X3ArmOrbWeapon>());
        Assert.Equal(Direction.LEFT, core.InitialDirection);
        Assert.Equal(origin + new Vector(-23, -7), core.Origin);
        Assert.Equal(1, player.shots);
        Assert.Equal(tier, player.NativeBusterChargeState.SecondStored);
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 3)]
    public void X3InterruptedArmFreshJumpUsesCurrentProbeAndReservesSecondShotOnKickEntry(byte tier, byte id)
    {
        // Mirror the Catfish probe. A wall on the right yields the same
        // firing direction as the left wall tested below.
        var player = PrepareX3InterruptedArm(true, tier, nearWall: true);
        var origin = player.Origin;
        var velocity = player.Velocity;
        const Keys held = Keys.LEFT | Keys.SHOT | Keys.JUMP | Keys.DASH;
        player.Tick(held);
        Assert.Equal(1, player.WallJumpAge);
        Assert.Equal(PlayerState.WALL_JUMP, player.State);
        Assert.Equal(Direction.LEFT, player.Direction);
        Assert.Equal(0x40, player.WalkingResumeUpdatesRemaining);
        Assert.False(player.NativeArmFiringState.Active);
        Assert.True(player.TryGetNativeArmorPose(out var pose));
        Assert.Equal(new NativeArmorPose(OriginalGame.X3, false, 0x5F), pose);
        Assert.Equal(0, player.NativeBusterChargeState.SecondStored);
        Assert.Equal(0, player.NativeBusterChargeState.PaletteLevel);
        Assert.Empty(engine.Entities.OfType<BusterWeapon>());
        Assert.Equal(origin, player.Origin);
        Assert.Equal(velocity, player.Velocity);
        player.Tick(held);
        Assert.Equal(2, player.WallJumpAge);
        Assert.Equal(Direction.RIGHT, player.Direction);
        Assert.Equal(2, player.NativeBusterChargeState.Phase);
        Assert.False(player.TryGetNativeArmorPose(out _));
        Assert.True(player.Shooting);
        var shot = Assert.Single(engine.Entities.OfType<NativeX3Buster>());
        Assert.Equal(id, shot.WeaponId);
        Assert.Equal(Direction.RIGHT, shot.InitialDirection);
        Assert.Equal(origin + new Vector(20, -6), shot.Origin);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(velocity, player.Velocity);
        for (int age = 3; age <= 6; age++)
        {
            player.Tick(held);
            Assert.Equal(age, player.WallJumpAge);
            Assert.Equal(origin, player.Origin);
            Assert.Equal(FixedSingle.FromSubpixels(age == 6 ? -0x553 : 320), player.Velocity.Y);
        }
        Assert.Equal(FixedSingle.FromSubpixels(-885), player.Velocity.X);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3InterruptedArmUsesPoolOnDispatchOnlyAndDropsARejectedRequest(bool freeOnDispatch)
    {
        var player = PrepareX3InterruptedArm(false, 2);
        PrepareRideArmorSprites();
        engine.UseOriginalObjectSlots = true;
        var pool = engine.X3WeaponPool().Pool;
        for (int i = 0; i < 9; i++)
            Assert.True(pool.TryAllocate(1000 + i, out _));
        player.Tick(Keys.LEFT);
        Assert.Equal(0, player.NativeBusterChargeState.FirstStored);
        if (freeOnDispatch)
            pool.Release(1000, Vector.NULL_VECTOR);
        player.Tick(Keys.LEFT);
        if (!freeOnDispatch)
            pool.Release(1000, Vector.NULL_VECTOR);
        player.Tick(Keys.NONE);
        Assert.Equal(freeOnDispatch ? 1 : 0, player.shots);
        Assert.Equal(0, player.NativeBusterChargeState.FirstStored);
        Assert.Equal(2, player.NativeBusterChargeState.SecondStored);
    }

    [Fact]
    public void X3InterruptedArmDirectAirborneSecondShotKeepsTheEntryUpdateStationary()
    {
        // Catfish heart 262..265. The left probe hits $3B, the right
        // probe misses, and the previous side bits are clear.
        var player = PrepareX3InterruptedArm(true, 2);
        player.Origin = (219, 250);
        player.ResolvedWallContact = Direction.NONE;
        Assert.Equal(Direction.LEFT, player.GetWallJumpDir());
        player.RestoreNativeArmFiring(default);
        const Keys travel = Keys.LEFT | Keys.DASH;
        player.PushKeys(travel);
        var before = (player.Origin, player.Velocity);
        player.Tick(travel | Keys.SHOT);
        Assert.Equal(before, (player.Origin, player.Velocity));
        Assert.True(player.NativeArmFiringState is
            { Active: true, Second: true, Air: true, Script: 0xCDB4, Remaining: 2, EntryDeferred: false });
        Assert.Equal(2, player.NativeBusterChargeState.SecondStored);
        Assert.Equal(0, player.PendingX3ArmRequest);
        Assert.Empty(engine.Entities.OfType<BusterWeapon>());

        player.Tick(travel | Keys.SHOT | Keys.JUMP);
        Assert.Equal(before, (player.Origin, player.Velocity));
        Assert.Equal(1, player.WallJumpAge);
        Assert.Equal(PlayerState.WALL_JUMP, player.State);
        Assert.False(player.NativeArmFiringState.Active);
        Assert.Equal(0, player.NativeBusterChargeState.SecondStored);
        Assert.Equal(8, player.PendingX3ArmRequest);
        Assert.Equal(0x40, player.WalkingResumeUpdatesRemaining);
        Assert.Equal(Direction.LEFT, player.Direction);
        player.Tick(travel | Keys.SHOT | Keys.JUMP);
        Assert.Equal(Direction.RIGHT, player.Direction);
        var shot = Assert.Single(engine.Entities.OfType<NativeX3Buster>());
        Assert.Equal(Direction.RIGHT, shot.InitialDirection);
        Assert.Equal(before.Origin + new Vector(20, -6), shot.Origin);
    }

    [Theory]
    [InlineData(false, true, false)]
    [InlineData(true, false, false)]
    [InlineData(true, true, true)]
    public void X3InterruptedArmDirectEntryDelaySurvivesRestoreOnlyForAirborneSecondShots(
        bool second, bool airborne, bool deferred)
    {
        var control = new X3ArmFiringControl();
        control.Begin(second, airborne);
        var entry = control.Snapshot;
        Assert.Equal(deferred, entry.EntryDeferred);
        var restored = new X3ArmFiringControl();
        restored.Restore(entry);
        Assert.Equal(deferred, restored.Step(false, false, !airborne).DeferredMotion);
        if (deferred)
        {
            Assert.Equal(entry with { EntryDeferred = false }, restored.Snapshot);
            Assert.True(restored.ChecksAirContact);
            Assert.False(restored.Step(false, false, false).DeferredMotion);
            Assert.Equal(1, restored.Snapshot.Remaining);
        }
    }

    [Theory]
    [InlineData(false, 18)]
    [InlineData(true, 19)]
    public void X3InterruptedArmWallKickPausesTheFiringTimerButStillAdvancesTheAirPose(bool second, int lastFiringVisit)
    {
        // Climb 457..476 fires just before the kick. Heart 264..283
        // dispatches the shot on the kick's second visit instead.
        var player = PrepareX3InterruptedArm(second, 2, nearWall: second);
        if (!second)
        {
            player.Tick(Keys.LEFT);
            player.Tick(Keys.LEFT);
            Assert.True(player.Falling && player.Shooting);
        }
        var held = Keys.LEFT | Keys.JUMP | (second ? Keys.SHOT | Keys.DASH : Keys.NONE);
        player.Tick(held);
        Assert.Equal(1, player.WallJumpAge);
        for (int visit = 2; visit <= lastFiringVisit; visit++)
        {
            player.Tick(held);
            Assert.True(player.Shooting);
            if (visit >= 14)
            {
                var air = player.AirPresentation;
                Assert.True(air is { Image: 0x22 } && air.Value.Ticks == 4 - ((visit - 14) & 3));
            }
        }
        player.Tick(held);
        Assert.False(player.Shooting);
        Assert.True(player.AirPresentation is { Image: 0x19 });
    }

    [Theory]
    [InlineData(false, 2, 0, 6, 0)]
    [InlineData(true, 0, 0, 0, 0)]
    [InlineData(true, 1, 0, 2, 0x40)]
    [InlineData(true, 2, 0, 8, 0x40)]
    [InlineData(true, 2, 0x80, 8, 0)]
    public void X3InterruptedArmOnlyLosesTheLeftSideWhenThePaletteResets(
        bool second, byte tier, byte saber, byte request, int wall)
    {
        // Enter the interrupt helper before another charge update can
        // discard the synthetic saber stock on this isolated host.
        var player = PrepareX3InterruptedArm(second, tier);
        player.ResolvedWallContact = Direction.NONE;
        player.Origin = (219, 250);
        player.RestoreNativeBusterCharge(player.NativeBusterChargeState with { SaberStored = saber });
        player.PushKeys(Keys.LEFT | Keys.JUMP);
        var interrupt = typeof(Player).GetMethod("TryInterruptX3ArmWithKick",
            BindingFlags.Instance | BindingFlags.NonPublic)!;
        Assert.True((bool)interrupt.Invoke(player, null)!);
        Assert.Equal(PlayerState.WALL_JUMP, player.State);
        Assert.Equal(request, player.PendingX3ArmRequest);
        Assert.Equal(wall, player.WalkingResumeUpdatesRemaining);
    }

    [Fact]
    public void X3InterruptedArmNeedsAJumpEdgeWhenOnlyTheCurrentProbeHits()
    {
        var player = PrepareX3InterruptedArm(true, 2, nearWall: true);
        const Keys held = Keys.LEFT | Keys.JUMP | Keys.DASH | Keys.SHOT;
        player.PushKeys(held);
        player.Tick(held);
        Assert.True(player.NativeArmFiringState.Active);
        Assert.Equal(0, player.WallJumpAge);
        Assert.Equal(2, player.NativeBusterChargeState.SecondStored);
        Assert.Equal(0, player.PendingX3ArmRequest);
    }

    [Theory]
    [InlineData("x2")]
    [InlineData("custom")]
    public void X3InterruptedArmLeavesMixedProfilesOnTheirExistingPath(string profile)
    {
        var player = PrepareX3InterruptedArm(false, 2, profile: profile);
        player.Tick(Keys.LEFT);
        Assert.Equal(0, player.PendingX3ArmRequest);
        // The outgoing $5C has no valid gun origin in the old path.
        Assert.True(player.WallSliding);
        Assert.Equal(2, player.NativeBusterChargeState.FirstStored);
        Assert.Empty(engine.Entities.OfType<X3ArmOrbWeapon>());
    }

    [Fact]
    public void X3InterruptedArmRequestSurvivesTheBusterExtensionAndClearsOnUnequip()
    {
        var player = PrepareX3InterruptedArm(true, 2, nearWall: true);
        player.Tick(Keys.LEFT | Keys.SHOT | Keys.JUMP);
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var capture = typeof(BaseEngine).GetMethod("CapturePlayerBusterRuntime", flags)!;
        var restore = typeof(BaseEngine).GetMethod("RestorePlayerBusterRuntime", flags)!;
        string json = (string)capture.Invoke(engine, null)!;
        using var document = System.Text.Json.JsonDocument.Parse(json);
        Assert.Equal(8, document.RootElement.GetProperty("PendingX3ArmRequest").GetByte());
        restore.Invoke(engine, [null]);
        Assert.Equal(0, player.PendingX3ArmRequest);
        restore.Invoke(engine, [json]);
        Assert.Equal(8, player.PendingX3ArmRequest);
        engine.EquipArmor(ArmorParts.Arms, null);
        Assert.Equal(0, player.PendingX3ArmRequest);
        Assert.IsType<InvalidDataException>(Assert.Throws<TargetInvocationException>(() =>
            restore.Invoke(engine, [json])).InnerException);
        player.Tick(Keys.LEFT | Keys.JUMP);
        Assert.Empty(engine.Entities.OfType<BusterWeapon>());
    }
}
