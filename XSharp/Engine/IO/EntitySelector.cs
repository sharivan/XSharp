using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using XSharp.Engine.Entities;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.IO;

/// <summary>Shared Source-style entity-name resolution. Classname fallback is opt-in for I/O dispatch.</summary>
public sealed class EntitySelector
{
    public static IReadOnlyList<string> ProceduralNames
    {
        get;
    } = Array.AsReadOnly(new[]
        { "!self", "!caller", "!activator", "!player", "!pvsplayer", "!picker" });

    private readonly BaseEngine engine;
    private readonly Dictionary<string, Func<string, bool>> wildcards = new(StringComparer.Ordinal);
    private readonly Func<Guid, Entity> resolveAuthored;
    private readonly Func<Entity, bool> scope;
    internal EntitySelector(BaseEngine engine, Func<Guid, Entity> resolveAuthored, Func<Entity, bool> scope = null)
    {
        this.engine = engine;
        this.resolveAuthored = resolveAuthored;
        this.scope = scope;
    }

    public static bool IsProcedural(string name)
    {
        return name != null && name.StartsWith('!');
    }

    public static bool IsKnownProcedural(string name)
    {
        return ProceduralNames.Contains(name, StringComparer.OrdinalIgnoreCase);
    }

    public static bool IsDynamic(string name)
    {
        return IsProcedural(name) || (name != null && (name.Contains('*') || name.Contains('?')));
    }

    public static string ClassName(Type type)
    {
        return type.GetCustomAttribute<EntityAttribute>(false)?.ClassName ?? type.Name;
    }

    internal bool Exists(Entity entity)
    {
        return entity is not null && entity.Index >= 0 && entity.Index < engine.Entities.Items.Count && ReferenceEquals(engine.Entities[entity.Index], entity);
    }

    internal bool CanTarget(Entity entity)
    {
        return Exists(entity) && !entity.MarkedToRemove && (scope == null || scope(entity));
    }

    public Entity FindFirst(string selector, EntityIOContext context = default, bool classFallback = false)
    {
        return FindAll(selector, context, classFallback).FirstOrDefault();
    }

    public IEnumerable<Entity> FindAll(string selector, EntityIOContext context = default, bool classFallback = false)
    {
        if (string.IsNullOrWhiteSpace(selector))
            return [];
        if (IsProcedural(selector))
        {
            if (!IsKnownProcedural(selector))
                throw new InvalidDataException($"Unknown procedural entity name '{selector}'.");
            var procedural = FindProcedural(selector, context);
            return CanTarget(procedural) ? [procedural] : [];
        }
        if (selector.StartsWith('@') && Guid.TryParse(selector.AsSpan(1), out var id) || Guid.TryParse(selector, out id))
        {
            var entity = resolveAuthored(id);
            return CanTarget(entity) ? [entity] : [];
        }
        if (selector.StartsWith('#') && int.TryParse(selector.AsSpan(1), out int index))
            return engine.Entities.Where(e => CanTarget(e) && e.Index == index).ToArray();

        var matcher = NameMatcher(selector);
        var named = engine.Entities.Where(e => CanTarget(e) && matcher(e.TargetName)).ToArray();
        if (named.Length != 0 || !classFallback)
            return named;
        return engine.Entities.Where(e => CanTarget(e) &&
            ((e.MapClassName is { } alias && matcher(alias)) ||
             matcher(ClassName(e.GetType())) || matcher(e.GetType().Name))).ToArray();
    }

    // Cache compiled patterns, never matches. Both target names and layout membership
    // may change between queries. Bound the cache for selectors supplied by scripts.
    internal Func<string, bool> NameMatcher(string selector)
    {
        if (!selector.Contains('*') && !selector.Contains('?'))
            return CreateMatcher(selector);
        if (!wildcards.TryGetValue(selector, out var matcher))
        {
            matcher = CreateMatcher(selector);
            if (wildcards.Count >= 64) wildcards.Clear();
            wildcards.Add(selector, matcher);
        }
        return matcher;
    }

    public static Func<string, bool> CreateMatcher(string selector)
    {
        if (selector == null)
            return _ => false;
        if (!selector.Contains('*') && !selector.Contains('?'))
            return name => selector.Equals(name, StringComparison.OrdinalIgnoreCase);
        var regex = new Regex("^" + Regex.Escape(selector).Replace("\\*", ".*").Replace("\\?", ".") + "$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);
        return name => regex.IsMatch(name ?? "");
    }

    public Entity FindProcedural(string selector, EntityIOContext context = default)
    {
        var result = selector?.ToLowerInvariant() switch
        {
            "!self" => context.Self,
            "!caller" => context.Caller,
            "!activator" => context.Activator,
            "!player" => engine.Player,
            "!pvsplayer" => FindPvsPlayer(context),
            "!picker" => FindPicker(),
            _ => null
        };
        return CanTarget(result) ? result : null;
    }

    // XSharp has no BSP/PVS: a camera-sized rectangle centred on the searching entity
    // defines potential visibility, rather than the viewport's current scroll position.
    private Entity FindPvsPlayer(EntityIOContext context)
    {
        var player = engine.Player;
        var origin = CanTarget(context.Self) ? context.Self : context.Activator;
        var camera = engine.Camera;
        if (!CanTarget(player) || !player.Alive)
            return null;
        if (!CanTarget(origin))
            return player; // Source fallback without a searching entity or activator.
        if (camera == null)
            return null;
        return System.Math.Abs((double) (player.Origin.X - origin.Origin.X)) <= (double) camera.Width / 2 &&
               System.Math.Abs((double) (player.Origin.Y - origin.Origin.Y)) <= (double) camera.Height / 2 ? player : null;
    }

    // Source player.cpp first traces collidable bodies, then falls back to
    // entitylist.cpp's best facing dot (>0.95), deliberately allowing walls.
    // XSharp projects the aim into 2D at the player's hitbox centre.
    private Entity FindPicker()
    {
        var player = engine.Player;
        if (!CanTarget(player) || !player.Alive) return null;
        Vector origin = player.Hitbox.IsValid() ? player.Hitbox.Center : player.Origin;
        var playerLayout = engine.EntityLayout(player);
        bool left = player.Direction == Direction.LEFT;
        Sprite traced = null, fallback = null;
        double nearest = double.PositiveInfinity, bestDot = 0.95;
        foreach (var entity in engine.Entities)
        {
            if (!CanTarget(entity) || !entity.Alive || ReferenceEquals(entity, player) ||
                entity is not Sprite sprite || sprite is XSharp.Engine.Entities.HUD.HUD ||
                !ReferenceEquals(engine.EntityLayout(sprite), playerLayout))
                continue;
            Box bounds = sprite.Hitbox;
            if (!bounds.IsValid() || bounds.Width <= 0 || bounds.Height <= 0) continue;
            if (sprite.CheckTouchingEntities || sprite.CollisionData.IsSolid())
            {
                double? hit = HorizontalRay.IntersectionDistance(origin, left, bounds);
                if (hit is { } distance && (distance < nearest || distance == nearest && (traced == null || sprite.Index < traced.Index)))
                {
                    traced = sprite;
                    nearest = distance;
                }
            }
            double dx = (double)bounds.Center.X - (double)origin.X;
            double dy = (double)bounds.Center.Y - (double)origin.Y;
            double length = System.Math.Sqrt(dx * dx + dy * dy);
            if (length == 0) continue;
            double dot = (left ? -dx : dx) / length;
            if (dot <= bestDot) continue;
            bestDot = dot; fallback = sprite;
        }
        if (traced != null && !(engine.World?.FirstSolidOnHorizontalRay(origin, left, nearest) is { } wall && wall <= nearest))
            return traced;
        return fallback;
    }
}
