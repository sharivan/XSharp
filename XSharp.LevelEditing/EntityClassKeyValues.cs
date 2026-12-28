using System.Text.Json.Nodes;

namespace XSharp.LevelEditing;

/// <summary>Source-style typed keyvalues. Native bit layouts remain in the adapter definition.</summary>
public static class EntityClassKeyValues
{
    // Engine keyvalues accept Origin in any casing. The compiler and the
    // package reader use the canonical spelling for a placed entity.
    internal static void NormalizeOrigin(JsonObject properties)
    {
        var aliases = properties.Select(p => p.Key)
            .Where(key => key != "origin" && key.Equals("origin", StringComparison.OrdinalIgnoreCase)).ToArray();
        foreach (var key in aliases)
        {
            var value = properties[key];
            properties.Remove(key);
            properties["origin"] ??= value;
        }
    }

    internal static JsonNode? EffectiveProperty(ProjectEntity entity, EntityClassDefinition? definition, string name, string? alias = null)
    {
        bool TryRead(JsonObject values, out JsonNode? value)
        {
            if (values.TryGetPropertyValue(name, out value)) return true;
            foreach (var pair in values)
                if (pair.Key.Equals(name, StringComparison.OrdinalIgnoreCase) ||
                    pair.Key.Equals(alias, StringComparison.OrdinalIgnoreCase))
                {
                    value = pair.Value;
                    return true;
                }
            return false;
        }
        if (TryRead(entity.Properties, out var value) || TryRead(entity.RuntimeProperties, out value)) return value;
        return definition != null && TryRead(definition.Defaults, out value) ? value : null;
    }

    public static JsonObject RuntimeProperties(ProjectEntity entity, EntityClassDefinition? definition)
    {
        var result = definition?.Defaults.DeepClone().AsObject() ?? new JsonObject();
        foreach (var value in entity.RuntimeProperties)
            result[value.Key] = value.Value?.DeepClone();
        foreach (var value in entity.Properties)
            result[value.Key] = value.Value?.DeepClone();
        foreach (var key in definition?.KeyValues ?? [])
        {
            if (!entity.Properties.TryGetPropertyValue(key.Name, out var value))
                continue;
            int number = key.Type == "bool" ? value!.GetValue<bool>() ? 1 : 0 : key.Type == "choice"
                ? key.Choices.TryGetValue(value!.GetValue<string>(), out int choice) ? choice : throw new InvalidDataException("Unknown value for " + key.Name)
                : value!.GetValue<int>();
            long bits = key.Nonzero ? number == 0 ? 0 : key.Mask & -key.Mask : (long) number << key.Shift;
            if (number < 0 || (bits & ~key.Mask) != 0)
                throw new InvalidDataException("Value exceeds the adapter range for " + key.Name);
            result["subid"] = ((int) LevelSettingsEditor.Number(result["subid"]) & ~key.Mask) | (int) bits;
            result.Remove(key.Name);
        }
        // The loader reads the first target name, while property binding can
        // consume a later parent alias. Emit only the value shown in the editor
        // when multiple spellings survived the case-sensitive JSON merge.
        void ResolveLink(string name, string? alias = null)
        {
            if (result.Count < 2) return;
            string? first = null;
            List<string>? spellings = null;
            foreach (var pair in result)
            {
                string key = pair.Key;
                if (!key.Equals(name, StringComparison.OrdinalIgnoreCase) &&
                    !key.Equals(alias, StringComparison.OrdinalIgnoreCase)) continue;
                if (first == null) first = key;
                else (spellings ??= [first]).Add(key);
            }
            if (spellings == null) return;
            foreach (string key in spellings) result.Remove(key);
            result[name] = EffectiveProperty(entity, definition, name, alias)?.DeepClone();
        }

        ResolveLink("targetname");
        ResolveLink("Parent", "parentname");
        NormalizeOrigin(result);
        SpriteLayerEditor.MergeLayer(result, entity, definition);
        return result;
    }
    public static object Value(ProjectEntity entity, EntityClassDefinition definition, EntityKeyValueDefinition key)
    {
        if (entity.Properties.TryGetPropertyValue(key.Name, out var explicitValue))
            return key.Type == "bool" ? explicitValue!.GetValue<bool>() : key.Type == "choice" ? explicitValue!.GetValue<string>()! : explicitValue!.GetValue<int>();
        int subtype = (int) LevelSettingsEditor.Number(entity.RuntimeProperties["subid"] ?? definition.Defaults["subid"]);
        int value = key.Nonzero ? (subtype & key.Mask) != 0 ? 1 : 0 : (subtype & key.Mask) >> key.Shift;
        return key.Type == "bool" ? value != 0 : key.Type == "choice" ? key.Choices.FirstOrDefault(c => c.Value == value).Key ?? "Imported variant" : value;
    }
}
