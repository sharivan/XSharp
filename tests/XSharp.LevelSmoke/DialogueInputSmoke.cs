using System.Text;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Engine.Sound;
using Keys = XSharp.Engine.Keys;

internal static class DialogueInputSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input)
    {
        int documents = engine.PrecachedDialogueCount, images = engine.PrecachedDialogueImageCount;
        engine.PauseGame(); long gameplayFrame = engine.FrameCounter; ushort gameplaySeed = engine.RNG.Value;
        var menu = engine.Stage.CreateLayout("dialogue-input"); menu.Active = true;
        var dialogue = menu.Add<Dialogue>(new { TargetName = "input_dialogue", File = "Assets/Dialogs/CapsuleExample.md", FramesPerCharacter = 0 });
        var button = menu.Add<MenuButtonHUD>(new { TargetName = "input_button", Text = "Open" });
        menu.Add<DialogueInputReceiver>(new { TargetName = "input_receiver" });
        menu.Outputs.Configure([
            new(Guid.NewGuid(), "input_button", "OnPressed", "input_dialogue", "Show", Once: true),
            new(Guid.NewGuid(), "input_dialogue", "OnOpened", "input_receiver", "Opened"),
            new(Guid.NewGuid(), "input_dialogue", "OnPageChanged", "input_receiver", "Page", Delay: .05),
            new(Guid.NewGuid(), "input_dialogue", "OnClosed", "input_receiver", "Closed")]);
        Step(Keys.NONE); Step(Keys.SHOT); Step(Keys.SHOT);
        Require(dialogue.Active && dialogue.PageIndex == 0, "Opening key also advanced the dialogue.");
        var receiver = Receiver();
        Require(receiver.Opens == 1 && receiver.OpenActivator == button.Index && receiver.Caller == dialogue.Index,
            "Button activation did not reach dialogue OnOpened.");
        Step(Keys.NONE); Step(Keys.NONE);
        Require(receiver.Pages == 1 && receiver.PageActivator == button.Index, "Delayed opening-page context changed.");
        Step(Keys.SHOT);
        Require(dialogue.PageIndex == 1 && menu.Outputs.PendingCount == 1, "Physical advance did not queue its delayed output.");
        using var saved = new MemoryStream();
        using (var writer = new BinaryWriter(saved, Encoding.UTF8, true)) engine.Serialize(writer);
        var expected = Trace(); Restore();
        Require(expected.SequenceEqual(Trace()), "Dialogue full-engine continuation diverged."); Restore();
        string movie = Path.Combine(Path.GetTempPath(), "xsharp-dialogue-input-" + Guid.NewGuid().ToString("N") + ".bk2");
        try
        {
            engine.Demo.StartRecording(movie); expected = Trace(); var recorded = engine.Demo.StopRecording();
            engine.Demo.StartPlayback(movie);
            // Restoring a level reconstructs its layouts; observe the live instance.
            menu = engine.Stage.GetMenuLayout("dialogue-input");
            var actual = Trace();
            if (!expected.SequenceEqual(actual))
            {
                int first = Enumerable.Range(0, expected.Length).First(i => expected[i] != actual[i]);
                Console.WriteLine($"BK2 rows={recorded.FrameCount}; first mismatch={first}; expected={expected[first]}; actual={actual[first]}");
                File.Copy(movie, Path.Combine(Path.GetTempPath(), "xsharp-dialogue-input-failure.bk2"), true);
                throw new InvalidOperationException("Dialogue BK2 continuation diverged.");
            }
            engine.Demo.StopPlayback();
        }
        finally { if (File.Exists(movie)) File.Delete(movie); }
        Require(documents == engine.PrecachedDialogueCount && images == engine.PrecachedDialogueImageCount, "Dialogue loaded late assets.");
        Console.WriteLine("Dialogue input: paused gameplay, independent menu input/RNG/clock and correct button/dialogue activators; 40-frame full-engine and 40-frame BK2 continuations matched; held keys did not skip; unchanged dialogue caches; eight channels output-muted.");
        return 0;

        DialogueInputReceiver Receiver() => engine.Entities.OfType<DialogueInputReceiver>().Single(e => e.TargetName == "input_receiver");
        Dialogue Current() => engine.Entities.OfType<Dialogue>().Single(e => e.TargetName == "input_dialogue");
        void Step(Keys keys)
        {
            input(engine.Demo.Mode == DemoMode.Playback ? Keys.NONE : keys); BaseEngine.RunSingleFrame();
            Require(engine.Paused && engine.FrameCounter == gameplayFrame && engine.RNG.Value == gameplaySeed,
                "Gameplay frame/RNG advanced while testing the paused dialogue.");
            for (int channel = 0; channel < 8; channel++)
                Require(engine.GetSoundChannelByIndex(channel) is NAudioSoundChannel { Muted: true, OutputVolume: 0 }, "A dialogue smoke channel became audible.");
        }
        void Restore()
        {
            saved.Position = 0;
            using var reader = new BinaryReader(saved, Encoding.UTF8, true); engine.Deserialize(reader);
            menu = engine.Stage.GetMenuLayout("dialogue-input");
        }
        string[] Trace()
        {
            var rows = new List<string>();
            for (int i = 0; i < 40; i++)
            {
                Step(i < 2 || i == 3 ? Keys.SHOT : Keys.NONE);
                var current = Current(); var sink = Receiver();
                if (i < 2) Require(current.Active && current.PageIndex == 1, "A held key skipped the second page.");
                Require(sink.Caller == current.Index, "Dialogue output caller changed.");
                rows.Add($"{engine.FrameCounter}:{engine.RNG.Value}:{menu.Frame}:{menu.Random.Value}:{current.Active}:{current.PageIndex}:" +
                    $"{current.VisibleCharacters}:{sink.Opens}:{sink.Pages}:{sink.Closes}:{sink.OpenActivator}:{sink.PageActivator}:{sink.CloseActivator}:{sink.Caller}:{menu.Outputs.PendingCount}");
            }
            var final = Receiver(); int owner = Current().Index;
            Require(!Current().Active && final.Opens == 1 && final.Pages == 2 && final.Closes == 1 &&
                final.PageActivator == owner && final.CloseActivator == owner && menu.Outputs.PendingCount == 0,
                "Dialogue final output/context contribution mismatch.");
            return rows.ToArray();
        }
    }
    private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
}

public sealed class DialogueInputReceiver : LogicalEntity
{
    public int Opens { get; private set; }
    public int Pages { get; private set; }
    public int Closes { get; private set; }
    public int OpenActivator { get; private set; }
    public int PageActivator { get; private set; }
    public int CloseActivator { get; private set; }
    public int Caller { get; private set; }
    [Input] public void Opened(EntityIOContext context) { Opens++; OpenActivator = context.Activator?.Index ?? -1; Caller = context.Caller?.Index ?? -1; }
    [Input] public void Page(EntityIOContext context) { Pages++; PageActivator = context.Activator?.Index ?? -1; Caller = context.Caller?.Index ?? -1; }
    [Input] public void Closed(EntityIOContext context) { Closes++; CloseActivator = context.Activator?.Index ?? -1; Caller = context.Caller?.Index ?? -1; }
}
