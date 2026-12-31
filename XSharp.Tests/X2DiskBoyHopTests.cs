using System.Globalization;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

internal sealed class X2DiskBoyAscent
{
    private readonly int[][] rows;
    private readonly DiskBoyMotion body = new((720, 896), 649);
    private readonly DiskBoyShieldMotion shield;
    private bool visible = true;

    internal X2DiskBoyAscent(int count, bool clearFractions)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x2-disk-boy-ascent.csv");
        rows = File.ReadLines(path).Skip(1)
            .Select(line => line.Split(',').Select(v => int.Parse(v, CultureInfo.InvariantCulture)).ToArray()).ToArray();
        Assert.Equal(count, rows.Length);
        if (clearFractions)
            foreach (var row in rows)
            {
                row[1] = row[16];
                row[2] = row[17];
            }

        shield = new(body.Origin, body.Facing);
        // The chooser sees the nonzero +$2F band. Retain the body,
        // linked shield and fractional position from the start of the hop.
        ushort seed = 0xEE5C;
        for (int i = 0; i < 19; i++)
        {
            Assert.Equal(0, body.Advance(649, 0, 8, () => seed = X2NormalPlayerAdmission.NextSeed(seed),
                _ => throw new InvalidOperationException("Unexpected early terrain check.")));
            HiddenShield();
        }
        Assert.Equal(0xCB27, seed);
        Assert.Equal(135, -(body.Velocity.Y.RawValue >> 8));
    }

    private void HiddenShield()
    {
        Assert.Equal(0, shield.Advance(new(body.Origin, body.Facing, body.Animation.Flags,
            body.ShieldCondition, body.ShieldVisible, true)));
        Assert.False(shield.Visible);
        Assert.Null(shield.OwnerConditionWrite);
    }

    internal int Main(int index) => rows[index][1];

    internal int[] Visit(int index, X2ArmFlightWork flight, ushort cameraX, ushort cameraY,
        Func<ushort, ushort, byte> read, ref X2Cx4SpriteRecord[] before, byte[] counts)
    {
        Assert.Equal(0, body.Advance(flight.Player.Motion.XRaw >> 8, 0, 8,
            () => throw new InvalidOperationException("Unexpected redraw during hop."),
            point => (CollisionData)read((ushort)point.X.Floor(), (ushort)point.Y.Floor())));
        HiddenShield();
        int y = body.Origin.Y.RawValue >> 8;
        short vy = (short)-(body.Velocity.Y.RawValue >> 8);
        var work = X2DiskBoyHopWork.Measure((ushort)body.Origin.X.Floor(), y, vy, body.Facing == Direction.RIGHT,
            visible, 0, cameraX, cameraY, flight.Player, flight.Weapons, read);
        visible = work.Sprite.HasValue;
        if (work.Sprite is { } sprite)
        {
            Assert.Equal(new X2Cx4SpriteRecord(0x7D, body.Animation.Frame, 0, (ushort)(y >> 8))
                { X = (ushort)body.Origin.X.Floor() }, sprite);
            before = [.. before, sprite];
            counts[2]++;
        }

        var row = rows[index];
        Assert.Equal(index + 1, row[0]);
        Assert.Equal(row[2..12], new int[] { work.BodyMasterCycles, work.ShieldMasterCycles, y, vy,
            body.State, body.Step, body.Animation.ScriptAddress, body.Animation.Remaining,
            body.Animation.Frame | 128, body.Animation.Flags });
        Assert.Equal(16, row[12]); // CPU control must remain a miss throughout.
        Assert.Equal(visible ? 0x81 : 0, row[13]);
        Assert.Equal(body.ShieldVisible ? 1 : 0, row[14]);
        Assert.Equal(counts[2], row[15]);
        return [work.BodyMasterCycles, work.ShieldMasterCycles];
    }
}

public sealed class X2DiskBoyHopTests
{
    private static X2PlayerDispatchState Player(int x, int y, byte flags = 66, ushort box = 0xA153)
    {
        var p = X2AirborneBusterWorkTests.Load(X2AirborneBusterWorkTests.Initial()).Player;
        return p with { Motion = p.Motion with { XRaw = x << 8, YRaw = y << 8 },
            Flags11 = flags, Descriptor20 = box };
    }

    private static byte Air(ushort x, ushort y) => 0;

    [Theory]
    [InlineData(false, true, 578, 700, 696, 760, 66, 0xA153, 7918, true)]
    [InlineData(true, true, 578, 700, 696, 760, 66, 0xA153, 7950, true)]
    [InlineData(false, false, 578, 700, 696, 760, 66, 0xA153, 3592, true)]
    [InlineData(false, true, 433, 700, 696, 760, 66, 0xA153, 7918, true)]
    [InlineData(false, true, 432, 700, 696, 760, 66, 0xA153, 7370, false)]
    [InlineData(false, true, 578, 607, 696, 760, 66, 0xA153, 7534, false)]
    [InlineData(false, true, 578, 608, 696, 760, 66, 0xA153, 7918, true)]
    [InlineData(false, true, 578, 700, 735, 760, 66, 0xA153, 7972, true)]
    [InlineData(false, true, 578, 700, 734, 760, 66, 0xA153, 8714, true)]
    [InlineData(false, true, 578, 700, 734, 760, 2, 0xA153, 8682, true)]
    [InlineData(true, true, 578, 700, 734, 760, 2, 0xA153, 8714, true)]
    [InlineData(false, true, 578, 700, 734, 760, 2, 0xB045, 8664, true)]
    [InlineData(true, true, 578, 700, 735, 760, 2, 0xB045, 8696, true)]
    [InlineData(false, true, 578, 700, 719, 900, 66, 0xA153, 8714, true)]
    public void PreviousVisibilityControlsBothScansAndTheNewCameraControlsTheQueue(
        bool right, bool prior, ushort cx, ushort cy, int px, int py, byte flags, ushort box, int cost, bool posted)
    {
        var item = X2DiskBoyHopWork.Measure(720, 217083, 71, right, prior, 0, cx, cy,
            Player(px, py, flags, box), [], (_, _) => throw new InvalidOperationException());
        Assert.Equal((cost, 798), (item.BodyMasterCycles, item.ShieldMasterCycles));
        Assert.Equal(posted, item.Sprite.HasValue);
        if (posted)
            Assert.Equal(new X2Cx4SpriteRecord(0x7D, 4, (byte)(right ? 64 : 0), 847) { X = 720 }, item.Sprite);
    }

    [Theory]
    [InlineData(true, 0, 20818)]
    [InlineData(true, 8, 20836)]
    [InlineData(false, 0, 20714)]
    [InlineData(false, 8, 20732)]
    public void PreviousNegativeVelocityStartsThreeTerrainProbes(bool right, byte floor, int cost)
    {
        var probes = new List<(int X, int Y)>();
        var item = X2DiskBoyHopWork.Measure(720, (848 << 8) + 187, -121, right, true, floor, 565, 736,
            Player(693, 832), [], (x, y) => { probes.Add((x, y)); return 0; });
        int foot = floor == 0 ? 870 : 866;
        Assert.Equal([(720, foot), (709, foot), (731, foot)], probes);
        Assert.Equal((cost, 798), (item.BodyMasterCycles, item.ShieldMasterCycles));
    }

    [Fact]
    public void ActualContactsAndRetirementRequireTheirOwnHandlers()
    {
        void Visit(X2PlayerDispatchState player, ushort cameraX, Func<ushort, ushort, byte> read,
            params X2ArmFlightActor[] weapons) =>
            X2DiskBoyHopWork.Measure(720, (848 << 8) + 187, -121, false, true, 0, cameraX, 736, player, weapons, read);

        var clear = Player(690, 832);
        Assert.Throws<NotSupportedException>(() => Visit(clear, 400, Air));
        Assert.Throws<NotSupportedException>(() => Visit(clear, 565, (_, _) => 0x3B));
        // Equality at both radii counts as contact.
        Assert.Throws<NotSupportedException>(() => Visit(Player(734, 821), 565, Air));
        var core = new X2ArmFlightActor(0x10D8, 0, 0, 741 << 8, 816 << 8, 512, 0, 4, 2, 2, 70, 0, true);
        Assert.Throws<NotSupportedException>(() => Visit(clear, 565, Air, core));
        Visit(clear, 565, Air, core with { XRaw = 742 << 8 });
        Assert.Throws<NotSupportedException>(() => Visit(clear, 565, Air, core with { Address = 0xB48 }));
    }
}
