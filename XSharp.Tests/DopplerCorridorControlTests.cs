using System.Security.Cryptography;
using XSharp.Bosses.X3;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using static XSharp.Bosses.X3.DopplerCorridorControl;

namespace XSharp.Tests;

public sealed class DopplerCorridorControlTests
{
    private sealed class CorridorBanks : TheoryAttribute
    {
        public CorridorBanks()
        {
            var names = typeof(X3EnemiesModule).Assembly.GetManifestResourceNames();
            if (!names.Contains("Objects/X3/DopplerCorridor.bin") ||
                !names.Contains("Objects/X3/DopplerRescue.bin") ||
                !names.Contains("Objects/X3/ZeroBody.bin")) Skip = "Requires the final corridor and Zero banks.";
        }
    }

    private static Func<int, bool, int> Reader()
    {
        static byte[] Tail(string id, int length)
        {
            using var bank = typeof(X3EnemiesModule).Assembly.GetManifestResourceStream($"Objects/X3/{id}.bin")!;
            var bytes = new byte[length];
            bank.Seek(-length, SeekOrigin.End);
            bank.ReadExactly(bytes);
            return bytes;
        }
        var sigma = Tail("DopplerCorridor", 69 + 128 + 54 + 105 + 449 + 516);
        var doctor = Tail("DopplerRescue", 79 + 143);
        var zero = Tail("ZeroBody", 0x3FD0E8 - 0x3FCC74);
        return (address, one) =>
        {
            var (data, i) = address switch
            {
                >= 0x3FE17A => (doctor, address - 0x3FE17A),
                >= 0x3FE10C => (sigma, address - 0x3FE10C),
                >= 0x3FD0E8 => (doctor, 79 + address - 0x3FD0E8),
                >= 0x3FCC74 => (zero, address - 0x3FCC74),
                _ => (sigma, 69 + address - 0x06CF11)
            };
            return one ? data[i] : data[i] | data[i + 1] << 8;
        };
    }

    [Fact]
    public void TriggerAndRectangleIncludeOnlyTheNativeEdges()
    {
        Assert.False(AtTrigger(2031));
        Assert.True(AtTrigger(2032));
        Assert.True(AtTrigger(2033));
        Assert.False(AtTrigger(0x87F0));
        Assert.True(Intersects(2683, 1653, 2702, 1651));
        Assert.False(Intersects(2682, 1657, 2702, 1651));
        Assert.True(Intersects(2721, 1699, 2702, 1651));
        Assert.False(Intersects(2722, 1699, 2702, 1651));
        Assert.False(Intersects(2702, 1700, 2702, 1651));
        Assert.True(Intersects(2702, 1615, 2702, 1651));
        Assert.False(Intersects(2702, 1614, 2702, 1651));
    }

    // CPU inputs from test_x3_final_intervention --complete. Supply the
    // player approach and the three busy intervals as external signals.
    [CorridorBanks]
    [InlineData(false, 2783, 36, 71, "090C05DB3D4509985D9E2984AA9D60615BF934588BB66809498DD8A6A3FFBF63")]
    [InlineData(true, 2618, 33, 69, "9821C87B6B495E593FA1E14E36289C1A72F98013FF43439B7149FF4A84D67874")]
    public void BothInterventionsReachTheStageReturn(bool alternate, int begin, int across, int ready, string expected)
    {
        var read = Reader();
        var scene = new DopplerCorridorControl();
        int printing = 0;
        var calls = new List<(int Tick, Request Request)>();
        var messages = new List<(int Tick, byte Id)>();
        using var trace = new MemoryStream();
        using var writer = new BinaryWriter(trace);
        for (int tick = 1; tick < begin; tick++)
        {
            var request = scene.AdvancePartner(1536, 1687, tick < 2743, printing > 0, false, 0, read);
            if (request != Request.None) calls.Add((tick, request));
            if (request == Request.Dialogue) printing = alternate ? 808 : 732;
            scene.AdvanceBody(tick >= 511, printing > 0, alternate, (byte)tick, read);
            if (scene.Message is byte message)
            {
                messages.Add((tick, message));
                printing = message == 0x50 ? 200 : 263;
            }
            else if (request != Request.Dialogue && printing > 0) printing--;
            if (scene.Action == 6)
            {
                Assert.Equal(tick % 2 == 0, scene.BodyVisible);
                Assert.NotEqual(scene.ReflectionVisible, scene.BodyVisible);
            }
            var fixedActor = scene.Partner;
            writer.Write((ushort)tick);
            writer.Write((byte)scene.Action);
            writer.Write((byte)scene.Image);
            writer.Write((byte)scene.PartnerAction);
            writer.Write((ushort)scene.Origin.X.Floor());
            writer.Write((ushort)scene.Origin.Y.Floor());
            writer.Write((ushort)fixedActor.X.Floor());
            writer.Write((ushort)fixedActor.Y.Floor());
            writer.Write((byte)(fixedActor.X * 256).Floor());
            writer.Write((byte)(fixedActor.Y * 256).Floor());
            // A mouth cue belongs to the text worker. Do not synthesize
            // speech inputs for the isolated fixed record.
            writer.Write((byte)(scene.ShowPartnerText ? 255 : scene.PartnerImage));
        }
        Assert.Equal([(511, (byte)0x50), (990, (byte)0x18)], messages);
        Assert.Equal([(1345, Request.Command), (1405, Request.Burst), (1406, Request.Burst)], calls.Take(3));
        if (alternate)
            Assert.Equal([(1567, Request.Dialogue), (2617, Request.Launch)], calls.Skip(3));
        else
            Assert.Equal([(1528, Request.Dialogue), (2743, Request.WalkBack),
                (2755, Request.Jump), (2763, Request.Beam)], calls.Skip(3));
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(trace.ToArray())));

        var window = scene.Window;
        for (int t = 0; t <= ready + 240 + 44; t++)
        {
            var request = scene.AdvancePartner(1536, 1687, !alternate && t == 34, false, false, 0, read);
            Assert.Equal(t == ready + 284 ? Request.Finish : !alternate && t == 34 ? Request.Launch : Request.None, request);
            Assert.Equal(t < across ? 2 : t < ready ? 4 : 6, window.Step);
            if (t == 0)
                Assert.Equal(alternate ? (123, 124, 142, 143) : (142, 143, 114, 115),
                    (window.Left, window.Right, window.Top, window.Bottom));
            if (t >= ready) Assert.Equal((0, 255, 0, 255), (window.Left, window.Right, window.Top, window.Bottom));
        }
    }
}
