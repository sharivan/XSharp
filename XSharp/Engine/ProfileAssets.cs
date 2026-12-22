using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private JsonDocument ReadProfileAsset(string path, string kind)
    {
        using var stream = OpenAssetForPrecache(path);
        var document = JsonDocument.Parse(stream);
        try
        {
            if (document.RootElement.GetProperty("schema").GetInt32() != 1 || document.RootElement.GetProperty("kind").GetString() != kind)
                throw new System.IO.InvalidDataException("Unsupported profile asset schema or kind.");
            return document;
        }
        catch { document.Dispose(); throw; }
    }
    public BusterProfile LoadBusterProfileAsset(string path)
    {
        using var document = ReadProfileAsset(path, "buster");
        var root = document.RootElement;
        var profile = BusterProfile.FromName(root.GetProperty("base").GetString());
        var motion = root.GetProperty("motion");
        var damage = root.GetProperty("damage");
        profile = profile with
        {
            Name = root.GetProperty("name").GetString(),
            SourceGame = root.GetProperty("sourceGame").ValueKind == JsonValueKind.Null ? null : Enum.Parse<OriginalGame>(root.GetProperty("sourceGame").GetString(), true),
            SpritePrefix = root.GetProperty("spritePrefix").GetString(),
            MaximumShots = root.GetProperty("maximumShots").GetInt32(),
            MinimumChargeFrames = root.GetProperty("minimumChargeFrames").GetInt32(),
            FullChargeFrames = root.GetProperty("fullChargeFrames").GetInt32(),
            LemonInitialSpeed = FixedSingle.FromSubpixels(motion.GetProperty("lemonInitialSubpixels").GetInt32()),
            LemonAcceleration = FixedSingle.FromSubpixels(motion.GetProperty("lemonAccelerationSubpixels").GetInt32()),
            LemonMaximumSpeed = FixedSingle.FromSubpixels(motion.GetProperty("lemonMaximumSubpixels").GetInt32()),
            ChargedInitialSpeed = FixedSingle.FromSubpixels(motion.GetProperty("chargedInitialSubpixels").GetInt32()),
            ChargedSpeed = FixedSingle.FromSubpixels(motion.GetProperty("chargedSubpixels").GetInt32()),
            LemonDamage = damage.GetProperty("lemon").GetInt32(),
            SemiChargedDamage = damage.GetProperty("semiCharged").GetInt32(),
            ChargedDamage = damage.GetProperty("charged").GetInt32()
        };
        profile.Validate();
        return profile;
    }
    public CommonAudioProfile LoadCommonAudioProfileAsset(string path)
    {
        using var document = ReadProfileAsset(path, "common-audio");
        var root = document.RootElement;
        var profile = CommonAudioProfile.FromName(root.GetProperty("base").GetString()) with
        {
            Name = root.GetProperty("name").GetString()
        };
        if (root.TryGetProperty("combat", out var combat))
        {
            profile = profile with
            {
                Explosion = ReadCue(combat, "enemyExplosion"),
                EnemyDamage = ReadCue(combat, "enemyDamage"),
                BossDamage = ReadCue(combat, "bossDamage"),
                Reflection = ReadCue(combat, "shotReflection"),
                Punch = ReadCue(combat, "rideArmorPunch")
            };
        }
        if (root.TryGetProperty("collection", out var collection))
        {
            // The collection subtype preserves the combat fields and the layout of older save states.
            var fill = ReadCue(collection, "subTankFill");
            var full = ReadCue(collection, "subTankFull");
            CustomCollectionAudioProfile collectionProfile = fill != null || full != null
                ? new CustomReserveAudioProfile { SubTankFill = fill, SubTankFull = full }
                : new CustomCollectionAudioProfile();
            profile = collectionProfile with
            {
                Name = profile.Name,
                SourceGame = profile.SourceGame,
                Explosion = profile.Explosion,
                EnemyDamage = profile.EnemyDamage,
                BossDamage = profile.BossDamage,
                Reflection = profile.Reflection,
                Punch = profile.Punch,
                HealthFill = ReadCue(collection, "healthFill"),
                WeaponEnergyFill = ReadCue(collection, "weaponEnergyFill"),
                ExtraLife = ReadCue(collection, "extraLife"),
                HeartTank = ReadCue(collection, "heartTank"),
                SubTank = ReadCue(collection, "subTank")
            };
        }
        profile.Validate();
        return profile;
    }

    private static NativeAudioCue ReadCue(JsonElement section, string action)
    {
        if (!section.TryGetProperty(action, out var cue))
            return null;
        return new NativeAudioCue(
            Enum.Parse<OriginalGame>(cue.GetProperty("game").GetString(), true),
            cue.GetProperty("command").GetByte(),
            cue.TryGetProperty("context", out var context) ? context.GetString() : "Common");
    }

    public PlayerProfile LoadPlayerProfileAsset(string path)
    {
        using var document = ReadProfileAsset(path, "player");
        return ReadPlayerProfile(document.RootElement);
    }

    private static string ReadLoadoutToken(JsonElement value)
    {
        string token = value.ValueKind == JsonValueKind.String ? value.GetString().Trim() : null;
        if (string.IsNullOrEmpty(token) || token.IndexOfAny([',', ';', ' ', '\t', '\r', '\n']) >= 0)
            throw new InvalidDataException("Expected a single nonempty initial weapon ID or group.");
        return token;
    }

    /// <summary>Configures a player bundle and its optional equipment before level loading.
    /// The host supplies controllers for the weapon definitions named by the bundle.</summary>
    public void ApplyPlayerProfileAsset(string path, Func<SpecialWeaponDefinition, SpecialWeaponController> resolveWeapon = null)
    {
        RequireAssetPrecache(path);
        using var document = ReadProfileAsset(path, "player");
        var root = document.RootElement;
        var player = ReadPlayerProfile(root);
        // Native controllers are registered later, during level precache.
        string inventory = null;
        if (root.TryGetProperty("initialWeapons", out var loadout))
        {
            if (loadout.ValueKind != JsonValueKind.Array)
                throw new InvalidDataException("initialWeapons must be an array of weapon IDs or groups.");
            inventory = loadout.GetArrayLength() == 0 ? "none"
                : string.Join(",", loadout.EnumerateArray().Select(ReadLoadoutToken));
        }
        string selection = root.TryGetProperty("initialWeapon", out var selected) ? ReadLoadoutToken(selected) : null;
        ArmorLoadout initialArmor = null;
        if (root.TryGetProperty("initialArmor", out var equipment))
        {
            if (GameManager == null)
                throw new InvalidOperationException("Initial armor requires a game session.");
            initialArmor = ArmorLoadout.Empty;
            foreach (var entry in equipment.EnumerateObject())
            {
                var slot = entry.Name switch
                {
                    "helmet" => Games.ArmorParts.Helmet,
                    "body" => Games.ArmorParts.Body,
                    "arms" => Games.ArmorParts.Arms,
                    "legs" => Games.ArmorParts.Legs,
                    _ => throw new InvalidDataException($"Unknown armor slot '{entry.Name}'.")
                };
                initialArmor = initialArmor.With(slot, ArmorPartEquipment.Parse(entry.Value.GetString()));
            }
        }
        var armor = root.TryGetProperty("armor", out var armorAsset)
            ? armorAsset.ValueKind == JsonValueKind.Null ? ArmorProfile.Default : LoadArmorProfileAsset(armorAsset.GetString())
            : null;
        bool hasMenu = root.TryGetProperty("pauseMenu", out var menuAsset);
        var menu = hasMenu && menuAsset.ValueKind != JsonValueKind.Null
            ? LoadPauseMenuAsset(menuAsset.GetString()) : null;
        var definitions = root.TryGetProperty("weapons", out var weaponAssets)
            ? weaponAssets.EnumerateArray().Select(asset => LoadSpecialWeaponAsset(asset.GetString())).ToArray()
            : [];

        // Resolve the whole bundle before changing host or session state.
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var definition in definitions)
        {
            if (!ids.Add(definition.Id))
                throw new InvalidDataException($"Duplicate weapon '{definition.Id}' in player profile.");
            if (specialWeapons.ContainsKey(definition.Id))
                throw new InvalidOperationException($"Weapon '{definition.Id}' is already registered.");
        }

        var controllers = definitions.Select(definition =>
        {
            var binding = resolveWeapon?.Invoke(definition);
            if (binding?.Fire == null)
                throw new InvalidOperationException($"No firing controller was supplied for weapon '{definition.Id}'.");
            if(definition.ChargeGame.HasValue && binding.ChargedFire==null)
                throw new InvalidOperationException($"No charged firing controller was supplied for weapon '{definition.Id}'.");
            return binding;
        }).ToArray();

        profileWeaponInventory = inventory;
        profileWeaponSelection = selection;
        PlayerProfile = player;
        if (armor != null)
            PlayerArmor = armor;
        if (initialArmor != null)
            EquipArmor(initialArmor);
        if (hasMenu)
            PauseMenu = menu;
        for (int i = 0; i < definitions.Length; i++)
            RegisterSpecialWeapon(definitions[i], controllers[i]);
    }

    private PlayerProfile ReadPlayerProfile(JsonElement root)
    {
        var profile = XSharp.Engine.Players.PlayerProfile.FromName(root.GetProperty("base").GetString()) with
        {
            Name = root.GetProperty("name").GetString(),
            Physics = root.TryGetProperty("physicsAsset", out var asset)
                ? LoadPlayerPhysicsAsset(asset.GetString())
                : root.GetProperty("physics").ValueKind == JsonValueKind.Null
                    ? null : PlayerPhysicsProfile.FromName(root.GetProperty("physics").GetString()),
            Buster = LoadBusterProfileAsset(root.GetProperty("buster").GetString()),
            Audio = LoadCommonAudioProfileAsset(root.GetProperty("commonAudio").GetString()),
            SpriteSheetName = root.GetProperty("spriteSheet").GetString(),
            NormalPaletteName = root.GetProperty("normalPalette").GetString()
        };
        profile.Validate();
        return profile;
    }

    /// <summary>Loads movement settings using exact fixed-point values from a data package.</summary>
    public PlayerPhysicsProfile LoadPlayerPhysicsAsset(string path)
    {
        using var document = ReadProfileAsset(path, "physics");
        var root = document.RootElement;
        var profile = PlayerPhysicsProfile.FromName(root.GetProperty("base").GetString()) with
        {
            Name = root.GetProperty("name").GetString()
        };
        if (root.TryGetProperty("overrides", out var overrides))
        {
            // Only write movement properties on the detached clone. Preserve the source subtype and defaults.
            foreach (var entry in overrides.EnumerateObject())
            {
                var property = typeof(PlayerPhysicsProfile).GetProperty(entry.Name, BindingFlags.Instance | BindingFlags.Public);
                if (property?.SetMethod?.IsPublic != true || property.Name == nameof(PlayerPhysicsProfile.Name))
                    throw new InvalidDataException($"Unknown movement setting '{entry.Name}'.");
                property.SetValue(profile, ReadMovementValue(entry.Value, property.PropertyType));
            }
        }
        profile.Validate();
        return profile;
    }

    private static object ReadMovementValue(JsonElement value, Type type)
    {
        if (Nullable.GetUnderlyingType(type) is { } underlying)
        {
            if (value.ValueKind == JsonValueKind.Null)
                return null;
            type = underlying;
        }
        if (type == typeof(bool))
            return value.GetBoolean();
        if (type == typeof(int))
            return value.GetInt32();
        if (type == typeof(FixedSingle))
            return FixedSingle.FromRawValue(value.GetInt32());
        if (type == typeof(Box))
        {
            if (value.GetArrayLength() != 6)
                throw new InvalidDataException("Expected origin, minimum and maximum XY pairs for a movement collision box.");
            Vector ReadPoint(int index) => (FixedSingle.FromRawValue(value[index].GetInt32()),
                FixedSingle.FromRawValue(value[index + 1].GetInt32()));
            return new Box(ReadPoint(0), ReadPoint(2), ReadPoint(4));
        }
        throw new InvalidDataException($"Unsupported movement setting type '{type.Name}'.");
    }

    public ArmorProfile LoadArmorProfileAsset(string path)
    {
        using var document = ReadProfileAsset(path, "armor");
        var root = document.RootElement;
        var profile = root.TryGetProperty("base", out var baseName) ? baseName.GetString() switch
        {
            "x1" => ArmorProfile.X1,
            "x2" => ArmorProfile.X2,
            "x3" => ArmorProfile.X3,
            "custom" => ArmorProfile.Default,
            _ => throw new InvalidDataException("Unknown base armor profile.")
        } : ArmorProfile.Default;
        profile = profile with
        {
            DashRequiresLegs = root.TryGetProperty("dashRequiresLegs", out var requiresLegs) ? requiresLegs.GetBoolean() : profile.DashRequiresLegs,
            RequiredDashLegsGame = root.TryGetProperty("requiredDashLegsGame", out var legsGame)
                ? Enum.Parse<OriginalGame>(legsGame.GetString(), ignoreCase: true) : profile.RequiredDashLegsGame,
            BodyDamagePercent = root.TryGetProperty("bodyDamagePercent", out var damage) ? damage.GetInt32() : profile.BodyDamagePercent,
            UseSourceDamageRules = !root.TryGetProperty("bodyDamagePercent", out _),
            BodyPaletteName = root.TryGetProperty("bodyPaletteName", out var palette) ? palette.GetString() : profile.BodyPaletteName
        };
        profile.Validate();
        return profile;
    }
    public SpecialWeaponDefinition LoadSpecialWeaponAsset(string path)
        => LoadEquipmentActionAsset(path, "special-weapon");
    public SpecialWeaponDefinition LoadArmorAbilityAsset(string path)
        => LoadEquipmentActionAsset(path, "armor-ability");
    private SpecialWeaponDefinition LoadEquipmentActionAsset(string path, string kind)
    {
        using var document = ReadProfileAsset(path, kind);
        var root = document.RootElement;
        var definition = new SpecialWeaponDefinition(root.GetProperty("id").GetString(),
            root.GetProperty("name").GetString(), root.GetProperty("energyCapacity").GetInt32(),
            root.GetProperty("shotCost").GetInt32())
        {
            SourceGame = root.TryGetProperty("sourceGame",out var sourceGame)?Enum.Parse<OriginalGame>(sourceGame.GetString(),true):null,
            ArmorAbility = root.TryGetProperty("armorAbility",out var ability)?new(
                Enum.Parse<OriginalGame>(ability.GetProperty("game").GetString(),true),
                Enum.Parse<ArmorParts>(ability.GetProperty("slot").GetString(),true),
                ability.TryGetProperty("enhanced",out var enhanced) && enhanced.GetBoolean()):null,
            EnergyUnitsPerPoint = root.TryGetProperty("energyUnitsPerPoint", out var units) ? units.GetInt32() : 1,
            InitialEnergy = root.TryGetProperty("initialEnergy", out var initial) ? initial.GetInt32() : null,
            AcceptEnergyDrops = !root.TryGetProperty("acceptEnergyDrops", out var drops) || drops.GetBoolean(),
            UsesFiringPose = !root.TryGetProperty("usesFiringPose", out var pose) || pose.GetBoolean(),
            ChargedShotCost = root.TryGetProperty("chargedShotCost",out var chargedCost)?chargedCost.GetInt32():null,
            NativeEnergyCosts = root.TryGetProperty("nativeEnergyCosts", out var nativeCosts) && nativeCosts.GetBoolean(),
            ChargeGame = root.TryGetProperty("chargeGame",out var chargeGame)?Enum.Parse<OriginalGame>(chargeGame.GetString(),true):null,
            MinimumShotEnergy = root.TryGetProperty("minimumShotEnergy",out var minimum)?minimum.GetInt32():null,
            PlayerPaletteName = root.TryGetProperty("playerPaletteName",out var playerPalette)?playerPalette.GetString():null,
            PlayerPaletteAsset = root.TryGetProperty("playerPaletteAsset", out var paletteAsset) ? paletteAsset.GetString() : null,
            HudIconAsset = root.TryGetProperty("hudIconAsset",out var hudIcon)?hudIcon.GetString():null
        };
        definition.Validate();
        if ((kind == "armor-ability") != (definition.ArmorAbility != null))
            throw new InvalidOperationException("The equipment action kind does not match its armor requirement.");
        return definition;
    }
    public PauseMenuProfile LoadPauseMenuAsset(string path)
    {
        using var document = ReadProfileAsset(path, "pause-menu");
        var root = document.RootElement;
        var defaults = root.TryGetProperty("base", out var baseName)
            ? PauseMenuProfile.FromName(baseName.GetString()) : PauseMenuProfile.Custom;
        string Text(string name, string fallback) =>
            root.TryGetProperty(name, out var value) ? value.GetString() : fallback;
        XSharp.Graphics.Color Color(string name, XSharp.Graphics.Color fallback)
        {
            if (!root.TryGetProperty(name, out var value))
                return fallback;
            if (value.GetArrayLength() != 4)
                throw new System.IO.InvalidDataException("Expected RGBA color values.");
            return new(value[0].GetByte(), value[1].GetByte(), value[2].GetByte(), value[3].GetByte());
        }

        var profile = defaults with
        {
            Name = Text("name", defaults.Name),
            NativeLayout = root.TryGetProperty("nativeLayout", out var layout)
                ? Enum.Parse<XSharp.Engine.Menus.NativePauseLayoutMode>(layout.GetString(), ignoreCase: true) : defaults.NativeLayout,
            Title = Text("title", defaults.Title),
            BusterLabel = Text("busterLabel", defaults.BusterLabel),
            ResumeLabel = Text("resumeLabel", defaults.ResumeLabel),
            ExtensionPages = root.TryGetProperty("extensionPages", out var pages)
                ? pages.EnumerateArray().Select(page => new PauseMenuExtensionPage(
                    page.GetProperty("id").GetString(), page.GetProperty("title").GetString())).ToImmutableArray()
                : defaults.ExtensionPages,
            Panel = Color("panel", defaults.Panel),
            Selection = Color("selection", defaults.Selection),
            Text = Color("text", defaults.Text)
        };
        profile.Validate();
        return profile;
    }
}
