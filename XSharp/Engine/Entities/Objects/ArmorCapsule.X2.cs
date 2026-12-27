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

/// <summary>Native X2 ordinary capsule body, compound solids and scene host.
/// WorldControl alone advances acquisition; the player scene executes its
/// effects without starting a second acquisition clock.</summary>
public sealed partial class ArmorCapsule
{
    private static void PrecacheX2()
    {
        X2CapsulePresentation.PrecacheBody(Engine);
        Engine.PrecacheEntityAssets<X2CapsulePlayerScene>();
        Engine.PrecacheEntityAssets<X2ArmorCapsuleHologramEffect>();
        Engine.PrecacheEntityAssets<X2CapsuleDialogueHUD>();
        Engine.PrecacheEntityAssets<X2CapsulePortraitHUD>();
        Engine.PrecacheEntityAssets<CapsuleSolid>();
    }
    public event Action<ArmorCapsule, X2ArmorCapsuleWorldControl.Update> NativeX2Request;
    private X2ArmorCapsuleWorldControl x2Control;
    private EntityReference<Player> x2Owner;
    private EntityReference<X2CapsulePlayerScene> x2PlayerScene;
    private EntityReference<X2ArmorCapsuleHologramEffect> x2Hologram;
    private EntityReference<X2CapsuleDialogueHUD> x2Dialogue;
    private EntityReference<X2CapsulePortraitHUD> x2Portrait;
    private EntityReference<CapsuleSolid> x2Ceiling, x2Floor;
    private EntityReference x2SavedCameraFocus;
    private Box x2SavedCameraBounds;
    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference<NativeCameraBoundsController> x2SceneCamera;
    private bool x2CameraOwned, x2Captured, x2SolidsOpen;
    private long x2InitializedFrame;
    private Direction x2PlayerBlockingSides, x2PlayerWallJumpSide;
    private int X2Stage => Part switch
    { ArmorParts.Body => 1, ArmorParts.Arms => 8, ArmorParts.Helmet => 6, ArmorParts.Legs => 7,
        _ => throw new InvalidOperationException("The X2 capsule profile requires one ordinary part.") };
    public X2ArmorCapsuleWorldControl.State? X2ControlState => x2Control?.Snapshot;
    public X2CapsulePlayerScene X2PlayerScene => x2PlayerScene;
    public X2CapsuleDialogueHUD X2Dialogue => x2Dialogue;
    private void SpawnX2()
    {
        ApplyX2BodyPosition();
        Visible = Animating = false; Invincible = true;
        if (!PlayerMeetsPresenceRequirement) { Kill(); return; }
        x2Owner = Engine.Entities.GetReferenceTo(Engine.Player);
        rewardTriggered = false;
        x2Control = new(X2Stage, CheckOwnership && GrantUpgrade && Engine.InspectArmorCapsule(OriginalGame.X2, Part) == ArmorCapsuleAdmission.AlreadyAcquired);
        x2InitializedFrame = Engine.FrameCounter; x2Captured = false; x2PlayerBlockingSides = x2PlayerWallJumpSide = Direction.NONE;
        if (InitialCameraMinimumX is { } minimum)
        {
            var bounds = Engine.CameraConstraintsBox;
            Engine.CameraConstraintsBox = new(minimum, bounds.Top, bounds.Right - minimum, bounds.Height);
        }
        x2Advance();
    }
    // A partial movie import may start after Light has already left. Restore
    // the open animation and both collision shapes without running scene events.
    internal void RestoreOpenX2(int entry, byte remaining)
    {
        x2Control.Restore(x2Control.Snapshot with
        {
            Phase = X2ArmorCapsuleWorldControl.Phase.Open, Animation = 2, Entry = entry,
            AnimationRemaining = remaining
        });
        x2InitializedFrame = Engine.FrameCounter;
        x2PlayerBlockingSides = x2PlayerWallJumpSide = Direction.NONE;
        Visible = true;
        SetCurrentAnimationByName("Original", X2CapsuleWorldData.Animations[2][entry].Image);
        Animating = false;
        x2SyncSolids(true);
    }

    private void x2Advance()
    {
        Player player = x2Owner;
        if (player == null) { x2Owner = Engine.Entities.GetReferenceTo(Engine.Player); player = x2Owner; }
        if (x2Control.Snapshot.Phase == X2ArmorCapsuleWorldControl.Phase.Acquiring &&
            (player == null || !player.Alive || player.Dying || player.MarkedToRemove)) { Kill(); return; }
        bool suppressed = player == null || !player.Alive || player.Dying || player.MarkedToRemove ||
            player.PlayerSpawning || player.NoClip || player.IsCaptured || player.MountedVehicle != null;
        x2PlayerBlockingSides = x2PlayerWallJumpSide = Direction.NONE;
        if (!suppressed && x2Control.Snapshot.Phase != X2ArmorCapsuleWorldControl.Phase.Initialize)
        {
            var step = X3CapsuleCollisionControl.ResolveBody((ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(),
                (ushort)player.Origin.X.Floor(), (ushort)player.Origin.Y.Floor(), x2PlayerBox(player), x2SolidsOpen, false, player.Landed, X2CapsuleWorldData.Colliders, suppressCrush: true);
            player.Origin += new Vector(step.DeltaX, step.DeltaY);
            x2PlayerBlockingSides = step.Contact.BlockingSides; x2PlayerWallJumpSide = step.Contact.WallJumpSide;
        }
        bool Contact(X3CapsuleCollisionControl.Rectangle box) => !suppressed && X3CapsuleCollisionControl.Intersect(
            (ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(), box, (ushort)player.Origin.X.Floor(),
            (ushort)player.Origin.Y.Floor(), x2PlayerBox(player)).Touching;
        var reserved = new List<X2ArmorCapsuleParticleEffect>(4);
        bool Allocate()
        {
            if (X2PlayerScene == null) return false;
            if (!Engine.Entities.TryCreate<X2ArmorCapsuleParticleEffect>(out var child, new { SceneOwner = X2PlayerScene })) return false;
            reserved.Add(child.Target); return true;
        }
        var update = x2Control.Advance(new(InteractionSuppressed: suppressed,
            OuterContact: Contact(X2CapsuleWorldData.Colliders[8]), InnerContact: Contact(X2CapsuleWorldData.Colliders[9]),
            // $29:94A0 waits for two identical scroll positions.
            CameraSettled: !CameraTarget.HasValue || (x2SceneCamera?.Target != null
                ? Engine.Camera.EventScroll == Engine.Camera.PreviousScroll : Engine.Camera.LeftTop == CameraTarget.Value),
            MaterialAtRiseProbe: (byte)((int)(Engine.World.ForegroundLayout.GetMapFrom(
                Origin + new Vector(0, 44) + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE) & 0x3F)), Allocate, Engine.RNG.NextValue);
        if (update.Remove) { Kill(); return; }
        if (update.MotionY != 0) Origin += new Vector(0, update.MotionY);
        Visible = update.Draw;
        if (update.Draw) { SetCurrentAnimationByName("Original", update.Image); Animating = false; }
        if (update.Requests.HasFlag(X2ArmorCapsuleWorldControl.Request.InitializeBody)) x2CreateSolids();
        if (update.Requests.HasFlag(X2ArmorCapsuleWorldControl.Request.EnterScene))
        {
            if (update.AudioControlCommand == 0xF1) Engine.StopNativeEffectVoices();
            x2EnterCamera(); if (!x2EnsurePlayerScene(player)) return;
            Activated?.Invoke(this, player);
        }
        if (update.Requests.HasFlag(X2ArmorCapsuleWorldControl.Request.CreateHologram)) x2CreateHologram();
        if (update.Requests.HasFlag(X2ArmorCapsuleWorldControl.Request.CapturePlayer))
        {
            if (!x2EnsurePlayerScene(player)) return;
            x2Captured = true;
            X2PlayerScene?.RequestCaptureAt(Origin.X);
        }
        if (update.Acquisition is { } acquisition)
            X2PlayerScene?.ApplyAcquisitionUpdate(acquisition, reserved, Part, Origin, Direction, Layer);
        if (update.Requests.HasFlag(X2ArmorCapsuleWorldControl.Request.CompleteAcquisition))
        { x2Captured = false; x2ReleaseScene(); AcquisitionFinished?.Invoke(this, player); }
        if (update.SoundCommand is { } sound)
            Engine.PlayNativeSound(OriginalGame.X2, sound, "Armor capsule body", GetType().FullName);
        x2SyncSolids((update.AnimationFlags & 8) != 0);
        NativeX2Request?.Invoke(this, update);
    }
    private bool x2EnsurePlayerScene(Player player)
    {
        if (X2PlayerScene is { Phase: not X2CapsulePlayerScene.ScenePhase.Released, MarkedToRemove: false }) return true;
        X2PlayerScene?.Kill();
        if (Engine.Entities.TryCreate<X2CapsulePlayerScene>(out var child, new { PlayerOwner = player, CapsuleOwner = this }))
        { x2PlayerScene = child; child.Target.Spawn(); return true; }
        Kill(); return false;
    }
    private void x2EnterCamera()
    {
        x2SavedCameraBounds = Engine.CameraConstraintsBox;
        x2SavedCameraFocus = Engine.Entities.GetReferenceTo(Engine.Camera.FocusOn); x2CameraOwned = true;
        if (CameraTarget is { } target)
        {
            var bounds = new Box(target.X, target.Y, Engine.Camera.Width, Engine.Camera.Height);
            // $29:9445 saves the four requests before pinning both axes.
            // The native camera consumes this change in the same update.
            var controller = NativeCameraBoundsController.FindX2(Engine);
            if (controller != null && controller.TrySetSceneBounds(bounds, out var saved))
            {
                x2SceneCamera = Engine.Entities.GetReferenceTo(controller);
                x2SavedCameraBounds = saved;
                return;
            }
            Engine.CameraConstraintsBox = bounds;
            Engine.Camera.MoveToLeftTop(target);
        }
    }
    private void x2ReleaseScene()
    {
        X2PlayerScene?.Release();
        if (!x2CameraOwned) return;
        if (Engine.Camera.FocusOn != x2SavedCameraFocus?.Target)
            Engine.Camera.FocusOn = x2SavedCameraFocus?.Target;
        // $29:B50D restores those requests before the camera pass.
        if (x2SceneCamera?.Target?.TrySetSceneBounds(x2SavedCameraBounds, out _) != true)
            Engine.CameraConstraintsBox = x2SavedCameraBounds;
        x2SceneCamera = null;
        x2CameraOwned = false;
    }
    private void x2CreateHologram()
    {
        if (!Engine.Entities.TryCreate<X2ArmorCapsuleHologramEffect>(out var child, new
            { Stage = X2Stage, Origin = Origin.RoundToFloor() + new Vector(0, 10), Direction, Layer })) return;
        x2Hologram = child; child.Target.NativeRequest += x2OnHologramRequest; child.Target.Spawn();
    }
    private void x2OnHologramRequest(X2ArmorCapsuleHologramEffect source, X2ArmorCapsuleHologramControl.Update step)
    {
        //29:B416 writes the player facing opposite to Light.
        if (step.Initialize && x2Owner?.Target is { } player) player.Direction = source.Direction.Oposite();
        if (DialogueEntity is { } custom)
        {
            if (step.DialogueMessage.HasValue) { custom.Show(); source.DialogueSource = custom; }
            if (step.RestorePlayerAndCamera && !x2Captured)
            { x2ReleaseScene(); DialogueFinished?.Invoke(this, x2Owner?.Target); }
            return;
        }
        if (step.DialogueMessage is { } message && Engine.Entities.TryCreate<X2CapsuleDialogueHUD>(out var hud,
            new { InitialMessageId = (byte?)(DialogueMessage ?? message), Layer = 0 }))
        { x2Dialogue = hud; hud.Target.Spawn(); source.DialogueSource = hud.Target; }
        if (step.CreatePortrait && x2Dialogue?.Target is { } text &&
            Engine.Entities.TryCreate<X2CapsulePortraitHUD>(out var face, new { Stage = X2Stage, DialogueSource = text, Layer = 1 }))
        { x2Portrait = face; face.Target.Spawn(); }
        if (step.RestorePlayerAndCamera && !x2Captured)
        { x2ReleaseScene(); DialogueFinished?.Invoke(this, x2Owner?.Target); }
    }
    private static X3CapsuleCollisionControl.Rectangle x2PlayerBox(Player player)
    {
        var box = player.Hitbox;
        return new((short)(box.Center.X.Floor() - player.Origin.X.Floor()), (short)(box.Center.Y.Floor() - player.Origin.Y.Floor()),
            (byte)(box.Width.Floor() / 2), (byte)(box.Height.Floor() / 2));
    }
    private void x2CreateSolids()
    {
        foreach (bool upper in new[] { true, false })
            if (Engine.Entities.TryCreate<CapsuleSolid>(out var child, new { Origin, Parent = this }))
            { if (upper) x2Ceiling = child; else x2Floor = child; child.Target.Spawn(); }
        x2SyncSolids(false);
    }
    private void x2SyncSolids(bool open)
    {
        x2SolidsOpen = open;
        Box Bounds(int index)
        {
            var r = X2CapsuleWorldData.Colliders[index];
            return new(r.X - r.HalfWidth, r.Y - r.HalfHeight, r.HalfWidth * 2, r.HalfHeight * 2);
        }
        if (x2Ceiling?.Target is { } upper) upper.Bounds = Bounds(open ? 2 : 0);
        if (x2Floor?.Target is { } lower) lower.Bounds = Bounds(open ? 3 : 1);
    }
    private PlayerSolidContact X2SolidContact(Player player) => ReferenceEquals(player, x2Owner?.Target)
        ? new(x2PlayerBlockingSides, x2PlayerWallJumpSide) : default;
    private void DeathX2()
    {
        x2ReleaseScene(); X2PlayerScene?.Kill(); x2Hologram?.Target?.Kill(); x2Dialogue?.Target?.Kill(); x2Portrait?.Target?.Kill();
        x2Ceiling?.Target?.Kill(); x2Floor?.Target?.Kill();
    }
}
