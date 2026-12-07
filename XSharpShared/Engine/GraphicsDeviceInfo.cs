using System;
using System.Collections.Generic;
using System.Linq;

namespace XSharp.Engine;

/// <summary>A host-discovered device route. Id is a persisted physical identity;
/// BackendIndex and RuntimeId are resolved afresh on each launch, never persisted.</summary>
public sealed record GraphicsDeviceInfo(string Id, string Name, string Driver,
    int BackendIndex, int PerformanceRank, long DedicatedMemory, bool Software = false, long RuntimeId = 0);

public sealed record GraphicsSelection(string Driver, GraphicsDeviceInfo Device);

/// <summary>Pure startup policy. Discovery/probing and resource creation belong
/// to the host, making this usable by headless tools and other XSharp hosts.</summary>
public static class GraphicsSelectionPolicy
{
    public static GraphicsSelection Select(string driver, string device, IEnumerable<GraphicsDeviceInfo> available)
    {
        ArgumentNullException.ThrowIfNull(driver);
        ArgumentNullException.ThrowIfNull(device);
        ArgumentNullException.ThrowIfNull(available);
        driver = driver.Trim().Equals("auto", StringComparison.OrdinalIgnoreCase) ? "auto" : GraphicsDriverNames.Normalize(driver);
        device = device.Trim().Equals("auto", StringComparison.OrdinalIgnoreCase) ? "auto" : device.Trim();
        var candidates = available.Where(d => (driver == "auto" || d.Driver == driver)
            && (device.Equals("auto", StringComparison.OrdinalIgnoreCase) || d.Id.Equals(device, StringComparison.OrdinalIgnoreCase))).ToArray();
        // Prefer probed DirectX routes over an unprobed system-selected GL
        // context. Software DirectX remains a last resort on headless machines.
        if (driver == "auto" && device == "auto" && candidates.Any(d => d.Driver != "gl"))
            candidates = candidates.Where(d => d.Driver != "gl").ToArray();
        candidates = candidates.OrderBy(d => d.Software).ThenBy(d => d.PerformanceRank)
            .ThenBy(d => Priority(d.Driver)).ThenByDescending(d => d.DedicatedMemory).ToArray();
        if (candidates.Length == 0) throw new NotSupportedException($"No compatible hardware device for driver '{driver}' and device '{device}'.");
        return new(candidates[0].Driver, candidates[0]);
    }
    private static int Priority(string driver) => driver switch { "dx11" => 0, "dx9" => 1, "gl" => 2, "webgl" => 0, _ => 10 };
}
