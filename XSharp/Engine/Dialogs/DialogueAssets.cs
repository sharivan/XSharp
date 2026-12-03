using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using XSharp.Assets;
using XSharp.Dialogs;
using XSharp.Graphics;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private readonly Dictionary<string, LocalizedDialogue> preparedDialogues = new(StringComparer.Ordinal);
    private readonly Dictionary<string, byte[]> levelDialogueAssets = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, ITexture> dialogueImages = new(StringComparer.OrdinalIgnoreCase);
    private IFont dialogueFont, dialogueHeadingFont;
    private string language = LocalizedDialogue.DefaultLanguage;
    public string Language { get => language; set => language = LocalizedDialogue.NormalizeLanguage(value); }
    public int PrecachedDialogueCount => preparedDialogues.Count;
    public int PrecachedDialogueImageCount => dialogueImages.Count;

    private static string DialoguePath(string path)
    {
        if (path.StartsWith("Assets/", StringComparison.OrdinalIgnoreCase)) path = path[7..];
        return AssemblyAssetPackage.Normalize(path);
    }
    private static string DialogueKey(string text, string file)
    {
        if (!string.IsNullOrWhiteSpace(text) == !string.IsNullOrWhiteSpace(file))
            throw new ArgumentException("A dialogue needs exactly one inline text or file path.");
        return !string.IsNullOrWhiteSpace(file) ? "file:" + DialoguePath(file).ToUpperInvariant() :
            "text:" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }
    private Stream OpenDialogueAsset(string path)
    {
        path = DialoguePath(path);
        if (levelDialogueAssets.TryGetValue(path, out var bytes)) return new MemoryStream(bytes, writable: false);
        if (AssetExistsForPrecache(path)) return OpenAssetForPrecache(path);
        return File.OpenRead(Path.Combine("Assets", path.Replace('/', Path.DirectorySeparatorChar)));
    }
    internal void RegisterLevelDialogueAssets(IReadOnlyDictionary<string, string> sources, IReadOnlyDictionary<string, byte[]> images)
    {
        RequireAssetPrecache("Level dialogue assets");
        foreach (var image in images) levelDialogueAssets[DialoguePath(image.Key)] = image.Value;
        foreach (var source in sources) levelDialogueAssets[DialoguePath(source.Key)] = Encoding.UTF8.GetBytes(source.Value);
        foreach (var source in sources) PrecacheDialogue(null, source.Key);
    }
    /// <summary>Prepare every translation, glyph and referenced image during
    /// loading. Opening, advancing and translating a dialogue never reads files.</summary>
    public void PrecacheDialogue(string text = null, string file = null)
    {
        RequireAssetPrecache(file ?? "Inline dialogue");
        string key = DialogueKey(text, file);
        if (preparedDialogues.ContainsKey(key)) return;
        if (!string.IsNullOrWhiteSpace(file))
        {
            using var stream = OpenDialogueAsset(file);
            if (stream.CanSeek && stream.Length > 262144) throw new InvalidDataException("Dialogue source is too large.");
            using var reader = new StreamReader(stream, new UTF8Encoding(false, true), true);
            text = reader.ReadToEnd();
        }
        var definition = LocalizedDialogue.Parse(text);
        PrepareDialogueResources(definition);
        preparedDialogues.Add(key, definition);
    }
    internal (string Language, DialogueDocument Document) ResolvePreparedDialogue(string text, string file)
    {
        string key = DialogueKey(text, file);
        return preparedDialogues.TryGetValue(key, out var ready) ? ready.Resolve(Language) :
            throw new InvalidOperationException("Dialogue was not precached: " + (file ?? "inline source"));
    }
    private void PrepareDialogueResources(LocalizedDialogue definition)
    {
        if (dialogueFont == null)
        {
            var font = new FontDescription { Height = (int)System.Math.Clamp((double)StageSize.Y / 24, 14, 48), FaceName = "Arial", CharacterSet = FontCharacterSet.Default,
                Weight = FontWeight.Normal, Quality = FontQuality.Antialiased, OutputPrecision = FontPrecision.TrueType };
            dialogueFont = CreateFont(font); font.Weight = FontWeight.Bold; dialogueHeadingFont = CreateFont(font);
        }
        foreach (var block in definition.Translations.Values.SelectMany(d => d.Pages).SelectMany(p => p.Blocks))
        {
            if (block.Text.Length != 0)
                (block.Kind == DialogueBlockKind.Heading ? dialogueHeadingFont : dialogueFont).PreloadText(block.Text);
            if (block.Asset != null && !dialogueImages.ContainsKey(DialoguePath(block.Asset)))
            {
                using var stream = OpenDialogueAsset(block.Asset);
                dialogueImages.Add(DialoguePath(block.Asset), CreateImageTextureFromStream(stream, systemMemory: false));
            }
        }
    }
    internal IFont DialogueFont(bool heading) => heading ? dialogueHeadingFont : dialogueFont;
    internal ITexture DialogueImage(string path) => dialogueImages.TryGetValue(DialoguePath(path), out var texture) ? texture :
        throw new InvalidOperationException("Dialogue image was not precached: " + path);
    private void DisposeDialogueResources()
    {
        DisposeResource(dialogueFont); DisposeResource(dialogueHeadingFont); dialogueFont = dialogueHeadingFont = null;
        foreach (var image in dialogueImages.Values) DisposeResource(image);
        dialogueImages.Clear();
    }
    private void ResetDialogueAssets()
    { DisposeDialogueResources(); preparedDialogues.Clear(); levelDialogueAssets.Clear(); }
    private void RecreateDialogueResources()
    { foreach (var definition in preparedDialogues.Values) PrepareDialogueResources(definition); }
}
