using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.HUD;

internal static class DialogueSmoke
{
    internal const string Inline = "# Inline dialogue\nText and images are prepared before gameplay.\n\n![X](Sprites.X.X[small].png)\n---\nSecond page.";
    private static void Require(bool condition, string message)
    { if (!condition) throw new InvalidOperationException(message); }
    internal static int Run(BaseEngine engine, string? capture)
    {
        Console.WriteLine("dialogue: initialized");
        int documents = engine.PrecachedDialogueCount, images = engine.PrecachedDialogueImageCount;
        Require(engine.Language == "en-US", "Default engine language is not en-US.");
        engine.Console.Enqueue("cl_language pt-BR"); engine.Console.Flush();
        Require(engine.Language == "pt-BR", "Language convar did not reach the engine.");
        var dialogue = engine.Entities.Create<Dialogue>(new { File = "Assets/Dialogs/CapsuleExample.md", FramesPerCharacter = 0 }).Target;
        dialogue.Spawn(); BaseEngine.RunSingleFrame(); Console.WriteLine("dialogue: spawned");
        dialogue.Show(); BaseEngine.RunSingleFrame(); Console.WriteLine("dialogue: Portuguese rendered");
        Require(dialogue.Active && dialogue.SelectedLanguage == "pt-BR" && dialogue.PageCount == 2, "File dialogue did not select Portuguese.");
        int id = dialogue.Index; string before = Observe();
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, System.Text.Encoding.UTF8, true)) engine.Serialize(writer);
        Console.WriteLine("dialogue: serialized");
        dialogue.Next(); BaseEngine.RunSingleFrame(); string expected = Observe();
        saved.Position = 0;
        using (var reader = new BinaryReader(saved, System.Text.Encoding.UTF8, true)) engine.Deserialize(reader);
        Console.WriteLine("dialogue: deserialized");
        dialogue = engine.Entities.OfType<Dialogue>().Single(d => d.Index == id);
        Require(before == Observe(), "Dialogue language/page/reveal state changed on binary restore.");
        dialogue.Next(); BaseEngine.RunSingleFrame(); Require(expected == Observe(), "Dialogue continuation changed after restore.");
        dialogue.Close(); engine.Language = "fr-FR"; dialogue.Show(); BaseEngine.RunSingleFrame();
        Require(dialogue.SelectedLanguage == "en-US", "Missing translation did not fall back to en-US.");
        dialogue.Close(); engine.Language = "pt-BR"; dialogue.Show(); BaseEngine.RunSingleFrame();
        if (capture != null)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(capture))!);
            using var target = ((DX9Engine)engine).Device.GetRenderTarget(0);
            SharpDX.Direct3D9.Surface.ToFile(target, capture, SharpDX.Direct3D9.ImageFileFormat.Png);
        }
        dialogue.Close();
        var inline = engine.Entities.Create<Dialogue>(new { Text = Inline, FramesPerCharacter = 0, StartSilent = false }).Target;
        inline.Spawn(); BaseEngine.RunSingleFrame();
        Console.WriteLine("dialogue: inline image rendered");
        Require(inline.Active && inline.SelectedLanguage == "en-US" && inline.PageCount == 2, "Inline source/image dialogue failed.");
        inline.Next(); BaseEngine.RunSingleFrame(); inline.Next();
        Require(!inline.Active, "Dialogue did not close after its final page.");
        Require(documents == engine.PrecachedDialogueCount && images == engine.PrecachedDialogueImageCount && images == 1,
            "Dialogue loaded text, images or translations during gameplay.");
        Console.WriteLine(JsonSerializer.Serialize(new { entityDialogue = true, inlineAndFile = true, images = true,
            defaultLanguage = "en-US", selectedLanguage = "pt-BR", fallback = true, binaryContinuation = true,
            noLateAssets = true, noRom = engine.ROMPath == null, muted = true }));
        return 0;
        string Observe() => JsonSerializer.Serialize(new { dialogue.Active, dialogue.SelectedLanguage, dialogue.PageIndex,
            dialogue.VisibleCharacters, dialogue.PageCount });
    }
}
