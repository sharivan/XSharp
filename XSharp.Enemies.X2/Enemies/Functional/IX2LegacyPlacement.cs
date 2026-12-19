using XSharp.Enemies.Common;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>One-time conversion of X2 placement options. Called after the object's
/// fields have been read, before any controller or proximity spawn can run.</summary>
internal interface IX2LegacyPlacement : ISerializableListener
{
    void ISerializableListener.OnSerialized(Serializer serializer) { }

    static void Restore(ContentEnemy actor, Serializer serializer, Func<string, object?, object?> read,
        Action<string, object> store)
    {
        const string legacyKey = nameof(ContentEnemy.Subtype);
        ushort saved = read(legacyKey, null) is ushort value ? value : (ushort) 0;
        ushort source = actor.Subtype != 0 ? actor.Subtype : saved;
        bool positional = serializer is BinarySerializer { MemberMetadata: false };
        if (source == 0 && !positional)
            return;

        // The generator ignores its placement. Only its child (object 58) used bit 0.
        // The other actors share their current level-import decoder.
        object options = actor is Tubamail
            ? new { Descends = (source & 1) != 0 }
            : actor.Definition.PlacementParameters(source, default);
        foreach (var option in options.GetType().GetProperties())
        {
            // Applying the entire placement would teleport an already moving actor.
            if (option.Name == nameof(actor.Origin))
                continue;
            object? configured = read(option.Name, null);
            if (source == 0 && configured is null)
                continue;
            var property = actor.GetType().GetProperty(option.Name)!;
            // An explicit false or zero is as authoritative as a non-default option.
            object selected = configured ?? option.GetValue(options)!;
            if (configured is null)
                store(option.Name, selected);
            property.SetValue(actor, selected);
        }

        // PostSpawn reapplies the original configuration. Clear both old copies.
        if (saved != 0)
            store(legacyKey, (ushort) 0);
        actor.Subtype = 0;
    }
}
