using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2AirborneSearchTests
{
    // Companion to test_x2_disk_boy_guard.py. The owner occupies slot 2.
    [CartridgeFact]
    public void GuardReservesTheEarliestFreeEnemySlotIncludingOneAlreadyVisited()
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x2F * 32768, 32768);
        foreach (var (occupied, slot, clocks) in new[]
        {
            (0, 0, 4038), (1, 1, 4212), (2, 3, 4560), (3, 3, 4560),
            (7, 7, 5256), (14, 14, 6474), (15, -1, 4240)
        })
        {
            ushort mask = (ushort)(((1 << occupied) - 1) | 4);
            var work = X2DiskBoyGuardWork.Initialize(bank, mask, out int child);
            Assert.Equal(slot, child);
            Assert.Equal(clocks, work.HandlerMasterCycles);
            Assert.Null(work.Sprite);
            Assert.Equal(child < 0 ? 0 : 128, work.Animation.FrameFlags);
        }
    }

    [CartridgeFact]
    public void GuardAndShieldUseThePreviousSubmissionAndSeparateReceiverCosts()
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x2F * 32768, 32768);
        foreach (var (x, cameraX, cameraY, first, follow, body, child) in new[]
        {
            (578, 449, 760, 4728, 2916, 6954, 7242),
            (592, 449, 760, 4728, 2916, 6954, 7242),
            (848, 449, 760, 4696, 2916, 7040, 7328),
            (862, 449, 760, 4696, 2916, 7040, 7328),
            (578, 432, 760, 4180, 2368, 2080, 2368),
            (578, 433, 760, 4728, 2916, 6954, 7242),
            (578, 449, 656, 4344, 2532, 2244, 2532),
            (578, 449, 657, 4728, 2916, 6954, 7242)
        })
        {
            var player = new X2PlayerDispatchState { Descriptor20 = 0xA153, Flags11 = 64,
                Motion = new X2PlayerDispatchMotion { XRaw = x << 8, YRaw = 927 << 8 } };
            bool right = x > 720;
            byte flags = (byte)(right ? 64 : 0);
            var owner = X2DiskBoyGuardWork.Initialize(bank, 7, out int index);
            Assert.Equal(3, index);
            var shield = X2DiskBoyGuardWork.InitializeShield(bank);
            Assert.Equal(1966, shield.HandlerMasterCycles);
            Assert.Null(shield.Sprite);
            for (int n = 1; n <= 59; n++)
            {
                byte timer = n == 1 ? (byte)0 : (byte)(61 - n);
                owner = X2DiskBoyGuardWork.Guard(720, 896, right, owner.Sprite.HasValue,
                    (ushort)cameraX, (ushort)cameraY, timer, owner.Animation, bank, player, []);
                shield = X2DiskBoyGuardWork.Follow(720, 896, right, shield.Sprite.HasValue,
                    (ushort)cameraX, (ushort)cameraY, shield.Animation, player, []);
                Assert.Equal(n == 1 ? first : body, owner.HandlerMasterCycles);
                Assert.Equal(n == 1 ? follow : child, shield.HandlerMasterCycles);
                Assert.Equal(142, owner.Animation.FrameFlags);
                Assert.Equal(149, shield.Animation.FrameFlags);
                bool visible = cameraX > 432 && cameraY > 656;
                Assert.Equal<X2Cx4SpriteRecord?>(visible ? new(0x7D, 14, flags, 896) : null, owner.Sprite);
                Assert.Equal<X2Cx4SpriteRecord?>(visible ? new(0x7D, 21, flags, 896) : null, shield.Sprite);
            }
        }
    }
}
