using System;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>Prepared X1 actor5C presentation. The scene host handles window,
/// portrait allocation, player facing and camera requests. Creating this effect
/// alone neither admits the capsule nor grants its armor/technique reward.</summary>
[NativeSoundGame(OriginalGame.X1)]
public sealed class X1ArmorCapsuleHologramEffect : SpriteEffect, IStageMusicEffect
{
    [Precache]
    internal new static void Precache()
    {
        X1CapsulePresentation.PrecacheHologram(Engine);
        X1CapsulePresentation.PrecacheHadoukenHologram(Engine);
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
    }

    [field: XSharp.Serialization.NamedSnapshotOnly]
    internal bool InitializeOnAllocation { get; set; }
    public override bool InitializeInCurrentUpdate => InitializeOnAllocation;
    private X1ArmorCapsuleHologramControl control;
    private EntityReference dialogueSource;
    private long initializedFrame;
    private Direction presentationDirection;
    private bool voicePlaying;
    private NativeMusicFadeControl musicFade;
    private const int VoiceChannel = 5;
    public NativeMusicFadeControl.State? MusicFadeState => musicFade?.Snapshot;
    public void AdvanceAudioFrame() => musicFade?.Advance();
    public float StageMusicGain => musicFade?.Gain ?? 1;
    public int Stage
    {
        get;
        set
        {
            if (control != null && value != field) throw new InvalidOperationException("A live hologram cannot change its stage.");
            field = value;
        }
    } = 2;
    public bool IsPortrait
    {
        get;
        set
        {
            if (control != null && value != field) throw new InvalidOperationException("A live hologram cannot change its presentation mode.");
            field = value;
        }
    }
    public X1ArmorCapsuleHologramControl.Dialogue DialogueState { get; set; }
    public Entity DialogueSource
    {
        get => dialogueSource?.Target;
        set
        {
            if (value != null && value is not IX1CapsuleDialogueSignals)
                throw new ArgumentException("The dialogue source must expose native X1 capsule signals.", nameof(value));
            dialogueSource = Engine.Entities.GetReferenceTo(value);
        }
    }
    public X1ArmorCapsuleHologramControl.State? ControlState => control?.Snapshot;
    public event Action<X1ArmorCapsuleHologramEffect, X1ArmorCapsuleHologramControl.Update> NativeRequest;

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
        SpriteSheetName = PaletteName = Stage == 3 ? X1CapsulePresentation.HadoukenHologramKey : X1CapsulePresentation.HologramKey;
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        X1ObjectSlotResources.Initialize(this);
        control = new(Stage, IsPortrait);
        // Native sprite bit40 clear means left. Its atlas is already composed
        // in that source orientation; the Arms scene alone toggles the bit.
        DefaultDirection = Direction.LEFT;
        Direction = control.MirrorSourceFacing ? Direction.RIGHT : Direction.LEFT;
        presentationDirection = Direction;
        Visible = Animating = false; Invincible = true;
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
        var step = control.Advance(DialogueSource is IX1CapsuleDialogueSignals source ? source.DialogueSignals : DialogueState);
        Visible = step.Draw;
        if (step.Draw) { SetCurrentAnimationByName("Original", step.Image); Animating = false; }
        if (step.SoundCommand is { } sound)
            voicePlaying = Engine.PlayNativeSound(OriginalGame.X1, sound, "Armor capsule hologram dialogue", GetType().FullName,
                channelIndex: VoiceChannel, loop: true);
        if (step.AudioControlCommand is 0xF5 or 0xF6)
            musicFade.Submit(step.AudioControlCommand.Value, step.AudioControlParameter ?? 0, delay: 2);
        if (step.AudioControlCommand == 0xF1) { StopVoice(); Engine.StopNativeEffectVoices(); }
        if (step.Initialize || step.DialogueMessage.HasValue || step.CreatePortrait ||
            step.AudioControlCommand.HasValue || step.RestorePlayerAndCamera)
            NativeRequest?.Invoke(this, step);
        if (step.Remove) Kill();
    }
    private void StopVoice()
    {
        if (voicePlaying) Engine.StopNativeSound(VoiceChannel, OriginalGame.X1, 0xAE);
        voicePlaying = false;
    }
    protected override void OnDeath() { StopVoice(); base.OnDeath(); }
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => Box.EMPTY_BOX;
}
