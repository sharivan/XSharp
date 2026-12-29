using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X2AirborneSearchTests
{
    private sealed class CartridgeFactAttribute : FactAttribute
    {
        public CartridgeFactAttribute()
        {
            if (!BootstrapGraphicsSource.Available)
                Skip = "Set XSHARP_TEST_ROM_X2 to the X2 USA image.";
        }
    }

    private static byte[] Initial(bool clearFractions = false)
    {
        // Match the retained weapon and reader fractions in the CPU control.
        // A one-pixel change here can select another contact axis.
        var ram = clearFractions ? X2AirborneBusterWorkTests.Initial() : X2AirborneBusterTaskTests.Memory();
        void Word(int address, int value) =>
            BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(address), (ushort)value);
        Word(0x1E5D, 565);
        Word(0x1E60, 736);
        Word(0x1E9D, 282);
        Word(0x1EA0, 368);
        ram[0x9CC] = 81;
        X2SpriteTriggerTests.Follower(ram, 0xAE8);
        X2SpriteTriggerTests.Follower(ram, 0xB28);
        return ram;
    }

    private static readonly Func<ushort, ushort, byte> Tile = X2LatePlayerWorkPlannerTests.StageForeground(1);

    private static byte[] Script()
    {
        byte[] bank = new byte[0x8000];
        // Synthetic group $11, first frame at $BB29 and a backward loop.
        new byte[] { 0x27, 0xBB, 0x2F }.CopyTo(bank, 0x2000 + 0x11 * 3);
        new byte[] { 2, 0, 4, 0, 0, 4, 128, 1, 0xFA, 0xFF }.CopyTo(bank, 0x3B27);
        return bank;
    }

    private static byte[] PlacedLife()
    {
        byte[] actor = new byte[48];
        actor[0] = 1;
        BinaryPrimitives.WriteUInt16LittleEndian(actor.AsSpan(5), 848);
        new byte[] { 0xB0, 2, 4, 0x80, 0x34, 0xFA }.CopyTo(actor, 8);
        return actor;
    }

    [Theory]
    [InlineData(576, 705, 2656, false)]
    [InlineData(576, 704, 3040, true)]
    [InlineData(560, 704, 2492, false)]
    public void SetupUsesTheOldViewAndDoesNotClearMotion(ushort x, ushort y, int clocks, bool visible)
    {
        var slot = PlacedLife();
        slot[7] = 128;
        slot[26] = slot[28] = 11;
        slot[43] = 8;
        var bank = Script();
        var player = X2AirborneBusterWorkTests.Load(Initial()).Player;
        var setup = X2PlacedLifeWork.Visit(slot, bank, x, y, player, 16, Tile);
        Assert.Equal(clocks, setup.HandlerMasterCycles);
        Assert.Equal(visible, setup.Sprite.HasValue);
        Assert.Equal(11, slot[26]);
        Assert.Equal(11, slot[28]);
        Assert.Equal(8, slot[43]);
        var launch = X2PlacedLifeWork.Visit(slot, bank, x, y, player, 16, Tile);
        Assert.Equal(1494, launch.HandlerMasterCycles);
        Assert.Null(launch.Sprite);
        Assert.Equal(0u, BinaryPrimitives.ReadUInt32LittleEndian(slot.AsSpan(26)));
        var apex = X2PlacedLifeWork.Visit(slot, bank, x, y, player, 16, Tile);
        Assert.Equal(1326, apex.HandlerMasterCycles);
        Assert.Null(apex.Sprite);
        Assert.Equal(128, slot[7]);
        Assert.Equal(2, slot[2]);
    }

    [Theory]
    [InlineData(1, 133, 12496)]
    [InlineData(2, 125, 12526)]
    [InlineData(3, 131, 12430)]
    [InlineData(4, 123, 12378)]
    [InlineData(5, 135, 12586)]
    [InlineData(6, 131, 12586)]
    [InlineData(7, 127, 12586)]
    [InlineData(8, 123, 12564)]
    [InlineData(9, 133, 12516)]
    [InlineData(10, 129, 12516)]
    [InlineData(11, 125, 12516)]
    [InlineData(12, 121, 12494)]
    [InlineData(0x3B, 120, 12342)]
    public void DescentUsesTheFirstCenterProbeAndTheSlopeHandler(byte tile, ushort y, int cost)
    {
        var slot = PlacedLife();
        BinaryPrimitives.WriteUInt16LittleEndian(slot.AsSpan(5), 133);
        BinaryPrimitives.WriteUInt16LittleEndian(slot.AsSpan(8), 136);
        var player = X2AirborneBusterWorkTests.Load(Initial()).Player;
        player = player with { Motion = player.Motion with { XRaw = 70 << 8, YRaw = 98 << 8 } };
        var bank = Script();
        for (int i = 0; i < 3; i++) X2PlacedLifeWork.Visit(slot, bank, 0, 0, player, 16, Tile);
        var work = X2PlacedLifeWork.Visit(slot, bank, 0, 0, player, 16, (cx, cy) =>
        {
            Assert.Equal((134, 143), ((int)cx, (int)cy));
            return tile;
        });
        Assert.Equal(cost, work.HandlerMasterCycles);
        Assert.Equal(y, BinaryPrimitives.ReadUInt16LittleEndian(slot.AsSpan(8)));
        Assert.Equal(110, slot[7]);
        Assert.Equal(4, slot[43]);
        Assert.Equal(tile, slot[46]);
        Assert.Equal(y, work.Sprite!.Value.Y);
    }

    [Fact]
    public void AReusedFractionCrossesAnIntegerBeforeSupportAndFailuresLeaveTheSlotIntact()
    {
        var slot = PlacedLife();
        slot[7] = 128;
        var bank = Script();
        var player = X2AirborneBusterWorkTests.Load(Initial()).Player;
        for (int i = 0; i < 3; i++)
            X2PlacedLifeWork.Visit(slot, bank, 576, 699, player, 16, Tile);
        var before = (byte[])slot.Clone();
        Assert.Throws<NotSupportedException>(() =>
            X2PlacedLifeWork.Visit(slot, bank, 576, 699, player, 16, (_, _) => 0));
        Assert.Equal(before, slot);
        var nearby = player with { Motion = player.Motion with { XRaw = 848 << 8 } };
        Assert.Throws<NotSupportedException>(() => X2PlacedLifeWork.Visit(slot, bank, 576, 699, nearby, 16, Tile));
        Assert.Equal(before, slot);
        var falling = X2PlacedLifeWork.Visit(slot, bank, 576, 699, player, 16, Tile);
        Assert.Equal(12526, falling.HandlerMasterCycles);
        Assert.Equal(238, slot[7]);
        var support = X2PlacedLifeWork.Visit(slot, bank, 576, 699, player, 16, Tile);
        Assert.Equal(12624, support.HandlerMasterCycles);
        Assert.Equal(92, slot[7]);
        Assert.Equal(687, support.Sprite!.Value.Y);
        Assert.Equal(4, slot[2]);
    }

    // One controlled $80F8 start just before the marker. The two actors
    // are the reservations made by the preceding camera search.
    private static (X2NormalGameplayClock Game, X2AirborneBusterTask Task, X2NormalDisplayResult Result)
        Marker(byte[] image, int line, int horizontal)
    {
        var ram = Initial();
        const int p = X2SceneMemory.PlayerAddress;
        void Word(int address, int value) =>
            BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(address), (ushort)value);
        Word(0x1E5D, 576);
        Word(0x1E60, 705);
        Word(0x1E9D, 288);
        Word(0x1EA0, 352);
        ram[0x9CC] = 88;
        Word(p + 5, 704);
        Word(p + 8, 801);
        ram[p + 4] = 68;
        ram[p + 7] = 207;
        Word(p + 26, 376);
        Word(p + 28, 915);
        ram[p + 0x13] = 1;
        Word(p + 0x14, 0xA3D1);
        ram[p + 0x17] = ram[p + 0xA4] = 0x61;
        ram[p + 15] = 0x43;
        ram[p + 0x57] = 7;
        ram[p + 0x80] = 10;
        PlacedLife().CopyTo(ram, 0x1518);

        var task = new X2AirborneBusterTask(ram);
        var loader = new X2ObjectGraphicsLoader();
        loader.PostDisplaySignal();
        var clock = new SnesNtscCpuClock(line * 1364 + horizontal, horizontal, line);
        var game = X2NormalGameplayClock.FromInitialState(clock, loader, new(), ram, [0x40, 0x80, 0x20, 8, 4, 1]);
        var bounds = new X2CameraBoundsControl();
        bounds.Initialize(new(0, 6000, 0, 2000), new(0, 6000, 0, 2000));
        var items = ram.AsSpan(0x1518, 0x300);
        X2GraphicsTrigger[] locks = [new(0, 3, 0, 0, 832, 800, true, 0xFA39, 0)];
        Assert.NotNull(game.BeginDisplay(0xC100));
        var work = game.DispatchAirborneBuster(task, 0, Tile);
        var item = X2PlacedLifeWork.Visit(items[..48], image.AsSpan(0x2F * 0x8000, 0x8000),
            game.CameraX, game.CameraY, work.Player, 16, Tile);
        Assert.Null(item.Sprite);
        game.ResolvePlayer(0, 0, Tile, work.WeaponHandlers, work.EffectHandlers, pool1518: [item.HandlerMasterCycles]);
        game.TrackCamera(bounds);
        var placements = new X2TriggerPlacementBuffer(1);
        var result = game.CompleteDisplay(image, 1, [], locks, 16, 16, true, work.BeforePlayer, work.AfterPlayer,
            true, true, placements: placements, priorityCounts: work.PriorityCounts, itemSlots: items);
        Assert.Equal(0, placements.AllocationCount);
        Assert.Equal((180668, 204412), (game.Player.Motion.XRaw, game.Player.Motion.YRaw));
        Assert.Equal((577, 702), ((int)game.CameraX, (int)game.CameraY));
        return (game, task, result);
    }

    [CartridgeFact]
    public void AdjacentEntryPhasesInterruptTheNinthColumnWithoutReissuingTheShot()
    {
        var image = BootstrapGraphicsSource.ReadImage();
        var earlier = Marker(image, 14, 0);
        Assert.False(earlier.Result.Discarded);
        Assert.Null(earlier.Result.BlockedNmi);
        Assert.NotNull(earlier.Game.BeginDisplay(0xC100));

        foreach (var (h, entry, resume) in new[] { (1074, 307038, 0xDD1A), (1076, 307008, 0xDD18),
            (1098, 307030, 0xDD18), (1100, 307008, 0xDD15) })
        {
            var (game, task, result) = Marker(image, 40, h);
            var interrupt = result.BlockedNmi!.Value;
            Assert.True(result.Discarded);
            Assert.Equal(0x19, interrupt.CameraColumn);
            Assert.Equal(entry, interrupt.Entry);
            Assert.Equal((ushort)resume, interrupt.Continuation);
            long end = game.Clock.MasterCycles;
            var before = game.Player;
            ushort seed = game.Seed;
            Assert.Null(game.BeginDisplay(0));
            Assert.Equal(end, game.Clock.MasterCycles);
            Assert.Equal(seed, game.Seed);
            Assert.Equal(0xC100, game.Held);
            Assert.Equal(before, game.Player);
            Assert.Equal(7, task.WeaponMask);
            Assert.Equal(16, game.Loader.Queue.UsedUnits);
            Assert.NotNull(game.BeginDisplay(0xC100));
            var next = game.DispatchAirborneBuster(task, 0, Tile);
            Assert.Equal(3, next.Player.Arm.Charged7D);
            Assert.Equal(8, next.Player.Shot.Charge57);
            Assert.Equal((181044, 203625), (next.Player.Motion.XRaw, next.Player.Motion.YRaw));
        }
    }

    [CartridgeFact]
    public void CrossingTheColumnBeforeTheArmShotSelectsTheFirstVacancyAndRetriesBothStrips()
    {
        var bank = BootstrapGraphicsSource.ReadImage().AsSpan(0x29 * 0x8000, 0x8000);
        foreach (int occupied in new[] { 0, 1, 15, 16 })
        {
            var items = new byte[0x300];
            // These slots do not dispatch but their header words are occupied.
            for (int i = 0; i < occupied; i++)
                items[48 * i + 1] = 2;
            var before = new X2TriggerPlacementBuffer(0);
            int first = X2CameraEventScan.Measure(574, 709, 576, 705, bank, 1,
                placements: before, itemSlots: items);
            var gate = Assert.Single(before.Added);
            Assert.Equal(new X2GraphicsTrigger(0, 3, 0, 0, 832, 800, true, 0xFA39, 0), gate);
            Assert.Equal(occupied == 16 ? 24884 : 19664 + occupied * 174, first);
            Assert.Equal(occupied == 16 ? 3 : 2, before.AllocationCount);
            if (occupied == 16)
            {
                Assert.Equal(items, before.ItemSlots.ToArray());
                items[48 * 4 + 1] = 0;
            }
            else
            {
                before.ItemSlots.CopyTo(items);
                Assert.Equal(PlacedLife(), items.AsSpan(occupied * 48, 48).ToArray());
            }

            var after = new X2TriggerPlacementBuffer(before.OccupiedSlots);
            int second = X2CameraEventScan.Measure(576, 705, 577, 702, bank, 1, [gate.PlacementAddress],
                after, items);
            Assert.Equal(occupied == 16 ? 16716 : 14344, second);
            Assert.Empty(after.Added);
            if (occupied == 16)
                Assert.Equal(PlacedLife(), after.ItemSlots.Slice(4 * 48, 48).ToArray());
            else
                Assert.True(after.ItemSlots.IsEmpty);
        }
    }

    [CartridgeFact]
    public void RisingCameraAddsTheLifeAndLockBeforeTheArmShot()
    {
        var image = BootstrapGraphicsSource.ReadImage();
        RunAscent(image, movingLimit: false);
        RunAscent(image, movingLimit: true);
    }

    [CartridgeFact]
    public void HoppingOwnerAndHiddenShieldRunAfterTheAirborneShotAndLife()
    {
        var image = BootstrapGraphicsSource.ReadImage();
        RunAscent(image, movingLimit: false, includeHop: true);
        RunAscent(image, movingLimit: false, includeHop: true, clearFractions: true);
    }

    private static void RunAscent(byte[] image, bool movingLimit, bool includeHop = false, bool clearFractions = false)
    {
        var ram = Initial(clearFractions);
        var task = new X2AirborneBusterTask(ram);
        var loader = new X2ObjectGraphicsLoader();
        loader.PostDisplaySignal();
        var clock = new SnesNtscCpuClock(1364, 0, 1);
        var game = X2NormalGameplayClock.FromInitialState(clock, loader, new(), ram, [0x40, 0x80, 0x20, 8, 4, 1]);
        var bounds = new X2CameraBoundsControl();
        bounds.Initialize(new(0, 6000, 0, 2000), new(0, 6000, 0, movingLimit ? 0 : 2000));
        var items = new byte[0x300];
        X2GraphicsTrigger[] locks = [];
        string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x2-airborne-search.csv");
        var rows = File.ReadAllLines(path).Skip(1).ToArray();
        Assert.Equal(14, rows.Length);
        var encounter = includeHop ? new X2DiskBoyAscent(rows.Length, clearFractions) : null;

        for (int index = 0; index < rows.Length; index++)
        {
            // The cartridge reference is only an assertion. Drive each
            // caller from the previous visit and the held input alone.
            Assert.NotNull(game.BeginDisplay(0xC100));
            var timeline = new SnesNtscCpuClock(clock.MasterCycles, clock.HorizontalMasterCycles,
                clock.Scanline, clock.OddField);
            var work = game.DispatchAirborneBuster(task, 0, Tile);
            var counts = work.PriorityCounts.ToArray();
            var before = work.BeforePlayer.ToArray();
            int[] handlers = [];
            if (items[0] != 0)
            {
                var item = X2PlacedLifeWork.Visit(items.AsSpan(0, 48), image.AsSpan(0x2F * 0x8000, 0x8000),
                    game.CameraX, game.CameraY, work.Player, 16, Tile);
                handlers = [item.HandlerMasterCycles];
                if (item.Sprite is { } sprite)
                {
                    counts[1]++;
                    before = [sprite, .. before];
                }
            }
            var enemies = encounter?.Visit(index, work, game.CameraX, game.CameraY, Tile, ref before, counts);
            game.ResolvePlayer(0, 0, Tile, work.WeaponHandlers, work.EffectHandlers, pool1518: handlers, pool0D18: enemies);
            game.TrackCamera(bounds);
            var placements = new X2TriggerPlacementBuffer((ushort)locks.Length);
            var result = game.CompleteDisplay(image, 1, [], locks, 16, 16, true, before, work.AfterPlayer,
                true, true, placements: placements, priorityCounts: counts, itemSlots: items);
            Assert.False(result.Discarded);
            if (locks.Length != 0)
            {
                var trigger = Assert.Single(result.Triggers);
                Assert.False(trigger.Retired);
                Assert.Equal(0, trigger.BoundWrites);
                locks[0] = locks[0] with { Routine = 2 };
            }
            if (!placements.ItemSlots.IsEmpty)
            {
                Assert.Empty(locks);
                placements.ItemSlots.CopyTo(items);
                locks = [Assert.Single(placements.Added)];
                Assert.Equal(0xFA39, locks[0].PlacementAddress);
                Assert.Equal(0, locks[0].Slot);
            }
            else
                Assert.Empty(placements.Added);

            var row = rows[index].Split(',');
            int Number(int i) => int.Parse(row[i], CultureInfo.InvariantCulture);
            Assert.Equal(81 + Number(0), game.LogicCounter);
            Assert.Equal((Number(1), Number(2)), (game.Player.Motion.XRaw, game.Player.Motion.YRaw));
            Assert.Equal((Number(3), Number(4)), ((int)game.CameraX, (int)game.CameraY));
            Assert.Equal((Number(5), Number(6)), ((int)game.BackgroundX, (int)game.BackgroundY));
            Assert.Equal(Number(8), handlers.SingleOrDefault());
            var expectedCounts = Enumerable.Range(10, 6).Select(i => (byte)Number(i)).ToArray();
            if (includeHop) expectedCounts[2]++;
            Assert.Equal(expectedCounts, counts);
            Assert.Equal(Number(16), BinaryPrimitives.ReadUInt16LittleEndian(items.AsSpan(8)) * 256 + items[7]);
            Assert.Equal(Number(17), BinaryPrimitives.ReadInt16LittleEndian(items.AsSpan(28)));
            Assert.Equal(Number(18), BinaryPrimitives.ReadUInt16LittleEndian(items.AsSpan(20)));
            Assert.Equal(Number(19), items[19]);
            Assert.Equal(Number(20), items[23]);
            Assert.Equal(row[21], Convert.ToHexString(SHA256.HashData(items.AsSpan(0, 48))));
            Assert.Equal(movingLimit ? game.CameraY - 2 : 2000, bounds.Effective.MaxY);
            // $CE75..CF49. $E166 can move the limit without moving the
            // camera any differently. The CPU control checks both costs.
            timeline.AdvanceCpuWork((encounter?.Main(index) ?? Number(7)) + (movingLimit ? 236 : 0));
            Assert.Equal(timeline.MasterCycles, result.ArmorEntry);
            timeline.AdvanceCpuWork(796 + 2 * 740 + 42 + 46); // Two fixed slots, $CF4E, $9902.
            Assert.Equal(timeline.MasterCycles, result.EventScanEntry);
            Assert.Equal(1, game.Player.Arm.Active7E & 1);
            timeline.AdvanceCpuWork(Number(9) + 46 + 158 + 46); // $9F3E exits on +7E before the Start test.
            Assert.Equal(timeline.MasterCycles, result.HudEntry);
        }
    }
}
