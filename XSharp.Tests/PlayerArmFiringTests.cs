using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(XSharp.Engine.Entities.PlayerState.PRE_DASH)]
    [InlineData(XSharp.Engine.Entities.PlayerState.DASH)]
    [InlineData(XSharp.Engine.Entities.PlayerState.POST_DASH)]
    public void X2NeonReleaseUsesIncomingDashPoseBeforeSupportLossChangesIt(XSharp.Engine.Entities.PlayerState pose)
    {
        var player = PrepareEquippedX3Arms("x2");
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        player.ClearFloorContact(); player.Origin = (128, 320); player.Direction = Direction.RIGHT;
        player.Dash(Direction.RIGHT);
        typeof(XSharp.Engine.Entities.Player).GetField("state", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, pose);
        player.RestoreNativeBusterCharge(new(200, 10, 1, 1, 4, 2, 2)); player.PushKeys(Keys.SHOT);
        player.Tick(Keys.RIGHT | Keys.JUMP);
        Assert.True(player.NativeArmFiringState.Active, "Dash release was lost to support-loss control: " + pose);
        Assert.Equal(FixedSingle.FromSubpixels(-0x553), player.Velocity.Y);
        Assert.Equal(FixedSingle.FromSubpixels(0x178), player.AirSpeed);
    }

    [Theory]
    [InlineData(true, 0)] [InlineData(true, 1)] [InlineData(true, 16)] [InlineData(true, 17)]
    [InlineData(false, 0)] [InlineData(false, 1)] [InlineData(false, 16)] [InlineData(false, 17)]
    [InlineData(true, 18)] [InlineData(false, 18)]
    public void X2NeonReleaseClassifiesAirDashEntryActiveRecoveryAndExpiredUpdates(bool command, int age)
    {
        var player = PrepareEquippedX3Arms("x2");
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        player.ClearFloorContact(); player.Fall(); player.Origin = (128, 320);
        player.Velocity = (0, FixedSingle.FromSubpixels(192));
        player.Direction = Direction.RIGHT;
        player.SetAirSpeed(engine.PlayerPhysics.WalkingSpeed);
        player.RestoreNativeBusterCharge(new(200, 10, 1, 1, 4, 2, 2));
        player.PushKeys(Keys.SHOT);
        if (command) { player.Tick(Keys.RIGHT | Keys.SHOT); player.Tick(Keys.SHOT); }
        var held = Keys.RIGHT | (command ? Keys.NONE : Keys.DASH);
        for (int i = 0; i < age; i++) player.Tick(held | Keys.SHOT);
        var before = player.ArmorAirDashState;
        player.Tick(held | Keys.JUMP);
        Assert.True(player.NativeArmFiringState.Active, $"No arm firing at {command}/{age}; before={before}");
        if (age == 18)
        {
            Assert.Equal(ArmorAirDashPhase.Inactive, before.Phase);
            Assert.True(player.Velocity.Y >= 0, "An expired dash incorrectly granted a free midair jump.");
            return;
        }
        Assert.Equal(FixedSingle.FromSubpixels(-0x553), player.Velocity.Y);
        Assert.Equal(FixedSingle.FromSubpixels(0x178), player.AirSpeed);
        var height = player.Origin.Y;
        player.Tick(Keys.RIGHT | Keys.JUMP);
        Assert.True(player.Origin.Y < height, $"No Neon ascent at {command}/{age}");
    }

    [Theory]
    [InlineData(OriginalGame.X2, false)]
    [InlineData(OriginalGame.X2, true)]
    [InlineData(OriginalGame.X3, false)]
    [InlineData(OriginalGame.X3, true)]
    public void NativeFiringPresentationReadsTheSimulationImageWithoutAdvancingIt(OriginalGame game, bool airborne)
    {
        var player = PrepareEquippedX3Arms();
        engine.EquipArmor(ArmorParts.Arms, new(game));
        SnesArmFiringControl control = game == OriginalGame.X2 ? new X2ArmFiringControl() : new X3ArmFiringControl();
        foreach (bool second in new[] { false, true })
        {
            control.Begin(second, airborne);
            for (int tick = 0; control.Active && tick < 60; tick++)
            {
                player.RestoreNativeArmFiring(control.Snapshot);
                var before = player.NativeArmFiringState;
                var hitbox = player.Hitbox;
                var origin = player.Origin;
                for (int draw = 0; draw < 3; draw++)
                {
                    Assert.True(player.TryGetNativeArmorPose(out var pose));
                    Assert.Equal(new NativeArmorPose(game, false, control.Image), pose);
                    Assert.True(NativeArmorPoseAtlas.Poses.ContainsKey(pose));
                }
                Assert.Equal(before, player.NativeArmFiringState);
                Assert.Equal(hitbox, player.Hitbox);
                Assert.Equal(origin, player.Origin);
                control.Step(false, false, !airborne);
            }
        }
    }

    [Theory]
    [InlineData(OriginalGame.X3, false, false)]
    [InlineData(OriginalGame.X3, true, false)]
    [InlineData(OriginalGame.X2, false, false)]
    [InlineData(OriginalGame.X2, true, false)]
    [InlineData(OriginalGame.X3, true, true)]
    [InlineData(OriginalGame.X2, true, true)]
    public void EquippedAirDashChargeReleaseMatchesOriginalNeonJumpPositionAndVelocity(OriginalGame game, bool jump, bool matchPhysics)
    {
        var player = PrepareEquippedX3Arms(matchPhysics && game == OriginalGame.X2 ? "x2" : "x3");
        if (matchPhysics)
            engine.PlayerPhysics = PlayerPhysicsProfile.FromName(game == OriginalGame.X2 ? "x2" : "x3");
        player.ApplyConsolePhysics(engine.PlayerPhysics);
        engine.EquipArmor(ArmorParts.Arms, new(game));
        player.ClearFloorContact();
        player.Fall();
        player.Origin = (128, 320);
        player.Velocity = (0, FixedSingle.FromSubpixels(192));
        player.Direction = Direction.RIGHT;
        player.SetAirSpeed(PlayerPhysicsProfile.Legacy.WalkingSpeed);
        player.RestoreNativeBusterCharge(new(game == OriginalGame.X3 ? (byte) 201 : (byte) 200, 10, 1, 1, 4, 2, 2));
        player.PushKeys(Keys.SHOT);
        player.Tick(Keys.SHOT | Keys.DASH | Keys.RIGHT);
        Assert.True(player.AirDashing);
        string name = jump ? "neon-jump" : "release-only";
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", game.ToString().ToLowerInvariant() + "-neon-jump.csv"))
            .Skip(1).Select(line => line.Split(',')).Where(row => row[0] == name).ToArray();
        int N(string[] row, int i) => int.Parse(row[i], System.Globalization.CultureInfo.InvariantCulture);
        Vector nativeOrigin = new(FixedSingle.FromSubpixels(N(rows[0], 7)), FixedSingle.FromSubpixels(N(rows[0], 8)));
        Vector offset = nativeOrigin - new Vector(128, 320);
        player.Origin = nativeOrigin - offset;
        player.Velocity = (FixedSingle.FromSubpixels(N(rows[0], 9)), FixedSingle.FromSubpixels(-N(rows[0], 10)));
        int compared = 0;
        foreach (var row in rows.Skip(1).Where(row => jump || N(row, 1) <= 235))
        {
            int pad = N(row, 4);
            var keys = Keys.NONE;
            if ((pad & 1) != 0)
                keys |= Keys.JUMP;
            if ((pad & 2) != 0)
                keys |= Keys.DASH;
            if ((pad & 4) != 0)
                keys |= Keys.RIGHT;
            if ((pad & 8) != 0)
                keys |= Keys.SHOT;
            string before = $"state={player.State} VY={player.Velocity.Y} landed={player.Landed} ceiling={player.BlockedUp}";
            player.Tick(keys);
            var expectedPosition = new Vector(FixedSingle.FromSubpixels(N(row, 7)), FixedSingle.FromSubpixels(N(row, 8)));
            Assert.True(expectedPosition == player.Origin + offset, $"{game}/{N(row, 1)}: expected {expectedPosition}, got {player.Origin + offset}; before {before}; after state={player.State} VY={player.Velocity.Y} landed={player.Landed} ceiling={player.BlockedUp} lastVY={player.LastVelocity.Y}");
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(N(row, 9)), FixedSingle.FromSubpixels(-N(row, 10))), player.Velocity);
            Assert.Equal(FixedSingle.FromSubpixels(N(row, 11)), player.AirSpeed);
            Assert.Equal(N(row, 19), player.NativeBusterChargeState.FirstStored);
            Assert.Equal(N(row, 20), player.NativeBusterChargeState.SecondStored);
            var firing = player.NativeArmFiringState;
            Assert.Equal(N(row, 5) == 0x4E, firing.Active);
            if (firing.Active)
            {
                Assert.Equal((ushort) N(row, 15), firing.Script);
                Assert.Equal((byte) N(row, 16), firing.Remaining);
            }
            if (firing.Active || N(row, 5) == 8 && N(row, 6) == 0)
            {
                Assert.True(player.TryGetNativeArmorPose(out var pose), $"Missing arm image at {game}/{row[1]}");
                Assert.Equal(new NativeArmorPose(game, false, (byte)(N(row, 14) & 127)), pose);
            }
            else if (matchPhysics && N(row, 5) == 8)
            {
                Assert.False(player.TryGetNativeArmorPose(out _));
                var air = Assert.IsType<XSharp.Engine.Entities.Player.X1AirPose>(player.AirPresentation);
                Assert.Equal(N(row, 14) & 127, air.Image);
                Assert.Equal(N(row, 16), air.Ticks);
            }
            compared++;
        }
        Assert.Equal(jump ? 46 : 12, compared);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AirborneStoredShotKeepsReadingTheArmRowWhileMovementIsFalling(bool right)
    {
        var player = PrepareEquippedX3Arms();
        player.ClearFloorContact();
        player.Fall();
        player.Direction = right ? Direction.RIGHT : Direction.LEFT;
        var control = new X3ArmFiringControl();
        control.Begin(true, true);
        int samples = 0;
        for (int tick = 0; control.Active && tick < 60; tick++, control.Step(false, false, false))
        {
            if (control.Image != 0x62)
                continue;
            player.RestoreNativeArmFiring(control.Snapshot);
            // Catfish climb 215. The $62 arm cell places the gun 24 pixels
            // ahead and three above X, independently of the usual fall pose.
            player.Origin = new Vector(847.25 + samples, 1591.75 - samples);
            Assert.True(player.TryGetMotionGunOrigin(player.Direction, out Vector gun));
            Assert.Equal(new Vector(847 + samples + (right ? 24 : -24), 1588 - samples), gun);
            samples++;
        }
        Assert.True(samples >= 3);
    }

    [Theory]
    [InlineData(OriginalGame.X2, false, false)]
    [InlineData(OriginalGame.X2, false, true)]
    [InlineData(OriginalGame.X2, true, false)]
    [InlineData(OriginalGame.X2, true, true)]
    [InlineData(OriginalGame.X3, false, false)]
    [InlineData(OriginalGame.X3, false, true)]
    [InlineData(OriginalGame.X3, true, false)]
    [InlineData(OriginalGame.X3, true, true)]
    public void WallSlideRequestRetainsOnlyTheLastArmImageForOneTick(OriginalGame game, bool left, bool second)
    {
        var player = PrepareEquippedX3Arms(game == OriginalGame.X2 ? "x2" : "x3");
        player.ApplyConsolePhysics(game == OriginalGame.X2 ? PlayerPhysicsProfile.MegaManX2 : PlayerPhysicsProfile.MegaManX3);
        engine.EquipArmor(ArmorParts.Arms, new(game));
        for (int y = 208; y <= 320; y += 16)
            engine.World.ForegroundLayout.AddMap((left ? 192 : 240, y), CollisionData.SOLID);
        player.ClearFloorContact();
        player.Fall();
        player.Origin = (left ? 214 : 233, 250);
        player.Direction = player.ResolvedWallContact = left ? Direction.LEFT : Direction.RIGHT;
        Keys toward = left ? Keys.LEFT : Keys.RIGHT;
        SnesArmFiringControl control = game == OriginalGame.X2 ? new X2ArmFiringControl() : new X3ArmFiringControl();
        control.Begin(second, true);
        for (int tick = 0; tick < 30 && !control.Emitted; tick++)
            control.Step(false, false, false);
        Assert.True(control.Emitted);
        player.RestoreNativeArmFiring(control.Snapshot);
        player.PushKeys(toward);
        player.Tick(toward);
        Assert.True(player.WallSliding);
        Assert.False(player.NativeArmFiringState.Active);
        Assert.True(player.TryGetNativeArmorPose(out var pose));
        Assert.Equal(new NativeArmorPose(game, false, control.Image), pose);
        player.Tick(toward);
        Assert.False(player.TryGetNativeArmorPose(out _));
        // No displacement on the request, hence no fresh horizontal
        // contact. The first wall update selects $27 and requests fall.
        Assert.True(player.Falling);
        Assert.True(player.MovementRequestPresentation is { Image: 0x27 });
    }

    private Probe PrepareEquippedX3Arms(string profile = "x3")
    {
        PrepareX2Boots(profile);
        var player = PrepareNativeChargeHost();
        engine.PlayerBuster = BusterProfile.FromName(profile);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        // A real floor is required: a firing pose losing support takes the native air branch.
        for (int x = 0; x < 256; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 96), CollisionData.SOLID);
        player.Origin += new Vector(0, 95 - player.CollisionBox.Bottom);
        player.ConfirmFloorContact();
        Assert.True(player.Landed);
        return player;
    }

    [Theory]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void AirArmShotFromOrdinaryAscentRetainsTheLastPoseUntilFallingStarts(OriginalGame game)
    {
        var player = PrepareEquippedX3Arms(game == OriginalGame.X2 ? "x2" : "x3");
        player.ApplyConsolePhysics(game == OriginalGame.X2 ? PlayerPhysicsProfile.MegaManX2 : PlayerPhysicsProfile.MegaManX3);
        engine.EquipArmor(ArmorParts.Arms, new(game));
        player.ClearFloorContact();
        player.Origin = (128, 320);
        player.AscendingJump(8);
        player.Velocity = (0, FixedSingle.FromSubpixels(-851));
        player.RestoreNativeBusterCharge(new(game == OriginalGame.X3 ? (byte)201 : (byte)200, 10, 1, 1, 4, 2, 2));
        player.PushKeys(Keys.SHOT | Keys.JUMP);
        player.Tick(Keys.JUMP);
        Assert.True(player.NativeArmFiringState is { Active: true, Air: true });
        NativeArmorPose last = default;
        for (int i = 0; i < 32 && player.NativeArmFiringState.Active; i++)
        {
            Assert.True(player.TryGetNativeArmorPose(out last));
            player.Tick(Keys.JUMP);
        }
        Assert.False(player.NativeArmFiringState.Active);
        Assert.True(player.Falling);
        Assert.True(player.TryGetNativeArmorPose(out var outgoing));
        Assert.Equal(last, outgoing);
        player.Tick(Keys.JUMP);
        Assert.False(player.TryGetNativeArmorPose(out _));
        Assert.True(player.AirPresentation is { Image: 27, Ticks: 3 });
    }

    [Theory]
    [InlineData(OriginalGame.X2)]
    [InlineData(OriginalGame.X3)]
    public void AirArmFallContinuationSurvivesAnOptionalSnapshotAndEndsOnEquipmentChange(OriginalGame game)
    {
        var player = PrepareEquippedX3Arms();
        engine.EquipArmor(ArmorParts.Arms, new(game));
        player.ClearFloorContact();
        player.Fall();
        player.Origin = (128, 320);
        player.Velocity = (0, FixedSingle.FromSubpixels(45));
        player.RestoreNativeArmFallRemainder(true);
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var capture = typeof(BaseEngine).GetMethod("CapturePlayerBusterRuntime", flags)!;
        var restore = typeof(BaseEngine).GetMethod("RestorePlayerBusterRuntime", flags)!;
        string json = (string) capture.Invoke(engine, null)!;
        using var document = System.Text.Json.JsonDocument.Parse(json);
        Assert.True(document.RootElement.GetProperty("ArmFallRemainder").GetBoolean());
        restore.Invoke(engine, [null]);
        Assert.False(player.NativeArmFallRemainder);
        restore.Invoke(engine, [json]);
        Assert.True(player.NativeArmFallRemainder);
        player.Tick(Keys.NONE);
        Assert.Equal(FixedSingle.FromSubpixels(109), player.Velocity.Y);
        engine.EquipArmor(ArmorParts.Arms, null);
        Assert.False(player.NativeArmFallRemainder);
    }

    [Theory]
    [InlineData("x1", 141, 1)]
    [InlineData("x2", 201, 2)]
    [InlineData("x3", 201, 2)]
    public void EquippedX3ArmsUseNativeChargeAndDelayedEmissionAcrossBaseProfiles(string profile, int held, byte level)
    {
        var player = PrepareEquippedX3Arms(profile);
        for (int i = 0; i < held; i++)
            TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(level, player.NativeBusterChargeState.FirstStored);
        Assert.Equal(level, player.NativeBusterChargeState.SecondStored);
        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.True(player.NativeArmFiringState.Active);
        Assert.Empty(engine.Entities.OfType<X3ArmOrbWeapon>());
        for (int i = 0; i < 7; i++)
            TickOnlyWeaponInput(player, Keys.NONE);
        Assert.Single(engine.Entities.OfType<X3ArmOrbWeapon>());
        Assert.Equal(0, player.NativeBusterChargeState.FirstStored);
        Assert.Equal(level, player.NativeBusterChargeState.SecondStored);
        for (int i = 0; i < 25; i++)
            TickOnlyWeaponInput(player, Keys.NONE);
        Assert.False(player.NativeArmFiringState.Active);
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.True(player.NativeArmFiringState.Second);
        for (int i = 0; i < 9; i++)
            TickOnlyWeaponInput(player, Keys.NONE);
        var second = Assert.Single(engine.Entities.OfType<NativeX3Buster>(),
            shot => shot.WeaponId == (level == 1 ? 1 : 3));
        Assert.Equal(BusterProfile.X3, second.Profile);
        Assert.Equal(0, player.NativeBusterChargeState.SecondStored);
    }

    [Fact]
    public void RemovingArmsCancelsTheStoredChargePoseAndOptionalSnapshotRestoresItAtomically()
    {
        var player = PrepareEquippedX3Arms("x1");
        for (int i = 0; i < 201; i++)
            TickOnlyWeaponInput(player, Keys.SHOT);
        TickOnlyWeaponInput(player, Keys.NONE);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var capture = typeof(BaseEngine).GetMethod("CapturePlayerBusterRuntime", flags)!;
        var restore = typeof(BaseEngine).GetMethod("RestorePlayerBusterRuntime", flags)!;
        string json = (string) capture.Invoke(engine, null)!;
        var charge = player.NativeBusterChargeState;
        var firing = player.NativeArmFiringState;
        TickOnlyWeaponInput(player, Keys.NONE);
        restore.Invoke(engine, [json]);
        Assert.Equal(charge, player.NativeBusterChargeState);
        Assert.Equal(firing, player.NativeArmFiringState);
        var invalid = System.Text.Json.Nodes.JsonNode.Parse(json)!;
        invalid["Firing"]!["Script"] = 0;
        var error = Assert.Throws<TargetInvocationException>(() => restore.Invoke(engine, [invalid.ToJsonString()]));
        Assert.IsType<InvalidDataException>(error.InnerException);
        Assert.Equal(charge, player.NativeBusterChargeState);
        Assert.Equal(firing, player.NativeArmFiringState);
        engine.EquipArmor(ArmorParts.Arms, null);
        Assert.Equal(default, player.NativeBusterChargeState);
        Assert.Equal(default, player.NativeArmFiringState);
        Assert.Null(capture.Invoke(engine, null));
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void OriginalWeaponCapacityRejectsAnArmEmissionWithoutConsumingShotOwnership()
    {
        var manager = new DemoGameManager("arm-test", new LevelDefinition("test", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        PrepareBusterSheet();
        var owner = Target();
        engine.UseOriginalObjectSlots = true;
        for (int i = 0; i < 9; i++)
        {
            NativeX3Buster shot = engine.Entities.Create<NativeX3Buster>(new
            {
                PlayerOwner = owner,
                WeaponId = (byte) 0
            });
            shot.Spawn();
        }
        Assert.False(engine.FireX3StoredArmShot(owner, false, 2, 84));
        Assert.Empty(engine.Entities.OfType<X3ArmOrbWeapon>());
        Assert.Equal(0, owner.shots);
        Assert.False(owner.shootingCharged);
    }

    private void StartArmWeapon(Weapon weapon)
    {
        weapon.CreateResources();
        weapon.NotifySpawn();
        weapon.PostSpawn();
        weapon.CheckTouchingEntities = false;
    }

    [Fact]
    public void EquippedArmFactorySpawnsIndependentOrbitersAndRetainsTheChargedOwnershipUntilAllAreGone()
    {
        var manager = new DemoGameManager("arm-test", new LevelDefinition("test", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        PrepareBusterSheet();
        var owner = Target();
        owner.Direction = Direction.RIGHT;
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 112), false);
        Assert.True(engine.FireX3StoredArmShot(owner, false, 2, 84));
        var core = Assert.Single(engine.Entities.OfType<X3ArmOrbWeapon>());
        StartArmWeapon(core);
        Assert.Equal(-1, X3ArmOrbWeapon.NativePresentationImage(core.OriginalState));
        var children = engine.Entities.OfType<X3ArmOrbWeapon>().Where(shot => shot != core).ToArray();
        Assert.Equal(new byte[] { 3, 2, 1 }, children.Select(shot => shot.Variant));
        Assert.Equal(1, owner.shots);
        Assert.True(owner.shootingCharged);
        foreach (var child in children)
        {
            StartArmWeapon(child);
            Assert.Same(core, child.Core);
            Assert.Equal(0, child.Damage);
            Assert.Equal("X3/ArmOrb", child.CurrentAnimation.Name);
        }
        Assert.True(core.Damage > 0);
        core.Kill();
        Assert.Equal(0, owner.shots);
        Assert.True(owner.shootingCharged);
        foreach (var child in children)
            child.Kill();
        Assert.False(owner.shootingCharged);
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 1)]
    [InlineData(false, 2)]
    [InlineData(true, 2)]
    public void ArmSecondShotKeepsItsX3ProfileAndNativeGunPlacementInAMixedLoadout(bool right, byte level)
    {
        var manager = new DemoGameManager("arm-test", new LevelDefinition("test", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        PrepareBusterSheet();
        engine.PlayerBuster = BusterProfile.X1;
        var owner = Target();
        owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        var cues = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        Assert.True(X3BusterControl.TryGunOrigin(owner.RequestedPhysicsOrigin, 89, right, out Vector origin));
        Assert.True(engine.FireX3StoredArmShot(owner, true, level, 89));
        var shot = Assert.Single(engine.Entities.OfType<NativeX3Buster>());
        StartArmWeapon(shot);
        Assert.Equal(origin, shot.Origin);
        Assert.Equal(BusterProfile.X3, shot.Profile);
        Assert.Equal(OriginalGame.X3, shot.WeaponGame);
        var cue = Assert.Single(cues);
        Assert.Equal(OriginalGame.X3, cue.Game);
        Assert.Equal(5, cue.Command);
    }

    [Theory]
    [InlineData(false, false, true)]
    [InlineData(false, true, true)]
    [InlineData(true, false, true)]
    [InlineData(true, true, true)]
    [InlineData(false, false, false)]
    [InlineData(true, true, false)]
    public void X3StoredShotUsesTheIntegratedGunAndReservesTheOriginalFacing(bool second, bool right, bool earlyMotion)
    {
        PrepareBusterSheet();
        var owner = Target();
        owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        engine.UpdatePlayerPhysicsBeforeActors = earlyMotion;
        engine.UseOriginalObjectSlots = true;
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((1095, 1660), false);
        var slots = engine.X3WeaponPool().Pool;
        Assert.True(slots.TryAllocate(500, out _));
        slots.Release(500, new Vector(0.59375, 0));
        // Catfish, climbing to body armor. The shot is reserved at sample 106.
        // The $10D8 dispatcher reads X's integrated pixel coordinates at 107.
        var location = typeof(XSharp.Engine.Entities.Sprite).GetProperty(nameof(owner.RequestedPhysicsOrigin))!;
        location.SetValue(owner, new Vector(1098, 1661));
        Assert.True(engine.FireX3StoredArmShot(owner, second, 2, 93));
        var shot = Assert.Single(engine.Entities.OfType<X3BusterWeapon>());
        owner.Direction = right ? Direction.LEFT : Direction.RIGHT;
        location.SetValue(owner, new Vector(1095.25, 1660.75));
        typeof(XSharp.Engine.Entities.Player).GetField("armMotionIntegrated", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(owner, earlyMotion);
        StartArmWeapon(shot);
        Assert.Equal(right ? Direction.RIGHT : Direction.LEFT, shot.Direction);
        Assert.Equal(new Vector((earlyMotion ? 1095 : 1098) + (right ? 24 : -24) + 0.59375,
            earlyMotion ? 1657 : 1658), shot.Origin);
        if (second) return;
        var orbiters = engine.Entities.OfType<X3ArmOrbWeapon>().Where(o => o.Variant != 0).ToArray();
        Assert.Equal(new byte[] { 3, 2, 1 }, orbiters.Select(o => o.Variant));
        Assert.All(orbiters, o => Assert.True(o.InitializeInCurrentUpdate));
    }
}
