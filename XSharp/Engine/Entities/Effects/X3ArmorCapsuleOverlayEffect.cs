using System;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

/// <summary>World presentation of X3 actor4E. Admission and the outer capsule
/// sequence allocate this effect; reward delivery stays on its native marker.
/// All four part atlases and sound context are prepared before gameplay.</summary>
[NativeSoundGame(OriginalGame.X3)]
public sealed class X3ArmorCapsuleOverlayEffect : SpriteEffect
{
    [Precache]
    internal new static void Precache()
    {
        X3CapsulePalettes.Precache(Engine);
        foreach (var part in new[] { ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body, ArmorParts.Legs })
            X3CapsulePresentation.PrecacheOverlay(Engine, part);
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
    }

    private EntityReference<Player> owner;
    private EntityReference<ArmorCapsule> capsuleOwner;
    public ArmorCapsule CapsuleOwner { get => capsuleOwner; set => capsuleOwner = Engine.Entities.GetReferenceTo(value); }
    private X3ArmorCapsuleOverlayControl control;
    private long initializedFrame;
    private bool positioned, draw;
    private byte image;
    private Vector sampledOrigin;
    private Direction sampledDirection;
    private int sampledLayer;
    private ArmorParts part = ArmorParts.Helmet;
    public Player PlayerOwner { get => owner; set => owner = Engine.Entities.GetReferenceTo(value); }
    public ArmorParts Part
    {
        get => part;
        set
        {
            X3CapsulePresentation.OverlayName(value);
            if (ResourcesCreated && value != part) throw new InvalidOperationException("A spawned capsule effect cannot change its reward part.");
            part = value;
            if (!ResourcesCreated && SpriteSheetName != null)
                SpriteSheetName = PaletteName = X3CapsulePresentation.Key(value);
        }
    }
    public bool Enhanced { get; set; }
    public bool Outbound { get; set; }
    /// <summary>Native Hyper Chip reward08: helmet, arms, body and legs in one
    /// overlay actor. The enclosing scene remains responsible for admission.</summary>
    public bool HyperChip { get; set; }
    public override bool InitializeInCurrentUpdate => true;
    public bool AcquisitionAnimationActive => Alive && !MarkedToRemove && control?.IsAcquisitionAnimation == true;
    public X3ArmorCapsuleOverlayControl.State? ControlState => control?.Snapshot;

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
        SpriteSheetName = PaletteName = X3CapsulePresentation.Key(Part);
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        PaletteName = CapsuleOwner?.ScenePaletteName ?? X3CapsulePalettes.Key(0x80, 0xE4);
        Animating = false; Visible = false; Invincible = true;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false; DefaultDirection = Direction.RIGHT;
        if (PlayerOwner == null) PlayerOwner = Engine.Player;
        positioned = draw = false;
        control = new(Part, Enhanced, Outbound, HyperChip); initializedFrame = Engine.FrameCounter;
        Advance(); // Native update1; do not repeat it in this frame's Think pass.
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        // Entity initialization reapplies authored Origin. Native phase1 samples
        // player XY on its first update, so retain that sample after PostSpawn.
        if (!MarkedToRemove) SyncPresentation();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.FrameCounter == initializedFrame) return;
        Advance();
    }
    private void Advance()
    {
        var player = PlayerOwner;
        if (player == null || !player.Alive || player.MarkedToRemove || player.Dying) { Visible = false; Kill(); return; }
        var step = control.Advance();
        if (step.InitializePresentation)
        {
            // Native05:C734 samples once. This is not a following player effect.
            sampledOrigin = player.Origin.RoundToFloor() + new Vector(0, -64);
            sampledDirection = player.Direction; sampledLayer = player.Layer; positioned = true;
        }
        draw = step.Draw; image = step.Image; SyncPresentation();
        if (step.SoundCommand is { } sound)
            Engine.PlayNativeSound(OriginalGame.X3, sound, "Armor capsule upgrade overlay", GetType().FullName);
        if (step.PaletteResource is { } resource)
        {
            if (CapsuleOwner is { } capsule) capsule.ApplyPaletteResource(resource);
            else PaletteName = X3CapsulePalettes.Key(0x80, resource);
        }
        if (step.PaletteResource == 0xA0) player.RefreshEquipmentPalette();
        if (step.RequestReward)
        {
            if (CapsuleOwner is { } capsule) capsule.GrantConfiguredReward();
            else if (control.HyperChip) Engine.TryAcquireX3HyperChip();
            else Engine.TryAcquireX3ArmorCapsule(control.Part, control.Enhanced);
            if (!control.HyperChip && !control.Enhanced) player.X3ArmorReward(control.Part);
        }
        if (step.Remove) Kill();
    }
    private void SyncPresentation()
    {
        if (positioned) { Origin = sampledOrigin; Direction = sampledDirection; Layer = sampledLayer; }
        string sheet = X3CapsulePresentation.Key(control.Part);
        if (SpriteSheetName != sheet)
        {
            SpriteSheetName = sheet;
            //Animation caches its frame sequence. Invalidate it before selecting
            //the next prepared atlas, exactly as on a device-resource refresh.
            foreach (var animation in Animations) animation.OnDeviceReset();
        }
        Visible = draw;
        if (draw) { SetCurrentAnimationByName("Original", image); Animating = false; }
    }
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => Box.EMPTY_BOX;
}
