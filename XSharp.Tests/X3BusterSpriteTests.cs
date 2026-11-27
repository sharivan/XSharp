using System.Text.Json;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X3BusterSpriteTests
{
    [Fact]
    public void OriginalChargedAndCombinedImagesSelectTheirOwnNativeFramesAndPaletteGroups()
    {
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures", "Armor", "x3-buster-weapon-sprites.json")));
        var frames = source.RootElement.GetProperty("frames").EnumerateArray().ToArray();
        Assert.Equal(17, frames.Length);
        foreach (var frame in frames)
        {
            var row = frame.GetProperty("capture");
            byte N(string key) => byte.Parse(row.GetProperty(key).GetString()!);
            byte id = N("id"), image = N("image"), variant = N("variant");
            int? actual = id == 52 ? image - 12 : id == 3
                ? NativeX3Buster.NativePresentationImage(new(id, 2, 2, 0, true, 2, 0, image, 1, 0))
                : X3CrossShotWeapon.NativePresentationImage(new(id, variant, 2, 2, 0, 0, N("sheet"), 2, 0, image, 1));
            Assert.Equal(frame.GetProperty("index").GetInt32(), actual);
            if (id == 32) Assert.Equal(variant <= 2 ? 3 : 2, (N("attributes") >> 1) & 7);
            Assert.Equal(1, int.Parse(row.GetProperty("ppu_frame").GetString()!) - int.Parse(row.GetProperty("cpu_frame").GetString()!));
        }
        Assert.Equal(-1, NativeX3Buster.NativePresentationImage(new(3, 2, 0, 0, false, 0, 0, 0, 0, 0)));
        Assert.Equal(-1, X3CrossShotWeapon.NativePresentationImage(new(31, 0, 10, 0, 1, 0, 84, 1, 0, 9, 1)));
    }
}
