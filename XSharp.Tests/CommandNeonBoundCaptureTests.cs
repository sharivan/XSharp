using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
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
    [BizHawkCaptureTheory("XSHARP_TEST_X2_CAPTURES")]
    [InlineData("Moth Stage (begin with neons)")]
    public void X2BoundCommandNeonRetainsBothRecordedGestures(string name) =>
        CheckBoundCommandNeon(OriginalGame.X2, name, 408, 509, 11, [12, 53], [20, 66], 99);

    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Catfish Stage (neons to heart tank)", 339, 406, 9, 9, 41, 67)]
    [InlineData("Catfish Stage (neons to heart tank)", 495, 562, 19, 9, 40, 67)]
    [InlineData("Catfish Stage (climbing to body armor)", 187, 215, 11, 8, 17, 0)]
    [InlineData("Catfish Stage (climbing to body armor)", 791, 835, 13, 11, 41, 0)]
    public void X3BoundCommandNeonRetainsRecordedGesture(
        string name, int start, int end, int age, int dash, int launch, int button) =>
        CheckBoundCommandNeon(OriginalGame.X3, name, start, end, age, [dash], [launch], button);

    // Live bindings on an isolated airborne player. Only start and end are
    // video samples. Gestures count logic updates from the seed. The climb
    // windows end just after emission, before a subsequent physical dash.
    private void CheckBoundCommandNeon(OriginalGame game, string name, int start, int end, int age,
        int[] dashes, int[] launches, int button)
    {
        string profile = game == OriginalGame.X2 ? "x2" : "x3";
        string root = game == OriginalGame.X2 ? "XSHARP_TEST_X2_CAPTURES" : "XSHARP_TEST_X3_CAPTURES";
        string folder = Path.Combine(Environment.GetEnvironmentVariable(root)!, name);
        string source = Path.Combine(folder, "source.bk2");
        using var scene = File.OpenRead(Path.Combine(folder, "scene-memory.bin"));
        using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,
            "Fixtures", "movie-wram-receipts.json")));
        string hash = Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(source)));
        var receipt = Assert.Single(manifest.RootElement.GetProperty("movies").EnumerateArray(), entry =>
            entry.GetProperty("game").GetString() == profile && entry.GetProperty("movieSha256").GetString() == hash);
        Assert.Equal(receipt.GetProperty("sceneSha256").GetString(), Convert.ToHexStringLower(SHA256.HashData(scene)));
        scene.Position = 0;
        var movie = Bk2MovieFile.Read(source);
        var clock = PairedMovieClock.Read(movie, scene);
        var pad = ConnectNeonGamepad(); // JOY9 +attack, JOY10 +jump.
        engine.Console.SetBinding("joy7", "+right");
        engine.Console.SetBinding("joy8", "+dash");
        engine.Console.SetBinding("joy11", "+left");
        engine.Console.SetBinding("joy12", "+up");
        Keys Poll(int frame)
        {
            var held = movie[frame - 1];
            pad.Buttons[6] = held.HasRight();
            pad.Buttons[7] = held.HasFlag(Keys.DASH);
            pad.Buttons[8] = held.HasShot();
            pad.Buttons[9] = held.HasJump();
            pad.Buttons[10] = held.HasLeft();
            pad.Buttons[11] = held.HasUp();
            var input = ReadNeonInput();
            Assert.True(input == held, $"{name} {frame} expected {held}, polled {input}");
            return input;
        }

        // Seed only the sample before the first direction edge. Prime the
        // physical bindings with the held Jump and any existing shot.
        const int slot = 0x09D8;
        var ram = new byte[8192];
        byte P(int offset) => ram[slot + offset];
        int Word(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(slot + offset));
        int Coord(int offset) => BinaryPrimitives.ReadInt32LittleEndian(ram.AsSpan(slot + offset)) & 0xFFFFFF;
        Vector Position() => new(FixedSingle.FromSubpixels(Coord(4)), FixedSingle.FromSubpixels(Coord(7)));
        Vector Velocity() => ArmorAirDashTests.Velocity(unchecked((short)Word(0x1A)), unchecked((short)Word(0x1C)));
        scene.Position = (long)start * ram.Length;
        scene.ReadExactly(ram);
        Assert.True(P(2) == 6 && P(3) == 2 && P(0x51) == 0 && P(0x54) == 0);
        var player = PrepareEquippedX3Arms(profile);
        player.CapturePhysics(PlayerPhysicsProfile.FromName(profile));
        engine.EquipArmor(ArmorParts.Arms, new(game));
        engine.EquipArmor(ArmorParts.Legs, new(game));
        player.ClearFloorContact();
        player.Origin = (128, 320);
        int update = 0;
        player.AscendingJump(age);
        player.Direction = (P(0x11) & 0x40) != 0 ? Direction.RIGHT : Direction.LEFT;
        player.Velocity = Velocity();
        player.SetAirSpeed(FixedSingle.FromSubpixels(Word(0x5C)));
        player.RestoreNativeBusterCharge(new(P(0x57), P(0x58), P(0x5B), P(0x5A), P(0x82), P(0x8E), P(0x8F)));
        player.PushKeys(Poll(start));

        for (int frame = start + 1; frame <= end; frame++)
        {
            var previous = Position();
            var origin = player.Origin;
            byte logic = ram[0x09CC];
            scene.ReadExactly(ram);
            Keys input = Poll(frame);
            // PairedMovieClock verifies $09CB and gameplay retention. In
            // these windows $09CC advances once per accepted player visit.
            bool held = clock.IsHeld(frame);
            Assert.Equal(held ? 0 : 1, (ram[0x09CC] - logic) & 255);
            if (!held)
            {
                player.Tick(input);
                update++;
            }

            string sample = $"{name} {frame} (logic +{update})";
            var fresh = player.Keys & ~player.LastKeys;
            Assert.True(player.PhysicalKeys == input && player.Keys == input && Bits(player.Keys) == Word(0x36)
                && Bits(player.LastKeys) == Word(0x38) && Bits(fresh) == Word(0x3A), $"{sample} input history");
            var command = player.CommandDashSnapshot;
            Assert.True(command.Started == dashes.Contains(update) && command.Parser.Remaining == P(0x51)
                && Bits(command.Parser.Direction) == (P(0x54) == 2 ? P(0x53) << 8 : 0), $"{sample} parser {command}");
            Assert.True(player.AirDashing == (P(2) is 0x54 or 0x68), $"{sample} dash");
            bool physicalDash = button != 0 && update == button;
            Assert.True(input.HasFlag(Keys.DASH) == physicalDash
                && player.PressedDash == (command.Started || physicalDash), $"{sample} dash edge");
            if (player.AirDashing)
            {
                bool up = P(2) == 0x68;
                Assert.True(command.Active == !physicalDash && ((P(0x7E) & 0x40) != 0) == physicalDash
                    && command.Upward == (up && !physicalDash) && player.ArmorAirDashState.Upward == up
                    && player.ArmorAirDashState.Timer == P(0x52), $"{sample} dash origin {command}");
            }
            var arm = player.NativeArmFiringState;
            Assert.True(player.PressedJump == launches.Contains(update)
                && player.PressedShot == fresh.HasShot(), $"{sample} action edges");
            Assert.True(arm.Active == (P(2) is 0x4E or 0x50), $"{sample} arm action");
            if (game == OriginalGame.X3)
            {
                bool normalShot = P(0x6F) == 0 && P(0x50) <= Consts.SHOT_DURATION;
                Assert.True(player.Shooting == normalShot, $"{sample} regular firing pose");
            }
            if (arm.Active)
                Assert.True(arm.Air && arm.Second == (P(2) == 0x50) && (arm.PendingSelector != 0) == (P(3) == 0)
                    && arm.Emitted == (P(arm.Second ? 0x8F : 0x8E) == 0)
                    && arm.Script == Word(0x14) && arm.Remaining == P(0x13)
                    && player.TryGetNativeArmorPose(out var pose) && pose.Image == (P(0x17) & 127), $"{sample} arm {arm}");
            else if (button != 0)
            {
                // Check the outgoing $FF arm marker, fall and return to a
                // physical dash. X2 exposes only the image on the horizontal
                // air dash and on the outgoing arm request.
                bool armor = player.TryGetNativeArmorPose(out var otherPose, out var ticks);
                byte? image = armor ? otherPose.Image : player.HorizontalDashPresentation?.Image
                    ?? player.AirPresentation?.Image;
                if (!armor)
                    ticks = player.HorizontalDashPresentation?.Ticks ?? player.AirPresentation?.Ticks;
                Assert.True(image == (P(0x17) & 127), $"{sample} expected image {P(0x17) & 127}, got {image}, shooting {player.Shooting}, air {player.AirPresentation}, keys {player.Keys}, stock {player.NativeBusterChargeState}");
                if (game == OriginalGame.X3 || (P(2) is 6 or 8 && P(3) == 2))
                    Assert.True(ticks == P(0x13), $"{sample} ticks {ticks}");
            }
            Assert.True(player.Origin - origin == Position() - previous && player.Velocity == Velocity()
                && player.AirSpeed == FixedSingle.FromSubpixels(Word(0x5C)), $"{sample} position or speed");
            var stock = player.NativeBusterChargeState;
            Assert.True(stock.FirstStored == P(0x8E) && stock.SecondStored == P(0x8F), $"{sample} stock");
        }
        if (button != 0)
            Assert.Equal(button, update);

        static int Bits(Keys keys) => (keys.HasRight() ? 0x0100 : 0) | (keys.HasLeft() ? 0x0200 : 0)
            | (keys.HasUp() ? 0x0800 : 0) | (keys.HasFlag(Keys.DASH) ? 0x0080 : 0)
            | (keys.HasShot() ? 0x4000 : 0) | (keys.HasJump() ? 0x8000 : 0);
    }
}
