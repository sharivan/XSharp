using System;
using System.Linq;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Math.Geometry;
using Phase = XSharp.Bosses.X2.OverdriveRocketControl.State;

namespace XSharp.Bosses.X2;

/// <summary>Stage 07 entrance. BG2 carries the art, two solid rectangles carry the player.</summary>
public sealed class OverdriveRocket : Sprite, IBackgroundScrollSource, ICameraShakeSource, IPlayerSolidContactSource, IPlayerControlSource, IX2FlashSource
{
    public OverdriveRocketControl Control { get; private set; } = new();
    private enum LaunchAction : byte { None, Start, Aim, Fire, Return }
    [XSharp.Serialization.NamedSnapshotOnly] private LaunchAction action;
    [XSharp.Serialization.NamedSnapshotOnly] private byte actionTimer;

    bool IPlayerControlSource.ControlsPlayer(Player player) =>
        attached && player == Engine.Player;

    PlayerControlFrame IPlayerControlSource.AdvancePlayerControl(Player player)
    {
        // $08:DD43 posts $C0 during the object pass. The player starts
        // $40 next update, before weapon allocation and rocket movement.
        // The muzzle pose uses the ordinary standing animation, which
        // normally stops the player. $40 retains the landing speed.
        var stored = player.Velocity;
        switch (action)
        {
            case LaunchAction.Start:
                player.BeginRocketBuster();
                actionTimer = 10;
                action = LaunchAction.Aim;
                break;
            case LaunchAction.Aim:
                if (--actionTimer == 0)
                {
                    actionTimer = 200;
                    action = LaunchAction.Fire;
                }
                break;
            case LaunchAction.Fire:
                if (--actionTimer != 0) player.AdvanceRocketBuster();
                else action = LaunchAction.Return;
                break;
            case LaunchAction.Return:
                player.EndRocketBuster();
                action = LaunchAction.None;
                break;
        }
        return new(stored, Vector.NULL_VECTOR, PlayerState.STAND, AnimationStart: -1);
    }

    private EntityReference<OverdriveRocketNose> nose;
    private SteppedShakeControl shake = new();
    private bool attached, wasInvincible, wasStatic, fixedLeft;
    [XSharp.Serialization.NamedSnapshotOnly] private Direction contact, wall;
    // $01:CB86, CBF8 and CC26 call $08:DFA9, which sets bit 1 of $1E88.
    public bool PublishesEventScroll => true;
    public bool CameraShakeActive => shake.Active;
    public Vector CameraShakeOffset => new(0, shake.Offset);
    public bool ControlsBackground => Control.Mode is >= Phase.Preparing and <= Phase.Whitening;
    public bool BackgroundVisible => Control.Visible;
    X2FlashWindow? IX2FlashSource.ActiveFlash =>
        Control.AdditiveLight ? new(0, 255, (byte)Control.WhiteLevel) : null;
    // The rocket is high BG2. Low BG1 fills the entire shaft, including
    // the launch pad. Neither layer should cover X during the ascent.
    public bool UpperBackgroundOverTerrain => Control.Visible;
    public bool RepeatHorizontally => false;
    public Vector BackgroundCameraPosition => new Vector(1408, 496) + Engine.Camera.LeftTop.RoundToFloor() - Origin.RoundToFloor();

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<OverdriveRocketNose>();
        X2PlayerWaitAdapter.Precache(Engine);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Overlay-5E");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        attached = fixedLeft = false;
        action = LaunchAction.None;
        actionTimer = 0;
        contact = wall = Direction.NONE;
        shake = new();
        Control.Initialize(Origin);
    }

    protected override Box GetHitbox() => new(-32, -5, 64, 192);
    protected override void DoPhysics() { }

    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        player == Engine.Player ? attached ? new(Direction.DOWN) : new(contact, wall) : default;

    private Direction ResolveSolid(Player player, Vector center, int width, int height)
    {
        var side = X2MovingSolid.Probe(player, center, width, height, out var push, out var jumpSide);
        if (side != Direction.NONE)
        {
            player.Origin += push;
            contact |= side;
            if (jumpSide != Direction.NONE)
                wall = jumpSide;
        }
        return side;
    }

    protected override void OnThink()
    {
        if (Engine.Player is not { Alive: true, Dying: false } player) return;
        var camera = Engine.Camera;
        var wasVisible = Control.Visible;
        contact = wall = Direction.NONE;
        bool pad = false, onNose = false;
        if (wasVisible && (attached || !player.InputLocked))
        {
            // $01:CB15 probes $06:D4F5 then $06:D4F1. The second test
            // sees the first correction and can change the boarding facing.
            var shoulder = ResolveSolid(player, Origin + (0, 91), 32, 96);
            pad = shoulder == Direction.DOWN && player.Velocity.Y >= 0;
            onNose = ResolveSolid(player, Origin - (0, 60), 16, 48) == Direction.DOWN;
        }
        if (wasVisible && nose?.Target is { Alive: true } receiver)
            receiver.ScanWeapons();
        int tick = Control.Mode is Phase.Accelerating or Phase.Braking or Phase.Whitening
            ? (int)ILogicClockSource.GetTick(this) : 0;
        var output = Control.Advance(new(player.Origin.X.Floor(), player.Origin.Y.Floor(),
            camera.Left.Floor(), tick, pad, onNose));

        if (output.Activate)
            SetLaunchBounds(7424, 4864);
        if (output.FixCameraLeft && !fixedLeft)
        {
            SetLaunchBounds(7680, 4864);
            fixedLeft = true;
        }

        PlaceWithoutCollision(Control.Origin);
        if (Control.Visible && !wasVisible)
        {
            CollisionData = CollisionData.SOLID;
            nose = Engine.Entities.Create<OverdriveRocketNose>(new { Origin });
            nose?.Target?.Spawn();
        }
        if (nose?.Target is { Alive: true } tip)
            tip.Origin = Origin;

        if (output.BeginCountdown || output.BackgroundDeltaY != 0)
            Engine.AdvanceOstrichSky(output.BeginCountdown, output.BackgroundDeltaY);
        if (output.BeginCountdown)
        {
            // $01:CB76 raises X over the silo as boarding takes control.
            player.SetSceneLayer(XSharp.Engine.IO.SpriteLayerMode.AboveHighTiles);
            SetLaunchBounds(7680, 0);
            wasInvincible = player.Invincible;
            wasStatic = player.Static;
            attached = true;
            player.InputLocked = player.Invincible = player.Static = true;
            player.BeginScriptedLanding(output.FaceRight ? Direction.RIGHT : Direction.LEFT);
        }
        if (attached && output.Launch)
            action = LaunchAction.Start;
        if (output.CarryY != 0)
            player.Origin += (0, output.CarryY);
        if (output.Shake)
            shake.Begin((byte)output.ShakeFrames, 3, 1);
        shake.Advance();
        if (output.Sound != 0)
            Play((byte)output.Sound, "Overlay-5E");

        if (output.Transfer)
        {
            CollisionData = CollisionData.NONE;
            nose?.Target?.Kill();
            nose = null;
            camera.FocusOn = null;
            camera.StopMoving();
            // $01:CC83 selects checkpoint one before either palette
            // request. Only the boss entry advances it to checkpoint three.
            if (Engine.CurrentGame == OriginalGame.X2 && Engine.CurrentStage == 7 && Engine.Checkpoints is { Count: > 1 })
                Engine.RecordRespawnCheckpoint(Engine.Checkpoints[1]);
            // $01:CC88 calls $01:8011 with Y=$6E before $00:B1A8 writes
            // rows one and six. Restore all map rows, leaving both tile sets in place.
            if (Engine.CurrentLevelPackage?.AvailableResourceStates.Contains(Engine.CurrentResourceState with { Palette = 2 }) == true)
                Engine.ReloadStageMapPalette(2);
            // $01:CC95 writes only the integer words. The low bytes and
            // the wait action survive the discontinuity in world space.
            player.Origin = output.PlayerDestination + (player.Origin - player.PixelOrigin);
            if (attached)
                Engine.Entities.Create<OverdriveRocketDescent>().Target.Spawn();
            Detach(player);
            camera.SetOrigin(output.CameraDestination + (camera.Width / 2, camera.Width / 2), false);
            var min = OverdriveRocketControl.CameraMinimum;
            var max = OverdriveRocketControl.CameraMaximum;
            Engine.SetCameraConstraints(camera.Origin, Array.Empty<Vector>(),
                new CameraConstraintRequest(min.X, max.X + camera.Width, min.Y, max.Y + camera.Height, CameraConstraintEdges.All));
            camera.FocusOn = player;
            // $01:CCBA clears the effective minimum ($1E66), leaving
            // $1E6E as the target. The first arena scroll is still 5984.
            X2BossRoom.Control?.TryTransferScene(
                new(0, max.X.Floor(), 0, max.Y.Floor()),
                new(min.X.Floor(), max.X.Floor(), min.Y.Floor(), max.Y.Floor()));
        }

        // $01:CCD7 follows the palette and coordinate writes, even on the transfer visit.
        if (output.ExplosionSound)
            Play((byte)((Engine.RNG.NextValue() & 1) == 0 ? 0x23 : 0x26), "Common");
        if (output.Explosion)
            Engine.SpawnExplosion(Origin.RoundToFloor() + ((Engine.RNG.NextValue() & 63) - 32, (Engine.RNG.NextValue() & 127) - 64),
                ExplosionEffectSound.NONE, OriginalGame.X2);
        if (output.FaceRight && !output.BeginCountdown)
            player.Direction = Direction.RIGHT;
        if (Control.WhiteLevel != 0 && !Engine.UsesOstrichLaunchColor)
        {
            var level = Control.WhiteLevel / 31f;
            Engine.FadingControl.FadingColor = Color.White;
            Engine.FadingControl.FadingLevel = new Vector4(level, level, level, 0);
        }
        if (output.RestoreScreen)
            Engine.FadingControl.Reset();
        if (output.Remove)
            Kill();
    }

    private void SetLaunchBounds(int left, int top) =>
        Engine.SetCameraConstraints(Origin, Array.Empty<Vector>(),
            new CameraConstraintRequest(left, 7936, top, 5088, CameraConstraintEdges.All));

    private void Play(byte command, string context) =>
        Engine.PlayNativeSound(OriginalGame.X2, command, "Overdrive rocket", GetType().FullName, context);

    private void Detach(Player player)
    {
        if (!attached) return;
        attached = false;
        if (action != LaunchAction.None)
        {
            action = LaunchAction.None;
            player.EndRocketBuster();
        }
        contact = wall = Direction.NONE;
        player.Static = wasStatic;
        player.InputLocked = false;
        player.Invincible = wasInvincible;
    }

    protected override void OnDeath()
    {
        if (Engine.Player != null) Detach(Engine.Player);
        nose?.Target?.Kill();
        nose = null;
        if (Control.WhiteLevel != 0) Engine.FadingControl.Reset();
        base.OnDeath();
    }
}

// The rocket's $3E slot retires four visits before X reaches the arena
// floor. The player's $1E continues independently until support returns.
internal sealed class OverdriveRocketDescent : Entity, IPlayerControlSource, IPlayerPoseEffect
{
    private X2PlayerWaitControl wait = new();

    public override bool InitializeInCurrentUpdate => true;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        wait = new();
        CheckTouchingEntities = false;
    }

    public bool ControlsPlayer(Player player) =>
        player == Engine.Player && player.Alive && !player.Dying && !player.NoClip && !player.Teleporting;

    public PlayerControlFrame AdvancePlayerControl(Player player)
    {
        // $08:A73E reads the previous support before the current sweep.
        // The transfer writes coordinates after the last contact on the pad.
        if (wait.Snapshot.Phase == X2PlayerWaitControl.Phase.Pending)
        {
            wait.Advance(new(true, 0, 0, 0));
            return new(player.Velocity, Vector.NULL_VECTOR, PlayerState.STAND, AnimationStart: -1);
        }

        var before = wait.Snapshot.Phase;
        var frame = X2PlayerWaitAdapter.Advance(player, wait);
        if (before == X2PlayerWaitControl.Phase.Air && wait.Snapshot.Phase == X2PlayerWaitControl.Phase.Grounded)
            Kill();
        return frame;
    }

    public PlayerPoseOverlay? GetPlayerPose(Player player) =>
        ControlsPlayer(player) ? X2PlayerWaitAdapter.SelectPose(Engine, wait) : null;

    protected override void OnThink()
    {
        if (Engine.Player is not { } player || !ControlsPlayer(player)) Kill();
    }
}

public sealed class OverdriveRocketNose : Enemy
{
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool UsesInclusiveWeaponContact => true;
    protected override bool UsesSingleHitFlash => false;

    // $01:CB41 scans once after the two solid tests, with $06:D4F1
    // still selected. The wider base is not a weapon target.
    internal void ScanWeapons() =>
        SnesObjectPoolController.FirstX2PlayerWeapon(this, includeOtherWeapons: true)?.Hit(this);

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true } shot
            ? WireSpongeProjectile.Response(shot.NativeWeaponIndex) : base.GetWeaponDamage(attacker, damage);

    protected override bool OnBreak()
    {
        // $01:CB4C restores the receiver without retiring the platform.
        InitializeHealth(127);
        return false;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        InitializeHealth(127);
        ContactDamage = 0;
        Visible = Animating = KillOnOffscreen = CheckTouchingEntities = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CollisionData = CollisionData.SOLID;
    }

    protected override Box GetHitbox() => new(-16, -108, 32, 96);
    protected override void DoPhysics() { }
}
