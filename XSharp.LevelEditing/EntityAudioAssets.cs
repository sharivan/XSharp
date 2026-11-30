using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Engine.Entities;

namespace XSharp.LevelEditing;

/// <summary>Audio authoring semantics, separate from the UI and playback devices.</summary>
public static class EntityAudioAssets
{
    public static bool IsAudioProperty(string className, string property, PropertyInfo? runtimeProperty = null)
    {
        return className == "ambient_generic" && property.Equals("file", StringComparison.OrdinalIgnoreCase)
                || runtimeProperty?.PropertyType == typeof(string) && runtimeProperty.IsDefined(typeof(AudioAssetAttribute), true);
    }

    public static void Apply(MapDocument document, Guid entityId, string property, string path)
    {
        path = path.Replace('\\', '/');
        if (path.Length != 0 && (!LevelProject.IsEntryName(path) || Path.GetExtension(path).ToLowerInvariant() is not (".wav" or ".mp3" or ".flac")))
            throw new InvalidDataException("Select a WAV, MP3 or FLAC path relative to the sound assets folder.");
        document.UpdateEntity(entityId, entity =>
        {
            string key = entity.Properties.Select(p => p.Key).FirstOrDefault(k => k.Equals(property, StringComparison.OrdinalIgnoreCase)) ?? property;
            if (string.Equals(entity.Properties[key]?.GetValue<string>()?.Replace('\\', '/'), path, StringComparison.OrdinalIgnoreCase))
                return;
            if (entity.ClassName != "ambient_generic" || !property.Equals("file", StringComparison.OrdinalIgnoreCase))
            {
                entity.Properties[key] = path;
                return;
            }
            void Remove(string name)
            {
                foreach (string existing in entity.Properties.Select(p => p.Key).Where(k => k.Equals(name, StringComparison.OrdinalIgnoreCase)).ToArray())
                    entity.Properties.Remove(existing);
            }
            void Set(string name, JsonNode value)
            {
                Remove(name);
                entity.Properties[name] = value;
            }
            Set("file", JsonValue.Create(path)!);
            Set("name", JsonValue.Create("$entity.audio." + entity.Id.ToString("N") + "." + path)!);
            Remove("SoundName"); // An old CLR override must not point playback back at the previous cached sound.
            Set("stopTime", JsonValue.Create(-1)!);
            Set("loopTime", JsonValue.Create(-1)!);
        }, "Select entity audio asset");
    }
}
