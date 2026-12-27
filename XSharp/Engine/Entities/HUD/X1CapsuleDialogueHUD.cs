using System;
using System.Linq;
using System.Runtime.InteropServices;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.HUD;

/// <summary>Prepared native X1 capsule dialogue. The enclosing capsule owns
/// camera/player locks and handles scene resource/restoration requests.</summary>
public sealed class X1CapsuleDialogueHUD : HUD, IX1CapsuleDialogueSignals
{
    [Precache]
    internal static void Precache()
    {
        X1CapsuleDialoguePresentation.Precache(Engine);
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
    }
    private X1CapsuleDialogueCanvas canvas;
    private X1CapsuleDialogueWindowControl window;
    private X1CapsuleDialogueTextControl text;
    private X1CapsuleDialogueWindowControl.Geometry? mask;
    private byte message, mouth, visible;
    private bool printing;
    private long initializedFrame;
    [field: NamedSnapshotOnly]
    internal long? HologramTransferFrame { get; set; }
    // Both $5C actors read the previous text signals before the window
    // advances them, regardless of the host's entity allocation order.
    public override int ControllerPriority => HologramTransferFrame.HasValue ? 1 : base.ControllerPriority;
    [NotSerializable] private uint[] pixels;
    [NotSerializable] private int[] row;
    public int Stage { get; set; } = 2;
    public byte? InitialMessageId { get; set; }
    public Keys? InputOverride { get; set; }
    public bool TextTaskRunsFirst { get; set; }
    public X1CapsuleDialogueWindowControl.State? WindowState => window?.Snapshot;
    public X1CapsuleDialogueTextControl.State? TextState => text?.Snapshot;
    public bool CanOpenMessage => window == null || !window.Active;
    public X1ArmorCapsuleHologramControl.Dialogue DialogueSignals => new(visible != 0, printing, mouth, text?.Active == true);
    public override bool InitializeInCurrentUpdate => true;
    public event Action<X1CapsuleDialogueHUD, X1CapsuleDialogueWindowControl.Update> NativeWindowRequest;

    public bool OpenMessage(byte id)
    {
        if (!CanOpenMessage || !X1CapsuleDialoguePresentation.Get(Engine).Programs.ContainsKey(id))
        {
            Engine.LogWarning($"Cannot open X1 capsule message{id:X2}: a window is active or the message is unavailable.", GetType().Name);
            return false;
        }
        message = id; window = new(Stage); printing = true;
        return true;
    }
    protected override void OnCreate()
    {
        base.OnCreate(); SetAnimationNames("Dialogue"); InitialAnimationName = "Dialogue";
        SpawnOnNear = Respawnable = KillOnOffscreen = false;
    }
    protected override void OnCreated()
    {
        base.OnCreated(); SpriteSheetName = X1CapsuleDialoguePresentation.Key;
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (Engine.Entities.OfType<X1CapsuleDialogueHUD>().Any(other => other != this && other.Alive && !other.MarkedToRemove))
        {
            Engine.LogWarning("A native X1 capsule dialogue HUD is already active.", GetType().Name);
            Kill(); return;
        }
        var data = X1CapsuleDialoguePresentation.Get(Engine);
        canvas = new(data.Font, data.Palette);
        DefaultDirection = Direction = Direction.RIGHT;
        Animating = false; Invincible = true;
        CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        initializedFrame = Engine.FrameCounter;
        if (!OpenMessage(InitialMessageId ?? X1CapsuleHologramData.Message(Stage))) { Kill(); return; }
        Advance();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (!Engine.Paused && Engine.FrameCounter != initializedFrame) Advance();
    }
    private void Advance()
    {
        Keys keys = InputOverride ?? Engine.Player?.PhysicalKeys ?? Keys.NONE;
        var input = new X1CapsuleDialogueTextControl.Input(
            AdvanceRequested: (keys & (Keys.ACTION_KEYS | Keys.LWS | Keys.RWS | Keys.START | Keys.SELECT)) != 0,
            StartHeld: keys.HasFlag(Keys.START), Frame: unchecked((byte)Engine.FrameCounter));
        if (TextTaskRunsFirst) AdvanceText(input);
        if (window is { Active: true })
        {
            var step = window.Advance(new(ResourceBusy: HologramTransferFrame == Engine.FrameCounter,
                TextRunning: text?.Active == true));
            if (step.RequestTextMapClear) canvas = new(X1CapsuleDialoguePresentation.Get(Engine).Font,
                X1CapsuleDialoguePresentation.Get(Engine).Palette);
            if (step.Mask is { } geometry) mask = geometry;
            if (step.BeginText) text = new(X1CapsuleDialoguePresentation.Get(Engine).Programs[message], initialMouth: mouth, initialVisible: visible);
            if (step.FinishPrinting) printing = false;
            if (step.ClearMask) mask = null;
            if (step.InitializeWindow || step.PaletteTransfer.HasValue || step.ReleaseSceneLocks || step.RestorePreviousScene)
                NativeWindowRequest?.Invoke(this, step);
            if (step.Remove) { Kill(); return; }
        }
        if (!TextTaskRunsFirst) AdvanceText(input);
        Visible = mask is { HalfHeight: > 0 };
        Offset = ((Engine.Camera.Width - 256) / 2, (Engine.Camera.Height - 224) / 2);
    }
    private void AdvanceText(X1CapsuleDialogueTextControl.Input input)
    {
        if (text is not { Active: true }) return;
        var step = text.Advance(input); canvas.Apply(step.Commands);
        mouth = text.Snapshot.Mouth; visible = text.Snapshot.Visible;
        if (step.SoundCommand is { } sound) Engine.PlayNativeSound(OriginalGame.X1, sound, "Armor capsule text", GetType().FullName);
    }
    public override void Render(IRenderTarget target)
    {
        if (!Alive || MarkedToRemove || !Visible || canvas == null) return;
        Upload(canvas, mask, SpriteSheet, ref pixels, ref row);
        base.Render(target);
    }

    internal static void Upload(X1CapsuleDialogueCanvas canvas, X1CapsuleDialogueWindowControl.Geometry? mask,
        SpriteSheet sheet, ref uint[] pixels, ref int[] row)
    {
        pixels ??= new uint[256 * 224]; row ??= new int[256];
        canvas.RenderWindow(pixels, mask);
        var texture = sheet.GetFrame(0).Texture;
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
    }
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => Box.EMPTY_BOX;
}
