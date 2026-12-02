using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using XSharp.Engine.Entities;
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

        var matcher = CreateMatcher(selector);
        var named = engine.Entities.Where(e => CanTarget(e) && matcher(e.TargetName)).ToArray();
        if (named.Length != 0 || !classFallback)
            return named;
        return engine.Entities.Where(e => CanTarget(e) && (matcher(ClassName(e.GetType())) || matcher(e.GetType().Name))).ToArray();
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

    // A deterministic 2-D approximation of the Source crosshair trace. The horizontal
    // aiming ray stops at the viewport boundary; entity hitboxes, not the mouse, are picked.
    // Terrain occlusion is not included in this approximation.
    private Entity FindPicker()
    {
        var player = engine.Player;
        var camera = engine.Camera;
        if (!CanTarget(player) || !player.Alive || camera == null)
            return null;
        double x = (double) player.Origin.X, y = (double) player.Origin.Y;
        bool left = player.Direction == Direction.LEFT;
        double range = left ? x - (double) camera.Left : (double) camera.Right - x;
        if (range < 0)
            return null;
        Entity nearest = null;
        double best = double.PositiveInfinity;
        foreach (var entity in engine.Entities)
        {
            if (!CanTarget(entity) || !entity.Alive || ReferenceEquals(entity, player) || ReferenceEquals(entity, camera) || entity is not Sprite sprite || !sprite.Visible)
                continue;
            Box bounds = entity.Hitbox;
            if (!bounds.IsValid() || !camera.IsVisible(bounds))
                continue;
            double x1 = (double) bounds.LeftTop.X, x2 = (double) bounds.RightBottom.X;
            if (y < (double) bounds.LeftTop.Y || y > (double) bounds.RightBottom.Y || (left ? x1 > x : x2 < x))
                continue;
            double distance = System.Math.Max(0, left ? x - x2 : x1 - x);
            if (distance > range || distance > best || (distance == best && nearest != null && entity.Index >= nearest.Index))
                continue;
            best = distance;
            nearest = entity;
        }
        return nearest;
    }
}
