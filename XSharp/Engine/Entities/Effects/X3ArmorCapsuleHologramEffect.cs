using System;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Prepared presentation for native X3 actor5C. The enclosing capsule
/// owns dialogue, action locks and camera bounds and handles NativeRequest.
/// Creating this effect alone does not acquire armor or simulate a text window.</summary>
[NativeSoundGame(OriginalGame.X3)]
public sealed class X3ArmorCapsuleHologramEffect : SpriteEffect, IStageMusicEffect
{
    [Precache]
    internal new static void Precache()
    {
        X3CapsulePalettes.Precache(Engine);
        X3CapsulePresentation.PrecacheHologram(Engine);
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
    }

    private X3ArmorCapsuleHologramControl control;
    private EntityReference<Player> owner;
    private EntityReference<ArmorCapsule> capsuleOwner;
    public ArmorCapsule CapsuleOwner { get => capsuleOwner; set => capsuleOwner = Engine.Entities.GetReferenceTo(value); }
    private EntityReference dialogueSource;
    private long initializedFrame;
    private Direction presentationDirection;
    private bool voicePlaying;
    private NativeMusicFadeControl musicFade;
    private const int VoiceChannel = 5;
    public NativeMusicFadeControl.State? MusicFadeState => musicFade?.Snapshot;
    public void AdvanceAudioFrame() => musicFade?.Advance();
    public float StageMusicGain => ThemeOccupiesMusicVoices ? 0 : musicFade?.Gain ?? 1;
    //5B has eight nonzero effect-voice pointers. The SPC keeps updating its
    //music programs but suppresses their DSP writes while these voices are owned.
    public bool ThemeOccupiesMusicVoices => voicePlaying && Engine.GetSoundChannelByIndex(VoiceChannel)?.Stream is { Playing: true } stream &&
        stream.Source?.Names.Contains("Native/X3/Common/5B") == true;
    public int Stage
    {
        get;
        set
        {
            if (control != null && value != field) throw new InvalidOperationException("A live hologram cannot change its stage.");
            field = value;
        }
    } = 1;
    public ArmorCapsuleAdmission Admission
    {
        get;
        set
        {
            if (control != null && value != field) throw new InvalidOperationException("A live hologram cannot change its admission.");
            field = value;
        }
    } = ArmorCapsuleAdmission.Available;
    public Player PlayerOwner { get => owner; set => owner = Engine.Entities.GetReferenceTo(value); }
    public X3ArmorCapsuleHologramControl.Dialogue DialogueState { get; set; }
    public Entity DialogueSource
    {
        get => dialogueSource?.Target;
        set
        {
            if (value != null && value is not IX3CapsuleDialogueSignals)
                throw new ArgumentException("The dialogue source must expose native capsule signals.", nameof(value));
            dialogueSource = Engine.Entities.GetReferenceTo(value);
        }
    }
    public X3ArmorCapsuleHologramControl.State? ControlState => control?.Snapshot;
    // $05:C869 selects queue four. Only a record ahead of the
    // spawning body can receive its first visit in the same sweep.
    protected override byte? OriginalObjectQueue => CameraEventSlotAddress != 0 ? (byte)4 : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => CameraEventSlotAddress != 0
        ? X3SubmissionOrder(CameraEventSlotAddress) : base.ObjectSubmissionIndex;
    public override bool InitializeInCurrentUpdate => CameraEventSlotAddress == 0 ||
        CapsuleOwner == null || CameraEventSlotAddress > CapsuleOwner.CameraEventSlotAddress;
    public event Action<X3ArmorCapsuleHologramEffect, X3ArmorCapsuleHologramControl.Update> NativeRequest;

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Original"); InitialAnimationName = "Original";
        SpawnOnNear = Respawnable = KillOnOffscreen = false;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }
    protected override void OnCreated()
    {
        base.OnCreated();
        SpriteSheetName = PaletteName = X3CapsulePresentation.HologramKey;
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        PaletteName = CapsuleOwner?.ScenePaletteName ?? X3CapsulePalettes.Key(0x80, 0xE4);
        control = new(Stage, Admission);
        if (PlayerOwner == null) PlayerOwner = Engine.Player;
        // $05:C842 replaces the inherited attribute. The unflipped atlas
        // faces left, and $05:C873 toggles bit 6 in stages $06 and $0A.
        DefaultDirection = Direction.LEFT;
        Direction = control.MirrorSourceFacing ? Direction.RIGHT : Direction.LEFT;
        presentationDirection = Direction;
        Visible = Animating = false; Invincible = true;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        initializedFrame = Engine.FrameCounter;
        voicePlaying = false; musicFade = new();
        Advance();
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Direction = presentationDirection;
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (!Engine.Paused && Engine.FrameCounter != initializedFrame) Advance();
    }
    private void Advance()
    {
        var step = control.Advance(DialogueSource is IX3CapsuleDialogueSignals source ? source.DialogueSignals : DialogueState);
        Visible = step.Draw;
        if (step.Draw) { SetCurrentAnimationByName("Original", step.Image); Animating = false; }
        if (step.SoundCommand is { } sound)
            voicePlaying = Engine.PlayNativeSound(OriginalGame.X3, sound, "Armor capsule hologram dialogue", GetType().FullName,
                channelIndex: VoiceChannel, loop: true);
        if (step.AudioControlCommand is 0xF5 or 0xF6)
            (musicFade ??= new()).Submit(step.AudioControlCommand.Value, step.AudioControlParameter ?? 0, delay: 2);
        if (step.AudioControlCommand == 0xF1) { StopVoice(); Engine.StopNativeEffectVoices(); }
        if (step.PaletteResource is { } resource)
        {
            if (CapsuleOwner is { } capsule) capsule.ApplyPaletteResource(resource);
            else PaletteName = X3CapsulePalettes.Key(0x80, resource);
        }
        if (step.PaletteResource == 0xA0) PlayerOwner?.RefreshEquipmentPalette();
        //High queue controls remain observable; they are not decoded SFX clips.
        if (step.Initialize || step.DialogueMessage.HasValue || step.SetContinuation.HasValue ||
            step.AudioControlCommand.HasValue || step.RestorePlayerAndCamera || step.ReleaseSceneLock)
            NativeRequest?.Invoke(this, step);
        if (step.Remove) Kill();
    }
    private void StopVoice()
    {
        if (voicePlaying) Engine.StopNativeSound(VoiceChannel, OriginalGame.X3, 0x5B);
        voicePlaying = false;
    }
    protected override void OnDeath()
    {
        StopVoice();
        base.OnDeath();
    }
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => Box.EMPTY_BOX;
}
