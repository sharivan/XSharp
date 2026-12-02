using System.Text.Json.Nodes;

namespace XSharp.LevelEditing;

/// <summary>Source-style typed keyvalues. Native bit layouts remain in the adapter definition.</summary>
public static class EntityClassKeyValues
{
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
