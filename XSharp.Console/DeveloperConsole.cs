using System.Globalization;
using System.Text.Json;

namespace XSharp.CommandConsole;

/// <summary>Rendering-independent command/convar registry, command buffer, history, bindings and configuration.</summary>
public sealed partial class DeveloperConsole
{
    private readonly Dictionary<string, ConVar> variables = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, ConCommand> commands = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> aliases = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> bindings = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> heldBindings = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> customVariables = new(StringComparer.OrdinalIgnoreCase);
    private sealed record BufferedCommand(CommandArguments Arguments, bool Administrator);
    private readonly LinkedList<BufferedCommand> pending = [];
    private bool executingAdministrator;
    private readonly List<ConsoleLine> lines = [];
    private readonly List<string> history = [];
    private int waitFrames;
    private bool executing;
    private bool open;
    private bool capturesInput;
    private long sequence;
    private bool currentMutation;
    public IReadOnlyDictionary<string, ConVar> Variables => variables;
    public IReadOnlyDictionary<string, ConCommand> Commands => commands;
    public IReadOnlyDictionary<string, string> Bindings => bindings;
    public IReadOnlyList<ConsoleLine> Lines => lines;
    public IReadOnlyList<string> History => history;
    public bool HasPendingCommands => pending.Count != 0 || waitFrames > 0;
    private const int HistoryCharacterLimit = 262144;
    public event Action? HistoryChanged;
    public bool CapturesInput
    {
        get => capturesInput; set
        {
            if (capturesInput == value)
                return;
            capturesInput = value;
            if (value)
            {
                ReleaseKeys();
                InputReset?.Invoke();
            }
        }
    }
    public bool IsOpen
    {
        get => open; set
        {
            if (open == value)
                return;
            open = value;
            CapturesInput = value;
            VisibilityChanged?.Invoke(value);
        }
    }
    public bool Cheats => variables["sv_cheats"].Bool;
    public Func<string, string>? ReadConfig
    {
        get; set;
    }
    public Action<string, string>? WriteConfig
    {
        get; set;
    }
    /// <summary>Trusted host policy, e.g. preventing unrecorded world changes during movie playback.</summary>
    public Func<string, bool, string?>? Authorize
    {
        get; set;
    }
    public event Action<ConsoleLine>? Printed;
    public event Action? Cleared;
    public event Action<bool>? VisibilityChanged;
    public event Action<string>? Executed;
    public event Action<string, bool>? CommandExecuted;
    public event Action? InputReset;

    public DeveloperConsole() : this(false) { }

    public DeveloperConsole(bool cheatsByDefault) : this(cheatsByDefault, null) { }

    public DeveloperConsole(bool cheatsByDefault, string? builtInEnvironmentPrefix)
    {
        string? Binding(string name) => builtInEnvironmentPrefix == null ? null : builtInEnvironmentPrefix + name;
        Register(new ConVar("con_history_persist", "1", "Preserve submitted command history between sessions.",
            ConVarType.Boolean, ConFlags.Archive) { AffectsSimulation = false, EnvironmentVariable = Binding("CON_HISTORY_PERSIST") });
        var historySize = Register(new ConVar("con_history_size", "100", "Maximum submitted commands retained in history; 0 disables history.",
            ConVarType.Integer, ConFlags.Archive, 0, 10000) { AffectsSimulation = false, EnvironmentVariable = Binding("CON_HISTORY_SIZE") });
        historySize.Changed += (_, _) => { TrimHistory(); HistoryChanged?.Invoke(); };
        var cheats = Register(new ConVar("sv_cheats", cheatsByDefault ? "1" : "0", "Allow cheat-protected commands and variables.", ConVarType.Boolean)
        { EnvironmentVariable = Binding("SV_CHEATS") });
        cheats.Changed += (variable, _) =>
        {
            // A trusted launch setting chooses access for this session. Only
            // disabling cheats at runtime should clear an existing loadout.
            if (Cheats || variable.IsImportingEnvironment) return;
            foreach (var v in variables.Values.Where(v => v.ResetOnCheatsDisabled && v.Flags.HasFlag(ConFlags.Cheat)).ToArray())
                v.Set(v.DefaultValue, force: true);
        };
        RegisterBuiltins();
    }
    public ConVar Register(ConVar variable)
    {
        CheckUnused(variable.Name);
        variables.Add(variable.Name, variable);
        return variable;
    }
    /// <summary>Trusted host startup hook. Call before simulation/recording, after host defaults.
    /// Explicit bindings may initialize cheat variables, but cannot write read-only variables.</summary>
    public void ApplyEnvironment(Func<string, string?>? read = null)
    {
        read ??= Environment.GetEnvironmentVariable;
        foreach (var variable in variables.Values.ToArray())
        {
            if (variable.EnvironmentVariable is not { Length: > 0 } name)
                continue;
            try
            {
                string? text = read(name);
                if (text == null && variable.FallbackEnvironmentVariable is { Length: > 0 } fallback)
                {
                    name = fallback;
                    text = read(name);
                }
                if (text == null)
                    continue;
                if (variable.Flags.HasFlag(ConFlags.ReadOnly))
                    throw new ConsoleCommandException($"{variable.Name} is read only.");
                variable.SetFromEnvironment(text);
            }
            catch (Exception error) { Print($"{name}: {error.Message}", ConsoleLineKind.Warning); }
        }
    }
    public void Register(ConCommand command)
    {
        ValidateName(command.Name);
        CheckUnused(command.Name);
        commands.Add(command.Name, command);
    }
    private void CheckUnused(string name)
    {
        if (variables.ContainsKey(name) || commands.ContainsKey(name) || aliases.ContainsKey(name))
            throw new ArgumentException($"Console name '{name}' is already registered.");
    }
    public static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 128 || name.Any(c => !(char.IsAsciiLetterOrDigit(c) || "_+-.:/".Contains(c))))
            throw new ArgumentException("Invalid console name.");
    }
    public void Print(string text, ConsoleLineKind kind = ConsoleLineKind.Text)
    {
        foreach (string row in text.Replace("\r", "").Split('\n'))
        {
            var line = new ConsoleLine(sequence++, row.Length > 32768 ? row[..32768] : row, kind);
            lines.Add(line);
            if (lines.Count > 4096)
                lines.RemoveAt(0);
            Printed?.Invoke(line);
        }
    }
    public void Submit(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return;
        if (text.Length <= HistoryCharacterLimit && history.LastOrDefault() != text)
        {
            history.Add(text);
            TrimHistory();
            HistoryChanged?.Invoke();
        }
        Print("] " + text, ConsoleLineKind.Command);
        Enqueue(text);
    }
    private void TrimHistory()
    {
        int count = variables["con_history_size"].Int;
        if (history.Count > count) history.RemoveRange(0, history.Count - count);
        int characters = history.Sum(s => s.Length);
        while (characters > HistoryCharacterLimit)
        { characters -= history[0].Length; history.RemoveAt(0); }
    }
    private sealed record HistoryDocument(int Version, string[] Commands);
    public string ExportHistory() => JsonSerializer.Serialize(new HistoryDocument(1, history.ToArray()));
    /// <summary>Load recall text only. Never parse, enqueue or execute saved history.
    /// Entries typed before startup configuration finishes are retained at the end.</summary>
    public void RestoreHistory(string json)
    {
        if (json.Length > 2 * 1024 * 1024) throw new InvalidDataException("Console history is too large.");
        var saved = JsonSerializer.Deserialize<HistoryDocument>(json);
        if (saved?.Version != 1 || saved.Commands == null || saved.Commands.Length > 10000 ||
            saved.Commands.Any(s => string.IsNullOrWhiteSpace(s) || s.Contains('\0')) ||
            saved.Commands.Sum(s => (long)s.Length) > HistoryCharacterLimit)
            throw new InvalidDataException("Invalid console history.");
        var submitted = history.ToArray();
        history.Clear();
        foreach (string command in saved.Commands.Concat(submitted))
            if (history.LastOrDefault() != command) history.Add(command);
        TrimHistory(); HistoryChanged?.Invoke();
    }
    public void Enqueue(string text, bool insert = false) => Enqueue(text, insert, false);

    /// <summary>Load the host's saved preferences without undoing temporary
    /// process overrides. Explicit exec and autoexec still use normal commands.</summary>
    public void EnqueueStartupConfig(string text) => Enqueue(text, false, true);

    private void Enqueue(string text, bool insert, bool startupConfig)
    {
        try
        {
            var parsed = CommandParser.Parse(text);
            if (pending.Count + parsed.Count > 4096)
                throw new ConsoleCommandException("Console buffer limit exceeded.");
            if (insert)
                foreach (var command in parsed.Reverse())
                    pending.AddFirst(new BufferedCommand(command, CurrentAdministrator));
            else
                foreach (var command in parsed)
                {
                    if (startupConfig && ReadOverriddenPreference(command)) continue;
                    pending.AddLast(new BufferedCommand(command, CurrentAdministrator));
                }
        }
        catch (Exception ex) { Print(ex.Message, ConsoleLineKind.Error); }
    }
    private bool ReadOverriddenPreference(CommandArguments command)
    {
        // ExportConfig writes direct assignments. Also accept the explicit
        // "set" form, keeping aliases, binds and deferred commands in the queue.
        int key = command[0].Equals("set", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        if (command.Count != key + 2 || !variables.TryGetValue(command[key], out var variable) ||
            !variable.HasTemporaryPreference || !CanWrite(variable) || variable.Flags.HasFlag(ConFlags.ReadOnly) ||
            (variable.Flags.HasFlag(ConFlags.Cheat) && !Cheats))
            return false;
        try { variable.PreserveArchivedValue(command[key + 1]); }
        catch (ConsoleCommandException error) { Print(error.Message, ConsoleLineKind.Error); }
        return true;
    }

    public void AdvanceFrame()
    {
        if (waitFrames > 0)
            waitFrames--;
        Flush();
    }
    public void Flush()
    {
        if (executing || waitFrames > 0)
            return;
        executing = true;
        int budget = 256;
        try
        {
            while (pending.First is { } node && waitFrames == 0)
            {
                if (--budget < 0)
                {
                    pending.Clear();
                    Print("Command/alias expansion limit exceeded.", ConsoleLineKind.Error);
                    break;
                }
                var args = node.Value.Arguments;
                executingAdministrator = node.Value.Administrator;
                pending.RemoveFirst();
                try
                {
                    Execute(args);
                }
                catch (Exception ex) { Print(ex.Message, ConsoleLineKind.Error); }
            }
        }
        finally { executing = false; }
    }
    private void Execute(CommandArguments args)
    {
        currentMutation = false;
        string name = args[0];
        if (aliases.TryGetValue(name, out string? expansion))
        {
            Enqueue(expansion, true);
            return;
        }
        if (variables.TryGetValue(name, out var variable))
        {
            if (args.Count == 1)
                Print(Describe(variable));
            else
            {
                Permit(args.Raw, variable.AffectsSimulation);
                SetVariable(variable, args.Rest());
                if (variable.Flags.HasFlag(ConFlags.Notify) && CanRead(variable))
                    Print(Describe(variable));
            }
        }
        else if (commands.TryGetValue(name, out var command))
        {
            if (command.Flags.HasFlag(ConFlags.Cheat) && !Cheats)
                throw new ConsoleCommandException($"Can't use {name} without sv_cheats 1.");
            Permit(args.Raw, command.MutatesWorld);
            command.Execute(args);
        }
        else
            throw new ConsoleCommandException($"Unknown command \"{name}\".");
        Executed?.Invoke(args.Raw);
        CommandExecuted?.Invoke(args.Raw, currentMutation);
    }
    private void Permit(string command, bool mutation)
    {
        if (Authorize?.Invoke(command, mutation) is { } error)
            throw new ConsoleCommandException(error);
        currentMutation |= mutation;
    }
    public void ExecuteRecorded(string command)
    {
        var parsed = CommandParser.Parse(command);
        if (parsed.Count != 1)
            throw new ConsoleCommandException("A recorded console event must contain one command.");
        string name = parsed[0][0];
        bool allowed = variables.TryGetValue(name, out var variable) && parsed[0].Count > 1 && variable.AffectsSimulation
            || commands.TryGetValue(name, out var entry) && entry.MutatesWorld
            || name.Equals("set", StringComparison.OrdinalIgnoreCase) || name.Equals("toggle", StringComparison.OrdinalIgnoreCase) || name.Equals("incrementvar", StringComparison.OrdinalIgnoreCase) || name.Equals("cvar_reset", StringComparison.OrdinalIgnoreCase);
        if (!allowed)
            throw new ConsoleCommandException("This command is not a simulation replay event.");
        Execute(parsed[0]);
    }
    public void ClearCommandBuffer()
    {
        pending.Clear();
        waitFrames = 0;
    }
    public string Describe(ConVar v)
    {
        RequireRead(v);
        return $"\"{v.Name}\" = {CommandParser.Quote(v.String)} ( def. {CommandParser.Quote(v.DefaultValue)} )" +
        (v.Minimum is { } min ? $" min. {min.ToString(CultureInfo.InvariantCulture)}" : "") +
        (v.Maximum is { } max ? $" max. {max.ToString(CultureInfo.InvariantCulture)}" : "") + $" [{v.Flags}; read={v.ReadAccess}; write={v.WriteAccess}; persistence={v.Persistence}]\n - {v.Help}";
    }

    public string[] Complete(string line)
    {
        string partial = line.TrimStart();
        int space = partial.IndexOf(' ');
        if (space < 0)
            return variables.Values.Where(v => CanRead(v) && !v.Flags.HasFlag(ConFlags.Hidden)).Select(v => v.Name)
            .Concat(commands.Values.Where(c => !c.Flags.HasFlag(ConFlags.Hidden)).Select(c => c.Name)).Concat(aliases.Keys)
            .Where(n => n.StartsWith(partial, StringComparison.OrdinalIgnoreCase)).Order(StringComparer.OrdinalIgnoreCase).Take(64).ToArray();
        string name = partial[..space], argument = partial[(space + 1)..].TrimStart();
        if (commands.TryGetValue(name, out var command) && command.Complete != null)
            return command.Complete(argument).Select(s => name + " " + s).Take(64).ToArray();
        return [];
    }
    public static string NormalizeKey(string key)
    {
        return key.ToLowerInvariant() switch
        {
            "enter" => "return",
            "esc" => "escape",
            "ctrl" or "control" => "leftcontrol",
            "shift" => "leftshift",
            "alt" => "leftalt",
            "backspace" => "back",
            "pgup" => "pageup",
            "pgdn" => "pagedown",
            "`" or "~" => "grave",
            "|" or "\\" => "backslash",
            _ => key.ToLowerInvariant()
        };
    }

    public void SetBinding(string key, string command)
    {
        key = NormalizeKey(key);
        ValidateName(key);
        // Reject malformed bindings at definition time, before a keyboard event can encounter them.
        CommandParser.Parse(command);
        bindings[key] = command;
    }
    public void KeyState(string key, bool pressed)
    {
        key = NormalizeKey(key);
        if (pressed)
        {
            if (CapturesInput || heldBindings.ContainsKey(key) || !bindings.TryGetValue(key, out string? command) || command.Length == 0)
                return;
            heldBindings[key] = command;
            foreach (var action in CommandParser.Parse(command))
                Enqueue(action[0].StartsWith('+') ? action.Raw + " " + key : action.Raw);
        }
        else if (heldBindings.Remove(key, out string? command))
            foreach (var action in CommandParser.Parse(command).Where(a => a[0].StartsWith('+')))
                Enqueue("-" + action.Raw[1..] + " " + key);
    }
    /// <summary>Remove a host override instead of persisting an explicit empty bind.</summary>
    public void RemoveBinding(string key)
    {
        key = NormalizeKey(key);
        KeyState(key, false);
        bindings.Remove(key);
    }
    public void ReleaseKeys()
    {
        foreach (string key in heldBindings.Keys.ToArray())
            KeyState(key, false);
    }

    public string ExportConfig()
    {
        var rows = variables.Values.Where(v => v.Persistence == ConVarPersistence.AcrossSessions && CanRead(v) && CanWrite(v) && !v.Flags.HasFlag(ConFlags.ReadOnly))
            .OrderBy(v => v.Name, StringComparer.OrdinalIgnoreCase).Select(v => v.Name + " " + CommandParser.Quote(v.ArchiveString)).ToList();
        rows.AddRange(aliases.OrderBy(p => p.Key).Select(p => "alias " + p.Key + " " + CommandParser.Quote(p.Value)));
        rows.AddRange(bindings.OrderBy(p => p.Key).Select(p => "bind " + CommandParser.Quote(p.Key) + " " + CommandParser.Quote(p.Value)));
        return string.Join('\n', rows) + "\n";
    }

    public sealed record CustomVariable(string Name, string DefaultValue, ConVarType Type, ConFlags Flags, double? Minimum, double? Maximum,
        ConVarAccess ReadAccess = ConVarAccess.Anyone, ConVarAccess WriteAccess = ConVarAccess.Anyone, ConVarPersistence? Persistence = null);
    public sealed record State(Dictionary<string, string> Variables, Dictionary<string, string> Aliases,
        Dictionary<string, string> Bindings, string[] Pending, int WaitFrames, CustomVariable[] CustomVariables, bool[]? PendingAdministrators = null, string? MapIdentity = null);
    public string CaptureState()
    {
        return JsonSerializer.Serialize(new State(variables.Values.Where(v => !v.Flags.HasFlag(ConFlags.ReadOnly) &&
            v.Name is not ("con_history_persist" or "con_history_size"))
        .ToDictionary(v => v.Name, v => v.String), new(aliases), new(bindings), pending.Select(c => c.Arguments.Raw).ToArray(), waitFrames,
        customVariables.Select(n => variables[n]).Select(v => new CustomVariable(v.Name, v.DefaultValue, v.Type, v.Flags, v.Minimum, v.Maximum, v.ReadAccess, v.WriteAccess, v.Persistence)).ToArray(),
        pending.Select(c => c.Administrator).ToArray(), mapIdentity));
    }

    public void RestoreState(string json)
    {
        var state = JsonSerializer.Deserialize<State>(json) ?? throw new ConsoleCommandException("Invalid console state.");
        if (state.Pending == null || state.Pending.Length > 4096 ||
            state.PendingAdministrators != null && state.PendingAdministrators.Length != state.Pending.Length)
            throw new ConsoleCommandException("Invalid buffered console access state.");
        var restoredPending = state.Pending.Select((text, index) =>
        {
            var parsed = CommandParser.Parse(text);
            if (parsed.Count != 1) throw new ConsoleCommandException("Invalid buffered console command.");
            return new BufferedCommand(parsed[0], state.PendingAdministrators?[index] ?? true);
        }).ToArray();
        ReleaseKeys();
        InputReset?.Invoke();
        pending.Clear();
        foreach (string name in customVariables)
            variables.Remove(name);
        customVariables.Clear();
        foreach (var definition in state.CustomVariables ?? [])
        {
            Register(new ConVar(definition.Name, definition.DefaultValue, type: definition.Type, flags: definition.Flags, minimum: definition.Minimum, maximum: definition.Maximum)
            {
                ReadAccess = definition.ReadAccess, WriteAccess = definition.WriteAccess,
                Persistence = definition.Persistence ?? (definition.Flags.HasFlag(ConFlags.Archive) ? ConVarPersistence.AcrossSessions : ConVarPersistence.AcrossMaps)
            });
            customVariables.Add(definition.Name);
        }
        foreach (var item in state.Variables)
            if (item.Key is "con_history_persist" or "con_history_size") continue;
            else
            if (variables.TryGetValue(item.Key, out var variable))
                variable.RestoreSnapshotValue(item.Value);
            else
            {
                Register(new ConVar(item.Key, item.Value));
                customVariables.Add(item.Key);
            }
        aliases.Clear();
        foreach (var p in state.Aliases)
            aliases.Add(p.Key, p.Value);
        bindings.Clear();
        foreach (var p in state.Bindings)
            bindings.Add(p.Key, p.Value);
        foreach (var command in restoredPending) pending.AddLast(command);
        mapIdentity = state.MapIdentity;
        waitFrames = state.WaitFrames;
    }

    private void RegisterBuiltins()
    {
        void Add(string name, string help, Action<CommandArguments> action, Func<string, IEnumerable<string>>? complete = null)
            => Register(new ConCommand(name, help, action, Complete: complete, MutatesWorld: false));
        IEnumerable<string> Names(string prefix) => variables.Values.Where(CanRead).Select(v => v.Name).Where(n => n.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).Order();
        Add("echo", "Print text.", a => Print(a.Rest()));
        Add("clear", "Clear console output.", _ => { lines.Clear(); Cleared?.Invoke(); });
        Add("toggleconsole", "Toggle the developer console.", _ => IsOpen = !IsOpen);
        Add("hideconsole", "Close the developer console.", _ => IsOpen = false);
        Add("help", "help <command or variable>", a =>
        {
            a.Require(2, 2, "help <name>");
            if (variables.TryGetValue(a[1], out var v))
                Print(Describe(v));
            else if (commands.TryGetValue(a[1], out var c))
                Print(c.Name + " - " + c.Help);
            else
                throw new ConsoleCommandException("Unknown command or variable.");
        }, p => variables.Values.Where(CanRead).Select(v => v.Name).Concat(commands.Keys).Where(n => n.StartsWith(p, StringComparison.OrdinalIgnoreCase)).Order());
        Add("find", "find <text>: search names and descriptions.", a =>
        {
            string query = a.Rest();
            foreach (var v in variables.Values.Where(v => CanRead(v) && !v.Flags.HasFlag(ConFlags.Hidden) && (v.Name + " " + v.Help).Contains(query, StringComparison.OrdinalIgnoreCase)))
                Print(Describe(v));
            foreach (var c in commands.Values.Where(c => !c.Flags.HasFlag(ConFlags.Hidden) && (c.Name + " " + c.Help).Contains(query, StringComparison.OrdinalIgnoreCase)))
                Print(c.Name + " - " + c.Help);
        });
        Add("cvarlist", "List variables (optional name filter).", a =>
        {
            foreach (var v in variables.Values.Where(v => CanRead(v) && !v.Flags.HasFlag(ConFlags.Hidden) && v.Name.Contains(a.Rest(), StringComparison.OrdinalIgnoreCase)).OrderBy(v => v.Name))
                Print(Describe(v));
        });
        Add("cmdlist", "List registered commands.", a =>
        {
            foreach (var c in commands.Values.Where(c => !c.Flags.HasFlag(ConFlags.Hidden) && c.Name.Contains(a.Rest(), StringComparison.OrdinalIgnoreCase)).OrderBy(c => c.Name))
                Print(c.Name + " - " + c.Help);
        });
        Add("findflags", "findflags <archive|cheat|readonly|hidden|notify>", a =>
        {
            a.Require(2, 2, "findflags <flag>");
            if (!Enum.TryParse<ConFlags>(a[1], true, out var flag))
                throw new ConsoleCommandException("Unknown console flag.");
            foreach (var v in variables.Values.Where(v => CanRead(v) && v.Flags.HasFlag(flag)))
                Print(Describe(v));
            foreach (var command in commands.Values.Where(c => c.Flags.HasFlag(flag)))
                Print(command.Name + " - " + command.Help);
        });
        Add("differences", "List convars differing from their defaults.", _ =>
        {
            foreach (var v in variables.Values.Where(v => CanRead(v) && !v.Flags.HasFlag(ConFlags.Hidden) && v.String != v.DefaultValue))
                Print(Describe(v));
        });
        Add("cvar_reset", "cvar_reset <name>: restore a variable's default.", a =>
        {
            a.Require(2, 2, "cvar_reset <name>");
            var v = variables[a[1]];
            Permit(a.Raw, v.AffectsSimulation);
            SetVariable(v, v.DefaultValue);
        }, Names);
        Add("set", "set <name> <value>: define or change a custom global variable.", a =>
        {
            a.Require(3, 64, "set <name> <value>");
            if (variables.TryGetValue(a[1], out var v))
            {
                Permit(a.Raw, v.AffectsSimulation);
                SetVariable(v, a.Rest(2));
            }
            else
            {
                Permit(a.Raw, true);
                Register(new ConVar(a[1], a.Rest(2)));
                customVariables.Add(a[1]);
            }
        }, Names);
        Add("toggle", "toggle <convar> [value1 value2 ...]", a =>
        {
            a.Require(2, 64, "toggle <convar> [values]");
            if (!variables.TryGetValue(a[1], out var v))
                throw new ConsoleCommandException("Unknown convar.");
            Permit(a.Raw, v.AffectsSimulation);
            RequireRead(v);
            var values = a.Count > 2 ? a.Values.Skip(2).ToArray() : ["0", "1"];
            int index = Array.IndexOf(values, v.String);
            SetVariable(v, values[(index + 1) % values.Length]);
        }, Names);
        Add("incrementvar", "incrementvar <name> <min> <max> <delta>", a =>
        {
            a.Require(5, 5, "incrementvar <name> <min> <max> <delta>");
            var v = variables[a[1]];
            Permit(a.Raw, v.AffectsSimulation);
            RequireRead(v);
            double min = Number(a[2]), max = Number(a[3]), next = v.Float + Number(a[4]);
            if (min > max)
                throw new ConsoleCommandException("Invalid incrementvar bounds.");
            SetVariable(v, (next > max ? min : next < min ? max : next).ToString("R", CultureInfo.InvariantCulture));
        }, Names);
        Add("alias", "alias [name [command string]]", a =>
        {
            if (a.Count == 1)
            {
                foreach (var p in aliases)
                    Print(p.Key + " : " + p.Value);
                return;
            }
            if (a.Count == 2)
            {
                Print(aliases.TryGetValue(a[1], out var value) ? value : "Alias not found.");
                return;
            }
            ValidateName(a[1]);
            if (commands.ContainsKey(a[1]) || variables.ContainsKey(a[1]))
                throw new ConsoleCommandException("Alias conflicts with a registered name.");
            aliases[a[1]] = a.Rest(2);
        });
        Add("unalias", "Remove an alias.", a => { a.Require(2, 2, "unalias <name>"); aliases.Remove(a[1]); });
        Add("wait", "wait [frames]: delay the remaining command buffer.", a =>
        {
            a.Require(1, 2, "wait [frames]");
            waitFrames = a.Count == 1 ? 1 : System.Math.Clamp((int) Number(a[1]), 1, 36000);
        });
        Add("exec", "exec <file.cfg> from the configuration directory.", a =>
        {
            a.Require(2, 2, "exec <file>");
            Enqueue((ReadConfig ?? throw new ConsoleCommandException("Config reader is not attached."))(a[1]), true);
        });
        Add("writecfg", "writecfg [file.cfg]: save archived convars, aliases and key bindings.", a =>
        {
            a.Require(1, 2, "writecfg [file]");
            (WriteConfig ?? throw new ConsoleCommandException("Config writer is not attached."))(a.Count == 1 ? "config.cfg" : a[1], ExportConfig());
        });
        Add("bind", "bind <key> [command string]", a =>
        {
            a.Require(2, 64, "bind <key> [command]");
            if (a.Count == 2)
                Print(bindings.TryGetValue(NormalizeKey(a[1]), out var b) ? b : "Key is not bound.");
            else
                SetBinding(a[1], a.Rest(2));
        });
        Add("unbind", "Remove a key binding.", a => { a.Require(2, 2, "unbind <key>"); KeyState(a[1], false); SetBinding(a[1], ""); });
        Add("unbindall", "Clear all key bindings.", _ => { ReleaseKeys(); foreach (string key in bindings.Keys.ToArray()) bindings[key] = ""; });
        Add("key_listboundkeys", "List nonempty key bindings.", _ => { foreach (var p in bindings.Where(p => p.Value.Length != 0)) Print(p.Key + " = " + p.Value); });
        Add("bindtoggle", "bindtoggle <key> <convar>", a => { a.Require(3, 3, "bindtoggle <key> <convar>"); SetBinding(a[1], "toggle " + a[2]); });
    }
    public static double Number(string value)
    {
        return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double n) && double.IsFinite(n)
        ? n : throw new ConsoleCommandException("Expected a finite number.");
    }
}
