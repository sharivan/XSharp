using System;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.HUD;

/// <summary>HUD-layer adapter for X1 actor5C's portrait mode. It shares the
/// reviewed controller/art with the world hologram but renders after the text
/// window, at its native camera-relative(192,56) location.</summary>
public sealed class X1CapsulePortraitHUD : HUD
{
    [Precache]
    internal static void Precache() => Engine.PrecacheEntityAssets<X1ArmorCapsuleHologramEffect>();
    private X1ArmorCapsuleHologramControl control;
    private EntityReference dialogueSource;
    private long initializedFrame;
    public int Stage { get; set; } = 2;
    public Entity DialogueSource
    {
        get => dialogueSource?.Target;
        set
        {
            if (value != null && value is not IX1CapsuleDialogueSignals)
                throw new ArgumentException("The portrait requires native X1 dialogue signals.", nameof(value));
            dialogueSource = Engine.Entities.GetReferenceTo(value);
        }
    }
    public X1ArmorCapsuleHologramControl.State? ControlState => control?.Snapshot;
    [field: XSharp.Serialization.NamedSnapshotOnly]
    internal bool InitializeOnAllocation { get; set; } = true;
    public override bool InitializeInCurrentUpdate => InitializeOnAllocation;
    protected override void OnCreate()
    {
        base.OnCreate(); SetAnimationNames("Original"); InitialAnimationName = "Original";
        SpawnOnNear = Respawnable = KillOnOffscreen = false;
    }
    protected override void OnCreated()
    {
        base.OnCreated(); SpriteSheetName = PaletteName = Stage == 3 ? X1CapsulePresentation.HadoukenHologramKey : X1CapsulePresentation.HologramKey;
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        X1ObjectSlotResources.Initialize(this);
        control = new(Stage, true);
        DefaultDirection = Direction = Direction.LEFT;
        Animating = Visible = false; Invincible = true;
        initializedFrame = Engine.FrameCounter; Advance();
    }
    protected override void OnThink()
    {
        base.OnThink(); if (!Engine.Paused && Engine.FrameCounter != initializedFrame) Advance();
    }
    private void Advance()
    {
        var step = control.Advance(DialogueSource is IX1CapsuleDialogueSignals source ? source.DialogueSignals : default);
        Visible = step.Draw;
        if (step.Draw) { SetCurrentAnimationByName("Original", step.Image); Animating = false; }
        Offset = ((Engine.Camera.Width - 256) / 2 + 192, (Engine.Camera.Height - 224) / 2 + 56);
        if (step.Remove) Kill();
    }
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => Box.EMPTY_BOX;
}
