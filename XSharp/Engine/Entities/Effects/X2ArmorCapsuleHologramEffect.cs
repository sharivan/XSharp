using System;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>X2 world Light. The enclosing scene handles text/portrait allocation,
/// player facing and saved-camera restoration; this effect never awards a part.</summary>
[NativeSoundGame(OriginalGame.X2)]
public sealed class X2ArmorCapsuleHologramEffect : SpriteEffect, IStageMusicEffect
{
    [Precache]
    internal new static void Precache()
    { X2CapsulePresentation.PrecacheHologram(Engine); Engine.PrecacheNativeSoundContext(OriginalGame.X2); }
    private X2ArmorCapsuleHologramControl control;
    private EntityReference dialogueSource;
    private long initializedFrame;
    private Direction presentationDirection;
    private bool voicePlaying;
    private NativeMusicFadeControl musicFade;
    private const int VoiceChannel = 5;
    public int Stage
    {
        get;
        set
        {
            if (control != null && value != field) throw new InvalidOperationException("A live X2 hologram cannot change its stage.");
            field = value;
        }
    } = 1;
    public Entity DialogueSource
    {
        get => dialogueSource?.Target;
        set
        {
            if (value != null && value is not IX2CapsuleDialogueSignals) throw new ArgumentException("Expected native X2 dialogue signals.", nameof(value));
            dialogueSource = Engine.Entities.GetReferenceTo(value);
        }
    }
    public X2ArmorCapsuleHologramControl.Dialogue DialogueState { get; set; }
    public X2ArmorCapsuleHologramControl.State? ControlState => control?.Snapshot;
    public NativeMusicFadeControl.State? MusicFadeState => musicFade?.Snapshot;
    public bool ThemeOccupiesMusicVoices => voicePlaying && Engine.GetSoundChannelByIndex(VoiceChannel)?.Stream is { Playing: true } stream &&
        stream.Source?.Names.Contains("Native/X2/Common/5B") == true;
    public float StageMusicGain => ThemeOccupiesMusicVoices ? 0 : musicFade?.Gain ?? 1;
    public void AdvanceAudioFrame() => musicFade?.Advance();
    public override bool InitializeInCurrentUpdate => true;
    public event Action<X2ArmorCapsuleHologramEffect, X2ArmorCapsuleHologramControl.Update> NativeRequest;
    protected override void OnCreate()
    {
        base.OnCreate(); SetAnimationNames("Original"); InitialAnimationName = "Original";
        SpawnOnNear = Respawnable = KillOnOffscreen = false;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
    }
    protected override void OnCreated() { base.OnCreated(); SpriteSheetName = PaletteName = X2CapsulePresentation.HologramKey; }
    protected override void OnSpawn()
    {
        base.OnSpawn(); control = new(Stage); DefaultDirection = Direction.LEFT;
        //29:B3EC toggles native bit40 for the Helmet and Shoryuken scenes.
        Direction = control.MirrorSourceFacing ? Direction.RIGHT : Direction.LEFT;
        presentationDirection = Direction; Visible = Animating = false; Invincible = true;
        initializedFrame = Engine.FrameCounter; voicePlaying = false; musicFade = new(); Advance();
    }
    protected override void OnPostSpawn() { base.OnPostSpawn(); Direction = presentationDirection; }
    protected override void OnThink()
    { base.OnThink(); if (!Engine.Paused && Engine.FrameCounter != initializedFrame) Advance(); }
    private void Advance()
    {
        var step = control.Advance(DialogueSource is IX2CapsuleDialogueSignals source ? source.DialogueSignals : DialogueState);
        Visible = step.Draw;
        if (step.Draw) { SetCurrentAnimationByName("Original", step.Image); Animating = false; }
        if (step.SoundCommand is { } sound)
            voicePlaying = Engine.PlayNativeSound(OriginalGame.X2, sound, "Armor capsule hologram dialogue", GetType().FullName, channelIndex: VoiceChannel, loop: true);
        if (step.AudioControlCommand is 0xF5 or 0xF6) musicFade.Submit(step.AudioControlCommand.Value, step.AudioControlParameter ?? 0, delay: 2);
        if (step.AudioControlCommand == 0xF1) { StopVoice(); Engine.StopNativeEffectVoices(); }
        if (step.Initialize || step.DialogueMessage.HasValue || step.CreatePortrait || step.AudioControlCommand.HasValue || step.RestorePlayerAndCamera)
            NativeRequest?.Invoke(this, step);
        if (step.Remove) Kill();
    }
    private void StopVoice()
    { if (voicePlaying) Engine.StopNativeSound(VoiceChannel, OriginalGame.X2, 0x5B); voicePlaying = false; }
    protected override void OnDeath() { StopVoice(); base.OnDeath(); }
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => Box.EMPTY_BOX;
}
