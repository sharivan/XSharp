using System;
using System.Collections.Generic;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>Player-pass bridge for X2 capsule scenes. The enclosing body owns
/// contacts and camera; this component hosts native wait/action38, optional
/// acquisition clocks, beam/upgrade children and forced walkout input. The
/// incoming overlay commits inventory only at its native reward marker.</summary>
public sealed class X2CapsulePlayerScene : Entity, IPlayerControlSource, IPlayerPoseEffect, IPlayerInputEffect, IPlayerPaletteEffect
{
    [Precache]
    internal static void Precache()
    {
        X2CapsulePalettes.Precache(Engine);
        X2CapsulePresentation.PrecachePlayer(Engine);
        Engine.PrecacheEntityAssets<X2CapsuleCrystalEffect>();
        Engine.PrecacheEntityAssets<X2ArmorCapsuleParticleEffect>();
        Engine.PrecacheEntityAssets<X2ArmorCapsuleOverlayEffect>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2);
    }
    public enum ScenePhase { Waiting, AcquisitionWait, Celebration, Walkout, Released }
    // Center and latch the palette at the end of the capture update. The
    // player's action $1E still starts on its next scheduled dispatch.
    public override bool InitializeInCurrentUpdate => pendingCaptureX.HasValue;
    private EntityReference<Player> owner;
    private EntityReference<ArmorCapsule> capsuleOwner;
    private EntityReference<X2CapsuleCrystalEffect> crystal;
    private X2PlayerWaitControl wait;
    private X2CapsulePlayerAnimation celebration;
    private X2CapsulePaletteControl palette;
    private X2ArmorCapsuleAcquisitionControl acquisition;
    private EntityReference<X2ArmorCapsuleOverlayEffect> overlay;
    private Vector beamOrigin;
    private Direction beamDirection;
    private int beamLayer;
    private bool owned, savedInputLocked, savedInvincible;
    private Keys forcedHeld, forcedPressed;
    private FixedSingle? pendingCaptureX;
    [XSharp.Serialization.NamedSnapshotOnly] private ushort? pendingPaletteResource;
    public Player PlayerOwner { get => owner; set => owner = Engine.Entities.GetReferenceTo(value); }
    public ArmorCapsule CapsuleOwner { get => capsuleOwner; set => capsuleOwner = Engine.Entities.GetReferenceTo(value); }
    public ScenePhase Phase { get; private set; } = ScenePhase.Released;
    public X2PlayerWaitControl.State? WaitState => wait?.Snapshot;
    public X2CapsulePlayerAnimation.State? CelebrationState => celebration?.Snapshot;
    public X2CapsulePaletteControl.State? PaletteState => palette?.Snapshot;
    public X2ArmorCapsuleAcquisitionControl.State? AcquisitionState => acquisition?.Snapshot;
    public void ApplyPaletteResource(ushort resource)
    {
        if (palette != null) palette.Apply(resource);
        else if (pendingCaptureX.HasValue) pendingPaletteResource = resource;
    }
    public void RestorePlayerPalette() => palette?.RestorePlayerPalette();
    public string GetPlayerPaletteName(Player player) => owned && ReferenceEquals(player, owner?.Target) &&
        palette?.PlayerResource is { } resource ? X2CapsulePalettes.PlayerKey(resource) : null;
    protected override void OnCreate()
    { base.OnCreate(); SpawnOnNear = Respawnable = KillOnOffscreen = false; }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (PlayerOwner == null) PlayerOwner = Engine.Player;
        var player = PlayerOwner;
        if (player == null) { Kill(); return; }
        savedInputLocked = player.InputLocked; savedInvincible = player.Invincible; owned = true;
        player.InputLocked = player.Invincible = true;
        wait = new(); celebration = null; palette = new(); acquisition = null; overlay = null;
        Phase = ScenePhase.Waiting;
        if (pendingCaptureX is { } center)
        {
            CaptureAt(center);
            pendingCaptureX = null;
            if (pendingPaletteResource is { } resource) palette.Apply(resource);
            pendingPaletteResource = null;
        }
        else
        {
            player.CancelBusterCharge();
            player.EndFiringPose();
        }
    }
    internal void RequestCaptureAt(FixedSingle centerX)
    { if (owned) CaptureAt(centerX); else pendingCaptureX = centerX; }
    /// <summary>29:952A replaces the integer X word and keeps its subpixel.
    /// Capture requests action1E again; it does not freeze the last airborne pose.</summary>
    public void CaptureAt(FixedSingle centerX)
    {
        if (!owned || PlayerOwner is not { } player) return;
        // $29:9548..955C clears selection, charge phase, palette timer/level
        // and both stock bytes. The elapsed counter and blink selector survive.
        var charge = player.NativeBusterChargeState;
        bool retainChargeBytes = player.HasX2ArmUpgrade && player.NativeChargeGame == OriginalGame.X2;
        player.CancelBusterCharge();
        if (ReferenceEquals(player, Engine.Player) &&
            (Engine.CurrentGame == OriginalGame.X2 || Engine.PlayerProfile.SourceGame == OriginalGame.X2))
            Engine.TrySelectWeapon(null);
        if (retainChargeBytes && player.UsesNativeCharge && player.NativeChargeGame == OriginalGame.X2)
            player.RestoreNativeBusterCharge(new(charge.Counter, 0, 0, 0, charge.PaletteIndex));
        // $29:9522 captures X after the outgoing player image was selected.
        // The first $08:A73E dispatch replaces it with the wait pose.
        player.Origin = (centerX.Floor() + player.Origin.X - player.Origin.X.Floor(), player.Origin.Y);
        wait = new(); celebration = null; forcedHeld = forcedPressed = Keys.NONE;
        Phase = ScenePhase.AcquisitionWait;
    }
    public void RequestCelebration()
    {
        if (!owned) return;
        // $29:962D queues $08:B613 after the current player pass. Keep
        // the outgoing wait cell through this update's presentation.
        celebration = new(); Phase = ScenePhase.Celebration;
    }
    /// <summary>The admitting body invokes this after the native inner contact.
    /// Capture retains X's fraction and vertical motion. Body position supplies
    /// particle origins; child initialization consumes its own RNG later.</summary>
    public void BeginAcquisition(int stage, Vector bodyOrigin, Direction direction = Direction.RIGHT, int layer = 0)
    {
        if (!owned) throw new InvalidOperationException("The capsule scene does not own a player.");
        if (acquisition?.Active == true) throw new InvalidOperationException("Capsule acquisition is already active.");
        var next = new X2ArmorCapsuleAcquisitionControl(stage);
        CaptureAt(bodyOrigin.X);
        beamOrigin = bodyOrigin.RoundToFloor(); beamDirection = direction; beamLayer = layer;
        acquisition = next;
    }
    public void BeginWalkout()
    {
        if (!owned) return;
        wait?.Cancel(); celebration = null; Phase = ScenePhase.Walkout;
        PlayerOwner.InputLocked = false;
    }
    public void SetWalkoutInput(Keys held, Keys pressed)
    { if (Phase == ScenePhase.Walkout) { forcedHeld = held; forcedPressed = pressed; } }
    public void Release()
    {
        overlay?.Target?.Kill();
        if (owned && PlayerOwner is { } player)
        { player.InputLocked = savedInputLocked; player.Invincible = savedInvincible; }
        owned = false; wait?.Cancel(); celebration = null; palette?.RestorePlayerPalette(); Phase = ScenePhase.Released;
        forcedHeld = forcedPressed = Keys.NONE;
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (owned && (PlayerOwner == null || !PlayerOwner.Alive || PlayerOwner.MarkedToRemove || PlayerOwner.Dying)) Kill();
        if (owned && !MarkedToRemove && !Engine.Paused && acquisition?.Active == true) AdvanceAcquisition();
    }
    private void AdvanceAcquisition()
    {
        var reserved = new List<X2ArmorCapsuleParticleEffect>(4);
        bool Allocate()
        {
            if (!Engine.Entities.TryCreate<X2ArmorCapsuleParticleEffect>(out var child, new { SceneOwner = this })) return false;
            reserved.Add(child.Target); return true;
        }
        var step = acquisition.Advance(Allocate, Engine.RNG.NextValue);
        ApplyAcquisitionUpdate(step, reserved, acquisition.Part, beamOrigin, beamDirection, beamLayer);
    }
    // A placed body owns its WorldControl's nested acquisition clock. It passes
    // that update here instead of also starting this component's optional clock.
    internal void ApplyAcquisitionUpdate(X2ArmorCapsuleAcquisitionControl.Update step,
        IReadOnlyList<X2ArmorCapsuleParticleEffect> reserved, ArmorParts part,
        Vector origin, Direction direction, int layer)
    {
        for (int i = 0; i < step.Particles.Count; i++)
        {
            var data = step.Particles[i]; var child = reserved[i];
            child.Origin = origin.RoundToFloor() + new Vector(data.OffsetX, data.OffsetY);
            child.GrowthStage = data.GrowthStage; child.Direction = direction; child.Layer = layer;
            child.Spawn();
        }
        if (step.PaletteResource is { } resource) ApplyPaletteResource(resource);
        if (step.SoundCommand is { } sound)
            Engine.PlayNativeSound(OriginalGame.X2, sound, "Armor capsule acquisition", GetType().FullName);
        switch (step.Boundary)
        {
            case X2ArmorCapsuleAcquisitionControl.Boundary.EndBeam: RestorePlayerPalette(); break;
            case X2ArmorCapsuleAcquisitionControl.Boundary.CreateIncomingOverlay: CreateOverlay(part, false); break;
            case X2ArmorCapsuleAcquisitionControl.Boundary.CreateOutgoingOverlay: CreateOverlay(part, true); break;
            case X2ArmorCapsuleAcquisitionControl.Boundary.RequestExitPose: RequestCelebration(); break;
            case X2ArmorCapsuleAcquisitionControl.Boundary.BeginWalkout: BeginWalkout(); break;
            case X2ArmorCapsuleAcquisitionControl.Boundary.Complete: Release(); break;
        }
        if (step.ForcedHeld is { } held) SetWalkoutInput(held, step.Pressed);
    }
    private void CreateOverlay(ArmorParts part, bool outbound)
    {
        if (X2CapsuleOverlaySlots.TryCreate(PlayerOwner, CapsuleOwner, part, outbound, out var child))
        { overlay = child; child.Target.Spawn(); }
    }
    public bool ControlsPlayer(Player player) => owned && ReferenceEquals(player, owner?.Target) &&
        (wait?.Active == true || Phase == ScenePhase.Celebration && celebration?.Snapshot.Finished == false);
    public PlayerControlFrame AdvancePlayerControl(Player player)
    {
        static short Q8(FixedSingle value) => unchecked((short)(value.RawValue >> (FixedSingle.FIXED_BITS_COUNT - 8)));
        if (Phase == ScenePhase.Celebration && wait?.Active == true)
            wait.Cancel();
        if (wait?.Active == true)
        {
            if (Phase == ScenePhase.AcquisitionWait && wait.Snapshot.Phase == X2PlayerWaitControl.Phase.Pending)
                player.EndFiringPose();
            var step = wait.Advance(new(player.HasFloorContact, Q8(player.Velocity.X), Q8(player.Velocity.Y),
                Q8(player.Underwater ? player.Physics.WaterMaximumFallSpeed : player.Physics.MaximumFallSpeed)));
            return new(new(FixedSingle.FromSubpixels(step.VelocityX), FixedSingle.FromSubpixels(step.VelocityY)),
                new(FixedSingle.FromSubpixels(step.MotionX), FixedSingle.FromSubpixels(step.MotionY)),
                step.GroundPose ? PlayerState.STAND : PlayerState.FALL, step.ResetMovement);
        }
        var pose = celebration.Advance();
        if (pose.CrystalAndSound)
        {
            Engine.PlayNativeSound(OriginalGame.X2, 0x1D, "Armor capsule celebration", GetType().FullName);
            if (Engine.Entities.TryCreate<X2CapsuleCrystalEffect>(out var child, new
            { Origin = player.Origin.RoundToFloor(), Direction = player.Direction, Layer = player.Layer }))
            { crystal = child; child.Target.Spawn(); }
        }
        return new(player.Velocity, Vector.NULL_VECTOR, PlayerState.STAND);
    }
    // $08:B613 releases control before the next idle visit. The final
    // celebration record stays selected through the release update.
    private bool ShowsCelebration => Phase == ScenePhase.Celebration && celebration?.Snapshot is { Entry: >= 0 };

    internal Player.X2SceneImage? PresentationFor(Player player)
    {
        if (!owned || !ReferenceEquals(player, owner?.Target)) return null;
        if (ShowsCelebration)
        {
            var state = celebration.Snapshot;
            var entry = X2CapsulePlayerData.Celebration[state.Entry];
            return new Player.X2SceneImage(entry.Image, state.Remaining,
                state.Entry > 0 && !state.Finished && state.Remaining == entry.Duration);
        }
        return wait?.Waiting == true ? new Player.X2SceneImage(wait.Image, wait.Snapshot.Remaining) : null;
    }

    public PlayerPoseOverlay? GetPlayerPose(Player player)
    {
        if (!owned || !ReferenceEquals(player, owner?.Target)) return null;
        bool Prepared(string key) => Engine.GetSpriteSheetByName(key) != null;
        if (ShowsCelebration) return X2CapsulePresentation.SelectCelebration(Engine.PlayerArmorEquipment, Prepared);
        return wait?.Waiting == true ? X3CapsulePresentation.SelectWaitPose(Engine.PlayerArmorEquipment, wait.Image,
            Engine.PlayerProfile.SourceGame ?? OriginalGame.X2, Prepared) : null;
    }
    public void ReadPhysicalInput(Player player, Keys physical)
    {
        // $86:D791 queues the body demonstration's $0C00 for the NEXT player
        // update. The $4000 command later uses the ordinary weapon handler.
        // Physical Up + Down is not a request from this script.
        const Keys select = Keys.UP | Keys.DOWN;
        if (Phase == ScenePhase.Walkout && owned && forcedPressed == select && forcedHeld == select &&
            ReferenceEquals(player, PlayerOwner) && ReferenceEquals(player, Engine.Player) &&
            (CapsuleOwner?.Part ?? acquisition?.Part) == ArmorParts.Body &&
            !Engine.Paused && !Engine.Freezing && !Engine.FreezingSprites && !player.Freezed &&
            Engine.CanUseNativeGigaCrush && Engine.GetForcedPlayerPresses(player) == select)
            Engine.TrySelectWeapon(BaseEngine.GigaCrushWeaponId);
    }
    public PlayerInputOverlay GetInputOverlay(Player player) => owned && ReferenceEquals(player, owner?.Target)
        ? new(forcedHeld, forcedPressed, ReplaceInput: true) : default;
    protected override void OnDeath() { Release(); crystal?.Target?.Kill(); base.OnDeath(); }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
