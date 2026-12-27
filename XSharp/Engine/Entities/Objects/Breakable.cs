using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

public enum RejectedWeaponBehavior { Ignore, Reflect }

/// <summary>Configurable damage receiver for a placed map cell. The map supplies
/// its graphics/solidity; the entity supplies HP, weapon policy and break outputs.</summary>
[Entity("func_breakable")]
public class Breakable : Enemy
{
    [Property] public XSharp.Engine.Content.OriginalGame? SoundProfile { get; set; }
    public override XSharp.Engine.Content.OriginalGame SoundGame => SoundProfile ?? Engine.CurrentGame;
    [Property] public FixedSingle StartingHealth { get; set; } = 2;
    [Property] public Box Bounds { get; set; } = new(Vector.NULL_VECTOR, (-9, -9), (9, 9));
    [Property] public Box SecondaryBounds { get; set; }
    /// <summary>Optional second area sharing health. Only listed attacks damage it.
    /// The primary bounds take precedence when an attack touches both.</summary>
    [Property] public string SecondaryDamage { get; set; } = "";
    /// <summary>Comma-separated inventory names, optionally qualified by variant
    /// (spin_wheel:charged). '*' accepts every weapon; empty accepts none.</summary>
    [Property] public string AcceptedWeapons { get; set; } = "*";
    [Property] public RejectedWeaponBehavior RejectedWeapons { get; set; } = RejectedWeaponBehavior.Ignore;
    /// <summary>Semicolon-separated name=damage or name:variant=damage rules.
    /// A variant rule wins over its family rule. Unmatched accepted weapons
    /// retain their incoming damage.</summary>
    [Property] public string WeaponDamage { get; set; } = "";
    [Property] public bool ReplaceMapOnBreak { get; set; } = true;
    /// <summary>Optional relative map-ID successor. Null uses the metatile's
    /// prepared breaksTo mapping; no replacement clears just this placed cell.</summary>
    [Property] public int? ReplacementMapOffset { get; set; }
    /// <summary>Optional ordered foreground replacements, as relative pixel X,Y,map
    /// triples separated by semicolons. Takes precedence over the single-cell rule.
    /// Map IDs refer to ReplacementTilemap, or to the layout when that name is empty.</summary>
    [Property] public string MapReplacements { get; set; } = "";
    [Property] public string ReplacementTilemap { get; set; } = "ForegroundTilemap";
    /// <summary>Semicolon-separated X,Y pixel offsets for the burst at destruction.</summary>
    [Property]
    public string ExplosionOffsets
    {
        get => GetConfigurationValue(nameof(ExplosionOffsets), "");
        set => SetConfigurationValue(nameof(ExplosionOffsets), value);
    }

    [Output("OnBreak")] public event EntityEvent Broken;
    /// <summary>Also fires when playback resumes just before the destruction flag is set.</summary>
    [Output("OnBreakEffects"), XSharp.Serialization.NotSerializable] public event EntityEvent BreakEffects;

    [XSharp.Serialization.NotSerializable] private string parsedAcceptance, parsedDamage, parsedSecondary;
    [XSharp.Serialization.NotSerializable] private Dictionary<string, FixedSingle> secondary;
    [XSharp.Serialization.NotSerializable] private HashSet<string> accepted;
    [XSharp.Serialization.NotSerializable] private Dictionary<string, FixedSingle> damages;

    /// <summary>Reserve this placement for a logic_camera_group entrance.</summary>
    [Property] public bool SpawnWithGroup
    {
        get => groupControlled;
        set
        {
            groupControlled = value;
            if (value) SpawnOnNear = true;
        }
    }
    private bool groupControlled;

    /// <summary>Bit in the level's destruction flags. Zero keeps the ordinary one-shot lifecycle.</summary>
    [Property]
    public int DestructionMask
    {
        get => GetConfigurationValue(nameof(DestructionMask), 0);
        set => SetConfigurationValue(nameof(DestructionMask), value);
    }

    public bool GroupBroken
    {
        get => GetConfigurationValue(nameof(GroupBroken), false);
        private set => SetConfigurationValue(nameof(GroupBroken), value);
    }

    [NotStartupable]
    public long LethalHitFrame
    {
        get => GetConfigurationValue(nameof(LethalHitFrame), -1L);
        private set => SetConfigurationValue(nameof(LethalHitFrame), value);
    }

    [Output("OnRestoreBroken"), XSharp.Serialization.NotSerializable] public event EntityEvent RestoredBroken;

    /// <summary>Restore persistent effects that start before the terrain patch, such as stopping a motor.</summary>
    [Output("OnRestoreDestruction"), XSharp.Serialization.NotSerializable] public event EntityEvent RestoredDestruction;

    [NotStartupable]
    public int RestorationUpdates
    {
        get => GetConfigurationValue(nameof(RestorationUpdates), 0);
        private set => SetConfigurationValue(nameof(RestorationUpdates), value);
    }

    [NotStartupable]
    public int SlotUpdates
    {
        get => GetConfigurationValue(nameof(SlotUpdates), 0);
        private set => SetConfigurationValue(nameof(SlotUpdates), value);
    }

    // The first update of a five-update import still precedes the flag write.
    internal bool DestructionLatched => GroupBroken && RestorationUpdates != 5;

    internal void RestoreBroken(int updates = 0)
    {
        GroupBroken = true;
        Respawnable = true;
        LeaveCameraGroup();
        RestorationUpdates = updates;
        if (DestructionLatched) RestoredDestruction?.Invoke(this);
        if (updates == 0) RestoredBroken?.Invoke(this);
        else CameraEventSpawner.TrackTerrain(this);
    }

    internal void HoldTerrainSlot(int updates)
    {
        SlotUpdates = updates;
        CameraEventSpawner.TrackTerrain(this);
    }

    internal void AdvanceBrokenTerrain()
    {
        if (RestorationUpdates > 0)
        {
            if (--RestorationUpdates == 4)
            {
                RestoredDestruction?.Invoke(this);
                PlayBreakEffects();
            }
            else if (RestorationUpdates == 0) RestoredBroken?.Invoke(this);
        }
        if (SlotUpdates > 0 && --SlotUpdates == 0)
            ReleaseTerrainSlot();
    }

    private void ReleaseTerrainSlot()
    {
        var slots = CameraEventSpawner.X3EnemySlots;
        slots.Pool.WriteRetainedByte(Index, 0x36, unchecked((byte)SlotUpdates));
        // Dormant placements may already have had their original integer
        // position reapplied by ResetFromInitParams. Retain the slot fractions.
        slots.Pool.TryGetOwnedSlot(Index, out var slot);
        slots.ReleaseSlot(this, slot.ApplyFractions(ProximitySpawnOrigin));
        SlotUpdates = 0;
    }

    public override bool CanSpawnFromProximity() => !SpawnWithGroup && base.CanSpawnFromProximity();
    internal void LeaveCameraGroup()
    {
        if (LethalHitFrame >= 0) LethalHitFrame = -1;
        if (SpawnWithGroup && (Alive || Spawning) && !MarkedToRemove)
            RetireForProximity();
        if (SlotUpdates > 0)
            ReleaseTerrainSlot();
    }

    protected override void OnCreate()
    {
        base.OnCreate(); ContactDamage = 0; SpawnFacedToPlayer = false;
        Static = true; CheckCollisionWithWorld = false; CheckCollisionWithSolidSprites = false;
    }
    protected override void OnSpawn()
    {
        if (LethalHitFrame >= 0) LethalHitFrame = -1;
        ValidatePolicy();
        _ = Logical.MapPatch.Parse(MapReplacements);
        _ = ParseExplosionOffsets(ExplosionOffsets);
        if (StartingHealth <= 0) throw new InvalidOperationException("Breakable StartingHealth must be positive.");
        base.OnSpawn(); Health = StartingHealth; Visible = !string.IsNullOrEmpty(SpriteSheetName);
        CollisionData = CollisionData.NONE; CheckCollisionWithWorld = false; CheckCollisionWithSolidSprites = false;
    }
    private void ValidatePolicy()
    {
        if (accepted != null && parsedAcceptance == AcceptedWeapons && parsedDamage == WeaponDamage && parsedSecondary == SecondaryDamage) return;
        var parsedWeapons = new HashSet<string>((AcceptedWeapons ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries), StringComparer.OrdinalIgnoreCase);
        var primary = ParseDamage(WeaponDamage);
        secondary = ParseDamage(SecondaryDamage);
        accepted = parsedWeapons;
        damages = primary;
        parsedAcceptance = AcceptedWeapons;
        parsedDamage = WeaponDamage;
        parsedSecondary = SecondaryDamage;
    }

    private static Dictionary<string, FixedSingle> ParseDamage(string rules)
    {
        var parsedValues = new Dictionary<string, FixedSingle>(StringComparer.OrdinalIgnoreCase);
        foreach (string rule in (rules ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            int equals = rule.IndexOf('=');
            if (equals <= 0 || !double.TryParse(rule[(equals + 1)..], NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ||
                !double.IsFinite(number) || number < 0 || number > 32767)
                throw new InvalidOperationException("Invalid Breakable WeaponDamage rule: " + rule);
            string name = rule[..equals].Trim();
            if (name.Length == 0 || !parsedValues.TryAdd(name, (FixedSingle)number))
                throw new InvalidOperationException("Invalid or duplicate Breakable WeaponDamage rule: " + rule);
        }
        return parsedValues;
    }
    /// <summary>Can also be used by authoring validation without an entity host.</summary>
    public bool TryResolveWeaponDamage(WeaponAttackIdentity weapon, FixedSingle incoming, out FixedSingle damage)
        => TryResolveImpact(weapon, incoming, false, out damage);
    private bool ResolveContact(Sprite attacker, FixedSingle incoming, out FixedSingle damage)
    {
        var identity = attacker is IWeaponAttackIdentity named ? named.AttackIdentity : new(attacker?.GetType().Name ?? "");
        bool secondaryOnly = HasSecondary && attacker != null && (attacker is ChimeraRideArmor armor
            ? armor.PunchContactPart(this) == 1
            : !attacker.IntersectsHitbox(WorldBounds(Bounds)) && attacker.IntersectsHitbox(WorldBounds(SecondaryBounds)));
        return TryResolveImpact(identity, incoming, secondaryOnly, out damage, (attacker as Weapon)?.ImpactPart);
    }

    internal override FixedSingle ResolvePersistentWeaponDamage(Sprite attacker, FixedSingle fallback)
        => ResolveContact(attacker, fallback, out var damage) ? damage : 0;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!ResolveContact(attacker, damage, out damage))
        {
            if (RejectedWeapons == RejectedWeaponBehavior.Reflect && attacker is Weapon projectile)
            { projectile.ReflectionSoundGame = SoundGame; projectile.Reflect(); }
            return false;
        }
        if (damage <= 0) return false;
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        // X3 $07:BA49 only selects state 04/00 on the lethal contact.
        // $07:BA80 latches the flag and starts the four-update timer on
        // the next visit, even when the weapon ran before us this frame.
        if (Health == 0 && SpawnWithGroup && DestructionMask != 0 && Engine.CurrentGame == Content.OriginalGame.X3)
            LethalHitFrame = SimulationFrame;
        base.OnTakeDamagePost(attacker, damage);
    }

    protected override bool OnBreak() => LethalHitFrame < 0 && base.OnBreak();

    protected override void OnThink()
    {
        if (LethalHitFrame < 0)
        {
            base.OnThink();
            return;
        }
        if (LethalHitFrame == SimulationFrame) return;
        LethalHitFrame = -1;
        Break();
    }

    internal bool TryResolveImpact(WeaponAttackIdentity weapon, FixedSingle incoming, bool secondaryOnly, out FixedSingle damage, string part = null)
    {
        ValidatePolicy();
        string variant = weapon.Weapon + ":" + weapon.Variant;
        string component = string.IsNullOrEmpty(part) ? null : variant + ":" + part;
        if (!secondaryOnly && !accepted.Contains("*") && !accepted.Contains(weapon.Weapon)
            && !accepted.Contains(variant) && (component == null || !accepted.Contains(component)))
        {
            damage = 0;
            return false;
        }

        var rules = secondaryOnly ? secondary : damages;
        if ((component != null && rules.TryGetValue(component, out damage)) || rules.TryGetValue(variant, out damage)
            || rules.TryGetValue(weapon.Weapon, out damage) || rules.TryGetValue("*", out damage))
            return true;
        damage = secondaryOnly ? 0 : incoming;
        return !secondaryOnly;
    }

    private bool HasSecondary => !string.IsNullOrWhiteSpace(SecondaryDamage);
    private Box WorldBounds(Box bounds) => Direction == DefaultDirection ? Origin + bounds : (Origin + bounds).Mirror(Origin);
    public override int HitboxPartCount => HasSecondary ? 2 : 1;
    public override Box GetHitboxPart(int index) => index switch
    {
        0 when HasSecondary => WorldBounds(Bounds),
        1 when HasSecondary => WorldBounds(SecondaryBounds),
        _ => base.GetHitboxPart(index)
    };
    protected override Box GetHitbox() => HasSecondary ? Bounds | SecondaryBounds : Bounds;
    protected override Box GetCollisionBox() => Bounds;
    // A map receiver is anchored to its placed cells. Disabling collision alone
    // does not disable Sprite gravity; it would make this invisible target fall.
    protected override void DoPhysics() { }
    protected override void DropItems() { }
    internal static Vector[] ParseExplosionOffsets(string offsets)
    {
        if (string.IsNullOrWhiteSpace(offsets)) return [];
        return offsets.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(row =>
            {
                var pair = row.Split(',');
                if (pair.Length != 2 || !short.TryParse(pair[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out short x)
                    || !short.TryParse(pair[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out short y))
                    throw new InvalidOperationException("Invalid ExplosionOffsets row: " + row);
                return new Vector(x, y);
            }).ToArray();
    }

    private void PlayBreakEffects()
    {
        BreakEffects?.Invoke(this);
        foreach (var offset in ParseExplosionOffsets(ExplosionOffsets))
        {
            // X3 02:DED5 queues cue 23 even if the small-effect pool is full.
            var point = Origin.RoundToFloor() + offset;
            if (SoundGame != Content.OriginalGame.X3)
            {
                if (Engine.Entities.Count < Consts.MAX_ENTITIES)
                    Engine.SpawnExplosion(point, ExplosionEffectSound.ENEMY_DIE_1, SoundGame);
                continue;
            }
            Engine.EmitX3SmallExplosion(point, GetType().FullName);
        }
    }

    protected override void OnExplode()
    {
        // Keep the placement and its output bindings, never a live damage receiver.
        Respawnable = SpawnWithGroup && DestructionMask != 0;
        if (Respawnable) GroupBroken = true;
        if (ReplaceMapOnBreak)
        {
            var layout = Engine.World.ForegroundLayout; var position = Origin + Consts.WORLD_OFFSET;
            var writes = Logical.MapPatch.Parse(MapReplacements);
            Logical.MapPatch.Write(position, ReplacementTilemap, writes);
            var map = position.X < 0 || position.Y < 0 || position.X >= layout.Width || position.Y >= layout.Height ? null : layout.GetUnderlyingMap(position);
            if (writes.Length == 0 && map != null)
                layout.SetMapLocal(position, ReplacementMapOffset is { } offset ? layout.GetMapByID(map.ID + offset) : map.BrokenReplacement);
        }
        PlayBreakEffects();
        Broken?.Invoke(this);
    }
    [Input("Break")] public void BreakInput() => Break();
}
