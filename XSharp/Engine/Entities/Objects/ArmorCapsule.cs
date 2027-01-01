using System;
using System.Collections.Generic;
using System.Linq;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>A stage controller that admits the Body capsule through a
/// dynamic enemy slot after the room has been cleared.</summary>
public interface IX1BodyCapsuleGate
{
    bool Holds(ArmorCapsule capsule);
}

/// <summary>The eight ordinary X3 scene/reward programs. Packed ROM event bytes
/// are translated by the importer; they are not properties of this entity.</summary>
public enum X3CapsuleSequence
{
    HelmetChip = 1, Legs = 2, ArmsChip = 3, LegsChip = 4,
    Body = 5, BodyChip = 6, Helmet = 7, Arms = 8, HyperChip = 10
}

/// <summary>Configurable capsule entity shared by original-game profiles.
/// Game selects native body/scene rules; Part, Enhanced and HyperChip select
/// the reward/presentation. Player actions advance separately in the player pass.</summary>
[Entity("func_capsule")]
[ExplicitAssetDependencies]
public sealed partial class ArmorCapsule : Sprite, IPlayerInputEffect, IPlayerPaletteEffect, IPlayerPoseEffect, IPlayerSolidContactSource, IPlayerControlSource
{
    [Precache]
    internal static void Precache()
    {
        if (Engine.AssetExistsForPrecache("Capsules/X1/ArmorCapsuleBodyX1.json")) PrecacheX1();
        if (Engine.AssetExistsForPrecache("Capsules/X2/ArmorCapsuleBodyX2.json")) PrecacheX2();
        if (Engine.AssetExistsForPrecache("Capsules/X3/ArmorCapsuleBlueX3.json")) PrecacheX3();
    }
    private static void PrecacheX3()
    {
        X3CapsulePalettes.Precache(Engine);
        X3CapsulePresentation.PrecachePlayer(Engine);
        Engine.PrecacheEntityAssets<X3CapsuleCrystalEffect>();
        X3CapsulePresentation.PrecacheBody(Engine, false);
        X3CapsulePresentation.PrecacheBody(Engine, true);
        Engine.PrecacheEntityAssets<X3ArmorCapsuleHologramEffect>();
        Engine.PrecacheEntityAssets<X3ArmorCapsuleOverlayEffect>();
        Engine.PrecacheEntityAssets<X3ArmorCapsuleParticleEffect>();
        Engine.PrecacheEntityAssets<X3CapsuleDialogueHUD>();
        Engine.PrecacheEntityAssets<CapsuleSolid>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X3);
    }

    private X3ArmorCapsuleWorldControl control;
    private X3CapsulePaletteControl paletteControl;
    private X3CapsulePlayerAnimation celebration;
    private X3PlayerWaitControl wait;
    private EntityReference<X3CapsuleCrystalEffect> crystal;
    private EntityReference<Player> owner;
    private EntityReference<X3ArmorCapsuleHologramEffect> hologram;
    private EntityReference<X3ArmorCapsuleOverlayEffect> overlay;
    private EntityReference<X3CapsuleDialogueHUD> dialogue;
    private EntityReference<CapsuleSolid> ceiling, floor;
    private EntityReference savedCameraFocus;
    private Box savedCameraBounds;
    private EntityReference<X3CameraBoundsController> sceneCamera;
    private bool cameraOwned, playerOwned, captured, continuation;
    private bool solidsOpen;
    private Direction playerBlockingSides, playerWallJumpSide;
    private bool savedInputLocked, savedStatic, savedInvincible;
    [XSharp.Serialization.NamedSnapshotOnly] private int? waitProtection;
    internal int? WaitProtection => playerOwned && !captured ? waitProtection : null;
    private Keys forcedHeld, forcedPressed;
    private long initializedFrame;

    public X3CapsuleSequence Sequence
    {
        get;
        set
        {
            if (!Enum.IsDefined(value)) throw new ArgumentOutOfRangeException(nameof(value));
            if ((control != null || x1Control != null || x2Control != null) && value != field) throw new InvalidOperationException("A live capsule cannot change its sequence.");
            field = value;
            var binding = X3CapsuleWorldData.Stages[(int)value];
            configuredPart = binding.Part; configuredEnhanced = binding.Enhanced;
            configuredHyper = value == X3CapsuleSequence.HyperChip;
            if (!ResourcesCreated && SpriteSheetName != null)
                RefreshConfiguredBody();
        }
    } = X3CapsuleSequence.Legs;
    /// <summary>Optional authored top-left camera target. Null retains ordinary
    /// stage bounds, as the source's Legs capsule does.</summary>
    public Vector? CameraTarget { get; set; }
    /// <summary>Optional requested camera minimum when the capsule appears.
    /// X2's rising Legs scene uses this without replacing the maximum bound.</summary>
    public FixedSingle? InitialCameraMinimumX { get; set; }
    private X3CapsuleWorldData.Stage Binding => X3CapsuleWorldData.Stages[(int)Sequence];
    public ArmorParts Part { get => configuredPart; set => ConfigureReward(value, configuredEnhanced, configuredHyper); }
    public bool Enhanced { get => configuredEnhanced; set => ConfigureReward(configuredPart, value, configuredHyper); }
    public bool HyperChip { get => configuredHyper; set => ConfigureReward(configuredPart, configuredEnhanced, value); }
    public override bool CanSpawnFromProximity() => PlayerMeetsPresenceRequirement &&
        (Game != OriginalGame.X1 || Part != ArmorParts.Body || !Engine.Entities.OfType<IX1BodyCapsuleGate>().Any(gate => gate.Holds(this))) &&
        (Game != OriginalGame.X3 || !HyperChip || !CheckOwnership || !GrantUpgrade ||
        X3ArmorCapsulePolicy.IsPresent(Engine.InspectX3HyperChipCapsule())) && base.CanSpawnFromProximity();
    public X3ArmorCapsuleWorldControl.State? ControlState => control?.Snapshot;
    public bool PlayerControlled => Game == OriginalGame.X1 ? PlayerScene?.Phase is not (null or X1CapsulePlayerScene.ScenePhase.Released) : Game == OriginalGame.X2 ? X2PlayerScene?.Phase is not (null or X2CapsulePlayerScene.ScenePhase.Released) : playerOwned;
    public bool Acquiring => Game == OriginalGame.X1 ? x1Captured : Game == OriginalGame.X2 ? x2Captured : captured;
    public X3CapsuleDialogueHUD Dialogue => dialogue;
    public X3CapsulePaletteControl.State? PaletteControl => paletteControl?.Snapshot;
    public X3CapsulePlayerAnimation.State? CelebrationState => celebration?.Snapshot;
    public X3PlayerWaitControl.State? WaitState => wait?.Snapshot;
    public byte? WaitImage => wait?.Waiting == true ? wait.Image : null;
    internal string ScenePaletteName => X3CapsulePalettes.Key(0x80, paletteControl?.SceneResource ?? 0xE4);
    internal string BeamPaletteName => paletteControl?.BeamResource is { } resource
        ? X3CapsulePalettes.Key(0xF0, resource) : X3CapsulePresentation.BodyKey(Enhanced);
    /// <summary>Source requests not modeled as generic effect samples. A game
    /// module may handle native music/palette/pose-specific scene operations.</summary>
    public event Action<ArmorCapsule, X3ArmorCapsuleWorldControl.Update> NativeRequest;

    protected override void OnCreate()
    {
        base.OnCreate(); SetAnimationNames("Original"); InitialAnimationName = "Original";
        SpawnOnNear = Respawnable = true; KillOnOffscreen = true;
        // Camera proximity uses the spatial partition, which is maintained only
        // for touching-enabled entities, including dormant placed sprites.
        CheckTouchingEntities = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        MirrorAnimationFromDirection = false;
    }
    protected override void OnCreated()
    {
        base.OnCreated(); RefreshConfiguredBody();
    }
    protected override void OnCreateResources()
    {
        if (SpriteSheet == null)
            throw new InvalidOperationException($"Capsule assets for {Game} were not prepared. Mount the corresponding data assembly before loading the level.");
        base.OnCreateResources();
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (Game == OriginalGame.X1) { SpawnX1(); return; }
        if (Game == OriginalGame.X2) { SpawnX2(); return; }
        if (Game != OriginalGame.X3) { Engine.LogWarning("This capsule behavior profile is not implemented yet.", GetType().Name); Kill(); return; }
        ApplyX3BodyPosition();
        rewardTriggered = false; Visible = Animating = false; Invincible = true;
        CheckTouchingEntities = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        owner = Engine.Entities.GetReferenceTo(Engine.Player);
        control = new((int)Sequence, !CheckOwnership || !GrantUpgrade ? ArmorCapsuleAdmission.Available :
            HyperChip ? Engine.InspectX3HyperChipCapsule() : Engine.InspectX3ArmorCapsule(Part, Enhanced));
        paletteControl = new(); PaletteName = X3CapsulePresentation.BodyKey(Enhanced);
        celebration = null; wait = null;
        initializedFrame = Engine.FrameCounter; forcedHeld = forcedPressed = Keys.NONE;
        playerBlockingSides = playerWallJumpSide = Direction.NONE;
        Advance();
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (Game == OriginalGame.X1)
        { if (!Engine.Paused && Engine.FrameCounter != x1InitializedFrame) x1Advance(); return; }
        if (Game == OriginalGame.X2)
        { if (!Engine.Paused && Engine.FrameCounter != x2InitializedFrame) x2Advance(); return; }
        if (!Engine.Paused && Engine.FrameCounter != initializedFrame) Advance();
    }
    private void Advance()
    {
        Player player = owner;
        if (playerOwned && (player == null || !player.Alive || player.MarkedToRemove || player.Dying))
        { Kill(); return; }
        if (player == null) { owner = Engine.Entities.GetReferenceTo(Engine.Player); player = owner; }
        bool suppressed = player == null || !player.Alive || player.MarkedToRemove || player.Dying ||
            player.PlayerSpawning || player.NoClip || player.IsCaptured || player.MountedVehicle != null;
        playerBlockingSides = playerWallJumpSide = Direction.NONE;
        if (!suppressed && control.Snapshot.Phase != X3ArmorCapsuleWorldControl.Phase.Initialize) ResolvePlayerSolids(player);
        if (celebration != null && player != null) AdvanceCelebration(player);
        bool Contact(X3CapsuleCollisionControl.Rectangle rectangle)
        {
            if (suppressed) return false;
            return X3CapsuleCollisionControl.Intersect(unchecked((ushort)Origin.X.Floor()), unchecked((ushort)Origin.Y.Floor()), rectangle,
                unchecked((ushort)player.Origin.X.Floor()), unchecked((ushort)player.Origin.Y.Floor()), PlayerContactBox(player)).Touching;
        }
        var reserved = new List<X3ArmorCapsuleParticleEffect>(4);
        bool AllocateParticle()
        {
            if (!Engine.Entities.TryCreate<X3ArmorCapsuleParticleEffect>(out var result, new { Enhanced, CapsuleOwner = this })) return false;
            reserved.Add(result.Target); return true;
        }
        var step = control.Advance(new(InteractionSuppressed: suppressed, OuterContact: Contact(X3CapsuleWorldData.Colliders[8]),
            InnerContact: Contact(X3CapsuleWorldData.Colliders[9]), CameraSettled: !CameraTarget.HasValue ||
                (sceneCamera?.Target != null ? Engine.Camera.LeftTop == Engine.Camera.PreviousScroll : Engine.Camera.LeftTop == CameraTarget.Value),
            OverlayInAcquisition: overlay?.Target?.AcquisitionAnimationActive == true), AllocateParticle, Engine.RNG.NextValue);
        if (step.Remove) { Kill(); return; }
        Visible = step.Draw;
        if (step.Draw) { SetCurrentAnimationByName("Original", step.Image); Animating = false; }
        if (step.Requests.HasFlag(X3ArmorCapsuleWorldControl.Request.InitializeBody)) CreateSolids();
        if (step.Requests.HasFlag(X3ArmorCapsuleWorldControl.Request.EnterScene))
        {
            if (step.AudioControlCommand == 0xF1) Engine.StopNativeEffectVoices();
            EnterCamera(); LockPlayer(player); //13:C145 requests04:D1CA before opening the body.
            Activated?.Invoke(this, player);
        }
        if (step.Requests.HasFlag(X3ArmorCapsuleWorldControl.Request.CreateHologram)) CreateHologram(player);
        if (step.Requests.HasFlag(X3ArmorCapsuleWorldControl.Request.CapturePlayer))
        {
            //13:C27E..C291 centers X and clears commands, not Y or ground contact.
            //Keep vertical collision active so an airborne entrant settles on the
            //base. Static stopped that contact while player AI selected a fall pose.
            var verticalSpeed = player.Velocity.Y;
            LockPlayer(player, waitForDialogue: false); wait?.Cancel(); captured = true;
            player.StopMoving();
            //STA09DD replaces the integer word; the player's subpixel byte stays.
            var centeredX = Origin.X.Floor() + player.Origin.X - player.Origin.X.Floor();
            player.Origin = (centeredX, player.Origin.Y);
            player.SetStandState(stop: false);
            player.Velocity = (0, verticalSpeed);
        }
        if (step.Acquisition is { } acquisition) ApplyAcquisition(player, acquisition, reserved);
        if (step.Requests.HasFlag(X3ArmorCapsuleWorldControl.Request.CompleteAcquisition))
        { ReleaseScene(); AcquisitionFinished?.Invoke(this, player); }
        if (step.SoundCommand is { } sound)
            Engine.PlayNativeSound(OriginalGame.X3, sound, "Armor capsule body", GetType().FullName);
        SyncSolids((step.AnimationFlags & 8) != 0);
        if (step.Requests != 0 || step.Acquisition.HasValue || step.AudioControlCommand.HasValue)
            NativeRequest?.Invoke(this, step);
    }
    private void ApplyAcquisition(Player player, X3ArmorCapsuleAcquisitionControl.Update step,
        List<X3ArmorCapsuleParticleEffect> reserved)
    {
        for (int i = 0; i < step.Particles.Count; i++)
        {
            var data = step.Particles[i]; var child = reserved[i];
            child.Origin = Origin.RoundToFloor() + new Vector(data.OffsetX, data.OffsetY);
            child.Direction = Direction; child.Layer = Layer; child.GrowthStage = data.GrowthStage; child.Spawn();
        }
        if (step.PaletteResource is { } palette) ApplyPaletteResource(palette);
        if (step.SoundCommand is { } sound)
            Engine.PlayNativeSound(OriginalGame.X3, sound, "Armor capsule acquisition", GetType().FullName);
        if (step.ForcedHeld is { } held) { forcedHeld = held; forcedPressed = step.Pressed; }
        switch (step.Boundary)
        {
            case X3ArmorCapsuleAcquisitionControl.Boundary.EndBeam:
                paletteControl.RestorePlayerPalette(); player.RefreshEquipmentPalette(); break;
            case X3ArmorCapsuleAcquisitionControl.Boundary.CreateIncomingOverlay: CreateOverlay(player, false); break;
            case X3ArmorCapsuleAcquisitionControl.Boundary.CreateOutgoingOverlay: CreateOverlay(player, true); break;
            case X3ArmorCapsuleAcquisitionControl.Boundary.RequestExitPose: celebration = new(); break;
            case X3ArmorCapsuleAcquisitionControl.Boundary.BeginWalkout:
                player.Static = savedStatic; player.InputLocked = false; captured = false; player.SetStandState(); break;
        }
    }
    private void CreateOverlay(Player player, bool outbound)
    {
        if (!Engine.Entities.TryCreate<X3ArmorCapsuleOverlayEffect>(out var result,
            new { PlayerOwner = player, CapsuleOwner = this, Part = HyperChip ? ArmorParts.Helmet : Part, Enhanced, HyperChip, Outbound = outbound })) return;
        overlay = result; result.Target.Spawn();
    }
    private void EnterCamera()
    {
        savedCameraBounds = Engine.CameraConstraintsBox;
        savedCameraFocus = Engine.Entities.GetReferenceTo(Engine.Camera.FocusOn); cameraOwned = true;
        if (CameraTarget is { } target)
        {
            var bounds = new Box(target.X, target.Y, Engine.Camera.Width, Engine.Camera.Height);
            // $13:C179 saves requested edges before pinning the view. Keep
            // focus on X so the same transition planner advances all edges.
            var controller = Engine.Entities.OfType<X3CameraBoundsController>().FirstOrDefault();
            if (controller != null && controller.TrySetSceneBounds(bounds, out var saved))
            {
                sceneCamera = Engine.Entities.GetReferenceTo(controller);
                savedCameraBounds = saved;
                return;
            }
            Engine.CameraConstraintsBox = bounds;
            Engine.Camera.MoveToLeftTop(target);
        }
    }
    private void LockPlayer(Player player, bool waitForDialogue = true)
    {
        if (playerOwned) return;
        owner = Engine.Entities.GetReferenceTo(player);
        savedInputLocked = player.InputLocked; savedStatic = player.Static; savedInvincible = player.Invincible;
        // $04:D1E2 sets the scene lock at +6E independently of the
        // finite recoil timer at +6B. Preserve any running countdown
        // before the engine's indefinite lock replaces it.
        int remaining = player.RemainingInvincibilityFrames;
        waitProtection = waitForDialogue && Game == OriginalGame.X3 && player.Physics is MegaManX3PhysicsProfile &&
            (!savedInvincible || remaining > 0) ? remaining : null;
        playerOwned = true; player.InputLocked = true; player.Invincible = true;
        // $13:C173 requests the wait at $04:D1CA. Neither that request
        // nor $04:9379 changes the idle palette selector at +$82.
        var charge = player.NativeBusterChargeState;
        bool keepSelector = waitForDialogue && Game == OriginalGame.X3 &&
            Engine.PlayerProfile.SourceGame == OriginalGame.X3 && player.Physics is MegaManX3PhysicsProfile &&
            player.UsesNativeCharge && player.NativeChargeGame == OriginalGame.X3 && Engine.SelectedSpecialWeapon == null &&
            charge is { Counter: 0, Phase: 0, PaletteLevel: 0, PaletteTimer: 0, PaletteIndex: not 0,
                FirstStored: 0, SecondStored: 0, SaberStored: 0 };
        player.CancelBusterCharge();
        if (keepSelector)
            player.RestoreNativeBusterCharge(charge);
        player.EndFiringPose();
        //04:D1CA requests action1E;04:8213 consumes it on the next player
        //update. The actor itself neither moves X nor clears his velocity.
        if (waitForDialogue) wait = new();
    }
    private void CreateHologram(Player player)
    {
        // $13:C597 claims a second enemy record. $05:C84E selects
        // priority two independently of the body at priority three.
        var slots = OwnsX3Slot ? CameraEventSpawner.X3EnemySlots : null;
        if (slots is { Pool.HasFree: false } || !Engine.Entities.TryCreate<X3ArmorCapsuleHologramEffect>(out var result, new
        { Stage = (int)Sequence, Admission = control.Snapshot.Admission, PlayerOwner = player, CapsuleOwner = this,
            Origin = Origin.RoundToFloor() + new Vector(0, 10), Direction, Layer = slots == null ? Layer : 0 })) return;
        if (slots != null)
        {
            var speaker = result.Target;
            if (!slots.TryReserveUntilDeath(speaker, out var slot))
                throw new InvalidOperationException("Hologram slot changed during allocation.");
            speaker.CameraEventSlotAddress = slot.Address;
            speaker.Origin = slot.ApplyFractions(speaker.Origin);
        }
        LockPlayer(player); hologram = result;
        result.Target.NativeRequest += OnHologramRequest; result.Target.Spawn();
    }
    private void OnHologramRequest(X3ArmorCapsuleHologramEffect source, X3ArmorCapsuleHologramControl.Update step)
    {
        // $05:C884..C88A writes the opposite facing to $0A41 once, before dialogue.
        if (step.Initialize && owner?.Target is { } player)
            player.Direction = source.Direction.Oposite();
        if (DialogueEntity is { } custom)
        {
            if (step.SetContinuation is { } customContinuation) custom.ContinuationPending = customContinuation;
            if (step.DialogueMessage.HasValue) { custom.Show(); source.DialogueSource = custom; }
            if (step.RestorePlayerAndCamera && !captured)
            { ReleaseScene(); DialogueFinished?.Invoke(this, owner?.Target); }
            return;
        }
        var hud = dialogue?.Target;
        if (hud is { MarkedToRemove: true } || hud is { Alive: false, Spawning: false }) hud = null;
        if (step.SetContinuation is { } flag)
        { continuation = flag; if (hud != null) hud.ContinuationPending = flag; }
        if (step.DialogueMessage is { } message)
        {
            if (hud == null)
            {
                // $02:FCCE claims a short record before starting the
                // window. A full pool cannot produce an unowned window.
                var effects = Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X3
                    ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
                if (effects is not { Pool.HasFree: false } && Engine.Entities.TryCreate<X3CapsuleDialogueHUD>(out var result,
                    new { InitialMessageId = DialogueMessage ?? message, ContinuationPending = continuation }))
                {
                    hud = result.Target;
                    if (effects != null)
                    {
                        if (!effects.TryReserveUntilDeath(hud, out var slot))
                            throw new InvalidOperationException("Dialogue slot changed during allocation.");
                        hud.CameraEventSlotAddress = slot.Address;
                    }
                    dialogue = result;
                    hud.Spawn();
                }
            }
            else hud.OpenMessage(DialogueMessage ?? message);
            source.DialogueSource = hud;
        }
        if (step.RestorePlayerAndCamera && !captured)
        { ReleaseScene(); DialogueFinished?.Invoke(this, owner?.Target); }
    }
    private void ReleaseScene()
    {
        wait?.RequestRelease();
        Player player = owner;
        if (playerOwned && player != null)
        {
            player.InputLocked = savedInputLocked;
            player.Static = savedStatic;
            if (waitProtection is > 0) player.MakeInvincible(waitProtection.Value);
            else player.Invincible = savedInvincible && waitProtection == null;
        }
        waitProtection = null;
        playerOwned = captured = false; forcedHeld = forcedPressed = Keys.NONE;
        if (!cameraOwned) return;
        Engine.Camera.FocusOn = savedCameraFocus?.Target;
        // $05:C9E6 restores all four requests before the next scroll.
        if (sceneCamera?.Target?.TrySetSceneBounds(savedCameraBounds, out _) != true)
            Engine.CameraConstraintsBox = savedCameraBounds;
        sceneCamera = null;
        cameraOwned = false;
    }
    public void ReadPhysicalInput(Player player, Keys physical) { }
    public PlayerInputOverlay GetInputOverlay(Player player) => playerOwned && ReferenceEquals(player, owner?.Target)
        ? new(forcedHeld, forcedPressed, ReplaceInput: true) : default;

    void IPlayerSolidContactSource.AddResolvedSolids(Player player, EntitySet<Sprite> solids)
    {
        // Both body controllers apply integer corrections after the player
        // moves. During X2 acquisition a second sweep against the two child
        // boxes would first discard the fraction just integrated by $08:A73E.
        if (Game == OriginalGame.X1 && ReferenceEquals(player, x1Owner?.Target))
        {
            if (x1Ceiling?.Target is { } upper) solids.Add(upper);
            if (x1Floor?.Target is { } lower) solids.Add(lower);
        }
        else if (Game == OriginalGame.X2 && x2Captured && ReferenceEquals(player, x2Owner?.Target))
        {
            if (x2Ceiling?.Target is { } upper) solids.Add(upper);
            if (x2Floor?.Target is { } lower) solids.Add(lower);
        }
    }

    public PlayerSolidContact GetPlayerSolidContact(Player player) => Game == OriginalGame.X1
        ? X1SolidContact(player) : Game == OriginalGame.X2 ? X2SolidContact(player) : ReferenceEquals(player, owner?.Target)
        ? new(playerBlockingSides, playerWallJumpSide) : default;

    public bool ControlsPlayer(Player player) => !captured && wait?.Active == true && ReferenceEquals(player, owner?.Target);
    public PlayerControlFrame AdvancePlayerControl(Player player)
    {
        // $04:81F4 precedes the wait dispatcher, including its first
        // visit. A pause or a repeated display has no player visit.
        if (waitProtection > 0) waitProtection--;
        var step = wait.AdvancePlayer(player);
        // $04:939F enters idle directly from movement. Keep the first
        // ground cell intact for the rest of the initialization visit.
        return step.ResetMovement && step.Pose == PlayerState.STAND && !player.Standing
            ? step with { HoldStandingCell = true } : step;
    }

    public string GetPlayerPaletteName(Player player) => playerOwned && ReferenceEquals(player, owner?.Target) &&
        paletteControl?.PlayerResource is { } resource ? X3CapsulePalettes.PlayerKey(resource) : null;

    public PlayerPoseOverlay? GetPlayerPose(Player player)
    {
        if (!ReferenceEquals(player, owner?.Target)) return null;
        bool Prepared(string key) => Engine.GetSpriteSheetByName(key) != null;
        if (playerOwned && celebration?.Presenting == true)
            return X3CapsulePresentation.SelectPlayerPose(Engine.PlayerArmorEquipment, Prepared);
        if (!captured && wait?.Waiting == true && !player.NoClip && Engine.PlayerProfile.UsesLegacyVisualProjection)
            return X3CapsulePresentation.SelectWaitPose(Engine.PlayerArmorEquipment, wait.Image,
                Engine.PlayerProfile.SourceGame ?? OriginalGame.X3, Prepared);
        return null;
    }

    private void AdvanceCelebration(Player player)
    {
        var step = celebration.Advance();
        if (!step.CrystalAndSound) return;
        Engine.PlayNativeSound(OriginalGame.X3, 0x1D, "Armor capsule celebration", GetType().FullName);
        if (Engine.Entities.TryCreate<X3CapsuleCrystalEffect>(out var result,
            new { CapsuleOwner = this, Origin = player.Origin.RoundToFloor(), Direction = player.Direction, Layer = player.Layer }))
        { crystal = result; result.Target.Spawn(); }
    }

    internal void ApplyPaletteResource(ushort resource)
    {
        paletteControl.Apply(resource);
        PaletteName = BeamPaletteName;
        // Native resources can write two banks at once. Update all owned
        // sprites, including children allocated earlier in this same update.
        foreach (var entity in Engine.Entities)
            switch (entity)
            {
                case X3ArmorCapsuleParticleEffect child when ReferenceEquals(child.CapsuleOwner, this):
                    child.PaletteName = BeamPaletteName; break;
                case X3ArmorCapsuleHologramEffect child when ReferenceEquals(child.CapsuleOwner, this):
                    child.PaletteName = ScenePaletteName; break;
                case X3ArmorCapsuleOverlayEffect child when ReferenceEquals(child.CapsuleOwner, this):
                    child.PaletteName = ScenePaletteName; break;
                case X3CapsuleCrystalEffect child when ReferenceEquals(child.CapsuleOwner, this):
                    child.PaletteName = ScenePaletteName; break;
            }
    }

    private void CreateSolids()
    {
        // Prepared compound solids provide ordinary sweeps/floor queries. The
        // actor pass separately handles native bounded initial overlap below.
        foreach (bool upper in new[] { true, false })
            if (Engine.Entities.TryCreate<CapsuleSolid>(out var result, new { Origin, Parent = this }))
            { if (upper) ceiling = result; else floor = result; result.Target.Spawn(); }
        SyncSolids(false);
    }
    private void SyncSolids(bool open)
    {
        solidsOpen = open;
        Box Bounds(X3CapsuleCollisionControl.Rectangle r) => new(r.X - r.HalfWidth, r.Y - r.HalfHeight, r.HalfWidth * 2, r.HalfHeight * 2);
        if (ceiling?.Target is { } upper)
        {
            upper.Bounds = Bounds(X3CapsuleWorldData.Colliders[open ? 2 : 0]);
            upper.CollisionData = IgnoreUpperSolidWhileWaiting ? CollisionData.NONE : CollisionData.SOLID;
        }
        if (floor?.Target is { } lower) lower.Bounds = Bounds(X3CapsuleWorldData.Colliders[open ? 3 : 1]);
    }
    private bool IgnoreUpperSolidWhileWaiting => !captured && wait?.Waiting == true;
    private static X3CapsuleCollisionControl.Rectangle PlayerContactBox(Player player)
    {
        var box = player.Hitbox;
        return new((short)(box.Center.X.Floor() - player.Origin.X.Floor()), (short)(box.Center.Y.Floor() - player.Origin.Y.Floor()),
            (byte)(box.Width.Floor() / 2), (byte)(box.Height.Floor() / 2));
    }
    private void ResolvePlayerSolids(Player player)
    {
        var step = X3CapsuleCollisionControl.ResolveBody(unchecked((ushort)Origin.X.Floor()), unchecked((ushort)Origin.Y.Floor()),
            unchecked((ushort)player.Origin.X.Floor()), unchecked((ushort)player.Origin.Y.Floor()), PlayerContactBox(player),
            solidsOpen, IgnoreUpperSolidWhileWaiting, player.Landed);
        player.Origin += new Vector(step.DeltaX, step.DeltaY);
        playerBlockingSides = step.Contact.BlockingSides;
        playerWallJumpSide = step.Contact.WallJumpSide;
        //13:C0BC sets the body's crush-suppression bit before both passes.
        //Ordinary capsules supply support/contact, never a crushing attack.
    }
    protected override void OnDeath()
    {
        if (Game == OriginalGame.X1) { DeathX1(); base.OnDeath(); return; }
        if (Game == OriginalGame.X2) { DeathX2(); base.OnDeath(); return; }
        ReleaseScene(); wait?.Cancel(); hologram?.Target?.Kill(); dialogue?.Target?.Kill();
        overlay?.Target?.Kill(); crystal?.Target?.Kill(); ceiling?.Target?.Kill(); floor?.Target?.Kill(); base.OnDeath();
    }
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => new(-33, -45, 66, 93);
    protected override Box GetCollisionBox() => Box.EMPTY_BOX;
}

/// <summary>Non-rendering collision component for the capsule's two solid regions.</summary>
public sealed class CapsuleSolid : Sprite
{
    [Precache] internal static void Precache() { }
    public Box Bounds
    {
        get;
        set { field = value; UpdatePartition(true); }
    }
    protected override void OnCreateResources() { }
    protected override void OnCreate()
    { base.OnCreate(); SpawnOnNear = Respawnable = KillOnOffscreen = false; }
    protected override void OnSpawn()
    {
        base.OnSpawn(); Visible = false; Static = true; Invincible = true;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CheckTouchingEntities = true; CollisionData = CollisionData.SOLID;
    }
    protected override void DoPhysics() { }
    protected override Box GetHitbox() => Bounds;
    protected override Box GetCollisionBox() => Bounds;
}
