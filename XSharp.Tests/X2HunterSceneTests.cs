using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0x1A, 63)]
    [InlineData(0x1B, 79)]
    [InlineData(0x1C, 60)]
    [InlineData(0x1D, 74)]
    [InlineData(0x1E, 121)]
    [InlineData(0x1F, 87)]
    [InlineData(0x2D, 37)]
    [InlineData(0x2E, 37)]
    [InlineData(0x2F, 37)]
    public void X2HunterMessageUsesTheSharedWindowAndReleasesOneVisitAfterTheBusyBit(byte id, int length)
    {
        PrepareX2CameraPool(true);
        Target();
        Assert.Null(X2CapsuleDialogueHUD.RequestFortressMessage(engine, id));
        PrepareFortressText();
        var data = X2CapsuleDialoguePresentation.Get(engine);
        X2CapsuleDialoguePresentation.AddHunterMessages(data);
        if (!X2HunterScene.Available)
        {
            Assert.False(File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")));
            Assert.Null(X2CapsuleDialogueHUD.RequestFortressMessage(engine, id));
            return;
        }
        Assert.Equal(length, data.Programs[id].Length);
        Assert.Equal(17, data.Programs.Count);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int n = 0; n < 40; n++) Assert.True(pool.TryAllocate(5000 + n, out _));
        Assert.Null(X2CapsuleDialogueHUD.RequestFortressMessage(engine, id));
        pool.Release(5017, new Vector(0, 0));
        var reference = X2CapsuleDialogueHUD.RequestFortressMessage(engine, id);
        Assert.True(X2FortressDialogue.Open(reference));
        var hud = Assert.IsType<X2CapsuleDialogueHUD>(reference!.Target);
        Assert.Same(hud, X2FortressDialogue.Request(engine, 0x38)!.Target);
        Assert.Equal(id, hud.InitialMessageId);
        hud.InputOverride = Keys.START;
        engine.CompleteGameplaySpawns();
        for (int n = 0; X2FortressDialogue.Open(reference) && n < 400; n++)
            StepCrystalRoom(hud);
        Assert.False(X2FortressDialogue.Open(reference));
        Assert.Equal(X3CapsuleDialogueWindowControl.Phase.Cleanup, hud.WindowState!.Value.Phase);
        Assert.False(pool.HasFree);
        StepCrystalRoom(hud);
        Assert.True(hud.MarkedToRemove || !hud.Alive);
        Assert.True(pool.HasFree);
    }

    [Fact]
    public void X2HunterMessagesKeepTheAdjacentRangesSeparate()
    {
        // Final Stage supplies $14 and $31..37 separately. These IDs are
        // valid scene requests, but the hunter bank must not serve them.
        foreach (byte id in new byte[] { 0x14, 0x31, 0x32, 0x33, 0x34, 0x35, 0x36, 0x37 })
        {
            Assert.False(X2CapsuleDialoguePresentation.IsHunterMessage(id));
            Assert.Null(X2CapsuleDialogueHUD.RequestFortressMessage(engine, id));
        }
        foreach (byte id in new byte[] { 0x13, 0x15, 0x19, 0x20, 0x2C, 0x3B })
            Assert.Throws<ArgumentOutOfRangeException>(() => X2CapsuleDialogueHUD.RequestFortressMessage(engine, id));
    }

    [Fact]
    public void X2FinalStageKeepsAbsoluteStripsAndRelativeGateCommandsSeparate()
    {
        if (!X2HunterScene.Available)
        {
            Assert.False(File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")));
            return;
        }

        var file = Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2");
        var rom = File.Exists(file) ? File.ReadAllBytes(file) : null;
        Assert.True(X2HunterScene.FinalStage(7).IsEmpty);
        Assert.True(X2HunterScene.FinalStage(14).IsEmpty);
        int[] counts = [17, 24, 14, 13, 1, 3];
        for (int command = 8; command <= 13; command++)
        {
            var cells = X2HunterScene.FinalStage(command);
            Assert.Equal(counts[command - 8], cells.Length);
            if (rom == null) continue;
            var writes = XSharp.MegaEDX.Mmx2MapRecipes.ReadForeground(rom, 5, command);
            Assert.Equal(writes.Length, cells.Length);
            for (int i = 0; i < writes.Length; i++)
            {
                Assert.Equal(new Vector(writes[i].X, writes[i].Y), cells[i].Position);
                Assert.Equal(writes[i].Map, cells[i].Map);
            }
        }
        Assert.Equal(new Vector(3600, 3328), X2HunterScene.FinalStage(10)[0].Position);
        Assert.Equal(new Vector(0, 32), X2HunterScene.FinalStage(13)[2].Position);
    }

    [Fact]
    public void X2HunterReleasesEightIndependentCameraRangesAndSixtyForegroundCells()
    {
        if (!X2HunterScene.Available)
        {
            Assert.False(File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")));
            Assert.True(X2HunterScene.Exit(1).IsEmpty);
            Assert.True(X2HunterScene.CrabEntrance.IsEmpty);
            return;
        }
        var targets = new (int left, int right, int top, int bottom, int cells)[]
        {
            (3328, 3840, 512, 512, 6),
            (2304, 2816, 1024, 1024, 6),
            (3072, 3328, 512, 1280, 3),
            (1024, 2560, 1024, 1024, 9),
            (3584, 5632, 1536, 1536, 12),
            (1536, 2304, 512, 512, 9),
            (0, 1280, 4608, 4608, 6),
            (2560, 3840, 512, 512, 9)
        };
        int count = 0;
        for (int stage = 1; stage <= 8; stage++)
        {
            var (left, right, top, bottom, cells) = targets[stage - 1];
            var bounds = X2HunterScene.ReleasedBounds(stage);
            Assert.Equal(new Box(left, top, right - left + 256, bottom - top + 224), bounds);
            var maps = X2HunterScene.Exit(stage);
            Assert.Equal(cells, maps.Length);
            foreach (var cell in maps)
            {
                Assert.Equal(0, cell.Position.X.Floor() & 15);
                Assert.Equal(0, cell.Position.Y.Floor() & 15);
            }
            count += maps.Length;
        }
        Assert.Equal(60, count);
        foreach (int stage in new[] { -1, 0, 9, 10, 12 })
        {
            Assert.Equal(Box.EMPTY_BOX, X2HunterScene.ReleasedBounds(stage));
            Assert.True(X2HunterScene.Exit(stage).IsEmpty);
        }

        var bridge = X2HunterScene.CrabEntrance;
        Assert.Equal(8, bridge.Length);
        for (int i = 0; i < bridge.Length; i++)
            Assert.Equal(new Vector(3168 + i * 16, 704), bridge[i].Position);
    }
}
