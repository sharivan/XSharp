using System.Reflection;
using System.Runtime.CompilerServices;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static X2CapsuleDialoguePresentation.Data FortressText()
    {
        var directory = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Capsules");
        using var source = File.OpenRead(Path.Combine(directory, "ArmorCapsuleDialogueX2.json"));
        return X2CapsuleDialoguePresentation.Read(source,
            File.ReadAllBytes(Path.Combine(directory, "ArmorCapsuleFontX2.bin")),
            File.ReadAllBytes(Path.Combine(directory, "ArmorCapsuleTextPaletteX2.bin")));
    }

    private static Stream FortressBank() =>
        typeof(CommonEnemyIntegrationTests).Assembly.GetManifestResourceStream("Objects/X2/FortressDialogue.bin")
        ?? throw new InvalidDataException("Missing X2 fortress text resource.");

    private void PrepareFortressText()
    {
        using var source = FortressBank();
        var data = FortressText();
        X2CapsuleDialoguePresentation.AddFortressMessages(data, source);
        // Keep the real glyphs, palette and programs. The in-memory engine
        // supplies a sheet in place of a device texture.
        var prepared = typeof(X2CapsuleDialoguePresentation).GetField("prepared",
            BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null);
        Assert.IsType<ConditionalWeakTable<BaseEngine, X2CapsuleDialoguePresentation.Data>>(prepared).Add(engine, data);
        PrepareFacingSprite<X2CapsuleDialogueHUD>(X2CapsuleDialoguePresentation.Key, "Dialogue", 1);
    }

    [Theory]
    [InlineData(0x38, 64, 38)]
    [InlineData(0x39, 90, 57)]
    [InlineData(0x3A, 76, 48)]
    public void X2FortressDialogueClearsBusyOneVisitBeforeFreeingItsSlot(byte id, int bytes, int startTicks)
    {
        PrepareX2CameraPool(true);
        Target();
        Assert.Null(X2FortressDialogue.Request(engine, id));
        PrepareFortressText();
        Assert.Equal(bytes, X2CapsuleDialoguePresentation.Get(engine).Programs[id].Length);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(5000 + i, out _));
        Assert.Null(X2FortressDialogue.Request(engine, id));
        Assert.False(X2FortressDialogue.Open(null));
        pool.Release(5000, new Vector(0, 0));
        var reference = X2FortressDialogue.Request(engine, id);
        Assert.True(X2FortressDialogue.Open(reference));
        var hud = Assert.IsType<X2CapsuleDialogueHUD>(reference!.Target);
        Assert.Same(hud, X2FortressDialogue.Request(engine, id)!.Target);
        Assert.False(pool.HasFree);
        hud.InputOverride = Keys.START;
        engine.CompleteGameplaySpawns();
        int visits = 0;
        while (X2FortressDialogue.Open(reference) && visits < 300)
        {
            StepCrystalRoom(hud);
            visits++;
        }
        // Three resource/initialization visits (one on spawn), 89 to
        // open, text starts on the 89th, one completion poll, 49 to close.
        Assert.Equal(2 + 89 + startTicks - 1 + 1 + 49, visits);
        Assert.False(X2FortressDialogue.Open(reference));
        Assert.Equal(X3CapsuleDialogueWindowControl.Phase.Cleanup, hud.WindowState!.Value.Phase);
        Assert.False(pool.HasFree);
        StepCrystalRoom(hud);
        Assert.True(hud.MarkedToRemove || !hud.Alive);
        Assert.True(pool.HasFree);
    }

    [Fact]
    public void X2FinalRoomMessagesCoexistWithCapsulesAndFortressDefeats()
    {
        using var source = GetType().Assembly.GetManifestResourceStream("Objects/X2/X2FinalDialogue.bin");
        if (source == null && !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2"))) return;
        Assert.NotNull(source);
        var data = FortressText();
        using var fortress = FortressBank();
        X2CapsuleDialoguePresentation.AddFortressMessages(data, fortress);
        int before = data.Programs.Count;
        X2CapsuleDialoguePresentation.AddFinalMessages(data, source);
        Assert.Equal(before + 8, data.Programs.Count);
        Assert.Equal(63, data.Programs[0x14].Length);
        Assert.Equal(new[] { 262, 364, 266, 408, 133, 336, 302 },
            Enumerable.Range(0x31, 7).Select(id => data.Programs[(byte)id].Length));
        Assert.Equal(64, data.Programs[0x38].Length);
        source.Position = 0;
        var bank = new byte[source.Length];
        source.ReadExactly(bank);
        bank[63] ^= 1;
        using var corrupt = new MemoryStream(bank);
        Assert.Throws<InvalidDataException>(() => X2CapsuleDialoguePresentation.AddFinalMessages(data, corrupt));
    }

    [Fact]
    public void X2FortressDialogueRejectsWrongProgramsAndOutOfRangeRequests()
    {
        using var source = FortressBank();
        var bank = new byte[230];
        source.ReadExactly(bank);
        bank[64] ^= 1;
        var data = FortressText();
        using var corrupt = new MemoryStream(bank);
        Assert.Throws<InvalidDataException>(() => X2CapsuleDialoguePresentation.AddFortressMessages(data, corrupt));
        Assert.Equal(5, data.Programs.Count);
        Assert.Throws<ArgumentOutOfRangeException>(() => X2FortressDialogue.Request(engine, 0x37));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2FortressDialogue.Request(engine, 0x3B));
    }
}
