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
                Assert.Equal<X2Cx4SpriteRecord?>(visible ? new(0x7D, 14, flags, 896) { X = 720 } : null, owner.Sprite);
                Assert.Equal<X2Cx4SpriteRecord?>(visible ? new(0x7D, 21, flags, 896) { X = 720 } : null, shield.Sprite);
            }
        }
    }

    [CartridgeFact]
    public void SelectingAHopUsesTheChooserBeforeGravityAndHidesTheShield()
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x2F * 32768, 32768);
        foreach (var (band, freshLeft, freshRight, waitingLeft, waitingRight) in new[]
        {
            (1, 5364, 5332, 10118, 10172),
            (2, 5456, 5424, 10210, 10264),
            (3, 5424, 5392, 10178, 10232)
        })
        foreach (bool waiting in new[] { false, true })
        foreach (bool right in new[] { false, true })
        {
            var player = new X2PlayerDispatchState { Descriptor20 = 0xA153, Flags11 = 64,
                Motion = new X2PlayerDispatchMotion { XRaw = (right ? 847 : 593) << 8, YRaw = 927 << 8 } };
            var work = X2DiskBoyGuardWork.StartHop(720, 896, right, waiting, 449, 760,
                (byte)(waiting ? 1 : 0), (byte)band, bank, player, []);
            int expected = waiting ? (right ? waitingRight : waitingLeft) : (right ? freshRight : freshLeft);
            Assert.Equal(expected, work.HandlerMasterCycles);
            Assert.Equal(132, work.Animation.FrameFlags);
            Assert.Equal<X2Cx4SpriteRecord?>(new(0x7D, 4, (byte)(right ? 64 : 0), 896) { X = 720 }, work.Sprite);
            Assert.Equal(798, X2DiskBoyHopWork.HiddenShieldMasterCycles);
        }
    }

    [CartridgeFact]
    public void HopSelectionCannotReplaceAnOngoingWaitOrFarAction()
    {
        var image = BootstrapGraphicsSource.ReadImage();
        void Measure(int dx, byte timer, byte band)
        {
            var player = new X2PlayerDispatchState { Motion = new() { XRaw = (720 + dx) << 8 } };
            X2DiskBoyGuardWork.StartHop(720, 896, false, false, 449, 760, timer, band,
                image.AsSpan(0x2F * 32768, 32768), player, []);
        }
        Assert.Throws<NotSupportedException>(() => Measure(-128, 0, 1));
        Assert.Throws<NotSupportedException>(() => Measure(128, 1, 2));
        Assert.Throws<NotSupportedException>(() => Measure(1, 2, 2));
        Assert.Throws<NotSupportedException>(() => Measure(1, 0, 0));
        Assert.Throws<NotSupportedException>(() => Measure(1, 1, 4));
    }

    [CartridgeFact]
    public void LandingCueDependsOnDistanceAndRecoveryKeepsTheShieldHidden()
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x2F * 32768, 32768);
        foreach (var (right, dx, visible, cy, landing, recovery) in new[]
        {
            (false, -255, true, 700, 15906, 7242), (false, -254, true, 700, 15866, 7242),
            (false, -1, true, 700, 16590, 7966), (false, 0, true, 700, 16572, 7966),
            (true, 0, true, 700, 16574, 7944), (true, 253, true, 700, 15850, 7220),
            (true, 254, true, 700, 15868, 7220), (false, 1, false, 700, 11468, 7912),
            (true, 1, true, 653, 16190, 2478)
        })
        {
            var player = new X2PlayerDispatchState { Descriptor20 = 0xB045, Flags11 = 66,
                Motion = new X2PlayerDispatchMotion { XRaw = (720 - dx) << 8, YRaw = 790 << 8 } };
            const int afterGravity = (885 << 8) + 160 + 1145;
            var item = X2DiskBoyHopWork.Land(720, afterGravity, -1145, right, visible, 0, 578, (ushort)cy,
                player, [], (x, y) =>
                {
                    Assert.Equal((720, 912), ((int)x, (int)y));
                    return 0x3B;
                }, bank, out ushort floorY);
            Assert.Equal(893, floorY);
            for (int age = 0; age < 16; age++)
            {
                if (age > 0)
                    item = X2DiskBoyHopWork.Recover(720, floorY, right, item.Sprite.HasValue, 578, (ushort)cy,
                        player, [], item.Animation, bank);
                Assert.Equal(age == 0 ? landing : recovery + (age == 4 ? 574 : 0), item.HandlerMasterCycles);
                Assert.Equal(798, X2DiskBoyHopWork.HiddenShieldMasterCycles);
                Assert.Equal(age < 4 ? 0xF2FE : 0xF301, item.Animation.ScriptAddress);
                Assert.Equal((age < 4 ? 4 : 16) - age, item.Animation.Remaining);
                Assert.Equal(age < 4 ? 128 : 129, item.Animation.FrameFlags);
                Assert.Equal(cy == 700, item.Sprite.HasValue);
                if (item.Sprite.HasValue)
                    Assert.Equal(new X2Cx4SpriteRecord(0x7D, (byte)(age < 4 ? 0 : 1), (byte)(right ? 64 : 0), floorY) { X = 720 },
                        item.Sprite.Value);
            }
        }
    }

    [CartridgeFact]
    public void LastRecoveryVisitRaisesTheShieldAndStartsTheGuardCountdown()
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x2F * 32768, 32768);
        foreach (var (right, dx, cy, retained, resume, steady, firstShield, follow) in new[]
        {
            (false, -30, 700, false, 9706, 7008, 2916, 7296), (true, 30, 700, false, 9684, 6986, 2916, 7274),
            (false, -1, 700, false, 10430, 7732, 2916, 7296), (true, 0, 700, false, 10408, 7710, 2916, 7274),
            (true, 1, 653, false, 4942, 2244, 2532, 2532), (true, 1, 654, false, 10408, 7710, 2916, 7274),
            (false, -30, 700, true, 9706, 7008, 7296, 7296), (true, 1, 653, true, 4942, 2244, 6890, 2532)
        })
        {
            var player = new X2PlayerDispatchState { Descriptor20 = 0xB045, Flags11 = 66,
                Motion = new X2PlayerDispatchMotion { XRaw = (720 - dx) << 8, YRaw = 790 << 8 } };
            var shield = X2DiskBoyGuardWork.InitializeShield(bank);
            var body = X2DiskBoyHopWork.Recover(720, 893, right, cy >= 654, 578, (ushort)cy,
                player, [], new(1, 0, 129, 0xF301), bank);
            for (int age = 0; age < 2; age++)
            {
                if (age != 0)
                    body = X2DiskBoyGuardWork.Guard(720, 893, right, body.Sprite.HasValue, 578, (ushort)cy,
                        59, body.Animation, bank, player, []);
                shield = X2DiskBoyGuardWork.Follow(720, 893, right, age == 0 ? retained : shield.Sprite.HasValue,
                    578, (ushort)cy, shield.Animation, player, []);
                Assert.Equal(age == 0 ? resume : steady, body.HandlerMasterCycles);
                Assert.Equal(age == 0 ? firstShield : follow, shield.HandlerMasterCycles);
                Assert.Equal(new X2PlayerAnimationState(127, 128, 142, 0xF346), body.Animation);
                Assert.Equal(0xF34B, shield.Animation.ScriptAddress);
                Assert.Equal(cy >= 654, body.Sprite.HasValue);
                Assert.Equal(cy >= 654, shield.Sprite.HasValue);
                if (shield.Sprite.HasValue)
                    Assert.Equal(new X2Cx4SpriteRecord(0x7D, 21, (byte)(right ? 64 : 0), 893) { X = 720 }, shield.Sprite.Value);
            }
        }
    }
}
