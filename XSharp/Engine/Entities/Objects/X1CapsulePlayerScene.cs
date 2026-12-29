using System;
using System.Collections.Generic;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>Player-pass bridge for X1 capsule scenes. The enclosing body owns
/// contacts and camera; this component hosts native wait/action38, optional
/// acquisition clocks, beam/upgrade children and forced walkout input. The
/// incoming overlay commits inventory only at its native reward marker.</summary>
public sealed class X1CapsulePlayerScene : Entity, IPlayerControlSource, IPlayerPoseEffect, IPlayerInputEffect, IPlayerPaletteEffect
{
    [Precache]
    internal static void Precache()
    {
        X1CapsulePalettes.Precache(Engine);
        X1CapsulePresentation.PrecachePlayer(Engine);
        Engine.PrecacheEntityAssets<X1CapsuleCrystalEffect>();
        Engine.PrecacheEntityAssets<X1ArmorCapsuleParticleEffect>();
        Engine.PrecacheEntityAssets<X1ArmorCapsuleOverlayEffect>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
    }
    // Append values: existing scene phases are retained in save states/movies.
    public enum ScenePhase { Waiting, AcquisitionWait, Celebration, Walkout, Released, IdleInitialization }
    public override bool InitializeInCurrentUpdate => pendingCaptureX.HasValue;
    private EntityReference<Player> owner;
    private EntityReference<ArmorCapsule> capsuleOwner;
    private EntityReference<X1CapsuleCrystalEffect> crystal;
    private X1PlayerWaitControl wait;
    private X1CapsulePlayerAnimation celebration;
    private X1CapsulePaletteControl palette;
    private X1ArmorCapsuleAcquisitionControl acquisition;
    private EntityReference<X1ArmorCapsuleOverlayEffect> overlay;
    private Vector beamOrigin;
    private Direction beamDirection;
    private int beamLayer;
    private bool owned, savedInputLocked, savedInvincible;
    private Keys forcedHeld, forcedPressed;
    private FixedSingle? pendingCaptureX;
    private ushort? pendingPaletteResource;
    public Player PlayerOwner { get => owner; set => owner = Engine.Entities.GetReferenceTo(value); }
    public ArmorCapsule CapsuleOwner { get => capsuleOwner; set => capsuleOwner = Engine.Entities.GetReferenceTo(value); }
    public ScenePhase Phase { get; private set; } = ScenePhase.Released;
    public X1PlayerWaitControl.State? WaitState => wait?.Snapshot;

    // $81:8B4D dispatches by the wait offset. $81:92E9 uses +$03 as
    // a one-bit latch, requesting idle before the last pose changes.
    internal PlayerState? SelectedAction => Phase switch
    {
        ScenePhase.Waiting or ScenePhase.AcquisitionWait => WaitState?.Phase switch
        {
            X1PlayerWaitControl.Phase.Pending or X1PlayerWaitControl.Phase.Reinitialize => PlayerState.CAPSULE_WAIT_REQUEST,
            X1PlayerWaitControl.Phase.Air => PlayerState.CAPSULE_AIR_WAIT,
            X1PlayerWaitControl.Phase.Grounded => PlayerState.CAPSULE_WAIT,
            _ => null
        },
        ScenePhase.Celebration when CelebrationState is { Entry: -1 } => PlayerState.CAPSULE_CELEBRATION_REQUEST,
        ScenePhase.Celebration when CelebrationState is { Finished: false } => PlayerState.CAPSULE_CELEBRATION,
        _ => null
    };

    public X1CapsulePlayerAnimation.State? CelebrationState => celebration?.Snapshot;
    public X1CapsulePaletteControl.State? PaletteState => palette?.Snapshot;
    public X1ArmorCapsuleAcquisitionControl.State? AcquisitionState => acquisition?.Snapshot;
    public void ApplyPaletteResource(ushort resource)
    {
        if (palette != null)
            palette.Apply(resource);
        else if (pendingCaptureX.HasValue)
            pendingPaletteResource = resource;
    }
    public void RestorePlayerPalette() => palette?.RestorePlayerPalette();
    public string GetPlayerPaletteName(Player player) => owned && ReferenceEquals(player, owner?.Target) &&
        palette?.PlayerResource is { } resource ? X1CapsulePalettes.PlayerKey(resource) : null;
    protected override void OnCreate()
    { base.OnCreate(); SpawnOnNear = Respawnable = KillOnOffscreen = false; }
    public override void Spawn()
    {
        base.Spawn();
        // The parent requests $1E/00 before this child reaches its first pass.
        if (Spawning)
            PlayerOwner?.SelectX1CapsuleAction(PlayerState.CAPSULE_WAIT_REQUEST);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (PlayerOwner == null) PlayerOwner = Engine.Player;
        var player = PlayerOwner;
        if (player == null) { Kill(); return; }
        savedInputLocked = player.InputLocked; savedInvincible = player.Invincible; owned = true;
        player.InputLocked = player.Invincible = true;
        player.SuspendBusterForWait();
        if (!pendingCaptureX.HasValue) player.SuspendX1CapsuleFiring();
        wait = new(); celebration = null; palette = new(); acquisition = null; overlay = null;
        Phase = ScenePhase.Waiting;
        player.SelectX1CapsuleAction(PlayerState.CAPSULE_WAIT_REQUEST);
        if (pendingCaptureX is { } center) { CaptureAt(center); pendingCaptureX = null; }
        if (pendingPaletteResource is { } resource)
        {
            palette.Apply(resource);
            pendingPaletteResource = null;
        }
    }
    internal void RequestCaptureAt(FixedSingle centerX)
    { if (owned) CaptureAt(centerX); else pendingCaptureX = centerX; }
    /// <summary>87:CCD4 replaces the integer X word and keeps its subpixel.
    /// Capture requests action1E again; it does not freeze the last airborne pose.</summary>
    public void CaptureAt(FixedSingle centerX)
    {
        if (!owned || PlayerOwner is not { } player) return;
        // A child admitted after the player pass must leave the outgoing
        // firing walk visible until the first $81:8B4D dispatch.
        if (!pendingCaptureX.HasValue || player.Physics is not StrictMegaManXPhysicsProfile)
            player.SuspendX1CapsuleFiring();
        player.Origin = (centerX.Floor() + player.Origin.X - player.Origin.X.Floor(), player.Origin.Y);
        wait = new(); celebration = null; forcedHeld = forcedPressed = Keys.NONE;
        Phase = ScenePhase.AcquisitionWait;
        player.SelectX1CapsuleAction(PlayerState.CAPSULE_WAIT_REQUEST);
    }
    public void RequestCelebration()
    {
        if (!owned) return;
        // Action $38 is requested after the current player pass. The
        // wait script still supplies this visit's blink and countdown.
        celebration = new(); Phase = ScenePhase.Celebration;
        PlayerOwner.SelectX1CapsuleAction(PlayerState.CAPSULE_CELEBRATION_REQUEST);
    }
    /// <summary>The admitting body invokes this after the native inner contact.
    /// Capture retains X's fraction and vertical motion. Body position supplies
    /// particle origins; child initialization consumes its own RNG later.</summary>
    public void BeginAcquisition(int stage, Vector bodyOrigin, Direction direction = Direction.RIGHT, int layer = 0)
    {
        if (!owned) throw new InvalidOperationException("The capsule scene does not own a player.");
        if (acquisition?.Active == true) throw new InvalidOperationException("Capsule acquisition is already active.");
        var next = new X1ArmorCapsuleAcquisitionControl(stage);
        CaptureAt(bodyOrigin.X);
        beamOrigin = bodyOrigin.RoundToFloor(); beamDirection = direction; beamLayer = layer;
        acquisition = next;
    }
    public void BeginWalkout()
    {
        if (!owned) return;
        wait?.Cancel(); celebration = null; Phase = ScenePhase.Walkout;
        PlayerOwner.EndX1CapsuleAction();
        PlayerOwner.InputLocked = false;
    }
    public void SetWalkoutInput(Keys held, Keys pressed)
    { if (Phase == ScenePhase.Walkout) { forcedHeld = held; forcedPressed = pressed; } }
    public void Release()
    {
        overlay?.Target?.Kill();
        if (owned || Spawning)
            PlayerOwner?.EndX1CapsuleAction();
        if (owned && PlayerOwner is { } player)
        {
            if (Phase == ScenePhase.Waiting && wait?.Waiting == true)
                player.RequestX1CapsuleIdle(wait.Image, wait.Snapshot.Remaining);
            player.InputLocked = savedInputLocked; player.Invincible = savedInvincible;
        }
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
        var reserved = new List<X1ArmorCapsuleParticleEffect>(4);
        bool Allocate() => X1CapsuleEffectSlots.TryReserveParticle(this, reserved);
        var step = acquisition.Advance(Allocate, Engine.RNG.NextValue);
        ApplyAcquisitionUpdate(step, reserved, acquisition.Part, beamOrigin, beamDirection, beamLayer);
    }
    // A placed body owns its WorldControl's nested acquisition clock. It passes
    // that update here instead of also starting this component's optional clock.
    internal void ApplyAcquisitionUpdate(X1ArmorCapsuleAcquisitionControl.Update step,
        IReadOnlyList<X1ArmorCapsuleParticleEffect> reserved, ArmorParts part,
        Vector origin, Direction direction, int layer)
    {
        for (int i = 0; i < step.Particles.Count; i++)
        {
            var data = step.Particles[i]; var child = reserved[i];
            // $87:CE91 and $CEA8 replace just the integer words.
            child.Origin += origin.RoundToFloor() + new Vector(data.OffsetX, data.OffsetY) - child.Origin.RoundToFloor();
            child.GrowthStage = data.GrowthStage; child.Direction = direction; child.Layer = layer;
            child.Spawn();
        }
        if (step.PaletteResource is { } resource) ApplyPaletteResource(resource);
        if (step.SoundCommand is { } sound)
            Engine.PlayNativeSound(OriginalGame.X1, sound, "Armor capsule acquisition", GetType().FullName);
        switch (step.Boundary)
        {
            case X1ArmorCapsuleAcquisitionControl.Boundary.BeginAcquisition:
                // The first acquisition update retires outstanding player shots
                // together, before the beam. Leave other shooters untouched.
                foreach (var shot in Engine.ActivePlayerWeapons(PlayerOwner).ToArray())
                    shot.Kill();
                break;
            case X1ArmorCapsuleAcquisitionControl.Boundary.EndBeam: RestorePlayerPalette(); break;
            case X1ArmorCapsuleAcquisitionControl.Boundary.CreateIncomingOverlay: CreateOverlay(part, false); break;
            case X1ArmorCapsuleAcquisitionControl.Boundary.CreateOutgoingOverlay: CreateOverlay(part, true); break;
            case X1ArmorCapsuleAcquisitionControl.Boundary.RequestExitPose: RequestCelebration(); break;
            case X1ArmorCapsuleAcquisitionControl.Boundary.BeginWalkout: BeginWalkout(); break;
            case X1ArmorCapsuleAcquisitionControl.Boundary.Complete: Release(); break;
        }
        if (step.ForcedHeld is { } held) SetWalkoutInput(held, step.Pressed);
    }
    private void CreateOverlay(ArmorParts part, bool outbound)
    {
        var reward = part switch
        {
            ArmorParts.Helmet => X1CapsuleReward.Helmet, ArmorParts.Arms => X1CapsuleReward.Arms,
            ArmorParts.Body => X1CapsuleReward.Body, ArmorParts.Legs => X1CapsuleReward.Legs,
            _ => throw new InvalidOperationException("Unreviewed X1 capsule reward.")
        };
        if (X1CapsuleOverlaySlots.TryCreate(PlayerOwner, CapsuleOwner, reward, outbound, out var child))
        { overlay = child; child.Target.Spawn(); }
    }
    public bool ControlsPlayer(Player player) => owned && ReferenceEquals(player, owner?.Target) &&
        (wait?.Active == true || Phase == ScenePhase.IdleInitialization ||
         Phase == ScenePhase.Celebration && celebration?.Snapshot.Finished == false);
    public PlayerControlFrame AdvancePlayerControl(Player player)
    {
        if (Phase == ScenePhase.IdleInitialization)
        {
            // 81:92FA ->95CC requests idle; on the following player update,
            // 81:82F2 ->992A initializes zero motion from86:B9B1. The wait and
            // celebration retain stored walking speed but never integrate it.
            Phase = ScenePhase.Celebration;
            player.AdvanceX1StandPresentation();
            return new(Vector.NULL_VECTOR, Vector.NULL_VECTOR, PlayerState.STAND, ResetMovement: true);
        }
        static short Q8(FixedSingle value) => unchecked((short)(value.RawValue >> (FixedSingle.FIXED_BITS_COUNT - 8)));
        if (Phase == ScenePhase.Celebration && wait?.Active == true)
            wait.Cancel();
        if (wait?.Active == true)
        {
            // A late capture also replaces a pre-existing idle script
            // when the player entered without firing.
            if (Phase == ScenePhase.AcquisitionWait && wait.Snapshot.Phase == X1PlayerWaitControl.Phase.Pending &&
                player.Physics is StrictMegaManXPhysicsProfile)
                player.SuspendX1CapsuleFiring();
            var step = wait.Advance(new(player.HasFloorContact, Q8(player.Velocity.X), Q8(player.Velocity.Y)));
            return new(new(FixedSingle.FromSubpixels(step.VelocityX), FixedSingle.FromSubpixels(step.VelocityY)),
                new(FixedSingle.FromSubpixels(step.MotionX), FixedSingle.FromSubpixels(step.MotionY)),
                step.GroundPose ? PlayerState.STAND : PlayerState.FALL, step.ResetMovement);
        }
        var pose = celebration.Advance();
        if (pose.Finished) Phase = ScenePhase.IdleInitialization;
        if (pose.CrystalAndSound)
        {
            Engine.PlayNativeSound(OriginalGame.X1, 0x2D, "Armor capsule celebration", GetType().FullName);
            if (X1CapsuleEffectSlots.TrySpawnCrystal(player, out var child))
                crystal = child;
        }
        return new(player.Velocity, Vector.NULL_VECTOR, PlayerState.STAND);
    }
    // $81:92FA requests idle without replacing the terminal celebration image.
    private bool ShowsCelebration => celebration?.Presenting == true || Phase == ScenePhase.IdleInitialization;

    internal (byte Image, byte Ticks)? Presentation
    {
        get
        {
            if (!owned) return null;
            if (ShowsCelebration)
            {
                var state = celebration.Snapshot;
                return (X1CapsulePlayerData.Celebration[state.Entry].Image, state.Remaining);
            }
            return wait?.Waiting == true ? (wait.Image, wait.Snapshot.Remaining) : null;
        }
    }

    public PlayerPoseOverlay? GetPlayerPose(Player player)
    {
        if (!owned || !ReferenceEquals(player, owner?.Target)) return null;
        bool Prepared(string key) => Engine.GetSpriteSheetByName(key) != null;
        if (ShowsCelebration)
            return X1CapsulePresentation.SelectCelebration(Engine.PlayerArmorEquipment, Prepared);
        return wait?.Waiting == true ? X3CapsulePresentation.SelectWaitPose(Engine.PlayerArmorEquipment, wait.Image,
            Engine.PlayerProfile.SourceGame ?? OriginalGame.X1, Prepared) : null;
    }
    public void ReadPhysicalInput(Player player, Keys physical) { }
    public PlayerInputOverlay GetInputOverlay(Player player) => owned && ReferenceEquals(player, owner?.Target)
        // The dialogue locks actions but X1 still samples held Shot. Releasing
        // control must resume charging without manufacturing a fresh press.
        ? new(Phase == ScenePhase.Waiting ? player.PhysicalKeys & Keys.SHOT : forcedHeld,
            forcedPressed, ReplaceInput: true) : default;
    protected override void OnDeath() { Release(); crystal?.Target?.Kill(); base.OnDeath(); }
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
