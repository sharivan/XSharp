using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;

namespace XSharp.MegaEDX;

/// <summary>Ordinary X1 buster observations; addresses are verified for USA1.0 only.</summary>
public static class Mmx1BasicBusterResearch
{
    private static readonly IReadOnlyList<Mmx1BasicBusterSymbol> symbols = Load();
    public static IReadOnlyList<Mmx1BasicBusterSymbol> GetSymbols(string romSha1)
    {
        if (!string.Equals(romSha1, Mmx1SlopeResearch.UsaSha1, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Ordinary buster source addresses are verified only for X1 USA1.0.", nameof(romSha1));
        return symbols;
    }
    private static IReadOnlyList<Mmx1BasicBusterSymbol> Load()
    {
        using var stream = typeof(Mmx1BasicBusterResearch).Assembly.GetManifestResourceStream("MegaEDX.Mmx1BasicBusterResearch.json")
            ?? throw new InvalidOperationException("Missing embedded ordinary X1 buster research.");
        using var json = JsonDocument.Parse(stream);
        var root = json.RootElement;
        if (root.GetProperty("schema").GetString() != "mmx1-basic-buster-source-v1" ||
            root.GetProperty("romSha1").GetString() != Mmx1SlopeResearch.UsaSha1)
            throw new InvalidOperationException("Unreviewed ordinary X1 buster source.");
        var result = new List<Mmx1BasicBusterSymbol>();
        foreach (var row in root.GetProperty("source").EnumerateArray())
            result.Add(new(row.GetProperty("name").GetString()!,
                uint.Parse(row.GetProperty("address").GetString()!, NumberStyles.HexNumber, CultureInfo.InvariantCulture),
                row.GetProperty("kind").GetString()!, row.GetProperty("length").GetInt32(), row.GetProperty("interpretation").GetString()!));
        return result.AsReadOnly();
    }
}

public sealed record Mmx1BasicBusterSymbol(string Name, uint Address, string Kind, int Bytes, string Description);
