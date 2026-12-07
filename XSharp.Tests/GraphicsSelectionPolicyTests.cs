using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

public sealed class GraphicsSelectionPolicyTests
{
    private static readonly GraphicsDeviceInfo[] Devices =
    [
        new("integrated", "Integrated GPU", "dx9", 0, 1, 32_000_000, RuntimeId: 10),
        new("integrated", "Integrated GPU", "dx11", 0, 1, 32_000_000, RuntimeId: 10),
        new("dedicated", "Dedicated GPU", "dx11", 1, 0, 3_000_000_000, RuntimeId: 20),
        new("software", "Software", "dx11", 2, -1, 0, true),
        new("system", "System OpenGL", "gl", 0, 20, 0)
    ];

    [Fact]
    public void AutomaticSelectionPrefersCompatibleHighPerformanceHardware()
    {
        var selected = GraphicsSelectionPolicy.Select("auto", "auto", Devices);
        Assert.Equal("dx11", selected.Driver); Assert.Equal("dedicated", selected.Device.Id);
        Assert.Equal(1, selected.Device.BackendIndex); Assert.Equal(20, selected.Device.RuntimeId);
    }
    [Theory]
    [InlineData("dx9", "auto", "integrated")]
    [InlineData("dx11", "integrated", "integrated")]
    [InlineData("auto", "integrated", "integrated")]
    [InlineData("gl", "auto", "system")]
    public void ExplicitPreferencesConstrainSelection(string driver, string device, string expected)
        => Assert.Equal(expected, GraphicsSelectionPolicy.Select(driver, device, Devices).Device.Id);

    [Fact]
    public void IncompatibleOrUnavailableDevicesAreNeverSilentlySubstitutedByThePolicy()
    {
        Assert.Throws<NotSupportedException>(() => GraphicsSelectionPolicy.Select("dx9", "dedicated", Devices));
        Assert.Throws<NotSupportedException>(() => GraphicsSelectionPolicy.Select("auto", "missing", Devices));
        Assert.True(GraphicsSelectionPolicy.Select("auto", "auto", Devices.Where(d => d.Software)).Device.Software);
    }

    [Fact]
    public void NativeIndicesCanChangeWithoutChangingTheSavedPhysicalPreference()
    {
        var changed = Devices.Select(d => d.Id == "dedicated" ? d with { BackendIndex = 7, RuntimeId = 200 } : d).ToArray();
        var selected = GraphicsSelectionPolicy.Select("dx11", "dedicated", changed);
        Assert.Equal("dedicated", selected.Device.Id); Assert.Equal(7, selected.Device.BackendIndex); Assert.Equal(200, selected.Device.RuntimeId);
    }
}
