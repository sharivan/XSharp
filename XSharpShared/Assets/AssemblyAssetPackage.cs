using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace XSharp.Assets;

/// <summary>Resource-only assembly reader; independent of game, renderer, audio and ROM tooling.</summary>
public sealed class AssemblyAssetPackage
{
    private readonly Assembly assembly;
    private readonly Dictionary<string, string> resources = new(StringComparer.OrdinalIgnoreCase);
    public string Name => assembly.GetName().Name;
    public IEnumerable<string> Paths => resources.Keys;
    public AssemblyAssetPackage(Assembly assembly)
    {
        this.assembly = assembly ?? throw new ArgumentNullException(nameof(assembly));
        foreach (string resource in assembly.GetManifestResourceNames())
            if (!resources.TryAdd(Normalize(resource), resource))
                throw new InvalidDataException("Duplicate normalized resource path.");
    }
    public bool Contains(string path)
    {
        return resources.ContainsKey(Normalize(path));
    }

    public Stream Open(string path)
    {
        return resources.TryGetValue(Normalize(path), out string resource)
            ? assembly.GetManifestResourceStream(resource) ?? throw new FileNotFoundException("Missing assembly resource.", path)
            : throw new FileNotFoundException("Asset is not in the resource assembly.", path);
    }

    public static string Normalize(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || Path.IsPathRooted(path) || path[0] is '/' or '\\' || path.Contains(':') || path.Contains('\0'))
            throw new ArgumentException("Expected a relative asset path.", nameof(path));
        var parts = new List<string>();
        foreach (string part in path.Replace('\\', '/').Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            if (part == ".")
                continue;
            if (part == "..")
            {
                if (parts.Count == 0)
                    throw new ArgumentException("Asset path leaves its package.", nameof(path));
                parts.RemoveAt(parts.Count - 1);
            }
            else
                parts.Add(part);
        }
        if (parts.Count == 0)
            throw new ArgumentException("Empty asset path.", nameof(path));
        return string.Join('/', parts);
    }
}

/// <summary>Explicitly mounted packages; duplicate paths are rejected transactionally.</summary>
public sealed class AssetPackageCollection
{
    private readonly Dictionary<string, AssemblyAssetPackage> owners = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<AssemblyAssetPackage> packages = new();
    public IReadOnlyList<AssemblyAssetPackage> Packages => packages.AsReadOnly();
    public void Add(AssemblyAssetPackage package)
    {
        ArgumentNullException.ThrowIfNull(package);
        string[] paths = package.Paths.ToArray();
        if (paths.Any(owners.ContainsKey))
            throw new InvalidOperationException("Asset packages have overlapping paths.");
        foreach (string path in paths)
            owners.Add(path, package);
        packages.Add(package);
    }
    public bool Contains(string path)
    {
        return owners.ContainsKey(AssemblyAssetPackage.Normalize(path));
    }

    public Stream Open(string path)
    {
        path = AssemblyAssetPackage.Normalize(path);
        return owners.TryGetValue(path, out var owner) ? owner.Open(path) : throw new FileNotFoundException("No mounted package contains this asset.", path);
    }
}
