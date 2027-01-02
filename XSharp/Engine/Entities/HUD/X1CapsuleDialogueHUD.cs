using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using XSharp.Engine.Entities.Objects;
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

    // $83:E8E6 and $88:A45E/D4B3/D73D select distinct programs
    // from the same directory. Keep the additional files in the X1
    // module and unavailable through the capsule path.
    private static readonly Dictionary<byte, string> FortressPrograms = new()
    {
        [0x11] = "43BB107AD55DC15A5BB449ED7CF7295B08FE379D2BE35EA4F153895DB80F6C2C",
        [0x12] = "C2743F23C97F569DBC2FE10FBECEB7B7029F770F43A9B717EEEF8E35852CA473",
        [0x13] = "692492D36398D9C659EA617D94D507DA814921219AF0A872E1D9E46261F8B538",
        [0x14] = "6D2CC028274B3F4E814302219BD049E1433D5C389D48D563FFC1492EEBB07DCA",
        [0x15] = "47AFEF9096577A8E99E3B06CC1F571AEF2428848E2A800FB901FC6AB46F8D55E",
        [0x17] = "FE65DDCD6886E6249E9960056163FEE0C22F5294E37981AF5E7980CC5EF1897F",
        [0x18] = "D89A8737F3292A16872AC8B946DCCC8B6DC036382A7E3E6DBB0384C764EAE3E7",
        [0x1C] = "F944AD7269ABAF6284534B6C0451CBB4D4F1386AF4A0A76608B73003D7DBBBF7",
        [0x1D] = "3BC322A0692CA3BD26AF002C4036CECB2F92EE2A3BD0E2AB869B756861507DB0",
    };

    public static void PrepareFortressMessages(Assembly source)
    {
        var programs = X1CapsuleDialoguePresentation.Get(Engine).Programs;
        foreach (var (id, expected) in FortressPrograms)
        {
            using var stream = source.GetManifestResourceStream($"X1FortressDialogue.{id:X2}.bin") ??
                throw new InvalidDataException("Missing X1 fortress message.");
            using var bytes = new MemoryStream();
            stream.CopyTo(bytes);
            var program = bytes.ToArray();
            var task = new X1CapsuleDialogueTextControl(program);
            if (task.Snapshot.ProgramSha256 != expected)
                throw new InvalidDataException("Unexpected X1 fortress message.");
            programs[id] = program;
        }
    }

    private static int FortressStage(byte id) => id is 0x12 or 0x13 ? 12 : 9;

    public static bool TryOpenFortressMessage(byte id, out EntityReference<X1CapsuleDialogueHUD> hud)
    {
        hud = null;
        if (!FortressPrograms.ContainsKey(id) || Engine.CurrentGame != OriginalGame.X1 || Engine.CurrentStage != FortressStage(id) ||
            !X1CapsuleDialoguePresentation.Get(Engine).Programs.ContainsKey(id) ||
            !X1CapsuleEffectSlots.TryOpenWindow(FortressStage(id), id, out hud))
            return false;
        // The actor held its previous pose throughout the countdown.
        // There is no hologram transfer blocking the first window visit.
        hud.Target.HologramTransferFrame = null;
        hud.Target.Spawn();
        return true;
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
    public override int ControllerPriority => Stage is 9 or 12 || HologramTransferFrame.HasValue ? 1 : base.ControllerPriority;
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
        if (!CanOpenMessage || (FortressPrograms.ContainsKey(id) ? Stage != FortressStage(id) : Stage is 9 or 12) ||
            !X1CapsuleDialoguePresentation.Get(Engine).Programs.ContainsKey(id))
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
        if (Stage is 9 or 12 && !InitialMessageId.HasValue ||
            !OpenMessage(InitialMessageId ?? X1CapsuleHologramData.Message(Stage))) { Kill(); return; }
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
