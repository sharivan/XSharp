using XSharp.Enemies.Common;
using XSharp.Serialization;

namespace XSharp.Enemies.X3;

/// <summary>Convert old placements after field deserialization, before the next update or proximity spawn.</summary>
internal interface IX3LegacyPlacement : ISerializableListener
{
    void ISerializableListener.OnSerialized(Serializer serializer) { }

    static void Restore(ContentEnemy actor, Func<string, object?, object?> read, Action<string, object> store)
    {
        const string key = nameof(ContentEnemy.Subtype);
        ushort saved = read(key, null) is ushort value ? value : (ushort) 0;
        ushort source = actor.Subtype != 0 ? actor.Subtype : saved;
        if (source == 0)
            return;

        // Use the import decoder for both snapshot formats. Preserve an explicit
        // false or zero, and leave the live position and scan/volley timers alone.
        object options = actor.Definition.PlacementParameters(source, default);
        foreach (var option in options.GetType().GetProperties())
        {
            if (option.Name == nameof(actor.Origin))
                continue;
            object selected = read(option.Name, null) ?? option.GetValue(options)!;
            actor.GetType().GetProperty(option.Name)!.SetValue(actor, selected);
            store(option.Name, selected);
        }

        // PostSpawn reapplies the saved placement, so retire both copies.
        if (saved != 0)
            store(key, (ushort) 0);
        actor.Subtype = 0;
    }
}
