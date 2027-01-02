using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2WalkingRetainsTheGunPhaseWhenChangingScripts(bool left)
    {
        ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        player.Origin = (left ? 143 : 49, 303);
        player.Walk(left ? Direction.LEFT : Direction.RIGHT);
        var clock = new X2PlayerAnimationClock();
        clock.Set(82);
        int[] atlas = [0, 1, 3, 6, 9, 12, 14, 16, 19, 22];
        for (int tick = 0; tick < 56; tick++)
        {
            int phase = clock.State.Flags & 15;
            Assert.Equal((byte)(18 + 2 * phase), player.CaptureX2GunPose());
            player.Tick((left ? Keys.LEFT : Keys.RIGHT) | (tick == 3 ? Keys.SHOT : Keys.NONE), true);
            if (tick is 3 or 19)
            {
                clock.Set((byte)((tick == 3 ? 9 : 82) + phase));
                clock.RestorePreviousCountdown();
            }
            clock.Advance();
            Assert.Equal(tick is >= 3 and < 19, player.Shooting);
            Assert.Equal(atlas[clock.State.Flags & 15], player.WalkingPresentationIndex);
            Assert.Equal(clock.State.Remaining, player.WalkingPresentationTicks);
        }
    }

    [Theory]
    [InlineData(Keys.RIGHT)]
    [InlineData(Keys.NONE)]
    [InlineData(Keys.RIGHT | Keys.JUMP)]
    public void X2WalkingSamplesThePreviousFlagBeforeAdvancingOrChangingState(Keys keys)
    {
        List<byte?> poses = [];
        ObserveWeaponRequestsWithoutAllocatingEntities(p => poses.Add(p.CaptureX2GunPose()));
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        player.Walk(Direction.RIGHT);
        for (int tick = 0; tick < 3; tick++)
            player.Tick(Keys.RIGHT, true);
        player.Tick(keys | Keys.SHOT, true);
        // Original X2 frame 608. The bullet took flag 1, the displayed pose advanced to flag 2.
        var row = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "buster-placement-gap.csv"))
            .Single(line => line.StartsWith("608,")).Split(',');
        var pose = Assert.Single(poses);
        Assert.Equal(byte.Parse(row[3]), pose);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        typeof(Player).GetField("armMotionIntegrated", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, true);
        Vector Position(int i) => new(FixedSingle.FromSubpixels(int.Parse(row[i])), FixedSingle.FromSubpixels(int.Parse(row[i + 1])));
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(player, Position(5));
        engine.UseOriginalObjectSlots = false;
        Assert.Equal(Position(7).RoundToFloor(), player.X2WeaponLaunchOrigin(default, Direction.RIGHT, pose));
        // $01:892B overwrites only the integer words of the reused slot.
        engine.UseOriginalObjectSlots = true;
        Assert.Equal(Position(7), player.X2WeaponLaunchOrigin(new Vector(0.5, 0), Direction.RIGHT, pose));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void X2NoClipRelocationUsesCurrentMuzzleAndKeepsSlotFractions(bool left, bool slots)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.UseOriginalObjectSlots = slots;
        typeof(Player).GetField("armMotionIntegrated", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, true);
        var requested = new Vector(550, 911);
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(player, requested);
        player.Origin = (660, 912);
        Assert.Equal(requested, player.ArmAttachmentOrigin);

        player.NoClip = true;
        Assert.Equal(player.Origin, player.ArmAttachmentOrigin);
        var direction = left ? Direction.LEFT : Direction.RIGHT;
        var slot = new Vector(0.5, 0.25);
        var expected = X2BusterControl.GunOrigin(player.Origin, 14, !left);
        Assert.Equal(slots ? expected + slot : expected, player.X2WeaponLaunchOrigin(slot, direction, 14));
    }

    [Theory]
    [InlineData(Direction.LEFT, -1)]
    [InlineData(Direction.RIGHT, 1)]
    public void SpeedBurnerStandingShotAndFloorFlameFollowTheRaiderRoom(Direction facing, int sign)
    {
        var player = PrepareX2Launch(BaseEngine.SpeedBurnerWeaponId);
        for (int x = 32; x < 240; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 128), XSharp.Engine.Collision.CollisionData.SOLID);
        player.Origin = (128, 111);
        player.SetFiringPose(PlayerState.STAND, facing, 0);
        Assert.True(engine.TryFireSelectedWeapon(player, false));
        var shot = Assert.Single(engine.Entities.OfType<X2SpeedBurnerWeapon>());
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(new Vector(128 + sign * 16, 108), shot.Origin);
        for (int tick = 1; tick <= 4; tick++) AdvanceSpecialSlot(shot);
        Assert.Equal(new Vector(128 + sign * 36, 108), shot.Origin);
        var flame = Assert.Single(engine.Entities.OfType<X2SpeedBurnerWeapon>(), w => w.GroundFlame);
        flame.NotifySpawn();
        flame.PostSpawn();
        for (int age = 0; age <= 14; age++)
        {
            if (age > 0) AdvanceSpecialSlot(flame);
            int dx = age <= 4 ? age : 4 + (age - 4) * 2;
            int y = age < 4 ? 108 + age * 4 : 123;
            Assert.Equal(new Vector(128 + sign * (31 + dx), y), flame.Origin);
            Assert.Equal(age < 5 ? 0 : 2, flame.OrdinaryState.Phase);
            Assert.Equal(-1024, flame.OrdinaryState.NativeVy);
            Assert.Equal(age >= 6, flame.Visible);
            Assert.Equal(4, (flame.CollisionBox.Bottom - flame.Origin.Y).Floor());
            Assert.Equal(6, (flame.Hitbox.Bottom - flame.Origin.Y).Floor());
        }
    }

    [Fact]
    public void X2WalkingSpecialWeaponUsesAllTenMuzzleHeightsInBothDirections()
    {
        var player = PrepareX2Launch(BaseEngine.SpeedBurnerWeaponId, bounded: false);
        int[] y = [-5, -6, -5, -4, -4, -5, -6, -4, -4, -4];
        foreach (var direction in new[] { Direction.LEFT, Direction.RIGHT })
        for (byte phase = 0; phase < y.Length; phase++)
        {
            player.SetFiringPose(PlayerState.WALK, direction, 0);
            typeof(Player).GetField("x1WalkGunFrame", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, phase);
            Assert.True(engine.TryFireSelectedWeapon(player, false));
            var shot = Assert.Single(engine.Entities.OfType<Weapon>(), w => !w.MarkedToRemove);
            CompleteX2LaunchMotion(player, shot);
            Assert.Equal(new Vector(112 + (direction == Direction.RIGHT ? 27 : -27), 103 + y[phase]), shot.Origin);
            shot.Kill();
        }
    }

    [Fact]
    public void X2WalkingShotDuringPreparationDoesNotCancelTheStep()
    {
        var poses = new List<byte?>();
        ObserveWeaponRequestsWithoutAllocatingEntities(p => poses.Add(p.CaptureX2GunPose()));
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.PreWalking);
        player.Tick(Keys.RIGHT | Keys.SHOT, true);
        Assert.Equal((byte)58, Assert.Single(poses));
        Assert.True(player.PreWalking);
        Assert.True(player.Shooting);
        Assert.True(player.Velocity.X > 0);
        for (int i = 0; i < 5; i++)
            player.Tick(Keys.RIGHT, true);
        Assert.True(player.WalkingOnly);
    }

    [Fact]
    public void X2WalkingIdleThresholdAndLandingUseTheirOwnMuzzleEntries()
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        engine.HealthCapacity = 16;
        player.Health = 5;
        Assert.Equal((byte)0, player.CaptureX2GunPose());
        player.Health = 4;
        Assert.Equal((byte)60, player.CaptureX2GunPose());
        player.SetFiringPose(PlayerState.LAND, Direction.RIGHT, 0);
        for (int tick = 0; tick < 4; tick++)
        {
            Assert.Equal((byte)(tick < 3 ? 14 : 16), player.CaptureX2GunPose());
            player.Tick(Keys.NONE, true);
        }
    }

    [Theory]
    [InlineData(0, 0, false)]
    [InlineData(2, 73, false)]
    [InlineData(2, 0, true)]
    public void X2WalkingImportDistinguishesTheRequestFromTheInitializedScript(byte substate, byte row, bool firing)
    {
        ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        player.Walk(Direction.RIGHT);
        byte[] slot = new byte[0x80];
        slot[3] = substate;
        slot[0x0F] = 0x89;
        slot[0x13] = 2;
        slot[0x6F] = row;
        slot[0x50] = 1;
        player.RestoreWalkingPresentation(slot);
        Assert.Equal(firing, player.Shooting);
        Assert.Equal((byte)(substate == 2 ? 36 : 18), player.CaptureX2GunPose());
        player.Tick(Keys.RIGHT, true);
        Assert.Equal(firing, player.Shooting);
        Assert.Equal((byte)1, player.WalkingPresentationTicks);
        player.Tick(Keys.RIGHT, true);
        Assert.False(player.Shooting);
        Assert.Equal(substate == 2 ? 0 : 1, player.WalkingPresentationIndex);
    }

    private void UsePlayerAnimationTable()
    {
        var sheet = new Sheet();
        Player.AddPlayerSequences(sheet);
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets",
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        sheets[0] = sheet;
    }

    [Theory]
    [InlineData(0, 38)]
    [InlineData(1, 38)]
    [InlineData(2, 40)]
    [InlineData(3, 42)]
    [InlineData(4, 44)]
    [InlineData(7, 44)]
    public void X2DashLaunchGroundUsesTheIncomingScriptFlag(int age, byte expected)
    {
        UsePlayerAnimationTable();
        List<byte?> poses = [];
        ObserveWeaponRequestsWithoutAllocatingEntities(p => poses.Add(p.CaptureX2GunPose()));
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        player.Direction = Direction.RIGHT;
        player.Tick(Keys.NONE);
        var start = player.Origin;
        for (int i = 0; i <= age; i++)
            player.Tick(Keys.DASH | (i == age ? Keys.SHOT : Keys.NONE), true);
        Assert.True(player.Dashing && player.Shooting);
        Assert.Equal(start.X + (age + 1) * player.Physics.DashSpeed, player.Origin.X);
        Assert.Equal(player.Physics.DashSpeed, player.Velocity.X);
        Assert.Equal(expected, Assert.Single(poses));
    }

    [Theory]
    [InlineData(0, 38)]
    [InlineData(1, 38)]
    [InlineData(2, 40)]
    [InlineData(3, 42)]
    [InlineData(4, 44)]
    [InlineData(16, 44)]
    [InlineData(17, 46)]
    [InlineData(24, 46)]
    public void X2DashLaunchAirUsesDashAndStopBeforeTheFallProjection(int age, byte expected)
    {
        UsePlayerAnimationTable();
        PrepareX2Boots();
        List<byte?> poses = [];
        ObserveWeaponRequestsWithoutAllocatingEntities(p => poses.Add(p.CaptureX2GunPose()));
        var player = CapturePlayer();
        player.ApplyConsolePhysics(engine.PlayerPhysics);
        player.Origin = (128, 110);
        player.ClearFloorContact();
        player.Fall();
        player.Direction = Direction.LEFT;
        for (int i = 0; i < age; i++)
            player.Tick(Keys.DASH, true);
        player.Tick(Keys.DASH | Keys.SHOT, true);
        Assert.Equal(expected, Assert.Single(poses));
        Assert.Equal(Direction.LEFT, player.Direction);
        Assert.Equal(age < 3 ? "ShootPreDashing" : age < 17 ? "ShootDashing" : "ShootPostDashing",
            player.HorizontalDashSequence);
    }

    [Theory]
    [InlineData(1, Keys.DASH | Keys.JUMP, 38)]
    [InlineData(3, Keys.NONE, 42)]
    [InlineData(7, Keys.NONE, 44)]
    public void X2DashLaunchSamplesBeforeJumpOrRelease(int age, Keys next, byte expected)
    {
        UsePlayerAnimationTable();
        List<byte?> poses = [];
        ObserveWeaponRequestsWithoutAllocatingEntities(p => poses.Add(p.CaptureX2GunPose()));
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        player.Direction = Direction.RIGHT;
        player.Tick(Keys.NONE);
        for (int i = 0; i < age; i++)
            player.Tick(Keys.DASH, true);
        player.Tick(next | Keys.SHOT, true);
        Assert.Equal(expected, Assert.Single(poses));
        if (next == Keys.NONE)
        {
            Assert.True(player.PostDashing);
            Assert.Equal((byte)46, player.CaptureX2GunPose());
        }
        else
        {
            Assert.True(player.NormalJumping);
            Assert.Equal(-player.Physics.JumpSpeed, player.Velocity.Y);
            Assert.Equal((byte)57, player.HorizontalDashPresentation?.Image);
            Assert.Equal("ShootPreDashing", player.HorizontalDashSequence);
        }
    }

    [Fact]
    public void X2DashLaunchTracksTheRecordedShootingRowThroughJumpPreparation()
    {
        UsePlayerAnimationTable();
        List<byte?> poses = [];
        ObserveWeaponRequestsWithoutAllocatingEntities(p => poses.Add(p.CaptureX2GunPose()));
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        player.Direction = Direction.RIGHT;
        player.Tick(Keys.SHOT, true);
        poses.Clear();
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "player-animation-control-gap.csv"))
            .Skip(1).Select(line => line.Split(',')).Where(r => int.Parse(r[0]) is >= 609 and <= 618).ToArray();
        Assert.Equal(10, rows.Length);
        foreach (var row in rows)
        {
            int frame = int.Parse(row[0]);
            var input = Keys.DASH | (frame == 616 ? Keys.SHOT : Keys.NONE) | (frame == 618 ? Keys.JUMP : Keys.NONE);
            player.Tick(input, true);
            Assert.Equal((PlayerState)int.Parse(row[2]), player.State);
            Assert.Equal(byte.Parse(row[15]), player.HorizontalDashPresentation?.Image);
            Assert.Equal(byte.Parse(row[11]), player.HorizontalDashPresentation?.Ticks);
            Assert.Equal(row[15] == "59" ? "ShootDashing" : "ShootPreDashing", player.HorizontalDashSequence);
            Assert.Equal(FixedSingle.FromSubpixels(int.Parse(row[4])), player.Velocity.Y);
        }
        Assert.Equal((byte)44, Assert.Single(poses));
        player.Tick(Keys.JUMP, true);
        Assert.Null(player.HorizontalDashSequence);
        Assert.NotNull(player.AirPresentation);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2DashLaunchStopRequestKeepsTheOutgoingImageForOneUpdate(bool airborne)
    {
        UsePlayerAnimationTable();
        if (airborne)
            PrepareX2Boots();
        List<byte?> poses = [];
        ObserveWeaponRequestsWithoutAllocatingEntities(p => poses.Add(p.CaptureX2GunPose()));
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        if (airborne)
        {
            player.Origin = (128, 110);
            player.ClearFloorContact();
            player.Fall();
        }
        player.Direction = Direction.RIGHT;
        player.Tick(Keys.NONE, true);
        for (int i = 0; i < 6; i++)
            player.Tick(Keys.DASH, true);
        player.Tick(Keys.SHOT, true);
        Assert.Equal((byte)44, Assert.Single(poses));
        Assert.Equal("ShootDashing", player.HorizontalDashSequence);
        player.Tick(Keys.NONE, true);
        Assert.Equal("ShootPostDashing", player.HorizontalDashSequence);
    }

    [Theory]
    [InlineData(BaseEngine.SpeedBurnerWeaponId)]
    [InlineData(BaseEngine.StrikeChainWeaponId)]
    [InlineData(BaseEngine.SpinWheelWeaponId)]
    [InlineData(null)]
    public void X2DashLaunchConsumesWeaponBeforeSupportLoss(string? id)
    {
        var player = PrepareX2Launch(id ?? BaseEngine.SpeedBurnerWeaponId);
        if (id == null) Assert.True(engine.TrySelectWeapon(null!));
        player.Dash(Direction.RIGHT, 9);
        player.ClearFloorContact();
        var start = player.Origin;
        player.Velocity = (player.Physics.DashSpeed, 0);
        player.PushKeys(Keys.DASH);
        Assert.False(player.Landed);
        player.Tick(Keys.DASH | Keys.SHOT, true);
        Assert.True(player.Falling);
        Assert.Equal(start, player.Origin);
        var shot = Assert.Single(engine.Entities.OfType<Weapon>(), w => !w.MarkedToRemove);
        Assert.Equal("ShootDashing", player.HorizontalDashSequence);
        Assert.Equal((byte)1, player.HorizontalDashPresentation?.Ticks);
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(start + (36, 1), shot.Origin);
    }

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

    private Probe PrepareX2MovingLaunch(string id)
    {
        if (id == BaseEngine.CrystalHunterWeaponId) return PrepareX2Departure(id);
        if (id != BaseEngine.BubbleSplashWeaponId) return PrepareX2Launch(id);
        var player = PrepareX2Launch(BaseEngine.SpinWheelWeaponId);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(1));
        using var stream = typeof(BubbleSplashTests).Assembly.GetManifestResourceStream(BaseEngine.BubbleResource)!;
        BaseEngine.ReadWeaponPoses(stream, 32);
        stream.Position += 32;
        typeof(BaseEngine).GetProperty("BubbleProgram", flags)!.SetValue(engine, new X2BubbleProgram(stream));
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        var sheet = new Sheet();
        var sequence = sheet.AddFrameSquence("Original");
        for (int i = 0; i < 32; i++) sequence.AddFrame(new Box(0, 0, 32, 32), Box.EMPTY_BOX, 1, i == 0);
        names[BaseEngine.BubbleSheet] = sheets.Count;
        sheets.Add(sheet);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        actions[typeof(X2BubbleSplashWeapon).AssemblyQualifiedName!] = new(typeof(X2BubbleSplashWeapon)) { Called = true };
        var fire = typeof(BaseEngine).GetMethod("FireBubble", flags)!.CreateDelegate<Func<Player, bool, bool>>(engine);
        engine.RegisterSpecialWeapon(new(id, "Bubble Splash", 7168, 256) { SourceGame = OriginalGame.X2 },
            new(p => fire(p, false)));
        Assert.True(engine.TryUnlockWeapon(id));
        Assert.True(engine.TrySelectWeapon(id));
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
    [InlineData(BaseEngine.CrystalHunterWeaponId, false)]
    [InlineData(BaseEngine.BubbleSplashWeaponId, false)]
    public void X2WeaponLaunchRetainsFallPhaseUntilTheWeaponPass(string id, bool charged)
    {
        var player = PrepareX2MovingLaunch(id);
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

    [Theory]
    [InlineData(PlayerState.FALL, false)]
    [InlineData(PlayerState.FALL, true)]
    [InlineData(PlayerState.JUMP, false)]
    [InlineData(PlayerState.JUMP, true)]
    public void X2ReservationsUseTheControllerEvenWhenTheAtlasIsOnAnotherCell(PlayerState state, bool right)
    {
        var player = PrepareX2Launch(BaseEngine.StrikeChainWeaponId);
        var direction = right ? Direction.RIGHT : Direction.LEFT;
        const BindingFlags fields = BindingFlags.Instance | BindingFlags.NonPublic;
        for (int age = 0; age < 12; age++)
        {
            player.SetFiringPose(state, direction, 0);
            if (state == PlayerState.FALL)
                typeof(Player).GetField("x1FallGunAge", fields)!.SetValue(player, (byte)age);
            else
            {
                typeof(Player).GetField("jumping", fields)!.SetValue(player, true);
                typeof(Player).GetField("immediateWalkingJump", fields)!.SetValue(player, false);
                typeof(Player).GetField("jumpingFrames", fields)!.SetValue(player, age + 1);
            }
            var expected = player.Origin.RoundToFloor() + new Vector(right ? 25 : -25,
                state == PlayerState.FALL ? -8 + age / 4 : age < 4 ? -6 : -8);
            Assert.Equal(expected, player.SpecialWeaponGunOrigin);
            Assert.Equal(expected, player.FiringGunOrigin);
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
    [InlineData(PlayerState.PRE_DASH, 1, 38, false, 29, -3)]
    [InlineData(PlayerState.PRE_DASH, 2, 40, false, 29, -3)]
    [InlineData(PlayerState.DASH, 3, 42, false, 29, -3)]
    [InlineData(PlayerState.DASH, 4, 44, false, 36, 1)]
    [InlineData(PlayerState.POST_DASH, 0, 46, false, 30, -3)]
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
                typeof(Player).GetField("dashFrameCounter", flags)!.SetValue(player, age);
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
