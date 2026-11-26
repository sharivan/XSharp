using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Serialization;

namespace XSharp.Engine.IO;

public sealed record LevelOutputConnection(Guid Id, string Source, string Output, string Target, string Input, string Parameter = "", double Delay = 0, bool Once = false);

/// <summary>Level-owned Source-style event queue. Generated subscriptions are rebuilt, while delays/once/identity are saved.</summary>
public sealed class EntityOutputSystem
{
    private sealed record Pending(long Frame, long Order, Guid Connection, string Caller, string Activator, string Value);
    private sealed record Identity(int Index, string Token);
    private sealed record AuthoredIdentity(Guid Id, int Index);
    private sealed record PropertyLink(string Owner, string Property, string Target);
    private sealed record Snapshot(LevelOutputConnection[] Connections, Pending[] Pending, Guid[] Consumed, Identity[] Identities, long Order, AuthoredIdentity[] Authored = null, PropertyLink[] Links = null, Guid[] Isolated = null, string[] ManualFaults = null);
    private sealed record Subscription(Entity Source, EventInfo Event, Delegate Handler);
    private sealed class SubscriptionComparer : IEqualityComparer<(Guid, Entity)>
    {
        public bool Equals((Guid, Entity) x, (Guid, Entity) y) => x.Item1 == y.Item1 && ReferenceEquals(x.Item2, y.Item2);
        public int GetHashCode((Guid, Entity) value) => HashCode.Combine(value.Item1, RuntimeHelpers.GetHashCode(value.Item2));
    }
    private readonly BaseEngine engine;
    private readonly List<LevelOutputConnection> connections = [];
    private readonly List<Pending> pending = [];
    private readonly HashSet<Guid> consumed = [];
    private readonly Dictionary<(Guid, Entity), Subscription> subscriptions = new(new SubscriptionComparer());
    private readonly Dictionary<Guid, Entity> authored = [];
    private readonly Dictionary<Entity, string> identities = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<Guid> isolated = [];
    private readonly HashSet<string> manualFaults = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<PropertyLink> propertyLinks = [];
    private long order, budgetFrame = -1, warnedFrame = -1;
    private int budget, generation;
    public IReadOnlyList<LevelOutputConnection> Connections => connections;
    public int PendingCount => pending.Count;
    public int IsolatedCount => isolated.Count + manualFaults.Count;
    public bool HasState => connections.Count != 0 || propertyLinks.Count != 0 || authored.Count != 0 || manualFaults.Count != 0;
    public EntityOutputSystem(BaseEngine engine) => this.engine = engine;
    public void Configure(IEnumerable<LevelOutputConnection> definitions)
    {
        var all = definitions.ToArray();
        if (all.Length > 4096 || all.Any(c => c == null) || all.Select(c => c.Id).Distinct().Count() != all.Length || all.Any(c => c.Id == Guid.Empty || !double.IsFinite(c.Delay) || c.Delay is < 0 or > 86400))
            throw new InvalidDataException("Invalid level output connections.");
        Reset(); connections.AddRange(all.Select(c => c with { Source = c.Source ?? "", Output = c.Output ?? "", Target = c.Target ?? "", Input = c.Input ?? "", Parameter = c.Parameter ?? "" }));
    }
    public void Unbind()
    { foreach (var item in subscriptions.Values) item.Event.RemoveEventHandler(item.Source, item.Handler); subscriptions.Clear(); }
    public void Reset()
    { generation++; Unbind(); connections.Clear(); pending.Clear(); consumed.Clear(); identities.Clear(); authored.Clear(); isolated.Clear(); manualFaults.Clear(); propertyLinks.Clear(); order = 0; budgetFrame = -1; warnedFrame = -1; }
    private void Isolate(Guid id, string reason)
    {
        if (!isolated.Add(id)) return;
        pending.RemoveAll(p => p.Connection == id);
        foreach (var key in subscriptions.Keys.Where(k => k.Item1 == id).ToArray())
        { var item = subscriptions[key]; item.Event.RemoveEventHandler(item.Source, item.Handler); subscriptions.Remove(key); }
        var connection = connections.FirstOrDefault(c => c.Id == id);
        Warn($"Connection {id}: {connection?.Source}.{connection?.Output} -> {connection?.Target}.{connection?.Input} isolated: {reason}");
    }
    public void LinkProperty(Entity owner, string property, string target)
    {
        string token = Token(owner); propertyLinks.RemoveAll(p => p.Owner == token && p.Property == property);
        propertyLinks.Add(new(token, property, target));
    }
    public Entity ResolveReference(EntityDataReference reference, Entity caller = null, Entity activator = null)
    {
        var entity = Targets(reference.Target, caller, activator).FirstOrDefault();
        if (entity != null && !reference.Type.IsInstanceOfType(entity)) throw new InvalidDataException("An entity reference has the wrong class.");
        return entity;
    }
    public void RegisterEntity(Guid id, Entity entity)
    { authored[id] = entity; Token(entity); }
    private IEnumerable<Entity> Sources(string source) => source.StartsWith('@') && Guid.TryParse(source.AsSpan(1), out var id)
        ? authored.TryGetValue(id, out var entity) && Exists(entity) ? [entity] : []
        : engine.Entities.Where(e => source.Equals(e.TargetName, StringComparison.OrdinalIgnoreCase));
    private bool Exists(Entity entity) => entity != null && entity.Index >= 0 && entity.Index < engine.Entities.Items.Count && ReferenceEquals(engine.Entities[entity.Index], entity);
    private string Token(Entity entity)
    { if (entity == null) return null; if (!identities.TryGetValue(entity, out string token)) identities.Add(entity, token = Guid.NewGuid().ToString("N")); return token; }
    private Entity Resolve(string token) => token == null ? null : identities.FirstOrDefault(p => p.Value == token && Exists(p.Key)).Key;
    public void Bind()
    {
        foreach (var key in subscriptions.Keys.Where(k => !Exists(k.Item2) || !connections.Any(c => c.Id == k.Item1 && Sources(c.Source).Any(e => ReferenceEquals(e, k.Item2)))).ToArray())
        { var item = subscriptions[key]; item.Event.RemoveEventHandler(item.Source, item.Handler); subscriptions.Remove(key); }
        foreach (var entity in identities.Keys.Where(e => !Exists(e)).ToArray()) identities.Remove(entity);
        foreach (var id in authored.Keys.Where(id => !Exists(authored[id])).ToArray()) authored.Remove(id);
        foreach (var link in propertyLinks.ToArray())
        {
            var owner = Resolve(link.Owner); if (owner == null) { propertyLinks.Remove(link); continue; }
            var target = Targets(link.Target, owner, null).FirstOrDefault(); if (target == null) continue;
            try
            {
                var property = owner.GetType().GetProperty(link.Property);
                if (property == null || !property.PropertyType.IsInstanceOfType(target)) throw new InvalidDataException("Entity reference has the wrong property/class.");
                owner.ApplyLevelProperty(link.Property, target);
            }
            catch (Exception error) { engine.LogError(error.GetBaseException().Message, "Entity property link"); }
            propertyLinks.Remove(link);
        }
        foreach (var connection in connections)
        {
            if (isolated.Contains(connection.Id)) continue;
            if (string.IsNullOrWhiteSpace(connection.Source) || string.IsNullOrWhiteSpace(connection.Output) || string.IsNullOrWhiteSpace(connection.Target) || string.IsNullOrWhiteSpace(connection.Input))
            { Isolate(connection.Id, "Source, output, target and input names must be set."); continue; }
            foreach (var source in Sources(connection.Source))
            {
                if (isolated.Contains(connection.Id)) break;
                if (subscriptions.ContainsKey((connection.Id, source))) continue;
                try
                {
                    var output = engine.GetOutputByTarget(source, connection.Output) ?? EntitySchema.Describe(source.GetType().Name, source.GetType()).Outputs.FirstOrDefault(o => o.Name.Equals(connection.Output, StringComparison.OrdinalIgnoreCase)).Event
                        ?? throw new InvalidDataException($"Output '{connection.Output}' is not exposed by '{source.TargetName}'.");
                    var bridge = new OutputBridge(this, connection.Id, source); var handler = bridge.Create(output.EventHandlerType);
                    output.AddEventHandler(source, handler); subscriptions.Add((connection.Id, source), new(source, output, handler)); Token(source);
                }
                catch (Exception error) { Isolate(connection.Id, error.GetBaseException().Message); }
            }
        }
    }
    private void Queue(Guid id, Entity source, Entity activator, object value)
    {
        if (isolated.Contains(id)) return;
        var connection = connections.FirstOrDefault(c => c.Id == id); if (connection == null) return;
        if (connection.Once && consumed.Contains(id)) return;
        if (pending.Count >= 4096) { Isolate(id, "The entity output queue is full."); return; }
        if (value is FixedSingle single) value = (double)single; else if (value is FixedDouble fixedDouble) value = (double)fixedDouble;
        object Position(XSharp.Math.Fixed.Geometry.Vector vector) => new { x = (double)vector.X, y = (double)vector.Y };
        if (value is XSharp.Math.Fixed.Geometry.Vector vector) value = Position(vector);
        else if (value is XSharp.Math.Geometry.Vector2 vector2) value = new { x = vector2.X, y = vector2.Y };
        else if (value is XSharp.Math.Fixed.Geometry.Box box) value = new { origin = Position(box.Origin), mins = Position(box.Mins), maxs = Position(box.Maxs) };
        string json;
        try { json = value == null ? null : JsonSerializer.Serialize(value); }
        catch (ArgumentException) { Isolate(id, "An entity output supplied a nonfinite or unsupported value."); return; }
        if (json?.Length > 16384) { Isolate(id, "An entity output value exceeded its size limit."); return; }
        pending.Add(new(engine.FrameCounter + checked((long)System.Math.Ceiling(connection.Delay * Consts.TICKRATE)), order++, id, Token(source), Token(activator), json));
        if (connection.Once) consumed.Add(id);
    }
    public void Drain()
    {
        if (budgetFrame != engine.FrameCounter) { budgetFrame = engine.FrameCounter; budget = 256; }
        while (budget > 0)
        {
            var call = pending.Where(p => p.Frame <= engine.FrameCounter).OrderBy(p => p.Frame).ThenBy(p => p.Order).FirstOrDefault();
            if (call == null) return; pending.Remove(call); budget--;
            var connection = connections.First(c => c.Id == call.Connection); var caller = Resolve(call.Caller); var activator = Resolve(call.Activator);
            int currentGeneration = generation;
            var targets = Targets(connection.Target, caller, activator).ToArray();
            if (targets.Length == 0) { Isolate(connection.Id, $"Target '{connection.Target}' does not exist."); continue; }
            foreach (var target in targets)
            {
                if (generation != currentGeneration) return; // An input can unload/reconfigure the level.
                try { Invoke(target, connection.Input, connection.Parameter.Length != 0 ? JsonSerializer.Serialize(connection.Parameter) : call.Value, caller, activator); }
                catch (Exception ex) { Isolate(connection.Id, ex.GetBaseException().Message); break; }
            }
        }
        if (pending.Any(p => p.Frame <= engine.FrameCounter) && warnedFrame != engine.FrameCounter)
        {
            warnedFrame = engine.FrameCounter;
            foreach (var id in pending.Where(p => p.Frame <= engine.FrameCounter).Select(p => p.Connection).Distinct().ToArray())
                Isolate(id, "Entity output execution budget reached; possible output cycle.");
        }
    }
    /// <summary>Legacy C#/script entry points use the same tolerant, per-case diagnostic boundary.</summary>
    public void FireInput(string target, string input, params object[] arguments) => Manual("input", target, input, entity =>
    {
        var method = engine.GetInputByTarget(entity, input) ?? EntitySchema.Describe(entity.GetType().Name, entity.GetType()).Inputs.FirstOrDefault(i => i.Name.Equals(input, StringComparison.OrdinalIgnoreCase)).Method
            ?? throw new InvalidDataException($"Input '{input}' is not exposed.");
        method.Invoke(entity, arguments);
    });
    public void FireTextInput(string target, string input, string value = null)
        => Manual("input", target, input, entity => Invoke(entity, input, value == null ? null : JsonSerializer.Serialize(value)));
    public void RegisterOutput(string target, string output, Delegate action) => Manual("output", target, output, entity =>
    {
        var info = engine.GetOutputByTarget(entity, output) ?? EntitySchema.Describe(entity.GetType().Name, entity.GetType()).Outputs.FirstOrDefault(o => o.Name.Equals(output, StringComparison.OrdinalIgnoreCase)).Event
            ?? throw new InvalidDataException($"Output '{output}' is not exposed.");
        info.AddEventHandler(entity, action);
    });
    private void Manual(string kind, string target, string member, Action<Entity> action)
    {
        string key = kind + "|" + target + "|" + member;
        if (manualFaults.Contains(key)) return;
        try
        {
            if (string.IsNullOrWhiteSpace(target) || string.IsNullOrWhiteSpace(member)) throw new InvalidDataException("Target and I/O name are required.");
            var targets = Targets(target, null, null).ToArray(); if (targets.Length == 0) throw new InvalidDataException($"Target '{target}' does not exist.");
            foreach (var entity in targets) action(entity);
        }
        catch (Exception error)
        { manualFaults.Add(key); Warn($"{kind} {target}.{member} isolated: {error.GetBaseException().Message}"); }
    }
    private IEnumerable<Entity> Targets(string name, Entity caller, Entity activator)
    {
        if (name.StartsWith('@') && Guid.TryParse(name.AsSpan(1), out var authoredId)) return authored.TryGetValue(authoredId, out var authoredEntity) && Exists(authoredEntity) ? [authoredEntity] : [];
        if (name is "!self" or "!caller") return caller == null ? [] : [caller];
        if (name == "!activator") return activator == null ? [] : [activator];
        if (name == "!player") return engine.Player == null ? [] : [engine.Player];
        if (name.StartsWith('#') && int.TryParse(name.AsSpan(1), out int index)) return engine.Entities.Where(e => e.Index == index);
        if (name.Contains('*') || name.Contains('?'))
        {
            string pattern = "^" + System.Text.RegularExpressions.Regex.Escape(name).Replace("\\*", ".*").Replace("\\?", ".") + "$";
            return engine.Entities.Where(e => System.Text.RegularExpressions.Regex.IsMatch(e.TargetName ?? "", pattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.NonBacktracking));
        }
        return engine.Entities.Where(e => name.Equals(e.TargetName, StringComparison.OrdinalIgnoreCase));
    }
    public static void Invoke(Entity target, string input, string valueJson = null, Entity caller = null, Entity activator = null)
    {
        if (input.Equals("Kill", StringComparison.OrdinalIgnoreCase)) { target.Kill(); return; }
        if (target is IEnableDisable enabled)
        {
            if (input.Equals("Enable", StringComparison.OrdinalIgnoreCase)) { enabled.Enable(); return; }
            if (input.Equals("Disable", StringComparison.OrdinalIgnoreCase)) { enabled.Disable(); return; }
            if (input.Equals("Toggle", StringComparison.OrdinalIgnoreCase)) { enabled.Toggle(); return; }
        }
        var method = BaseEngine.Engine.GetInputByTarget(target, input) ?? EntitySchema.Describe(target.GetType().Name, target.GetType()).Inputs.FirstOrDefault(i => i.Name.Equals(input, StringComparison.OrdinalIgnoreCase)).Method
            ?? throw new InvalidDataException("Entity input is not exposed: " + input);
        var parameters = method.GetParameters();
        if (parameters.Length == 0) { method.Invoke(target, []); return; }
        if (parameters.Length != 1 || !EntitySchema.Supported(parameters[0].ParameterType)) throw new InvalidDataException("Entity input requires one supported value.");
        using var value = JsonDocument.Parse(valueJson ?? "\"\"");
        JsonElement payload = value.RootElement;
        if ((parameters[0].ParameterType == typeof(XSharp.Math.Fixed.Geometry.Vector) || parameters[0].ParameterType == typeof(XSharp.Math.Geometry.Vector2) || parameters[0].ParameterType == typeof(XSharp.Math.Fixed.Geometry.Box)) && payload.ValueKind == JsonValueKind.String)
        { using var structured = JsonDocument.Parse(payload.GetString()); method.Invoke(target, [EntitySchema.ConvertValue(structured.RootElement, parameters[0].ParameterType)]); }
        else
        {
            object argument = EntitySchema.ConvertValue(payload, parameters[0].ParameterType);
            if (argument is EntityDataReference reference) argument = BaseEngine.Engine.EntityOutputs.ResolveReference(reference, caller ?? target, activator);
            else if (argument == null && typeof(Entity).IsAssignableFrom(parameters[0].ParameterType) && activator != null && parameters[0].ParameterType.IsInstanceOfType(activator)) argument = activator;
            method.Invoke(target, [argument]);
        }
    }
    private void Warn(string text) => engine.LogWarning(text, "Entity I/O");
    public string Capture() => JsonSerializer.Serialize(new Snapshot(connections.ToArray(), pending.ToArray(), consumed.ToArray(), identities.Where(p => Exists(p.Key)).Select(p => new Identity(p.Key.Index, p.Value)).ToArray(), order,
        authored.Where(p => Exists(p.Value)).Select(p => new AuthoredIdentity(p.Key, p.Value.Index)).ToArray(), propertyLinks.ToArray(), isolated.ToArray(), manualFaults.ToArray()));
    public void Restore(string json)
    {
        var snapshot = JsonSerializer.Deserialize<Snapshot>(json) ?? throw new InvalidDataException("Invalid entity I/O snapshot.");
        if (snapshot.Connections == null || snapshot.Pending == null || snapshot.Consumed == null || snapshot.Identities == null || snapshot.Pending.Length > 4096
            || snapshot.Identities.Length > 1788 || (snapshot.Authored?.Length ?? 0) > 1788 || (snapshot.Links?.Length ?? 0) > 65536
            || (snapshot.Isolated?.Length ?? 0) > 4096 || (snapshot.ManualFaults?.Length ?? 0) > 4096
            || (snapshot.ManualFaults ?? []).Any(string.IsNullOrWhiteSpace)
            || (snapshot.Isolated ?? []).Any(id => !snapshot.Connections.Any(c => c != null && c.Id == id))
            || snapshot.Order < 0 || snapshot.Pending.Any(p => p == null || p.Frame < 0 || p.Order < 0 || p.Order >= snapshot.Order || (p.Value?.Length ?? 0) > 16384
                || !snapshot.Connections.Any(c => c != null && c.Id == p.Connection))
            || snapshot.Consumed.Any(id => !snapshot.Connections.Any(c => c != null && c.Id == id && c.Once))
            || snapshot.Identities.Any(i => i == null || !Guid.TryParseExact(i.Token, "N", out _))
            || snapshot.Identities.Select(i => i.Token).Distinct().Count() != snapshot.Identities.Length
            || snapshot.Identities.Select(i => i.Index).Distinct().Count() != snapshot.Identities.Length
            || (snapshot.Authored ?? []).Any(a => a == null || a.Id == Guid.Empty)
            || (snapshot.Links ?? []).Any(l => l == null || string.IsNullOrWhiteSpace(l.Property) || string.IsNullOrWhiteSpace(l.Target) || !Guid.TryParseExact(l.Owner, "N", out _)))
            throw new InvalidDataException("Invalid or oversized entity I/O snapshot.");
        Configure(snapshot.Connections);
        pending.AddRange(snapshot.Pending); consumed.UnionWith(snapshot.Consumed); order = snapshot.Order;
        foreach (var item in snapshot.Identities) if (item.Index >= 0 && item.Index < engine.Entities.Items.Count && engine.Entities[item.Index] is { } entity) identities[entity] = item.Token;
        foreach (var item in snapshot.Authored ?? []) if (item.Index >= 0 && item.Index < engine.Entities.Items.Count && engine.Entities[item.Index] is { } entity) authored[item.Id] = entity;
        propertyLinks.AddRange(snapshot.Links ?? []); isolated.UnionWith(snapshot.Isolated ?? []); manualFaults.UnionWith(snapshot.ManualFaults ?? []);
        pending.RemoveAll(p => isolated.Contains(p.Connection));
        Bind();
    }
    private sealed class OutputBridge(EntityOutputSystem owner, Guid connection, Entity source) : ITransientEventTarget
    {
        public void Emit(object value, Entity activator) => owner.Queue(connection, source, activator, value);
        public Delegate Create(Type handlerType)
        {
            var parameters = handlerType.GetMethod("Invoke").GetParameters();
            if (handlerType.GetMethod("Invoke").ReturnType != typeof(void)) throw new InvalidDataException("Entity outputs must return void.");
            var signature = new[] { typeof(OutputBridge) }.Concat(parameters.Select(p => p.ParameterType)).ToArray();
            var method = new DynamicMethod("LevelOutputBridge", typeof(void), signature, typeof(EntityOutputSystem).Module, true); var il = method.GetILGenerator();
            il.Emit(OpCodes.Ldarg_0);
            int value = Array.FindLastIndex(parameters, p => !typeof(Entity).IsAssignableFrom(p.ParameterType) && EntitySchema.Supported(p.ParameterType));
            if (value < 0) il.Emit(OpCodes.Ldnull); else { il.Emit(OpCodes.Ldarg, value + 1); if (parameters[value].ParameterType.IsValueType) il.Emit(OpCodes.Box, parameters[value].ParameterType); }
            int activator = Array.FindLastIndex(parameters, p => typeof(Entity).IsAssignableFrom(p.ParameterType));
            if (activator <= 0) il.Emit(OpCodes.Ldnull); else il.Emit(OpCodes.Ldarg, activator + 1);
            il.Emit(OpCodes.Call, typeof(OutputBridge).GetMethod(nameof(Emit))); il.Emit(OpCodes.Ret);
            return method.CreateDelegate(handlerType, this);
        }
    }
}
