using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Levels;

namespace XSharp.Engine.IO;

/// <summary>Declarative level audio. Paths are relative to the host's sound asset root, never arbitrary files.</summary>
internal sealed record LevelSoundDefinition(string Name, string File, double StopTime, double LoopTime)
{
    private byte? NativeCommand { get; init; }

    // An editor replacement must win over stale metadata. Only the original
    // source file can be resolved through the installed game's audio manifest.
    internal byte? NativeMusicCommand(OriginalGame game)
    {
        if (NativeCommand is not byte id)
            return null;
        string key = game.ToString();
        string folder = Path.Combine("Native", key, "Music");
        string legacy = Path.Combine(folder, $"{key}-music-{id:X2}.flac");
        if (string.Equals(File, legacy, StringComparison.OrdinalIgnoreCase))
            return id;
        string named = Path.Combine(folder, NativeStageMusic.Stem(key, id) + ".flac");
        return string.Equals(File, named, StringComparison.OrdinalIgnoreCase) ? id : null;
    }

    internal static LevelSoundDefinition Read(JsonElement value)
    {
        string file = value.GetProperty("file").GetString();
        if (string.IsNullOrWhiteSpace(file) || Path.IsPathRooted(file) || file.Contains(':')
            || Array.Exists(file.Replace('\\', '/').Split('/'), UnsafePart))
            throw new InvalidDataException("Level audio must use a relative sound-asset path.");
        string ext = Path.GetExtension(file).ToLowerInvariant();
        if (ext is not (".wav" or ".flac" or ".mp3"))
            throw new InvalidDataException("Unsupported level sound format.");
        string normalized = file.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
        string name = value.TryGetProperty("name", out var label) ? label.GetString()
            : "$level.audio." + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(normalized)));
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidDataException("Level audio needs a nonempty name.");
        double stop = value.TryGetProperty("stopTime", out var stopValue) ? stopValue.GetDouble() : -1;
        double loop = value.TryGetProperty("loopTime", out var loopValue) ? loopValue.GetDouble() : -1;
        if (!double.IsFinite(stop) || !double.IsFinite(loop) || stop < -1 || loop < -1 || stop == 0
            || stop > 0 && loop >= stop)
            throw new InvalidDataException("Invalid level audio stop/loop range.");
        var sound = new LevelSoundDefinition(name, normalized, stop, loop);
        if (!value.TryGetProperty("nativeCommand", out var command))
            return sound;
        if (command.ValueKind != JsonValueKind.Number || !command.TryGetByte(out byte id))
            throw new InvalidDataException("Expected an 8-bit music command.");
        return sound with { NativeCommand = id };
    }
    internal void Precache(BaseEngine engine)
    {
        engine.PrecacheSound(Name, File, out _);
    }

    internal void PlayMusic(BaseEngine engine)
    {
        engine.PlayOST(Name, StopTime, LoopTime);
    }

    private static bool UnsafePart(string part)
    {
        if (part is ".." or "." or "" || part.EndsWith('.') || part.EndsWith(' ')
            || part.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            return true;
        string stem = part.Split('.')[0].ToUpperInvariant();
        return stem is "CON" or "PRN" or "AUX" or "NUL" || stem.Length == 4
            && (stem.StartsWith("COM", StringComparison.Ordinal) || stem.StartsWith("LPT", StringComparison.Ordinal)) && stem[3] is >= '0' and <= '9';
    }
}
