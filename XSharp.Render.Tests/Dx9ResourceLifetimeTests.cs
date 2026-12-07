using System.Runtime.ExceptionServices;
using SharpDX.Direct3D9;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Render.Tests;

public sealed class Dx9ResourceLifetimeTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DisposingTextureReleasesItsOwnedSurfaceEvenWhenTheTextureIsBorrowed(bool ownsTexture)
    {
        Exception failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                using var form = new Form { ClientSize = new System.Drawing.Size(32,32), ShowInTaskbar = false };
                using var api = new Direct3D();
                using var device = new Device(api, 0, DeviceType.Hardware, form.Handle,
                    CreateFlags.HardwareVertexProcessing | CreateFlags.Multithreaded,
                    new PresentParameters { Windowed = true, SwapEffect = SwapEffect.Discard, BackBufferWidth = 32, BackBufferHeight = 32 });
                using var native = new Texture(device, 1, 1, 1, Usage.None, SharpDX.Direct3D9.Format.A8R8G8B8, Pool.Managed);
                var texture = new DX9Texture(native, ownsTexture);
                var target = (DX9RenderTarget)texture.RenderTarget;
                Surface surface = target;
                texture.Dispose();
                Assert.True(surface.IsDisposed, "GetSurfaceLevel returns an owned COM reference which must be released.");
                Assert.Equal(ownsTexture, native.IsDisposed);
                texture.Dispose();
            }
            catch (Exception error) { failure = error; }
        });
        thread.SetApartmentState(ApartmentState.STA); thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(30)));
        if (failure != null) ExceptionDispatchInfo.Capture(failure).Throw();
    }
}
