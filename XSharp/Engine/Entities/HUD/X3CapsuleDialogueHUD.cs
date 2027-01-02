using System;
using System.Linq;
using System.Runtime.InteropServices;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.HUD;

/// <summary>Prepared native X3 dialogue presentation. The enclosing scene owns
/// movement/camera locks and source scheduling; this HUD owns message/window life.</summary>
[NativeSoundGame(OriginalGame.X3)]
public sealed class X3CapsuleDialogueHUD : HUD, IX3CapsuleDialogueSignals
{
    [Precache]
    internal static void Precache()
    {
        X3CapsuleDialoguePresentation.Precache(Engine);
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
    }
    private X3CapsuleDialogueCanvas canvas;
    private X3CapsuleDialogueWindowControl window;
    private X3CapsuleDialogueTextControl text;
    private X3CapsuleDialogueWindowControl.Geometry? mask;
    [NamedSnapshotOnly] private X3CapsuleDialogueWindowControl.Geometry? pendingMask;
    [NamedSnapshotOnly] private X3CapsuleDialogueTextControl.Command[] pendingText;
    [NamedSnapshotOnly] private byte[] sceneProgram;
    [NamedSnapshotOnly] private bool upperWindow;
    private byte message, mouth, visible;
    private bool printing, reuse;
    private long initializedFrame;
    [NotSerializable] private uint[] pixels;
    [NotSerializable] private int[] row;
    public byte InitialMessageId { get; set; } = 0x0B;
    public bool ContinuationPending { get; set; }
    public Keys? InputOverride { get; set; }
    public bool TextTaskRunsFirst { get; set; }
    /// <summary>Set by a scene that queued object tiles before the window
    /// pass. $02:F9F5 and $02:FA0D wait until the transfer list is clear.</summary>
    [field: XSharp.Serialization.NamedSnapshotOnly]
    public bool ResourceBusy { get; set; }
    public X3CapsuleDialogueWindowControl.State? WindowState => window?.Snapshot;
    public X3CapsuleDialogueTextControl.State? TextState => text?.Snapshot;
    public bool CanOpenMessage => window == null || !window.Active;
    public X3ArmorCapsuleHologramControl.Dialogue DialogueSignals =>
        new(visible != 0, printing, mouth, text?.Active == true, ContinuationPending);
    public override bool InitializeInCurrentUpdate => true;
    // $05:C837 reads the previous $1F50 and $1F3F. $02:F9E3 runs
    // later in the small-effect pass even with a recycled entity index.
    private bool HasCapsuleSlot => CameraEventSlotAddress is >= 0x1818 and < 0x1D18;
    public override int ControllerPriority => HasCapsuleSlot
        ? 200 + (CameraEventSlotAddress - 0x1818) / 32
        // $03:AFBA also runs after its owner when the scene has no fixed slot address.
        : upperWindow ? 200 : base.ControllerPriority;

    /// <summary>Use a validated message from an optional X3 scene for
    /// the first window. Capsule message IDs remain independent.</summary>
    public void SetSceneMessage(ReadOnlySpan<byte> program) => SetSceneMessage(program, upperWindow: false);

    public void SetSceneMessage(ReadOnlySpan<byte> program, bool upperWindow)
    {
        if (Alive || Spawning)
            throw new InvalidOperationException("Set the scene message before spawning the dialogue HUD.");
        X3CapsuleDialogueTextControl.ValidateProgram(program);
        sceneProgram = program.ToArray();
        this.upperWindow = upperWindow;
    }

    public bool OpenMessage(byte id)
    {
        if (!CanOpenMessage || !X3CapsuleDialoguePresentation.Get(Engine).Programs.ContainsKey(id))
        {
            Engine.LogWarning($"Cannot open X3 capsule message{id:X2}: a window is active or the message is unavailable.", GetType().Name);
            return false;
        }
        message = id; window = new(); printing = true; upperWindow = false;
        return true;
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Dialogue"); InitialAnimationName = "Dialogue";
        SpawnOnNear = Respawnable = KillOnOffscreen = false;
    }
    protected override void OnCreated()
    {
        base.OnCreated(); SpriteSheetName = X3CapsuleDialoguePresentation.Key;
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (sceneProgram != null && Engine.GameManager?.HasSeenX3Dialogue(Engine, InitialMessageId) == true)
        {
            Kill();
            return;
        }
        if (Engine.Entities.OfType<X3CapsuleDialogueHUD>().Any(other => other != this && other.Alive && !other.MarkedToRemove))
        {
            Engine.LogWarning("A native X3 capsule dialogue HUD is already active.", GetType().Name);
            Kill(); return;
        }
        var data = X3CapsuleDialoguePresentation.Get(Engine);
        canvas = new(data.Font, data.Palette);
        mask = pendingMask = null;
        pendingText = null;
        DefaultDirection = Direction.RIGHT; Direction = Direction.RIGHT;
        Animating = false; Invincible = true;
        CheckCollisionWithSolidSprites = false; CheckTouchingEntities = false;
        initializedFrame = Engine.FrameCounter;
        if (sceneProgram != null)
        {
            window = new();
            printing = true;
        }
        else if (!OpenMessage(InitialMessageId)) { Kill(); return; }
        Advance();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (!Engine.Paused && Engine.FrameCounter != initializedFrame) Advance();
    }
    private void Advance()
    {
        // The reserved $2A slot runs after the NMI has published the
        // preceding WH0/WH1 tables, BG3 scroll and inline tile writes.
        // Latch on a logic visit so extra draws cannot consume commands.
        if (pendingMask.HasValue)
        {
            mask = pendingMask;
            pendingMask = null;
        }
        if (pendingText != null)
        {
            canvas.Apply(pendingText);
            pendingText = null;
        }
        Keys keys = InputOverride ?? Engine.Player?.PhysicalKeys ?? Keys.NONE;
        var input = new X3CapsuleDialogueTextControl.Input(
            AdvanceRequested: (keys & (Keys.ACTION_KEYS | Keys.LWS | Keys.RWS | Keys.START | Keys.SELECT)) != 0,
            // $00:E797 samples bit 4 of $09CC for the page marker.
            StartHeld: keys.HasFlag(Keys.START), Frame: Engine.Player?.X3LogicCounter ?? unchecked((byte)Engine.FrameCounter));
        if (TextTaskRunsFirst) AdvanceText(input);
        if (window is { Active: true })
        {
            var step = window.Advance(new(ResourceBusy: ResourceBusy, ReuseOpenWindow: reuse,
                ContinuationPending: ContinuationPending, TextRunning: text?.Active == true), upperWindow);
            if (step.Mask is { } geometry)
            {
                if (HasCapsuleSlot) pendingMask = geometry;
                else mask = geometry;
            }
            if (step.BeginText)
            {
                text = new(sceneProgram ?? X3CapsuleDialoguePresentation.Get(Engine).Programs[message],
                    canvas.ScrollOffset, text?.Snapshot.LastRenderedScroll ?? 0, mouth, visible);
                sceneProgram = null;
            }
            if (step.FinishPrinting)
            {
                printing = false;
                Engine.GameManager?.CompleteX3Dialogue(Engine, InitialMessageId);
            }
            if (step.ClearMask) mask = null;
            if (step.ReuseOpenWindow is { } retained) reuse = retained;
            if (step.Remove && !reuse) { Kill(); return; }
        }
        if (!TextTaskRunsFirst) AdvanceText(input);
        Visible = mask is { HalfHeight: > 0 };
        // HUD offsets are world/camera units; StageSize is the scaled render target.
        Offset = ((Engine.Camera.Width - 256) / 2, (Engine.Camera.Height - 224) / 2);
    }
    private void AdvanceText(X3CapsuleDialogueTextControl.Input input)
    {
        if (text is not { Active: true }) return;
        var step = text.Advance(input);
        if (!HasCapsuleSlot)
            canvas.Apply(step.Commands);
        else if (step.Commands.Count != 0)
            pendingText = step.Commands.ToArray();
        mouth = text.Snapshot.Mouth; visible = text.Snapshot.Visible;
        if (step.SoundCommand is { } sound)
            Engine.PlayNativeSound(OriginalGame.X3, sound, "X3 dialogue", GetType().FullName);
    }
    public override void Render(IRenderTarget target)
    {
        if (!Alive || MarkedToRemove || !Visible || canvas == null) return;
        pixels ??= new uint[256 * 224]; row ??= new int[256];
        canvas.RenderWindow(pixels, mask);
        var texture = SpriteSheet.GetFrame(0).Texture;
        var locked = texture.LockRectangle();
        try
        {
            for (int y = 0; y < 224; y++)
            {
                for (int x = 0; x < 256; x++) row[x] = unchecked((int)pixels[y * 256 + x]);
                Marshal.Copy(row, 0, IntPtr.Add(locked.DataPointer, y * locked.Pitch), 256);
            }
        }
        finally { texture.UnlockRectangle(); }
        base.Render(target);
    }
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => Box.EMPTY_BOX;
}
