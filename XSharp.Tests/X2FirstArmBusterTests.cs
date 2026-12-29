using System.Buffers.Binary;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2FirstArmBusterTests
{
    private static X2AirborneBusterTask Start(int occupied)
    {
        var ram = new byte[8192];
        for (int i = 0; i < occupied; i++)
            ram[0x10D8 + 64 * i] = 1;
        int slot = 0x10D8 + 64 * occupied;
        ram[slot + 4] = 128;
        ram[slot + 7] = 64;
        BinaryPrimitives.WriteInt16LittleEndian(ram.AsSpan(slot + 26), 376);
        BinaryPrimitives.WriteInt16LittleEndian(ram.AsSpan(slot + 28), -237);
        return new(ram);
    }

    private static X2PlayerDispatchWork PostPlayer(int i, int sign, int slot)
    {
        var player = new X2PlayerDispatchState
        {
            Mode = 0x4E, Substate = 2, Flags11 = (byte)(sign > 0 ? 0x42 : 2),
            Motion = new() { XRaw = (144 + sign * i) * 256 + 13, YRaw = (120 - i) * 256 + 250 },
            Shot = new() { Active35 = 1 },
            Arm = new() { Charged7D = (byte)(i == 0 ? 0 : 1), Stock8F = 2 }
        };
        return new(0, player, 0, null, null, [], ArmRequest: i == 0 ? new X2ArmDispatchRequest(slot) { First = true } : null);
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(-1, 0)]
    [InlineData(1, 8)]
    [InlineData(-1, 3)]
    public void FirstWeaponStepRetainsBothFractionsAndTransfersEverySelectedCell(int sign, int slot)
    {
        var task = Start(slot);
        int[] costs = [1452, 6892, 5082, 2754, 5082, 2824, 6178, 2604, 5992, 2604, 5992, 2604, 6100, 2604, 5992];
        int[] images = [0, 0, 1, 1, 1, 1, 3, 3, 4, 4, 2, 2, 3, 3, 4];
        int[] sizes = [0, 9, 3, 0, 3, 0, 12, 0, 12, 0, 11, 0, 12, 0, 12];
        for (int i = 0; i < costs.Length; i++)
        {
            var queue = new X2GraphicsTransferQueue();
            var work = task.Visit(PostPlayer(i, sign, slot), 0, 0, queue, X2PlayerGraphicsData.Bank05);
            var actor = Assert.Single(work.Weapons.ToArray());
            Assert.Equal(1, work.Player.Arm.Charged7D);
            Assert.Equal(2, work.Player.Arm.Stock8F);
            Assert.Equal(1, work.Player.Shot.Active35);
            Assert.Equal((2 << slot) - 1, task.WeaponMask);
            Assert.Equal(0x10D8 + 64 * slot, actor.Address);
            int offset = 24 + System.Math.Min(i, 5) + 8 * System.Math.Max(i - 6, 0);
            Assert.Equal((144 + sign * offset) * 256 + 128, actor.XRaw);
            Assert.Equal(117 * 256 + 64, actor.YRaw);
            Assert.Equal(i < 6 ? 376 : sign * 2048, actor.VelocityX);
            Assert.Equal(-237, actor.VelocityY);
            Assert.Equal(sign > 0 ? 0x46 : 6, actor.Flags);
            Assert.Equal(images[i], actor.Image);
            Assert.Equal(i == 0 ? 0 : i % 2 == 0 ? 2 : 1, actor.Remaining);
            int extra = i < 6 ? 32 : i == 6 ? 18 : 6;
            Assert.Equal(costs[i] + (sign < 0 ? extra : 0), actor.HandlerMasterCycles);
            Assert.Equal(sizes[i], queue.UsedUnits);
            Assert.Equal(sizes[i] == 0 ? 0 : sizes[i] == 3 ? 1 : 2, queue.Transfers.Length);
            Assert.Equal(i > 0, actor.Submitted);
            Assert.Equal(i > 0 ? 1 : 0, work.PriorityCounts[1]);
            Assert.Empty(work.AfterPlayer.ToArray());
            if (i > 0)
            {
                Assert.Equal(0x9E, actor.Sprite.Group);
                Assert.Equal(actor.Sprite, Assert.Single(work.BeforePlayer.ToArray()));
            }
        }
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void ConfirmedDepletionKeepsTheSlotAndResumesBeforeTheNextMotion(int sign)
    {
        var free = Start(0);
        var live = Start(0);
        for (int i = 0; i < 15; i++)
        {
            var a = free.Visit(PostPlayer(i, sign, 0), 0, 0, new(), X2PlayerGraphicsData.Bank05);
            var b = live.Visit(PostPlayer(i, sign, 0), 0, 0, new(), X2PlayerGraphicsData.Bank05);
            var baseline = a.Weapons[0];
            var after = b.Weapons[0];
            Assert.Equal(baseline with
            {
                HandlerMasterCycles = baseline.HandlerMasterCycles + (i > 1 ? 76 : 0)
            }, after);
            Assert.Equal(i != 0, after.PrimaryHitbox.HasValue);
            Assert.False(live.ConfirmPrimaryDepletion(new(0, 0, 2, 2)));
            if (after.PrimaryHitbox is not { } hitbox) continue;
            Assert.Equal(i >= 6 ? 48 : 26, hitbox.Width.Floor());
            Assert.Equal(i >= 6 ? 36 : 18, hitbox.Height.Floor());
            Assert.True(live.ConfirmPrimaryDepletion(hitbox));
            Assert.True(live.ConfirmPrimaryDepletion(hitbox));
            Assert.Equal(1, live.WeaponMask);
        }
    }

    [Theory]
    [InlineData(1, 1, 6892, 9)]
    [InlineData(-1, 5, 2856, 0)]
    [InlineData(1, 6, 6178, 12)]
    [InlineData(-1, 7, 2610, 0)]
    [InlineData(1, 10, 5992, 11)]
    [InlineData(-1, 12, 6106, 12)]
    public void CameraExitKeepsQueuedTilesUntilTheSeparateRetirementVisit(int sign, int last, int cost, int units)
    {
        foreach (bool horizontal in new[] { false, true })
        {
            var task = Start(0);
            var bank = X2PlayerGraphicsData.Bank05;
            for (int i = 0; i < last; i++) task.Visit(PostPlayer(i, sign, 0), 0, 0, new(), bank);
            var queue = new X2GraphicsTransferQueue();
            var work = task.Visit(PostPlayer(last, sign, 0), horizontal ? (ushort)500 : (ushort)0,
                horizontal ? (ushort)0 : (ushort)500, queue, bank);
            Assert.Equal(cost - (horizontal ? 432 : 268), work.WeaponHandlers[0]);
            Assert.Equal(units, queue.UsedUnits);
            Assert.False(work.Weapons[0].Submitted);
            Assert.Equal(1, work.Player.Arm.Charged7D);
            Assert.Equal(1, task.WeaponMask);
            var release = task.Visit(PostPlayer(last + 1, sign, 0), 0, 0, new(), bank);
            Assert.Equal(752, release.WeaponHandlers[0]);
            Assert.False(release.Weapons[0].Submitted);
            Assert.Equal(0, release.Player.Arm.Charged7D);
            Assert.Equal(0, release.Player.Shot.Active35);
            Assert.Equal(0, task.WeaponMask);
        }
    }
}
