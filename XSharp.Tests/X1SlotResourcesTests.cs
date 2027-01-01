using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.TurnCannon;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void SelectX1SlotResources(int stage, int selector)
    {
        var package = LevelPackage.Read(Path.Combine(NativeLevelAnimationTests.Root,
            "XSharp.LevelSandbox", "Assets", "Levels", "X1", $"{stage:D2}.xlevel"));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, package);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, package.Stage);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!.SetValue(engine,
            new LevelResourceState(selector, 0, 0));
    }

    [Fact]
    public void X1SlotResourcesUseOnlyPublishedStageAndSelectorRecords()
    {
        var path = Path.Combine(NativeLevelAnimationTests.Root, "docs", "parity", "native-object-programs", "x1.json");
        using var file = JsonDocument.Parse(File.ReadAllBytes(path));
        var root = file.RootElement;
        var sets = root.GetProperty("loadSets").EnumerateArray()
            .ToDictionary(row => row.GetProperty("address").GetString()!, row => row.GetProperty("records"));
        foreach (var stage in root.GetProperty("stages").EnumerateArray().Take(13))
        {
            int id = Convert.ToInt32(stage.GetProperty("stage").GetString(), 16);
            int group = 0;
            foreach (var address in stage.GetProperty("selectors").EnumerateArray())
            {
                foreach (int key in new[] { 0x1C, 0x25, 0x36, 0x3C, 0x49, 0x4A, 0x58, 0x61, 0x62, 0x7A, 0x7B, 0x85, 0x87, 0x92, 0x93, 0x9E })
                {
                    var entry = sets[address.GetString()!].EnumerateArray()
                        .SingleOrDefault(row => row.GetProperty("resource").GetString() == $"{key:X2}");
                    bool found = X1ObjectSlotResources.TryResolve(id, group, key, out var tile, out var flags);
                    Assert.Equal(entry.ValueKind != JsonValueKind.Undefined, found);
                    if (!found) continue;
                    int word = Convert.ToInt32(entry.GetProperty("destinationWord").GetString(), 16);
                    Assert.Equal((word >> 4) & 255, tile);
                    Assert.Equal(32 | word >> 12 | entry.GetProperty("adjustment").GetInt32() >> 3, flags);
                }
                group++;
            }
        }
        Assert.False(X1ObjectSlotResources.TryResolve(0, 256, 0x58, out _, out _));
        Assert.False(X1ObjectSlotResources.TryResolve(13, 0, 0x36, out _, out _));
    }

    [Theory]
    [InlineData(false, 6, 0xD0, 0x2B, 0x0A)]
    [InlineData(false, 7, 0x93, 0xC8, 0xCA)]
    [InlineData(true, 6, 0x93, 0xC8, 0xCA)]
    public void X1SlotResourcesRespectTheActorKeyAndExistingDispatch(
        bool active, int group, int tile, int flags, int saved)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        SelectX1SlotResources(0, group);
        var actor = new Jamminger { Index = 71 };
        var bank = SnesObjectPoolController.GetOrCreate(engine, 0xE68, 64, 15);
        byte[] record = new byte[64];
        record[0] = 1;
        record[1] = active ? (byte)2 : (byte)0;
        record[0x18] = 0x93;
        record[0x11] = 0xC8;
        record[0x33] = 0xCA;
        Assert.True(bank.TryRestoreUntilDeath(actor, 0xE68, record));
        X1ObjectSlotResources.Initialize(actor);
        Assert.Equal(tile, bank.Pool.ReadRetainedByte(actor.Index, 0x18));
        Assert.Equal(flags, bank.Pool.ReadRetainedByte(actor.Index, 0x11));
        Assert.Equal(saved, bank.Pool.ReadRetainedByte(actor.Index, 0x33));
    }

    [Theory]
    [InlineData(2, 1, false, 0x92, 0x9A, 0x28)]
    [InlineData(3, 7, false, 0x9E, 0xAC, 0x2C)]
    [InlineData(3, 7, true, 0x9E, 0xAC, 0x2C)]
    [InlineData(4, 1, false, 0x92, 0x9A, 0x68)]
    [InlineData(4, 1, true, 0x92, 0x9A, 0x28)]
    [InlineData(5, 8, false, 0x92, 0x9A, 0x28)]
    [InlineData(8, 2, true, 0x92, 0x9A, 0x28)]
    public void X1SlotResourcesUseTheCapsuleHeaderAndOnlyMirrorTheArmsWorldActor(
        int stage, int group, bool portrait, int key, int sheet, int flags)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        SelectX1SlotResources(stage, group);
        Entity actor = portrait
            ? new X1CapsulePortraitHUD { Index = 71, Stage = stage }
            : new X1ArmorCapsuleHologramEffect { Index = 71, Stage = stage };
        var bank = SnesObjectPoolController.GetOrCreate(engine, 0xE68, 64, 15);
        byte[] record = new byte[64];
        record[0] = 1;
        record[10] = 0x5C;
        record[11] = portrait ? (byte)1 : (byte)0;
        record[0x11] = 0xF3;
        Assert.True(bank.TryRestoreUntilDeath(actor, 0xE68, record));
        X1ObjectSlotResources.Initialize(actor);
        Assert.Equal(key, bank.Pool.ReadRetainedByte(actor.Index, 0x10));
        Assert.Equal(flags, bank.Pool.ReadRetainedByte(actor.Index, 0x11));
        Assert.Equal(4, bank.Pool.ReadRetainedByte(actor.Index, 0x12));
        Assert.Equal(sheet, bank.Pool.ReadRetainedByte(actor.Index, 0x16));
        Assert.Equal(0x20, bank.Pool.ReadRetainedByte(actor.Index, 0x18));
    }

    [Fact]
    public void X1SlotResourcesLeaveTheUntrackedPlayerPriorityBitAlone()
    {
        var (heart, _, bank) = SpawnX1Heart();
        SelectX1SlotResources(7, 7);
        bank.Pool.WriteRetainedByte(heart.Index, 0x11, 0x10);
        X1ObjectSlotResources.Initialize(heart);
        Assert.Equal(0x30, bank.Pool.ReadRetainedByte(heart.Index, 0x18));
        Assert.Equal(0x3F, bank.Pool.ReadRetainedByte(heart.Index, 0x11));
    }

    [Fact]
    public void X1SlotResourcesCopyMountedFacingWhenEachProjectileIsCreated()
    {
        var cannon = StartX1CannonVolley(8, 31, true);
        SelectX1SlotResources(7, 7);
        X1ObjectSlotResources.Initialize(cannon.Parent);
        X1ObjectSlotResources.Initialize(cannon);
        var rounds = engine.Entities.OfType<TurnCannonShot>().OrderBy(s => s.CameraEventSlotAddress).ToArray();
        Assert.Equal(2, rounds.Length);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        X1ObjectSlotResources.SetMountedFacing(cannon, Direction.LEFT);
        X1ObjectSlotResources.CopyToShot(cannon, rounds[0]);
        X1ObjectSlotResources.SetMountedFacing(cannon, Direction.RIGHT);
        X1ObjectSlotResources.CopyToShot(cannon, rounds[1]);
        Assert.Equal(0x6B, pool.ReadRetainedByte(rounds[0].Index, 0x11));
        Assert.Equal(0x2B, pool.ReadRetainedByte(rounds[1].Index, 0x11));
        Assert.All(rounds, shot => Assert.Equal(0xE0, pool.ReadRetainedByte(shot.Index, 0x18)));
    }
}
