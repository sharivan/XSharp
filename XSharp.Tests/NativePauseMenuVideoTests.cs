using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Menus;
using XSharp.Graphics.Snes;
using Xunit;

namespace XSharp.Tests;

public sealed class NativePauseMenuVideoTests
{
    [Theory]
    [InlineData("X1"), InlineData("X2"), InlineData("X3")]
    public void ConsecutiveNavigationFramesMatchOriginalCpuAndNmiImages(string game)
    {
        using var fixture = typeof(NativePauseMenuVideoTests).Assembly.GetManifestResourceStream($"Fixtures/Profiles/{game.ToLowerInvariant()}-native-menu-navigation-video.json")!;
        using var json = JsonDocument.Parse(fixture);
        using var encoded = typeof(NativePauseMenuVideoTests).Assembly.GetManifestResourceStream($"Menus/{game}/equipment.xmenu")!;
        var package = SnesMenuPackage.Load(encoded);
        var source = json.RootElement.GetProperty("InitialView");
        NativePauseMenuView initial = game switch
        {
            "X1" => source.Deserialize<X1PauseMenuView>()!,
            "X2" => source.Deserialize<X2PauseMenuView>()!,
            _ => source.Deserialize<X3PauseMenuView>()!
        };
        INativePauseMenuController controller = game switch
        {
            "X1" => new X1PauseMenuController(),
            "X2" => new X2PauseMenuController(),
            _ => new X3PauseMenuController()
        };
        INativePauseMenuRaster raster = game switch
        {
            "X1" => new X1PauseMenuRaster(package),
            "X2" => new X2PauseMenuRaster(package),
            _ => new X3PauseMenuRaster(package)
        };
        controller.Open(0);
        var video = new NativePauseMenuVideo(new(initial, true, 15), new(initial, true, 15));
        uint[] pixels = new uint[256 * 224];
        int count = 0;
        foreach (var frame in json.RootElement.GetProperty("Frames").EnumerateArray())
        {
            video.Advance();
            controller.Update(frame.GetProperty("Pressed").GetUInt16(), initial, false);
            Assert.Equal(frame.GetProperty("CpuCursor").GetInt32(), controller.Cursor);
            video.Queue(new(initial with
            {
                Cursor = controller.Cursor,
                PreviewWeapon = controller.PreviewWeapon
            }, true, 15));
            raster.Render(pixels, video.Front.View);
            string actual = Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(pixels.AsSpan())));
            string expected = frame.GetProperty("ExpectedBgraSha256").GetString()!;
            Assert.True(actual == expected, $"{game} navigation NMI {frame.GetProperty("Index")}: {actual}");
            // Use the same typed view payloads as the engine's save envelope.
            NativePauseMenuVideo.Frame Copy(NativePauseMenuVideo.Frame state) => new(
                (NativePauseMenuView) JsonSerializer.Deserialize(JsonSerializer.Serialize(state.View, state.View.GetType()), state.View.GetType())!, state.ShowsEquipment, state.Brightness);
            video = new(Copy(video.Front), Copy(video.Queued));
            count++;
        }
        Assert.Equal(15, count);
    }
    [Fact]
    public void X2ImmediateCloseKeepsThePublishedWindowWhileItsPaletteAndFadeAdvance()
    {
        using var fixture = typeof(NativePauseMenuVideoTests).Assembly.GetManifestResourceStream("Fixtures/Profiles/x2-native-menu-navigation-video.json")!;
        using var json = JsonDocument.Parse(fixture);
        using var encoded = typeof(NativePauseMenuVideoTests).Assembly.GetManifestResourceStream("Menus/X2/equipment.xmenu")!;
        var initial = json.RootElement.GetProperty("InitialView").Deserialize<X2PauseMenuView>()!;
        var raster = new X2PauseMenuRaster(SnesMenuPackage.Load(encoded));
        var menu = new X2PauseMenuController();
        menu.Open(0);
        var video = new NativePauseMenuVideo(new(initial, true, 15), new(initial, true, 15));
        var clock = new NativePauseMenuClock(NativePauseMenuTiming.X2);
        clock.Restore(new(NativePauseMenuPhase.Active, 1));
        uint[] pixels = new uint[256 * 224];
        int count = 0;
        foreach (var frame in json.RootElement.GetProperty("ClosingFrames").EnumerateArray())
        {
            video.Advance();
            clock.Advance();
            if (clock.AcceptsMenuInput)
            {
                var result = menu.Update(frame.GetProperty("Pressed").GetUInt16(), initial, false);
                if (result.Action == X2PauseMenuAction.Close)
                    clock.Close();
            }
            Assert.Equal(frame.GetProperty("CpuCursor").GetInt32(), menu.Cursor);
            video.Queue(new(initial with
            {
                Cursor = menu.Cursor,
                PreviewWeapon = menu.PreviewWeapon
            }, clock.ShowsEquipment, clock.Brightness),
                updateHdma: clock.Phase == NativePauseMenuPhase.Active);
            raster.Render(pixels, (X2PauseMenuView) video.Front.View);
            SnesMasterBrightness.Apply(pixels, video.Front.Brightness);
            Assert.Equal(frame.GetProperty("ExpectedBgraSha256").GetString(), Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(pixels.AsSpan()))));
            count++;
        }
        Assert.Equal(6, count);
    }
    [Fact]
    public void CpuWritesWaitForTheFollowingNmiAndReserveReturnWaitsForItsWindowCommand()
    {
        var original = new X1PauseMenuView { Health = 10, Cursor = 10, TankEnergy = [0, 0, 0, 0] };
        var video = new NativePauseMenuVideo(new(original, true, 15), new(original, true, 15));
        var next = original with
        {
            Health = 11,
            TankEnergy = [14, 0, 0, 0]
        };
        video.Queue(new(next, true, 13));
        Assert.Equal(10, video.Front.View.Health);
        Assert.Equal(15, video.Front.Brightness);
        video.Advance();
        Assert.Equal(11, video.Front.View.Health);
        Assert.Equal(13, video.Front.Brightness);
        video.Queue(new(next with
        {
            Cursor = 0
        }, true, 15), retainQueuedCursor: true);
        video.Advance();
        Assert.Equal(10, video.Front.View.Cursor);
        video.Queue(new(next with
        {
            Cursor = 0
        }, true, 15));
        video.Advance();
        Assert.Equal(0, video.Front.View.Cursor);
        var restored = new NativePauseMenuVideo(video.Front, video.Queued);
        Assert.Equal(video.Front, restored.Front);
    }
    [Fact]
    public void VideoFramesRejectMixedFamiliesAndInvalidBrightness()
    {
        Assert.Throws<ArgumentException>(() => new NativePauseMenuVideo(new(new X1PauseMenuView(), true, 15), new(new X2PauseMenuView(), true, 15)));
        Assert.Throws<ArgumentException>(() => new NativePauseMenuVideo(new(new X1PauseMenuView(), true, 16), new(new X1PauseMenuView(), true, 15)));
    }
    [Fact]
    public void NativeX1NavigationTestsOwnershipAndSixLowBitsRatherThanOnlyMeterUnits()
    {
        var menu = new X1PauseMenuController();
        menu.Open(0);
        var view = new X1PauseMenuView { NativeTankBytes = [128, 128, 240, 0] };
        menu.Update(0x0800, view, false);
        Assert.Equal(12, menu.Cursor);
        Assert.Equal(2, X1PauseMenuController.ReserveHealthPerStep(view with
        {
            Health = 10,
            NativeTankBytes = [127, 128, 128, 128]
        }));
    }
}
