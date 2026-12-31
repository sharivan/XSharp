using System.Security.Cryptography;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2AirborneSearchTests
{
    internal readonly record struct ActorPages(byte Stage, byte? Set, byte LastResource)
    {
        internal X2ActorGraphics Reploid(byte[] image, X2ObjectGraphicsLoader loader) =>
            X2ActorGraphics.Resolve(image, loader, Stage, Set, LastResource, 0x11, 0x0D);

        internal X2ActorGraphics DiskBoy(byte[] image, X2ObjectGraphicsLoader loader) =>
            X2ActorGraphics.Resolve(image, loader, Stage, Set, LastResource, 0x49, 0x7D);
    }

    [CartridgeFact]
    public void TheResidentPageSuppliesTheActorAndItsChildrenWithoutChangingFlips()
    {
        byte[] image = BootstrapGraphicsSource.ReadImage();
        var pages = new ActorPages(1, 0, 0x84);
        var reploid = pages.Reploid(image, new());
        var disk = pages.DiskBoy(image, new());
        Assert.Equal(new X2ActorGraphics(0x0D, 0, 0x2B), reploid);
        Assert.Equal(new X2ActorGraphics(0x7D, 0x70, 0x2F), disk);
        var pose = new X2Cx4SpriteRecord(0x0D, 3, 0xC0, 123);
        Assert.Equal(pose with { Flags = 0xEB }, reploid.Pose(pose));
        Assert.Equal(pose with { Flags = 0xD4 }, (reploid with { Flags11 = 0x14 }).Pose(pose));
        Assert.Throws<ArgumentException>(() => disk.Pose(pose));
        Assert.Throws<NotSupportedException>(() => (pages with { Set = null }).DiskBoy(image, new()));
        Assert.Throws<NotSupportedException>(() => (pages with { LastResource = 0x11 }).Reploid(image, new()));
    }

    [Theory]
    [InlineData(0x14)]
    [InlineData(0x54)]
    public void DashSparkTakesTheLateIntegersOnceAndKeepsItsSlotFraction(byte mode)
    {
        X2PlayerDispatchState Player(int x, int y) => new()
        {
            Mode = mode, Flags11 = 0x62, Motion = new() { XRaw = (x << 8) + 19, YRaw = (y << 8) + 37 }
        };
        var effects = new X2NormalStageTasks.DashEffect?[1];
        byte[] fractions = [0xCA];
        ulong occupied = 1;
        var late = Player(110, 127);
        X2NormalStageTasks.AllocateEffects(default, new(0, Player(109, 129), occupied, null, 0, []),
            effects, fractions);
        var draws = new X2Cx4SpriteRecord[1];
        int Visit(X2PlayerDispatchState player)
        {
            var game = new X2NormalGameplayClock(new(), new(), new(), [64, 128, 32, 8, 4, 1],
                0, 0, 0, player, 0, 0, 0, 0);
            int count = 0;
            Assert.Equal(1, X2NormalStageTasks.VisitEffects(game, effects, fractions, ref occupied,
                new int[1], draws, ref count, out int sparks));
            Assert.Equal(count, sparks);
            return count;
        }

        Assert.Equal(0, Visit(late));
        Assert.Equal((110, 0x7FCA), ((int)effects[0]!.X, effects[0]!.YRaw));
        Assert.Equal(1, Visit(Player(121, 119) with { Flags11 = 0x22 }));
        Assert.Equal((110, 0x7FCA), ((int)effects[0]!.X, effects[0]!.YRaw));
        Assert.Equal(new X2Cx4SpriteRecord(0x60, 5, 0x62, 127) { OwnerAddress = 0x1818, X = 110 }, draws[0]);
        Assert.Equal(0, Visit(default));
        Assert.Null(effects[0]);
        Assert.Equal(0UL, occupied);
        Assert.Equal(0xCA, fractions[0]);
    }

    // This consumes the same records as the CX4 timer. Check the
    // boundaries as well, including empty lists and the fixed entries.
    internal sealed class SpriteLists(Presentation? projection = null) : IDisposable
    {
        private readonly BinaryWriter stream = new(new MemoryStream());
        private int visits, submissions;

        public void Append(X2NormalGameplayClock game, ReadOnlySpan<X2Cx4SpriteRecord> before,
            ReadOnlySpan<X2Cx4SpriteRecord> after, ReadOnlySpan<byte> counts, byte life = 26, byte capacity = 26)
        {
            Assert.Equal(6, counts.Length);
            Assert.Equal(before.Length, counts[0] + counts[1] + counts[2]);
            Assert.Equal(after.Length, counts[3] + counts[4] + counts[5]);
            Span<X2Cx4SpriteRecord> records = stackalloc X2Cx4SpriteRecord[64];
            int count = game.ComposeRecords(true, before, after, records, out var armor);
            projection?.Submit(records[..count], new(game.CameraX, game.CameraY, game.BackgroundX, game.BackgroundY, 15),
                life, capacity, game.SelectedEnergy);
            visits++;
            submissions += count;
            stream.Write(counts[..3]);
            stream.Write((byte)(armor.RecordCount + 1));
            stream.Write(counts[3..]);
            foreach (var record in records[..count])
            {
                Assert.NotEqual(0, record.OwnerAddress);
                stream.Write(record.OwnerAddress);
                stream.Write(record.Group);
                stream.Write((byte)(record.Frame & 127));
                stream.Write(record.Flags);
                stream.Write(record.Y);
            }
        }

        public void Check(int calls, int total, string digest)
        {
            Assert.Equal((calls, total), (visits, submissions));
            stream.BaseStream.Position = 0;
            Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(stream.BaseStream)));
            stream.BaseStream.SetLength(0);
            visits = submissions = 0;
        }

        public void Dispose() => stream.Dispose();
    }

    internal static void WriteState(BinaryWriter writer, X2NormalGameplayClock game, ulong slots)
    {
        var p = game.Player;
        writer.Write(p.Mode);
        writer.Write(p.Substate);
        writer.Write(p.Motion.XRaw);
        writer.Write(p.Motion.YRaw);
        writer.Write(p.Motion.VelocityX);
        writer.Write(p.Motion.VelocityY);
        writer.Write(p.Motion.AirSpeed);
        writer.Write(p.Descriptor20);
        writer.Write(p.Flags11);
        writer.Write(p.Animation.ScriptAddress);
        writer.Write(p.Animation.Remaining);
        writer.Write(p.Animation.Flags);
        writer.Write(p.Animation.FrameFlags);
        writer.Write(p.CachedFrame);
        writer.Write(p.Shot.Timer50);
        writer.Write(p.Shot.Charge57);
        writer.Write(p.Shot.ChargeMode58);
        writer.Write(p.Shot.Active35);
        writer.Write(p.Arm.Stock8F);
        writer.Write(p.Arm.TriggerA5);
        writer.Write(p.Arm.Charged7D);
        writer.Write(p.Arm.Active7E);
        writer.Write(p.Timers.DashTime);
        writer.Write(p.DashBoost55);
        writer.Write(game.CameraX);
        writer.Write(game.CameraY);
        writer.Write(game.BackgroundX);
        writer.Write(game.BackgroundY);
        writer.Write(game.Seed);
        writer.Write(game.LogicCounter);
        writer.Write(slots);
    }
}
