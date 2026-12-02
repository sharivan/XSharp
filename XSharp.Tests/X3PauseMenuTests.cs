using System.Collections.Immutable;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Menus;
using XSharp.Graphics.Snes;
using Xunit;

namespace XSharp.Tests;

public sealed class X3PauseMenuTests
{
    public sealed record NativeCase(string Name, string ExpectedBgraSha256, string OriginalPngSha256, X3PauseMenuView View);
    public static IEnumerable<object[]> Cases()
    {
        using var stream = typeof(X3PauseMenuTests).Assembly.GetManifestResourceStream("Fixtures/x3-native-menu-views.json")!;
        using var fixture = JsonDocument.Parse(stream);
        foreach (var item in fixture.RootElement.GetProperty("Cases").EnumerateArray())
            yield return [item.Deserialize<NativeCase>()!];
    }
    [Theory, MemberData(nameof(Cases))]
    public void NativeDisplayMatchesOriginalAcrossInventoryArmorMetersAndPreview(NativeCase original)
    {
        using var stream = typeof(X3PauseMenuTests).Assembly.GetManifestResourceStream("Menus/X3/equipment.xmenu")!;
        var raster = new X3PauseMenuRaster(SnesMenuPackage.Load(stream));
        uint[] pixels = new uint[256 * 224];
        raster.Render(pixels, original.View);
        Assert.Equal(original.ExpectedBgraSha256, Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(pixels.AsSpan()))));
    }
    public static IEnumerable<object[]> NavigationCases()
    {
        using var stream = typeof(X3PauseMenuTests).Assembly.GetManifestResourceStream("Fixtures/x3-native-menu-navigation.csv")!;
        using var reader = new StreamReader(stream);
        _ = reader.ReadLine();
        while (reader.ReadLine() is { } line)
        {
            string[] row = line.Split(',');
            ushort pressed = ushort.Parse(row[5], System.Globalization.CultureInfo.InvariantCulture);
            if (row[4] != "2")
                throw new InvalidDataException("Original cursor case left its active menu phase.");
            yield return [row[0], int.Parse(row[1]), pressed, (int) double.Parse(row[3], System.Globalization.CultureInfo.InvariantCulture)];
        }
    }
    [Theory, MemberData(nameof(NavigationCases))]
    public void CursorMatchesOriginalControllerBranches(string layout, int from, ushort pressed, int expected)
    {
        var view = new X3PauseMenuView
        {
            WeaponEnergy = Enumerable.Range(0, 9).Select(i => layout != "sparse" || i is 0 or 2 or 6 ? 28 : -1).ToImmutableArray(),
            TankEnergy = Enumerable.Range(0, 4).Select(i => layout == "no-tanks" ? -1 : layout == "sparse" ? i % 2 == 0 ? 0 : 7 : 14).ToImmutableArray()
        };
        var menu = new X3PauseMenuController();
        menu.Restore(new(from, from < 10 ? from : 0));
        menu.Update(pressed, view, false);
        Assert.Equal(expected, menu.Cursor);
        var restored = new X3PauseMenuController();
        restored.RestoreCapture(menu.Capture());
        Assert.Equal(menu.Snapshot, restored.Snapshot);
    }

    [Fact]
    public void X3DisablesZeroAndPrioritizesStartOverNavigation()
    {
        var menu = new X3PauseMenuController();
        menu.Open(0);
        var view = new X3PauseMenuView { Health = 1, WeaponEnergy = [28, 28, 28, 28, 28, 28, 28, 28, 28], TankEnergy = [14, 0, -1, -1] };
        Assert.Equal(NativePauseMenuAction.None, menu.Update(0x0030, view, true).Action);
        Assert.Equal(0, menu.Cursor);
        Assert.Equal(NativePauseMenuAction.Close, menu.Update(0x1400, view, true).Action);
        Assert.Equal(0, menu.Cursor);
        menu.Update(0x0100, view, false);
        Assert.Equal(11, menu.Cursor);
        Assert.Equal(NativePauseMenuAction.UseTank, menu.Update(0x4000, view, false).Action);
        menu.Update(0x0100, view, false);
        Assert.Equal(12, menu.Cursor);
        Assert.Equal(NativePauseMenuAction.None, menu.Update(0x4000, view, false).Action);
        menu.Update(0x0100, view, false);
        Assert.Equal(15, menu.Cursor);
        Assert.Equal(0x5A, menu.Update(0x1000, view, false).SoundCommand);
        Assert.Equal(NativePauseMenuAction.ExitStage, menu.Update(0x1000, view, true).Action);
    }
    [Fact]
    public void RideArmorInventoryChangesDisplayIdentityAndPersistsInSession()
    {
        var view = new X3PauseMenuView();
        Assert.False(view.VisuallyEquals(view with
        {
            RideArmorMask = 1
        }));
        var manager = new XSharp.Engine.Games.CampaignGameManager("fixture", [new XSharp.Engine.Levels.LevelDefinition("stage", () => new MemoryStream())], "stage");
        manager.Context.RideArmors = XSharp.Engine.Games.RideArmorModels.Hawk | XSharp.Engine.Games.RideArmorModels.Frog;
        string saved = manager.CaptureState();
        manager.Context.RideArmors = 0;
        manager.RestoreState(saved);
        Assert.Equal(XSharp.Engine.Games.RideArmorModels.Hawk | XSharp.Engine.Games.RideArmorModels.Frog, manager.Context.RideArmors);
        manager.Context.RideArmors = (XSharp.Engine.Games.RideArmorModels) 16;
        Assert.Throws<InvalidDataException>(() => manager.Context.Validate());
    }
}
