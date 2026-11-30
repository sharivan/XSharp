using System.Collections.Immutable;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Menus;
using XSharp.Graphics.Snes;
using Xunit;

namespace XSharp.Tests;

public sealed class X2PauseMenuTests
{
    public sealed record NativeCase(string Name, string ExpectedBgraSha256, string OriginalPngSha256, X2PauseMenuView View);
    private static SnesMenuPackage Package()
    {
        using var stream = typeof(X2PauseMenuTests).Assembly.GetManifestResourceStream("Menus/X2/equipment.xmenu")!;
        return SnesMenuPackage.Load(stream);
    }
    [Theory]
    [InlineData("X1", 140, 280)]
    [InlineData("X2", 122, 244)]
    [InlineData("X3", 131, 262)]
    public void PackagedRestoreWorkloadsMatchBothNativeRepetitions(string game, int contexts, int repetitions)
    {
        using var package = typeof(X2PauseMenuTests).Assembly.GetManifestResourceStream($"Menus/{game}/equipment.xmenu")!;
        var timings = SnesMenuPackage.Load(package).Manifest.RestoreTimings;
        Assert.Equal(contexts, timings.Length);
        using var reader = new StreamReader(typeof(X2PauseMenuTests).Assembly.GetManifestResourceStream($"Fixtures/{game.ToLowerInvariant()}-restore-contexts.csv")!);
        _ = reader.ReadLine();
        int count = 0;
        while (reader.ReadLine() is { } line)
        {
            int[] row = line.Split(',').Select(int.Parse).ToArray();
            var timing = timings.Single(value => value.Stage == row[0] && value.ObjectTile == row[1] && value.BackgroundTile == row[2]);
            Assert.Equal(row[4], timing.RestoredAt);
            Assert.Equal(row[5], timing.RestoredAt + 1);
            count++;
        }
        Assert.Equal(repetitions, count);
    }

    [Fact]
    public void PackageRejectsAmbiguousOrInvalidRestoreWorkloads()
    {
        foreach (var timings in new SnesMenuRestoreTiming[][] { [new(4, 3, 0, 49), new(4, 3, 0, 50)],
            [new(4, -1, 0, 49)], [new(4, 3, 0, 255)], [new(4,3,0,49,125,0)],
            [new(4,3,0,49,0,188)], [new(4,3,0,49,125,124)], [new(0,0,0,49,125,188)], [null!] })
        {
            using var original = typeof(X2PauseMenuTests).Assembly.GetManifestResourceStream("Menus/X2/equipment.xmenu")!;
            using var copy = new MemoryStream();
            original.CopyTo(copy);
            using (var archive = new ZipArchive(copy, ZipArchiveMode.Update, true))
            {
                var entry = archive.GetEntry("manifest.json")!;
                SnesMenuManifest manifest;
                using (var bytes = entry.Open())
                    manifest = JsonSerializer.Deserialize<SnesMenuManifest>(bytes)!;
                entry.Delete();
                using var replacement = archive.CreateEntry("manifest.json").Open();
                JsonSerializer.Serialize(replacement, manifest with
                {
                    RestoreTimings = timings
                });
            }
            copy.Position = 0;
            Assert.Throws<InvalidDataException>(() => SnesMenuPackage.Load(copy));
        }
    }
    public static IEnumerable<object[]> Cases()
    {
        foreach (string name in new[] { "x2-native-menu-views.json", "x2-zero-parts-views.json" })
        {
            using var stream = typeof(X2PauseMenuTests).Assembly.GetManifestResourceStream("Fixtures/" + name)!;
            using var fixture = JsonDocument.Parse(stream);
            foreach (var item in fixture.RootElement.GetProperty("Cases").EnumerateArray())
                yield return [item.Deserialize<NativeCase>()!];
        }
    }
    [Fact]
    public void RecoveredPartsInvalidateCachedViewAndRejectUnknownFlags()
    {
        var view = new X2PauseMenuView();
        Assert.False(view.VisuallyEquals(view with
        {
            ZeroPartsMask = 1
        }));
        Assert.True(view.VisuallyEquals(view with
        {
            ZeroPartsMask = 0
        }));
        Assert.Throws<ArgumentException>(() => new X2PauseMenuRaster(Package()).Render(new uint[256 * 224], view with { ZeroPartsMask = 8 }));
    }
    [Theory, MemberData(nameof(Cases))]
    public void DisplayMatchesOriginalPixelsForInventoryArmorMetersAndCursor(NativeCase original)
    {
        uint[] pixels = new uint[256 * 224];
        new X2PauseMenuRaster(Package()).Render(pixels, original.View);
        Assert.Equal(original.ExpectedBgraSha256, Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(pixels.AsSpan()))));
    }
    [Fact]
    public void PackageChecksumsAndDuplicateEntryNamesAreEnforced()
    {
        using var original = typeof(X2PauseMenuTests).Assembly.GetManifestResourceStream("Menus/X2/equipment.xmenu")!;
        using var copy = new MemoryStream();
        original.CopyTo(copy);
        using (var archive = new ZipArchive(copy, ZipArchiveMode.Update, true))
        {
            var entry = archive.GetEntry("vram.bin")!;
            entry.Delete();
            using var bytes = archive.CreateEntry("vram.bin").Open();
            bytes.Write(new byte[65536]);
        }
        copy.Position = 0;
        Assert.Throws<InvalidDataException>(() => SnesMenuPackage.Load(copy));
        using var duplicate = new MemoryStream();
        using (var archive = new ZipArchive(duplicate, ZipArchiveMode.Create, true))
        {
            archive.CreateEntry("manifest.json");
            archive.CreateEntry("manifest.json");
        }
        duplicate.Position = 0;
        Assert.Throws<InvalidDataException>(() => SnesMenuPackage.Load(duplicate));
    }
    [Fact]
    public void NavigationSkipsLockedWeaponsAndClosingATankPreservesTheEquippedWeapon()
    {
        var view = new X2PauseMenuView { WeaponEnergy = [28, -1, -1, -1, 0, -1, -1, -1, -1, 7], TankEnergy = [14, 0, -1, -1] };
        var menu = new X2PauseMenuController();
        menu.Open(0);
        menu.Update(0x0800, view, false);
        Assert.Equal(10, menu.Cursor);
        menu.Update(0x0400, view, false);
        Assert.Equal(0, menu.Cursor);
        menu.Update(0x0400, view, false);
        Assert.Equal(1, menu.Cursor);
        menu.Update(0x0400, view, false);
        Assert.Equal(5, menu.Cursor);
        var close = menu.Update(0x1000, view, false);
        Assert.Equal(new(X2PauseMenuAction.Close, 5), close);
        menu.Update(0x0100, view, false);
        Assert.Equal(11, menu.Cursor);
        Assert.Equal(new(X2PauseMenuAction.UseTank, 0), menu.Update(0x4000, view, false));
        Assert.Equal(new(X2PauseMenuAction.Close, -1), menu.Update(0x1000, view, false));
        menu.Update(0x0200, view, false);
        Assert.Equal(5, menu.Cursor);
        menu.Update(0x0200, view, false);
        Assert.Equal(15, menu.Cursor);
        Assert.Equal(X2PauseMenuAction.ExitDenied, menu.Update(0x1000, view, false).Action);
        Assert.Equal(X2PauseMenuAction.ExitStage, menu.Update(0x1000, view, true).Action);
    }
    public static IEnumerable<object[]> NavigationCases()
    {
        using var reader = new StreamReader(typeof(X2PauseMenuTests).Assembly.GetManifestResourceStream("Fixtures/x2-native-menu-navigation.csv")!);
        _ = reader.ReadLine();
        int count = 0;
        while (reader.ReadLine() is { } line)
        {
            string[] row = line.Split(',');
            if (row[4] != "2")
                throw new InvalidDataException("Native cursor case left its active menu.");
            yield return [row[0], int.Parse(row[1]), ushort.Parse(row[5]), (int) double.Parse(row[3], System.Globalization.CultureInfo.InvariantCulture)];
            count++;
        }
        if (count != 288)
            throw new InvalidDataException("Incomplete X2 cursor table.");
    }
    [Theory, MemberData(nameof(NavigationCases))]
    public void CursorMatchesOriginalControllerAcrossAllRowsAndInventoryLayouts(string layout, int from, ushort pressed, int expected)
    {
        var view = new X2PauseMenuView
        {
            WeaponEnergy = Enumerable.Range(0, 10).Select(i => layout != "sparse" || i is 0 or 2 or 6 ? 28 : -1).ToImmutableArray(),
            TankEnergy = Enumerable.Range(0, 4).Select(i => layout == "no-tanks" ? -1 : layout == "sparse" ? i % 2 == 0 ? 0 : 7 : 14).ToImmutableArray()
        };
        var menu = new X2PauseMenuController();
        menu.Restore(new(from, from <= 10 ? from : 0));
        menu.Update(pressed, view, false);
        Assert.Equal(expected, menu.Cursor);
        var restored = new X2PauseMenuController();
        restored.RestoreCapture(menu.Capture());
        Assert.Equal(menu.Snapshot, restored.Snapshot);
    }
    [Theory]
    [InlineData(11, 0x0400, 13)]
    [InlineData(13, 0x0800, 11)]
    [InlineData(12, 0x0400, 14)]
    [InlineData(14, 0x0800, 12)]
    [InlineData(11, 0x0200, 5)]
    [InlineData(13, 0x0200, 5)]
    [InlineData(12, 0x0200, 11)]
    [InlineData(14, 0x0200, 13)]
    [InlineData(11, 0x0100, 12)]
    [InlineData(13, 0x0100, 14)]
    [InlineData(12, 0x0100, 15)]
    [InlineData(14, 0x0100, 15)]
    [InlineData(15, 0x0100, 5)]
    [InlineData(15, 0x0200, 11)]
    public void ReserveGridAndReturnColumnFollowOriginalBranches(int cursor, ushort pressed, int expected)
    {
        var view = new X2PauseMenuView { TankEnergy = [14, 0, 3, 1] };
        var menu = new X2PauseMenuController();
        menu.Restore(new(cursor, 5));
        Assert.Equal(0x1C, menu.Update(pressed, view, false).SoundCommand);
        Assert.Equal(expected, menu.Cursor);
        var restored = new X2PauseMenuController();
        restored.Restore(menu.Snapshot);
        Assert.Equal(menu.Snapshot, restored.Snapshot);
    }
}
