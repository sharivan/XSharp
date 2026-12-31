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

/// <summary>X2 scene-pool actor2A at02:E50F. The ordinary capsule subset shares
/// X3's native text/window arithmetic; it supplies its own programs, font/palette
/// and original-game sound binding. There is no X3 continuation/refusal program.</summary>
[NativeSoundGame(OriginalGame.X2)]
public sealed class X2CapsuleDialogueHUD : HUD, IX2CapsuleDialogueSignals
{
    [Precache]
    internal static void Precache()
    { X2CapsuleDialoguePresentation.Precache(Engine); Engine.PrecacheNativeSoundContext(OriginalGame.X2); }
    private X3CapsuleDialogueCanvas canvas;
    private X3CapsuleDialogueWindowControl window;
    private X3CapsuleDialogueTextControl text;
    private X3CapsuleDialogueWindowControl.Geometry? mask;
    private byte mouth, visible;
    private bool printing;
    private long initializedFrame;
    private ushort sceneSlot;

    // $00:CF2F visits the scene pool after actors. A recycled low entity
    // index must not let a speaker consume $1F3F one visit too early.
    public override int ControllerPriority => sceneSlot == 0 ? base.ControllerPriority : 200 + (sceneSlot - 0x1818) / 32;
    [NotSerializable] private uint[] pixels;
    [NotSerializable] private int[] row;
    public static bool HasPreparedMessage(BaseEngine engine, byte id) =>
        X2CapsuleDialoguePresentation.HasProgram(engine, id);
    // $02:E7B4 uses the same scene pool for the hub and three fortress
    // defeat messages. The request does not preempt an active window.
    public static EntityReference<X2CapsuleDialogueHUD> RequestFortressMessage(BaseEngine engine, byte message)
    {
        if (!X2CapsuleDialoguePresentation.IsHunterMessage(message) && message is not (0x14 or >= 0x30 and <= 0x3A))
            throw new ArgumentOutOfRangeException(nameof(message));
        if (!X2CapsuleDialogueHUD.HasPreparedMessage(engine, message)) return null;
        // The text task and its previous palette are global. Retain a
        // live window when the caller would otherwise poll its busy bit.
        foreach (var active in engine.Entities.OfType<X2CapsuleDialogueHUD>())
            if (!active.MarkedToRemove && (active.Alive || active.Spawning))
                return engine.Entities.GetReferenceTo(active);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40);
        if (!pool.Pool.HasFree || !engine.Entities.TryCreate<X2CapsuleDialogueHUD>(out var hud,
            new { InitialMessageId = message, Layer = 0 })) return null;
        if (!pool.TryReserveUntilDeath(hud.Target, out var slot))
            throw new InvalidOperationException("The checked X2 dialogue slot became unavailable.");
        // In the unlimited pool a successful reservation has no address.
        // Give it the first scene priority. Zero still denotes a capsule
        // HUD outside this pool, including in existing binary saves.
        hud.Target.sceneSlot = slot.Address == 0 ? (ushort)0x1818 : slot.Address;
        hud.Target.Spawn();
        return hud;
    }

    // $02:E642 clears the busy bit one visit before freeing the slot.
    public static bool FortressMessageOpen(EntityReference<X2CapsuleDialogueHUD> reference) =>
        reference?.Target is { MarkedToRemove: false } hud &&
        (hud.Spawning || hud.Alive && hud.DialogueSignals.Printing);

    public byte InitialMessageId { get; set; } = 0x0B;
    public Keys? InputOverride { get; set; }
    public bool TextTaskRunsFirst { get; set; }
    public X3CapsuleDialogueWindowControl.State? WindowState => window?.Snapshot;
    public X3CapsuleDialogueTextControl.State? TextState => text?.Snapshot;
    public X2ArmorCapsuleHologramControl.Dialogue DialogueSignals => new(visible != 0, printing, mouth, text?.Active == true);
    public override bool InitializeInCurrentUpdate => true;
    protected override void OnCreate()
    {
        base.OnCreate(); SetAnimationNames("Dialogue"); InitialAnimationName = "Dialogue";
        SpawnOnNear = Respawnable = KillOnOffscreen = false;
    }
    protected override void OnCreated() { base.OnCreated(); SpriteSheetName = X2CapsuleDialoguePresentation.Key; }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (Engine.Entities.OfType<X2CapsuleDialogueHUD>().Any(other => other != this && other.Alive && !other.MarkedToRemove))
        { Engine.LogWarning("A native X2 capsule dialogue is already active.", GetType().Name); Kill(); return; }
        var data = X2CapsuleDialoguePresentation.Get(Engine);
        if (!data.Programs.ContainsKey(InitialMessageId)) throw new InvalidOperationException("Unknown prepared X2 capsule message.");
        canvas = new(data.Font, data.Palette); window = new(); text = null; mouth = visible = 0; printing = true;
        DefaultDirection = Direction = Direction.RIGHT; Animating = false; Invincible = true;
        CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        // In the hub $02:E7B4 registers the slot before the small pass.
        // The font request runs on the next visit and $02:E642 waits
        // for the palette service. The first opening step is four visits
        // after registration. The other speakers start in the late pass.
        initializedFrame = Engine.FrameCounter;
        if (InitialMessageId == 0x30) initializedFrame++;
        else Advance();
    }
    protected override void OnThink()
    { base.OnThink(); if (!Engine.Paused && Engine.FrameCounter > initializedFrame) Advance(); }
    private void Advance()
    {
        var keys = InputOverride ?? Engine.Player?.PhysicalKeys ?? Keys.NONE;
        var input = new X3CapsuleDialogueTextControl.Input(
            AdvanceRequested: (keys & (Keys.ACTION_KEYS | Keys.LWS | Keys.RWS | Keys.START | Keys.SELECT)) != 0,
            StartHeld: keys.HasFlag(Keys.START), Frame: unchecked((byte)Engine.FrameCounter));
        if (TextTaskRunsFirst) AdvanceText(input);
        var step = window.Advance(new(TextRunning: text?.Active == true));
        if (step.Mask is { } geometry) mask = geometry;
        if (step.BeginText) text = new(X2CapsuleDialoguePresentation.Get(Engine).Programs[InitialMessageId], canvas.ScrollOffset);
        if (step.FinishPrinting) printing = false;
        if (step.ClearMask) mask = null;
        if (step.Remove) { Kill(); return; }
        if (!TextTaskRunsFirst) AdvanceText(input);
        Visible = mask is { HalfHeight: > 0 };
        Offset = ((Engine.Camera.Width - 256) / 2, (Engine.Camera.Height - 224) / 2);
    }
    private void AdvanceText(X3CapsuleDialogueTextControl.Input input)
    {
        if (text is not { Active: true }) return;
        var step = text.Advance(input); canvas.Apply(step.Commands);
        mouth = text.Snapshot.Mouth; visible = text.Snapshot.Visible;
        if (step.SoundCommand is { } sound) Engine.PlayNativeSound(OriginalGame.X2, sound,
            X2CapsuleDialoguePresentation.IsHunterMessage(InitialMessageId) ? "Hunter dialogue" :
            InitialMessageId is 0x14 or >= 0x30 and <= 0x3A ? "Fortress dialogue" : "Armor capsule text", GetType().FullName);
    }
    public override void Render(IRenderTarget target)
    {
        if (!Alive || MarkedToRemove || !Visible || canvas == null) return;
        pixels ??= new uint[256 * 224];
        row ??= new int[256];
        canvas.RenderX2Window(pixels, mask);
        var texture = SpriteSheet.GetFrame(0).Texture; var locked = texture.LockRectangle();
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
