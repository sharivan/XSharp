using XSharp.Engine;
using Xunit;

namespace XSharp.Render.Tests;

public sealed class GraphicsStartupTests
{
    private static readonly GraphicsDeviceInfo[] Devices =
    [new("intel", "Integrated", "dx9", 0, 1, 32), new("intel", "Integrated", "dx11", 0, 1, 32),
     new("nvidia", "Dedicated", "dx11", 1, 0, 3000), new("system", "OpenGL", "gl", 0, 100, 0)];

    [Theory]
    [InlineData("", "auto", "auto", "dx11", "nvidia")]
    [InlineData("r_driver dx9", "dx9", "auto", "dx9", "intel")]
    [InlineData("r_driver dx11; r_device intel", "dx11", "intel", "dx11", "intel")]
    [InlineData("R_DRIVER gl", "gl", "auto", "gl", "system")]
    [InlineData("set r_driver dx11; SET R_DEVICE intel", "dx11", "intel", "dx11", "intel")]
    [InlineData("set r_driver dx9; r_driver dx11; set r_device nvidia", "dx11", "nvidia", "dx11", "nvidia")]
    public void StartupUsesAutomaticChoiceOnlyWhenPreferencesPermitIt(string config, string driver, string device, string active, string gpu)
    {
        WithConfig(config, path =>
        {
            var result = XSharp.DesktopGraphicsSession.Startup([], Devices, _ => null, path);
            Assert.Equal(driver, result.DriverPreference); Assert.Equal(device, result.DevicePreference);
            Assert.Equal(active, result.Selection.Driver); Assert.Equal(gpu, result.Selection.Device.Id);
        });
    }
    [Fact]
    public void CommandLineAndEnvironmentOverridesRetainTheArchivedPreference()
    {
        WithConfig("r_driver dx9; r_device intel", path =>
        {
            var result = XSharp.DesktopGraphicsSession.Startup(["--renderer=dx11", "--graphics-device=nvidia"], Devices,
                key => key == "XSHARP_RENDERER" ? "gl" : null, path);
            Assert.Equal("dx11", result.Selection.Driver); Assert.Equal("nvidia", result.Selection.Device.Id);
            Assert.Equal("dx9", result.SavedDriver); Assert.Equal("intel", result.SavedDevice);
            var environment = XSharp.DesktopGraphicsSession.Startup([], Devices,
                key => key == "XSHARP_CVAR_R_DRIVER" ? "dx11" : null, path);
            Assert.Equal("dx11", environment.Selection.Driver); Assert.Equal("intel", environment.Selection.Device.Id);
        });
    }
    [Fact]
    public void MissingSavedDeviceProducesABoundedStartupFallbackAndRetainsTheOriginalPreference()
    {
        WithConfig("r_driver dx11; r_device removed", path =>
        {
            var result = XSharp.DesktopGraphicsSession.Startup([], Devices, _ => null, path);
            Assert.NotNull(result.Warning); Assert.Equal("nvidia", result.Selection.Device.Id);
            Assert.Equal("removed", result.SavedDevice);
        });
    }
    private static void WithConfig(string text, Action<string> action)
    {
        string root = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "xsharp-graphics-policy-" + Guid.NewGuid().ToString("N")));
        Directory.CreateDirectory(root);
        try { File.WriteAllText(Path.Combine(root, "config.cfg"), text); action(root); }
        finally
        {
            if (!root.StartsWith(Path.GetFullPath(Path.GetTempPath()), StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Invalid test root.");
            Directory.Delete(root, true);
        }
    }
}

public partial class RenderTests
{
    [Fact]
    public void NativeD3D11CanReleaseAndRecreateItsSwapChainOnTheSameWindow()
    {
        WithDevice("direct3d11", _ =>
        {
            using var form = new Form { ClientSize = new System.Drawing.Size(32, 32), ShowInTaskbar = false };
            for (int i = 0; i < 3; i++)
            {
                using (var renderer = new XSharp.Rendering.SdlRenderDevice(form.Handle, "direct3d11", false))
                {
                    renderer.Clear(XSharp.Graphics.Color.Red);
                    renderer.Present();
                }
                using (var renderer = new XSharp.Rendering.SdlRenderDevice(form.Handle, "opengl", false))
                {
                    renderer.Clear(XSharp.Graphics.Color.Blue);
                    renderer.Present();
                }
            }
        });
    }

    [Fact]
    public void NativeD3D11RendererUsesTheRequestedDxgiAdapter()
    {
        WithDevice("direct3d11", _ =>
        {
            var devices = XSharp.DesktopGraphicsDevices.Discover().Where(d => d.Driver == "dx11").ToArray();
            Assert.NotEmpty(devices);
            foreach (var entry in devices)
            {
                using var form = new Form { ClientSize = new System.Drawing.Size(32, 32), ShowInTaskbar = false };
                using var selected = new XSharp.Rendering.SdlRenderDevice(form.Handle, "direct3d11", false, entry.BackendIndex);
                Assert.Equal(entry.RuntimeId, selected.AdapterRuntimeId);
                Assert.Equal(entry.Name, selected.DeviceName);
            }
        });
    }
}
