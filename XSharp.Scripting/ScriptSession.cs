using System.Text.Json;

namespace XSharp.Scripting;

/// <summary>
/// Deterministic VM checkpoint by replay. Records host responses, including RNG and world reads.
/// Restoring reconstructs globals, closures and table identity without repeating ANY host effects.
/// Callback boundaries are atomic; an over-budget or failed session is faulted and cannot continue.
/// </summary>
public sealed class ScriptSession : IDisposable
{
    public sealed record ApiCall(string Name, ScriptValue[] Arguments, ScriptValue Result, string? Error);
    public sealed record Invocation(string? Source, string Name, ScriptValue[] Arguments,
        List<ApiCall> Calls, ScriptValue Result, string? Error);
    public sealed record Snapshot(int Version, string Language, string Compatibility, ScriptLimits Limits,
        List<Invocation> Events, bool Faulted);

    private readonly IScriptLanguage language;
    private readonly ScriptApi api;
    private readonly ScriptLimits limits;
    private readonly IScriptRuntime runtime;
    private readonly List<Invocation> events = [];
    private List<ApiCall>? currentCalls;
    private Invocation? replay;
    private int replayCursor;
    private bool replayDiverged;
    private bool executing;
    public bool Faulted
    {
        get; private set;
    }
    public int EventCount => events.Count;

    public ScriptSession(IScriptLanguage language, ScriptApi api, ScriptLimits? limits = null)
    {
        ArgumentNullException.ThrowIfNull(language);
        ArgumentNullException.ThrowIfNull(api);
        this.language = language;
        this.api = api.Freeze();
        this.limits = limits ?? new();
        if (this.limits.InstructionsPerCall <= 0 || this.limits.JournalEvents <= 0 || this.limits.SourceCharacters <= 0
            || this.limits.ApiCallsPerEvent <= 0 || this.limits.StringCharacters <= 0)
            throw new ArgumentOutOfRangeException(nameof(limits));
        runtime = language.Create(CallApi, this.limits, this.api.Names);
    }

    public void Execute(string source, string name = "script")
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source.Length > limits.SourceCharacters)
            throw new ScriptException("Script source limit exceeded.");
        Run(source, name, []);
    }

    public bool HasFunction(string name)
    {
        return runtime.HasFunction(name);
    }

    public ScriptValue Call(string name, params ScriptValue[] arguments)
    {
        return Run(null, name, arguments);
    }

    private ScriptValue Run(string? source, string name, ScriptValue[] arguments)
    {
        if (Faulted)
            throw new ScriptException("The script session is faulted.");
        if (executing)
            throw new ScriptException("Reentrant script calls are not allowed.");
        if (events.Count >= limits.JournalEvents)
            throw new ScriptException("Script journal limit exceeded.");
        foreach (var arg in arguments)
            Validate(arg);
        executing = true;
        currentCalls = [];
        ScriptValue result = ScriptValue.Nil;
        string? error = null;
        try
        {
            if (source != null)
                runtime.Execute(source, name);
            else
                result = runtime.Call(name, arguments);
            Validate(result);
            return result;
        }
        catch (Exception ex)
        {
            Faulted = true;
            error = ex.Message;
            throw new ScriptException($"Script '{name}' failed: {ex.Message}", ex);
        }
        finally
        {
            events.Add(new(source, name, [.. arguments], currentCalls, result, error));
            currentCalls = null;
            executing = false;
        }
    }

    private ScriptValue CallApi(string name, IReadOnlyList<ScriptValue> arguments)
    {
        foreach (var arg in arguments)
            Validate(arg);
        if (replay != null)
        {
            if (replayCursor >= replay.Calls.Count)
            {
                // A recorded API budget failure has no extra transcript entry.
                if (replay.Calls.Count >= limits.ApiCallsPerEvent)
                    throw new ScriptException("Script API call limit exceeded.");
                replayDiverged = true;
                throw new ScriptException("Script restore made an unexpected API call.");
            }
            var call = replay.Calls[replayCursor++];
            if (call.Name != name || !call.Arguments.SequenceEqual(arguments))
            {
                replayDiverged = true;
                throw new ScriptException("Script restore API trace diverged.");
            }
            if (call.Error != null)
                throw new ScriptException(call.Error);
            return call.Result;
        }
        if (currentCalls == null)
            throw new ScriptException("API call outside a script invocation.");
        if (currentCalls.Count >= limits.ApiCallsPerEvent)
            throw new ScriptException("Script API call limit exceeded.");
        ScriptValue result = ScriptValue.Nil;
        string? error = null;
        try
        {
            result = api.Call(name, arguments);
            Validate(result);
            return result;
        }
        catch (Exception ex) { error = ex.Message; throw new ScriptException(error, ex); }
        finally { currentCalls.Add(new(name, [.. arguments], result, error)); }
    }

    private void Validate(ScriptValue value)
    {
        if (value == null || !Enum.IsDefined(value.Kind) || !double.IsFinite(value.Number)
            || value.Kind == ScriptValueKind.String && (value.Text == null || value.Text.Length > limits.StringCharacters))
            throw new ScriptException("Invalid or oversized script value.");
    }

    public string CaptureSnapshot()
    {
        if (executing)
            throw new ScriptException("Save states require a script callback boundary.");
        return JsonSerializer.Serialize(new Snapshot(1, language.Id, language.CompatibilityId, limits, events, Faulted));
    }

    public static ScriptSession Restore(string json, ScriptLanguages languages, ScriptApi api)
    {
        var state = JsonSerializer.Deserialize<Snapshot>(json) ?? throw new ScriptException("Empty script snapshot.");
        var language = languages.Get(state.Language);
        if (state.Version != 1 || state.Compatibility != language.CompatibilityId)
            throw new ScriptException("Incompatible script snapshot or language adapter.");
        var session = new ScriptSession(language, api, state.Limits);
        try
        {
            foreach (var entry in state.Events)
            {
                session.replay = entry;
                session.replayCursor = 0;
                Exception? failure = null;
                ScriptValue result = ScriptValue.Nil;
                try
                {
                    if (entry.Source != null)
                        session.runtime.Execute(entry.Source, entry.Name);
                    else
                        result = session.runtime.Call(entry.Name, entry.Arguments);
                }
                catch (Exception ex) { failure = ex; }
                if (session.replayDiverged || (failure == null) != (entry.Error == null) || session.replayCursor != entry.Calls.Count
                    || failure != null && failure.Message != entry.Error
                    || failure == null && result != entry.Result)
                    throw new ScriptException("Script snapshot replay diverged.", failure);
                session.events.Add(entry);
            }
            session.replay = null;
            session.Faulted = state.Faulted;
            return session;
        }
        catch { session.Dispose(); throw; }
    }

    public void Dispose()
    {
        runtime.Dispose();
    }
}
