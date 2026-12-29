using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using XSharp.Engine.Demos;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2TeleportPlayerTests
{
    private sealed class EntrancesAttribute : TheoryAttribute
    {
        public EntrancesAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")) ||
                !Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")))
                Skip = "Set XSHARP_TEST_MOVIES and XSHARP_TEST_ROM_X2 for the two private entrances.";
        }
    }

    [Entrances]
    [InlineData("neons", 925432, "F2D875B9C12710E0D31E5489B31E0E452175663F104D130B0C473BAAECAFE1A6")]
    [InlineData("burner", 943778, "A6483131E37C57D450978E7B2C67CBB7D54254AF87048C51D9923E6D83A9FA9F")]
    public void BothEntrancesMatchEveryTeleportVisit(string variant, int work, string expected)
    {
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var bank = image.AsSpan(0x30000, 0x8000);
        string path = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")!,
            $"Moth Stage (begin with {variant}).bk2");
        var inputs = Bk2MovieFile.Read(path);
        using var movie = ZipFile.OpenRead(path);
        var start = BizHawkStart.TryRead("BSNESv115+", "637079014421563283CDED6AEAA0604597B2E33C",
            movie.GetEntry("Core.bin.zst")!);
        Assert.NotNull(start);
        var ram = start.LowRam.Span;
        ushort inventory = 0;
        for (int i = 1; i <= 10; i++)
            if ((ram[0x1FB9 + i * 2] & 64) != 0)
                inventory |= (ushort)(1 << i);

        var controller = X2NormalPlayerAdmission.Decode(X2NormalPlayerAdmission.Pad(inputs[188]),
            BinaryPrimitives.ReadUInt16LittleEndian(ram[0xA0E..]), BinaryPrimitives.ReadUInt16LittleEndian(ram[0x9D6..]),
            [64, 128, 32, 8, 4, 1]);
        var first = X2SpawnDispatch.Measure(controller, inventory, bank);
        var player = new X2TeleportPlayer(first, inventory, (ushort)(start.PlayerX256 >> 8), start.PlayerY256, ram[0xA3C]);
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        int sum = 0;
        // The first column is flat. Other tests change the floor row
        // and the initial terrain delay without moving the controller.
        static byte Floor(ushort x, ushort y) => y >= 0x3C0 ? (byte)0x33 : (byte)0;
        void Position(int raw)
        {
            writer.Write((byte)raw);
            writer.Write((ushort)(raw >> 8));
        }
        for (int n = 2; n <= 69; n++)
        {
            controller = X2NormalPlayerAdmission.Decode(X2NormalPlayerAdmission.Pad(inputs[n + 187]),
                controller.Held, controller.Seed, [64, 128, 32, 8, 4, 1]);
            var visit = player.Visit(controller, bank, Floor);
            sum += visit.IntrinsicMasterCycles;
            if (n == 2) Assert.Equal(variant == "neons" ? 12614 : 12700, visit.IntrinsicMasterCycles);
            Assert.Equal(n < 60 ? 0 : 4, player.Contacts);
            Assert.Equal(n < 61 ? 2 : n < 69 ? 4 : 0, player.Step);
            Assert.Equal(n < 69 ? 0x22 : 0, player.Action);
            writer.Write(visit.IntrinsicMasterCycles);
            writer.Write(player.Action);
            writer.Write(player.Step);
            Position(visit.RequestedYRaw);
            writer.Write(player.Animation.Remaining);
            writer.Write(player.Animation.ScriptAddress);
            writer.Write(player.Animation.FrameFlags);
            writer.Write(player.Weapon);
            writer.Write(player.Charge.Counter);
            writer.Write(player.Charge.Phase);
            writer.Write(player.Charge.PaletteTimer);
            writer.Write(player.Charge.PaletteLevel);
            writer.Write(player.Charge.PaletteIndex);
            writer.Write(player.Skip);
            writer.Write((byte)visit.Queue.Transfers.Length);
            writer.Write(visit.Queue.UsedUnits);
            writer.Write(visit.Queue.PlayerPaletteRequests);
            Position(player.YRaw);
            writer.Write(player.Contacts);
        }
        Assert.Equal(work, sum);
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(stream.ToArray())));
        Assert.Throws<InvalidOperationException>(() => player.Visit(default, [], Floor));

        var state = player.Landed(0x3B);
        var charge = new XSharp.Engine.Players.X2BusterChargeControl();
        charge.Restore(player.Charge);
        int[] costs = variant == "neons"
            ? [30328, 17490, 48472, 23758, 18936, 18564, 18384, 20036, 18282, 13462, 18280]
            : [30248, 42898, 22952, 19580, 23986, 12780, 18962, 19354, 18964, 12780, 18962];
        ulong occupied = 1;
        for (int i = 0; i < costs.Length; i++)
        {
            controller = X2NormalPlayerAdmission.Decode(X2NormalPlayerAdmission.Pad(inputs[257 + i]),
                controller.Held, controller.Seed, [64, 128, 32, 8, 4, 1]);
            var next = X2PlayerDispatchWorkPlanner.MeasureCharging(state,
                new(controller.Held, controller.Pressed, (byte)(213 + i), occupied),
                Floor, charge, new X2GraphicsTransferQueue());
            Assert.Equal(costs[i], next.IntrinsicMasterCycles);
            state = next.Player;
            occupied = next.SmallSlots;
        }
        Assert.Equal(0x14, state.Mode);
        Assert.Equal(78, charge.Snapshot.Counter);
    }

    [Theory]
    [InlineData(48, 0, 4)]
    [InlineData(64, 0, 6)]
    [InlineData(64, 4, 6)]
    [InlineData(80, 0, 8)]
    public void TeleportCatchesTheSurfaceAfterMotionAndChangesStepOnTheNextCall(int floor, byte skip, int requests)
    {
        var first = X2SpawnDispatch.Measure(default, 0, []);
        var player = new X2TeleportPlayer(first, 0, 64, 16 * 256 + 77, skip);
        byte Tile(ushort x, ushort y) => y >= floor ? (byte)0x33 : (byte)0;
        for (int n = 1; n <= requests; n++)
        {
            var result = player.Visit(default, [], Tile);
            Assert.Equal(n == requests ? 4 : 2, player.Step);
            Assert.Equal(n >= requests - 1 ? 4 : 0, player.Contacts);
            if (n < requests)
            {
                Assert.Empty(result.Queue.Transfers.ToArray());
                Assert.Equal(16 * 256 + 77 + (n - 1) * 2048, result.RequestedYRaw);
            }
        }
        Assert.Equal((floor - 17) * 256 + 77, player.YRaw);
        Assert.Equal(0x3D, player.Animation.FrameFlags);
    }
}
