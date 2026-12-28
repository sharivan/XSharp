using System;
using System.IO;
using System.Reflection;
using XSharp.Assets;
using XSharp.Graphics;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private AssemblyAssetPackage defaultProfileAssets;
    private readonly AssetPackageCollection assetPackages = new();
    /// <summary>Mount data assemblies in the initialization callback or a level precache callback.</summary>
    public void RegisterAssetAssembly(Assembly assembly)
    {
        RequireAssetPrecache(assembly?.GetName().Name ?? nameof(assembly));
        assetPackages.Add(new AssemblyAssetPackage(assembly));
        nativeSoundPlayback?.InvalidateMissingContexts();
    }
    /// <summary>Queries optional prepared-content declarations during loading.
    /// Runtime presentation must use its prepared sheet rather than probing packages.</summary>
    public bool AssetExistsForPrecache(string path)
    {
        RequireAssetPrecache(path);
        if (assetPackages.Contains(path) || Content.ObjectAssetSource(path) != null) return true;
        defaultProfileAssets ??= new AssemblyAssetPackage(Assembly.Load("XSharp.Assets.Common"));
        return defaultProfileAssets.Contains(path);
    }
    public Stream OpenAssetForPrecache(string path)
    {
        RequireAssetPrecache(path);
        if (assetPackages.Contains(path))
            return assetPackages.Open(path);
        if (Content.ObjectAssetSource(path) is { } source)
            return source.Open(path);

        defaultProfileAssets ??= new AssemblyAssetPackage(Assembly.Load("XSharp.Assets.Common"));
        return defaultProfileAssets.Open(path);
    }
    public ITexture CreateImageTextureFromAsset(string path, bool systemMemory = true)
    {
        using var stream = OpenAssetForPrecache(path);
        return CreateImageTextureFromStream(stream, systemMemory);
    }
    private static string SoundPackagePath(string path)
    {
        return "Sounds/" + path.Replace('\\', '/');
    }

    internal bool SoundAssetExists(string relative)
    {
        return assetPackages.Contains(SoundPackagePath(relative)) || File.Exists(Path.Combine(SoundAssetsDirectory, relative));
    }

    private bool SoundAssetFileExists(string path)
    {
        return SoundAssetExists(Path.GetRelativePath(SoundAssetsDirectory, path));
    }

    internal Stream OpenSoundAssetFile(string absolute)
    {
        string root = Path.GetFullPath(SoundAssetsDirectory);
        absolute = Path.GetFullPath(absolute);
        string relative = Path.GetRelativePath(root, absolute);
        if (Path.IsPathRooted(relative) || relative == ".." ||
            relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidDataException("Sound asset leaves the sound root.");
        return assetPackages.Contains(SoundPackagePath(relative)) ? assetPackages.Open(SoundPackagePath(relative)) : File.OpenRead(absolute);
    }
    private Sound.IWaveStream DecodeSoundAsset(string relative)
    {
        if (!assetPackages.Contains(SoundPackagePath(relative)))
            return WaveStreamUtil.FromFile(Path.Combine(SoundAssetsDirectory, relative));
        using var encoded = assetPackages.Open(SoundPackagePath(relative));
        return WaveStreamUtil.FromStream(encoded);
    }
}
