using System;
using System.IO;
using System.Reflection;

namespace XSharp.Engine.Levels;

/// <summary>A level asset and optional authored behavior. The package contains
/// all map resources; a subclass adds gameplay without decoding a ROM.</summary>
public class LevelDefinition
{
    private readonly Func<Stream> open;
    public string Id
    {
        get;
    }
    public string FilePath
    {
        get;
    }
    public LevelDefinition(string id, Func<Stream> openPackage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentNullException.ThrowIfNull(openPackage);
        Id = id;
        open = openPackage;
    }
    private LevelDefinition(string fullPath, bool normalized) : this("file:" + fullPath, () => File.OpenRead(fullPath))
        => FilePath = fullPath;
    public StageVariant Variant { get; private init; }

    public static LevelDefinition FromFile(string path) => FromFile(path, StageVariant.Automatic);

    public static LevelDefinition FromFile(string path, StageVariant variant)
    {
        if (!Enum.IsDefined(variant)) throw new ArgumentOutOfRangeException(nameof(variant));
        return new(NativeStageFiles.Resolve(Path.GetFullPath(path)), true) { Variant = variant };
    }

    internal string FileStateReference => Variant == StageVariant.Automatic
        ? "xsharp-level:" + FilePath
        : $"xsharp-variant:{Variant}:{FilePath}";

    internal static LevelDefinition FromFileState(string reference)
    {
        StageVariant variant = StageVariant.Automatic;
        string path;
        if (reference.StartsWith("xsharp-level:", StringComparison.Ordinal))
            path = reference[13..];
        else
        {
            var parts = reference.Split(':', 3);
            if (parts.Length != 3 || parts[0] != "xsharp-variant" ||
                !Enum.TryParse(parts[1], out variant) || !Enum.IsDefined(variant))
                throw new InvalidDataException("Invalid stage variant in save state.");
            path = parts[2];
        }

        // Older Sandbox saves addressed the Vile route by its event ID.
        if (string.Equals(Path.GetFileName(path), "14.xlevel", StringComparison.OrdinalIgnoreCase) &&
            Path.GetDirectoryName(path) is { } folder &&
            string.Equals(Path.GetFileName(folder), "X3", StringComparison.OrdinalIgnoreCase) && !File.Exists(path))
        {
            string shared = NativeStageFiles.Sibling(folder, "X3", 11, preferTitle: false);
            if (File.Exists(shared) && IO.LevelPackage.Read(shared).Entries.ContainsKey("events/vile-alive.json"))
                return FromFile(shared, StageVariant.VileAlive);
        }
        return FromFile(path, variant);
    }

    public static LevelDefinition FromResource(string id, Assembly assembly, string resourceName)
    {
        return new(id, () => assembly.GetManifestResourceStream(resourceName)
                ?? throw new FileNotFoundException($"Missing embedded level asset '{resourceName}'."));
    }

    public Stream OpenPackage()
    {
        return open();
    }

    /// <summary>Declare level audio and data-driven entity dependencies here. This runs inside
    /// loading, before the final entity/native-bank precache and before OnReady/gameplay.</summary>
    public virtual void OnLoaded(BaseEngine engine)
    {
    }
    public virtual void OnUnloaded(BaseEngine engine)
    {
    }
    public virtual void OnReady(BaseEngine engine)
    {
    }
    public virtual void OnPlayerSpawned(BaseEngine engine)
    {
    }
    public virtual void OnBossDoorOpening(BaseEngine engine, bool secondDoor)
    {
    }
    public virtual void OnBossDoorClosed(BaseEngine engine, bool secondDoor)
    {
    }
}
