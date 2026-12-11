using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;

namespace XSharp.MegaEDX;

/// <summary>Revision-aware source observations independent of ROM, graphics and audio devices.</summary>
public static class Mmx1ItemDropResearch
{
    public const string Schema = "mmx1-item-drop-research-v1";
    private static readonly Dictionary<string, IReadOnlyList<Mmx1ItemDropSymbol>> variants = Load();

    public static IReadOnlyList<Mmx1ItemDropSymbol> GetSymbols(string romSha1)
    {
        if (!variants.TryGetValue(romSha1, out var symbols))
            throw new ArgumentException("Item-drop research is verified only for X1 USA1.0 and USA Rev1.", nameof(romSha1));
        return symbols;
    }

    private static Dictionary<string, IReadOnlyList<Mmx1ItemDropSymbol>> Load()
    {
        using var stream = typeof(Mmx1ItemDropResearch).Assembly.GetManifestResourceStream("MegaEDX.Mmx1ItemDropResearch.json")
            ?? throw new InvalidOperationException("Missing embedded X1 item-drop research.");
        using var json = JsonDocument.Parse(stream);
        var root = json.RootElement;
        if (root.GetProperty("schema").GetString() != Schema)
            throw new InvalidOperationException("Unsupported X1 item-drop research schema.");
        var result = new Dictionary<string, IReadOnlyList<Mmx1ItemDropSymbol>>(StringComparer.OrdinalIgnoreCase);
        foreach (var variant in root.GetProperty("variants").EnumerateArray())
        {
            string sha1 = variant.GetProperty("romSha1").GetString()!;
            if (sha1 != Mmx1SlopeResearch.UsaSha1 && sha1 != Mmx1SlopeResearch.UsaRev1Sha1)
                throw new InvalidOperationException("Unreviewed X1 item-drop research revision.");
            var symbols = new List<Mmx1ItemDropSymbol>();
            foreach (var row in variant.GetProperty("symbols").EnumerateArray())
                symbols.Add(new(row.GetProperty("name").GetString()!,
                    uint.Parse(row.GetProperty("address").GetString()!.Replace(":", ""), NumberStyles.HexNumber, CultureInfo.InvariantCulture),
                    row.GetProperty("kind").GetString()!, row.GetProperty("length").GetInt32(), row.GetProperty("description").GetString()!));
            result.Add(sha1, symbols.AsReadOnly());
        }
        if (result.Count != 2)
            throw new InvalidOperationException("Expected both reviewed X1 USA revisions.");
        return result;
    }
}

public sealed record Mmx1ItemDropSymbol(string Name, uint Address, string Kind, int Bytes, string Description);
