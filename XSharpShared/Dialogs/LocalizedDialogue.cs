using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace XSharp.Dialogs;

/// <summary>One source per dialogue. Optional :::language culture-name sections
/// support the same localization rules for inline text and packaged files.</summary>
public sealed class LocalizedDialogue
{
    public const string DefaultLanguage = "en-US";
    private readonly Dictionary<string, DialogueDocument> translations = new(StringComparer.OrdinalIgnoreCase);
    public IReadOnlyDictionary<string, DialogueDocument> Translations => translations;
    public static string NormalizeLanguage(string language)
    {
        if (string.IsNullOrWhiteSpace(language)) return DefaultLanguage;
        var culture = CultureInfo.GetCultureInfo(language.Trim());
        if (culture.Name.Length == 0) return DefaultLanguage;
        return culture.Name;
    }
    public static LocalizedDialogue Parse(string source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source.Length > 262144) throw new InvalidDataException("Dialogue source is too large.");
        var result = new LocalizedDialogue(); var text = new StringBuilder();
        string language = DefaultLanguage; bool section = false;
        void Add()
        {
            if (!result.translations.TryAdd(language, DialogueDocument.Parse(text.ToString())))
                throw new InvalidDataException("Duplicate dialogue language: " + language);
            text.Clear();
        }
        foreach (string line in source.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
        {
            if (line.StartsWith(":::language ", StringComparison.Ordinal))
            {
                if (section || text.ToString().Trim().Length != 0) Add();
                language = NormalizeLanguage(line[12..]); section = true;
            }
            else text.AppendLine(line);
        }
        Add();
        if (!result.translations.ContainsKey(DefaultLanguage))
            throw new InvalidDataException("Dialogue requires an en-US fallback translation.");
        return result;
    }
    public (string Language, DialogueDocument Document) Resolve(string language)
    {
        language = NormalizeLanguage(language);
        if (translations.TryGetValue(language, out var exact)) return (language, exact);
        var parent = CultureInfo.GetCultureInfo(language).Parent;
        while (parent.Name.Length != 0)
        {
            if (translations.TryGetValue(parent.Name, out var neutral)) return (parent.Name, neutral);
            parent = parent.Parent;
        }
        if (translations.TryGetValue(DefaultLanguage, out var fallback)) return (DefaultLanguage, fallback);
        throw new InvalidDataException("Dialogue has neither the requested language nor an en-US fallback.");
    }
}
