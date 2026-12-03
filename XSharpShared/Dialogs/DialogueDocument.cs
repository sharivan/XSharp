using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using XSharp.Assets;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Dialogs;

public enum DialogueBlockKind { Text, Heading, Image }
[Serializable]
public sealed record DialogueBlock(DialogueBlockKind Kind, string Text, string Asset = null);
[Serializable]
public sealed record DialoguePage(DialogueBlock[] Blocks);

/// <summary>Portable Markdown subset: paragraphs, # headings, ![caption](asset)
/// image lines and --- page separators. No renderer, audio or scripting host.</summary>
[Serializable]
public sealed record DialogueDocument(DialoguePage[] Pages)
{
    private static readonly Regex Image = new(@"^!\[(?<caption>[^\]]*)\]\((?<asset>[^)]+)\)$", RegexOptions.CultureInvariant);
    public static DialogueDocument Parse(string source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source.Length > 262144 || source.Contains('\0')) throw new InvalidDataException("Invalid dialogue source length or content.");
        var pages = new List<DialoguePage>(); var blocks = new List<DialogueBlock>();
        var paragraph = new List<string>();
        void Flush()
        {
            if (paragraph.Count == 0) return;
            blocks.Add(new(DialogueBlockKind.Text, string.Join("\n", paragraph))); paragraph.Clear();
        }
        foreach (string raw in source.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
        {
            string line = raw.Trim();
            if (line == "---") { Flush(); pages.Add(new(blocks.ToArray())); blocks.Clear(); continue; }
            if (line.Length == 0) { Flush(); continue; }
            if (line.StartsWith('#'))
            { Flush(); blocks.Add(new(DialogueBlockKind.Heading, line.TrimStart('#', ' '))); continue; }
            var image = Image.Match(line);
            if (image.Success)
            {
                Flush(); string asset = AssemblyAssetPackage.Normalize(image.Groups["asset"].Value.Trim());
                blocks.Add(new(DialogueBlockKind.Image, image.Groups["caption"].Value, asset)); continue;
            }
            paragraph.Add(raw.TrimEnd());
        }
        Flush(); pages.Add(new(blocks.ToArray()));
        if (pages.Count > 256) throw new InvalidDataException("Dialogue has too many pages.");
        return new(pages.ToArray());
    }
}
