using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace XSharp.Engine.Demos;

/// <summary>SNES joypad BK2 input interchange and XSharp state extensions in separate archive entries.</summary>
public static class Bk2MovieFile
{
    private const long MaximumEntryBytes = 256 * 1024 * 1024;
    private const string CanonicalLogKey = "LogKey:#Reset|Power|#P1 Up|P1 Down|P1 Left|P1 Right|P1 Select|P1 Start|P1 Y|P1 B|P1 X|P1 A|P1 L|P1 R|";
    private static readonly Dictionary<string, (Keys Key, char Mnemonic)> Buttons = new(StringComparer.Ordinal)
    {
        ["P1 Up"] = (Keys.UP, 'U'),
        ["P1 Down"] = (Keys.DOWN, 'D'),
        ["P1 Left"] = (Keys.LEFT, 'L'),
        ["P1 Right"] = (Keys.RIGHT, 'R'),
        ["P1 Select"] = (Keys.SELECT, 's'),
        ["P1 Start"] = (Keys.START, 'S'),
        ["P1 Y"] = (Keys.SHOT, 'Y'),
        ["P1 B"] = (Keys.JUMP, 'B'),
        ["P1 X"] = (Keys.WEAPON, 'X'),
        ["P1 A"] = (Keys.DASH, 'A'),
        ["P1 L"] = (Keys.LWS, 'l'),
        ["P1 R"] = (Keys.RWS, 'r')
    };

    private sealed record StateManifest(int Version, Guid EngineBuild, long InitialFrame, string StateSha256, string ConsoleSha256 = null);

    private static Dictionary<string, ZipArchiveEntry> Entries(ZipArchive archive)
    {
        var result = new Dictionary<string, ZipArchiveEntry>(StringComparer.Ordinal);
        long total = 0;
        foreach (var entry in archive.Entries)
        {
            total = checked(total + entry.Length);
            if (entry.Length > MaximumEntryBytes || total > 512 * 1024 * 1024 || archive.Entries.Count > 256)
                throw new InvalidDataException("The demo archive exceeds the supported size.");
            if (!result.TryAdd(entry.FullName, entry))
                throw new InvalidDataException($"Duplicate demo entry '{entry.FullName}'.");
        }
        return result;
    }

    private static string ReadText(ZipArchiveEntry entry)
    {
        using var reader = new StreamReader(entry.Open(), Encoding.UTF8, true);
        return reader.ReadToEnd();
    }

    // Inspect just the archive metadata when discovering recordings in a
    // shared BizHawk directory. Playback still requires an SNES joypad log.
    internal static IReadOnlyDictionary<string, string> InspectHeaders(string path)
    {
        using var archive = ZipFile.OpenRead(path);
        return ReadHeaders(Entries(archive), requireSnes: false);
    }

    private static Dictionary<string, string> ReadHeaders(Dictionary<string, ZipArchiveEntry> entries, bool requireSnes = true)
    {
        if (!entries.TryGetValue("Header.txt", out var entry))
            throw new InvalidDataException("The BK2 header is missing.");
        var headers = new Dictionary<string, string>(StringComparer.Ordinal);
        using var reader = new StringReader(ReadText(entry));
        while (reader.ReadLine() is { } line)
        {
            line = line.Trim();
            if (line.Length == 0)
                continue;
            int separator = line.IndexOf(' ');
            if (separator <= 0 || !headers.TryAdd(line[..separator], line[(separator + 1)..]))
                throw new InvalidDataException("Malformed or duplicate BK2 header.");
        }
        if (!headers.TryGetValue("Platform", out string platform) || (requireSnes && platform != "SNES"))
            throw new InvalidDataException("Only SNES joypad BK2 movies are supported.");
        return headers;
    }

    private static string[][] Schema(string logKey)
    {
        if (!logKey.StartsWith("LogKey:", StringComparison.Ordinal))
            throw new InvalidDataException("The BK2 controller log key is missing.");
        var groups = logKey[7..].Split('#', StringSplitOptions.RemoveEmptyEntries)
            .Select(group => group.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)).ToArray();
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (string name in groups.SelectMany(group => group))
        {
            if (!names.Add(name))
                throw new InvalidDataException("Duplicate BK2 controller input.");
            if (!Buttons.ContainsKey(name) && name is not ("Reset" or "Power") && !name.StartsWith("P2 ", StringComparison.Ordinal))
                throw new InvalidDataException($"Unsupported BK2 control '{name}'.");
        }
        if (groups.Length == 0 || !names.Any(Buttons.ContainsKey))
            throw new InvalidDataException("A player-one SNES joypad is required.");
        return groups;
    }

    private static (string LogKey, List<Keys> Frames) ReadInput(ZipArchiveEntry entry)
    {
        using var reader = new StreamReader(entry.Open(), Encoding.UTF8, true);
        string logKey = null;
        string[][] schema = null;
        bool inside = false;
        bool ended = false;
        var frames = new List<Keys>();
        while (reader.ReadLine() is { } line)
        {
            line = line.Trim();
            if (line.Length == 0)
                continue;
            if (line == "[Input]" && !inside && !ended)
            {
                inside = true;
                continue;
            }
            if (line == "[/Input]" && inside)
            {
                inside = false;
                ended = true;
                continue;
            }
            if (!inside)
                throw new InvalidDataException("Malformed BK2 input section.");
            if (line.StartsWith("LogKey:", StringComparison.Ordinal) && logKey == null && frames.Count == 0)
            {
                logKey = line;
                schema = Schema(line);
                continue;
            }
            schema ??= Schema(CanonicalLogKey);
            logKey ??= CanonicalLogKey;
            var fields = line.Split('|');
            if (fields.Length != schema.Length + 2 || fields[0].Length != 0 || fields[^1].Length != 0)
                throw new InvalidDataException($"Invalid BK2 input at frame {frames.Count}.");
            Keys input = Keys.NONE;
            for (int group = 0; group < schema.Length; group++)
            {
                if (fields[group + 1].Length != schema[group].Length)
                    throw new InvalidDataException($"Invalid BK2 input width at frame {frames.Count}.");
                for (int control = 0; control < schema[group].Length; control++)
                {
                    char pressed = fields[group + 1][control];
                    if (pressed is '.' or ' ')
                        continue;
                    string name = schema[group][control];
                    if (!Buttons.TryGetValue(name, out var button))
                        throw new InvalidDataException($"BK2 frame {frames.Count} presses unsupported control '{name}'.");
                    input |= button.Key;
                }
            }
            if (frames.Count == DemoMovie.MaximumFrames)
                throw new InvalidDataException("The demo exceeds the supported frame count.");
            frames.Add(input);
        }
        if (!ended)
            throw new InvalidDataException("The BK2 input section is incomplete.");
        return (logKey ?? CanonicalLogKey, frames);
    }

    public static DemoMovie Read(string path)
    {
        using var stream = File.OpenRead(path);
        return Read(stream);
    }

    private static (DemoSource Source, DemoStart Start, string Entry) ReadStartup(
        Dictionary<string, ZipArchiveEntry> entries, Dictionary<string, string> headers)
    {
        bool native = string.Equals(headers.GetValueOrDefault("Core"), "XSharp", StringComparison.OrdinalIgnoreCase);
        string[] states = ["Core.bin.zst", "Core.bin", "Core.txt", "Core"];
        string[] saves = ["SaveRam.bin.zst", "SaveRam.bin", "SaveRam"];
        var found = states.Concat(saves).Where(entries.ContainsKey).ToArray();
        if (found.Length > 1 || native && found.Length != 0)
            throw new InvalidDataException("Conflicting BK2 starting states.");
        string entry = found.SingleOrDefault();
        if (entry != null && entries[entry].Length == 0)
            throw new InvalidDataException("The BK2 starting state is missing or invalid.");

        // Older movies may omit a flag. An explicit value must agree with
        // the actual archive, including a negative flag next to a state.
        void CheckFlag(string key, bool present)
        {
            if (headers.TryGetValue(key, out var value) && (!bool.TryParse(value, out bool enabled) || enabled != present))
                throw new InvalidDataException($"Invalid or conflicting BK2 flag '{key}'.");
        }
        CheckFlag("StartsFromSavestate", states.Contains(entry));
        CheckFlag("StartsFromSaveRam", saves.Contains(entry));

        if (entries.ContainsKey("XSharp.Movie.json"))
        {
            if (!native)
                throw new InvalidDataException("XSharp movie metadata conflicts with the BK2 core.");
            return (DemoSource.XSharp, DemoStart.XSharpSnapshot, null);
        }
        if (entries.ContainsKey("XSharp.State") || entries.ContainsKey("XSharp.Console.json"))
            throw new InvalidDataException("The XSharp state has no movie metadata.");
        if (native)
            return (DemoSource.XSharp, DemoStart.InputsOnly, null);
        if (entry == null && !headers.ContainsKey("Core") && !entries.ContainsKey("BizVersion.txt"))
            return (DemoSource.Unknown, DemoStart.InputsOnly, null);
        return (DemoSource.BizHawk, entry == null ? DemoStart.PowerOn :
            states.Contains(entry) ? DemoStart.CoreState : DemoStart.SaveRam, entry);
    }

    public static DemoMovie Read(Stream stream)
    {
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read, true);
        var entries = Entries(archive);
        var headers = ReadHeaders(entries);
        var (sourceKind, start, entry) = ReadStartup(entries, headers);
        if (!entries.TryGetValue("Input Log.txt", out var input))
            throw new InvalidDataException("The BK2 input log is missing.");
        var (_, frames) = ReadInput(input);
        if (start != DemoStart.XSharpSnapshot)
        {
            return new DemoMovie(frames, headers)
            {
                Source = sourceKind,
                Start = start,
                BizHawk = entry == null ? null : BizHawkStart.TryRead(headers.GetValueOrDefault("Core"),
                    headers.GetValueOrDefault("SHA1"), entries[entry]),
                StartEntry = entry
            };
        }
        var metadata = entries["XSharp.Movie.json"];
        StateManifest manifest;
        try
        {
            manifest = JsonSerializer.Deserialize<StateManifest>(ReadText(metadata));
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException("Invalid XSharp movie metadata.", exception);
        }
        if (manifest == null || manifest.Version != 1 || manifest.InitialFrame < 0 || !entries.TryGetValue("XSharp.State", out var stateEntry))
            throw new InvalidDataException("Unsupported or incomplete XSharp demo state.");
        using var stateStream = new MemoryStream();
        using (var source = stateEntry.Open())
            source.CopyTo(stateStream);
        byte[] state = stateStream.ToArray();
        if (state.Length == 0 || Convert.ToHexString(SHA256.HashData(state)) != manifest.StateSha256)
            throw new InvalidDataException("The XSharp initial state failed its integrity check.");
        DemoConsoleCommand[] commands = [];
        if (entries.TryGetValue("XSharp.Console.json", out var commandEntry))
        {
            string json = ReadText(commandEntry);
            if (manifest.ConsoleSha256 == null || Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json))) != manifest.ConsoleSha256)
                throw new InvalidDataException("The demo console timeline failed its integrity check.");
            try
            {
                commands = JsonSerializer.Deserialize<DemoConsoleCommand[]>(json) ?? throw new JsonException();
            }
            catch (JsonException ex) { throw new InvalidDataException("Invalid demo console timeline.", ex); }
        }
        else if (manifest.ConsoleSha256 != null)
            throw new InvalidDataException("The demo console timeline is missing.");
        try
        {
            return new DemoMovie(frames, headers, state, manifest.EngineBuild, manifest.InitialFrame, commands);
        }
        catch (ArgumentException ex) { throw new InvalidDataException("Invalid demo console timeline.", ex); }
    }

    private static void WriteText(ZipArchive archive, string name, Action<TextWriter> write)
    {
        using var writer = new StreamWriter(archive.CreateEntry(name).Open(), new UTF8Encoding(false));
        write(writer);
    }

    private static void WriteInput(ZipArchive archive, DemoMovie movie, string logKey)
    {
        var schema = Schema(logKey);
        Keys represented = schema.SelectMany(group => group).Where(Buttons.ContainsKey).Aggregate(Keys.NONE, (keys, name) => keys | Buttons[name].Key);
        WriteText(archive, "Input Log.txt", writer =>
        {
            writer.WriteLine("[Input]");
            writer.WriteLine(logKey);
            for (int frame = 0; frame < movie.FrameCount; frame++)
            {
                Keys keys = movie[frame];
                if ((keys & ~represented) != 0)
                    throw new InvalidDataException("The BK2 template cannot represent every recorded input.");
                writer.Write('|');
                foreach (var group in schema)
                {
                    foreach (string name in group)
                        writer.Write(Buttons.TryGetValue(name, out var button) && (keys & button.Key) != 0 ? button.Mnemonic : '.');
                    writer.Write('|');
                }
                writer.WriteLine();
            }
            writer.WriteLine("[/Input]");
        });
    }

    public static void Write(Stream stream, DemoMovie movie)
    {
        ArgumentNullException.ThrowIfNull(movie);
        using var archive = new ZipArchive(stream, ZipArchiveMode.Create, true);
        var headers = movie.Headers.ToDictionary(pair => pair.Key, pair => pair.Value);
        headers["MovieVersion"] = "BizHawk v2.0.0";
        headers["Platform"] = "SNES";
        headers["Core"] = "XSharp";
        headers.Remove("StartsFromSavestate");
        headers.Remove("StartsFromSaveRam");
        WriteText(archive, "Header.txt", writer =>
        {
            foreach (var header in headers)
            {
                if (header.Key.Any(char.IsWhiteSpace) || header.Value.IndexOfAny(['\r', '\n']) >= 0)
                    throw new InvalidDataException("Invalid demo header value.");
                writer.WriteLine(header.Key + " " + header.Value);
            }
        });
        WriteText(archive, "BizState 1.0", _ => { });
        WriteInput(archive, movie, CanonicalLogKey);
        if (movie.HasInitialState)
        {
            if (movie.EngineBuild == null)
                throw new InvalidDataException("The XSharp state requires an engine build identifier.");
            string consoleJson = movie.ConsoleCommands.Count == 0 ? null : JsonSerializer.Serialize(movie.ConsoleCommands);
            var metadata = new StateManifest(1, movie.EngineBuild.Value, movie.InitialFrame, Convert.ToHexString(SHA256.HashData(movie.InitialState.Span)),
                consoleJson == null ? null : Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(consoleJson))));
            if (consoleJson != null)
                WriteText(archive, "XSharp.Console.json", writer => writer.Write(consoleJson));
            WriteText(archive, "XSharp.Movie.json", writer => writer.Write(JsonSerializer.Serialize(metadata)));
            using var state = archive.CreateEntry("XSharp.State").Open();
            state.Write(movie.InitialState.Span);
        }
    }

    /// <summary>Uses the original core configuration and starting state from a matching BizHawk movie.</summary>
    public static void ExportForBizHawk(Stream output, DemoMovie movie, Stream template)
    {
        if (movie.ConsoleCommands.Count != 0)
            throw new InvalidDataException("Engine console commands cannot be represented by an original BizHawk input-only movie.");
        using var source = new ZipArchive(template, ZipArchiveMode.Read, true);
        var entries = Entries(source);
        var headers = ReadHeaders(entries);
        if (ReadStartup(entries, headers).Source != DemoSource.BizHawk)
            throw new InvalidDataException("Choose an original BizHawk movie as the export template.");
        if (movie.Headers.TryGetValue("SHA1", out string hash) && !string.Equals(headers.GetValueOrDefault("SHA1"), hash, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("The BizHawk template uses a different ROM hash.");
        if (!entries.TryGetValue("Input Log.txt", out var input))
            throw new InvalidDataException("The BizHawk template has no controller log.");
        var (logKey, _) = ReadInput(input);
        using var destination = new ZipArchive(output, ZipArchiveMode.Create, true);
        foreach (var entry in entries.Values)
        {
            if (entry.FullName == "Input Log.txt" || entry.FullName.StartsWith("XSharp.", StringComparison.Ordinal))
                continue;
            using var from = entry.Open();
            using var to = destination.CreateEntry(entry.FullName).Open();
            from.CopyTo(to);
        }
        WriteInput(destination, movie, logKey);
    }

    /// <summary>Atomically replaces the destination after a complete archive has been written.</summary>
    public static void Save(string path, DemoMovie movie)
    {
        WriteAtomically(path, output => Write(output, movie));
    }

    public static void ExportForBizHawk(string path, DemoMovie movie, string templatePath)
    {
        using var template = File.OpenRead(templatePath);
        WriteAtomically(path, output => ExportForBizHawk(output, movie, template));
    }

    private static void WriteAtomically(string path, Action<Stream> write)
    {
        string fullPath = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
        string temporary = fullPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var stream = File.Create(temporary))
                write(stream);
            // Unix rename ignores the advisory lock taken by FileShare.None.
            // Keep a shared handle until replacement so another recorder's
            // exclusive open fails in either order. Windows checks on move.
            using var current = !OperatingSystem.IsWindows() && File.Exists(fullPath)
                ? File.OpenHandle(fullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)
                : null;
            File.Move(temporary, fullPath, true);
        }
        finally
        {
            if (File.Exists(temporary))
                File.Delete(temporary);
        }
    }
}
