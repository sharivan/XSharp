using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SergesRoamingTests
{
    private static X2HunterAnimation? Bank()
    {
        using var stream = typeof(X2SergesRoamingTests).Assembly.GetManifestResourceStream("Objects/X2/SergesBody.bin");
        if (stream == null && !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2"))) return null;
        Assert.NotNull(stream);
        using var reader = new BinaryReader(stream);
        var colors = NativeObjectArt.ReadColors(reader);
        _ = NativeObjectArt.ReadColors(reader);
        var tiles = reader.ReadBytes(174 * 32);
        var resident = Enumerable.Repeat(true, 174).ToArray();
        for (int i = 0; i < 28; i++) _ = NativeObjectArt.ReadFrame(reader, tiles, colors, 50, 55, resident);
        return new(reader.ReadBytes((int)(stream.Length - stream.Position)), 14, 28);
    }

    private static readonly Lazy<X2HunterAnimation?> Art = new(Bank);
    private static CollisionData Material(int x, int y) =>
        x < 3856 || x >= 4080 || y >= 704 ? CollisionData.SOLID : CollisionData.NONE;

    [Theory]
    [InlineData(true, 0)]
    [InlineData(false, 1)]
    public void X2SergesWaitsForTheMessageAndDoesNotSpendTheDrawUntilTheFirstChoice(bool seen, int extra)
    {
        if (Art.Value == null) return;
        var body = new SergesControl();
        body.Enter(3840, 512, !seen, Art.Value);
        var births = new List<int>();
        int draws = 0;
        for (int t = 1; t <= 295 + extra; t++)
        {
            var input = new SergesControl.Input(4004, () => { draws++; return 0x74; }, Material);
            var result = body.Advance(input, Art.Value);
            Assert.Equal(t >= 199 + extra ? 1 : 0, draws);
            Assert.Equal(!seen && t == 87 ? 0x1E : null, (int?)result.Message);
            Assert.Equal(t == 96 + extra, result.OpeningShot);
            Assert.Equal(t == 178 + extra, result.StartFight);
            if (t == 57) Assert.Equal((655 * 256 + 64, 30), (body.Y256, body.Timer));
            if (t == 178 + extra) Assert.Equal((32, 20), (body.Health, body.Timer));
            if (t == 198 + extra) Assert.Equal(SergesControl.Attack.Choose, body.Action);
            if (t == 232 + extra) Assert.Equal((4015, 559 * 256 + 88), (body.X, body.Y256));
            if (t >= 200 + extra)
            {
                int age = t - 199 - extra;
                Assert.Equal(((-32 * ((age - 1) / 3)) & 511, (age - 1) % 3),
                    (result.ProjectedAngle, result.ProjectedSlice));
                Assert.Equal(((-32 * (age / 3)) & 511, age % 3), (body.Angle, body.Slice));
                Assert.Equal(age % 3 == 0, result.Publish);
            }
            if (result.ShotAngle is int angle)
            {
                Assert.Equal((160 - 32 * births.Count) & 511, angle);
                births.Add(t - extra);
            }
        }
        Assert.Equal(Enumerable.Range(0, 17).Select(i => 232 + 3 * i), births);
        Assert.Equal((SergesControl.Attack.Choose, 655, true), (body.Action, body.Y, body.Grounded));
    }

    [Fact]
    public void X2SergesRearmsTheWaitOnAPressedEdgeEvenAtTheExpiryBoundary()
    {
        if (Art.Value == null) return;
        var body = new SergesControl();
        body.Enter(3840, 512, false, Art.Value);
        var input = new SergesControl.Input(4004, () => throw new InvalidOperationException(), Material);
        for (int t = 1; t <= 321; t++)
        {
            body.Advance(input with { FirePressed = t is 198 or 202 or 259 }, Art.Value);
            if (t < 198) continue;
            Assert.Equal(t < 320 ? SergesControl.Attack.Wait : SergesControl.Attack.Choose, body.Action);
            if (t is 198 or 259) Assert.Equal((0, 0), (body.Step, body.Timer));
            if (t is 199 or 260) Assert.Equal((1, 60), (body.Step, body.Timer));
            if (t == 202) Assert.Equal((1, 57), (body.Step, body.Timer));
            if (t == 320) break;
        }
    }

    [Theory]
    [InlineData(607, 0, 0, true)]
    [InlineData(608, 0, 0, true)]
    [InlineData(609, 0, 0, false)]
    [InlineData(608, 1, 0, false)]
    [InlineData(608, 0, 1, false)]
    public void X2SergesShotGateUsesThePostProjectionSliceAndOldWait(int y, int slice, int wait, bool expected)
    {
        Assert.Equal(expected, SergesControl.CanFire(y, 512, slice, wait));
    }

    [Theory]
    [InlineData(0, 32)]
    [InlineData(1, 80)]
    [InlineData(2, 128)]
    [InlineData(3, 176)]
    [InlineData(4, 224)]
    public void X2SergesMineChecksTheAsymmetricAnchorWindowAndReleasedBits(int anchor, int offset)
    {
        int bit = 1 << anchor;
        for (int dx = -5; dx <= 5; dx++)
        {
            int x = offset + 3840 + dx;
            Assert.Equal(dx is >= -3 and <= 4 ? anchor : -1, SergesControl.FindAnchor(x, 3840, 31 ^ bit));
            Assert.Equal(-1, SergesControl.FindAnchor(x, 3840, 31));
        }
    }

    [Theory]
    [InlineData(true, 0)]
    [InlineData(true, 1)]
    [InlineData(false, 0)]
    [InlineData(false, 1)]
    public void X2SergesRetiresBeforeAllocatingAndKeepsTheRecycledFractions(bool bounded, int initial)
    {
        if (Art.Value == null) return;
        var body = new SergesControl();
        body.Enter(3840, 512, false, Art.Value);
        var pool = new ContentObjectSlotPool(0x1318, 64, 8, bounded);
        var shots = new List<(int Owner, SergesProjectileControl Shot)>();
        var births = new List<int>();
        int attempts = 0, openingRetired = 0;
        for (int t = 1; t <= 280; t++)
        {
            foreach (var (owner, shot) in shots.ToArray())
            {
                var turn = shot.Advance(new(initial + t, 3840, 512), Art.Value);
                if (turn.Retire)
                {
                    if (owner == 96) openingRetired = t;
                    pool.Release(owner, shot.Origin);
                    shots.Remove((owner, shot));
                }
                if (owner == 232 && t == 233)
                {
                    Assert.Equal((-1411, 587), (shot.Velocity.X.RawValue >> 8, shot.Velocity.Y.RawValue >> 8));
                    Assert.False(turn.Submit);
                }
                if (owner == 232 && t == 235)
                    Assert.Equal(new Vector(4003, bounded && initial != 0 ? 564 : 563), shot.Origin.RoundToFloor());
            }
            var output = body.Advance(new(4004, () => 0x74, Material), Art.Value);
            if (!output.OpeningShot && !output.ShotAngle.HasValue) continue;
            if (output.ShotAngle.HasValue) attempts++;
            if (!pool.TryAllocate(t, out var slot))
            {
                Assert.True(bounded);
                Assert.Equal(280, t);
                continue;
            }
            var origin = slot.ApplyFractions(new Vector(body.X, body.Y));
            if (t == 232)
            {
                Assert.Equal(220 - initial, openingRetired);
                Assert.Equal(4015 * 256, origin.X.RawValue >> 8);
                Assert.Equal(559 * 256 + (bounded ? initial == 0 ? 16 : 160 : 0), origin.Y.RawValue >> 8);
            }
            if (bounded && t == 256)
            {
                Assert.Equal(0x13D8, (int)slot.Address);
                Assert.Equal((218, 131), (origin.X.RawValue >> 8 & 255, origin.Y.RawValue >> 8 & 255));
            }
            var projectile = new SergesProjectileControl();
            if (output.OpeningShot)
                projectile.Launch(SergesProjectileControl.Kind.Opening, origin);
            else
            {
                births.Add(t);
                projectile.Launch(SergesProjectileControl.Kind.Radial, origin, output.ShotAngle!.Value, body.FacingRight);
            }
            shots.Add((t, projectile));
        }
        Assert.Equal(17, attempts);
        Assert.Equal(Enumerable.Range(0, bounded ? 16 : 17).Select(i => 232 + 3 * i), births);
    }

    [Fact]
    public void X2SergesAllSixteenRadialShotsReflectOnlyTheHorizontalComponent()
    {
        for (int angle = 0; angle < 512; angle += 32)
        {
            var left = SergesProjectileControl.VelocityFor(angle, false);
            var right = SergesProjectileControl.VelocityFor(angle, true);
            Assert.Equal((-left.X, left.Y), (right.X, right.Y));
            Assert.Equal(-X2Cx4Geometry.Velocity((angle - 128) & 511, 1536), left);
        }
    }

    [Fact]
    public void X2SergesMineKeepsTheOldFractionsAndRetiresOnTheFollowingVisit()
    {
        if (Art.Value == null) return;
        var shot = new SergesProjectileControl();
        shot.Launch(SergesProjectileControl.Kind.Mine, new Vector(4015, 655) +
            (XSharp.Math.Fixed.FixedSingle.FromSubpixels(117), XSharp.Math.Fixed.FixedSingle.FromSubpixels(233)), anchor: 2);
        int weapons = 0, player = 0;
        var input = new SergesProjectileControl.Input(0, 3840, 512)
        {
            MaterialAt = Material,
            WeaponScan = () => { weapons++; return false; },
            PlayerScan = () => { player++; return false; }
        };
        shot.Advance(input, Art.Value);
        Assert.Equal((3968 * 256 + 117, 671 * 256 + 233), (shot.Origin.X.RawValue >> 8, shot.Origin.Y.RawValue >> 8));
        for (int i = 0; i < 512 && shot.State != SergesProjectileControl.Phase.Armed; i++)
            Assert.False(shot.Advance(input, Art.Value).Retire);
        Assert.Equal(SergesProjectileControl.Phase.Armed, shot.State);
        Assert.Equal(weapons, player);
        var hit = shot.Advance(input with { WeaponScan = () => true, PlayerScan = () => throw new InvalidOperationException() }, Art.Value);
        Assert.False(hit.Retire);
        Assert.Equal(SergesProjectileControl.Phase.Exploding, shot.State);
        var retired = shot.Advance(input, Art.Value);
        Assert.True(retired.Retire && retired.Explosion);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2SergesPlatformTestsTheOldSurfaceBeforeUpdatingAndCarrying(bool locked)
    {
        if (Art.Value == null) return;
        var platform = new SergesPlatformControl();
        platform.Advance(default, Art.Value);
        platform.Advance(new(4048, 655, true, false, false, false), Art.Value);
        Assert.Equal((4048, 683), (platform.X, platform.Y));
        var calls = new List<(int, int)>();
        platform.Advance(new(4051, 601, locked, true, true, false)
        {
            Surface = (x, y) => { calls.Add((x, y)); return true; },
            EndContact = (x, y) => calls.Add((x, y)),
            Carry = (x, y) => calls.Add((x, y))
        }, Art.Value);
        Assert.Equal((4051, locked ? 629 : 683), (platform.X, platform.Y));
        Assert.Equal(8, platform.Cursor.Selector);
        if (locked) Assert.Empty(calls);
        else Assert.Equal(new[] { (4048, 682), (4029, 682), (4067, 682), (3, 0) }, calls);
        platform.Advance(new(4051, 601, false, true, false, true), Art.Value);
        Assert.Equal(SergesPlatformControl.Phase.Retiring, platform.State);
        platform.Advance(default, Art.Value);
        Assert.Equal(SergesPlatformControl.Phase.Finished, platform.State);
    }

    [Fact]
    public void X2SergesBodyAndShieldConsumeTheSameEdgeAtDifferentTimes()
    {
        if (Art.Value == null) return;
        var body = new SergesControl();
        body.Enter(3840, 512, false, Art.Value);
        var platform = new SergesPlatformControl();
        var shield = new SergesShieldControl();
        int draws = 0;
        var input = new SergesControl.Input(4004, () => { draws++; return 0x74; }, Material);
        for (int t = 1; t <= 268; t++)
        {
            bool edge = t == 198;
            body.Advance(input with { FirePressed = edge }, Art.Value);
            platform.Advance(new(body.X, body.Y, body.PlatformLocked, body.PlatformTravel,
                body.PlatformDeploy, body.State == SergesControl.Phase.Retiring), Art.Value);
            var output = shield.Advance(platform, body, Art.Value, t, edge);
            if (t == 2) Assert.Equal((4048, 555), (platform.X, platform.Y));
            Assert.Equal((platform.X, platform.Y), (shield.X, shield.Y));
            Assert.Equal(t is >= 208 and <= 267, output.Scan);
            Assert.Equal(t is 219 or 235 or 251 or 267, output.Pulse);
            Assert.Equal(t is >= 209 and <= 267 && (t & 1) != 0, output.Submit);
            if (t >= 198) Assert.Equal(System.Math.Max(0, 267 - t), shield.Remaining);
            if (output.Scan) Assert.Equal(shield.Remaining, body.Armed);
            Assert.Equal(t >= 260 ? 1 : 0, draws);
        }
    }

    // See test_x2_serges_roaming.py for the original bank and field projection.
    [Theory]
    [InlineData(475, 0, true, false, "B4A9000E599680282E70F392BE66028B31C411C9528B4E20428650E86EB1C766")]
    [InlineData(295, 1, true, false, "243F545D469E9C1ADB0930029E7A1FED9319BD9D0DBF1B865077863AD74415FC")]
    [InlineData(205, 0, false, false, "F890F46DE24C426D4FFE044F4384BBEDD64F78DE2FF33977FE91247EE9D7DB53")]
    [InlineData(320, 0, true, true, "E239A2B74159EF315E09274750EF4877CA55D124D14704E09F0C4423C6F2D4E7")]
    public void X2SergesFollowsTheActorAndAllEightProjectileSlots(int count, int phase, bool seen, bool press, string expected)
    {
        if (Art.Value == null) return;
        var bank = Art.Value;
        var body = new SergesControl();
        var board = new SergesPlatformControl();
        var shield = new SergesShieldControl();
        var slots = new SergesProjectileControl?[8];
        var fractions = new Vector[8];
        var rng = new RNG(0x634B);
        body.Enter(3840, 512, !seen, bank);
        var input = new SergesControl.Input(4004, () => (byte)rng.NextValue(), Material);
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        for (int t = 1; t <= count; t++)
        {
            bool fire = press && t is 198 or 202 or 271;
            int frame = t + phase;
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] is not { } shot) continue;
                var result = shot.Advance(new(frame, 3840, 512) { MaterialAt = Material }, bank);
                if (!result.Retire) continue;
                fractions[i] = shot.Origin - shot.Origin.RoundToFloor();
                slots[i] = null;
            }
            var output = body.Advance(input with { FirePressed = fire }, bank);
            if (output.OpeningShot || output.ShotAngle.HasValue)
            {
                int free = Array.FindIndex(slots, slot => slot == null);
                if (free != -1)
                {
                    var role = output.OpeningShot ? SergesProjectileControl.Kind.Opening : SergesProjectileControl.Kind.Radial;
                    var child = slots[free] = new SergesProjectileControl();
                    child.Launch(role, new Vector(body.X, body.Y) + fractions[free],
                        output.ShotAngle.GetValueOrDefault(), body.FacingRight);
                }
            }
            Assert.Null(output.Mine);
            board.Advance(new(body.X, body.Y, body.PlatformLocked, body.PlatformTravel, body.PlatformDeploy, false), bank);
            shield.Advance(board, body, bank, frame, fire);
            WriteSerges(writer, body, board, shield, slots);
        }
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
    }

    private static void WriteSerges(BinaryWriter writer, SergesControl body, SergesPlatformControl board,
        SergesShieldControl shield, SergesProjectileControl?[] shots)
    {
        int step = body.State switch
        {
            SergesControl.Phase.Arrival => 2,
            SergesControl.Phase.Hold => 4,
            SergesControl.Phase.OpeningText => 6,
            SergesControl.Phase.Opening => 8,
            SergesControl.Phase.Fill => 10,
            SergesControl.Phase.Fight => (int)body.Action * 2,
            _ => throw new InvalidOperationException()
        };
        // The rotating body is a projected group. Its three ordinary
        // animation fields have no corresponding sheet during the spin.
        int[] fields = [body.State == SergesControl.Phase.Fight ? 2 : 0, step, body.Step, body.X256, body.Y256,
            body.Horizontal, body.Upward, body.Acceleration, body.Rotating ? 0x97 : 0x7C, body.Rotating ? -1 : body.Cursor.Pose,
            body.Rotating ? -1 : body.Cursor.Remaining, body.Rotating ? -1 : body.Cursor.Flags, body.Health, body.Receiver,
            body.Grounded ? 4 : 0, body.Timer, body.FacingRight ? 64 : 0, body.Slice, body.Angle,
            board.X, board.Y, board.Cursor.Pose, board.Cursor.Remaining, board.Cursor.Flags, shield.X, shield.Y,
            shield.Cursor.Pose, shield.Cursor.Remaining, shield.Cursor.Flags, shield.Remaining];
        foreach (int value in fields) writer.Write(value);
        foreach (var shot in shots)
        {
            if (shot == null)
            {
                for (int i = 0; i < 10; i++) writer.Write(0);
                continue;
            }
            bool setup = shot.State == SergesProjectileControl.Phase.Setup;
            writer.Write(0x25 + (int)shot.Role);
            writer.Write(setup ? 0 : 1);
            writer.Write(shot.Origin.X.RawValue >> 8);
            writer.Write(shot.Origin.Y.RawValue >> 8);
            writer.Write(shot.Velocity.X.RawValue >> 8);
            writer.Write(-(shot.Velocity.Y.RawValue >> 8));
            writer.Write((int)shot.Cursor.Pose);
            writer.Write((int)shot.Cursor.Remaining);
            writer.Write((int)shot.Cursor.Flags);
            writer.Write(0);
        }
    }
}
