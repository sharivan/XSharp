using System;
using System.Collections.Generic;
using XSharp.Assets;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Content;

public enum PlayerWeaponKind : byte
{
    Lemon, SemiCharged, Charged
}

public delegate Weapon PlayerWeaponFactory(BaseEngine engine, Player shooter, Vector legacyOrigin, bool dash);
public enum PlayerEffectKind : byte
{
    WallKick, DashSmoke, DashSpark
}
public delegate SpriteEffect PlayerEffectFactory(BaseEngine engine, Player player);

public enum OriginalGame : byte
{
    X1, X2, X3
}

public interface IGameContentModule
{
    string Id
    {
        get;
    }
    void Register(EnemyContentRegistry registry);
}

public delegate bool X1ActorImporter(BaseEngine engine, SnesObjectPoolController slots, ReadOnlySpan<byte> ram,
    Action<Entity> spawn);
public delegate bool X1VehicleStartValidator(BaseEngine engine, ReadOnlySpan<byte> ram);
public delegate Sprite X1EffectImporter(BaseEngine engine, int slot, ReadOnlySpan<byte> record);
/// <summary>Cross-module dependencies are resolved per level, including a
/// restored level whose static precache callbacks are already warm.</summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class X1SmallEffectsAttribute(params byte[] kinds) : Attribute
{
    internal IReadOnlyList<byte> Kinds { get; } = kinds;
}

public delegate bool X1EffectEmitter(Vector origin, byte variant, byte attributes);
public delegate Sprite OriginalObjectFactory(BaseEngine engine, ushort subtype, Vector origin);
public sealed record RegisteredObjectPlacement(OriginalGame Game, ushort EventId, ushort? Subtype);

/// <summary>Explicit, per-engine game content. Referencing the engine never loads a game module.</summary>
public sealed class EnemyContentRegistry
{
    private Dictionary<(OriginalGame Game, ushort Event), (OriginalObjectFactory Create, Type Actor)> factories = [];
    private Dictionary<(OriginalGame Game, ushort Event, ushort Subtype), OriginalObjectFactory> subtypeFactories = [];
    private Dictionary<(string Assembly, string Type), Type> legacyTypes = [];
    private Dictionary<(OriginalGame Game, ushort Level, string Id), Func<BaseEngine, Entity>> levelControllers = [];
    private Dictionary<(OriginalGame Game, PlayerWeaponKind Kind), PlayerWeaponFactory> playerWeapons = [];
    private Dictionary<(OriginalGame Game, PlayerEffectKind Kind), PlayerEffectFactory> playerEffects = [];
    private Dictionary<(OriginalGame Game, string Id), Func<BaseEngine, Entity>> gameControllers = [];
    private Dictionary<string, Func<BaseEngine, Vector, Entity>> namedEntities = new(StringComparer.Ordinal);
    private Dictionary<OriginalGame, Func<BaseEngine, Entity, bool>> cameraAdmissions = [];

    // Optional adapters are registered once with the content module.
    // Device resets may repeat asset preparation without changing these.
    private Dictionary<byte, (Type Actor, X1EffectImporter Import, X1EffectEmitter Emit)> x1EffectImporters = new()
    {
        [0x02] = (typeof(X1SmallExplosionEffect), X1SmallExplosionEffect.Import, null)
    };

    // A controller can own several linked slots. Give the module the whole
    // bank once, before the camera scan, and only if its assets were prepared.
    private Dictionary<Type, (X1ActorImporter Import, Func<ReadOnlySpan<byte>, bool> SupportsHold,
        X1VehicleStartValidator SupportsMount)> x1ActorImporters = [];

    public void RegisterX1ActorImporter<T>(X1ActorImporter importer,
        Func<ReadOnlySpan<byte>, bool> supportsHold = null) where T : Entity
    {
        ArgumentNullException.ThrowIfNull(importer);
        if (!x1ActorImporters.TryAdd(typeof(T), (importer, supportsHold, null)))
            throw new InvalidOperationException($"An importer already exists for {typeof(T).Name}.");
    }

    // Validate ownership before the partial playback mutates the live level.
    // A prepared vehicle module must also supply the actor importer.
    public void RegisterX1VehicleImporter<T>(X1ActorImporter importer, X1VehicleStartValidator supportsMount)
        where T : Sprite, IPlayerVehicle
    {
        ArgumentNullException.ThrowIfNull(importer);
        ArgumentNullException.ThrowIfNull(supportsMount);
        if (!x1ActorImporters.TryAdd(typeof(T), (importer, null, supportsMount)))
            throw new InvalidOperationException($"An importer already exists for {typeof(T).Name}.");
    }

    internal bool SupportsX1MountedPlayer(BaseEngine engine, ReadOnlySpan<byte> ram, IReadOnlySet<Type> prepared)
    {
        foreach (var (type, adapter) in x1ActorImporters)
            if (prepared.Contains(type) && adapter.SupportsMount?.Invoke(engine, ram) == true)
                return true;
        return false;
    }

    internal bool SupportsX1EncounterHold(ReadOnlySpan<byte> ram, IReadOnlySet<Type> prepared)
    {
        foreach (var (type, adapter) in x1ActorImporters)
            if (prepared.Contains(type) && adapter.SupportsHold?.Invoke(ram) == true)
                return true;
        return false;
    }

    internal IEnumerable<(Type Actor, X1ActorImporter Import)> GetX1ActorImporters(IReadOnlySet<Type> prepared)
    {
        foreach (var (type, adapter) in x1ActorImporters)
            if (prepared.Contains(type))
                yield return (type, adapter.Import);
    }

    public void RegisterX1EffectImporter<T>(byte kind, X1EffectImporter importer,
        X1EffectEmitter emit = null) where T : Sprite, IX1SmallPoolEffect
    {
        ArgumentNullException.ThrowIfNull(importer);
        if (!x1EffectImporters.TryAdd(kind, (typeof(T), importer, emit)))
            throw new InvalidOperationException($"An importer already exists for X1 effect {kind:X2}.");
    }

    // Optional assembly $08 is shared by the Armor Soldier and effect $02/$05.
    internal Type X1ExplosionSheetOwner { get; private set; }

    public void RegisterX1ExplosionSheet<T>() where T : Sprite
    {
        if (X1ExplosionSheetOwner != null)
            throw new InvalidOperationException("An X1 explosion sheet is already registered.");
        X1ExplosionSheetOwner = typeof(T);
    }

    internal Type GetX1EffectType(byte kind) =>
        x1EffectImporters.TryGetValue(kind, out var entry) ? entry.Actor : null;

    internal X1EffectEmitter GetX1EffectEmitter(byte kind, IReadOnlySet<Type> prepared) =>
        x1EffectImporters.TryGetValue(kind, out var entry) && prepared.Contains(entry.Actor) ? entry.Emit : null;

    internal X1EffectImporter GetX1EffectImporter(byte kind, IReadOnlySet<Type> prepared) =>
        x1EffectImporters.TryGetValue(kind, out var entry) && prepared.Contains(entry.Actor) ? entry.Import : null;

    internal Action<Stages.MenuLayout> X2RematchMenu { get; private set; }
    internal Type X2RematchMenuType { get; private set; }

    internal Func<BizHawkStart, IX2ReadyAdmission?>? X2ReadyAdmission { get; private set; }

    public void RegisterX2ReadyAdmission(Func<BizHawkStart, IX2ReadyAdmission?> resume)
    {
        ArgumentNullException.ThrowIfNull(resume);
        if (X2ReadyAdmission != null)
            throw new InvalidOperationException("An X2 entrance clock is already registered.");
        X2ReadyAdmission = resume;
    }

    public void RegisterX2RematchMenu<T>() where T : X2RematchMenuHUD, new()
    {
        if (X2RematchMenu != null)
            throw new InvalidOperationException("An X2 rematch menu is already registered.");
        X2RematchMenu = layout => layout.Add<T>();
        X2RematchMenuType = typeof(T);
    }

    // Optional content modules may provide their native small-effect actor
    // without requiring the boss module to reference the enemy assembly.
    internal Action<BaseEngine, Vector> SilentX2Explosion { get; private set; }

    public Type SilentX2ExplosionType { get; private set; }

    public void RegisterSilentX2Explosion(Action<BaseEngine, Vector> spawn) =>
        RegisterSilentX2Explosion(spawn, null);

    public void RegisterSilentX2Explosion(Action<BaseEngine, Vector> spawn, Type effectType)
    {
        ArgumentNullException.ThrowIfNull(spawn);
        if (SilentX2Explosion != null)
            throw new InvalidOperationException("The X2 small explosion is already registered.");
        SilentX2Explosion = spawn;
        SilentX2ExplosionType = effectType;
    }

    /// <summary>Reserve a camera-spawned enemy before any of its child controllers run.</summary>
    public void RegisterCameraEnemyAdmission(OriginalGame game, Func<BaseEngine, Entities.Enemies.Enemy, bool> admit)
        => RegisterCameraEnemyAdmission(game, admit, null);

    /// <summary>Some camera records briefly use an enemy slot to initialize a separate object.</summary>
    public void RegisterCameraEnemyAdmission(OriginalGame game, Func<BaseEngine, Entities.Enemies.Enemy, bool> admit,
        Func<BaseEngine, Entity, bool> admitMarker)
    {
        ArgumentNullException.ThrowIfNull(admit);
        if (!Enum.IsDefined(game)) throw new ArgumentOutOfRangeException(nameof(game));
        bool Reserve(BaseEngine engine, Entity actor) => actor is Entities.Enemies.Enemy enemy
            ? admit(engine, enemy)
            : admitMarker?.Invoke(engine, actor) ?? true;
        if (!cameraAdmissions.TryAdd(game, Reserve))
            throw new InvalidOperationException("A camera enemy admission policy already exists.");
    }

    public bool HasCameraEnemyAdmission(OriginalGame game) => cameraAdmissions.ContainsKey(game);

    // A room script can create an ordinary placement during an encounter.
    // It must reserve the same record as a camera-created actor.
    public bool AdmitCameraEnemy(BaseEngine engine, Entity enemy)
        => !cameraAdmissions.TryGetValue(engine.CurrentGame, out var admit) || admit(engine, enemy);

    private readonly HashSet<string> modules = new(StringComparer.Ordinal);
    private Dictionary<string, AssemblyAssetPackage> objectAssets = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Expose a module's baked stage banks to its level loader and actors.
    /// Explicit host packages take precedence. Other assembly resources stay private.</summary>
    public void RegisterObjectAssets(System.Reflection.Assembly assembly)
    {
        var package = new AssemblyAssetPackage(assembly);
        foreach (string path in package.Paths)
        {
            if (!path.StartsWith("Objects/", StringComparison.OrdinalIgnoreCase)) continue;
            if (!objectAssets.TryAdd(path, package))
                throw new InvalidOperationException($"Duplicate object bank {path}.");
        }
    }

    internal AssemblyAssetPackage ObjectAssetSource(string path) =>
        objectAssets.Count == 0 ? null : objectAssets.GetValueOrDefault(AssemblyAssetPackage.Normalize(path));

    public IReadOnlyCollection<string> Modules => modules;
    /// <summary>Metadata for tools; enumerating placements never constructs a gameplay entity.</summary>
    public IReadOnlyList<RegisteredObjectPlacement> RegisteredObjects => System.Linq.Enumerable.ToArray(
        System.Linq.Enumerable.Concat(System.Linq.Enumerable.Select(factories.Keys, k => new RegisteredObjectPlacement(k.Game, k.Event, null)),
            System.Linq.Enumerable.Select(subtypeFactories.Keys, k => new RegisteredObjectPlacement(k.Game, k.Event, k.Subtype))));

    public void Register(OriginalGame game, ushort eventId, OriginalObjectFactory factory) =>
        Register(game, eventId, factory, null);

    // Optional content may depend on another module's actor without referencing
    // its assembly or instantiating a temporary entity during level precache.
    public Type GetDefaultActorType(OriginalGame game, ushort eventId) =>
        factories.TryGetValue((game, eventId), out var entry) ? entry.Actor : null;

    public void Register(OriginalGame game, ushort eventId, OriginalObjectFactory factory, Type actorType)
    {
        if (actorType != null && (!typeof(Sprite).IsAssignableFrom(actorType) || actorType.ContainsGenericParameters))
            throw new ArgumentException("Expected a closed sprite type.", nameof(actorType));
        if (!Enum.IsDefined(game))
            throw new ArgumentOutOfRangeException(nameof(game));
        if (eventId is 0 or > 255)
            throw new ArgumentOutOfRangeException(nameof(eventId));
        ArgumentNullException.ThrowIfNull(factory);
        if (!factories.TryAdd((game, eventId), (factory, actorType)))
            throw new InvalidOperationException($"An object factory already exists for {game}/{eventId:X2}.");
    }

    /// <summary>An exact subtype owned by neutral content may coexist with a hostile
    /// event controller, without either module depending on the other assembly.</summary>
    public void RegisterSubtype(OriginalGame game, ushort eventId, ushort subtype, OriginalObjectFactory factory)
    {
        if (!Enum.IsDefined(game) || eventId is 0 or > 255 || subtype > 255)
            throw new ArgumentOutOfRangeException(nameof(eventId));
        ArgumentNullException.ThrowIfNull(factory);
        if (!subtypeFactories.TryAdd((game, eventId, subtype), factory))
            throw new InvalidOperationException($"An object subtype factory already exists for {game}/{eventId:X2}/{subtype:X2}.");
    }

    /// <summary>Registers a module transactionally, preserving existing content on a duplicate or invalid entry.</summary>
    internal (Type Actor, Action<Sprite> TryMount) AirportPassenger { get; private set; }

    public void RegisterAirportPassenger<T>(Action<Sprite> tryMount) where T : Entities.Enemies.Enemy
    {
        ArgumentNullException.ThrowIfNull(tryMount);
        if (AirportPassenger.Actor != null)
            throw new InvalidOperationException("An airport passenger is already registered.");
        AirportPassenger = (typeof(T), tryMount);
    }

    public void RegisterModule(IGameContentModule module)
    {
        ArgumentNullException.ThrowIfNull(module);
        if (string.IsNullOrWhiteSpace(module.Id) || modules.Contains(module.Id))
            throw new InvalidOperationException("The module ID is empty or already registered.");
        var staged = new EnemyContentRegistry
        {
            objectAssets = new(objectAssets, StringComparer.OrdinalIgnoreCase),
            factories = new(factories),
            subtypeFactories = new(subtypeFactories),
            legacyTypes = new(legacyTypes),
            levelControllers = new(levelControllers),
            playerWeapons = new(playerWeapons),
            playerEffects = new(playerEffects),
            gameControllers = new(gameControllers),
            AirportPassenger = AirportPassenger,
            namedEntities = new(namedEntities, namedEntities.Comparer),
            X2ReadyAdmission = X2ReadyAdmission,
            X2RematchMenu = X2RematchMenu,
            X2RematchMenuType = X2RematchMenuType,
            SilentX2Explosion = SilentX2Explosion,
            SilentX2ExplosionType = SilentX2ExplosionType,
            cameraAdmissions = new(cameraAdmissions),
            x1ActorImporters = new(x1ActorImporters),
            X1ExplosionSheetOwner = X1ExplosionSheetOwner,
            x1EffectImporters = new(x1EffectImporters)
        };
        staged.modules.UnionWith(modules);
        staged.modules.Add(module.Id);
        module.Register(staged);
        objectAssets = staged.objectAssets;
        factories = staged.factories;
        subtypeFactories = staged.subtypeFactories;
        legacyTypes = staged.legacyTypes;
        levelControllers = staged.levelControllers;
        playerWeapons = staged.playerWeapons;
        playerEffects = staged.playerEffects;
        gameControllers = staged.gameControllers;
        AirportPassenger = staged.AirportPassenger;
        namedEntities = staged.namedEntities;
        X2ReadyAdmission = staged.X2ReadyAdmission;
        X2RematchMenu = staged.X2RematchMenu;
        X2RematchMenuType = staged.X2RematchMenuType;
        SilentX2Explosion = staged.SilentX2Explosion;
        SilentX2ExplosionType = staged.SilentX2ExplosionType;
        cameraAdmissions = staged.cameraAdmissions;
        x1ActorImporters = staged.x1ActorImporters;
        X1ExplosionSheetOwner = staged.X1ExplosionSheetOwner;
        x1EffectImporters = staged.x1EffectImporters;
        modules.Clear();
        modules.UnionWith(staged.modules);
    }

    /// <summary>A registered factory can return null to reject a subtype without invoking legacy fallback.</summary>
    public bool TryCreate(OriginalGame game, ushort eventId, BaseEngine engine, ushort subtype, Vector origin, out Sprite entity)
    {
        entity = null;
        if (!subtypeFactories.TryGetValue((game, eventId, subtype), out var factory))
        {
            if (!factories.TryGetValue((game, eventId), out var entry))
                return false;
            factory = entry.Create;
        }
        entity = factory(engine, subtype, origin);
        return true;
    }

    /// <summary>Optional logical/scenery factories addressed by public classname,
    /// without assigning them an enemy ID or mounting their assembly globally.</summary>
    public void RegisterEntityFactory(string className, Func<BaseEngine, Vector, Entity> factory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(className);
        ArgumentNullException.ThrowIfNull(factory);
        if(!namedEntities.TryAdd(className,factory))
            throw new InvalidOperationException("An entity classname factory already exists.");
    }
    public bool TryCreateEntity(string className, BaseEngine engine, Vector origin, out Entity entity)
    {
        entity=null;
        if(!namedEntities.TryGetValue(className,out var factory))return false;
        entity=factory(engine,origin) ?? throw new InvalidOperationException("Entity factory returned null.");
        return true;
    }

    public void RegisterLegacyType(string previousAssembly, Type type)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(previousAssembly);
        ArgumentNullException.ThrowIfNull(type);
        if (!legacyTypes.TryAdd((previousAssembly, type.FullName), type))
            throw new InvalidOperationException("A legacy type alias is already registered.");
    }

    internal Type ResolveLegacyType(string assembly, string name)
    {
        return legacyTypes.GetValueOrDefault((assembly, name));
    }

    /// <summary>Registers optional, renderer-independent level logic, independently of enemy factories.</summary>
    public void RegisterLevelController(OriginalGame game, ushort level, string id, Func<BaseEngine, Entity> factory)
    {
        if (!Enum.IsDefined(game))
            throw new ArgumentOutOfRangeException(nameof(game));
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentNullException.ThrowIfNull(factory);
        if (!levelControllers.TryAdd((game, level, id), factory))
            throw new InvalidOperationException($"A level controller already exists for {game}/{level}/{id}.");
    }

    /// <summary>Optional player weapons, scoped to one original game without a core dependency on that game.</summary>
    public void RegisterPlayerWeapon(OriginalGame game, PlayerWeaponKind kind, PlayerWeaponFactory factory)
    {
        if (!Enum.IsDefined(game))
            throw new ArgumentOutOfRangeException(nameof(game));
        if (!Enum.IsDefined(kind))
            throw new ArgumentOutOfRangeException(nameof(kind));
        ArgumentNullException.ThrowIfNull(factory);
        if (!playerWeapons.TryAdd((game, kind), factory))
            throw new InvalidOperationException("A player weapon factory already exists.");
    }

    internal bool TryCreatePlayerWeapon(OriginalGame game, PlayerWeaponKind kind, BaseEngine engine, Player shooter,
        Vector origin, bool dash, out Weapon weapon)
    {
        weapon = null;
        if (!playerWeapons.TryGetValue((game, kind), out var factory))
            return false;
        weapon = factory(engine, shooter, origin, dash);
        return true; // Null means the native pool was full; do not fall back to another implementation.
    }

    /// <summary>Optional effects owned by game content, independently of the movement profile.</summary>
    public void RegisterPlayerEffect(OriginalGame game, PlayerEffectKind kind, PlayerEffectFactory factory)
    {
        if (!Enum.IsDefined(game))
            throw new ArgumentOutOfRangeException(nameof(game));
        if (!Enum.IsDefined(kind))
            throw new ArgumentOutOfRangeException(nameof(kind));
        ArgumentNullException.ThrowIfNull(factory);
        if (!playerEffects.TryAdd((game, kind), factory))
            throw new InvalidOperationException("A player effect factory already exists.");
    }

    internal bool TryCreatePlayerEffect(OriginalGame game, PlayerEffectKind kind, BaseEngine engine, Player player, out SpriteEffect effect)
    {
        effect = null;
        if (!playerEffects.TryGetValue((game, kind), out var factory))
            return false;
        effect = factory(engine, player);
        // Null also permits content whose independent controller owns the native emission phase.
        return true;
    }

    public void RegisterGameController(OriginalGame game, string id, Func<BaseEngine, Entity> factory)
    {
        if (!Enum.IsDefined(game))
            throw new ArgumentOutOfRangeException(nameof(game));
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentNullException.ThrowIfNull(factory);
        if (!gameControllers.TryAdd((game, id), factory))
            throw new InvalidOperationException("A game controller already exists.");
    }

    internal IEnumerable<Entity> CreateLevelControllers(OriginalGame game, ushort level, BaseEngine engine)
    {
        foreach (var registration in gameControllers)
            if (registration.Key.Game == game)
                yield return registration.Value(engine) ?? throw new InvalidOperationException("A game controller factory returned null.");
        foreach (var registration in levelControllers)
            if (registration.Key.Game == game && registration.Key.Level == level)
                yield return registration.Value(engine) ?? throw new InvalidOperationException("A level controller factory returned null.");
    }
}
