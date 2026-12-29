using System.Text.Json.Nodes;
using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X1DRexResourceTests
{
    [Fact]
    public void HeadAndBlastShareTheStageElevenDirectory()
    {
        using var stream = typeof(DRexRoom).Assembly.GetManifestResourceStream("X1Fortress.A0.bin");
        Assert.NotNull(stream);
        X1OceanArtTests.CompareArt(stream, 11, 0xA0, 0x98, 0x1DA, 25, maxWidth: 128);
    }

    [Fact]
    public void EveryLowNibbleOfEveryChoiceAndRepeatRowMatchesTheSource()
    {
        var rom = RomImage.Load(Path.Combine(NativeLevelAnimationTests.Root, "XSharp", "Assets", "ROMs", "ShittyDash.mmx"));
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", rom.Sha1);
        for (int draw = 0; draw < 256; draw++)
        {
            int column = draw & 15;
            for (int row = 0; row < 6; row++)
                Assert.Equal(rom.Number(0x86D5B3 + 16 * row + column), 2 * (int)DRexHeadControl.Pick(row, draw));
            for (int row = 0; row < 3; row++)
                Assert.Equal(rom.Number(0x86D613 + 16 * row + column), DRexHeadControl.Repeat(row, draw) ? 6 : 12);
        }
        Assert.Equal(rom.Read(0x86F013, 30), DRexHead.Damage.ToArray());
    }
}

public partial class CommonEnemyIntegrationTests
{
    private DRexRoom PrepareDRex(bool alias, bool slots)
    {
        var stage = LevelPackage.Read(Path.Combine(NativeLevelAnimationTests.Root,
            "XSharp.LevelSandbox", "Assets", "Levels", "X1", "11.xlevel"));
        var row = stage.Entries["events/native.json"][88];
        Assert.Equal(3, row.GetProperty("type").GetInt32());
        Assert.Equal(0x62, row.GetProperty("id").GetInt32());
        Assert.Equal(0, row.GetProperty("subtype").GetInt32());
        Assert.Equal(4576, row.GetProperty("x").GetInt32());
        Assert.Equal(640, row.GetProperty("y").GetInt32());
        var original = Assert.Single(stage.Entries["entities/entities.json"].EnumerateArray().Where(element =>
            element.GetProperty("ClassName").GetString() == "original_object" &&
            element.GetProperty("Properties").GetProperty("id").GetInt32() == 0x62));
        var placement = JsonNode.Parse(original.GetRawText())!;
        if (alias) placement["ClassName"] = "boss_drex";
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X1";
        fixture["level.json"]["stageId"] = 11;
        fixture["events/native.json"] = new JsonArray(JsonNode.Parse(row.GetRawText()));
        fixture["entities/entities.json"] = new JsonArray(placement);
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        Set("customLevel", new JsonLevelLoader(package));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, package.Stage);
        PrepareEventSpawning();
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = new Box(0, 0, 4800, 1024);
        engine.UseOriginalObjectSlots = slots;
        engine.Content.RegisterModule(new X1BossesModule());
        Assert.Equal(typeof(DRexRoom), engine.Content.GetDefaultActorType(OriginalGame.X1, 0x62));
        Assert.Equal(typeof(RangdaRoom), engine.Content.GetDefaultActorType(OriginalGame.X1, 0x5D));
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareFacingSprite<DRexHead>(DRexRoom.Sheet, "Original", 25);
        Get<Dictionary<string, int>>("precachedPalettesByName")[DRexRoom.Sheet] = 0;
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(DRexRoom), typeof(DRexShot) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Target().Origin = (4432, 688);
        foreach (var apply in LevelEntityLoader.Prepare(package)) apply(engine);
        var room = Assert.IsType<DRexRoom>(engine.Boss);
        Assert.Same(room, Assert.Single(engine.Entities.OfType<DRexRoom>()));
        Assert.Equal(new Vector(4576, 640), room.Origin);
        Assert.Same(room, room.HealthHUD.Boss);
        Assert.Empty(engine.Entities.OfType<DRexHead>());
        return room;
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void X1DRexCreatesTheHeadOnlyAfterBothBackgroundPasses(bool alias, bool slots)
    {
        var room = PrepareDRex(alias, slots);
        room.Spawn();
        engine.spawnedEntities.Remove(room);
        FinishSpawn(room);
        Assert.True(engine.Player.InputLocked);
        Assert.False(room.HealthHUD.Visible);
        Assert.True(room.ControlsDoorIntroduction);
        for (int pass = 0; pass < 2; pass++)
        {
            TickFortress(room);
            Assert.Equal(256, room.Platform.Height);
            Assert.Equal(new Vector(pass == 0 ? 722 : 978, 408), room.BackgroundCameraPosition);
            for (int i = 1; i <= 16; i++)
            {
                TickFortress(room);
                Assert.Equal(256 - 16 * i, room.Platform.Height);
                Assert.Null(room.Head);
            }
        }
        TickFortress(room);
        Assert.Equal(slots ? 0x0E68 : 0, room.Slot);
        var head = Assert.Single(engine.Entities.OfType<DRexHead>());
        Assert.Same(head, room.Head);
        Assert.Equal(slots ? 0x0EA8 : 0, head.Slot);
        Assert.True(head.InitializeInCurrentUpdate);
        Assert.Equal(new Vector(4544, 488), head.Origin);
        Assert.Equal(room.Origin, head.Origin);
    }

    [Fact]
    public void X1DRexNeverStepsAnUnrelatedActorWhenThePartnerSlotIsUnavailable()
    {
        var room = PrepareDRex(false, true);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15).Pool;
        for (int i = 0; i < 14; i++)
            Assert.True(pool.TryAllocate(1000 + i, out _));
        room.Spawn();
        engine.spawnedEntities.Remove(room);
        FinishSpawn(room);
        TickFortress(room, 35);
        Assert.Equal(0x11E8, room.Slot);
        Assert.Null(room.Head);
        Assert.Equal(LowerAction.Align, room.Platform.Action);
        TickFortress(room);
        Assert.Null(room.Head);
        Assert.True(engine.Player.InputLocked);
        Assert.Equal(0, pool.FreeCount);
        // An earlier free record will not run a second time on allocation.
        // Recovery from the undefined native link is a managed safety rule.
        var fraction = new Vector(FixedSingle.FromSubpixels(0x7F), FixedSingle.FromSubpixels(0x80));
        pool.Release(1001, fraction);
        TickFortress(room);
        Assert.Equal(0, pool.FreeCount);
        var head = Assert.Single(engine.Entities.OfType<DRexHead>());
        Assert.False(head.InitializeInCurrentUpdate);
        Assert.True(head.ControllerPriority < room.ControllerPriority);
        Assert.Equal(0x0EA8, head.Slot);
        Assert.Equal(room.Origin + fraction, head.Origin);
        Assert.True(pool.TryGetOwnedSlot(1000, out var first));
        Assert.Equal(0x0E68, first.Address);
    }
}
