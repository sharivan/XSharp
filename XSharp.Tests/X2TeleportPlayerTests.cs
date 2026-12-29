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
            ? [30328, 17490, 48472, 23758, 18936, 18564, 18384, 20036, 18282,
                13462, 18280, 20080, 18268, 13332, 18174, 20390, 18152, 13332,
                18150, 20428, 18152, 13462, 18280, 19862, 18218, 13398, 18216,
                20286]
            : [30248, 42898, 22952, 19580, 23986, 12780, 18962, 19354, 18964,
                12780, 18962, 19398, 18950, 12650, 18832, 19596, 18970, 12650,
                18832, 19746, 18964, 12780, 18962, 19180, 18900, 12716, 25786];
        var terrain = X2LatePlayerWorkPlannerTests.StageForeground(1);
        // Keep the camera inside an ordinary bounded area. Enemy and
        // object work is intentionally absent in this dispatch control.
        var bounds = new X2CameraBoundsControl();
        bounds.Initialize(new(0, 2048, 768, 768), new(0, 2048, 768, 768));
        var run = new X2NormalGameplayClock(new(), new(), new(), [64, 128, 32, 8, 4, 1],
            controller.Held, controller.Seed, 212, state, 0, 768, 0, 384);
        ulong occupied = 1;
        NativeAnimation? spark = null;
        int sparkSlot = -1, late = 0;
        int[] ramp = variant == "neons"
            ? [943, 941, 939, 938, 936, 934, 933, 931, 929]
            : [942, 940, 938, 937, 935, 933, 931, 930, 928];
        using var dispatches = new MemoryStream();
        using var fields = new BinaryWriter(dispatches);
        X2PendingEnemy? admission = null;
        var items = new byte[0x300];
        // Continue for 29 visits after launch, through the first floor
        // contact. Pending actors retain their links but never supply
        // player or camera state to this isolated dispatch control.
        for (int i = 0; i < costs.Length + 29; i++)
        {
            Assert.NotNull(run.BeginDisplay(X2NormalPlayerAdmission.Pad(inputs[257 + i])));
            var next = run.DispatchChargingPlayer(occupied, terrain, charge);
            byte floorState = run.Player.Mode is 6 or 8 ? (byte)8 : (byte)0;
            var result = run.ResolvePlayer(floorState, 0, terrain);
            fields.Write(next.IntrinsicMasterCycles);
            fields.Write(result.IntrinsicMasterCycles);
            fields.Write((int)run.Player.Motion.XRaw);
            fields.Write((int)run.Player.Motion.YRaw);
            fields.Write((byte)run.Player.Mode);
            fields.Write((byte)run.Player.Substate);
            fields.Write((byte)run.Player.Contacts2B);
            if (i < costs.Length)
            {
                Assert.Equal(costs[i], next.IntrinsicMasterCycles);
                late += result.IntrinsicMasterCycles;
                bool jump = i == costs.Length - 1;
                Assert.Equal(jump ? 0 : 4, run.Player.Contacts2B);
                int height = i < 10 ? 943 : i >= 10 + ramp.Length ? 927 : ramp[i - 10];
                Assert.Equal(height << 8, run.Player.Motion.YRaw);
                if (jump) Assert.Equal(6, run.Player.Mode);
            }
            run.TrackCamera(bounds);
            occupied = next.SmallSlots;
            if (next.SparkSlot is int slot)
            {
                spark = new NativeAnimation(0x60, 1);
                sparkSlot = slot;
            }
            else if (spark != null)
            {
                if (spark.Marker || run.Player.Mode != 0x14)
                {
                    occupied &= ~(1UL << sparkSlot);
                    spark = null;
                }
                else spark.Advance();
            }
            var placements = new X2TriggerPlacementBuffer(0, admission.HasValue ? (ushort)1 : (ushort)0,
                queuePendingEnemies: true);
            var end = run.CompleteDisplay(image, 1, [], [], 16, 16, false, [], [],
                previousResident: true, commandResident: true, placements: placements,
                enemyLinks: admission is { } live ? [live.PlacementAddress] : [], itemSlots: items);
            if (placements.PendingEnemies.Count != 0)
            {
                Assert.Null(admission);
                Assert.Equal(costs.Length + 2, i);
                admission = Assert.Single(placements.PendingEnemies);
            }
            Assert.False(end.Discarded);
        }
        Assert.Equal(variant == "neons" ? 470066 : 449370, late);
        Assert.Equal(new X2PendingEnemy(0, 0x11, 0, 373, 872, 0xFA0C), admission);
        Assert.Equal(8, run.Player.Mode);
        Assert.Equal(4, run.Player.Contacts2B);
        Assert.Equal(67 + costs.Length + 29, charge.Snapshot.Counter);
        Assert.Equal(variant == "neons"
            ? "ED3C833DB384DD9CA247CD323D70CE45FF41A90A85FE17E4248D4EEB25139454"
            : "277054A1D885FEF6ECC28ABABC5E2C9736A8C0297871111DA4809ACBD1BED159",
            Convert.ToHexString(SHA256.HashData(dispatches.ToArray())));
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
