#nullable enable
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using SharpDX.Direct3D9;
using XSharp.Engine;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses.Bosspider;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using Xunit;
using Color = XSharp.Graphics.Color;

namespace XSharp.Render.Tests;

public sealed class Dx9SpriteImageTests
{
    private sealed class ImageEngine : DX9Engine
    {
        private readonly BaseEngine previous = BaseEngine.Engine;
        internal ImageEngine(Device device)
        {
            typeof(DX9Engine).GetProperty(nameof(Device))!.SetValue(this, device);
            BaseEngine.Engine = this;
        }
        internal SpriteSheet NewSheet() => CreateSpriteSheet(true, true);
        internal Palette NewPalette(ITexture texture, int count) => CreatePalette(texture, 0, "regression", count);
        internal void Detach() => BaseEngine.Engine = previous;
    }

    private static void WithDevice(Action<ImageEngine, Device> action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                using var form = new Form { ClientSize = new System.Drawing.Size(64, 64), ShowInTaskbar = false };
                using var d3d = new Direct3D();
                using var device = new Device(d3d, 0, DeviceType.Hardware, form.Handle,
                    CreateFlags.SoftwareVertexProcessing | CreateFlags.FpuPreserve,
                    new PresentParameters { Windowed = true, SwapEffect = SwapEffect.Discard, DeviceWindowHandle = form.Handle });
                var engine = new ImageEngine(device);
                try { action(engine, device); }
                finally { engine.Detach(); }
            }
            catch (Exception error) { failure = error; }
        });
        thread.SetApartmentState(ApartmentState.STA); thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(30)), "The D3D9 image regression timed out.");
        if (failure != null) ExceptionDispatchInfo.Capture(failure).Throw();
    }

    private static (Assembly Assembly, string Path, Color[] Palette) Asset(bool boss) => boss
        ? (typeof(Bosspider).Assembly, "Sprites.Enemies.Bosses.X1.Bosspider.png",
            (Color[])typeof(Bosspider).GetField("PALETTE", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null)!)
        : (typeof(Scriver).Assembly, "Sprites.Enemies.X2.scriver-native.png", Scriver.SCRIVER_PALETTE);

    [Theory]
    [InlineData(false, false)] [InlineData(true, false)]
    [InlineData(false, true)] [InlineData(true, true)]
    public void ImageLoadingPreservesEverySourcePixelAndOriginalDimensions(bool boss, bool fromFile) => WithDevice((engine, _) =>
    {
        var asset = Asset(boss);
        using var stream = asset.Assembly.GetManifestResourceStream(asset.Assembly.GetName().Name + ".Assets." + asset.Path)!;
        using var bitmap = new System.Drawing.Bitmap(stream);
        string? temporary = null;
        ITexture texture;
        if (fromFile)
        {
            temporary = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".png");
            stream.Position = 0;
            using (var file = File.Create(temporary)) stream.CopyTo(file);
            texture = engine.CreateImageTextureFromFile(temporary);
        }
        else texture = engine.CreateImageTextureFromEmbeddedResource(asset.Assembly, asset.Path);
        try
        {
            Assert.Equal(bitmap.Width, texture.Width); Assert.Equal(bitmap.Height, texture.Height);
            var rectangle = texture.LockRectangle();
            try
            {
                for (int y = 0; y < bitmap.Height; y++)
                    for (int x = 0; x < bitmap.Width; x++)
                        Assert.Equal(bitmap.GetPixel(x, y).ToArgb(), Marshal.ReadInt32(rectangle.DataPointer + y * rectangle.Pitch + x * 4));
            }
            finally { texture.UnlockRectangle(); }
        }
        finally
        {
            texture.Dispose();
            if (temporary != null) File.Delete(temporary);
        }
    });

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void IndexedSpriteCropsRetainAllOpaquePixels(bool boss) => WithDevice((engine, device) =>
    {
        var asset = Asset(boss);
        using var stream = asset.Assembly.GetManifestResourceStream(asset.Assembly.GetName().Name + ".Assets." + asset.Path)!;
        using var bitmap = new System.Drawing.Bitmap(stream);
        using var paletteTexture = new DX9Texture(device, 256, 1, 1, Usage.None, XSharp.Graphics.Format.A8R8G8B8, Pool.Managed);
        using var palette = engine.NewPalette(paletteTexture, asset.Palette.Length);
        for (int i = 0; i < asset.Palette.Length; i++) palette.SetColor(paletteTexture, i, asset.Palette[i]);
        using var sheet = engine.NewSheet();
        sheet.CurrentPalette = palette;
        sheet.CurrentTexture = engine.CreateImageTextureFromEmbeddedResource(asset.Assembly, asset.Path);
        var boxes = boss ? new[] { (137, 4, 65, 74), (26, 62, 25, 18), (80, 62, 25, 18) }
            : new[] { (0, 0, 36, 24), (200, 0, 43, 25), (50, 30, 46, 30) };
        foreach (var (left, top, width, height) in boxes)
        {
            var frame = sheet.AddFrame(left, top, width, height);
            var data = frame.Texture.LockRectangle();
            int opaque = 0;
            try
            {
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                    {
                        var pixel = bitmap.GetPixel(left + x, top + y);
                        int index = Array.IndexOf(asset.Palette, new Color(pixel.R, pixel.G, pixel.B, pixel.A));
                        byte expected = (byte)(index >= 0 ? index : 0);
                        if (expected != 0) opaque++;
                        Assert.Equal(expected, Marshal.ReadByte(data.DataPointer + y * data.Pitch + x));
                    }
            }
            finally { frame.Texture.UnlockRectangle(); }
            Assert.True(opaque > 50, "The source crop should contain a visible sprite.");
        }
        sheet.ReleaseCurrentTexture();
    });
}
