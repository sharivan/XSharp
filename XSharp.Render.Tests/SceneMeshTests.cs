using System.Runtime.InteropServices;
using XSharp.Rendering;
using Xunit;
using Color = XSharp.Graphics.Color;

namespace XSharp.Render.Tests;

public partial class RenderTests
{

    // Scene tessellation writes complete blocks in column-major order. Use a
    // different source texel for every block so stale UVs cannot pass unnoticed.
    private static float[] Grid()
    {
        var source = new List<float>();
        for (int col = 0; col < 8; col++)
            for (int row = 0; row < 8; row++)
                for (int x = col * 32; x < (col + 1) * 32; x += 8)
                    for (int y = row * 32; y < (row + 1) * 32; y += 8)
                    {
                        float u = col / 8f, v = row / 8f;
                        source.AddRange([x,-y,u,v, x+8,-y,u+.125f,v, x+8,-y-8,u+.125f,v+.125f,
                            x,-y,u,v, x+8,-y-8,u+.125f,v+.125f, x,-y-8,u,v+.125f]);
                    }
        return source.ToArray();
    }

    [Fact]
    public void SceneMeshOnlySubmitsVisibleBlocksAndReusesStorageAtViewportEdges()
    {
        var mesh = new SdlSceneMesh(Grid());
        var storage = mesh.Update(0, 0, 1, 1, 32, 32);
        Assert.Equal(96, mesh.Count);
        Assert.Same(storage, mesh.Update(0, 0, 1, 1, 64, 32));
        Assert.Equal(192, mesh.Count);
        Assert.Same(storage, mesh.Update(-1, -1, 1, 1, 32, 32));
        Assert.Equal(384, mesh.Count);
        foreach (var (x, y) in new[] { (32, 0), (-256, 0), (0, -256), (0, 32) })
        {
            Assert.Same(storage, mesh.Update(x, y, 1, 1, 32, 32));
            Assert.Equal(0, mesh.Count);
        }
        Assert.Same(storage, mesh.Update(-255.75f, -255.75f, 1, 1, 32, 32));
        Assert.Equal(96, mesh.Count);
        Assert.Equal(.875f, storage[0].tex_coord.x);
        Assert.Equal(.875f, storage[0].tex_coord.y);
        Assert.Same(storage, mesh.Update(0, 0, 1, 1, 256, 256));
        Assert.Equal(6144, mesh.Count);
        Assert.Equal(0, storage[0].tex_coord.x);
    }

    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void SceneMeshClippingMatchesEveryPixelOfTheFullGridIncludingFades(string driver)
    {
        WithDevice(driver, device =>
        {
            using var texture = device.CreateTexture(8, 8);
            var pixels = texture.LockRectangle();
            for (int i = 0; i < 64; i++)
                Marshal.WriteInt32(pixels.DataPointer, i * 4, new Color(i * 3, 100, i * 4).ToBgra());
            texture.UnlockRectangle();
            var mesh = new SdlSceneMesh(Grid());
            var fade = new XSharp.Engine.FadingControl
            {
                FadingColor = Color.Red,
                FadingLevel = new XSharp.Math.Geometry.Vector4(.5f, .5f, .5f, 0)
            };
            foreach (var effect in new[] { null, fade })
                foreach (var (x, y, sx, sy) in new[]
                {
                    (-32f,-64f,1f,1f), (-35.5f,-17f,.75f,1.5f), (-255f,-253f,2f,3f),
                    (31f,31f,1f,1f), (-77f,-119f,.5f,.625f), (0f,0f,.125f,.125f)
                })
                {
                    device.Clear(Color.Black);
                    device.Draw(texture, mesh.Update(x, y, sx, sy), null, effect);
                    var expected = device.ReadPixels(32, 32);
                    device.Clear(Color.Black);
                    var visible = mesh.Update(x, y, sx, sy, 32, 32);
                    device.Draw(texture, visible, mesh.Count, null, effect);
                    Assert.Equal(expected, device.ReadPixels(32, 32));
                }
        });
    }

    [Theory]
    [InlineData("direct3d11")]
    [InlineData("opengl")]
    public void SceneMeshReusesGeometryWhileTrackingCameraTranslationAndScale(string driver)
    {
        WithDevice(driver, device =>
        {
            using var texture = device.CreateTexture(1, 1);
            var pixels = texture.LockRectangle(); Marshal.WriteInt32(pixels.DataPointer, Color.Red.ToBgra()); texture.UnlockRectangle();
            var mesh = new SdlSceneMesh([0,0,0,0, 16,0,1,0, 16,-16,1,1, 0,0,0,0, 16,-16,1,1, 0,-16,0,1]);
            var storage = mesh.Update(0, 0, 1, 1);
            Assert.Same(storage, mesh.Update(0, 0, 1, 1));
            device.Clear(Color.Black); device.Draw(texture, storage);
            var result = device.ReadPixels(32,32);
            Assert.Equal(Color.Red.ToBgra(), result[4*32+4]); Assert.Equal(Color.Black.ToBgra(), result[4*32+20]);
            Assert.Same(storage, mesh.Update(16,0,1,1));
            device.Clear(Color.Black); device.Draw(texture, storage); result=device.ReadPixels(32,32);
            Assert.Equal(Color.Black.ToBgra(), result[4*32+4]); Assert.Equal(Color.Red.ToBgra(), result[4*32+20]);
            mesh.Update(0,0,2,2); device.Clear(Color.Black); device.Draw(texture,storage);
            Assert.Equal(Color.Red.ToBgra(), device.ReadPixels(32,32)[28*32+28]);
        });
    }
}
