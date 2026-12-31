using System;
using System.Collections.Generic;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>Native X1 ordinary capsule body, compound solids and scene host.
/// WorldControl alone advances acquisition; the player scene executes its
/// effects without starting a second acquisition clock.</summary>
public sealed partial class ArmorCapsule : ICameraUpdateObserver
{
    private static void PrecacheX1()
    {
        X1CapsulePresentation.PrecacheBody(Engine);
        Engine.PrecacheEntityAssets<X1CapsulePlayerScene>();
        Engine.PrecacheEntityAssets<X1ArmorCapsuleHologramEffect>();
        Engine.PrecacheEntityAssets<X1CapsuleDialogueHUD>();
        Engine.PrecacheEntityAssets<X1CapsulePortraitHUD>();
        Engine.PrecacheEntityAssets<CapsuleSolid>();
    }
    private X1ArmorCapsuleWorldControl x1Control;
    private EntityReference<Player> x1Owner;
    private EntityReference<X1CapsulePlayerScene> x1PlayerScene;
    private EntityReference<X1ArmorCapsuleHologramEffect> x1Hologram;
    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference<X1CapsuleEmergenceEffect> x1Emergence;
    private EntityReference<X1CapsuleDialogueHUD> x1Dialogue;
    private EntityReference<X1CapsulePortraitHUD> x1Portrait;
    private EntityReference<CapsuleSolid> x1Ceiling, x1Floor;
    private EntityReference x1SavedCameraFocus;
    private Box x1SavedCameraBounds;
    [XSharp.Serialization.NamedSnapshotOnly] private Box? x1PanLimits;
    private bool x1CameraOwned, x1Captured, x1SolidsOpen;
    private bool x1CameraEntryPending, x1CameraReturnPending;
    private bool x1CameraAtTarget, x1CameraSettled;
    private long x1InitializedFrame;
    private Direction x1PlayerBlockingSides, x1PlayerWallJumpSide;
    private int X1Stage => Part switch
    { ArmorParts.Body => 2, ArmorParts.Arms => 4, ArmorParts.Helmet => 5, ArmorParts.Legs => 8,
        _ => throw new InvalidOperationException("The X1 capsule profile requires one ordinary part.") };
    public X1ArmorCapsuleWorldControl.State? X1ControlState => x1Control?.Snapshot;

    [XSharp.Serialization.NamedSnapshotOnly] private bool x1RestoringReleased;

    // The $08/$10 loop remains live after the mandatory boots scene. Only
    // new proximity requests are suppressed once the player can dash.
    internal bool CanRestoreX1Body(bool released) => released
        ? !RequireStrictX1Dash || Engine.PlayerProfile is StrictMegaManXPlayerProfile && Engine.CanPlayerDash
        : CanSpawnFromProximity();

    internal void RestoreX1Body(bool released, int entry, byte remaining, Action<Entity> spawn)
    {
        // Bypass the admission check only during this synchronous spawn.
        // Ordinary proximity spawns must still reject an owned upgrade.
        x1RestoringReleased = released;
        try { spawn(this); }
        finally { x1RestoringReleased = false; }
        if (!Alive || MarkedToRemove || x1Control?.Snapshot.Phase != X1ArmorCapsuleWorldControl.Phase.Idle)
            throw new InvalidOperationException("The imported capsule did not enter idle.");
        int animation = released ? 2 : 0;
        x1Control.Restore(x1Control.Snapshot with
        {
            Phase = released ? X1ArmorCapsuleWorldControl.Phase.WaitForDespawn : X1ArmorCapsuleWorldControl.Phase.Idle,
            AlreadyAcquired = released, Animation = animation, Entry = entry, AnimationRemaining = remaining
        });
        var cell = X1CapsuleWorldData.Animations[animation][entry];
        SetCurrentAnimationByName("Original", cell.Image);
        x1SyncSolids((cell.Flags & 8) != 0);
        Animating = false;
        Visible = true;
    }

    public X1CapsulePlayerScene PlayerScene => x1PlayerScene;
    public X1CapsuleDialogueHUD X1Dialogue => x1Dialogue;
    private void SpawnX1()
    {
        Visible = Animating = false; Invincible = true;
        if (!x1RestoringReleased && !PlayerMeetsPresenceRequirement) { Kill(); return; }
        x1Emergence = null;
        x1Owner = Engine.Entities.GetReferenceTo(Engine.Player);
        rewardTriggered = false;
        x1Control = new(X1Stage, !x1RestoringReleased && CheckOwnership && GrantUpgrade &&
            Engine.InspectArmorCapsule(OriginalGame.X1, Part) == ArmorCapsuleAdmission.AlreadyAcquired);
        x1InitializedFrame = Engine.FrameCounter; x1Captured = false; x1PlayerBlockingSides = x1PlayerWallJumpSide = Direction.NONE;
        x1Advance();
    }
    private void x1Advance()
    {
        Player player = x1Owner;
        if (player == null) { x1Owner = Engine.Entities.GetReferenceTo(Engine.Player); player = x1Owner; }
        if (x1Captured && (player == null || !player.Alive || player.Dying || player.MarkedToRemove)) { Kill(); return; }
        bool suppressed = player == null || !player.Alive || player.Dying || player.MarkedToRemove ||
            player.PlayerSpawning || player.NoClip || player.IsCaptured || player.MountedVehicle != null;
        x1PlayerBlockingSides = x1PlayerWallJumpSide = Direction.NONE;
        if (!suppressed && x1Control.Snapshot.Phase != X1ArmorCapsuleWorldControl.Phase.Initialize)
        {
            var step = X1CapsuleCollisionControl.ResolveBody((ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(),
                (ushort)player.Origin.X.Floor(), (ushort)player.Origin.Y.Floor(), x1PlayerBox(player), x1SolidsOpen, player.Landed);
            player.Origin += new Vector(step.DeltaX, step.DeltaY);
            x1PlayerBlockingSides = step.Contact.BlockingSides; x1PlayerWallJumpSide = step.Contact.WallJumpSide;
        }
        bool Contact(X3CapsuleCollisionControl.Rectangle box) => !suppressed && X3CapsuleCollisionControl.Intersect(
            (ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(), box, (ushort)player.Origin.X.Floor(),
            (ushort)player.Origin.Y.Floor(), x1PlayerBox(player)).Touching;
        var reserved = new List<X1ArmorCapsuleParticleEffect>(4);
        bool Allocate() => X1CapsuleEffectSlots.TryReserveParticle(PlayerScene, reserved);
        var update = x1Control.Advance(new(InteractionSuppressed: suppressed,
            OuterContact: Contact(X1CapsuleWorldData.Colliders[8]), InnerContact: Contact(X1CapsuleWorldData.Colliders[9]),
            CameraSettled: !CameraTarget.HasValue || x1CameraSettled,
            MaterialAtRiseProbe: (byte)((int)(Engine.World.ForegroundLayout.GetMapFrom(
                Origin + new Vector(0, 44) + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE) & 0x3F),
            GlobalFrame: unchecked((byte)Engine.FrameCounter)), Allocate, Engine.RNG.NextValue,
            tryAllocateRisingDebris: _ => false); // Native rise VFX adapters are pending; do not substitute unrelated effects.
        if (update.Remove) { Kill(); return; }
        if (update.MotionY != 0) Origin += new Vector(0, update.MotionY);
        Visible = update.Draw;
        if (update.Draw) { SetCurrentAnimationByName("Original", update.Image); Animating = false; }
        if (update.Requests.HasFlag(X1ArmorCapsuleWorldControl.Request.InitializeBody)) x1CreateSolids();
        if (update.Requests.HasFlag(X1ArmorCapsuleWorldControl.Request.CreateEmergence))
            X1CapsuleEffectSlots.TrySpawnEmergence(this, out x1Emergence);
        if (update.Requests.HasFlag(X1ArmorCapsuleWorldControl.Request.EnterScene))
        {
            if (update.AudioControlCommand == 0xF1) Engine.StopNativeEffectVoices();
            x1EnterCamera(); if (!x1EnsurePlayerScene(player)) return;
            Activated?.Invoke(this, player);
        }
        if (update.Requests.HasFlag(X1ArmorCapsuleWorldControl.Request.CreateHologram)) x1CreateHologram();
        if (update.Requests.HasFlag(X1ArmorCapsuleWorldControl.Request.CapturePlayer))
            x1Captured = true;
        if (update.Acquisition is { } acquisition)
        {
            // Inner contact selects acquisition. Its first update centers the
            // player after the last free movement has supplied the new fraction.
            if (acquisition.Boundary == X1ArmorCapsuleAcquisitionControl.Boundary.BeginAcquisition)
            {
                if (!x1EnsurePlayerScene(player)) return;
                PlayerScene?.RequestCaptureAt(Origin.X);
            }
            PlayerScene?.ApplyAcquisitionUpdate(acquisition, reserved, Part, Origin, Direction, Layer);
        }
        if (update.Requests.HasFlag(X1ArmorCapsuleWorldControl.Request.CompleteAcquisition))
        { x1Captured = false; x1ReleaseScene(); AcquisitionFinished?.Invoke(this, player); }
        if (update.SoundCommand is { } sound)
            Engine.PlayNativeSound(OriginalGame.X1, sound, "Armor capsule body", GetType().FullName);
        x1SyncSolids((update.AnimationFlags & 8) != 0);
    }
    private bool x1EnsurePlayerScene(Player player)
    {
        if (PlayerScene is { Phase: not X1CapsulePlayerScene.ScenePhase.Released, MarkedToRemove: false }) return true;
        PlayerScene?.Kill();
        if (Engine.Entities.TryCreate<X1CapsulePlayerScene>(out var child, new { PlayerOwner = player, CapsuleOwner = this }))
        { x1PlayerScene = child; child.Target.Spawn(); return true; }
        Kill(); return false;
    }
    private void x1EnterCamera()
    {
        x1SavedCameraBounds = Engine.CameraConstraintsBox;
        x1SavedCameraFocus = Engine.Entities.GetReferenceTo(Engine.Camera.FocusOn); x1CameraOwned = true;
        x1CameraAtTarget = x1CameraSettled = false;
        x1CameraEntryPending = CameraTarget.HasValue;
    }
    // X1's camera has already tracked the player on the activation frame.
    // Publish the new target after tracking, for the following update.
    void ICameraUpdateObserver.OnCameraUpdated()
    {
        if (x1CameraReturnPending)
        {
            x1CameraReturnPending = false;
            Engine.CameraConstraintsBox = x1SavedCameraBounds;
            Engine.Camera.RestoreFocus(x1SavedCameraFocus?.Target, 2);
            if (x1PanLimits is { } limits && x1SavedCameraFocus?.Target is Player player)
                Engine.Camera.PublishX1PanLimits(player, limits);
            x1PanLimits = null;
            x1CameraOwned = false;
        }
        else if (x1CameraOwned && CameraTarget is { } target)
        {
            if (x1CameraEntryPending)
            {
                x1CameraEntryPending = false;
                x1PanLimits = Engine.Camera.CaptureX1PanLimits();
                Engine.CameraConstraintsBox = new(target.X, target.Y, Engine.Camera.Width, Engine.Camera.Height);
                Engine.Camera.MoveToLeftTop(target, (2, 2));
            }
            if (x1PanLimits is { } limits && x1SavedCameraFocus?.Target is Player player)
                x1PanLimits = Engine.Camera.PublishX1PanLimits(player, limits);
            // Wait until a complete camera update has held the target position.
            bool atTarget = Engine.Camera.LeftTop == target;
            x1CameraSettled = atTarget && x1CameraAtTarget;
            x1CameraAtTarget = atTarget;
        }
    }
    private void x1ReleaseScene(bool afterCamera = false)
    {
        PlayerScene?.Release();
        if (!x1CameraOwned) return;
        x1CameraEntryPending = false;
        x1CameraReturnPending = afterCamera && CameraTarget.HasValue;
        if (x1CameraReturnPending) return;
        x1PanLimits = null;
        Engine.CameraConstraintsBox = x1SavedCameraBounds; Engine.Camera.FocusOn = x1SavedCameraFocus?.Target;
        x1CameraOwned = false;
    }
    private void x1CreateHologram()
    {
        if (!X1CapsuleSceneSlots.TryCreateHologram(this, X1Stage, out var child)) return;
        x1Hologram = child; child.Target.NativeRequest += x1OnHologramRequest; child.Target.Spawn();
    }
    private void x1OnHologramRequest(X1ArmorCapsuleHologramEffect source, X1ArmorCapsuleHologramControl.Update step)
    {
        //88:A7DF writes the opposite of Light's facing into the player request.
        if (step.Initialize && x1Owner?.Target is { } player) player.Direction = source.Direction.Oposite();
        if (DialogueEntity is { } custom)
        {
            if (step.DialogueMessage.HasValue) { custom.Show(); source.DialogueSource = custom; }
            if (step.RestorePlayerAndCamera && !x1Captured)
            { x1ReleaseScene(afterCamera: true); DialogueFinished?.Invoke(this, x1Owner?.Target); }
            return;
        }
        if (step.DialogueMessage is { } message && X1CapsuleEffectSlots.TryOpenWindow(X1Stage,
            (byte)(DialogueMessage ?? message), out var hud))
        { x1Dialogue = hud; hud.Target.Spawn(); source.DialogueSource = hud.Target; }
        if (step.CreatePortrait && x1Dialogue?.Target is { } text &&
            X1CapsuleSceneSlots.TryCreatePortrait(source, text, out var face))
        { x1Portrait = face; face.Target.Spawn(); }
        if (step.RestorePlayerAndCamera && !x1Captured)
        { x1ReleaseScene(afterCamera: true); DialogueFinished?.Invoke(this, x1Owner?.Target); }
    }
    private static X3CapsuleCollisionControl.Rectangle x1PlayerBox(Player player)
    {
        var box = player.Hitbox;
        return new((short)(box.Center.X.Floor() - player.Origin.X.Floor()), (short)(box.Center.Y.Floor() - player.Origin.Y.Floor()),
            (byte)(box.Width.Floor() / 2), (byte)(box.Height.Floor() / 2));
    }
    private void x1CreateSolids()
    {
        foreach (bool upper in new[] { true, false })
            if (Engine.Entities.TryCreate<CapsuleSolid>(out var child, new { Origin, Parent = this }))
            { if (upper) x1Ceiling = child; else x1Floor = child; child.Target.Spawn(); }
        x1SyncSolids(false);
    }
    private void x1SyncSolids(bool open)
    {
        x1SolidsOpen = open;
        Box Bounds(int index)
        {
            var r = X1CapsuleWorldData.Colliders[index];
            return new(r.X - r.HalfWidth, r.Y - r.HalfHeight, r.HalfWidth * 2, r.HalfHeight * 2);
        }
        if (x1Ceiling?.Target is { } upper) upper.Bounds = Bounds(open ? 2 : 0);
        if (x1Floor?.Target is { } lower) lower.Bounds = Bounds(open ? 3 : 1);
    }
    private PlayerSolidContact X1SolidContact(Player player) => ReferenceEquals(player, x1Owner?.Target)
        ? new(x1PlayerBlockingSides, x1PlayerWallJumpSide) : default;

    // $82:827D loads OBJ2/palette 4 for the body, including during
    // emergence. The first opaque record cuts out part of that image
    // before the two OBJ priorities are compared with the tile planes.
    public override byte? OriginalObjectPriority => Game == OriginalGame.X1 ? (byte)2 : base.OriginalObjectPriority;
    public override byte? OriginalObjectPalette => Game == OriginalGame.X1 ? (byte)4 : base.OriginalObjectPalette;

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (Game != OriginalGame.X1 ||
            x1Emergence?.Target is not { Alive: true, Visible: true, MarkedToRemove: false } plate ||
            PixelOrigin.X != plate.PixelOrigin.X)
        {
            base.RenderAnimation(target, animation);
            return;
        }
        int height = (plate.PixelOrigin.Y - PixelOrigin.Y).Floor();
        if (height is < 0 or >= 96)
        {
            base.RenderAnimation(target, animation);
            return;
        }
        // Image 13 is 48×96. Its two upper rows have notches, then all
        // remaining pixels are opaque. Retain the full frame's pivot.
        Draw(0, 8, 2);
        Draw(8, 8, 0);
        Draw(16, 16, 1);
        Draw(32, 8, 0);
        Draw(40, 8, 2);

        void Draw(int x, int width, int extra)
        {
            int h = System.Math.Min(height + extra, 96);
            if (h > 0) animation.RenderRegion(target, new Box(x, 0, width, h));
        }
    }

    private void DeathX1()
    {
        x1ReleaseScene(); PlayerScene?.Kill(); x1Hologram?.Target?.Kill(); x1Dialogue?.Target?.Kill(); x1Portrait?.Target?.Kill();
        x1Ceiling?.Target?.Kill(); x1Floor?.Target?.Kill();
    }
}
