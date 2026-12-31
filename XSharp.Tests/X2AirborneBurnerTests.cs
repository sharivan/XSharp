using System.Security.Cryptography;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2AirborneBurnerTests
{
    private sealed class BurnerAttribute : TheoryAttribute
    {
        public BurnerAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to supply the X2 weapon transfer bank.";
        }
    }

    // test_x2_airborne_burner_work executes $08:9428 and $00:CEAB..CECA.
    // Include each dispatch, every weapon scan, frame flags and DMA descriptors.
    [Burner]
    [InlineData(true, 1, 8, "92936E48DF2D874E688CC6B142E3DBBA0D054874C3174845936758212865DFB8")]
    [InlineData(true, 2, 10, "4F5C88F1719EA3FD66736A82BABBCD7F2B9479AB027F12131BCF6F7C7E50BD42")]
    [InlineData(false, 1, 8, "6A376A488102913D6BD873D694703EBFABECA6010E685E200FC8FC79764E0EBA")]
    [InlineData(false, 2, 10, "A173AF7A4DEEE9952E2D20E1F4F621A1754301A89DFFC9105C9A4DB5A6B9EF9A")]
    public void AirborneBurnerFollowsItsOwnerThroughTheFinalScan(bool right, byte timer, byte phase,
        string expected)
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var charge = new XSharp.Engine.Players.X2BusterChargeControl();
        byte stock = (byte)(phase == 8 ? 1 : 2);
        charge.Restore(new((byte)(phase == 8 ? 150 : 201), phase, 1, timer, 6, stock, stock));
        var player = new X2PlayerDispatchState(
            new(0x018C9C, 0x03390F, (short)(right ? 885 : -885), 19, 885, -0x580, 64),
            new(2, 17, 0, 0, 31, 0, 3), new(3, 0x82, 0x99, 0xA51D), 25, 6, 2,
            0xA153, (byte)(right ? 0x62 : 0x22), 0, 0, DashBoost55: 16, AirDashEquipped: true)
        {
            HelmetEquipped = true,
            Arm = new() { TriggerA5 = 1 }
        };
        var task = new X2AirborneBurnerTask(new(0x10D8, 73, 181));
        X2ArmFlightActor? previous = null;
        var queue = new X2GraphicsTransferQueue();
        using var results = new MemoryStream();
        using var writer = new BinaryWriter(results);
        static byte Free(ushort x, ushort y) => 0;
        for (int n = 0; n < 27; n++)
        {
            ushort held = (ushort)((right ? 0x100 : 0x200) | (n < 3 ? 0x8080 : 0));
            var input = new X2PlayerDispatchInput(held, 0, (byte)n, 1);
            var work = !task.Active
                ? X2PlayerDispatchWorkPlanner.ReleaseAirborneBurner(player, input, Free, charge, queue, task)
                : X2PlayerDispatchWorkPlanner.MeasureAirborneBurner(player, input, Free, task.Dash);
            if (task.Active)
                queue.Append(work.Transfers);
            player = task.Visit(work.Player, queue, image.AsSpan(5 * 32768, 32768));
            Assert.Equal(n == 4 ? 1 : (int?)null, work.SparkSlot);
            Assert.Equal(n is 0 or 1, task.Audio.Pending);
            Assert.Equal(n < 25, task.Sprite.HasValue);
            Assert.Equal(n < 26, task.Active);
            Assert.Equal(task.Active, task.Carrier.HasValue);
            if (task.Carrier is { } flame)
            {
                Assert.Equal(0x10D8, flame.Address);
                Assert.Equal(73, flame.XRaw & 255);
                Assert.Equal(181, flame.YRaw & 255);
                Assert.Equal(!task.CanDamage, flame.InhibitContact);
                Assert.Equal(n < 25, flame.Submitted);
                Assert.Equal(n == 25 ? previous!.Value.XRaw >> 8 : player.Motion.XRaw >> 8, flame.XRaw >> 8);
                Assert.Equal(player.Motion.YRaw >> 8, flame.YRaw >> 8);
                previous = flame;
            }
            Assert.Equal(n is >= 1 and <= 25 ? 128 : 0, player.DamageGate8A);
            Assert.Equal(n < 25 && n % 2 == 0, task.CanDamage);
            Assert.Equal(n == 0 ? 6 : n == 26 ? 8 : n == 25 ? 0x56 : 0x5E, player.Mode);
            Assert.Equal(n == 0 ? 0xA51D : n == 26 ? 0xA622 : n == 1 ? 0xA614 :
                n == 2 ? 0xA617 : n == 3 ? 0xA61A : 0xA61D, player.Animation.ScriptAddress);
            Assert.Equal(0x018C9C + (right ? 1 : -1) * (885 + System.Math.Min(n, 25) * 0x475),
                player.Motion.XRaw);
            Assert.Equal(0x03393C, player.Motion.YRaw);
            writer.Write(work.IntrinsicMasterCycles);
            writer.Write(task.HandlerMasterCycles);
            writer.Write(player.Motion.XRaw);
            writer.Write(player.Motion.YRaw);
            writer.Write(player.Motion.VelocityX);
            writer.Write(player.Motion.VelocityY);
            writer.Write(player.Motion.AirSpeed);
            writer.Write(player.Descriptor20);
            writer.Write(player.Animation.ScriptAddress);
            writer.Write(player.Mode);
            writer.Write(player.Substate);
            writer.Write(player.Animation.Remaining);
            writer.Write(player.Animation.Flags);
            writer.Write(player.Animation.FrameFlags);
            writer.Write(player.CachedFrame);
            writer.Write(player.Timers.DashTime);
            writer.Write(player.Arm.Charged7D);
            writer.Write(player.Shot.Active35);
            var state = charge.Snapshot;
            writer.Write(state.Counter);
            writer.Write(state.Phase);
            writer.Write(state.PaletteIndex);
            writer.Write(state.FirstStored);
            writer.Write(state.SecondStored);
            writer.Write(task.Sprite?.Frame ?? byte.MaxValue);
            writer.Write(task.CanDamage);
            writer.Write(queue.PalettePending);
            writer.Write(queue.PlayerPaletteRequests);
            writer.Write(queue.UsedUnits);
            writer.Write((byte)(queue.Transfers.Length * 8));
            foreach (var transfer in queue.Transfers)
            {
                writer.Write(transfer.VramIncrement);
                writer.Write(transfer.DestinationWord);
                writer.Write(transfer.ByteCount);
                writer.Write((ushort)transfer.SourceAddress);
                writer.Write((byte)(transfer.SourceAddress >> 16));
            }
            queue.Acknowledge();
        }
        Assert.False(task.Active);
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(results.ToArray())));
    }

    [Theory]
    [InlineData(0x10D8, 30094)]
    [InlineData(0x1118, 30268)]
    [InlineData(0x1158, 30442)]
    [InlineData(0x1198, 30616)]
    [InlineData(0x11D8, 30790)]
    [InlineData(0x1218, 30964)]
    [InlineData(0x1258, 31138)]
    [InlineData(0x1298, 31312)]
    [InlineData(0x12D8, 31486)]
    public void AirborneReleaseAccountsForEachOccupiedWeaponSlot(ushort address, int expected)
    {
        var charge = new XSharp.Engine.Players.X2BusterChargeControl();
        charge.Restore(new(150, 8, 1, 1, 6, 1, 1));
        var player = new X2PlayerDispatchState(
            new(0x018C9C, 0x03390F, 885, 19, 885, -0x580, 64),
            new(2, 17, 0, 0, 31, 0, 3), new(3, 0x82, 0x99, 0xA51D), 25, 6, 2,
            0xA153, 0x62, 0, 0, DashBoost55: 16, AirDashEquipped: true)
        {
            HelmetEquipped = true,
            Arm = new() { TriggerA5 = 1 }
        };
        var task = new X2AirborneBurnerTask(new(address, 0, 0));
        var input = new X2PlayerDispatchInput(0x8180, 0, 0, 1);
        var work = X2PlayerDispatchWorkPlanner.ReleaseAirborneBurner(player, input, (_, _) => 0,
            charge, new X2GraphicsTransferQueue(), task);
        Assert.Equal(expected, work.IntrinsicMasterCycles);
    }

    [Theory]
    [InlineData(699, true, 4604)]
    [InlineData(625, false, 4518)]
    [InlineData(677, true, 5328)]
    [InlineData(666, false, 5296)]
    public void BurnerSkipsDisabledContactsBeforeCheckingEitherAxis(int x, bool right, int cost)
    {
        var body = new X2ContactBox(662, 866, 0, 0, 5, 16, false);
        var flame = new X2ArmFlightActor(0x10D8, 0, 0, x << 8, 799 << 8, 0, 0, 0, 1, 1,
            (byte)(right ? 0x66 : 0x26), 0, true) { Group = 0x26 };
        Assert.Equal(cost, body.WeaponScan(true, [flame], out _));
        Assert.Equal(2240, body.WeaponScan(true, [flame with { InhibitContact = true }], out _));
        Assert.Equal(2240, body.WeaponScan(true,
            [flame with { InhibitContact = true, Submitted = false }], out _));
        Assert.Equal(356, body.WeaponScan(false, [flame], out _));
        Assert.Throws<NotSupportedException>(() =>
            body.WeaponScan(true, [flame with { XRaw = 662 << 8, YRaw = 862 << 8 }], out _));
    }

    [Theory]
    [InlineData(0, 2796)]
    [InlineData(1, 414)]
    [InlineData(128, 414)]
    [InlineData(255, 414)]
    public void ReceiverChecksThePlayerDamageGateBeforeContact(byte flag, int expected)
    {
        var body = new X2ContactBox(373, 872, 0, 0, 5, 16, false);
        var player = new X2PlayerDispatchState
        {
            Motion = new() { XRaw = 420 << 8, YRaw = 823 << 8 },
            Flags11 = 0x62, Descriptor20 = 0xB045, DamageGate8A = flag
        };
        Assert.Equal(264, body.PlayerMiss(false, player));
        Assert.Equal(expected, body.PlayerMiss(true, player));
    }
}
