using System;
using System.Collections.Generic;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Content;

public enum OriginalGame : byte { X1, X2, X3 }

public interface IGameContentModule
{
    string Id { get; }
    void Register(EnemyContentRegistry registry);
}

public delegate Sprite OriginalObjectFactory(BaseEngine engine, ushort subtype, Vector origin);

/// <summary>Explicit, per-engine game content. Referencing the engine never loads a game module.</summary>
public sealed class EnemyContentRegistry
{
    private Dictionary<(OriginalGame Game, ushort Event), OriginalObjectFactory> factories = [];
    private Dictionary<(string Assembly, string Type), Type> legacyTypes = [];
    private Dictionary<(OriginalGame Game, ushort Level, string Id), Func<BaseEngine, Entity>> levelControllers = [];
    private readonly HashSet<string> modules = new(StringComparer.Ordinal);
    public IReadOnlyCollection<string> Modules => modules;

    public void Register(OriginalGame game, ushort eventId, OriginalObjectFactory factory)
    {
        if (!Enum.IsDefined(game)) throw new ArgumentOutOfRangeException(nameof(game));
        if (eventId is 0 or > 255) throw new ArgumentOutOfRangeException(nameof(eventId));
        ArgumentNullException.ThrowIfNull(factory);
        if (!factories.TryAdd((game, eventId), factory))
            throw new InvalidOperationException($"An object factory already exists for {game}/{eventId:X2}.");
    }

    /// <summary>Registers a module transactionally, preserving existing content on a duplicate or invalid entry.</summary>
    public void RegisterModule(IGameContentModule module)
    {
        ArgumentNullException.ThrowIfNull(module);
        if (string.IsNullOrWhiteSpace(module.Id) || modules.Contains(module.Id))
            throw new InvalidOperationException("The module ID is empty or already registered.");
        var staged = new EnemyContentRegistry { factories = new(factories), legacyTypes = new(legacyTypes), levelControllers = new(levelControllers) };
        staged.modules.UnionWith(modules);
        staged.modules.Add(module.Id);
        module.Register(staged);
        factories = staged.factories;
        legacyTypes = staged.legacyTypes;
        levelControllers = staged.levelControllers;
        modules.Clear();
        modules.UnionWith(staged.modules);
    }

    /// <summary>A registered factory can return null to reject a subtype without invoking legacy fallback.</summary>
    public bool TryCreate(OriginalGame game, ushort eventId, BaseEngine engine, ushort subtype, Vector origin, out Sprite entity)
    {
        entity = null;
        if (!factories.TryGetValue((game, eventId), out var factory)) return false;
        entity = factory(engine, subtype, origin);
        return true;
    }

    public void RegisterLegacyType(string previousAssembly, Type type)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(previousAssembly);
        ArgumentNullException.ThrowIfNull(type);
        if (!legacyTypes.TryAdd((previousAssembly, type.FullName), type))
            throw new InvalidOperationException("A legacy type alias is already registered.");
    }

    internal Type ResolveLegacyType(string assembly, string name) => legacyTypes.GetValueOrDefault((assembly, name));

    /// <summary>Registers optional, renderer-independent level logic, independently of enemy factories.</summary>
    public void RegisterLevelController(OriginalGame game, ushort level, string id, Func<BaseEngine, Entity> factory)
    {
        if (!Enum.IsDefined(game)) throw new ArgumentOutOfRangeException(nameof(game));
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentNullException.ThrowIfNull(factory);
        if (!levelControllers.TryAdd((game, level, id), factory))
            throw new InvalidOperationException($"A level controller already exists for {game}/{level}/{id}.");
    }

    internal IEnumerable<Entity> CreateLevelControllers(OriginalGame game, ushort level, BaseEngine engine)
    {
        foreach (var registration in levelControllers)
            if (registration.Key.Game == game && registration.Key.Level == level)
                yield return registration.Value(engine) ?? throw new InvalidOperationException("A level controller factory returned null.");
    }
}
