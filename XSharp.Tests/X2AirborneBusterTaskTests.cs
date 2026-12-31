using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2AirborneBusterTaskTests
{
    private const int P = X2SceneMemory.PlayerAddress;
    private static byte Dry(ushort x, ushort y) => 0;

    internal static byte[] Memory(ushort weapons = 0, ushort effects = 0, bool left = false)
    {
        var ram = X2AirborneBusterWorkTests.Initial();
        foreach (var (start, count, stride, mask) in new[] { (0x10D8, 9, 64, weapons), (0xB48, 12, 32, effects) })
        {
            for (int i = 0; i < count; i++)
            {
                int slot = start + stride * i;
                if ((mask & (1 << i)) != 0) ram[slot + 1] = 2;
                ram[slot + 4] = (byte)(128 + 2 * i);
                ram[slot + 7] = (byte)(64 + i);
            }
        }
        if (left)
        {
            ram[P + 17] = 2;
            ram[P + 0x69] = 0;
            BinaryPrimitives.WriteInt16LittleEndian(ram.AsSpan(P + 26), -885);
        }
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0x1E5D), 576);
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(0x1E60), 705);
        return ram;
    }

    private static X2AirborneBusterTask Restore(X2AirborneBusterTask task)
    {
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(task);
        stream.Position = 0;
        return (X2AirborneBusterTask)serializer.ReadObject();
    }

    [Theory]
    [InlineData(1, 218240, 6534, 3070, 6458)]
    [InlineData(-1, 137088, 6628, 3132, 6520)]
    public void TheCoreMovesBeforeLimitingItsStoredVelocity(int side, int atCap, params int[] costs)
    {
        var ram = Memory(left: side < 0);
        ram[P + 0x50] = 0xFF; // No outstanding normal shot when control returns to falling.
        var task = new X2AirborneBusterTask(ram);
        var p = X2AirborneBusterWorkTests.Load(ram).Player;
        var bank = X2PlayerGraphicsData.Bank05;
        ushort cameraX = 576;
        for (int visit = 0; visit < 31 + costs.Length; visit++)
        {
            var dispatch = X2PlayerDispatchWorkPlanner.MeasureNormal(p,
                new((ushort)(side < 0 ? 0xC200 : 0xC100), 0, (byte)(82 + visit), 0, WeaponSlots: task.WeaponMask), Dry);
            var step = task.Visit(dispatch, cameraX, 705, new(), bank);
            p = step.Player;
            if (visit < 7) continue;
            var core = step.Weapons[0];
            cameraX = (ushort)((core.XRaw >> 8) - 128);
            if (visit < 31) continue;
            Assert.Equal(3, step.Weapons.Length);
            Assert.Equal(0, core.Variant);
            Assert.Equal(atCap + (visit - 31) * 2112 * side, core.XRaw);
            Assert.Equal(side * 2048, core.VelocityX);
            Assert.Equal(costs[visit - 31], core.HandlerMasterCycles);
        }
    }

    [Theory]
    [InlineData(false, false, 37, "B88A7C799CDD6D78739FC54FA905F8C7A5D1DCEAD3F58DB8D65871C59252AC67")]
    [InlineData(false, true, 56, "D1D0B5DB8E1C7BE1F8491E3C81DEBEBF3055CD140F7569761D96DFB29BF1B9B6")]
    [InlineData(true, false, 36, "69EA8AD18E191F4E40984FB6D6976B43FBB160FC29AB819EE88FAC3796186749")]
    [InlineData(true, true, 53, "6B644307E7E27E6731134E0E2BE2BCF65FF2F937FF1F40744FFA935A14BF2498")]
    public void LosingTheCoreAndDrainingTheTrailsUseSeparateVisits(
        bool left, bool vertical, int length, string expected)
    {
        var ram = Memory(left: left);
        ram[P + 0x50] = 0xFF;
        var task = new X2AirborneBusterTask(ram);
        var player = X2AirborneBusterWorkTests.Load(ram).Player;
        var bank = X2PlayerGraphicsData.Bank05;
        ushort cx = 576, cy = 705;
        for (int visit = 0; visit < 32; visit++)
        {
            var dispatch = X2PlayerDispatchWorkPlanner.MeasureNormal(player,
                new((ushort)(left ? 0xC200 : 0xC100), 0, (byte)(82 + visit), 0, WeaponSlots: task.WeaponMask), Dry);
            var work = task.Visit(dispatch, cx, cy, new(), bank);
            player = work.Player;
            if (visit < 7) continue;
            var core = work.Weapons[0];
            cx = (ushort)((core.XRaw >> 8) - 128);
            if (visit != 31) continue;
            if (vertical) cy = (ushort)((core.YRaw >> 8) + 17);
            else cx = (ushort)((core.XRaw >> 8) + (left ? 38 : -279));
        }

        // Compare every handler, including the visit clearing its slot.
        // The CPU control calls the pools alone after changing the camera.
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        void Row(params int[] values)
        {
            foreach (int v in values) writer.Write(v);
        }
        for (int i = 0; i < length; i++)
        {
            var work = task.Visit(new(0, player, 0, null, null, []), cx, cy, new(), bank);
            player = work.Player;
            Row(i, task.WeaponMask, player.Shot.Active35, player.Arm.Charged7D, work.Actors.Length);
            var next = new int[6];
            foreach (var actor in work.Actors)
            {
                int q = actor.Priority;
                Row(actor.Address, actor.HandlerMasterCycles, actor.Released ? 0 : 1, q, q < 0 ? -1 : next[q]++);
                if (actor.Released) continue;
                Row(actor.XRaw, actor.YRaw, unchecked((ushort)actor.VelocityX), unchecked((ushort)actor.VelocityY),
                    actor.Variant, actor.Link, actor.Selector, actor.Remaining, actor.Image, actor.Flags);
            }
            if (i is 1 or 4 or 9) task = Restore(task);
        }
        Assert.Equal((0, 0, 0), ((int)task.WeaponMask, (int)player.Shot.Active35, (int)player.Arm.Charged7D));
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(stream.ToArray())));
    }

    [Fact]
    public void BothDirectionsKeepEverySlotAndPriorityAcrossSaveAndRestore()
    {
        var rows = new List<string>();
        var bank = X2PlayerGraphicsData.Bank05;
        foreach (int side in new[] { 1, -1 })
        {
            var ram = Memory(left: side < 0);
            var task = new X2AirborneBusterTask(ram);
            var p = X2AirborneBusterWorkTests.Load(ram).Player;
            for (int visit = 0; visit < 17; visit++)
            {
                var dispatch = X2PlayerDispatchWorkPlanner.MeasureNormal(p,
                    new((ushort)(side < 0 ? 0xC200 : 0xC100), 0, (byte)(82 + visit), 0, WeaponSlots: task.WeaponMask), Dry);
                var uploads = new X2GraphicsTransferQueue();
                var step = task.Visit(dispatch, 576, 705, uploads, bank);
                p = step.Player;
                Assert.Equal(visit < 7 ? 0 : 3, p.Shot.Active35);
                Assert.Equal(p.Shot.Active35, p.Arm.Charged7D);
                Assert.Equal(System.Math.Min(visit + 1, 8), p.Shot.Charge57);
                Assert.Equal(visit < 7 ? 0 : 7, task.WeaponMask);
                Assert.Equal(visit < 7 ? 0 : visit == 7 ? 16 : (visit - 7) % 3 == 1 ? 0 : 8, uploads.UsedUnits);
                if (side == 1 && visit is >= 7 and <= 13)
                {
                    int[] playerCosts = [21204, 16548, 12936, 12936, 12936, 12936, 12936];
                    int[] pools = [79868, 26404, 30888, 31984, 29692, 33080, 33188];
                    Assert.Equal(playerCosts[visit - 7], dispatch.IntrinsicMasterCycles);
                    int extra = X2MainActorWorkPlanner.BetweenPlayerCalls(step.WeaponHandlers, step.EffectHandlers) -
                        X2MainActorWorkPlanner.BetweenPlayerCalls();
                    Assert.Equal(pools[visit - 7], 4962 + extra);
                }
                var next = new int[6];
                foreach (var actor in step.Actors)
                {
                    int q = actor.Priority;
                    int index = q == -1 ? -1 : next[q]++;
                    if (q != -1)
                    {
                        var draw = q == 2 ? step.BeforePlayer[index] :
                            step.AfterPlayer[(q == 3 ? 0 : step.PriorityCounts[3]) + index];
                        Assert.Equal(actor.Sprite, draw);
                    }
                    rows.Add(string.Join(",", new int[] { side, visit, actor.Address, actor.HandlerMasterCycles,
                        actor.XRaw, actor.YRaw, unchecked((ushort)actor.VelocityX), unchecked((ushort)actor.VelocityY),
                        actor.Variant, actor.Link, actor.Selector, actor.Remaining, actor.Image, actor.Flags, q, index }
                        .Select(n => n.ToString(CultureInfo.InvariantCulture))));
                }
                if (visit is 6 or 7 or 12) task = Restore(task);
            }
        }
        string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x2-airborne-volley.csv");
        var expected = File.ReadAllLines(path).Skip(1).ToArray();
        Assert.Equal(180, rows.Count);
        Assert.Equal(expected.Length, rows.Count);
        for (int i = 0; i < rows.Count; i++)
            Assert.Equal(expected[i], rows[i]);
    }

    [Theory]
    [InlineData(2, 0, 6, 9618, 21192, 25796)]
    [InlineData(0x1FC, 0, 3, 9840, 21192)]
    [InlineData(0x1FE, 0, 0, 8806)]
    [InlineData(0, 3, 6, 9270, 22236, 26840)]
    [InlineData(0, 0xFFC, 2, 9270, 22368, 23680)]
    [InlineData(0, 0xFFF, 0, 9270, 20642, 23680)]
    [InlineData(0, 0xAAA, 6, 9270, 21714, 27884)]
    public void EachBankHasItsOwnWordSearch(ushort weapons, ushort effects, int readers, params int[] costs)
    {
        var ram = Memory(weapons, effects);
        var task = new X2AirborneBusterTask(ram);
        var p = X2AirborneBusterWorkTests.Load(ram).Player;
        var bank = X2PlayerGraphicsData.Bank05;
        var queue = new X2GraphicsTransferQueue();
        for (int i = 0; i <= 7; i++)
        {
            var dispatch = X2PlayerDispatchWorkPlanner.MeasureNormal(p,
                new(0xC100, 0, (byte)(82 + i), 0, WeaponSlots: task.WeaponMask), Dry);
            var step = task.Visit(dispatch, 576, 705, queue, bank);
            p = step.Player;
            if (i < 7) continue;
            Assert.Equal(costs.Length, p.Shot.Active35);
            Assert.Equal(costs.Length, p.Arm.Charged7D);
            Assert.Equal(costs, step.WeaponHandlers.ToArray());
            Assert.Equal(Enumerable.Repeat(2682, readers), step.EffectHandlers.ToArray());
            Assert.Equal(costs.Length == 3 ? 16 : 8, queue.UsedUnits);
        }
    }

    [Fact]
    public void LiveClockReservesBeforeTerrainAndPostsTheTwoTransferListsOnce()
    {
        var ram = Memory();
        ram[P + 0x13] = 1;
        ram[P + 0x14] = 0xD1;
        ram[P + 0x17] = ram[P + 0xA4] = 0x61;
        ram[P + 0x0F] = 0x43;
        ram[P + 0x57] = 7;
        ram[P + 0x80] = 10;
        var task = new X2AirborneBusterTask(ram);
        var game = X2AirborneBusterWorkTests.Load(ram);
        Assert.NotNull(game.BeginDisplay(0xC100));
        var work = game.DispatchAirborneBuster(task, 0, Dry, resourceBase: 0x1000);
        Assert.Equal(X2NormalGameplayPhase.Terrain, game.Phase);
        Assert.Equal(3, game.Player.Arm.Charged7D);
        Assert.Equal(3, game.Player.Shot.Active35);
        Assert.Equal(16, game.Loader.Queue.UsedUnits);
        Assert.Equal(new byte[] { 0, 0, 1, 1, 1, 0 }, work.PriorityCounts.ToArray());
        Assert.Equal(new X2SpriteTileTransfer[]
        {
            new(128, 0x6300, 0x2F9BC0, 128), new(128, 0x6400, 0x2F9C40, 128),
            new(128, 0x6340, 0x2F9AC0, 128), new(128, 0x6440, 0x2F9B40, 128)
        }, game.Loader.Queue.Transfers.ToArray());
        game.ResolvePlayer(0, 0, Dry, work.WeaponHandlers, work.EffectHandlers);
        Assert.Equal(X2NormalGameplayPhase.Camera, game.Phase);
    }
}
