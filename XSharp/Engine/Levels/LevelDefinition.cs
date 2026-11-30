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
    public static LevelDefinition FromFile(string path)
    {
        return new(Path.GetFullPath(path), true);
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
