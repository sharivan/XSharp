using System.Globalization;

namespace XSharp.CommandConsole;

[Flags]
public enum ConFlags
{
    None = 0, Archive = 1, Cheat = 2, ReadOnly = 4, Hidden = 8, Notify = 16
}
public enum ConVarAccess { Anyone, Administrator }
public enum ConVarPersistence { None, AcrossMaps, AcrossSessions }

public enum ConVarType
{
    String, Boolean, Integer, Float
}

/// <summary>Engine-global named value with explicit metadata, validation and change notification.</summary>
public sealed class ConVar
{
    private readonly ConFlags flags;
    private ConVarAccess readAccess, writeAccess;
    private ConVarPersistence? persistence;
    /// <summary>Access through console queries and discovery. Direct C# getters are trusted host APIs.</summary>
    public ConVarAccess ReadAccess
    {
        get => readAccess;
        init => readAccess = Enum.IsDefined(value) ? value : throw new ArgumentOutOfRangeException(nameof(value));
    }
    public ConVarAccess WriteAccess
    {
        get => writeAccess;
        init => writeAccess = Enum.IsDefined(value) ? value : throw new ArgumentOutOfRangeException(nameof(value));
    }
    /// <summary>Archive is the legacy spelling of AcrossSessions. Other existing variables
    /// retain their values across maps unless explicitly declared None.</summary>
    public ConVarPersistence Persistence
    {
        get => persistence ?? (flags.HasFlag(ConFlags.Archive) ? ConVarPersistence.AcrossSessions : ConVarPersistence.AcrossMaps);
        init => persistence = Enum.IsDefined(value) ? value : throw new ArgumentOutOfRangeException(nameof(value));
    }
    private bool changing;
    internal bool IsImportingEnvironment { get; private set; }
    private string? environmentArchiveValue;
    public string Name
    {
        get;
    }
    public string DefaultValue
    {
        get;
    }
    public string Help
    {
        get;
    }
    public ConFlags Flags => (flags & ~ConFlags.Archive) |
        (Persistence == ConVarPersistence.AcrossSessions ? ConFlags.Archive : ConFlags.None);
    public ConVarType Type
    {
        get;
    }
    public double? Minimum
    {
        get;
    }
    public double? Maximum
    {
        get;
    }
    public Func<string>? Getter
    {
        get; init;
    }
    /// <summary>Validate a normalized value before writing any live or stored state.
    /// Throw to reject it without invoking the setter or its rollback.</summary>
    public Action<string>? ValidateValue { get; init; }
    public Action<string>? Setter
    {
        get; init;
    }
    /// <summary>Disable only for views of persistent gameplay state that require cheats for writes.</summary>
    public bool ResetOnCheatsDisabled { get; init; } = true;
    public bool AffectsSimulation { get; init; } = true;
    /// <summary>Optional startup environment binding. Import never evaluates console command text.</summary>
    public string? EnvironmentVariable
    {
        get; init;
    }
    /// <summary>Optional alternate binding read only when the primary name is absent.</summary>
    public string? FallbackEnvironmentVariable { get; init; }
    public string StoredValue
    {
        get; private set;
    }
    internal string ArchiveString => environmentArchiveValue ?? String;
    internal bool HasTemporaryPreference => environmentArchiveValue != null && Persistence == ConVarPersistence.AcrossSessions;

    internal void RestoreSnapshotValue(string value)
    {
        // Loading a save is not a user confirmation of the process override.
        string? archived = environmentArchiveValue;
        try { Set(value, force: true); }
        finally { environmentArchiveValue = archived; }
    }
    /// <summary>Keep a host's saved preference while using a temporary startup
    /// override. The next explicit Set clears this override, as environment import does.</summary>
    public void PreserveArchivedValue(string value) => environmentArchiveValue = Normalize(value);
    public event Action<ConVar, string>? Changed;
    public string String => Getter?.Invoke() ?? StoredValue;
    public double Float => double.TryParse(String, NumberStyles.Float, CultureInfo.InvariantCulture, out double n) && double.IsFinite(n) ? n : 0;
    public int Int => (int) System.Math.Clamp(Float, int.MinValue, int.MaxValue);
    public bool Bool => Float != 0;

    public ConVar(string name, string defaultValue, string help = "", ConVarType type = ConVarType.String,
        ConFlags flags = ConFlags.None, double? minimum = null, double? maximum = null)
    {
        DeveloperConsole.ValidateName(name);
        if (minimum is { } min && !double.IsFinite(min) || maximum is { } max && !double.IsFinite(max)
            || minimum > maximum)
            throw new ArgumentException("Invalid convar bounds.");
        Name = name;
        Help = help;
        Type = type;
        this.flags = flags;
        Minimum = minimum;
        Maximum = maximum;
        StoredValue = Normalize(defaultValue);
        DefaultValue = StoredValue;
    }

    public void Set(string text, bool cheats = false, bool force = false, bool administrator = true)
    {
        if (!force && WriteAccess == ConVarAccess.Administrator && !administrator)
            throw new ConsoleCommandException($"Administrator write access required for {Name}.");
        if (!force && Flags.HasFlag(ConFlags.ReadOnly))
            throw new ConsoleCommandException($"{Name} is read only.");
        if (!force && Flags.HasFlag(ConFlags.Cheat) && !cheats)
            throw new ConsoleCommandException($"Can't change {Name} without sv_cheats 1.");
        string next = Normalize(text), previous = StoredValue, effectivePrevious = String;
        if (next == effectivePrevious && next == previous)
        {
            if (!IsImportingEnvironment)
                environmentArchiveValue = null;
            return;
        }
        if (changing)
            throw new ConsoleCommandException($"Recursive change of {Name}.");
        // A display value can omit host state. Avoid round-tripping that
        // value through a binding when an input is invalid to begin with.
        ValidateValue?.Invoke(next);
        changing = true;
        StoredValue = next;
        try
        {
            Setter?.Invoke(next);
            Changed?.Invoke(this, effectivePrevious);
            if (!IsImportingEnvironment)
                environmentArchiveValue = null;
        }
        catch { StoredValue = previous; Setter?.Invoke(effectivePrevious); throw; }
        finally { changing = false; }
    }

    /// <summary>Process startup overrides affect this session. They do not replace
    /// archived user preferences unless a later explicit Set confirms the value.</summary>
    internal void SetFromEnvironment(string text)
    {
        string archived = ArchiveString;
        IsImportingEnvironment = true;
        try
        {
            Set(text, force: true);
            environmentArchiveValue = archived;
        }
        finally { IsImportingEnvironment = false; }
    }

    private string Normalize(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (text.Length > 16384 || text.IndexOfAny(['\r', '\n', '\0']) >= 0)
            throw new ConsoleCommandException("Invalid convar value.");
        if (Type == ConVarType.String)
            return text;
        if (Type == ConVarType.Boolean && bool.TryParse(text, out bool b))
            return b ? "1" : "0";
        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double number) || !double.IsFinite(number))
            throw new ConsoleCommandException($"{Name} requires a finite number.");
        if (Minimum is { } min)
            number = System.Math.Max(min, number);
        if (Maximum is { } max)
            number = System.Math.Min(max, number);
        return Type switch
        {
            ConVarType.Boolean => number == 0 ? "0" : "1",
            ConVarType.Integer => System.Math.Clamp(System.Math.Truncate(number), int.MinValue, int.MaxValue).ToString("0", CultureInfo.InvariantCulture),
            _ => number.ToString("R", CultureInfo.InvariantCulture)
        };
    }
}

public sealed class ConsoleCommandException(string message) : Exception(message);
public enum ConsoleLineKind
{
    Text, Command, Warning, Error
}
public sealed record ConsoleLine(long Sequence, string Text, ConsoleLineKind Kind);
public sealed record CommandArguments(IReadOnlyList<string> Values, string Raw)
{
    public string ArgString
    {
        get
        {
            bool quoted = false;
            int i = 0;
            for (; i < Raw.Length; i++)
            {
                if (Raw[i] == '"')
                    quoted = !quoted;
                else if (!quoted && char.IsWhiteSpace(Raw[i]))
                    break;
            }
            return Raw[i..].TrimStart();
        }
    }
    public int Count => Values.Count;
    public string this[int index] => index >= 0 && index < Count ? Values[index] : "";
    public string Rest(int start = 1)
    {
        return string.Join(' ', Values.Skip(start));
    }

    public void Require(int minimum, int maximum, string usage)
    {
        if (Count < minimum || Count > maximum)
            throw new ConsoleCommandException("Usage: " + usage);
    }
}
public sealed record ConCommand(string Name, string Help, Action<CommandArguments> Execute,
    ConFlags Flags = ConFlags.None, Func<string, IEnumerable<string>>? Complete = null, bool MutatesWorld = true);
