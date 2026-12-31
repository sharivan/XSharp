using System.Security.Cryptography;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2AirborneSearchTests
{
    // $08:B6E7. The earlier checks do not charge an allocation scan.
    // The weapon-wide count and the energy checks come after it.
    [CartridgeFact]
    public void CrystalRequestsRespectAllThreeCountersAndTheHalfCostUpgrade()
    {
        byte[] image = BootstrapGraphicsSource.ReadImage();
        X2CrystalEmission Emit(ushort energy = 0x5C00, byte equipment = 0x6B,
            ushort used = 0, byte active = 0, byte total = 0, byte pending = 0, byte trigger = 0, byte gate = 0) =>
            X2CrystalEmission.TryEmit(image.AsSpan(6 * 32768, 32768), energy, equipment, used,
                active, total, pending, trigger, gate);

        Assert.Equal(new X2CrystalEmission(254, 0x5C00), Emit(active: 1));
        Assert.Equal(new X2CrystalEmission(302, 0x5C00, 1), Emit(pending: 1));
        Assert.Equal(new X2CrystalEmission(410, 0x5C00), Emit(trigger: 4));
        Assert.Equal(new X2CrystalEmission(2244, 0x5C00), Emit(used: 0x1FF));
        Assert.Equal(new X2CrystalEmission(1038, 0x5C00), Emit(total: 3));
        Assert.Equal(new X2CrystalEmission(1824, 0x4000), Emit(0x4000));
        Assert.Equal(new X2CrystalEmission(1824, 0x40FF), Emit(0x40FF));
        Assert.Equal(new X2CrystalEmission(3618, 0xDB00, 8), Emit(gate: 1));
        Assert.Equal(new X2CrystalEmission(5920, 0xC000, 8, 0), Emit(0x4100));
        Assert.Equal(new X2CrystalEmission(5920, 0xDB00, 8, 0), Emit(total: 2));
        Assert.Equal(new X2CrystalEmission(5976, 0xDB80, 8, 0), Emit(equipment: 0x6F));
        Assert.Equal(new X2CrystalEmission(6094, 0xDB00, 8, 1), Emit(used: 1));
        Assert.Equal(new X2CrystalEmission(7312, 0xDB00, 8, 8), Emit(used: 255));
        Assert.Throws<ArgumentException>(() => Emit(used: 512));
    }

    private static X2ArmFlightActor Crystal(int x, int y, bool right = true) =>
        new X2ArmFlightActor(0x10D8, 0, 0, x << 8, y << 8, 0x340, 0, 0, 16, 3,
            right ? (byte)0x66 : (byte)0x26, 0, true) { Group = 0x10 };

    [Fact]
    public void TheCrystalScanTestsBothMirrorsAndTheInclusiveReceiverEdges()
    {
        // Same 512 independent $08:D79A calls as test_x2_burner_selection.py.
        using var data = new BinaryWriter(new MemoryStream());
        static int[] Offsets(int radius) => [0, radius, -radius, radius + 1, -radius - 1,
            radius + 8, -radius - 8, radius + 9];

        foreach (bool shield in new[] { true, false })
        foreach (bool owner in new[] { false, true })
        foreach (bool right in new[] { false, true })
        {
            int offset = shield ? -15 : -1, height = shield ? 13 : 16, width = shield ? 5 : 9;
            var target = new X2ContactBox(720, 896, offset, shield ? 1 : 2, width, height, owner);
            int x = 720 + (owner ? -offset : offset), y = shield ? 897 : 898;
            foreach (int dx in Offsets(width))
            foreach (int dy in Offsets(height))
            {
                int cost = target.CrystalScan(true, Crystal(x - dx, y - dy, right), shield ? (ushort)658 : (ushort)696,
                    shield ? (byte)1 : (byte)16, out bool hit);
                Assert.Equal(System.Math.Abs(dx) <= width + 8 && System.Math.Abs(dy) <= height + 8, hit);
                data.Write(cost);
                data.Write(hit);
            }
        }
        Assert.Equal("270C267C4A1E02C4A9726B9C657F98A025E02417F77DEA3506724F81DD5BDFA3",
            Convert.ToHexString(SHA256.HashData(((MemoryStream)data.BaseStream).ToArray())));
    }

    [Fact]
    public void TheReceiverMaskAndDepletionGatePrecedeThePositionedWordRequest()
    {
        var target = new X2ContactBox(720, 896, -1, 2, 9, 16, false);
        var shot = Crystal(725, 908);
        Assert.Equal(264, target.CrystalScan(false, shot, 696, 128, out _));
        Assert.Equal(356, target.CrystalScan(false, shot, 696, 16, out _));
        Assert.Equal(2186, target.CrystalScan(true, shot with { Released = true }, 696, 16, out _));
        Assert.Equal(2240, target.CrystalScan(true, shot with { InhibitContact = true }, 696, 16, out _));
        Assert.Equal(9504, target.CrystalScan(true, shot, 696, 129, out _));
        Assert.Equal(10528, target.CrystalScan(true, shot with { Submitted = false }, 696, 16, out _));
        Assert.Equal(10546, target.CrystalScan(true, shot, 0, 16, out _));
    }

    private sealed class DryFloor : IX2CrystalHunterTerrain
    {
        public X2CrystalContact Probe(XSharp.Math.Fixed.Geometry.Vector origin) => new(origin, 4);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(65)]
    [InlineData(106)]
    public void HiddenSettledCrystalAdvancesThroughTheLastDispatchBeforeRetirement(int updates)
    {
        var floor = new DryFloor();
        var visible = new X2CrystalHunterControl();
        var hidden = new X2CrystalHunterControl();
        foreach (var shot in new[] { visible, hidden })
        {
            shot.Begin((100, 100), true);
            shot.Capture((100, 100));
            for (int i = 0; i < 50 && shot.Phase == CrystalHunterPhase.Capture; i++) shot.Step(floor, 0, 0);
            Assert.Equal(CrystalHunterPhase.Settled, shot.Phase);
            for (int i = 0; i < updates; i++) shot.Step(floor, 0, 0);
        }

        visible.Step(floor, 0, 0);
        hidden.Step(floor, 1000, 0);
        Assert.Equal(visible.Snapshot with { Visible = false }, hidden.Snapshot);
        visible.Step(floor, 0, 0);
        hidden.Step(floor, 0, 0);
        var retired = visible.Snapshot with { Phase = CrystalHunterPhase.Retired, Alive = false, Visible = false };
        Assert.Equal(retired, hidden.Snapshot);
        Assert.Null(hidden.SoundRequested);
        hidden.Step(floor, 0, 0);
        Assert.Equal(retired, hidden.Snapshot);
    }

    [Fact]
    public void AnOffscreenCrystalInFlightSkipsMovementAndAnimationOnRelease()
    {
        var floor = new DryFloor();
        var shot = new X2CrystalHunterControl();
        shot.Begin((100, 100), true);
        shot.Step(floor, 1000, 0);
        var prior = shot.Snapshot;
        Assert.False(prior.Visible);
        shot.Step(floor, 0, 0);
        Assert.Equal(prior with { Phase = CrystalHunterPhase.Retired, Alive = false }, shot.Snapshot);
    }

    [Fact]
    public void CrystalFormationTestsTheCenterAndBothTileBoundaries()
    {
        static byte Map(ushort x, ushort y) => y >= 912 ? (byte)0x33 : (byte)0;
        foreach (var (y, expected) in new[] { (886, 886), (887, 890), (898, 890), (902, 890), (903, 906) })
        foreach (bool right in new[] { false, true })
        {
            var work = X2LatePlayerWorkPlanner.CrystalFloor(720, (ushort)y, right, Map);
            bool hit = y != 886;
            Assert.Equal(expected, work.Y);
            Assert.Equal(hit ? 4 : 0, work.Contacts2B!.Value);
            Assert.Equal(hit ? (right ? 5752 : 5728) : (right ? 12772 : 12700), work.IntrinsicMasterCycles);
        }
    }

    [Fact]
    public void CrystalSupportChecksBothStancesOnEitherSideOfTheInclusiveEdge()
    {
        // Compare the 336 complete $10D8 visits in test_x2_burner_selection.py.
        using var data = new BinaryWriter(new MemoryStream());
        foreach (ushort descriptor in new ushort[] { 0xA153, 0xB045 })
        foreach (bool owner in new[] { false, true })
        foreach (byte facing in new byte[] { 34, 98 })
        foreach (int dx in new[] { -23, -22, -1, 0, 1, 22, 23 })
        foreach (int dy in new[] { -35, -34, -33, -32, -31, -28 })
        {
            var player = default(X2PlayerDispatchState) with
            {
                Motion = default(X2PlayerDispatchMotion) with
                {
                    XRaw = (720 + dx) * 256 + 16, YRaw = (890 + dy) * 256 + 99
                },
                Descriptor20 = descriptor, Flags11 = facing
            };
            int cost = X2CrystalHunterTask.Support(720, 890, owner, ref player, out byte actor);
            Assert.Equal(99, player.Motion.YRaw & 255);
            data.Write(cost);
            data.Write(player.Contact2C);
            data.Write(actor);
            data.Write((ushort)(player.Motion.XRaw >> 8));
            data.Write((ushort)(player.Motion.YRaw >> 8));
        }
        Assert.Equal("DD137056DAB8C2C0313E8641D91333A0FF8923F60CEEA4C98435D9C3FEB89A3A",
            Convert.ToHexString(SHA256.HashData(((MemoryStream)data.BaseStream).ToArray())));
    }

    [Fact]
    public void ImpactSparkUsesTheFirstVacancyAndAdvancesOnBothBoundaryVisits()
    {
        foreach (int count in new[] { 0, 1, 2, 3, 10, 39 })
        {
            var spark = X2ImpactSparkTask.Allocate((1UL << count) - 1, 701, 907, out int cost);
            Assert.NotNull(spark);
            Assert.Equal(count, spark.Slot);
            Assert.Equal(1412 + count * 174, cost);
            int[] clocks = [2966, 1328, 1328, 1328, 1902, 1328, 1980];
            byte[] frames = [0, 0, 0, 0, 1, 1, 2];
            for (int i = 0; i < clocks.Length; i++)
            {
                Assert.Equal(clocks[i], spark.Visit(600, 800));
                Assert.Equal(new X2Cx4SpriteRecord(0x17, frames[i], 0x24, 907) { X = 701 }.InSmallSlot(count),
                    spark.Sprite);
                Assert.False(spark.Released);
            }
            Assert.Equal(740, spark.Visit(600, 800));
            Assert.True(spark.Released);
            Assert.Null(spark.Sprite);
            Assert.Throws<InvalidOperationException>(() => spark.Visit(600, 800));
        }
        Assert.Null(X2ImpactSparkTask.Allocate((1UL << 40) - 1, 701, 907, out int exhausted));
        Assert.Equal(7910, exhausted);
        var edge = X2ImpactSparkTask.Allocate(0, 701, 907, out _)!;
        Assert.Equal(2966, edge.Visit(733, 923));
        Assert.Equal(770, edge.Visit(734, 923));
        Assert.Null(edge.Sprite);
        Assert.Equal(934, edge.Visit(733, 924));
        Assert.Equal(1156, edge.Visit(733, 923, full: true));
        Assert.Null(edge.Sprite);
    }
}
