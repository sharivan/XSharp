using XSharp.Enemies.Common;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Attach the missing assembly sequence after resolving an older named
/// snapshot. A restored sprite already owns its colliders and animation factory.
/// Replaying OnSpawn would reset its health and fire level outputs again.</summary>
internal static class X3LegacyAnimation
{
    public static bool Attach(ContentEnemy body, Func<string, object?, object?> read, Action<string, object> store)
    {
        var animations = body.Animations;
        if (animations["Original"] != null)
            return false;

        // Constructors and field initializers do not run when reading a snapshot.
        // Old generic bodies had Idle, Move and Attack. Keep their indices stable.
        var sequence = animations.Create("Original", Vector.NULL_VECTOR, 1, 1, 0, false, false);
        sequence.Name = "Original";
        if (body is Caterkiller)
        {
            var belt = animations.Create("Original", Vector.NULL_VECTOR, 1, 1, 0, false, false);
            belt.Name = "Original1";
            body.InitialAnimationName = "Original";
            body.SetCurrentAnimationByName("Original", 0);
        }

        if (body.Definition.PlacementParameters is { } decode)
        {
            // Decode the saved placement once. Do not move a living entity back to its map location.
            const string key = nameof(ContentEnemy.Subtype);
            ushort saved = read(key, null) is ushort source ? source : body.Subtype;
            var options = decode(saved, body.Origin);
            foreach (var option in options.GetType().GetProperties())
            {
                if (option.Name == nameof(body.Origin))
                    continue;
                var value = read(option.Name, null) ?? option.GetValue(options)!;
                body.GetType().GetProperty(option.Name)!.SetValue(body, value);
                store(option.Name, value);
            }
            store(key, (ushort) 0);
            body.Subtype = 0;
        }
        return true;
    }
}
