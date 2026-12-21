using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.IO;

public sealed partial class EntityOutputSystem
{
    private sealed record RuntimeOwner(Guid Connection, string Owner);
    private readonly Dictionary<Guid, string> runtimeOwners = [];

    /// <summary>Source AddOutput: append to one entity lifetime's output action
    /// list, or change an explicitly declared data property. Authored connections
    /// and already queued actions are preserved; malformed requests warn once.</summary>
    public bool AddOutput(Entity owner, string definition)
    {
        if (!Selector.CanTarget(owner)) return false;
        string token = Token(owner);
        try
        {
            if (string.IsNullOrWhiteSpace(definition) || definition.Length > 16384)
                throw new InvalidDataException("AddOutput expects '<output or property> <value>'.");
            int separator = definition.IndexOf(' ');
            if (separator < 1) throw new InvalidDataException("AddOutput requires a name and value.");
            string name = definition[..separator], value = definition[(separator + 1)..];
            var schema = EntitySchema.Describe(EntitySelector.ClassName(owner.GetType()), owner.GetType());
            var output = engine.GetOutputByTarget(owner, name) ?? schema.Outputs.FirstOrDefault(o => o.Name.Equals(name, StringComparison.OrdinalIgnoreCase)).Event;
            if (output == null)
            {
                var property = schema.Properties.FirstOrDefault(p =>
                    p.GetCustomAttribute<PropertyAttribute>()?.Matches(p.Name, name) == true);
                if (property == null) throw new InvalidDataException($"'{name}' is not a declared output or data property.");
                string json = JsonSerializer.Serialize(value);
                if (property.PropertyType == typeof(Vector) || property.PropertyType == typeof(XSharp.Math.Geometry.Vector2))
                {
                    if (value.TrimStart().StartsWith('{')) json = value;
                    else
                    {
                        var parts = value.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length is not (2 or 3) || parts.Length == 3 && double.Parse(parts[2], CultureInfo.InvariantCulture) != 0)
                            throw new InvalidDataException("A 2D position requires x y (optionally followed by zero z).");
                        json = JsonSerializer.Serialize(new { x = double.Parse(parts[0], CultureInfo.InvariantCulture), y = double.Parse(parts[1], CultureInfo.InvariantCulture) });
                    }
                }
                else if (property.PropertyType == typeof(Box)) json = value;
                using var document = JsonDocument.Parse(json);
                object converted = EntitySchema.ConvertValue(document.RootElement, property.PropertyType);
                if (converted is EntityDataReference reference)
                {
                    var context = CurrentContext.WithSelf(owner);
                    if (owner is LogicalBranchListener listener && property.PropertyType == typeof(LogicalBranch))
                        return BindBranchGroup(listener, property, reference.Target, context, placement: false);
                    converted = ResolveReference(reference, context);
                    if (property.Name == nameof(Entity.Parent))
                        return owner.SetParent((Entity)converted);
                }
                // Runtime KeyValue must not rewrite a proximity placement's startup defaults.
                property.SetValue(owner, converted);
                return true;
            }

            _ = new OutputBridge(this, Guid.Empty, owner).Create(output.EventHandlerType);
            RetireRuntimeOutputs();
            if (connections.Count >= 4096) throw new InvalidDataException("The entity output connection list is full.");
            // ESC separates literal fields, including script or message text
            // containing commas and colons. Only normalize the legacy syntax.
            var fields = value.Contains((char)27) ? value.Split((char)27) : value.Replace(':', ',').Split(',');
            if (fields.Length is < 1 or > 5 || string.IsNullOrWhiteSpace(fields[0]))
                throw new InvalidDataException("Invalid AddOutput connection fields.");
            string Field(int index) => index < fields.Length ? fields[index] : "";
            string target = Field(0), input = string.IsNullOrEmpty(Field(1)) ? "Use" : Field(1);
            ValidateSelector(target, input);
            double delay = string.IsNullOrEmpty(Field(3)) ? 0 : double.Parse(Field(3), NumberStyles.Float, CultureInfo.InvariantCulture);
            int count = string.IsNullOrEmpty(Field(4)) ? -1 : int.Parse(Field(4), NumberStyles.Integer, CultureInfo.InvariantCulture);
            if (count == 0) count = -1; // Source treats explicit zero as unlimited.
            if (!double.IsFinite(delay) || delay is < 0 or > 86400 || count < -1)
                throw new InvalidDataException("Invalid AddOutput delay or fire count.");
            var connection = new LevelOutputConnection(Guid.NewGuid(), "#" + owner.Index, name, target, input, Field(2), delay, MaxFireCount: count);
            // Source prepends actions. Rebuild only generated handlers for this
            // owner's output so multicast order agrees with the action list.
            foreach (var key in subscriptions.Keys.Where(key => ReferenceEquals(key.Item2, owner) && subscriptions[key].Event == output).ToArray())
            {
                var old = subscriptions[key]; old.Event.RemoveEventHandler(old.Source, old.Handler); subscriptions.Remove(key);
            }
            connections.Insert(0, connection);
            connectionsById.Add(connection.Id, connection);
            runtimeOwners.Add(connection.Id, token);
            Bind();
            return !isolated.Contains(connection.Id);
        }
        catch (Exception error)
        {
            WarnOnce($"add-output|{token}|{Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(definition ?? "")))}", $"AddOutput on '{owner.TargetName}': {error.GetBaseException().Message}");
            return false;
        }
    }

    private void RetireRuntimeOutputs()
    {
        if (runtimeOwners.Count == 0) return;
        var queued = pending.Select(call => call.Connection).ToHashSet();
        foreach (var id in runtimeOwners.Where(p => !queued.Contains(p.Key) &&
            (Resolve(p.Value) == null || connectionsById.GetValueOrDefault(p.Key) is { FireLimit: >= 0 } connection &&
                fireCounts.GetValueOrDefault((p.Key, p.Value)) >= connection.FireLimit)).Select(p => p.Key).ToArray())
        {
            connectionsById.Remove(id);
            runtimeOwners.Remove(id); connections.RemoveAll(c => c.Id == id); isolated.Remove(id); legacyConsumed.Remove(id);
            foreach (var key in fireCounts.Keys.Where(k => k.Connection == id).ToArray()) fireCounts.Remove(key);
        }
        if (rejectedInputs.Count != 0)
            rejectedInputs.RemoveWhere(key => !connectionsById.ContainsKey(key.Connection));
    }
}
