using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Sound;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private int assetPrecacheScopes;
    private readonly HashSet<Type> preparedEntityAssets = new();
    /// <summary>Host configuration hook after old entities unload and before new
    /// player/assets are created. CurrentGame identifies the incoming level.</summary>
    public event Action<BaseEngine> LevelLoading;

    /// <summary>True after the level's assets are ready. Gameplay must only use cached assets.</summary>
    public bool LevelAssetsPrecached
    {
        get; private set;
    }

    private readonly HashSet<Type> warnedOptionalSpawns = new();
    private bool LevelAssetCacheClosed => LevelAssetsPrecached && !loadingLevel && assetPrecacheScopes == 0;

    private static MethodInfo PrecacheMethod(Type type)
    {
        foreach (var method in type.GetMethods(BindingFlags.Static | BindingFlags.Public |
            BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
        {
            if (method.GetCustomAttribute<Graphics.PrecacheAttribute>() == null) continue;
            if (method.GetParameters().Length > 0)
                throw new Exception("Precache action should have no parameters.");
            if (method.ReturnType != typeof(void))
                throw new Exception("Precache action should have void as return type.");
            return method;
        }
        return null;
    }

    // Only TryCreate callers can already handle a missing entity. Check the
    // declaration chain before changing the asset graph or allocating a slot.
    internal bool CanSpawnOptionalEntity(Type type)
    {
        if (!LevelAssetCacheClosed) return true;
        for (var current = type; current != null; current = current.BaseType)
        {
            if (precacheActions.TryGetValue(current.AssemblyQualifiedName, out var action))
            {
                for (; action != null; action = action.Parent)
                    if (!action.Called && action.Method != null)
                        return Skip(action.Type);
                return true;
            }
            if (PrecacheMethod(current) != null) return Skip(current);
        }
        return true;

        bool Skip(Type missing)
        {
            if (warnedOptionalSpawns.Add(type))
                ShowInfoMessage($"Skipped {type.Name}. Missing precache for {missing.Name}.",
                    severity: EngineLogSeverity.Warning);
            return false;
        }
    }

    protected internal void RequireAssetPrecache(string asset)
    {
        if (LevelAssetCacheClosed)
            throw new InvalidOperationException($"Asset '{asset}' was not precached. Declare it in the entity's [Precache] method or the level's OnLoaded callback.");
    }

    // Device recreation and state restoration are loading operations too.
    private IDisposable BeginAssetPrecache()
    {
        assetPrecacheScopes++;
        return new AssetPrecacheScope(this);
    }

    private sealed class AssetPrecacheScope(BaseEngine engine) : IDisposable
    {
        public void Dispose()
        {
            engine.assetPrecacheScopes--;
        }
    }

    /// <summary>Prepares an entity and statically referenced projectiles, effects and drops without
    /// creating entities or running their simulation. Declare data-driven factory types here explicitly.</summary>
    public void PrecacheEntityAssets<T>() where T : Entity
    {
        PrecacheEntityAssets(typeof(T));
    }

    public void PrecacheEntityAssets(Type type)
    {
        ArgumentNullException.ThrowIfNull(type);
        if (!typeof(Entity).IsAssignableFrom(type) || type.ContainsGenericParameters)
            throw new ArgumentException("A closed entity type is required.", nameof(type));
        if (!preparedEntityAssets.Add(type))
        {
            // Device reset keeps the level dependency graph but invalidates its
            // graphics. A parent can need the child's sheet before the replay
            // reaches it (Bomb Been composes its blast from Sky Claw's poses).
            // Call guards circular dependencies and runs each action only once.
            if (precacheActions.TryGetValue(type.AssemblyQualifiedName, out var action) && !action.Called)
                action.Call();
            return;
        }
        try
        {
            CallPrecacheAction(type);
            foreach (var dependency in EntityAssetDependencies.For(type))
                PrecacheEntityAssets(dependency);
            if (type.GetCustomAttribute<X1SmallEffectsAttribute>() is { } effects)
                foreach (byte kind in effects.Kinds)
                    if (Content.GetX1EffectType(kind) is { } actor)
                        PrecacheEntityAssets(actor);
        }
        catch { preparedEntityAssets.Remove(type); throw; }
    }

    internal void ResetLevelAssetPrecache()
    {
        preparedEntityAssets.Clear();
        warnedOptionalSpawns.Clear();
        ResetDialogueAssets();
        ResetLevelSpriteAnimations();
        // Keep shared textures and sounds warm. Only invalidate declarations
        // whose resources are discarded with the level that owned them.
        foreach (var action in precacheActions.Values)
            if (action.Called && action.Method?.GetCustomAttribute<Graphics.PrecacheAttribute>()?.PerLevel == true)
                action.Reset(recursive: false);
    }

    private void CompleteLevelPrecache()
    {
        PrecacheEntityAssets<XSharp.Engine.Entities.HUD.WeaponEnergyHUD>();
        PrepareNativeArmorWeapons();
        PrepareNativeSpinWheel();
        PrepareNativeStrikeChain();
        PrepareNativeSpeedBurner();
        PrepareNativeCrystalHunter();
        PrepareNativeBubbleSplash();
        PrepareX2SpecialWeapons();
        PrepareNativeTornadoFang();
        PrepareNativeShotgunIce();
        PrepareX1SpecialWeapons();
        PrepareNativeBoomerangCutter();
        PrepareNativeRollingShield();
        PrepareNativeChameleonSting();
        PrepareNativeTriadThunder();
        PrepareNativeAcidBurst();
        PrepareNativeRaySplasher();
        PrepareNativeParasiticBomb();
        PrepareNativeSpinningBlade();
        PrepareNativeGravityWell();
        PrepareNativeFrostShield();
        PrepareNativeDefeatEffects();
        // Player shot helpers return the abstract Weapon reference. Declare the
        // concrete common busters here instead of inferring them from receiver casts.
        PrecacheEntityAssets<XSharp.Engine.Entities.Weapons.BusterLemon>();
        PrecacheEntityAssets<XSharp.Engine.Entities.SnesObjectPoolController>();
        PrecacheEntityAssets<XSharp.Engine.Entities.Effects.X1LemonImpact>();
        PrecacheEntityAssets<XSharp.Engine.Entities.Effects.X3WaterSplash>();
        if (CurrentGame == XSharp.Engine.Content.OriginalGame.X1)
        {
            PrecacheEntityAssets<XSharp.Engine.Entities.Effects.X1SmallExplosionEffect>();
            if (Content?.X1ExplosionSheetOwner is { } explosion)
                PrecacheEntityAssets(explosion);
            PrecacheEntityAssets<XSharp.Engine.Entities.Effects.X1HurtPulse>();
            // A cleared capsule may be absent when the boss requests the
            // same forehead crystal. Some custom packages omit this atlas.
            if (CurrentLevel is >= 1 and <= 8 &&
                AssetExistsForPrecache("Capsules/X1/ArmorCapsuleCrystalX1.json") &&
                AssetExistsForPrecache("Capsules/X1/ArmorCapsuleCrystalX1.png"))
                PrecacheEntityAssets<XSharp.Engine.Entities.Effects.X1CapsuleCrystalEffect>();
        }
        else if (CurrentGame == XSharp.Engine.Content.OriginalGame.X2)
        {
            // $08:B20A also calls the capsule glint in stages without a capsule.
            if (CurrentLevel is >= 1 and <= 11 &&
                AssetExistsForPrecache("Capsules/X2/ArmorCapsuleCrystalX2.json") &&
                AssetExistsForPrecache("Capsules/X2/ArmorCapsuleCrystalX2.png"))
                PrecacheEntityAssets<XSharp.Engine.Entities.Effects.X2CapsuleCrystalEffect>();
        }
        else if (CurrentGame == XSharp.Engine.Content.OriginalGame.X3)
        {
            PrecacheEntityAssets<XSharp.Engine.Entities.Effects.X3SmallExplosionEffect>();
            PrecacheEntityAssets<X3MovieShake>();
        }
        PrecacheEntityAssets<XSharp.Engine.Entities.Weapons.BusterSemiCharged>();
        PrecacheEntityAssets<XSharp.Engine.Entities.Weapons.BusterCharged>();
        PrecacheEntityAssets<XSharp.Engine.Entities.Weapons.X1FullCharge>();
        PrecacheEntityAssets<XSharp.Engine.Entities.Weapons.X1ArmBusterWeapon>();
        PrecacheEntityAssets<XSharp.Engine.Entities.Effects.X3BusterTrailEffect>();
        // Console equipment changes can grant these arms after loading. Prepare their
        // entire dependency graph now, without spawning or loading during gameplay.
        PrecacheEntityAssets<XSharp.Engine.Entities.Weapons.NativeX3Buster>();
        PrecacheEntityAssets<XSharp.Engine.Entities.Weapons.X3ArmOrbWeapon>();
        PrecacheEntityAssets<XSharp.Engine.Entities.Weapons.X3CrossShotWeapon>();
        PrecacheEntityAssets<XSharp.Engine.Entities.Weapons.X2StoredBuster>();
        PrecacheEntityAssets<XSharp.Engine.Entities.Weapons.X2PurpleBuster>();
        PrecacheEntityAssets<XSharp.Engine.Entities.Effects.X2ArmTrailEffect>();
        PrecacheEntityAssets<XSharp.Engine.Entities.Effects.X3BodyBarrierEffect>();
        PrecacheEntityAssets<XSharp.Engine.Entities.Effects.X3HelmetRecoveryFlashEffect>();
        PrecacheEntityAssets<XSharp.Engine.Entities.Effects.X1TerrainDebrisEffect>();
        PrecacheIntroPassword();
        PrecacheX2RematchMenu();
        // Restoring a post-stage snapshot must not recreate the gameplay pause
        // menus. The password layout already owns all the live HUD entities.
        if (!PostStageMenuActive)
        {
            PrecacheNativePauseMenu();
            EnsureCustomEquipmentLayout();
            PrecachePauseSettings();
        }
        PrecacheHUDLayoutImages();

        // Snapshot: precache callbacks may register further dependencies, but must not spawn actors.
        // Keep OnLoaded/data-factory declarations even when their actors are not placed yet.
        var roots = Entities.Select(entity => entity.GetType()).Concat(preparedEntityAssets)
            .Append(typeof(ReadyHUD)).Distinct().ToArray();
        preparedEntityAssets.Clear();
        foreach (var type in roots)
            PrecacheEntityAssets(type);

        // Both entity declarations and weapon callbacks can register controllers.
        // Finish each batch before enumerating the registry again. Entity dependencies
        // declared by these callbacks are prepared synchronously and feed the sound pass.
        var preparedWeapons = new HashSet<string>(StringComparer.Ordinal);
        while (preparedWeapons.Count < specialWeapons.Count)
        {
            var batch = specialWeapons.Values.Where(w => preparedWeapons.Add(w.Definition.Id)).ToArray();
            foreach (var weapon in batch)
            {
                var definition = weapon.Definition;
                if (definition.PlayerPaletteAsset is { } asset)
                    PrecacheNativeWeaponPlayerPalette(asset, definition.PlayerPaletteName, definition.Id);
                weapon.Precache?.Invoke(this);
            }
        }
        PrecacheWeaponHudIcons();
        PrecacheNativeSoundContext(CurrentGame);
        if (PlayerProfile.SourceGame is { } playerGame)
            PrecacheNativeSoundContext(playerGame);
        if (PlayerBuster.SourceGame is { } busterGame)
            PrecacheNativeSoundContext(busterGame);
        if (PlayerArmorEquipment.Legs is { } boots)
            PrecacheNativeSoundContext(boots.Game);
        foreach (var cue in CommonAudio.DeclaredCues())
            PrecacheNativeSoundContext(cue.Game, cue.Context);
        foreach (var type in preparedEntityAssets)
        {
            // Declared future spawns have no instance in Entities yet. Fixed metadata/default
            // identities are safe to resolve here; owner/data-driven overrides declare their own bank.
            if (type.GetCustomAttribute<NativeSoundGameAttribute>() is { } identity)
                PrecacheNativeSoundContext(identity.Game);
            else if (typeof(Enemy).IsAssignableFrom(type) && type.GetProperty(nameof(Enemy.SoundGame))?.DeclaringType == typeof(Enemy))
                PrecacheNativeSoundContext(Enemy.GetDefaultSoundGame(type));
            string assembly = type.Assembly.GetName().Name;
            foreach (var game in Enum.GetValues<OriginalGame>())
                if (assembly.EndsWith("." + game, StringComparison.Ordinal))
                    PrecacheNativeSoundContext(game);
        }
        foreach (var game in Entities.OfType<Enemy>().Select(enemy => enemy.SoundGame).Distinct())
            PrecacheNativeSoundContext(game);
        if (PlayerArmor.BodyPaletteName is { } armorPalette && GetPaletteByName(armorPalette) == null)
            throw new InvalidOperationException($"Armor palette '{armorPalette}' must be declared in level precache.");
        ApplyInitialWeaponOptions();
        PrepareHighwayLighting();
        PrepareWaterPattern();
        LevelAssetsPrecached = true;
    }
}
