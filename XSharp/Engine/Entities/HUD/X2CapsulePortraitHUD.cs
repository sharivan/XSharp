using System;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.HUD;

/// <summary>X2 actor5C portrait at camera-relative(192,56), rendered after the
/// native window. Its mouth clock ignores the world hologram's0060 gate.</summary>
public sealed class X2CapsulePortraitHUD : HUD
{
    [Precache] internal static void Precache() => Engine.PrecacheEntityAssets<X2ArmorCapsuleHologramEffect>();
    private X2ArmorCapsuleHologramControl control;
    private EntityReference dialogueSource;
    private long initializedFrame;
    public int Stage { get; set; } = 1;
    public Entity DialogueSource
    {
        get => dialogueSource?.Target;
        set
        {
            if (value != null && value is not IX2CapsuleDialogueSignals) throw new ArgumentException("Expected native X2 dialogue signals.", nameof(value));
            dialogueSource = Engine.Entities.GetReferenceTo(value);
        }
    }
    public X2ArmorCapsuleHologramControl.State? ControlState => control?.Snapshot;
    public override bool InitializeInCurrentUpdate => true;
    protected override void OnCreate()
    { base.OnCreate(); SetAnimationNames("Original"); InitialAnimationName = "Original"; SpawnOnNear = Respawnable = KillOnOffscreen = false; }
    protected override void OnCreated() { base.OnCreated(); SpriteSheetName = PaletteName = X2CapsulePresentation.HologramKey; }
    protected override void OnSpawn()
    {
        base.OnSpawn(); control = new(Stage, true); DefaultDirection = Direction = Direction.RIGHT;
        Animating = Visible = false; Invincible = true; initializedFrame = Engine.FrameCounter; Advance();
    }
    protected override void OnThink()
    { base.OnThink(); if (!Engine.Paused && Engine.FrameCounter != initializedFrame) Advance(); }
    private void Advance()
    {
        var step = control.Advance(DialogueSource is IX2CapsuleDialogueSignals source ? source.DialogueSignals : default);
        Visible = step.Draw;
        if (step.Draw) { SetCurrentAnimationByName("Original", step.Image); Animating = false; }
        Offset = ((Engine.Camera.Width - 256) / 2 + 192, (Engine.Camera.Height - 224) / 2 + 56);
        if (step.Remove) Kill();
    }
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => Box.EMPTY_BOX;
}
