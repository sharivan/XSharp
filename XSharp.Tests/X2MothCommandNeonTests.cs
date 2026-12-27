using System.Buffers.Binary;
using System.Globalization;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // Moth (begin with neons), sample 408. The isolated player is already
    // ascending and holding both buttons. Neither dash has started yet.
    private Probe StartMothCommandNeon(out Vector offset)
    {
        var player = PrepareEquippedX3Arms("x2");
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        player.ClearFloorContact();
        player.Origin = (128, 320);
        player.AscendingJump(11);
        player.Direction = Direction.RIGHT;
        player.SetAirSpeed(FixedSingle.FromSubpixels(376));
        player.Velocity = ArmorAirDashTests.Velocity(0, 723);
        player.RestoreNativeBusterCharge(new(200, 10, 1, 1, 6, 2, 2));
        player.PushKeys(Keys.JUMP | Keys.SHOT);
        offset = MothPosition(150051, 227250) - player.Origin;
        return player;
    }

    private static Vector MothPosition(int x, int y) =>
        new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));

    private static IEnumerable<(int Frame, Keys Input, bool Advanced, string[]? Row)> MothCommandInputs()
    {
        var samples = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "neons.csv"))
            .Skip(1).Select(line => line.Split(',')).Where(row => row[0] == "x2")
            .ToDictionary(row => int.Parse(row[2], CultureInfo.InvariantCulture));
        Assert.Equal(72, samples.Count);
        for (int frame = 409; frame <= 509; frame++)
        {
            if (samples.TryGetValue(frame, out var row))
            {
                string buttons = row[3];
                var keys = (buttons[3] == 'R' ? Keys.RIGHT : Keys.NONE)
                    | (buttons[6] == 'Y' ? Keys.SHOT : Keys.NONE)
                    | (buttons[7] == 'B' ? Keys.JUMP : Keys.NONE)
                    | (buttons[9] == 'A' ? Keys.DASH : Keys.NONE);
                yield return (frame, keys, row[10] == "1", row);
                continue;
            }

            // The two missing intervals are the run-up and the gap between
            // clips. Both gestures hold Right for five updates, release for
            // six, press again and release Jump six updates after the dash.
            Assert.True(frame is <= 426 or >= 462 and <= 472);
            bool first = frame < 427;
            int age = frame - (first ? 409 : 450);
            yield return (frame, (age is < 5 or >= 11 ? Keys.RIGHT : Keys.NONE)
                | (age < 17 ? Keys.JUMP : Keys.NONE) | (first ? Keys.SHOT : Keys.NONE), true, null);
        }
    }

    private static void CheckMothNeonSample(Probe player, Vector offset, int frame, int state, int substate,
        int x, int y, int vx, int vy, int script, int ticks)
    {
        var arm = player.NativeArmFiringState;
        var dash = player.ArmorAirDashState;
        bool matches = state switch
        {
            0x06 => substate == 2 && player.GoingUp && !arm.Active,
            0x08 => player.Falling && !player.AirDashing && !player.RecoveringAirDash && !arm.Active
                && substate == (player.TryGetNativeArmorPose(out _) ? 0 : 2),
            0x54 => substate == 1 && player.AirDashing && dash.Initialized && dash.Right && !dash.Upward
                && !arm.Active && player.CommandDashSnapshot.Active == !player.Keys.HasFlag(Keys.DASH),
            0x4E or 0x50 => arm.Active && arm.Air && !arm.UpwardDash && !player.AirDashing
                && arm.Second == (state == 0x50) && substate == (arm.PendingSelector == 0 ? 2 : 0)
                && arm.Script == script && arm.Remaining == ticks,
            _ => false
        };
        var position = player.Origin + offset;
        Assert.True(matches && player.Direction == Direction.RIGHT
            && player.AirSpeed == FixedSingle.FromSubpixels(state == 0x54 ? 885 : 376)
            && position == MothPosition(x, y) && player.Velocity == ArmorAirDashTests.Velocity(vx, vy),
            $"Moth {frame}: expected {state:X2}/{substate:X2}, ({x},{y}), v=({vx},{vy}), {script:X4}/{ticks}. " +
            $"Got {player.State}, {position}, {player.Velocity}, air speed {player.AirSpeed}, arm={arm}, dash={dash}.");
    }

    [Fact]
    public void X2MothCommandDashesLaunchBothNeonsInOneContinuousFlight()
    {
        var player = StartMothCommandNeon(out var offset);
        int update = 0;
        foreach (var (frame, input, advanced, row) in MothCommandInputs())
        {
            if (advanced)
            {
                player.Tick(input);
                update++;
            }
            Assert.Equal(input, player.Keys);
            var command = player.CommandDashSnapshot;
            // Measure accepted player visits. The two held video samples
            // after the purple shot advance neither the pose nor its stock.
            Assert.Equal(update is 12 or 53, command.Started);
            Assert.Equal(update is 12 or 53 or 99, player.PressedDash);
            Assert.Equal(update == 99, input.HasFlag(Keys.DASH));
            Assert.Equal(update is >= 12 and < 20 or >= 53 and < 66 or 99, player.AirDashing);
            var stock = player.NativeBusterChargeState;
            Assert.Equal(update < 28 ? 2 : 0, (int)stock.FirstStored);
            Assert.Equal(update < 75 ? 2 : 0, (int)stock.SecondStored);
            if (update is 1 or 42)
                Assert.Equal(new CommandDashControl.State(Keys.RIGHT, 12), command.Parser);
            if (command.Started)
            {
                Assert.False(input.HasFlag(Keys.DASH));
                Assert.True(player.AirDashing && command.Active && !command.Upward);
                Assert.Equal(new CommandDashControl.State(Keys.RIGHT, 2), command.Parser);
            }
            if (update is 20 or 66)
            {
                Assert.True(player.PressedJump);
                Assert.Equal(update == 66, player.PressedShot);
                Assert.Equal(update == 20, player.LastKeys.HasFlag(Keys.SHOT));
            }
            if (update is 41 or 42 or 88 or 89)
            {
                Assert.True(player.TryGetNativeArmorPose(out var outgoing));
                Assert.Equal(update < 88 ? 94 : 98, outgoing.Image);
                Assert.Equal(update is 41 or 88, player.NativeArmFiringState.Active);
            }
            if (row == null)
                continue;
            int N(int index) => int.Parse(row[index], CultureInfo.InvariantCulture);
            CheckMothNeonSample(player, offset, frame, N(4), N(5), N(6), N(7), N(8), N(9), N(11), N(12));
        }
        Assert.Equal(99, update);
    }

    // Diagnostic only. Run every controller input without consulting the
    // captured advance flag. Identify which reference sample the *next*
    // accepted visit produces, including a non-repeating control.
    [Theory]
    [InlineData(71, 479, 480)]
    [InlineData(75, 483, 485)]
    [InlineData(81, 490, 492)]
    public void X2MothNeonNextAcceptedVisit(int visits, int boundary, int result)
    {
        var player = StartMothCommandNeon(out var offset);
        var inputs = MothCommandInputs().ToArray();
        void Check(int frame)
        {
            var row = inputs.Single(e => e.Frame == frame).Row!;
            int N(int index) => int.Parse(row[index], CultureInfo.InvariantCulture);
            CheckMothNeonSample(player, offset, frame, N(4), N(5), N(6), N(7), N(8), N(9), N(11), N(12));
        }
        for (int i = 0; i < visits; i++) player.Tick(inputs[i].Input);
        Check(boundary);
        var next = inputs[visits].Input;
        Assert.Equal(Keys.RIGHT | Keys.SHOT | Keys.JUMP, next);
        Assert.All(inputs.Where(e => e.Frame >= boundary && e.Frame <= result), e => Assert.Equal(next, e.Input));
        if (result > boundary + 1) Check(boundary + 1);
        player.Tick(next);
        Check(result);
    }

    // The paired capture supplies the missing original samples, including
    // both dash admissions. It only provides timing and expected values.
    // Projectiles are reserved by the probe, with no world actor dispatch,
    // so compare stock consumption separately from projectile lifetime.
    [BizHawkCaptureTheory("XSHARP_TEST_X2_CAPTURES")]
    [InlineData("Moth Stage (begin with neons)")]
    public void X2MothCommandNeonMatchesEveryCapturedPlayerUpdate(string name)
    {
        string folder = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_CAPTURES")!, name);
        var movie = Bk2MovieFile.Read(Path.Combine(folder, "source.bk2"));
        Assert.Equal(917, movie.FrameCount);
        Assert.Equal(OriginalGame.X2, Assert.IsType<BizHawkStart>(movie.BizHawk).Game);
        using var stream = File.OpenRead(Path.Combine(folder, "scene-memory.bin"));
        var clock = PairedMovieClock.Read(movie, stream);
        Assert.Equal(2, clock.HoldCount);
        var ram = new byte[8192];
        stream.Position = 409L * ram.Length;
        var player = StartMothCommandNeon(out var offset);
        Assert.Equal(movie[407], player.Keys);

        foreach (var (frame, input, advanced, _) in MothCommandInputs())
        {
            stream.ReadExactly(ram);
            Assert.Equal(input, movie[frame - 1]);
            Assert.Equal(advanced, !clock.IsHeld(frame));
            if (!clock.IsHeld(frame))
                player.Tick(movie[frame - 1]);
            var slot = ram.AsSpan(0x9D8, 0xC0);
            CheckMothNeonSample(player, offset, frame, slot[2], slot[3],
                BinaryPrimitives.ReadInt32LittleEndian(slot[4..]) & 0xFFFFFF,
                BinaryPrimitives.ReadInt32LittleEndian(slot[7..]) & 0xFFFFFF,
                BinaryPrimitives.ReadInt16LittleEndian(slot[0x1A..]), BinaryPrimitives.ReadInt16LittleEndian(slot[0x1C..]),
                BinaryPrimitives.ReadUInt16LittleEndian(slot[0x14..]), slot[0x13]);

            var parser = player.CommandDashSnapshot.Parser;
            var stock = player.NativeBusterChargeState;
            Assert.Equal(Bits(player.Keys), BinaryPrimitives.ReadUInt16LittleEndian(slot[0x36..]));
            Assert.Equal(Bits(player.LastKeys), BinaryPrimitives.ReadUInt16LittleEndian(slot[0x38..]));
            Assert.Equal(Bits(player.Keys & ~player.LastKeys), BinaryPrimitives.ReadUInt16LittleEndian(slot[0x3A..]));
            Assert.Equal(slot[0x51], parser.Remaining);
            Assert.Equal(slot[0x54] == 2 ? Keys.RIGHT : Keys.NONE, parser.Direction);
            if (parser.Remaining != 0)
                Assert.Equal(1, slot[0x53]);
            if (player.AirDashing)
            {
                Assert.Equal(slot[0x52], player.ArmorAirDashState.Timer);
                Assert.Equal((slot[0x7E] & 0x40) == 0, player.CommandDashSnapshot.Active);
            }
            Assert.Equal((slot[0x11] & 0x40) != 0, player.Direction == Direction.RIGHT);
            Assert.Equal(FixedSingle.FromSubpixels(BinaryPrimitives.ReadUInt16LittleEndian(slot[0x5C..])), player.AirSpeed);
            Assert.Equal(slot[0x8E], stock.FirstStored);
            Assert.Equal(slot[0x8F], stock.SecondStored);

            byte? image = player.TryGetNativeArmorPose(out var armor) ? armor.Image
                : player.HorizontalDashPresentation?.Image ?? player.AirPresentation?.Image;
            Assert.True(image == (slot[0x17] & 127), $"Moth {frame}: got image {image}, expected {slot[0x17] & 127}.");
            if (slot[2] is 6 or 8 && slot[3] == 2)
                Assert.Equal<byte?>(slot[0x13], player.AirPresentation?.Ticks);
        }

        static int Bits(Keys value) => (value.HasFlag(Keys.RIGHT) ? 0x0100 : 0)
            | (value.HasFlag(Keys.JUMP) ? 0x8000 : 0) | (value.HasFlag(Keys.SHOT) ? 0x4000 : 0)
            | (value.HasFlag(Keys.DASH) ? 0x0080 : 0);
    }
}
