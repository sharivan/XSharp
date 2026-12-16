using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using XSharp.Engine.Collision;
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
    [Output("OnBreak")] public event EntityEvent Broken;

    [XSharp.Serialization.NotSerializable] private string parsedAcceptance, parsedDamage;
    [XSharp.Serialization.NotSerializable] private HashSet<string> accepted;
    [XSharp.Serialization.NotSerializable] private Dictionary<string, FixedSingle> damages;

    protected override void OnCreate()
    {
        base.OnCreate(); ContactDamage = 0; SpawnFacedToPlayer = false;
        Static = true; CheckCollisionWithWorld = false; CheckCollisionWithSolidSprites = false;
    }
    protected override void OnSpawn()
    {
        ValidatePolicy();
        _ = ReadMapReplacements();
        if (StartingHealth <= 0) throw new InvalidOperationException("Breakable StartingHealth must be positive.");
        base.OnSpawn(); Health = StartingHealth; Visible = !string.IsNullOrEmpty(SpriteSheetName);
        CollisionData = CollisionData.NONE; CheckCollisionWithWorld = false; CheckCollisionWithSolidSprites = false;
    }
    private void ValidatePolicy()
    {
        if (accepted != null && parsedAcceptance == AcceptedWeapons && parsedDamage == WeaponDamage) return;
        var parsedWeapons = new HashSet<string>((AcceptedWeapons ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries), StringComparer.OrdinalIgnoreCase);
        var parsedValues = new Dictionary<string, FixedSingle>(StringComparer.OrdinalIgnoreCase);
        foreach (string rule in (WeaponDamage ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            int equals = rule.IndexOf('=');
            if (equals <= 0 || !double.TryParse(rule[(equals + 1)..], NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ||
                !double.IsFinite(number) || number < 0 || number > 32767)
                throw new InvalidOperationException("Invalid Breakable WeaponDamage rule: " + rule);
            string name = rule[..equals].Trim();
            if (name.Length == 0 || !parsedValues.TryAdd(name, (FixedSingle)number))
                throw new InvalidOperationException("Invalid or duplicate Breakable WeaponDamage rule: " + rule);
        }
        accepted = parsedWeapons;
        damages = parsedValues;
        parsedAcceptance = AcceptedWeapons; parsedDamage = WeaponDamage;
    }
    private (int X, int Y, int Map)[] ReadMapReplacements()
    {
        return (MapReplacements ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(row =>
            {
                var cells = row.Split(',', StringSplitOptions.TrimEntries);
                if (cells.Length != 3 || !int.TryParse(cells[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int x)
                    || !int.TryParse(cells[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int y)
                    || !int.TryParse(cells[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int map)
                    || map < 0 || System.Math.Abs((long)x) > 65535 || System.Math.Abs((long)y) > 65535)
                    throw new InvalidOperationException("Invalid Breakable MapReplacements row: " + row);
                return (x, y, map);
            }).ToArray();
    }
    /// <summary>Can also be used by authoring validation without an entity host.</summary>
    public bool TryResolveWeaponDamage(WeaponAttackIdentity weapon, FixedSingle incoming, out FixedSingle damage)
    {
        ValidatePolicy(); string exact = weapon.Weapon + ":" + weapon.Variant;
        if (!(accepted.Contains("*") || accepted.Contains(weapon.Weapon) || accepted.Contains(exact)))
        { damage = 0; return false; }
        if (!damages.TryGetValue(exact, out damage) && !damages.TryGetValue(weapon.Weapon, out damage) && !damages.TryGetValue("*", out damage)) damage = incoming;
        return true;
    }
    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        var identity = attacker is IWeaponAttackIdentity named ? named.AttackIdentity : new(attacker?.GetType().Name ?? "");
        if (!TryResolveWeaponDamage(identity, damage, out damage))
        {
            if (RejectedWeapons == RejectedWeaponBehavior.Reflect && attacker is Weapon projectile)
            { projectile.ReflectionSoundGame = SoundGame; projectile.Reflect(); }
            return false;
        }
        if (damage <= 0) return false;
        return base.OnTakeDamage(attacker, ref damage);
    }
    protected override Box GetHitbox() => Bounds;
    protected override Box GetCollisionBox() => Bounds;
    // A map receiver is anchored to its placed cells. Disabling collision alone
    // does not disable Sprite gravity; it would make this invisible target fall.
    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override void OnExplode()
    {
        Respawnable = false;
        if (ReplaceMapOnBreak)
        {
            var layout = Engine.World.ForegroundLayout; var position = Origin + Consts.WORLD_OFFSET;
            var writes = ReadMapReplacements();
            // Resolve every map before mutating the layout, so an invalid authored
            // map reference cannot leave only half of the replacement applied.
            var resolved = writes.Select(write => (write.X, write.Y, Map: string.IsNullOrEmpty(ReplacementTilemap)
                ? layout.GetMapByID(write.Map) ?? throw new InvalidOperationException("Unknown replacement map: " + write.Map)
                : Engine.ResolveLevelMap(ReplacementTilemap, write.Map))).ToArray();
            foreach (var write in resolved)
            {
                var point = position + (write.X, write.Y);
                if (point.X >= 0 && point.Y >= 0 && point.X < layout.Width && point.Y < layout.Height)
                    layout.SetMapLocal(point, write.Map);
            }
            var map = position.X < 0 || position.Y < 0 || position.X >= layout.Width || position.Y >= layout.Height ? null : layout.GetUnderlyingMap(position);
            if (writes.Length == 0 && map != null)
                layout.SetMapLocal(position, ReplacementMapOffset is { } offset ? layout.GetMapByID(map.ID + offset) : map.BrokenReplacement);
        }
        Broken?.Invoke(this);
    }
    [Input("Break")] public void BreakInput() => Break();
}
