using Moq;
using Moq.Protected;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.IO;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    private const string InputDialogueText = "First.\n---\nSecond.";
    private void PrepareInputDialogue()
    {
        PrepareMenuHost();
        Mock.Get(engine).Protected().Setup<IFont>("CreateFont", ItExpr.IsAny<FontDescription>()).Returns(() => Mock.Of<IFont>());
        engine.PrecacheDialogue(text: InputDialogueText);
    }
    private static void TickDialogue(Dialogue dialogue) => typeof(Dialogue)
        .GetMethod("OnThink", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(dialogue, null);
    private static void DialoguePlayerKeys(Player player, Keys keys) => typeof(Player).GetProperty("PhysicalKeys")!.SetValue(player, keys);

    [Theory]
    [InlineData(Keys.SHOT)] [InlineData(Keys.JUMP)] [InlineData(Keys.START)]
    public void GameplayDialoguePhysicalAdvanceUsesThePlayerAsActivator(Keys key)
    {
        PrepareInputDialogue();
        var player = engine.Entities.Create<Probe>().Target;
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var dialogue = OutputEntity<Dialogue>("dialogue"); dialogue.Text = InputDialogueText; dialogue.FramesPerCharacter = 0;
        dialogue.Show();
        var sink = OutputEntity<EntityValueProbe>("sink"); var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "dialogue", "OnPageChanged", "sink", "Receive", "!activator")]); io.Bind();
        DialoguePlayerKeys(player, key); OutputFrame(1); TickDialogue(dialogue); io.Drain();
        Assert.Equal(1, dialogue.PageIndex); Assert.Same(player, sink.Received);
        Assert.Same(dialogue, sink.ReceivedContext.Caller); Assert.Equal(default, io.CurrentContext);
    }

    [Theory]
    [InlineData(false, Keys.SHOT)] [InlineData(true, Keys.SHOT)]
    [InlineData(true, Keys.JUMP)] [InlineData(true, Keys.START)]
    public void DialogueInMenuUsesItsOwnInputAndClockDuringGameplayPause(bool paused, Keys key)
    {
        PrepareInputDialogue(); Set("paused", paused); OutputFrame(900);
        var menu = engine.Stage.CreateLayout("dialogue-input"); menu.Active = true;
        var dialogue = menu.Add<Dialogue>(new { TargetName = "dialogue", Text = InputDialogueText, FramesPerCharacter = 0 });
        var sink = OutputEntity<EntityValueProbe>("sink"); menu.Attach(sink);
        menu.Advance(Keys.NONE);
        engine.WithEntityOutputs(menu.Outputs, dialogue.Show);
        menu.Outputs.Configure([new(Guid.NewGuid(), "dialogue", "OnPageChanged", "sink", "Receive", "!activator")]);
        menu.Advance(Keys.NONE); menu.Advance(key);
        Assert.Equal(1, dialogue.PageIndex); Assert.Same(dialogue, sink.Received);
        Assert.Same(dialogue, sink.ReceivedContext.Caller); Assert.Equal(900, engine.FrameCounter);
        Assert.Equal(3, menu.Frame);
    }

    [Fact]
    public void DialogueInMenuUsesThePhysicalButtonAsItsShowActivator()
    {
        PrepareInputDialogue();
        var menu = engine.Stage.CreateLayout("dialogue-button"); menu.Active = true;
        var dialogue = menu.Add<Dialogue>(new { TargetName = "dialogue", Text = InputDialogueText, FramesPerCharacter = 0 });
        var button = menu.Add<MenuButtonHUD>(new { TargetName = "button" });
        var sink = OutputEntity<EntityValueProbe>("sink"); menu.Attach(sink);
        menu.Outputs.Configure([new(Guid.NewGuid(), "button", "OnPressed", "dialogue", "Show", Once: true),
            new(Guid.NewGuid(), "dialogue", "OnOpened", "sink", "Receive", "!activator")]);
        menu.Advance(Keys.SHOT);
        Assert.True(dialogue.Active); Assert.Same(button, sink.Received);
        Assert.Same(dialogue, sink.ReceivedContext.Caller); Assert.Equal(0, dialogue.PageIndex);
        menu.Advance(Keys.SHOT); Assert.Equal(0, dialogue.PageIndex);
        menu.Advance(Keys.NONE); menu.Advance(Keys.SHOT); Assert.Equal(1, dialogue.PageIndex);
    }

    [Fact]
    public void DialogueExplicitInputsRetainTheirOwnActivatorOnShowNextAndClose()
    {
        PrepareInputDialogue();
        var dialogue = OutputEntity<Dialogue>("dialogue"); dialogue.Text = InputDialogueText; dialogue.FramesPerCharacter = 0;
        var cause = OutputEntity<XSharp.Engine.Entities.Logical.LogicalTimer>("cause");
        var sink = OutputEntity<EntityValueProbe>("sink"); var io = engine.EntityOutputs;
        io.Configure([new(Guid.NewGuid(), "dialogue", "OnOpened", "sink", "Receive", "!activator"),
            new(Guid.NewGuid(), "dialogue", "OnPageChanged", "sink", "Receive", "!activator"),
            new(Guid.NewGuid(), "dialogue", "OnClosed", "sink", "Receive", "!activator")]); io.Bind();
        var context = new EntityIOContext(dialogue, cause, cause);
        io.FireTextInput(context, "dialogue", "Show"); io.Drain(); Assert.Same(cause, sink.Received);
        TickDialogue(dialogue); io.FireTextInput(context, "dialogue", "Next"); io.Drain();
        Assert.Equal(1, dialogue.PageIndex); Assert.Same(cause, sink.Received);
        io.FireTextInput(context, "dialogue", "Close"); io.Drain(); Assert.False(dialogue.Active);
        Assert.Same(cause, sink.Received); Assert.Same(dialogue, sink.ReceivedContext.Caller);
    }

    [Fact]
    public void DialogueDoesNotPollGameplayKeysWhenItsLayoutRejectsInput()
    {
        PrepareInputDialogue();
        var player = engine.Entities.Create<Probe>().Target; Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var menu = engine.Stage.CreateLayout("dialogue-no-input"); menu.Active = true;
        var dialogue = menu.Add<Dialogue>(new { Text = InputDialogueText, FramesPerCharacter = 0 });
        menu.Advance(Keys.NONE); engine.WithEntityOutputs(menu.Outputs, dialogue.Show);
        menu.ReceivesInput = false; DialoguePlayerKeys(player, Keys.SHOT);
        menu.Advance(Keys.SHOT); Assert.Equal(0, dialogue.PageIndex); Assert.Equal(6, dialogue.VisibleCharacters);
        menu.ReceivesInput = true; menu.Advance(Keys.SHOT); Assert.Equal(0, dialogue.PageIndex);
        menu.Advance(Keys.NONE); menu.Advance(Keys.SHOT); Assert.Equal(1, dialogue.PageIndex);
    }

    [Fact]
    public void AutoOpenedMenuDialogueDoesNotConsumeItsOpeningKeyTwice()
    {
        PrepareInputDialogue();
        var menu = engine.Stage.CreateLayout("dialogue-auto"); menu.Active = true;
        var dialogue = menu.Add<Dialogue>(new { Text = InputDialogueText, FramesPerCharacter = 0, StartSilent = false });
        menu.Advance(Keys.SHOT); Assert.True(dialogue.Active); Assert.Equal(0, dialogue.PageIndex);
        menu.Advance(Keys.SHOT); Assert.Equal(0, dialogue.PageIndex);
        menu.Advance(Keys.NONE); menu.Advance(Keys.SHOT); Assert.Equal(1, dialogue.PageIndex);
    }

    [Fact]
    public void GameplayDialogueStopsWhilePausedAndResumesWithoutSkippingItsText()
    {
        PrepareInputDialogue();
        var player = engine.Entities.Create<Probe>().Target; Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var dialogue = OutputEntity<Dialogue>("dialogue"); dialogue.Text = InputDialogueText; dialogue.FramesPerCharacter = 0; dialogue.Show();
        Set("paused", true); DialoguePlayerKeys(player, Keys.SHOT); OutputFrame(1); TickDialogue(dialogue);
        Assert.Equal(0, dialogue.VisibleCharacters); Assert.Equal(0, dialogue.PageIndex);
        DialoguePlayerKeys(player, Keys.NONE); Set("paused", false); OutputFrame(2); TickDialogue(dialogue);
        Assert.Equal(6, dialogue.VisibleCharacters); Assert.Equal(0, dialogue.PageIndex);
    }

    [Fact]
    public void DialogueHeldLayoutKeysAndDelayedOutputSurviveFactoryAndStageRestore()
    {
        PrepareInputDialogue(); Set("paused", true);
        var menu = engine.Stage.CreateLayout("dialogue-restore"); menu.Active = true;
        var dialogue = menu.Add<Dialogue>(new { TargetName = "dialogue", Text = InputDialogueText, FramesPerCharacter = 0 });
        menu.Advance(Keys.NONE); engine.WithEntityOutputs(menu.Outputs, dialogue.Show);
        menu.Outputs.Configure([new(Guid.NewGuid(), "dialogue", "OnPageChanged", "page", "Receive", "!activator", 2.0 / Consts.TICKRATE),
            new(Guid.NewGuid(), "dialogue", "OnClosed", "closed", "Receive", "!activator")]);
        menu.Advance(Keys.NONE); menu.Advance(Keys.SHOT);
        Assert.Equal(1, dialogue.PageIndex); Assert.Equal(1, menu.Outputs.PendingCount);
        int id = dialogue.Index; var stage = engine.Stage.Capture(); using var bytes = new MemoryStream();
        using (var writer = new EngineBinarySerializer(bytes)) engine.Entities.Serialize(writer);
        using (var copy = new MemoryStream(bytes.ToArray()))
        using (var reader = new EngineBinarySerializer(copy)) { engine.Entities.Deserialize(reader); reader.Resolve(); }
        engine.Stage.Restore(stage); menu = engine.Stage.GetMenuLayout("dialogue-restore");
        dialogue = Assert.IsType<Dialogue>(engine.Entities[id]);
        var page = OutputEntity<EntityValueProbe>("page"); menu.Attach(page);
        var closed = OutputEntity<EntityValueProbe>("closed"); menu.Attach(closed);
        menu.Advance(Keys.SHOT); Assert.True(dialogue.Active); Assert.Null(closed.Received);
        menu.Advance(Keys.SHOT); Assert.Same(dialogue, page.Received); Assert.True(dialogue.Active);
        menu.Advance(Keys.NONE); menu.Advance(Keys.SHOT);
        Assert.False(dialogue.Active); Assert.Same(dialogue, closed.Received);
        Assert.Equal(0, menu.Outputs.PendingCount); Assert.Equal(default, menu.Outputs.CurrentContext);
    }

    public sealed class ThrowingLayoutInputProbe : XSharp.Engine.Entities.Logical.LogicalEntity
    {
        public EntityIOContext Observed { get; private set; }
        protected override void OnLayoutInput(Keys keys, Keys pressed)
        { Observed = Engine.EntityOutputs.CurrentContext; throw new InvalidOperationException("input probe"); }
    }

    [Fact]
    public void LayoutPhysicalInputOwnsItsContextAndRestoresItAfterAnException()
    {
        var probe = OutputEntity<ThrowingLayoutInputProbe>("probe");
        var outer = new EntityIOContext(null, null, null, Guid.NewGuid()); var io = engine.EntityOutputs;
        io.RunWithContext(outer, () =>
        {
            Assert.Throws<InvalidOperationException>(() => probe.ReadLayoutInput(Keys.SHOT, Keys.SHOT));
            Assert.Equal(new EntityIOContext(probe, probe, probe), probe.Observed); Assert.Equal(outer, io.CurrentContext);
        });
        Assert.Equal(default, io.CurrentContext);
    }

    private bool AdvancePausedDialogueLayout(Keys keys) => (bool)typeof(BaseEngine)
        .GetMethod("AdvancePausedLayouts", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(engine, [keys])!;

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void PausedDialogueLayoutsDoNotNeedAMenuProfileOrGameplayPlayer(bool withPlayer)
    {
        PrepareInputDialogue(); Set("paused", true); OutputFrame(900);
        typeof(BaseEngine).GetProperty("RNG")!.SetValue(engine, new RNG(11));
        if (withPlayer)
        {
            var player = engine.Entities.Create<Probe>().Target; Set("player", engine.Entities.GetReferenceTo<Player>(player));
        }
        var menu = engine.Stage.CreateLayout("profileless-dialogue"); menu.Active = true;
        var dialogue = menu.Add<Dialogue>(new { Text = InputDialogueText, StartSilent = false, FramesPerCharacter = 0 });
        Assert.Null(engine.PauseMenu); ushort seed = engine.RNG.Value;
        Assert.True(AdvancePausedDialogueLayout(Keys.NONE)); Assert.True(AdvancePausedDialogueLayout(Keys.SHOT));
        Assert.Equal(1, dialogue.PageIndex); Assert.Equal(2, menu.Frame);
        Assert.True(engine.Paused); Assert.Equal(900, engine.FrameCounter); Assert.Equal(seed, engine.RNG.Value);
    }

    [Fact]
    public void ProfilelessPauseStillRequiresANewStartEdgeToUnpause()
    {
        PrepareInputDialogue();
        var player = engine.Entities.Create<Probe>().Target; Set("player", engine.Entities.GetReferenceTo<Player>(player));
        player.PushKeys(Keys.START); Set("paused", true);
        Assert.True(AdvancePausedDialogueLayout(Keys.START)); Assert.True(engine.Paused);
        Assert.True(AdvancePausedDialogueLayout(Keys.NONE)); Assert.True(engine.Paused);
        Assert.True(AdvancePausedDialogueLayout(Keys.START)); Assert.False(engine.Paused);
        Assert.False(AdvancePausedDialogueLayout(Keys.NONE));
    }
}
