using System.Security.Cryptography;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2DiskBoyThrowTests
{
    private sealed class WithStageAttribute : TheoryAttribute
    {
        public WithStageAttribute()
        {
            if (!BootstrapGraphicsSource.Available)
                Skip = "Set XSHARP_TEST_ROM_X2 to the X2 image.";
        }
    }

    private static X2PlayerDispatchState Player(int x, int y) =>
        new(new(x << 8, y << 8, 0, 0, 0, 0, 0), default, default, 0, 0, 0, 0xA153, 0x40, 0, 0);

    [WithStage]
    [InlineData(1, 5112, 5080, 9866, 9920)]
    [InlineData(2, 5204, 5172, 9958, 10012)]
    [InlineData(3, 5194, 5162, 9948, 10002)]
    public void SelectionCanFollowTheLastGuardTick(byte band, int left, int right, int lateLeft, int lateRight)
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x2F * 32768, 32768);
        foreach (bool facing in new[] { false, true })
        {
            var player = Player(facing ? 847 : 593, 927);
            var fresh = X2DiskBoyGuardWork.StartThrow(720, 896, facing, false, 449, 760, 0, band, bank, player, []);
            var expired = X2DiskBoyGuardWork.StartThrow(720, 896, facing, true, 449, 760, 1, band, bank, player, []);
            Assert.Equal(facing ? right : left, fresh.HandlerMasterCycles);
            Assert.Equal(facing ? lateRight : lateLeft, expired.HandlerMasterCycles);
            Assert.Equal(fresh.Animation, expired.Animation);
            Assert.Equal(11, expired.Sprite!.Value.Frame);
        }
    }

    [WithStage]
    [InlineData(0, 9432, 0)]
    [InlineData(1, 9606, 1)]
    [InlineData(0x7F, 10650, 7)]
    [InlineData(0xFF, 10224, null)]
    public void TheThrowMarkerStillPostsACueInAFullPool(byte occupancy, int clocks, int? expected)
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x2F * 32768, 32768);
        var player = Player(593, 927);
        var result = X2DiskBoyGuardWork.StartThrow(720, 896, false, true, 449, 760, 1, 3, bank, player, []);
        for (int step = 1; step <= 27; step++)
        {
            result = X2DiskBoyGuardWork.Throw(720, 896, false, true, 449, 760, result.Animation,
                bank, player, [], occupancy, out int? slot);
            Assert.Equal(step == 27 ? expected : null, slot);
        }
        Assert.Equal(1, result.Animation.Flags);
        Assert.Equal(clocks, result.HandlerMasterCycles);
    }

    [Theory]
    [InlineData(0, 0, 1286)]
    [InlineData(0, -64, 1286)]
    [InlineData(0, 64, 1416)]
    [InlineData(-64, 0, 1638)]
    [InlineData(64, 0, 1508)]
    [InlineData(16, -64, 1526)]
    [InlineData(32, -64, 1766)]
    [InlineData(48, -64, 2006)]
    [InlineData(64, -64, 2154)]
    [InlineData(64, 64, 2284)]
    [InlineData(-64, -64, 2284)]
    [InlineData(-64, 64, 2414)]
    public void AimCountsSignsSwapsAndAllFourIterations(int dx, int dy, int clocks)
    {
        Assert.Equal(clocks, X2DiskBoyProjectileWork.Aim(720, 896, (ushort)(720 + dx), (ushort)(896 + dy)));
    }

    [WithStage]
    [InlineData(593, "C01C542C77810C1E9BD4881825AFD587C478CF445D85A544A5AE88A1B4F407DF")]
    [InlineData(847, "362B0E0B1175FBC5E542EC7672BDA5897AA4D268E9298D9A65069FD2285FE8F4")]
    public void BothFlightsMatchTheCpuThroughBrakingAimBlinksAndExpiration(int x, string expected)
    {
        using var buffer = new MemoryStream();
        using var writer = new BinaryWriter(buffer);
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x2F * 32768, 32768);
        var player = Player(x, 800);
        bool right = x > 720;
        var disk = new DiskBoyProjectileMotion((720, 896), right ? Direction.RIGHT : Direction.LEFT);
        X2DiskBoyProjectileWork work = default;
        byte? prior = null;
        for (byte n = 1; n <= 101; n++)
        {
            ushort camera = prior.HasValue ? (ushort)(disk.Origin.X.Floor() - 124) : (ushort)610;
            if (prior.HasValue) disk.Advance((x, 800));
            work = X2DiskBoyProjectileWork.Measure((ushort)disk.Origin.X.Floor(), (ushort)disk.Origin.Y.Floor(),
                right, camera, 760, prior, disk.State, disk.Lifetime, (short)(disk.Velocity.X.RawValue >> 8),
                (short)-(disk.Velocity.Y.RawValue >> 8), n, work, player, bank);
            writer.Write(checked((ushort)work.HandlerMasterCycles));
            Record(writer, disk, work);
            prior = disk.State;
        }
        Assert.True(disk.Finished);
        Assert.Equal(101 * 24, buffer.Length);
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(buffer.ToArray())));
    }

    // Same fields and byte order as FLIGHT in test_x2_disk_boy_throw.py.
    internal static void Record(BinaryWriter writer, DiskBoyProjectileMotion disk, X2DiskBoyProjectileWork work)
    {
        writer.Write(!disk.Finished);
        writer.Write(disk.Finished ? (byte)0 : disk.State);
        writer.Write((byte)(disk.Origin.X.RawValue >> 8));
        writer.Write((ushort)disk.Origin.X.Floor());
        writer.Write((byte)(disk.Origin.Y.RawValue >> 8));
        writer.Write((ushort)disk.Origin.Y.Floor());
        writer.Write((byte)((work.Sprite.HasValue ? 128 : 0) | (work.Receiver ? 1 : 0)));
        writer.Write(disk.Finished ? (byte)0 : work.Animation.Flags);
        writer.Write(work.Animation.Remaining);
        writer.Write(work.Animation.ScriptAddress);
        writer.Write(work.Animation.FrameFlags);
        writer.Write((short)(disk.Velocity.X.RawValue >> 8));
        writer.Write((short)-(disk.Velocity.Y.RawValue >> 8));
        writer.Write(disk.Gravity);
        writer.Write(disk.Brake);
        writer.Write(disk.Wait);
        writer.Write(disk.Lifetime);
    }
}
