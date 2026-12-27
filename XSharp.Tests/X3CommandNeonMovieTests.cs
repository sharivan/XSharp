using System.Globalization;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // Sparse pre-tap measurements from the Catfish captures identified in
    // docs/parity/x23-movies/movies.json. The incoming $06/02 is already
    // rising, with B down and no pending direction. Positive VY is upward.
    private readonly record struct CatfishRise(
        int X, int Y, int Vx, int Vy, Direction Facing, int Age, SnesBusterChargeControl.State Charge);

    [Theory]
    // trigger, first edge, held ticks, neutral ticks, B ticks during dash, dash ticks, emission, held-dash extension
    [InlineData(380, Keys.UP,   4, 4, 7, 32, 388, true)]
    [InlineData(380, Keys.UP,   4, 4, 7, 32, 388, false)]
    [InlineData(535, Keys.UP,   4, 4, 2, 31, 537, true)]
    [InlineData(535, Keys.UP,   4, 4, 2, 31, 537, false)]
    [InlineData(205, Keys.LEFT, 4, 3, 4,  9, 214, true)]
    [InlineData(205, Keys.LEFT, 4, 3, 4,  9, 214, false)]
    [InlineData(832, Keys.UP,   6, 4, 1, 30, 834, true)]
    [InlineData(832, Keys.UP,   6, 4, 1, 30, 834, false)]
    public void X3CommandNeonMovieRunsFromFirstTapThroughArmEmission(
        int trigger, Keys tap, int held, int neutral, int jumpDuringDash, int dashTicks, int emission, bool extension)
    {
        // The first two starts are heart-route samples 339 and 495, the
        // others are body-route samples 187 and 791. Count player updates.
        // Body 192 repeats 191 while Left stays down, so 188..192 is four ticks.
        CatfishRise start = trigger switch
        {
            380 => new(372938, 470480, 376, 915, Direction.LEFT,  9, new(139, 6, 2, 1,  0)),
            535 => new(374438, 391494,   0, 275, Direction.RIGHT, 19, new(0, 0, 1, 2, 12, 0, 1)),
            205 => new(223163, 419968,   0, 723, Direction.LEFT, 11, new(0, 0, 1, 2,  4, 0, 2)),
            832 => new(282109, 210703,   0, 595, Direction.RIGHT, 13, new(0, 0, 1, 2,  4, 0, 2)),
            _ => throw new ArgumentOutOfRangeException(nameof(trigger))
        };
        bool second = start.Charge.SecondStored != 0;
        bool up = tap == Keys.UP;
        Keys shoot = second ? Keys.NONE : Keys.SHOT;
        var player = PrepareEquippedX3Arms();
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX3 with { AllowHeldDashGroundJumps = extension });
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
        player.ClearFloorContact();
        player.AscendingJump(start.Age);
        player.Direction = start.Facing;
        player.Origin = (128, 320);
        var offset = Position(start.X, start.Y) - player.Origin;
        player.Velocity = ArmorAirDashTests.Velocity(start.Vx, start.Vy);
        player.SetAirSpeed(FixedSingle.FromSubpixels(376));
        player.RestoreNativeBusterCharge(start.Charge);
        player.PushKeys(Keys.JUMP | shoot);

        // First tap and release. The first heart-route charge enters stock
        // level one at 140 on the very first Up edge.
        for (int i = 0; i < held + neutral; i++)
        {
            player.Tick(Keys.JUMP | shoot | (i < held ? tap : Keys.NONE));
            Assert.False(player.AirDashing || player.PressedJump || player.PressedShot);
            Assert.Equal(new CommandDashControl.State(tap, (byte)(12 - i)), player.CommandDashSnapshot.Parser);
            if (!second && i == 0)
                Assert.Equal(new SnesBusterChargeControl.State(140, 8, 1, 1, 12, 1, 1), player.NativeBusterChargeState);
        }

        // Second tap enters the dash. The body-route horizontal dash adds
        // Up for its last two updates without changing the dash direction.
        var parser = player.CommandDashSnapshot.Parser;
        for (int i = 0; i < dashTicks; i++)
        {
            Keys keys = tap | shoot;
            if (i < jumpDuringDash) keys |= Keys.JUMP;
            if (!up && i >= dashTicks - 2) keys |= Keys.UP;
            player.Tick(keys);
            Assert.False(player.PhysicalKeys.HasFlag(Keys.DASH));
            Assert.True(player.AirDashing && player.CommandDashSnapshot.Active);
            Assert.Equal(up, player.CommandDashSnapshot.Upward);
            Assert.Equal(up, player.ArmorAirDashState.Upward);
            Assert.Equal(FixedSingle.FromSubpixels(885), player.AirSpeed);
            if (i == 0)
                Assert.Equal(parser, player.CommandDashSnapshot.Parser);
            Assert.Equal(up ? ArmorAirDashTests.Velocity(0, i < 21 ? 120 : 1280)
                            : ArmorAirDashTests.Velocity(-885, -237), player.Velocity);
        }

        // The charged release arrives after all 32 command updates. Its
        // timer has reached zero, but the dash is still the incoming action.
        bool heartRelease = trigger == 380;
        if (heartRelease)
        {
            Assert.Equal(Keys.UP | Keys.SHOT, player.Keys);
            Assert.True(player.ArmorAirDashState is { Phase: ArmorAirDashPhase.Dash, Timer: 0 });
            Assert.Equal(new SnesBusterChargeControl.State(179, 8, 1, 2, 12, 1, 1), player.NativeBusterChargeState);
        }

        // Both heart-route gestures continue through the terminal arm
        // marker, the fall request and the next physical Up + Dash.
        bool heart = trigger is 380 or 535;
        int last = trigger switch { 380 => 406, 535 => 562, _ => emission + 1 };
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "neons.csv"))
            .Skip(1).Select(line => line.Split(',')).Where(row => row[0] == "x3" && N(row, 1) == trigger)
            .Take(last - trigger + 2).ToArray();
        Assert.Equal(Enumerable.Range(trigger - 1, last - trigger + 2), rows.Select(row => N(row, 2)));
        foreach (var row in rows)
        {
            int frame = N(row, 2);
            string pad = row[3];
            bool buttonDash = heart && frame == last;
            Assert.Equal(buttonDash ? 'A' : '.', pad[9]);
            Assert.Equal(1, N(row, 10));
            Keys keys = (pad[0] == 'U' ? Keys.UP : Keys.NONE) | (pad[2] == 'L' ? Keys.LEFT : Keys.NONE)
                | (pad[3] == 'R' ? Keys.RIGHT : Keys.NONE) | (pad[6] == 'Y' ? Keys.SHOT : Keys.NONE)
                | (pad[7] == 'B' ? Keys.JUMP : Keys.NONE) | (pad[9] == 'A' ? Keys.DASH : Keys.NONE);
            if (heart && (N(row, 4) == 8 || buttonDash))
            {
                player.Tick(keys);
                Assert.Equal(keys, player.Keys);
                Assert.False(player.PressedJump || player.PressedShot || player.NativeArmFiringState.Active);
                Assert.False(player.CommandDashSnapshot.Started || player.CommandDashSnapshot.Active);
                Assert.Equal(default, player.CommandDashSnapshot.Parser);
                Assert.Equal(buttonDash, player.PressedDash);
                Assert.Equal(buttonDash, player.AirDashing);
                Assert.Equal(FixedSingle.FromSubpixels(buttonDash ? 885 : 376), player.AirSpeed);
                if (buttonDash)
                {
                    Assert.Equal(Keys.UP | Keys.DASH, player.Keys);
                    Assert.True(player.ArmorAirDashState is { Upward: true, Timer: 31 });
                    Assert.True(player.TryGetNativeArmorPose(out var dash, out var ticks)
                        && dash is { Upward: true, Image: 22 } && ticks == N(row, 12));
                }
                else if (N(row, 5) == 0)
                {
                    Assert.True(player.Falling);
                    Assert.Equal(255, N(row, 12));
                    Assert.Equal((byte)255, ReadX3ArmorTicks(player, second ? 98 : 94));
                }
                else
                {
                    Assert.True(player.Falling);
                    Assert.False(player.TryGetNativeArmorPose(out _));
                    Assert.True(player.AirPresentation is { Image: 27 } air && air.Ticks == N(row, 12),
                        $"Frame {frame}, air {player.AirPresentation}, shooting {player.Shooting}, keys {player.Keys}");
                }
            }
            else if (frame >= trigger)
            {
                player.Tick(keys);
                Assert.Equal(frame == trigger, player.PressedJump);
                Assert.Equal(second && frame == trigger, player.PressedShot);
                Assert.False(player.AirDashing || player.RecoveringAirDash);
                if (heartRelease && frame == trigger)
                {
                    Assert.Equal(Keys.UP | Keys.SHOT, player.LastKeys);
                    Assert.Equal(Keys.UP | Keys.JUMP, player.Keys);
                    Assert.Equal(new SnesBusterChargeControl.State(179, 0, 1, 1, 12, 1, 1), player.NativeBusterChargeState);
                }
                var arm = player.NativeArmFiringState;
                Assert.True(arm.Active && arm.Air);
                // The Catfish heart route retains +$50 = $FF on both arm
                // scripts. Neither airborne controller starts a regular shot.
                if (heart)
                    Assert.False(player.Shooting);
                Assert.Equal(second, arm.Second);
                Assert.Equal(up, arm.UpwardDash);
                Assert.True(player.TryGetNativeArmorPose(out var pose));
                // Only an upward stored press still reads the dash sheet
                // on its request tick. The next visit selects the air row.
                Assert.Equal(up && second && frame == trigger, pose.Upward);
                if (pose.Upward)
                    Assert.Equal(5, pose.Image);
                Assert.Equal(N(row, 11), (int)arm.Script);
                Assert.Equal(N(row, 12), (int)arm.Remaining);
                Assert.Equal(frame >= emission, arm.Emitted);
                Assert.Equal(FixedSingle.FromSubpixels(376), player.AirSpeed);
            }
            if (heart)
            {
                var stock = player.NativeBusterChargeState;
                Assert.Equal(heartRelease && frame < emission ? 1 : 0, (int)stock.FirstStored);
                Assert.Equal(heartRelease || frame < emission ? 1 : 0, (int)stock.SecondStored);
            }
            Assert.Equal(keys, player.PhysicalKeys);
            Assert.Equal(Position(N(row, 6), N(row, 7)), player.Origin + offset);
            Assert.Equal(ArmorAirDashTests.Velocity(N(row, 8), N(row, 9)), player.Velocity);
        }
        Assert.Equal(0, (int)player.NativeBusterChargeState.FirstStored);
        Assert.Equal(second ? 0 : 1, (int)player.NativeBusterChargeState.SecondStored);

        static int N(string[] row, int index) => int.Parse(row[index], CultureInfo.InvariantCulture);
        static Vector Position(int x, int y) => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    }
}
