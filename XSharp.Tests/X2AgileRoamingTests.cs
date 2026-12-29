using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using Xunit;

namespace XSharp.Tests;

public sealed class X2AgileRoamingTests
{
    private static X2HunterAnimation? Bank(bool blade)
    {
        string name = blade ? "AgileBlade" : "AgileBody";
        using var stream = typeof(X2AgileRoamingTests).Assembly.GetManifestResourceStream("Objects/X2/" + name + ".bin");
        if (stream == null && !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2"))) return null;
        Assert.NotNull(stream);
        using var reader = new BinaryReader(stream);
        var colors = NativeObjectArt.ReadColors(reader);
        _ = NativeObjectArt.ReadColors(reader);
        int count = blade ? 22 : 224, poses = blade ? 14 : 18;
        var tiles = reader.ReadBytes(count * 32);
        var resident = Enumerable.Repeat(true, count).ToArray();
        if (blade) Array.Fill(resident, false, 11, 5);
        for (int i = 0; i < poses; i++)
            _ = NativeObjectArt.ReadFrame(reader, tiles, colors, blade ? 24 : 92, blade ? 112 : 116, resident);
        return new(reader.ReadBytes((int)(stream.Length - stream.Position)), blade ? 2 : 8, poses);
    }

    private static readonly Lazy<X2HunterAnimation?> Body = new(() => Bank(false));
    private static readonly Lazy<X2HunterAnimation?> Blade = new(() => Bank(true));

    private static CollisionData Material(int x, int y) =>
        x < 3856 || x >= 4080 || y >= 704 ? CollisionData.SOLID : CollisionData.NONE;

    private static AgileControl Active()
    {
        var body = new AgileControl();
        body.Enter(3840, 512, true, Body.Value!);
        var input = new AgileControl.Input(3888, 688, 0, () => throw new InvalidOperationException(), Material);
        for (int t = 3; t <= 211; t++)
        {
            var output = body.Advance(input with { Frame = t }, Body.Value!);
            Assert.Equal(t == 211, output.StartFight);
            Assert.Equal(t == 70 ? 0x1A : null, (int?)output.Message);
        }
        Assert.Equal(32, body.Health);
        return body;
    }

    [Fact]
    public void X2AgileHonorsBothFacingBoundariesAndConsumesTheTurnDraw()
    {
        int[][] rows = [[6, 2, 6, 2, 6, 2, 4, 4], [4, 4, 4, 4, 4, 4, 6, 6],
            [4, 4, 6, 6, 6, 6, 6, 6], [8, 8, 8, 8, 8, 8, 8, 8]];
        foreach (bool right in new[] { false, true })
        foreach (int x in new[] { -17, -16, -15, 15, 16, 17 })
        foreach (int y in new[] { -32, -31 })
        for (int seed = 0; seed <= 8; seed++)
        {
            int row = -16 < x && x <= 16 ? 2 : x <= -16 == right ? 3 : y <= -32 ? 1 : 0;
            int draws = 0;
            var action = AgileControl.Choose(x, y, right, seed == 8, () =>
            {
                draws++;
                return (byte)(seed | 0xA0);
            });
            Assert.Equal(seed == 8 ? 10 : rows[row][seed], (int)action);
            Assert.Equal(seed == 8 ? 0 : 1, draws);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X2AgileChecksTheFrontBeforeMovingAndCountsOnlySuccessfulEffects(bool firstSlot)
    {
        if (Body.Value == null) return;
        var body = Active();
        var dust = new List<(int, int, int)>();
        var scans = new List<(bool, int, int)>();
        for (int t = 0; t <= 39; t++)
        {
            scans.Clear();
            var input = new AgileControl.Input(3888, 673, t, () => 1, Material)
            {
                Dust = (x, y) =>
                {
                    dust.Add((t, x, y));
                    return firstSlot || t != 4;
                },
                Scan = front => scans.Add((front, body.X, body.Receiver))
            };
            int old = body.X;
            body.Advance(input, Body.Value);
            int moved = old - (t is >= 2 and <= 38 ? 5 : 0);
            if (t < 2) Assert.Equal(new[] { (false, moved, 7) }, scans);
            else Assert.Equal(new[] { (true, old, 0), (false, moved, 7) }, scans);
            Assert.Equal(System.Math.Max(3866, moved), body.X);
            Assert.Equal(t == 39 ? AgileControl.Attack.Choose : AgileControl.Attack.Dash, body.Action);
        }
        Assert.Equal(6, body.DustCount);
        Assert.Equal((4, 4038, 701), dust[0]);
        Assert.Equal(firstSlot ? 6 : 7, dust.Count);
        Assert.Equal(firstSlot ? 24 : 28, dust[^1].Item1);
    }

    [Theory]
    [InlineData(-33, false)]
    [InlineData(-32, false)]
    [InlineData(-31, true)]
    public void X2AgileResamplesBladeHeightAndDoesNotRetryAllocation(int difference, bool low)
    {
        if (Body.Value == null) return;
        var body = Active();
        for (int t = 0; t < 23; t++)
        {
            var output = body.Advance(new(3888, t == 20 ? 673 + difference : 673, t, () => 6, Material), Body.Value);
            if (t == 20)
            {
                Assert.Equal(low, output.LowBlade);
                Assert.Equal((15, 2048, 673), (body.Timer, body.Upward, body.Y));
            }
            else Assert.Null(output.LowBlade);
        }
        Assert.Equal((13, 2048, 657), (body.Timer, body.Upward, body.Y));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X2AgileBladeMovesAfterTheMarkerAndChecksContactEvenOnSkippedDraws(bool low, bool right)
    {
        if (Blade.Value == null) return;
        int side = right ? 1 : -1;
        var blade = new AgileBladeControl();
        blade.Launch(4048, 673, right, low);
        Assert.Equal((4048, 673), (blade.X, blade.Y));
        int marker = low ? 30 : 35;
        for (int t = 21; t <= marker + 8; t++)
        {
            var output = blade.Advance(Blade.Value, t, true);
            Assert.Equal(t == 21 || (t & 1) != 0, output.Submit);
            Assert.Equal(t > 21, output.Scan);
            Assert.False(output.Retire);
            int age = System.Math.Max(0, t - marker - 1);
            Assert.Equal(4048 + side * (42 + age * 4), blade.X);
            Assert.Equal(low ? 618 : 579, blade.Y);
            Assert.Equal(t > marker, blade.Moving);
            int frame = System.Math.Min(13, t - 21 + (low ? 5 : 0));
            Assert.Equal(frame | (t >= marker ? 128 : 0), blade.Cursor.Flags);
            if (t == 21) Assert.Null(blade.Receiver);
            else Assert.Equal(frame, blade.Receiver);
        }
        var final = blade.Advance(Blade.Value, marker + 9, false);
        Assert.True(final.Retire);
        Assert.False(final.Scan);
        Assert.False(final.Submit);
    }

    [Fact]
    public void X2AgileAfterimagesUseTheDelayedHeightAndStopAtTheLandingMarker()
    {
        if (Body.Value == null) return;
        var body = new AgileControl();
        body.Enter(3840, 512, false, Body.Value);
        var input = new AgileControl.Input(3888, 688, 0, () => throw new InvalidOperationException(), Material);
        var heights = Enumerable.Repeat(512, 128).ToList();
        for (int t = 3; t <= 54; t++)
        {
            body.Advance(input with { Frame = t }, Body.Value);
            if (t < 38) heights.Add(body.Y);
            foreach (int role in new[] { 1, 2 })
            {
                if (t == 38 + role * 8) Assert.Null(body.Afterimage(role));
                else if (t < 38 + role * 8)
                    Assert.Equal(heights[heights.Count + System.Math.Max(0, t - 38) - role * 8], body.Afterimage(role));
            }
        }
    }

    // Fixed-width little-endian integers match test_x2_agile_roaming.py.
    // Only the test translates controller phases into the original slots.
    private static void WriteBody(BinaryWriter writer, AgileControl body)
    {
        var (phase, action) = body.State switch
        {
            AgileControl.Phase.Arrival => (0, 6),
            AgileControl.Phase.Landing => (0, 8),
            AgileControl.Phase.OpeningText => (0, 10),
            AgileControl.Phase.Opening => (0, 12),
            AgileControl.Phase.Drawing => (0, 14),
            AgileControl.Phase.Fill => (0, 16),
            AgileControl.Phase.Fight => (2, (int)body.Action),
            AgileControl.Phase.Lethal => (4, 0),
            AgileControl.Phase.Frozen => (4, 2),
            AgileControl.Phase.WaitForFloor => (4, 4),
            AgileControl.Phase.Farewell => (4, 6),
            AgileControl.Phase.Exit => (4, 8),
            AgileControl.Phase.Finished => (4, 10),
            _ => throw new InvalidOperationException()
        };
        int contact = (body.Grounded ? 4 : 0) | (body.AtWall ? (body.Horizontal < 0 ? 2 : 1) : 0);
        int[] fields = [phase, action, body.Step, body.X256, body.Y256, body.Horizontal, body.Upward, body.Health,
            body.Cursor.Pose, body.Cursor.Remaining, body.Cursor.Flags, body.Timer, contact,
            body.FacingRight ? 1 : 0, body.Receiver];
        foreach (int value in fields) writer.Write(value);
    }

    private static void WriteBlade(BinaryWriter writer, AgileBladeControl? blade)
    {
        if (blade == null)
        {
            for (int i = 0; i < 10; i++) writer.Write(0);
            return;
        }
        int[] fields = [1, blade.Initialized ? 2 : 0, blade.Moving ? 2 : 0, blade.X, blade.Y, blade.Horizontal,
            blade.Cursor.Pose, blade.Cursor.Remaining, blade.Cursor.Flags,
            blade.Receiver is int index ? 0xE0CC + 4 * index : 0];
        foreach (int value in fields) writer.Write(value);
    }

    private static AgileControl Approach(int stage, bool seen, BinaryWriter? capture = null)
    {
        int left = stage == 1 ? 3840 : 5632;
        int top = stage == 1 ? 512 : 1536;
        var body = new AgileControl();
        body.Enter(left, top, !seen, Body.Value!);
        if (capture != null) WriteBody(capture, body);
        var input = new AgileControl.Input(left + 48, top + 176, 0, () => throw new InvalidOperationException(),
            stage == 1 ? Material : UpperRoom);
        for (int t = 3; t < 220; t++)
        {
            var output = body.Advance(input with { Frame = t }, Body.Value!);
            if (capture != null) WriteBody(capture, body);
            if (output.StartFight) return body;
        }
        throw new InvalidOperationException("Agile failed to release the player.");
    }

    private static CollisionData UpperRoom(int x, int y) =>
        x < 5648 || x >= 5872 || y >= 1744 ? CollisionData.SOLID : CollisionData.NONE;

    [Theory]
    [InlineData(1, false, "01AA54858D4AEC4BDD7DBA7633E34C3CBD6024CE838321C85BCEEA23C1C24635")]
    [InlineData(5, false, "B0D82831E516DF75DC1A562B1D9AD80E047ECFE1967002463AFF5627C72E9D9A")]
    [InlineData(1, true, "476CA53F8E3FF6FE1FCE911C3B47475373360DF857ADECF6B06C0B7DB37F1991")]
    public void X2AgileEntranceMatchesEachStepThroughTheHealthDisplay(int stage, bool seen, string expected)
    {
        if (Body.Value == null) return;
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        var body = Approach(stage, seen, writer);
        Assert.Equal(32, body.Health);
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
    }

    [Theory]
    [InlineData(1, -160, 0, 0, 40, "69E01D0C0EAA2B38ECE698C90E8E1565B004BA3532FDC44E01981B4472751B39")]
    [InlineData(1, 32, 0, 64, 5, "9DE475FAA279964124466F61A60D76598F9C27377C2489AFF8F0F17C9000112E")]
    [InlineData(6, -160, 0, 0, 93, "6D8304B6E847688E99AECE3E2B09C97D9F644CF2CC5CF07609EF1EF093B57ACC")]
    [InlineData(0, -160, -32, 0, 93, "26876BE99496D9C6A047294D711B9F0DC4B6652C00397DD48DB836C66FE4280E")]
    [InlineData(0, -160, 0, 0, 66, "AD8DEC5F9A37933460831C6BCAEADC34E5A1DAEB0B3BB4A938CEC7DF42C7BE98")]
    [InlineData(3, 32, 0, 0, 2, "CAE34642D27C103886CC18C685C8DF8A463262CBA31B5B00AEBB3787D9DDCDB6")]
    public void X2AgileAttackAndProjectileMatchTheOriginalPasses(
        int seed, int dx, int dy, int facing, int visits, string expected)
    {
        if (Body.Value == null || Blade.Value == null) return;
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        var body = Active();
        if (facing != 0)
            typeof(AgileControl).GetProperty(nameof(AgileControl.FacingRight))!.SetValue(body, true);
        int x = body.X + dx, y = body.Y + dy;
        AgileBladeControl? blade = null;
        for (int t = 0; t < visits; t++)
        {
            blade?.Advance(Blade.Value, t, true);
            var output = body.Advance(new(x, y, t, () => (byte)seed, Material) { Dust = (_, _) => true }, Body.Value);
            if (output.LowBlade is bool low)
            {
                Assert.Null(blade);
                blade = new AgileBladeControl();
                blade.Launch(body.X, body.Y, body.FacingRight, low);
            }
            WriteBody(writer, body);
            WriteBlade(writer, blade);
        }
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
    }

    [Theory]
    [InlineData(1, 0, "4B7E8E9A587CB940181325EEFF1DC594CF0663B4C84B6EAE9648A1B19C3E6507")]
    [InlineData(5, 40, "A929861AE2E0B3E3E49582B45B73EA244C4ABB9E11F720A1968F6D11BD3B3169")]
    public void X2AgileDefeatMatchesSupportedAndAirborneDepartures(int stage, int raised, string expected)
    {
        if (Body.Value == null) return;
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        var body = Approach(stage, seen: false);
        int top = stage == 1 ? 512 : 1536;
        if (raised != 0)
            typeof(AgileControl).GetProperty(nameof(AgileControl.Y256))!.SetValue(body, body.Y256 - raised * 256);
        var input = new AgileControl.Input(body.X - 25, body.Y + 9, 0, () => 0, stage == 1 ? Material : UpperRoom)
        {
            Scan = front =>
            {
                Assert.False(front);
                Assert.True(body.ReceiveAppliedDamage(32));
            }
        };
        for (int t = 0; t < 105; t++)
        {
            var output = body.Advance(input with { Frame = t, WasVisible = body.Y >= top - 16 }, Body.Value);
            Assert.Equal(t == 1, output.Freeze && output.Recover);
            Assert.Equal(t == 61, output.Release);
            Assert.Equal(t == (raised == 0 ? 61 : 65) ? 0x1B : null, (int?)output.Message);
            Assert.Equal(t == (raised == 0 ? 62 : 66), output.Echoes);
            WriteBody(writer, body);
            if (output.Done) break;
        }
        Assert.Equal(AgileControl.Phase.Finished, body.State);
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
    }
}
