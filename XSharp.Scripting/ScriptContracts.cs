namespace XSharp.Scripting;

public enum ScriptValueKind
{
    Nil, Number, String, Boolean
}

/// <summary>Only explicit, portable values cross the script boundary. Never a CLR object or delegate.</summary>
public sealed record ScriptValue(ScriptValueKind Kind, double Number = 0, string? Text = null, bool Boolean = false)
{
    public static readonly ScriptValue Nil = new(ScriptValueKind.Nil);
    public static ScriptValue From(double value)
    {
        return double.IsFinite(value)
        ? new(ScriptValueKind.Number, Number: value) : throw new ArgumentOutOfRangeException(nameof(value));
    }

    public static ScriptValue From(string value)
    {
        return new(ScriptValueKind.String, Text: value ?? throw new ArgumentNullException(nameof(value)));
    }

    public static ScriptValue From(bool value)
    {
        return new(ScriptValueKind.Boolean, Boolean: value);
    }

    public double AsNumber()
    {
        return Kind == ScriptValueKind.Number ? Number : throw new ScriptException("Expected a number.");
    }

    public string AsString()
    {
        return Kind == ScriptValueKind.String ? Text! : throw new ScriptException("Expected a string.");
    }

    public bool AsBoolean()
    {
        return Kind == ScriptValueKind.Boolean ? Boolean : throw new ScriptException("Expected a boolean.");
    }

    public int AsInt()
    {
        return AsNumber() is var n && n == System.Math.Truncate(n) && n >= int.MinValue && n <= int.MaxValue
            ? (int) n : throw new ScriptException("Expected a 32-bit integer.");
    }
}

public sealed class ScriptException(string message, Exception? inner = null) : Exception(message, inner);

/// <summary>Trusted language adapters own their VM. All external interaction must use the supplied callback.</summary>
public interface IScriptLanguage
{
    string Id
    {
        get;
    }
    /// <summary>Change this identifier when VM semantics or sandbox policy change.</summary>
    string CompatibilityId
    {
        get;
    }
    IScriptRuntime Create(Func<string, IReadOnlyList<ScriptValue>, ScriptValue> callApi, ScriptLimits limits);
    IScriptRuntime Create(Func<string, IReadOnlyList<ScriptValue>, ScriptValue> callApi, ScriptLimits limits, IReadOnlyCollection<string> functions)
    {
        return Create(callApi, limits);
    }
}

public interface IScriptRuntime : IDisposable
{
    void ValidateSource(string source, string name);
    void Execute(string source, string name);
    bool HasFunction(string name);
    ScriptValue Call(string name, IReadOnlyList<ScriptValue> arguments);
}

public sealed record ScriptLimits(int InstructionsPerCall = 100_000, int SourceCharacters = 262_144,
    int JournalEvents = 1_000_000, int ApiCallsPerEvent = 1024, int StringCharacters = 262_144);

/// <summary>Explicit capability registry. Sessions receive a frozen copy; no reflection or automatic type binding.</summary>
public sealed class ScriptApi
{
    private readonly Dictionary<string, Func<IReadOnlyList<ScriptValue>, ScriptValue>> functions = new(StringComparer.Ordinal);
    public IReadOnlyCollection<string> Names => functions.Keys.ToArray();
    public ScriptApi Register(string name, Func<IReadOnlyList<ScriptValue>, ScriptValue> function)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(function);
        functions.Add(name, function);
        return this;
    }
    internal ScriptApi Freeze()
    {
        var copy = new ScriptApi();
        foreach (var pair in functions)
            copy.functions.Add(pair.Key, pair.Value);
        return copy;
    }
    internal ScriptValue Call(string name, IReadOnlyList<ScriptValue> args)
    {
        return functions.TryGetValue(name, out var function)
        ? function(args) : throw new ScriptException($"Script API '{name}' is not exposed.");
    }
}

/// <summary>Several language adapters can coexist, including in the same level.</summary>
public sealed class ScriptLanguages
{
    private readonly Dictionary<string, IScriptLanguage> languages = new(StringComparer.OrdinalIgnoreCase);
    public void Register(IScriptLanguage language)
    {
        ArgumentNullException.ThrowIfNull(language);
        languages.Add(language.Id, language);
    }
    public IScriptLanguage Get(string id)
    {
        return languages.TryGetValue(id, out var language) ? language
        : throw new ScriptException($"Script language '{id}' is not registered.");
    }
}
