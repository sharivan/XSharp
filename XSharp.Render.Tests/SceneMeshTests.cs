using System.Runtime.InteropServices;
using XSharp.Rendering;
using Xunit;
using Color = XSharp.Graphics.Color;

namespace XSharp.Render.Tests;

public partial class RenderTests
{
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
