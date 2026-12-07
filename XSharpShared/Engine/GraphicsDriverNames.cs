using System;
using System.Collections.Generic;

namespace XSharp.Engine;

/// <summary>Public host-independent driver names. Availability is supplied by
/// the host; naming WebGL here does not imply a desktop or browser implementation.</summary>
public static class GraphicsDriverNames
{
    public static IReadOnlyList<string> Desktop { get; } = Array.AsReadOnly(new[] { "dx9", "dx11", "gl" });
    public static IReadOnlyList<string> Browser { get; } = Array.AsReadOnly(new[] { "webgl" });
    public static string Normalize(string value) => value?.Trim().ToLowerInvariant() switch
    {
        "dx9" or "direct3d9" => "dx9",
        "dx11" or "direct3d11" => "dx11",
        "gl" or "opengl" => "gl",
        "webgl" => "webgl",
        _ => throw new ArgumentException("Unknown graphics driver. Expected dx9, dx11, gl or webgl.", nameof(value))
    };
}
