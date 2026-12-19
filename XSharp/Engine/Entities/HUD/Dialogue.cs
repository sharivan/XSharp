using System;
using System.Globalization;
using System.Linq;
using XSharp.Dialogs;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Math.Geometry;
using RectangleF = XSharp.Math.Geometry.RectangleF;

namespace XSharp.Engine.Entities.HUD;

/// <summary>Reusable entity-driven dialogue. Text and File are mutually
/// exclusive; all translations/images/glyphs must be declared during precache.</summary>
[Entity("hud_dialogue")]
[ExplicitAssetDependencies]
public sealed class Dialogue : HUD, IX1CapsuleDialogueSignals, IX2CapsuleDialogueSignals, IX3CapsuleDialogueSignals
{
    [Precache] internal static void Precache() { }
    private DialogueDocument document;
    private Keys previousKeys;
    private int revealCounter;
    private bool manualReveal;

    /// <summary>Synchronize translated text with an external scene clock.
    /// The scene owns page advancement until the dialogue closes.</summary>
    public void SetRevealProgress(int completed, int total)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(total);
        manualReveal = true;
        if (Active)
            VisibleCharacters = (int)((long)Characters * System.Math.Clamp(completed, 0, total) / total);
    }
    private Keys layoutPressed;
    private long layoutInputFrame = -1;
    private long openedFrame = -1;
    public string Text { get; set; }
    public string File { get; set; }
    public bool StartSilent { get; set; } = true;
    public int FramesPerCharacter { get; set; } = 2;
    public Box PanelBounds { get; set; }
    public bool Borderless { get; set; }
    public bool UseCameraCoordinates { get; set; }
    public int TextInsetLeft { get; set; }
    public int TextInsetRight { get; set; }
    public string SelectedLanguage { get; private set; }
    public int PageIndex { get; private set; }
    public int VisibleCharacters { get; private set; }
    public bool Active { get; private set; }
    public bool ContinuationPending { get; set; }
    X1ArmorCapsuleHologramControl.Dialogue IX1CapsuleDialogueSignals.DialogueSignals =>
        new(Active, Active, (byte)(VisibleCharacters & 1), Active && VisibleCharacters < Characters);
    X2ArmorCapsuleHologramControl.Dialogue IX2CapsuleDialogueSignals.DialogueSignals =>
        new(Active, Active, (byte)(VisibleCharacters & 1), Active && VisibleCharacters < Characters);
    X3ArmorCapsuleHologramControl.Dialogue IX3CapsuleDialogueSignals.DialogueSignals =>
        new(Active, Active, (byte)(VisibleCharacters & 1), Active && VisibleCharacters < Characters, ContinuationPending);
    public int PageCount => document?.Pages.Length ?? 0;
    [Output("OnOpened")] public event EntityEvent Opened;
    [Output("OnPageChanged")] public event EntityEvent PageChanged;
    [Output("OnClosed")] public event EntityEvent Closed;
    protected override void OnCreateResources() { }
    protected override void OnCreate()
    { base.OnCreate(); SpawnOnNear = Respawnable = KillOnOffscreen = false; }
    protected override void OnSpawn()
    { base.OnSpawn(); Visible = false; if (!StartSilent) Show(); }
    [Input("Show")]
    public void Show()
    {
        var selected = Engine.ResolvePreparedDialogue(Text, File);
        SelectedLanguage = selected.Language; document = selected.Document;
        PageIndex = VisibleCharacters = revealCounter = 0;
        Active = true;
        // An external reveal controller opens its own window after spawn.
        Visible = !manualReveal;
        previousKeys = Engine.Player?.PhysicalKeys ?? Keys.NONE;
        openedFrame = LifecycleFrame;
        layoutInputFrame = -1; layoutPressed = Keys.NONE;
        Opened?.Invoke(this); PageChanged?.Invoke(this);
    }
    private int Characters => document?.Pages[PageIndex].Blocks.Where(b => b.Kind != DialogueBlockKind.Image)
        .Sum(b => StringInfo.ParseCombiningCharacters(b.Text).Length) ?? 0;
    [Input("Next")]
    public void Next()
    {
        if (!Active) return;
        if (VisibleCharacters < Characters) { VisibleCharacters = Characters; return; }
        if (++PageIndex >= document.Pages.Length) { Close(); return; }
        VisibleCharacters = revealCounter = 0; PageChanged?.Invoke(this);
    }
    [Input("Close")]
    public void Close()
    { if (!Active) return; Active = Visible = ContinuationPending = manualReveal = false; Closed?.Invoke(this); }

    protected override void OnLayoutInput(Keys keys, Keys pressed)
    {
        base.OnLayoutInput(keys, pressed);
        layoutInputFrame = LifecycleFrame;
        layoutPressed = pressed;
    }

    protected internal override void OnLayoutClockChanged(long previousFrame, long nextFrame)
    {
        base.OnLayoutClockChanged(previousFrame, nextFrame);
        openedFrame = openedFrame == previousFrame ? nextFrame : -1;
        layoutInputFrame = -1; layoutPressed = Keys.NONE;
        previousKeys = Engine.Player?.PhysicalKeys ?? Keys.NONE;
    }

    protected override void OnThink()
    {
        base.OnThink();
        var layout = Engine.EntityLayout(this);
        if (!Active || manualReveal || (layout == null && Engine.Paused)) return;
        if (FramesPerCharacter <= 0) VisibleCharacters = Characters;
        else if (++revealCounter >= FramesPerCharacter)
        { revealCounter = 0; VisibleCharacters = System.Math.Min(Characters, VisibleCharacters + 1); }
        Keys pressed;
        if (layout != null)
        {
            // Use the owning layout's edges, not a paused/absent gameplay player.
            // The key which opened a dialogue must not also advance its first page.
            pressed = layout.ReceivesInput && layoutInputFrame == LifecycleFrame && openedFrame != LifecycleFrame
                ? layoutPressed : Keys.NONE;
            layoutPressed = Keys.NONE;
        }
        else
        {
            var keys = Engine.Player?.PhysicalKeys ?? Keys.NONE;
            pressed = keys & ~previousKeys;
            previousKeys = keys;
        }
        if ((pressed & (Keys.START | Keys.JUMP | Keys.SHOT)) != 0)
        {
            Entity activator = layout == null ? Engine.Player : this;
            Engine.EntityOutputs.RunWithContext(new(this, activator, this), Next);
        }
    }
    public override void Render(IRenderTarget target)
    {
        if (!Alive || MarkedToRemove || !Active || !Visible) return;
        // Primitive and font APIs take pixels. A panel shared with HUD
        // sprites must follow their uniform draw scale, even in wide views.
        float scale = UseCameraCoordinates ? Engine.AnimationDrawScale : 1;
        float width = (float)Engine.StageSize.X / scale, height = (float)Engine.StageSize.Y / scale;
        var box = PanelBounds.Width > 0 && PanelBounds.Height > 0 ? PanelBounds :
            new Box(width * .1, height * .55, width * .8, height * .35);
        var screenBox = new RectangleF((float)box.Left * scale, (float)box.Top * scale,
            (float)box.Width * scale, (float)box.Height * scale);
        Engine.FillRectangle(screenBox, Color.Black);
        if (!Borderless)
            Engine.DrawRectangle(screenBox, 2, Color.White);
        float left = screenBox.Left + (12 + TextInsetLeft) * scale, y = screenBox.Top + 10 * scale;
        float available = screenBox.Width - (24 + TextInsetLeft + TextInsetRight) * scale;
        var page = document.Pages[PageIndex]; int remaining = VisibleCharacters;
        foreach (var image in page.Blocks.Where(b => b.Kind == DialogueBlockKind.Image))
        {
            var texture = Engine.DialogueImage(image.Asset);
            float imageWidth = System.Math.Min(80, available / 3), imageHeight = imageWidth * texture.Height / texture.Width;
            Engine.DrawTexture(new Box(left, y, imageWidth, imageHeight), texture);
            left += imageWidth + 12; available -= imageWidth + 12;
        }
        foreach (var block in page.Blocks.Where(b => b.Kind != DialogueBlockKind.Image))
        {
            int[] characters = StringInfo.ParseCombiningCharacters(block.Text);
            int count = System.Math.Min(remaining, characters.Length); remaining -= count;
            string text = count == characters.Length ? block.Text : block.Text[..characters[count]];
            var font = Engine.DialogueFont(block.Kind == DialogueBlockKind.Heading);
            float textHeight = screenBox.Bottom - 10 * scale - y;
            // D3DXFont rejects an empty draw. A freshly opened/revealing page
            // legitimately has no visible glyphs until its first text update.
            if (text.Length == 0) break;
            if (available <= 0 || textHeight <= 0) break;
            Engine.DrawText(text, font, new RectangleF(left, y, available, textHeight),
                FontDrawFlags.Left | FontDrawFlags.Top | FontDrawFlags.WordBreak, Color.White, out var measured);
            y += System.Math.Max(18, measured.Height + 6);
        }
    }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
