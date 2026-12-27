using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Serialization;

namespace XSharp.Engine.IO;

public sealed record LevelOutputConnection(Guid Id, string Source, string Output, string Target, string Input,
    string Parameter = "", double Delay = 0, bool Once = false, int? MaxFireCount = null, bool OverrideParameter = false)
{
    public int FireLimit => MaxFireCount ?? (Once ? 1 : -1);
    public bool HasParameterOverride => OverrideParameter || !string.IsNullOrEmpty(Parameter);
}

/// <summary>Level-owned Source-style I/O queue. Subscriptions are rebuilt; delayed work, identities and fire counts are saved.</summary>
public sealed partial class EntityOutputSystem
{
    // Value and Consumed remain readable for snapshots written before typed I/O.
    private sealed record Pending(long Frame, long Order, Guid Connection, string Caller, string Activator, string Value,
        EntityIOValue Payload = null, string Searching = null, string DirectTarget = null, string DirectInput = null,
        bool ControllerInput = false);
    private sealed record Identity(int Index, string Token);
    private sealed record AuthoredIdentity(Guid Id, int Index);
    private sealed record PropertyLink(string Owner, string Property, string Target);
    private sealed record FireState(Guid Connection, string Source, int Count);
    private sealed record Snapshot(LevelOutputConnection[] Connections, Pending[] Pending, Guid[] Consumed, Identity[] Identities, long Order,
        AuthoredIdentity[] Authored = null, PropertyLink[] Links = null, Guid[] Isolated = null, string[] ManualFaults = null,
        FireState[] FireCounts = null, string[] Warnings = null, RuntimeOwner[] RuntimeOwners = null,
        Dictionary<string, GlobalEntry> Globals = null, MapLoadReason LoadReason = MapLoadReason.NewGame);
    private sealed record Subscription(Entity Source, EventInfo Event, Delegate Handler, OutputBridge Bridge);
    private sealed class SubscriptionComparer : IEqualityComparer<(Guid, Entity)>
    {
        public bool Equals((Guid, Entity) x, (Guid, Entity) y)
        {
            return x.Item1 == y.Item1 && ReferenceEquals(x.Item2, y.Item2);
        }

        public int GetHashCode((Guid, Entity) value)
        {
            return HashCode.Combine(value.Item1, RuntimeHelpers.GetHashCode(value.Item2));
        }
    }

    private readonly BaseEngine engine;
    private readonly Func<long> frameClock;
    private long CurrentFrame => frameClock?.Invoke() ?? engine.FrameCounter;
    // Keep the authored/prepended order for subscriptions and snapshots, and index individual deliveries.
    private readonly List<LevelOutputConnection> connections = [];
    private readonly Dictionary<Guid, LevelOutputConnection> connectionsById = [];
    // A zero-delay input can enqueue more work while Drain is running.
    // Keep the earliest frame first, with FIFO order for tied deadlines.
    private readonly SortedSet<Pending> pending = new(Comparer<Pending>.Create(static (a, b) =>
    {
        int frame = a.Frame.CompareTo(b.Frame);
        return frame != 0 ? frame : a.Order.CompareTo(b.Order);
    }));
    private readonly HashSet<Guid> legacyConsumed = [];
    private readonly Dictionary<(Guid Connection, string Source), int> fireCounts = [];
    private readonly Dictionary<(Guid, Entity), Subscription> subscriptions = new(new SubscriptionComparer());
    private bool changingHandlers;
    private readonly Dictionary<Guid, Entity> authored = [];
    private readonly Dictionary<Entity, string> identities = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<string, Entity> entitiesByToken = new(StringComparer.Ordinal);
    private readonly HashSet<Guid> isolated = [];
    // An output is declared by type. A single name can match unrelated types,
    // and its membership may change while previous deliveries are still queued.
    private readonly HashSet<(Guid Connection, Type Source)> rejectedSources = [];
    private readonly HashSet<(Guid Connection, Type Target)> rejectedInputs = [];
    private readonly HashSet<string> manualFaults = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> warnings = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<PropertyLink> propertyLinks = [];
    // Only zero-delay calls emitted during dispatch can feed a same-frame cycle.
    // Roots from independent emissions share no ancestry, even for identical connections.
    private readonly Dictionary<long, Pending> parents = [];
    private Pending dispatching;
    private bool afterControllers;

    // A zero-delay output may reach a presentation controller that has
    // already had its turn. Direct calls between updates are a separate case.
    internal bool DeliveringImmediateFrameOutput => afterControllers && dispatching != null &&
        connectionsById.TryGetValue(dispatching.Connection, out var connection) && connection.Delay == 0;
    // Stable across delayed delivery, including when the emitting entity
    // retires before the end-of-update output pass.
    internal long NextOutputSequence => order;
    internal long? ImmediateOutputSequence => DeliveringImmediateFrameOutput ? dispatching.Order : null;

    private long order, budgetFrame = -1;
    private int budget, generation;

    public EntitySelector Selector
    {
        get;
    }
    public EntityIOContext CurrentContext
    {
        get; private set;
    }
    public IReadOnlyList<LevelOutputConnection> Connections => connections;
    public int PendingCount => pending.Count;
    public int IsolatedCount => isolated.Count + rejectedSources.Count + rejectedInputs.Count + manualFaults.Count;
    // Owned by the level queue. Map changes reset subscriptions, not session globals.
    internal const int MaxGlobals = 4096;
    internal MapLoadReason LoadReason { get; set; }
    internal Dictionary<string, GlobalEntry> Globals { get; } = new(StringComparer.Ordinal);
    internal GlobalEntry GetGlobal(string name) => Globals.GetValueOrDefault(name);
    public bool HasState => LoadReason != MapLoadReason.NewGame || Globals.Count != 0 || connections.Count != 0 || pending.Count != 0 || propertyLinks.Count != 0 || authored.Count != 0 || manualFaults.Count != 0 || warnings.Count != 0 || identities.Count != 0;

    public EntityOutputSystem(BaseEngine engine) : this(engine, null, null) { }

    public EntityOutputSystem(BaseEngine engine, Func<long> frameClock, Func<Entity, bool> scope = null)
    {
        this.engine = engine;
        this.frameClock = frameClock;
        Selector = new(engine, id => authored.TryGetValue(id, out var entity) ? entity : null, scope);
    }

    public void Configure(IEnumerable<LevelOutputConnection> definitions)
    {
        var all = definitions.ToArray();
        if (all.Length > 4096 || all.Any(c => c == null) || all.Select(c => c.Id).Distinct().Count() != all.Length ||
            all.Any(c => c.Id == Guid.Empty || !double.IsFinite(c.Delay) || c.Delay is < 0 or > 86400 || c.FireLimit is 0 or < -1 || (c.Parameter?.Length ?? 0) > 16384))
            throw new InvalidDataException("Invalid level output connections.");
        Reset();
        connections.AddRange(all.Select(c => c with { Source = c.Source ?? "", Output = c.Output ?? "", Target = c.Target ?? "", Input = c.Input ?? "" }));
        foreach (var connection in connections)
            connectionsById.Add(connection.Id, connection);
    }

    public void Unbind()
    {
        foreach (var key in subscriptions.Keys.ToArray())
            Detach(key);
    }

    private void Detach((Guid, Entity) key)
    {
        if (!subscriptions.Remove(key, out var item)) return;
        // A custom remove accessor can reenter Bind or retain the delegate
        // after throwing. Retire the bridge before invoking user code.
        item.Bridge.Attached = false;
        bool previous = changingHandlers;
        changingHandlers = true;
        try
        {
            item.Event.RemoveEventHandler(item.Source, item.Handler);
        }
        catch (Exception error)
        {
            string output = $"{item.Source.GetType().FullName}.{item.Event.Name}";
            WarnOnce($"detach|{output}", $"Could not detach {output}: {error.GetBaseException().Message}");
        }
        finally { changingHandlers = previous; }
    }

    internal void ResetSession()
    {
        Globals.Clear();
        LoadReason = MapLoadReason.NewGame;
    }

    public void Reset()
    {
        generation++;
        Unbind();
        connections.Clear();
        connectionsById.Clear();
        runtimeOwners.Clear();
        pending.Clear();
        legacyConsumed.Clear();
        fireCounts.Clear();
        identities.Clear();
        entitiesByToken.Clear();
        authored.Clear();
        isolated.Clear();
        rejectedSources.Clear();
        rejectedInputs.Clear();
        manualFaults.Clear();
        warnings.Clear();
        propertyLinks.Clear();
        order = 0;
        budgetFrame = -1;
        parents.Clear();
        dispatching = null;
        CurrentContext = default;
    }

    private void Isolate(Guid id, string reason)
    {
        if (!isolated.Add(id))
            return;
        pending.RemoveWhere(p => p.Connection == id);
        foreach (var key in subscriptions.Keys.Where(k => k.Item1 == id).ToArray())
            Detach(key);
        var connection = connectionsById.GetValueOrDefault(id);
        string message = $"Connection {id}: {connection?.Source}.{connection?.Output} -> {connection?.Target}.{connection?.Input} isolated: {reason}";
        if (runtimeOwners.TryGetValue(id, out string owner))
            WarnOnce($"runtime-dispatch|{owner}|{connection?.Output}|{connection?.Target}|{connection?.Input}|{reason}", message);
        else
            Warn(message);
    }

    internal void WarnOnce(string key, string message)
    {
        if (warnings.Count < 4096 && warnings.Add(key))
            Warn(message);
    }

    internal void CancelPropertyLink(Entity owner, string property)
    {
        if (propertyLinks.Count != 0 && identities.TryGetValue(owner, out var token))
            propertyLinks.RemoveAll(p => p.Owner == token && p.Property == property);
    }

    public void LinkProperty(Entity owner, string property, string target)
    {
        CancelPropertyLink(owner, property);
        propertyLinks.Add(new(Token(owner), property, target));
    }

    // Compatibility overload: historically the caller was also the searching entity.
    public Entity ResolveReference(EntityDataReference reference, Entity caller = null, Entity activator = null)
    {
        return ResolveReference(reference, new EntityIOContext(caller, activator, caller));
    }

    public Entity ResolveReference(EntityDataReference reference, EntityIOContext context)
    {
        // Map checkpoints have a stable point number and do not normally have a targetname.
        if (reference.Type == typeof(Checkpoint) && ushort.TryParse(reference.Target, out ushort point))
        {
            var points = engine.Checkpoints;
            var checkpoint = points != null && point < points.Count ? points[point]?.Target : null;
            return Selector.CanTarget(checkpoint) ? checkpoint : null;
        }

        var entity = Selector.FindFirst(reference.Target, context);
        if (entity != null && !reference.Type.IsInstanceOfType(entity))
            throw new InvalidDataException("An entity reference has the wrong class.");
        return entity;
    }

    private bool BindBranchGroup(LogicalBranchListener listener, PropertyInfo property, string selector,
        EntityIOContext context, bool placement)
    {
        var targets = Selector.FindAll(selector, context, classFallback: true)
            .Where(item => ReferenceEquals(engine.EntityLayout(listener), engine.EntityLayout(item))).ToArray();
        var branches = targets.OfType<LogicalBranch>().ToArray();
        if (targets.Length != branches.Length)
            WarnOnce($"branch|{Token(listener)}|{property.Name}|{selector}",
                $"Ignoring non-branch matches for {property.Name} '{selector}' on '{listener.TargetName}'.");
        if (branches.Length == 0)
        {
            // Startup links can resolve on a later bind. A failed runtime change
            // must leave the already registered handles intact.
            if (!placement && targets.Length == 0)
                WarnOnce($"branch|{Token(listener)}|{property.Name}|{selector}",
                    $"No branches matched {property.Name} '{selector}' on '{listener.TargetName}'.");
            return false;
        }
        listener.BindGroup(property, branches, placement);
        return true;
    }

    public void RegisterEntity(Guid id, Entity entity)
    {
        authored[id] = entity;
        Token(entity);
    }
    private IEnumerable<Entity> Sources(LevelOutputConnection connection)
    {
        if (runtimeOwners.TryGetValue(connection.Id, out string token))
        {
            var owner = Resolve(token);
            return owner == null ? [] : [owner];
        }
        if (isolated.Contains(connection.Id)) return [];
        try
        {
            return Selector.FindAll(connection.Source);
        }
        catch (Exception error) when (error is NotSupportedException or ArgumentException)
        {
            // The non-backtracking matcher can reject an oversized pattern.
            // This failure concerns the selector itself, independent of its members.
            Isolate(connection.Id, error.Message);
            return [];
        }
    }

    // Test the current instance directly instead of scanning the same group
    // once per member. Runtime connections follow the owner even after a rename.
    private bool MatchesSource(LevelOutputConnection connection, Entity source)
    {
        if (isolated.Contains(connection.Id)) return false;
        if (runtimeOwners.TryGetValue(connection.Id, out var token))
            return ReferenceEquals(Resolve(token), source);
        string name = connection.Source;
        if (string.IsNullOrWhiteSpace(name) || !Selector.CanTarget(source)) return false;
        if (name.StartsWith('#') || name.StartsWith('@') || EntitySelector.IsProcedural(name) || Guid.TryParse(name, out _))
        {
            foreach (var match in Sources(connection))
                if (ReferenceEquals(match, source)) return true;
            return false;
        }
        if (!EntitySelector.IsDynamic(name))
            return name.Equals(source.TargetName, StringComparison.OrdinalIgnoreCase);
        try
        {
            return EntitySelector.MatchesTargetName(source, Selector.NameMatcher(name));
        }
        catch (Exception error) when (error is NotSupportedException or ArgumentException)
        {
            Isolate(connection.Id, error.Message);
            return false;
        }
    }

    private bool Exists(Entity entity)
    {
        return Selector.Exists(entity);
    }

    private string Token(Entity entity)
    {
        if (!Exists(entity))
            return null;
        if (!identities.TryGetValue(entity, out string token))
            RegisterIdentity(entity, token = Guid.NewGuid().ToString("N"));
        return token;
    }
    private void RegisterIdentity(Entity entity, string token)
    {
        identities.Add(entity, token);
        entitiesByToken.Add(token, entity);
    }

    private Entity Resolve(string token)
    {
        return token != null && entitiesByToken.TryGetValue(token, out var entity) && Selector.CanTarget(entity) ? entity : null;
    }

    internal string CaptureEntityIdentity(Entity entity)
    {
        return Token(entity);
    }

    internal Entity RestoreEntityIdentity(string identity)
    {
        return Resolve(identity);
    }

    private MethodInfo FindInput(Entity entity, string input) =>
        engine.GetInputByTarget(entity, input) ??
        EntitySchema.Describe(entity.GetType().Name, entity.GetType()).Inputs.FirstOrDefault(i => i.Name.Equals(input, StringComparison.OrdinalIgnoreCase)).Method;

    private MethodInfo Input(Entity entity, string input) =>
        FindInput(entity, input) ?? throw new InvalidDataException($"Input '{input}' is not exposed.");

    // Only schema errors and conversion of a constant, non-entity parameter
    // apply to every instance of this class. A handler can depend on state,
    // and even a constant !activator or targetname can resolve differently.
    private bool RejectsInput(Entity entity, string input, Exception error, bool constant)
    {
        if (error is TargetInvocationException || input.Equals("Kill", StringComparison.OrdinalIgnoreCase) ||
            entity is IEnableDisable && (input.Equals("Enable", StringComparison.OrdinalIgnoreCase) ||
                input.Equals("Disable", StringComparison.OrdinalIgnoreCase) || input.Equals("Toggle", StringComparison.OrdinalIgnoreCase)))
            return false;

        var method = FindInput(entity, input);
        return method == null || constant && !method.GetParameters().Any(p => typeof(Entity).IsAssignableFrom(p.ParameterType));
    }

    private EventInfo Output(Entity entity, string output)
    {
        return engine.GetOutputByTarget(entity, output) ??
            EntitySchema.Describe(entity.GetType().Name, entity.GetType()).Outputs.FirstOrDefault(o => o.Name.Equals(output, StringComparison.OrdinalIgnoreCase)).Event
            ?? throw new InvalidDataException($"Output '{output}' is not exposed by '{entity.TargetName}'.");
    }

    public void Bind()
    {
        if (changingHandlers) return;
        if (connections.Count == 0 && subscriptions.Count == 0 && identities.Count == 0 &&
            authored.Count == 0 && propertyLinks.Count == 0)
            return;
        RetireRuntimeOutputs();

        // Bind runs both before and after controllers. Share a single name lookup within
        // this pass only, preserving factory order, duplicate names and layout scope.
        ILookup<string, Entity> names = null;
        Dictionary<string, IEnumerable<Entity>> groups = null;
        IEnumerable<Entity> BindingSources(LevelOutputConnection connection)
        {
            string name = connection.Source;
            if (runtimeOwners.ContainsKey(connection.Id) || name.StartsWith('#') || name.StartsWith('@') || Guid.TryParse(name, out _))
                return Sources(connection);
            if (EntitySelector.IsDynamic(name))
            {
                groups ??= new(StringComparer.Ordinal);
                if (!groups.TryGetValue(name, out var sources))
                {
                    sources = Sources(connection);
                    if (!isolated.Contains(connection.Id)) groups.Add(name, sources);
                }
                return sources;
            }

            names ??= engine.Entities.Where(e => !string.IsNullOrEmpty(e.TargetName) && Selector.CanTarget(e))
                .ToLookup(e => e.TargetName, StringComparer.OrdinalIgnoreCase);
            return names[name];
        }

        foreach (var key in subscriptions.Keys.Where(k => !connectionsById.TryGetValue(k.Item1, out var connection) ||
            !MatchesSource(connection, k.Item2)).ToArray())
            Detach(key);
        foreach (var entity in identities.Keys.Where(e => !Exists(e)).ToArray())
        {
            string token = identities[entity];
            foreach (var key in fireCounts.Keys.Where(k => k.Source == token).ToArray())
                fireCounts.Remove(key);
            identities.Remove(entity);
            entitiesByToken.Remove(token);
        }
        foreach (var id in authored.Keys.Where(id => !Exists(authored[id])).ToArray())
            authored.Remove(id);
        foreach (var link in propertyLinks.ToArray())
        {
            var owner = Resolve(link.Owner);
            if (owner == null)
            {
                propertyLinks.Remove(link);
                continue;
            }
            try
            {
                // A startup property has a searching entity, but no event caller or activator.
                var property = owner.GetType().GetProperty(link.Property)
                    ?? throw new InvalidDataException("Entity reference has a missing property.");
                var context = new EntityIOContext(owner, null, null);
                if (owner is LogicalBranchListener listener && property.PropertyType == typeof(LogicalBranch))
                {
                    if (!BindBranchGroup(listener, property, link.Target, context, placement: true)) continue;
                }
                else
                {
                    var target = ResolveReference(new(link.Target, property.PropertyType), context);
                    if (target == null) continue;
                    if (property.Name == nameof(Entity.Parent) && engine.EntityLayout(target) != engine.EntityLayout(owner))
                        WarnOnce($"parent-layout|{link.Owner}|{link.Target}", $"Parent '{link.Target}' belongs to another layout.");
                    else
                        owner.ApplyLevelProperty(link.Property, target);
                }
            }
            catch (Exception error) { engine.LogError(error.GetBaseException().Message, "Entity property link"); }
            propertyLinks.Remove(link);
        }
        // New handlers append to the CLR event. When an earlier connection
        // rejoins a group, move only later handlers on that same source/event
        // behind it. Stable and first-time binding need no extra index.
        bool hasRetained = subscriptions.Count != 0;
        HashSet<(Entity Source, EventInfo Event)> appended = null;
        foreach (var connection in connections)
        {
            if (isolated.Contains(connection.Id))
                continue;
            if (string.IsNullOrWhiteSpace(connection.Source) || string.IsNullOrWhiteSpace(connection.Output) || string.IsNullOrWhiteSpace(connection.Target) || string.IsNullOrWhiteSpace(connection.Input))
            {
                Isolate(connection.Id, "Source, output, target and input names must be set.");
                continue;
            }
            if (EntitySelector.IsProcedural(connection.Source) || EntitySelector.IsProcedural(connection.Target) && !EntitySelector.IsKnownProcedural(connection.Target))
            {
                Isolate(connection.Id, "Invalid procedural source or target name.");
                continue;
            }
            foreach (var source in BindingSources(connection))
            {
                if (isolated.Contains(connection.Id))
                    break;
                var key = (connection.Id, source);
                if (subscriptions.TryGetValue(key, out var existing))
                {
                    if (appended == null || !appended.Contains((source, existing.Event))) continue;
                    Detach(key);
                }
                if (rejectedSources.Contains((connection.Id, source.GetType()))) continue;
                try
                {
                    var output = Output(source, connection.Output);
                    var bridge = new OutputBridge(this, connection.Id, source, ForwardsCaller(output));
                    var handler = bridge.Create(output.EventHandlerType);
                    changingHandlers = true;
                    try { output.AddEventHandler(source, handler); }
                    finally { changingHandlers = false; }
                    subscriptions.Add(key, new(source, output, handler, bridge));
                    bridge.Attached = true;
                    if (hasRetained) (appended ??= []).Add((source, output));
                    Token(source);
                }
                catch (Exception error)
                {
                    var type = source.GetType();
                    string reason = error.GetBaseException().Message;
                    if (runtimeOwners.ContainsKey(connection.Id))
                        Isolate(connection.Id, reason);
                    else if (rejectedSources.Add((connection.Id, type)))
                        WarnOnce($"source|{connection.Id}|{type.FullName}",
                            $"Connection {connection.Id}: {connection.Source}.{connection.Output} isolated for {type.Name}: {reason}");
                }
            }
        }
    }

    private long DueFrame(double delay)
    {
        // Authored connection delays remain capped at one day. Internal Source
        // relay rearming adds0.001s beyond its longest output, even at that cap.
        if (!double.IsFinite(delay) || delay < 0 || delay > 86400 + 1.0 / Consts.TICKRATE)
            throw new InvalidDataException("Invalid entity I/O delay.");
        return checked(CurrentFrame + (long)System.Math.Ceiling(delay * Consts.TICKRATE));
    }

    /// <summary>Source CEventQueue::CancelEvents: cancel queued events emitted
    /// by this exact caller lifetime, including direct inputs. Consumed output
    /// fire counts are retained; cancellation does not replenish a once output.</summary>
    public int CancelEvents(Entity caller)
    {
        if (!Exists(caller) || !identities.TryGetValue(caller, out string token))
            return 0;
        return pending.RemoveWhere(call => call.Caller == token);
    }

    private static bool ForwardsCaller(EventInfo output) =>
        output.GetCustomAttribute<OutputAttribute>(true)?.ForwardCaller == true;

    private bool CanEmit(Entity source, string output, out EventInfo declared)
    {
        declared = null;
        if (!Exists(source)) return false;
        string key = $"emit|{source.GetType().FullName}|{output}";
        if (manualFaults.Contains(key)) return false;
        try
        {
            declared = Output(source, output);
            return true;
        }
        catch (InvalidDataException error)
        {
            if (manualFaults.Count < 4096 && manualFaults.Add(key))
                Warn($"Output isolated: {error.Message}");
            return false;
        }
    }

    private IEnumerable<LevelOutputConnection> AvailableOutputConnections(Entity source, string output, bool useBindings = false)
    {
        if (!CanEmit(source, output, out _))
            return [];
        string token = Token(source);
        return connections.Where(connection => connection.Output.Equals(output, StringComparison.OrdinalIgnoreCase) &&
            !isolated.Contains(connection.Id) && !rejectedSources.Contains((connection.Id, source.GetType())) && !legacyConsumed.Contains(connection.Id) &&
            (connection.FireLimit < 0 || fireCounts.GetValueOrDefault((connection.Id, token)) < connection.FireLimit) &&
            (useBindings ? subscriptions.ContainsKey((connection.Id, source)) : MatchesSource(connection, source)));
    }

    public bool HasOutputConnections(Entity source, string output) => AvailableOutputConnections(source, output).Any();

    /// <summary>Source CBaseEntityOutput::GetMaxDelay, after exhausted actions
    /// have been removed. A finite action consumed by FireOutput no longer
    /// contributes to a relay's subsequent rearm delay.</summary>
    public double GetMaxOutputDelay(Entity source, string output) => GetMaxOutputDelay(source, output, false);

    // A callback may move the emitting entity. Its old subscriptions still
    // describe the actions fired here, even though it now belongs elsewhere.
    internal double GetMaxOutputDelay(Entity source, string output, bool useBindings) =>
        AvailableOutputConnections(source, output, useBindings).Select(connection => connection.Delay).DefaultIfEmpty(0).Max();

    // Identical AddOutput actions can be recreated with new IDs every frame.
    private string DiagnosticRoute(LevelOutputConnection connection) =>
        runtimeOwners.TryGetValue(connection.Id, out var owner)
            ? $"runtime|{owner}|{connection.Output}|{connection.Target}|{connection.Input}"
            : connection.Id.ToString();

    private void Queue(Guid id, Entity source, Entity activator, object value, bool hasValue, bool forwardCaller)
    {
        if (isolated.Contains(id) || !Exists(source) || rejectedSources.Contains((id, source.GetType())))
            return;
        var connection = connectionsById.GetValueOrDefault(id);
        if (connection == null)
            return;
        if (legacyConsumed.Contains(id))
            return;
        string sourceToken = Token(source);
        var key = (id, sourceToken);
        int count = fireCounts.GetValueOrDefault(key);
        if (connection.FireLimit >= 0 && count >= connection.FireLimit)
            return;
        if (pending.Count >= 4096)
        {
            Isolate(id, "The entity output queue is full.");
            return;
        }
        try
        {
            // Freeze the override and the payload now; resolve entity selectors only when delivered.
            var payload = connection.HasParameterOverride ? EntityIOValue.FromText(connection.Parameter) :
                hasValue ? EntityIOValue.FromObject(value, Token) : EntityIOValue.Void;
            payload.Validate();
            // The action belongs to the emitting entity even when its reply goes
            // back with the requester's identity (including an absent caller).
            string caller = forwardCaller ? Token(CurrentContext.Caller) : sourceToken;
            Schedule(new(DueFrame(connection.Delay), checked(order++), id, caller, Token(activator), null, payload));
            if (connection.FireLimit >= 0)
                fireCounts[key] = count + 1;
        }
        catch (Exception error) when (error is ArgumentException or JsonException or InvalidDataException or NotSupportedException)
        {
            // A malformed constant will fail for every emission, independent
            // of caller or recipient. Variable values may be valid next time.
            if (connection.HasParameterOverride)
            {
                Isolate(id, "Invalid output parameter: " + error.Message);
                return;
            }
            WarnOnce($"payload|{DiagnosticRoute(connection)}|{source.GetType().FullName}",
                $"Connection {id}: nonfinite or unsupported output value skipped: {error.Message}");
        }
        catch (OverflowException error)
        {
            Isolate(id, "Entity output scheduling overflow: " + error.Message);
        }
    }

    /// <summary>Alternative to a CLR event for explicitly emitted outputs. Do not emit the same output through both APIs.</summary>
    public void EmitOutput(Entity source, string output, Entity activator, object value = null, bool hasValue = false)
    {
        if (!CanEmit(source, output, out var declared)) return;
        bool forwardCaller = ForwardsCaller(declared);
        foreach (var connection in connections.Where(c => c.Output.Equals(output, StringComparison.OrdinalIgnoreCase) && MatchesSource(c, source)).ToArray())
            Queue(connection.Id, source, activator, value, hasValue || value != null, forwardCaller);
    }

    /// <summary>Queue an explicitly addressed input (including zero-delay calls from scripts or the console).</summary>
    public void EnqueueInput(string target, string input, EntityIOValue value, double delay, EntityIOContext context = default)
    {
        ValidateSelector(target, input);
        if (pending.Count >= 4096)
            throw new InvalidDataException("The entity output queue is full.");
        value ??= EntityIOValue.Void;
        value.Validate();
        Schedule(new(DueFrame(delay), checked(order++), Guid.Empty, Token(context.Caller), Token(context.Activator), null,
            value, Token(context.Self), target, input));
    }

    // Private controller work belongs to one spawn. A map may independently
    // queue the same public input with identical caller, target and payload.
    internal bool EnqueueControllerInput(string input, double delay, EntityIOContext context)
    {
        // A synchronous output can replace the entity factory and the queue.
        // A retired owner cannot schedule work in the restored timeline.
        if (!Selector.CanTarget(context.Self))
            return false;

        if (pending.Count >= 4096)
        {
            WarnOnce($"controller-full|{input}", $"The entity output queue is full. Could not schedule {input}.");
            return false;
        }

        Schedule(new(DueFrame(delay), checked(order++), Guid.Empty, Token(context.Caller), Token(context.Activator), null,
            EntityIOValue.Void, Token(context.Self), "!self", input, ControllerInput: true));
        return true;
    }

    internal void CancelControllerInputs(Entity owner)
    {
        if (pending.Count != 0 && identities.TryGetValue(owner, out string token))
            pending.RemoveWhere(call => call.ControllerInput && call.Searching == token);
    }

    internal string TransferIdentity(string identity, EntityOutputSystem destination)
    {
        // The caller can move before or after its controller. Check the exact
        // factory instance now and apply the destination scope at delivery.
        if (identity == null || !entitiesByToken.TryGetValue(identity, out var entity) || entity.MarkedToRemove)
            return null;
        return destination.Token(entity);
    }

    internal void MoveControllerInputs(Entity owner, EntityOutputSystem destination)
    {
        if (ReferenceEquals(this, destination) || pending.Count == 0 || !identities.TryGetValue(owner, out string token))
            return;

        var calls = pending.Where(call => call.ControllerInput && call.Searching == token).ToArray();
        if (calls.Length == 0) return;
        if (destination.pending.Count + calls.Length > 4096)
            throw new InvalidOperationException("Cannot transfer controller inputs into a full layout queue.");

        // Layouts have independent clocks and identity tables. Preserve remaining
        // time and FIFO order, leaving authored outputs on their original clock.
        string next = destination.Token(owner);
        long before = CurrentFrame, after = destination.CurrentFrame;
        foreach (var call in calls)
        {
            destination.Schedule(call with
            {
                Frame = checked(after + System.Math.Max(0, call.Frame - before)),
                Order = checked(destination.order++),
                Searching = next,
                Caller = TransferIdentity(call.Caller, destination),
                Activator = TransferIdentity(call.Activator, destination)
            });
            pending.Remove(call);
        }
    }

    // Consult the queue itself so cancellation and save restoration cannot
    // leave an entity waiting for a self-input that no longer exists.
    internal void EnqueueSelfInputOnce(Entity owner, string input, Entity activator)
    {
        string token = Token(owner);
        if (pending.Any(call => call.Frame <= CurrentFrame && call.ControllerInput &&
            call.Searching == token && call.DirectInput == input))
            return;

        EnqueueControllerInput(input, 0, new(owner, activator, owner));
    }

    private void Schedule(Pending call)
    {
        if (dispatching != null && call.Frame <= CurrentFrame)
            parents[call.Order] = dispatching;
        pending.Add(call);
    }

    private bool RepeatsAncestor(Pending call)
    {
        for (var current = call; parents.TryGetValue(current.Order, out var parent); current = parent)
            if (parent.Connection == call.Connection && parent.Caller == call.Caller &&
                string.Equals(parent.DirectTarget, call.DirectTarget, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(parent.DirectInput, call.DirectInput, StringComparison.OrdinalIgnoreCase))
                return true;
        return false;
    }

    private static void ValidateSelector(string target, string input)
    {
        if (string.IsNullOrWhiteSpace(target) || string.IsNullOrWhiteSpace(input))
            throw new InvalidDataException("Target and input names are required.");
        if (EntitySelector.IsProcedural(target) && !EntitySelector.IsKnownProcedural(target))
            throw new InvalidDataException($"Unknown procedural entity name '{target}'.");
    }

    internal void DrainAfterControllers()
    {
        bool previous = afterControllers;
        afterControllers = true;
        try { Drain(); }
        finally { afterControllers = previous; }
    }

    public void Drain()
    {
        if (budgetFrame != CurrentFrame)
        {
            parents.Clear();
            budgetFrame = CurrentFrame;
            budget = 256;
        }
        while (budget > 0)
        {
            var call = pending.Min;
            if (call == null || call.Frame > CurrentFrame)
                return;
            pending.Remove(call);
            budget--;
            bool direct = call.Connection == Guid.Empty;
            var connection = direct ? null : connectionsById.GetValueOrDefault(call.Connection);
            if (!direct && (connection == null || isolated.Contains(call.Connection)))
                continue;
            var caller = Resolve(call.Caller);
            var activator = Resolve(call.Activator);
            var context = new EntityIOContext(direct ? Resolve(call.Searching) : caller, activator, caller, call.Connection);
            string selector = direct ? call.DirectTarget : connection.Target, input = direct ? call.DirectInput : connection.Input;
            EntityIOValue payload = call.Payload ?? (connection?.HasParameterOverride == true ? EntityIOValue.FromText(connection.Parameter) : EntityIOValue.FromJson(call.Value));
            int currentGeneration = generation;
            string DiagnosticTarget() => direct ? $"direct|{selector}|{input}" : DiagnosticRoute(connection);
            bool found = false;
            try
            {
                foreach (var target in Selector.InputRecipients(selector, context))
                {
                    if (generation != currentGeneration)
                        return;
                    found = true;
                    if (rejectedInputs.Count != 0 && rejectedInputs.Contains((call.Connection, target.GetType())))
                        continue;
                    var previous = dispatching;
                    dispatching = call;
                    try
                    {
                        InvokeCore(target, input, payload, context.WithSelf(target), legacyValue: call.Payload == null);
                    }
                    catch (Exception ex)
                    {
                        if (generation != currentGeneration)
                            return;
                        // A single match today can be a different class tomorrow.
                        // Isolating the whole connection also discards unrelated delayed calls.
                        var type = target.GetType();
                        bool reject = !direct && RejectsInput(target, input, ex, connection.HasParameterOverride);
                        if (reject)
                            rejectedInputs.Add((call.Connection, type));
                        string status = reject ? "isolated" : "skipped";
                        WarnOnce($"dispatch|{DiagnosticTarget()}|{type.FullName}|{status}",
                            $"Connection {call.Connection}: {selector}.{input} {status} for {type.Name}: {ex.GetBaseException().Message}");
                    }
                    finally
                    {
                        if (generation == currentGeneration) dispatching = previous;
                    }
                }
            }
            catch (Exception error)
            {
                if (generation != currentGeneration)
                    return;
                if (!direct)
                    Isolate(call.Connection, error.GetBaseException().Message);
                else
                    WarnOnce("direct-selector|" + selector, error.GetBaseException().Message);
                continue;
            }
            if (generation != currentGeneration)
                return;
            // A selector may resolve on a later emission.
            if (!found)
                WarnOnce($"missing|{DiagnosticTarget()}", $"Connection {call.Connection}: target '{selector}' does not exist; event skipped.");
        }

        // A full frame is not proof of a loop. Preserve unrelated work, including
        // once-only actions whose fire count was already consumed when enqueued.
        foreach (var call in pending.TakeWhile(p => p.Frame <= CurrentFrame).Where(RepeatsAncestor).ToArray())
        {
            if (call.Connection == Guid.Empty)
            {
                pending.Remove(call);
                WarnOnce("direct-budget", "Direct entity input execution budget reached; possible output cycle.");
            }
            else if (connectionsById.GetValueOrDefault(call.Connection) is { FireLimit: < 0 })
                Isolate(call.Connection, "Entity output execution budget reached; possible output cycle.");
        }
    }

    // An explicit invocation scope is per engine, nested, and exception-safe. Legacy outputs
    // emitted synchronously from existing input handlers inherit its activation cause.
    public void RunWithContext(EntityIOContext context, Action action)
    {
        var previous = CurrentContext;
        int before = generation;
        CurrentContext = context;
        try
        {
            engine.WithEntityOutputs(this, action);
        }
        finally { if (generation == before) CurrentContext = previous; }
    }

    private EntityIOContext OutgoingContext()
    {
        return CurrentContext.ForOutput(CurrentContext.Self);
    }

    /// <summary>Legacy typed CLR entry point; does not require callers to change their argument lists.</summary>
    public void FireInput(string target, string input, params object[] arguments)
    {
        FireInput(OutgoingContext(), target, input, arguments);
    }

    public void FireInput(EntityIOContext context, string target, string input, params object[] arguments)
    {
        Manual("input", target, input, context, entity =>
            {
                var receiving = context.WithSelf(entity);
                if (arguments == null || arguments.Length <= 1)
                {
                    var value = arguments == null || arguments.Length == 0 ? EntityIOValue.Void : EntityIOValue.FromObject(arguments[0], Token);
                    InvokeCore(entity, input, value, receiving);
                    return;
                }
                // Retain explicitly registered CLR inputs with multiple parameters for trusted C# callers.
                RunWithContext(receiving, () => Input(entity, input).Invoke(entity, arguments));
            });
    }

    public void FireTextInput(string target, string input, string value = null)
    {
        FireTextInput(OutgoingContext(), target, input, value);
    }

    public void FireTextInput(EntityIOContext context, string target, string input, string value = null)
    {
        Manual("input", target, input, context, entity => InvokeCore(entity, input, value == null ? EntityIOValue.Void : EntityIOValue.FromText(value), context.WithSelf(entity)));
    }

    public void RegisterOutput(string target, string output, Delegate action)
    {
        RegisterOutput(OutgoingContext(), target, output, action);
    }

    public void RegisterOutput(EntityIOContext context, string target, string output, Delegate action)
    {
        Manual("output", target, output, context, entity => Output(entity, output).AddEventHandler(entity, action));
    }

    private void Manual(string kind, string target, string member, EntityIOContext context, Action<Entity> action)
    {
        string key = kind + "|" + target + "|" + member;
        string selectorKey = "selector|" + key;
        if (manualFaults.Contains(selectorKey))
            return;
        try
        {
            ValidateSelector(target, member);
            bool found = false;
            int before = generation;
            foreach (var entity in Selector.InputRecipients(target, context))
            {
                if (generation != before)
                    return;
                found = true;
                string recipient = key + "|" + entity.GetType().FullName;
                if (manualFaults.Contains(recipient))
                    continue;
                try
                {
                    action(entity);
                }
                catch (Exception error)
                {
                    if (generation != before)
                        return;
                    bool reject = kind == "output" ? error is InvalidDataException :
                        RejectsInput(entity, member, error, constant: false);
                    if (reject && manualFaults.Count < 4096)
                        manualFaults.Add(recipient);
                    string status = reject ? "isolated" : "skipped";
                    WarnOnce(recipient + "|" + status, $"{kind} {target}.{member} {status} for {entity.GetType().Name}: {error.GetBaseException().Message}");
                }
            }
            if (!found)
                WarnOnce("manual-missing|" + key, $"{kind} {target}.{member}: target does not exist; event skipped.");
        }
        catch (Exception error)
        {
            if (manualFaults.Count < 4096 && manualFaults.Add(selectorKey))
                Warn($"{kind} {target}.{member} isolated: {error.GetBaseException().Message}");
        }
    }

    /// <summary>Compatibility overload for the pre-context I/O API.</summary>
    public static void Invoke(Entity target, string input, string valueJson = null, Entity caller = null, Entity activator = null)
    {
        BaseEngine.Engine.EntityOutputs.InvokeCore(target, input, EntityIOValue.FromJson(valueJson), new(target, activator, caller));
    }

    public void AcceptInput(Entity target, string input, EntityIOValue value, EntityIOContext context = default)
    {
        InvokeCore(target, input, value ?? EntityIOValue.Void, context.WithSelf(target));
    }

    private void InvokeCore(Entity target, string input, EntityIOValue payload, EntityIOContext context, bool legacyValue = false)
    {
        payload.Validate();
        RunWithContext(context, () =>
        {
            if (input.Equals("Kill", StringComparison.OrdinalIgnoreCase))
            {
                target.Kill();
                return;
            }
            if (target is IEnableDisable enabled)
            {
                if (input.Equals("Enable", StringComparison.OrdinalIgnoreCase))
                {
                    enabled.Enable();
                    return;
                }
                if (input.Equals("Disable", StringComparison.OrdinalIgnoreCase))
                {
                    enabled.Disable();
                    return;
                }
                if (input.Equals("Toggle", StringComparison.OrdinalIgnoreCase))
                {
                    enabled.Toggle();
                    return;
                }
            }
            var method = Input(target, input);
            var parameters = method.GetParameters();
            if (parameters.Count(p => p.ParameterType == typeof(EntityIOContext)) > 1 ||
                parameters.Count(p => p.ParameterType != typeof(EntityIOContext)) > 1 ||
                parameters.Any(p => p.ParameterType != typeof(EntityIOContext) && !SupportsPayload(p.ParameterType)))
                throw new InvalidDataException("Entity input requires at most one supported value and one EntityIOContext.");
            var args = parameters.Select(p => p.ParameterType == typeof(EntityIOContext) ? (object) context : ConvertPayload(payload, p.ParameterType, context, legacyValue)).ToArray();
            method.Invoke(target, args);
        });
    }

    // A routing entity may inspect a textual projection while retaining the
    // complete value for a forwarded output. This is not a map property type.
    private static bool SupportsPayload(Type type) => type == typeof(EntityIOValue) || EntitySchema.Supported(type);

    internal string PayloadText(EntityIOValue value) =>
        (string) ConvertPayload(value, typeof(string), CurrentContext, false);

    private object ConvertPayload(EntityIOValue payload, Type type, EntityIOContext context, bool legacyValue)
    {
        if (type == typeof(EntityIOValue))
            return payload;
        bool entityType = typeof(Entity).IsAssignableFrom(type);
        if (payload.Kind == EntityIOValueKind.EntityHandle)
        {
            var entity = Resolve(payload.Handle);
            if (type == typeof(string))
                return entity?.TargetName;
            if (!entityType || entity != null && !type.IsInstanceOfType(entity))
                throw new InvalidDataException("An entity output value has the wrong class/type.");
            return entity;
        }
        if (payload.Kind == EntityIOValueKind.Void && entityType)
        {
            // Preserve the legacy no-value convenience, without treating explicit null as an activator.
            return type.IsInstanceOfType(context.Activator) && Selector.CanTarget(context.Activator) ? context.Activator : null;
        }
        if (payload.Kind == EntityIOValueKind.Null && type.IsValueType && Nullable.GetUnderlyingType(type) == null)
            throw new InvalidDataException("Null cannot be assigned to a nonnullable input.");
        using var document = JsonDocument.Parse(payload.Kind == EntityIOValueKind.Null ? "null" : payload.Kind == EntityIOValueKind.Void ? "\"\"" : payload.Json);
        var element = document.RootElement;
        object argument;
        if ((type == typeof(XSharp.Math.Fixed.Geometry.Vector) || type == typeof(XSharp.Math.Geometry.Vector2) || type == typeof(XSharp.Math.Fixed.Geometry.Box)) && element.ValueKind == JsonValueKind.String)
        {
            using var structured = JsonDocument.Parse(element.GetString());
            argument = EntitySchema.ConvertValue(structured.RootElement, type);
        }
        else
            argument = EntitySchema.ConvertValue(element, type);
        // Before typed payloads (cf6dca05), reference parameters searched from
        // caller ?? target. Keep the receiving context intact for the input itself.
        if (legacyValue && entityType)
        {
            if (argument is EntityDataReference oldReference)
                return ResolveReference(oldReference, context.Caller ?? context.Self, context.Activator);
            if (argument == null && type.IsInstanceOfType(context.Activator))
                return context.Activator;
        }
        return argument is EntityDataReference reference ? ResolveReference(reference, context) : argument;
    }

    private void Warn(string text)
    {
        engine.LogWarning(text, "Entity I/O");
    }

    public string Capture()
    {
        return JsonSerializer.Serialize(new Snapshot(connections.ToArray(), pending.OrderBy(p => p.Order).ToArray(), legacyConsumed.ToArray(),
        identities.Where(p => Exists(p.Key)).Select(p => new Identity(p.Key.Index, p.Value)).ToArray(), order,
        authored.Where(p => Exists(p.Value)).Select(p => new AuthoredIdentity(p.Key, p.Value.Index)).ToArray(), propertyLinks.ToArray(), isolated.ToArray(), manualFaults.ToArray(),
        fireCounts.Where(p => entitiesByToken.TryGetValue(p.Key.Source, out var source) && Exists(source))
            .Select(p => new FireState(p.Key.Connection, p.Key.Source, p.Value)).ToArray(), warnings.ToArray(),
        runtimeOwners.Select(p => new RuntimeOwner(p.Key, p.Value)).ToArray(), Globals.Count == 0 ? null : Globals, LoadReason));
    }

    public void Restore(string json)
    {
        var snapshot = JsonSerializer.Deserialize<Snapshot>(json) ?? throw new InvalidDataException("Invalid entity I/O snapshot.");
        if (snapshot.Connections == null || snapshot.Connections.Length > 4096)
            throw new InvalidDataException("Invalid level output connections.");
        var limits = new Dictionary<Guid, int>(snapshot.Connections.Length);
        foreach (var connection in snapshot.Connections)
            if (connection == null || !limits.TryAdd(connection.Id, connection.FireLimit))
                throw new InvalidDataException("Invalid level output connections.");
        static bool ValidToken(string token) => token == null || Guid.TryParseExact(token, "N", out _);
        if (snapshot.Pending == null || snapshot.Consumed == null || snapshot.Identities == null || snapshot.Pending.Length > 4096 ||
            snapshot.Identities.Length > 1788 || (snapshot.Authored?.Length ?? 0) > 1788 || (snapshot.Links?.Length ?? 0) > 65536 ||
            (snapshot.Isolated?.Length ?? 0) > 4096 || (snapshot.ManualFaults?.Length ?? 0) > 4096 || (snapshot.Warnings?.Length ?? 0) > 4096 ||
            (snapshot.FireCounts?.Length ?? 0) > 4096 * 1788 ||
            (snapshot.ManualFaults ?? []).Any(string.IsNullOrWhiteSpace) || (snapshot.Warnings ?? []).Any(string.IsNullOrWhiteSpace) ||
            (snapshot.Isolated ?? []).Any(id => !limits.ContainsKey(id)) || snapshot.Order is < 0 or long.MaxValue ||
            snapshot.Pending.Any(p => p == null || p.Frame < 0 || p.Order < 0 || p.Order >= snapshot.Order || (p.Value?.Length ?? 0) > 16384 ||
                !ValidToken(p.Caller) || !ValidToken(p.Activator) || !ValidToken(p.Searching) ||
                (p.ControllerInput && (p.Connection != Guid.Empty || p.DirectTarget != "!self" || p.Searching == null)) ||
                (p.Connection == Guid.Empty ? string.IsNullOrWhiteSpace(p.DirectTarget) || string.IsNullOrWhiteSpace(p.DirectInput) || p.Payload == null : !limits.ContainsKey(p.Connection))) ||
            snapshot.Pending.Select(p => p.Order).Distinct().Count() != snapshot.Pending.Length ||
            snapshot.Consumed.Any(id => limits.GetValueOrDefault(id) != 1) ||
            snapshot.Identities.Any(i => i == null || !Guid.TryParseExact(i.Token, "N", out _)) ||
            snapshot.Identities.Select(i => i.Token).Distinct().Count() != snapshot.Identities.Length ||
            snapshot.Identities.Select(i => i.Index).Distinct().Count() != snapshot.Identities.Length ||
            (snapshot.Authored ?? []).Any(a => a == null || a.Id == Guid.Empty) ||
            (snapshot.Authored ?? []).Select(a => a.Id).Distinct().Count() != (snapshot.Authored?.Length ?? 0) ||
            (snapshot.Links ?? []).Any(l => l == null || string.IsNullOrWhiteSpace(l.Property) || string.IsNullOrWhiteSpace(l.Target) || !Guid.TryParseExact(l.Owner, "N", out _)) ||
            (snapshot.FireCounts ?? []).Any(f => f == null || f.Count < 1 || !Guid.TryParseExact(f.Source, "N", out _) ||
                limits.GetValueOrDefault(f.Connection) < f.Count) ||
            (snapshot.FireCounts ?? []).GroupBy(f => (f.Connection, f.Source)).Any(g => g.Count() != 1))
            throw new InvalidDataException("Invalid or oversized entity I/O snapshot.");
        if ((snapshot.RuntimeOwners?.Length ?? 0) > 4096 ||
            (snapshot.RuntimeOwners ?? []).Any(owner => owner == null || !limits.ContainsKey(owner.Connection) || !Guid.TryParseExact(owner.Owner, "N", out _)) ||
            (snapshot.RuntimeOwners ?? []).Select(owner => owner.Connection).Distinct().Count() != (snapshot.RuntimeOwners?.Length ?? 0))
            throw new InvalidDataException("Invalid runtime output ownership.");
        foreach (var call in snapshot.Pending)
        {
            call.Payload?.Validate();
            if (call.Connection == Guid.Empty)
                ValidateSelector(call.DirectTarget, call.DirectInput);
        }
        if (!Enum.IsDefined(snapshot.LoadReason) || snapshot.Globals != null && (snapshot.Globals.Count > MaxGlobals ||
            snapshot.Globals.Any(p => string.IsNullOrWhiteSpace(p.Key) || !Enum.IsDefined(p.Value.State))))
            throw new InvalidDataException("Invalid global entity state.");
        Configure(snapshot.Connections);
        LoadReason = snapshot.LoadReason;
        Globals.Clear();
        if (snapshot.Globals != null)
            foreach (var entry in snapshot.Globals)
                Globals.Add(entry.Key, entry.Value);
        pending.UnionWith(snapshot.Pending);
        legacyConsumed.UnionWith(snapshot.Consumed);
        order = snapshot.Order;
        foreach (var owner in snapshot.RuntimeOwners ?? []) runtimeOwners.Add(owner.Connection, owner.Owner);
        foreach (var item in snapshot.Identities)
            if (item.Index >= 0 && item.Index < engine.Entities.Items.Count && engine.Entities[item.Index] is { } entity)
                RegisterIdentity(entity, item.Token);
        foreach (var item in snapshot.Authored ?? [])
            if (item.Index >= 0 && item.Index < engine.Entities.Items.Count && engine.Entities[item.Index] is { } entity)
                authored[item.Id] = entity;
        foreach (var item in snapshot.FireCounts ?? [])
            fireCounts[(item.Connection, item.Source)] = item.Count;
        propertyLinks.AddRange(snapshot.Links ?? []);
        isolated.UnionWith(snapshot.Isolated ?? []);
        manualFaults.UnionWith(snapshot.ManualFaults ?? []);
        warnings.UnionWith(snapshot.Warnings ?? []);
        pending.RemoveWhere(p => isolated.Contains(p.Connection));
        Bind();
    }

    private sealed class OutputBridge(EntityOutputSystem owner, Guid connection, Entity source, bool forwardCaller = false) : ITransientEventTarget
    {
        public bool Attached { get; set; }

        public void Emit(object value, Entity activator, bool explicitActivator, bool hasValue)
        {
            if (!Attached) return;
            owner.Queue(connection, source, explicitActivator ? activator : owner.CurrentContext.Activator, value, hasValue, forwardCaller);
        }

        public Delegate Create(Type handlerType)
        {
            var invoke = handlerType.GetMethod("Invoke");
            var parameters = invoke.GetParameters();
            if (invoke.ReturnType != typeof(void))
                throw new InvalidDataException("Entity outputs must return void.");
            int Marked<T>() where T : Attribute
            {
                var marked = Enumerable.Range(0, parameters.Length).Where(i => parameters[i].IsDefined(typeof(T), false)).ToArray();
                if (marked.Length > 1)
                    throw new InvalidDataException("An output role cannot be declared twice.");
                return marked.Length == 0 ? -1 : marked[0];
            }
            int value = Marked<OutputValueAttribute>(), activator = Marked<OutputActivatorAttribute>(), caller = Marked<OutputCallerAttribute>();
            if (caller < 0 && parameters.Length > 0 && value != 0 && activator != 0 && typeof(Entity).IsAssignableFrom(parameters[0].ParameterType))
                caller = 0;
            if (value < 0)
                value = Array.FindLastIndex(parameters, p => !typeof(Entity).IsAssignableFrom(p.ParameterType) && SupportsPayload(p.ParameterType));
            if (activator < 0)
            {
                // Existing delegates conventionally use (source, activator, value). New entity-valued
                // delegates should mark their data explicitly to avoid confusing it with the activator.
                for (int i = parameters.Length - 1; i >= 0; i--)
                    if (i != caller && i != value && typeof(Entity).IsAssignableFrom(parameters[i].ParameterType))
                    {
                        activator = i;
                        break;
                    }
            }
            if (value >= 0 && (value == caller || value == activator || !SupportsPayload(parameters[value].ParameterType)) ||
                activator >= 0 && (activator == caller || !typeof(Entity).IsAssignableFrom(parameters[activator].ParameterType)) ||
                caller >= 0 && !typeof(Entity).IsAssignableFrom(parameters[caller].ParameterType))
                throw new InvalidDataException("Invalid entity output argument roles.");
            var signature = new[] { typeof(OutputBridge) }.Concat(parameters.Select(p => p.ParameterType)).ToArray();
            var method = new DynamicMethod("LevelOutputBridge", typeof(void), signature, typeof(EntityOutputSystem).Module, true);
            var il = method.GetILGenerator();
            il.Emit(OpCodes.Ldarg_0);
            if (value < 0)
                il.Emit(OpCodes.Ldnull);
            else
            {
                il.Emit(OpCodes.Ldarg, value + 1);
                if (parameters[value].ParameterType.IsValueType)
                    il.Emit(OpCodes.Box, parameters[value].ParameterType);
            }
            if (activator < 0)
                il.Emit(OpCodes.Ldnull);
            else
                il.Emit(OpCodes.Ldarg, activator + 1);
            il.Emit(activator < 0 ? OpCodes.Ldc_I4_0 : OpCodes.Ldc_I4_1);
            il.Emit(value < 0 ? OpCodes.Ldc_I4_0 : OpCodes.Ldc_I4_1);
            il.Emit(OpCodes.Call, typeof(OutputBridge).GetMethod(nameof(Emit)));
            il.Emit(OpCodes.Ret);
            return method.CreateDelegate(handlerType, this);
        }
    }
}
