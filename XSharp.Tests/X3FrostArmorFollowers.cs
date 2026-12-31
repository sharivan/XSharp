using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed partial class FrostActorWalk
    {
        public int ArmorTicks { get; private set; }
        public int ArmorRebinds { get; private set; }
        public int ArmorClocks { get; private set; }
        public int FixedRecoveryTicks { get; private set; }
        public int FixedRecoveryClocks { get; private set; }

        // Only these player fields are consumed by $01:836B. Fractions
        // and the fixed slots' own sheet and ordinal are never copied.
        private static byte[] PoseRecord(X3ArmorPose pose)
        {
            byte[] record = new byte[32];
            BinaryPrimitives.WriteInt16LittleEndian(record.AsSpan(5), pose.X);
            BinaryPrimitives.WriteInt16LittleEndian(record.AsSpan(8), pose.Y);
            record[14] = pose.DrawGate;
            record[17] = pose.Attributes;
            record[23] = (byte)(pose.Image!.Value | (pose.Pending!.Value ? 128 : 0));
            record[25] = pose.Field19;
            return record;
        }

        private static byte[] Equipment(X3ArmorFollower part)
        {
            var record = PoseRecord(part.Pose);
            record[0] = part.Activation;
            record[1] = part.Initialization;
            record[4] = (byte)(part.X >> 8);
            record[7] = (byte)(part.Y >> 8);
            record[10] = part.Dispatch;
            record[11] = part.Ordinal;
            record[16] = part.BaseSheet;
            record[22] = part.Sheet;
            record[24] = part.Scratch18;
            return record;
        }

        private SweepInput ProjectArmor(SweepInput sweep, Dictionary<ushort, Slot> before,
            Dictionary<ushort, Slot> after, byte[] observed)
        {
            bool recovering = held || game.Freezing;
            var x = game.Player;
            var followers = x.X3Followers;
            var player = new X3ArmorPose((short)x.Origin.X.Floor(), (short)x.Origin.Y.Floor(),
                x.Visible ? (byte)1 : (byte)0, (byte)((initial[0x9E9] & ~64) | (x.Direction == Direction.RIGHT ? 64 : 0)),
                followers.TransferImage, followers.PlayerPending, 0);
            var pose = PoseRecord(player);
            Assert.Equal(recovering, sweep.Armor is null);
            var calls = new List<ArmorCall>();
            foreach (var part in followers.Active)
            {
                var page = part.Address;
                var start = before[page].Equipment!;
                var finish = after[page].Equipment!;
                // $04:A675 clears +01 when the movement controller rebinds,
                // even if the sheet and image did not change.
                if (playerRebound) start[1] = 0;
                int clocks = new X3ArmorFollowerClock(page, start[1]).CpuMasterCycles;
                if (recovering)
                {
                    // CPU still visits both followers. The restricted
                    // ledger does not itemize the calls, so account for
                    // them separately without charging the task twice.
                    Assert.False(playerRebound);
                    Assert.Equal(player, X3ArmorPose.Read(finish));
                    Assert.Equal(held ? 0 : 3,
                        X3ArmorPose.Read(finish).X - X3ArmorPose.Read(start).X);
                    Assert.Equal(observed[page..(page + 32)], finish);
                    ++FixedRecoveryTicks;
                    FixedRecoveryClocks += clocks;
                    continue;
                }
                var source = sweep.Armor!.Calls[calls.Count];
                Assert.Equal(source.Page, page);
                Assert.Equal(X3ArmorPose.Read(source.Player), player);
                Assert.Equal(source.Before, start);
                Assert.Equal(source.After, finish);
                calls.Add(new(page, pose, start, finish));
                if (start[1] == 0) ArmorRebinds++;
                ArmorClocks += clocks;
            }
            if (recovering) return sweep;
            Assert.NotNull(sweep.Armor);
            Assert.Equal(sweep.Armor.Calls.Length, calls.Count);
            ArmorTicks += calls.Count;
            return sweep with { Armor = sweep.Armor with { Calls = calls.ToArray() } };
        }
    }
}
