using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;

namespace XSharp.MegaEDX;

/// <summary>Read-only, revision-pinned research metadata shared with HunterBaseStudio.</summary>
public static class Mmx2RuntimeResearch
{
    public const string RomSha256 = "F3246755F608A1E1DC9C848B61DA3B824C7853B29B3BE40DF6FC7F2793A887ED";
    public const string Schema = "mmx2-usa-runtime-research-v1";
    private static readonly IReadOnlyList<Mmx2RuntimeSymbol> symbols = Load();

    /// <summary>
    /// These WRAM/code observations describe X2 USA only. They do not alter level import,
    /// convert native states or certify the same layout for Japan, X1 or X3.
    /// </summary>
    public static IReadOnlyList<Mmx2RuntimeSymbol> GetSymbols(string romSha256)
    {
        if (!string.Equals(romSha256, RomSha256, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Runtime research requires the documented X2 USA ROM payload SHA-256.", nameof(romSha256));
        return symbols;
    }

    private static IReadOnlyList<Mmx2RuntimeSymbol> Load()
    {
        using var stream = typeof(Mmx2RuntimeResearch).Assembly.GetManifestResourceStream("MegaEDX.Mmx2RuntimeResearch.json")
            ?? throw new InvalidOperationException("Missing embedded X2 runtime research.");
        using var document = JsonDocument.Parse(stream);
        var root = document.RootElement;
        if (root.GetProperty("schema").GetString() != Schema || root.GetProperty("rom_sha256").GetString() != RomSha256)
            throw new InvalidOperationException("Unexpected X2 research schema or ROM revision.");
        var result = new List<Mmx2RuntimeSymbol>();
        foreach (var symbol in root.GetProperty("symbols").EnumerateArray())
            result.Add(new(symbol.GetProperty("name").GetString()!,
                uint.Parse(symbol.GetProperty("address").GetString()!.Replace(":", ""), NumberStyles.HexNumber, CultureInfo.InvariantCulture),
                symbol.GetProperty("kind").GetString()!, symbol.GetProperty("bytes").GetInt32(),
                symbol.GetProperty("encoding").GetString()!, symbol.GetProperty("description").GetString()!));
        return result.AsReadOnly();
    }
}

/// <summary>SNES bus address, semantic width/encoding and evidence-bounded interpretation.</summary>
public sealed record Mmx2RuntimeSymbol(string Name, uint Address, string Kind, int Bytes, string Encoding, string Description);
