using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class CommandDashTests
{
    private static Keys NativeKeys(int value)
    {
        return ((value & 0x100) != 0 ? Keys.RIGHT : Keys.NONE) |
        ((value & 0x200) != 0 ? Keys.LEFT : Keys.NONE) | ((value & 0x800) != 0 ? Keys.UP : Keys.NONE);
    }

    [Theory]
    [InlineData("x1", 972)]
    [InlineData("x2", 1026)]
    [InlineData("x3", 1242)]
    public void ParserMatchesEveryCapturedOriginalUpdate(string game, int count)
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "CommandDash", game + "-command-dash.csv"))
            .Skip(1).Select(line => line.Split(',')).ToArray();
        Assert.Equal(count, rows.Length);
        foreach (var group in rows.GroupBy(row => row[0]))
        {
            var control = new CommandDashControl();
            foreach (var row in group)
            {
                int N(int i) => int.Parse(row[i], System.Globalization.CultureInfo.InvariantCulture);
                Assert.Equal(0, N(3)); // No lagged/skipped updates in this capture.
                int callbacks = 0;
                control.Advance(NativeKeys(N(5)), game != "x1" || group.Key != "no-boots", game == "x3", request =>
                {
                    callbacks++;
                    Assert.Equal(control.Snapshot.Direction, request);
                    return N(11) != 0;
                });
                if (N(11) != 0)
                    Assert.Equal(1, callbacks);
                Assert.Equal(N(8) == 2, control.Snapshot.Remaining != 0);
                if (N(8) == 2)
                {
                    Assert.Equal(NativeKeys(N(9) << 8), control.Snapshot.Direction);
                    Assert.Equal(N(10), control.Snapshot.Remaining);
                }
                var resumed = new CommandDashControl();
                resumed.Restore(control.Snapshot);
                control = resumed;
            }
        }
    }

    [Theory]
    [InlineData("x2")]
    [InlineData("x3")]
    public void AirCommandContinuationMatchesOriginalDisplacementAndRelease(string game)
    {
        var groups = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "CommandDash", game + "-command-dash.csv"))
            .Skip(1).Select(line => line.Split(',')).GroupBy(row => row[0]).Where(g => g.Key is "air-right" or "up-air" or "up-air-release");
        int compared = 0;
        foreach (var group in groups)
        {
            var rows = group.ToArray();
            int start = Array.FindIndex(rows, row => row[11] == "1");
            Assert.True(start > 0);
            var c = new ArmorAirDashControl();
            bool up = group.Key.StartsWith("up-");
            int N(string[] row, int index) => int.Parse(row[index], System.Globalization.CultureInfo.InvariantCulture);
            var before = rows[start - 1];
            var position = new Vector(XSharp.Math.Fixed.FixedSingle.FromSubpixels(N(before, 13)), XSharp.Math.Fixed.FixedSingle.FromSubpixels(N(before, 14)));
            Assert.True(c.TryBegin(new(game == "x2" ? OriginalGame.X2 : OriginalGame.X3), XSharp.Math.Fixed.FixedSingle.FromSubpixels(376), true,
                ArmorAirDashTests.Velocity(N(before, 15), N(before, 16)), up));
            foreach (var row in rows.Skip(start))
            {
                Keys held = NativeKeys(N(row, 4));
                c.Advance(held.HasFlag(up ? Keys.UP : Keys.RIGHT), false, (held & (Keys.LEFT | Keys.RIGHT)) != 0, false, 0.25, 6);
                position += c.Motion;
                Assert.Equal(N(row, 6), c.NativeState);
                Assert.Equal(N(row, 7), c.NativeSubstate);
                Assert.Equal(new Vector(XSharp.Math.Fixed.FixedSingle.FromSubpixels(N(row, 13)), XSharp.Math.Fixed.FixedSingle.FromSubpixels(N(row, 14))), position);
                Assert.Equal(ArmorAirDashTests.Velocity(N(row, 15), N(row, 16)), c.Velocity);
                compared++;
                if (!c.Active)
                    break;
            }
        }
        Assert.True(compared >= 18);
    }

    [Theory]
    [InlineData(2, true)]
    [InlineData(11, true)]
    [InlineData(12, true)]
    [InlineData(13, false)]
    public void SecondEdgeIncludesUpdateTwelveButNotThirteen(int gap, bool expected)
    {
        var control = new CommandDashControl();
        int requests = 0;
        bool Accept(Keys direction)
        {
            Assert.Equal(Keys.RIGHT, direction);
            requests++;
            return true;
        }
        control.Advance(Keys.RIGHT, true, false, Accept);
        for (int i = 1; i < gap; i++)
            control.Advance(Keys.NONE, true, false, Accept);
        control.Advance(Keys.RIGHT, true, false, Accept);
        Assert.Equal(expected ? 1 : 0, requests);
        Assert.Equal(expected ? 13 - gap : 12, control.Snapshot.Remaining);
    }

    [Fact]
    public void OppositeDoesNotRearmAndSuccessfulRetryDoesNotDecrement()
    {
        var c = new CommandDashControl();
        int requests = 0;
        bool Reject(Keys direction)
        {
            requests++;
            return false;
        }
        c.Advance(Keys.RIGHT, true, true, Reject);
        c.Advance(Keys.LEFT, true, true, Reject);
        Assert.Equal(new(Keys.RIGHT, 11), c.Snapshot);
        Assert.Equal(0, requests);
        c.Advance(Keys.RIGHT, true, true, Reject);
        Assert.Equal(new(Keys.RIGHT, 10), c.Snapshot);
        Assert.Equal(1, requests);
        c.Advance(Keys.RIGHT, true, true, _ => true);
        Assert.Equal(new(Keys.RIGHT, 10), c.Snapshot);
        c.Advance(Keys.NONE, false, true, Reject);
        Assert.Equal(new(Keys.RIGHT, 10), c.Snapshot);
        var copy = new CommandDashControl();
        copy.Restore(c.Snapshot);
        Assert.Equal(c.Snapshot, copy.Snapshot);
    }

    [Theory]
    [InlineData(false, Keys.UP, Keys.NONE)]
    [InlineData(true, Keys.UP, Keys.UP)]
    [InlineData(true, Keys.UP | Keys.RIGHT, Keys.RIGHT)]
    [InlineData(true, Keys.LEFT | Keys.RIGHT, Keys.LEFT | Keys.RIGHT)]
    public void DirectionMaskKeepsTheNativeDiagonalPriority(bool up, Keys edge, Keys expected)
    {
        var c = new CommandDashControl();
        c.Advance(edge, true, up, _ => throw new Exception());
        Assert.Equal(expected, c.Snapshot.Direction);
    }

    [Fact]
    public void InvalidSnapshotsAreRejected()
    {
        foreach (var state in new CommandDashControl.State[] { new(Keys.UP, 0), new(Keys.NONE, 1), new(Keys.DOWN, 12), new(Keys.UP | Keys.RIGHT, 12), new(Keys.LEFT, 13) })
            Assert.Throws<ArgumentException>(() => new CommandDashControl().Restore(state));
    }
}

public sealed partial class LadderGapPhysicsTests
{
    private Probe CommandPlayer(string profile, OriginalGame? boots)
    {
        var actions = (Dictionary<string, PrecacheAction>) typeof(BaseEngine).GetField("precacheActions", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(SpriteEffect), typeof(DashSparkEffect) })
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var sheets = (List<SpriteSheet>) typeof(BaseEngine).GetField("spriteSheets", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(engine)!;
        sheets[1].AddFrameSquence("DashSparkEffect").AddFrame(new XSharp.Math.Fixed.Geometry.Box(0, 0, 16, 16), Consts.HITBOX, 4, true);
        sheets[1].AddFrameSquence("PreDashSparkEffect").AddFrame(new XSharp.Math.Fixed.Geometry.Box(0, 0, 16, 16), Consts.HITBOX, 4, true);
        var manager = new DemoGameManager("command-dash", new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.PlayerProfile = PlayerProfile.FromName(profile);
        if (boots.HasValue)
            engine.EquipArmor(ArmorParts.Legs, new(boots.Value));
        var p = CapturePlayer();
        p.ApplyConsolePhysics(engine.PlayerPhysics);
        p.Origin = (128, 160);
        p.Direction = Direction.RIGHT;
        return p;
    }

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    public void StrictX1OnlyReservesThePreWalkDashNearAWall(bool preparing, bool nearWall, bool reserved)
    {
        var p = CommandPlayer("x1", OriginalGame.X1);
        p.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManXStrict);
        PutCommandPlayerOnFloor(p);
        if (nearWall)
            engine.World.ForegroundLayout.AddMap((96, 176), CollisionData.SOLID);
        p.Origin = (122, p.Origin.Y);
        p.Walk(Direction.RIGHT, preparing);
        p.ConfirmFloorContact();
        p.Tick(Keys.RIGHT | Keys.DASH);
        Assert.Equal(reserved ? 10 : 0, (int) p.CommandDashSnapshot.WallRemaining);
        Assert.Equal(!reserved, p.Dashing);
        if (reserved)
        {
            Assert.True(p.PreWalking);
            Assert.Equal(p.Physics.PreWalkingSpeed, p.Velocity.X);
        }
    }

    private Probe ReserveStrictX1WallDash(bool leftWall = false)
    {
        var player = CommandPlayer("x1-strict", OriginalGame.X1);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        for (int y = 208; y <= 320; y += 16)
            engine.World.ForegroundLayout.AddMap((leftWall ? 192 : 240, y), CollisionData.SOLID);
        // Within the eight-pixel side probe, clear of the headroom sample.
        player.Origin = (leftWall ? 218 : 230, 250);
        player.Fall();
        player.ClearFloorContact();
        player.Velocity = (0, 1);
        Assert.True(engine.CanPlayerDash);
        Assert.Equal(leftWall ? Direction.LEFT : Direction.RIGHT, player.GetWallJumpDir());
        player.Tick(Keys.DASH);
        Assert.Equal(10, (int) player.CommandDashSnapshot.WallRemaining);
        Assert.False(player.Dashing || player.AirDashing);
        return player;
    }

    [Theory]
    [InlineData(false, 0, true)]
    [InlineData(false, 3, true)]
    [InlineData(false, 4, false)]
    [InlineData(false, 10, false)]
    [InlineData(true, 0, false)]
    [InlineData(true, 10, false)]
    public void StrictX1WallDashRequiresEligibleBootsAndAnUnexpiredReservation(bool switchBoots, int delay, bool dashKick)
    {
        var player = ReserveStrictX1WallDash();
        if (switchBoots)
            engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3, Enhanced: true));
        Assert.Equal(!switchBoots, engine.CanPlayerDash);
        for (int i = 0; i < delay; i++)
            player.Tick(Keys.NONE);

        // Strict X1 prepares the impulse on kick update six, consuming six more ticks.
        Assert.True(player.CanWallJump);
        for (int age = 1; age <= 6; age++)
            player.Tick(Keys.JUMP);
        Assert.True(player.WallJumping);
        Assert.Equal(6, player.WallJumpAge);
        if (switchBoots)
            Assert.Equal(0, (int)player.CommandDashSnapshot.WallRemaining);
        Assert.False(player.PressingDash);
        var speed = dashKick ? player.Physics.DashSpeed : player.Physics.WalkingSpeed;
        Assert.Equal(new Vector(-speed, -player.Physics.JumpSpeed), player.Velocity);
        if (delay == 10)
            Assert.Equal(0, (int) player.CommandDashSnapshot.WallRemaining);
    }

    [Theory]
    [InlineData(false, 3, -885)]
    [InlineData(false, 4, -376)]
    [InlineData(true, 3, 885)]
    [InlineData(true, 4, 376)]
    public void StrictX1HeldDashDoesNotExtendTheWallKickReservation(bool leftWall, int delay, int speed)
    {
        var player = ReserveStrictX1WallDash(leftWall);
        for (int i = 0; i < delay; i++)
            player.Tick(Keys.DASH);
        for (int age = 1; age <= 6; age++)
        {
            player.Tick(Keys.JUMP | Keys.DASH);
            Assert.Equal(age, player.WallJumpAge);
            Assert.Equal(10 - delay - age, (int)player.CommandDashSnapshot.WallRemaining);
        }

        Assert.True(player.PressingDash);
        Assert.Equal(FixedSingle.FromSubpixels(speed), player.Velocity.X);
        Assert.Equal(FixedSingle.FromSubpixels(-1363), player.Velocity.Y);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(6)]
    public void StrictX1FreshDashEdgeCanRenewTheReservationDuringPreparation(int pressedAt)
    {
        var player = ReserveStrictX1WallDash();
        for (int i = 0; i < 4; i++)
            player.Tick(Keys.NONE);
        for (int age = 1; age <= 6; age++)
            player.Tick(age == pressedAt ? Keys.JUMP | Keys.DASH : Keys.JUMP);
        Assert.Equal(6, player.WallJumpAge);
        Assert.Equal(4 + pressedAt, (int)player.CommandDashSnapshot.WallRemaining);
        Assert.Equal(FixedSingle.FromSubpixels(-885), player.Velocity.X);
        Assert.Equal(FixedSingle.FromSubpixels(-1363), player.Velocity.Y);
    }

    [Fact]
    public void StrictX1WallDashRechecksBootsBeforeThePreparedImpulse()
    {
        var player = ReserveStrictX1WallDash();
        player.Tick(Keys.JUMP);
        Assert.True(player.WallJumping);
        Assert.Equal(player.Physics.DashSpeed, player.AirSpeed);
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3, Enhanced: true));
        Assert.False(engine.CanPlayerDash);
        for (int age = 2; age <= 6; age++)
            player.Tick(Keys.JUMP);
        Assert.Equal(6, player.WallJumpAge);
        Assert.Equal(new Vector(-player.Physics.WalkingSpeed, -player.Physics.JumpSpeed), player.Velocity);
    }

    [Fact]
    public void StrictX1CommandDashAfterLandingConsumesStoredFallSpeed()
    {
        var p = CommandPlayer("x1", OriginalGame.X1);
        p.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManXStrict);
        PutCommandPlayerOnFloor(p);
        p.SetStandState();
        p.Velocity = (p.Physics.DashSpeed, (XSharp.Math.Fixed.FixedSingle) 5.25);
        p.ConfirmFloorContact();
        p.RestoreCommandDash(new(new(Keys.RIGHT, 2), false, false, false, false, 0));
        p.Tick(Keys.RIGHT);
        Assert.True(p.Dashing);
        Assert.Equal(p.Physics.DashSpeed, p.Velocity.X);
        Assert.Equal(0, p.Velocity.Y.RawValue);
    }

    private void PutCommandPlayerOnFloor(Probe p)
    {
        for (int x = 0; x < 512; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 192), CollisionData.SOLID);
        p.Origin = (128, 191 - (p.CollisionBox.Bottom - p.Origin.Y));
        p.Velocity = Vector.NULL_VECTOR;
        p.ConfirmFloorContact();
        p.Tick(Keys.NONE);
        p.ConfirmFloorContact();
        Assert.True(p.Landed);
    }

    [Theory]
    [InlineData("x1", OriginalGame.X1)]
    [InlineData("x2", OriginalGame.X2)]
    [InlineData("x3", OriginalGame.X3)]
    public void RealPlayerDoubleTapStartsGroundDashWithoutChangingRecordedKeys(string profile, OriginalGame boots)
    {
        var p = CommandPlayer(profile, boots);
        PutCommandPlayerOnFloor(p);
        p.ConfirmFloorContact();
        p.Tick(Keys.RIGHT);
        p.ConfirmFloorContact();
        p.Tick(Keys.NONE);
        p.ConfirmFloorContact();
        p.Tick(Keys.RIGHT);
        Assert.True(p.Dashing, $"State={p.State}; landed={p.Landed}; command={p.CommandDashSnapshot}; velocity={p.Velocity}; wall={p.CanWallJump}");
        Assert.Equal(Keys.RIGHT, p.Keys);
        Assert.True(p.PressingDash);
        p.ConfirmFloorContact();
        p.Tick(Keys.RIGHT);
        Assert.True(p.Dashing);
        Assert.False(p.PressedDash);
        p.ConfirmFloorContact();
        p.Tick(Keys.DASH);
        Assert.False(p.Dashing); // Button cannot take over command origin.
    }

    [Theory]
    [InlineData("x2", OriginalGame.X2, false)]
    [InlineData("x3", OriginalGame.X3, false)]
    [InlineData("x3", OriginalGame.X3, true)]
    [InlineData("custom", OriginalGame.X3, true)]
    public void RealPlayerAirCommandUsesTheRequestedAxisAndReleasesItsOwnDirection(string profile, OriginalGame boots, bool up)
    {
        var p = CommandPlayer(profile, boots);
        p.ClearFloorContact();
        p.Fall();
        p.Velocity = (0, -3);
        Keys tap = up ? Keys.UP : Keys.RIGHT;
        p.Tick(tap);
        p.Tick(Keys.NONE);
        p.Tick(tap);
        Assert.True(p.AirDashing);
        Assert.Equal(up, p.ArmorAirDashState.Upward);
        Assert.Equal(tap, p.Keys);
        var origin = p.Origin;
        p.Tick(tap);
        Assert.True(p.AirDashing);
        if (up)
        {
            Assert.Equal(origin.X, p.Origin.X);
            Assert.True(p.Origin.Y < origin.Y);
        }
        else
            Assert.True(p.Origin.X > origin.X);
        p.Tick(Keys.DASH);
        Assert.True(p.RecoveringAirDash);
    }

    [Fact]
    public void X1CommandReaderRequiresBootsButAcceptsMixedBoots()
    {
        var p = CommandPlayer("x1", null);
        PutCommandPlayerOnFloor(p);
        p.Tick(Keys.RIGHT);
        p.Tick(Keys.NONE);
        p.Tick(Keys.RIGHT);
        Assert.False(p.Dashing);
        Assert.Equal(default, p.CommandDashSnapshot.Parser);
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X2));
        p.Tick(Keys.NONE);
        p.Tick(Keys.RIGHT);
        p.Tick(Keys.NONE);
        p.Tick(Keys.RIGHT);
        Assert.True(p.Dashing);
    }

    [Fact]
    public void X3UpCommandCannotDashOnGroundOrInAirWithoutBoots()
    {
        var p = CommandPlayer("x3", null);
        PutCommandPlayerOnFloor(p);
        p.ConfirmFloorContact();
        p.Tick(Keys.UP);
        p.ConfirmFloorContact();
        p.Tick(Keys.NONE);
        p.ConfirmFloorContact();
        p.Tick(Keys.UP);
        Assert.False(p.Dashing);
        Assert.False(p.AirDashing);
        p.RestoreCommandDash(default);
        p.Origin = (128, 120);
        p.ClearFloorContact();
        p.Fall();
        p.Tick(Keys.NONE);
        p.Tick(Keys.UP);
        p.Tick(Keys.NONE);
        p.Tick(Keys.UP);
        Assert.False(p.AirDashing);
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
        p.RestoreCommandDash(default);
        PutCommandPlayerOnFloor(p);
        p.ConfirmFloorContact();
        p.Tick(Keys.NONE);
        p.ConfirmFloorContact();
        p.Tick(Keys.UP);
        p.ConfirmFloorContact();
        p.Tick(Keys.NONE);
        p.ConfirmFloorContact();
        p.Tick(Keys.UP);
        Assert.False(p.AirDashing);
        Assert.False(p.Dashing);
    }

    [Fact]
    public void CommandParserAndOriginRoundTripInOptionalRuntimeExtension()
    {
        var p = CommandPlayer("x3", OriginalGame.X3);
        p.ClearFloorContact();
        p.Fall();
        p.Tick(Keys.UP);
        Set("player", engine.Entities.GetReferenceTo<Player>(p));
        var flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var capture = typeof(BaseEngine).GetMethod("CapturePlayerArmorRuntime", flags)!;
        var restore = typeof(BaseEngine).GetMethod("RestorePlayerArmorRuntime", flags)!;
        var expected = p.CommandDashSnapshot;
        string json = (string) capture.Invoke(engine, null)!;
        p.Tick(Keys.NONE);
        restore.Invoke(engine, [json]);
        Assert.Equal(expected, p.CommandDashSnapshot);
        p.Tick(Keys.NONE);
        p.Tick(Keys.UP);
        Assert.True(p.AirDashing);
        expected = p.CommandDashSnapshot;
        json = (string) capture.Invoke(engine, null)!;
        p.Tick(Keys.NONE);
        restore.Invoke(engine, [json]);
        Assert.Equal(expected, p.CommandDashSnapshot);
        restore.Invoke(engine, [null]);
        Assert.Equal(default, p.CommandDashSnapshot);
    }
}
