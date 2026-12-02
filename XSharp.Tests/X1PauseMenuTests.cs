using Moq;
using System.Collections.Immutable;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Menus;
using XSharp.Graphics.Snes;
using Xunit;

namespace XSharp.Tests;

public sealed class X1PauseMenuTests
{
    public sealed record NativeCase(string Name, string ExpectedBgraSha256, string OriginalPngSha256, X1PauseMenuView View);
    public static IEnumerable<object[]> Cases()
    {
        using var stream = typeof(X1PauseMenuTests).Assembly.GetManifestResourceStream("Fixtures/x1-native-menu-views.json")!;
        using var fixture = JsonDocument.Parse(stream);
        foreach (var item in fixture.RootElement.GetProperty("Cases").EnumerateArray())
            yield return [item.Deserialize<NativeCase>()!];
    }
    [Theory, MemberData(nameof(Cases))]
    public void NativeDisplayMatchesOriginalAcrossInventoryArmorMetersAndPreview(NativeCase original)
    {
        using var stream = typeof(X1PauseMenuTests).Assembly.GetManifestResourceStream("Menus/X1/equipment.xmenu")!;
        var raster = new X1PauseMenuRaster(SnesMenuPackage.Load(stream));
        uint[] pixels = new uint[256 * 224];
        raster.Render(pixels, original.View);
        Assert.Equal(original.ExpectedBgraSha256, Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(pixels.AsSpan()))));
    }
    public static IEnumerable<object[]> NavigationCases()
    {
        using var stream = typeof(X1PauseMenuTests).Assembly.GetManifestResourceStream("Fixtures/x1-native-menu-navigation.csv")!;
        using var reader = new StreamReader(stream);
        _ = reader.ReadLine();
        while (reader.ReadLine() is { } line)
        {
            string[] row = line.Split(',');
            ushort pressed = row[2] switch
            {
                "up" => 0x0800,
                "down" => 0x0400,
                "left" => 0x0200,
                "right" => 0x0100,
                "up-down" => 0x0C00,
                "left-right" => 0x0300,
                _ => throw new InvalidDataException("Unknown native input.")
            };
            if (row[4] != "4")
                throw new InvalidDataException("Original cursor case left its active menu phase.");
            yield return [row[0], int.Parse(row[1]), pressed, int.Parse(row[3])];
        }
    }
    [Theory, MemberData(nameof(NavigationCases))]
    public void CursorMatchesOriginalControllerBranches(string layout, int from, ushort pressed, int expected)
    {
        var view = new X1PauseMenuView
        {
            WeaponEnergy = Enumerable.Range(0, 8).Select(i => layout != "sparse" || i is 0 or 2 or 6 ? 28 : -1).ToImmutableArray(),
            TankEnergy = Enumerable.Range(0, 4).Select(i => layout == "no-tanks" ? -1 : layout == "sparse" ? i % 2 == 0 ? 0 : 7 : 14).ToImmutableArray()
        };
        var menu = new X1PauseMenuController();
        menu.Restore(new(from, from < 9 ? from : 0));
        menu.Update(pressed, view, false);
        Assert.Equal(expected, menu.Cursor);
        var restored = new X1PauseMenuController();
        restored.RestoreCapture(menu.Capture());
        Assert.Equal(menu.Snapshot, restored.Snapshot);
    }
    [Fact]
    public void X1MovesBeforeStartAndPreservesPreviewOnReserveOrExit()
    {
        var view = new X1PauseMenuView { Health = 1, WeaponEnergy = [28, 28, 28, 28, 28, 28, 28, 28], TankEnergy = [14, 14, 14, 14] };
        var menu = new X1PauseMenuController();
        Assert.Equal(new(NativePauseMenuAction.Close, 1, 0x2C), menu.Update(0x1400, view, false));
        Assert.Equal(1, menu.PreviewWeapon);
        menu.Restore(new(4, 4));
        menu.Update(0x0400, view, false);
        Assert.Equal(10, menu.Cursor);
        Assert.Equal(4, menu.PreviewWeapon);
        Assert.Equal(NativePauseMenuAction.UseTank, menu.Update(0x5000, view, false).Action);
        menu.Restore(new(4, 4));
        Assert.Equal(new(NativePauseMenuAction.ExitDenied, SoundCommand: 0x74, PrecedingSoundCommand: 0x2C), menu.Update(0x1100, view, false));
        menu.ReserveCompleted(0);
        Assert.Equal(0, menu.Cursor);
        Assert.Equal(4, menu.PreviewWeapon);
        menu.Update(0, view, false);
        Assert.Equal(4, menu.PreviewWeapon);
    }
    [Fact]
    public void OriginalX2MenuSnapshotRestoresThroughTheVersionedAdapter()
    {
        var engine = new Mock<BaseEngine>().Object;
        string old = JsonSerializer.Serialize(new
        {
            Version = 1,
            Name = "legacy-x2",
            Extensions = Array.Empty<object>(),
            Cursor = new X2PauseMenuController.State(11, 3),
            Bindings = new Dictionary<int, string>()
        });
        var hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(BaseEngine).GetMethod("RestoreNativePauseMenuSnapshot", hidden)!.Invoke(engine, [old]);
        Assert.Equal(OriginalGame.X2, engine.PauseMenu.SourceGame);
        var cursor = Assert.IsType<X2PauseMenuController>(typeof(BaseEngine).GetField("nativePauseController", hidden)!.GetValue(engine));
        Assert.Equal(new(11, 3), cursor.Snapshot);
        string current = (string) typeof(BaseEngine).GetMethod("CaptureNativePauseMenuSnapshot", hidden)!.Invoke(engine, null)!;
        using var document = JsonDocument.Parse(current);
        Assert.Equal(8, document.RootElement.GetProperty("Version").GetInt32());
    }
    public static IEnumerable<object[]> ReserveCases()
    {
        using var stream = typeof(X1PauseMenuTests).Assembly.GetManifestResourceStream("Fixtures/x1-native-menu-reserve.csv")!;
        using var reader = new StreamReader(stream);
        _ = reader.ReadLine();
        while (reader.ReadLine() is { } line)
        {
            int[] fields = line.Split(',').Select(int.Parse).ToArray();
            if (fields[3] != fields[4] || fields[5] != 4)
                throw new InvalidDataException("Unexpected original reserve gain/cadence.");
            yield return [fields[0], fields[3]];
        }
    }
    [Theory, MemberData(nameof(ReserveCases))]
    public void ActivationGainMatchesOriginalIndexedReadAcrossAllNonFullHealth(int health, int expected)
    {
        var view = new X1PauseMenuView
        {
            Health = health,
            HealthCapacity = 32,
            WeaponEnergy = [28, 28, 28, 28, 28, 28, 28, 28],
            TankEnergy = [14, 14, 14, 14]
        };
        Assert.Equal(expected, X1PauseMenuController.ReserveHealthPerStep(view));
    }
    [Fact]
    public void ActivationPreservesTheOriginalAliasToAnotherReserveOrWeaponEnergy()
    {
        var view = new X1PauseMenuView { Health = 12, TankEnergy = [14, -1, -1, -1] };
        Assert.Equal(1, X1PauseMenuController.ReserveHealthPerStep(view));
        Assert.Equal(2, X1PauseMenuController.ReserveHealthPerStep(view with
        {
            Health = 9,
            TankEnergy = [7, -1, -1, -1]
        }));
        Assert.Equal(2, X1PauseMenuController.ReserveHealthPerStep(view with
        {
            Health = 15,
            WeaponEnergy = [14, -1, -1, -1, -1, -1, -1, -1]
        }));
    }
}
