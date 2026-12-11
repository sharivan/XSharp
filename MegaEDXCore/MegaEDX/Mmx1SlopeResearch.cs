using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;

namespace XSharp.MegaEDX;

/// <summary>Read-only X1 USA1.0/Rev1 slope observations; no ROM, renderer or emulator dependency.</summary>
public static class Mmx1SlopeResearch
{
    public const string UsaSha1 = "449A00631208FBCC8D58209E66D0D488674B7FB1";
    public const string UsaRev1Sha1 = "C65216760BA99178100A10D98457CF11496C2097";
    public const string Schema = "mmx1-slope-contact-research-v1";
    private static readonly IReadOnlyList<Mmx1SlopeResearchSymbol> symbols = Load();

    public static IReadOnlyList<Mmx1SlopeResearchSymbol> GetSymbols(string romSha1)
    {
        if (!string.Equals(romSha1, UsaSha1, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(romSha1, UsaRev1Sha1, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Slope research is verified only for X1 USA1.0 and USA Rev1 payload SHA1.", nameof(romSha1));
        return symbols;
    }

    private static IReadOnlyList<Mmx1SlopeResearchSymbol> Load()
    {
        using var stream = typeof(Mmx1SlopeResearch).Assembly.GetManifestResourceStream("MegaEDX.Mmx1SlopeResearch.json")
            ?? throw new InvalidOperationException("Missing embedded X1 slope research.");
        using var json = JsonDocument.Parse(stream);
        var root = json.RootElement;
        if (root.GetProperty("schema").GetString() != Schema ||
            root.GetProperty("romSha1").GetString() != UsaSha1 ||
            root.GetProperty("secondRevisionSha1").GetString() != UsaRev1Sha1 ||
            !root.GetProperty("retainedSpansEqualAcrossRevisions").GetBoolean())
            throw new InvalidOperationException("Unverified X1 slope research schema/revisions.");
        var result = new List<Mmx1SlopeResearchSymbol>();
        foreach (var row in root.GetProperty("symbols").EnumerateArray())
            result.Add(new(row.GetProperty("name").GetString()!,
                uint.Parse(row.GetProperty("address").GetString()!.Replace(":", ""), NumberStyles.HexNumber, CultureInfo.InvariantCulture),
                row.GetProperty("kind").GetString()!, row.GetProperty("bytes").GetInt32(), row.GetProperty("description").GetString()!));
        return result.AsReadOnly();
    }
}

public sealed record Mmx1SlopeResearchSymbol(string Name, uint Address, string Kind, int Bytes, string Description);
