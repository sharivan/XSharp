using System.Security.Cryptography;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2AirborneSearchTests
{
    [CartridgeFact]
    public void AReploidReadsFieldBoundsBeforeRequestingItsSupport()
    {
        var image = BootstrapGraphicsSource.ReadImage();
        var bank = image.AsSpan(0x2F * 32768, 32768);
        var bank06 = image.AsSpan(6 * 32768, 32768);
        var initial = X2ReploidWork.Initialize(bank);
        for (byte offset = 0; offset <= 27; offset += 9)
        {
            int left = System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(bank06[(0x69DA + offset)..]);
            int right = System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(bank06[(0x69DC + offset)..]);
            foreach (var (x, extra) in new[] { (left - 1, 0), (left, 166), (right - 1, 166), (right, 56) })
            for (byte mode = 0; mode < 3; mode++)
            {
                var field = new X2ReploidField(offset, mode);
                Assert.Equal(extra, field.Sample((ushort)x, out byte gravity));
                Assert.Equal(left <= x && x < right ? bank06[0x431D + mode] : 64, gravity);
                ulong busy = 3;
                var work = X2ReploidWork.RequestSupport((ushort)x, 872, (ushort)(x - 160), 760,
                    initial.Animation, bank, ref busy, out var support, field);
                Assert.Equal(5036 + extra, work.HandlerMasterCycles);
                Assert.Equal(2, support!.Value.Slot);
                Assert.Equal(7UL, busy);
            }
        }
    }

    [CartridgeFact]
    public void ReploidChoosesTheFirstVacancyAndRetriesAfterAFullScan()
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x2F * 32768, 32768);
        var initial = X2ReploidWork.Initialize(bank);
        Assert.Equal(2732, initial.HandlerMasterCycles);
        Assert.Null(initial.Sprite);
        foreach (var (busy, expected) in new[] { (0, 4688), (1, 4862), (2, 5036), (10, 6428), (39, 11474), (40, 9566) })
        {
            ulong occupied = (1UL << busy) - 1;
            var work = X2ReploidWork.RequestSupport(373, 872, 196, 760, initial.Animation,
                bank, ref occupied, out var support);
            Assert.Equal(expected, work.HandlerMasterCycles);
            Assert.NotNull(work.Sprite);
            Assert.Equal(15, work.Animation.Remaining);
            if (busy == 40)
            {
                Assert.Null(support);
                Assert.Equal((1UL << 40) - 1, occupied);
                occupied &= ~2UL;
                var retry = X2ReploidWork.RequestSupport(373, 872, 196, 760, work.Animation,
                    bank, ref occupied, out support);
                Assert.Equal(4862, retry.HandlerMasterCycles);
                Assert.Equal(15, retry.Animation.Remaining);
                Assert.Equal(1, support!.Value.Slot);
                Assert.Equal((1UL << 40) - 1, occupied);
            }
            else
            {
                Assert.Equal(busy, support!.Value.Slot);
                Assert.Equal((1UL << (busy + 1)) - 1, occupied);
                Assert.Equal(852, support.Value.Y);
            }
        }
    }

    // Same synthetic inputs and byte order as test_x2_reploid_entrance_work.
    // Run without a movie, NMI, incoming effect state or camera fixture.
    [CartridgeFact]
    public void ReploidKeepsItsSupportOnReleaseAndProbesBeforeApplyingGravity()
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x2F * 32768, 32768);
        var player = X2AirborneBusterWorkTests.Load(X2AirborneBusterWorkTests.Initial()).Player;
        player = player with { Flags11 = 0x62, Descriptor20 = 0xA153 };
        using var report = new MemoryStream();
        using var writer = new BinaryWriter(report);
        void Pose(X2PlayerAnimationState anim)
        {
            writer.Write(anim.Remaining);
            writer.Write(anim.ScriptAddress);
            writer.Write(anim.Flags);
            writer.Write(anim.FrameFlags);
        }

        ulong occupied = 1;
        X2ReploidSupport support = default;
        X2PlayerAnimationState pose = default;
        ushort x = 373;
        int y = 872 << 8;
        short velocity = 0;
        bool alerted = false, visible = false, attached = false, landed = false;
        for (int i = 1; i <= 44; i++)
        {
            int playerX = i < 14 ? 228 : i < 16 ? 330 : 365;
            player = player with { Motion = player.Motion with { XRaw = playerX << 8, YRaw = 806 << 8 } };
            ushort cameraX = i < 43 ? (ushort)196 : i == 43 ? (ushort)407 : (ushort)439;
            X2ReploidWork work;
            if (i == 1)
                work = X2ReploidWork.Initialize(bank);
            else if (i == 2)
            {
                work = X2ReploidWork.RequestSupport(x, 872, cameraX, 760, pose, bank, ref occupied, out var child);
                support = child!.Value;
                attached = true;
            }
            else if (i <= 16)
            {
                x = (ushort)(374 - (pose.Flags & 127) / 2);
                work = X2ReploidWork.Hanging(x, 872, cameraX, 760, visible, pose, bank,
                    player, ref support, ref alerted);
                Assert.Equal(i >= 14, alerted);
            }
            else if (attached)
            {
                work = X2ReploidWork.Unlink(x, 872, cameraX, 760, visible, pose, bank,
                    player, support, ref occupied);
                Assert.Equal(1UL, occupied);
                attached = false;
            }
            else if (!landed)
                work = X2ReploidWork.Fall(x, y, velocity, cameraX, 760, visible, pose, bank, player,
                    (_, py) => py >= 960 ? (byte)0x3B : (byte)0, out y, out velocity, out landed);
            else
                work = X2ReploidWork.Landing(x, (ushort)(y >> 8), false, visible, cameraX, 760,
                    pose, bank, player, []);

            visible = work.Sprite.HasValue;
            pose = work.Animation;
            writer.Write(work.HandlerMasterCycles);
            writer.Write(x);
            writer.Write((ushort)(y >> 8));
            writer.Write((byte)y);
            writer.Write(velocity);
            writer.Write(visible);
            Pose(pose);
            writer.Write((ushort)(attached ? 0x1818 + 32 * support.Slot : 0));
            if (attached)
            {
                var effect = X2ReploidWork.VisitSupport(ref support, cameraX, 760, bank);
                writer.Write(X2MainActorWorkPlanner.LongHandler(effect.HandlerMasterCycles));
                writer.Write(effect.Sprite.HasValue);
                writer.Write(support.X);
                writer.Write(support.Y);
                writer.Write(support.Timer);
                Pose(effect.Animation);
            }
        }
        Assert.True(landed);
        Assert.Equal(943, y >> 8);
        writer.Write(X2ReploidWork.Retire(linked: true));
        Assert.Equal("8F07C3D2142B88B6F033309D98CA9CCE93EE4E0ED620D7F735DABC0EE29A56CA",
            Convert.ToHexString(SHA256.HashData(report.ToArray())));
    }

    [CartridgeFact]
    public void ReploidWaitsForTheLandingMarkerAndTurnsOnTheFollowingVisit()
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x2F * 32768, 32768);
        var initial = X2AirborneBusterWorkTests.Load(X2AirborneBusterWorkTests.Initial()).Player;
        using var report = new MemoryStream();
        using var writer = new BinaryWriter(report);
        foreach (int playerX in new[] { 302, 373, 374, 467 })
        {
            var player = initial with
            {
                Flags11 = 0x62, Descriptor20 = 0xA153,
                Motion = initial.Motion with { XRaw = playerX << 8, YRaw = 806 << 8 }
            };
            static CollisionData Floor(Vector at) => at.Y >= 960 ? (CollisionData)0x3B : 0;
            var actor = new HangedReploidMotion((373, 872));
            for (int visit = 2; visit <= 97; visit++)
                Assert.Equal(0, actor.Advance(visit < 14 ? 228 : visit < 16 ? 330 : visit < 40 ? 365 : playerX, Floor));
            Assert.Equal(4, actor.State);
            Assert.Equal(4, actor.Step);
            X2PlayerAnimationState Pose() => new(actor.Animation.Remaining, actor.Animation.Flags,
                (byte)(actor.Animation.Frame | 128), (ushort)actor.Animation.ScriptAddress);
            Assert.Equal(new X2PlayerAnimationState(1, 0, 128, 0xADC0), Pose());
            for (int i = 0; i < 17; i++)
            {
                var work = X2ReploidWork.PrepareHop(actor.Step, (ushort)actor.Origin.X.Floor(),
                    (ushort)actor.Origin.Y.Floor(), actor.Facing == Direction.RIGHT, true, 196, 760, Pose(),
                    bank, player, [], out byte step, out bool right);
                Assert.Equal(0, actor.Advance(playerX, Floor));
                Assert.Equal((step, right, work.Animation), (actor.Step, actor.Facing == Direction.RIGHT, Pose()));
                var pose = work.Animation;
                Assert.True(work.Sprite.HasValue);
                Assert.Equal(i == 0 ? 4 : i == 1 ? 6 : 8, step);
                Assert.Equal(i >= 2 && playerX >= 374, right);
                writer.Write(work.HandlerMasterCycles);
                writer.Write((ushort)actor.Origin.X.Floor());
                writer.Write((ushort)actor.Origin.Y.Floor());
                writer.Write(step);
                writer.Write((byte)(right ? 64 : 0));
                writer.Write((short)(actor.Velocity.X.RawValue >> 8));
                writer.Write((short)(-actor.Velocity.Y.RawValue >> 8));
                writer.Write(pose.Remaining);
                writer.Write(pose.ScriptAddress);
                writer.Write(pose.Flags);
                writer.Write(pose.FrameFlags);
            }
        }
        Assert.Equal("95413AD49C0CCFBD3D574D55BA2C6E5088EAF6FF5E28C5ECBDAC64BD9B5571FA",
            Convert.ToHexString(SHA256.HashData(report.ToArray())));
    }
}
