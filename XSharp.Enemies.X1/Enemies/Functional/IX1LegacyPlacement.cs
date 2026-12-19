using XSharp.Enemies.Common;
using XSharp.Serialization;

namespace XSharp.Enemies.X1;

/// <summary>Translate old placements once, including direct factory initializers and live snapshots.
/// New placement options use the existing configuration dictionary exclusively.</summary>
internal interface IX1LegacyPlacement : ISerializableListener
{
    void ISerializableListener.OnSerialized(Serializer serializer) { }

    static void Restore(ContentEnemy actor, Func<string, object?, object?> read, Action<string, object> store)
    {
        const string key = nameof(ContentEnemy.Subtype);
        ushort saved = read(key, null) is ushort previous ? previous : (ushort) 0;
        ushort source = actor.Subtype != 0 ? actor.Subtype : saved;
        if (source == 0)
            return;

        var options = actor.Definition.PlacementParameters(source, default);
        foreach (var option in options.GetType().GetProperties())
        {
            // A moving actor keeps its current position and state. Explicit false and zero win.
            if (option.Name != nameof(actor.Origin) && read(option.Name, null) == null)
                store(option.Name, option.GetValue(options)!);
        }

        if (saved != 0)
            store(key, (ushort) 0);
        actor.Subtype = 0;
    }
}
