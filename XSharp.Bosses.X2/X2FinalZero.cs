using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Phase = XSharp.Bosses.X2.X2FinalZeroControl.Phase;

namespace XSharp.Bosses.X2;

/// <summary>Type 3 $68 replaces the sword at $29:E704. It owns X only
/// while the scene runs. The duel never sends a stage-clear notification.</summary>
public sealed class X2FinalZero : X2HunterBody, IPlayerControlSource, IMovieActorState, ICameraShakeSource
{
    private EntityReference<X2CapsuleDialogueHUD>? dialogue;
    private SteppedShakeControl shake = new();
    public bool CameraShakeActive => shake.Active;
    public Vector CameraShakeOffset => new(0, shake.Offset);
    private int walk;
    private int speed;
    private bool hold;
    public X2FinalZeroControl Control { get; private set; } = new();
    protected override string Bank => X2HunterArt.Zero;
    protected override int Receiver => Control.Receiver;
    protected override int BodyHealth => Control.Health;
    protected override byte ResolveResponse(int row, int column) => X2FinalZeroControl.Response(row, column);
    protected override bool ApplyDamage(int amount) => Control.ReceiveAppliedDamage(amount, X2HunterArt.Get(Engine, Bank));
    internal static XSharp.Engine.Collision.CollisionData Sample(int x, int y) => MaterialAt(x, y);
    protected override void OnWeaponReflected()
    {
        Control.Reflect(Engine.Player.PixelOrigin.X >= Control.X);
        if (Engine.Player.CaptureOwner == this) Engine.Player.ReleaseCapture(this);
    }

    protected override Box GetHitbox() => Control.Rushing ? new(-15, -1, 20, 20) : new(-10, -10, 20, 20);
    protected override Box GetCollisionBox() => new(-13, -22, 26, 44);

    [Precache]
    internal static void Precache()
    {
        X2HunterArt.PrecacheFinal(Engine);
        Engine.PrecacheEntityAssets<X2FinalProjection>();
        Engine.PrecacheEntityAssets<X2FinalShot>();
        Engine.PrecacheEntityAssets<X2FinalEffect>();
        Engine.PrecacheEntityAssets<X2CapsuleDialogueHUD>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2);
        Engine.PrecacheNativeMusic(OriginalGame.X2, 0x21, 0x19);
    }

    internal static X2FinalZero? PlaceRoom(BaseEngine engine, ushort variant, Vector origin)
    {
        if (!engine.X2FinalStage || variant != 0 || engine.CurrentLevelPackage?.NativeControllersEnabled == false)
            return null;
        var room = engine.Entities.Create<X2FinalZero>(new { Origin = origin, SpawnOnCameraColumn = true }).Target;
        room.Place(respawnable: false);
        return room;
    }

    public override bool CanSpawnFromProximity() => base.CanSpawnFromProximity() && Engine.X2FinalStage && Reserve();

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Control = new();
        dialogue = null;
        hold = false;
        walk = speed = 0;
        shake = new();
    }

    public bool ControlsPlayer(Player player) => (hold || walk != 0) && Engine.Boss == this &&
        player.Alive && !player.Dying && player.Health > 0 && !player.NoClip && !player.TakingDamage &&
        !player.PlayerSpawning && !player.Teleporting && !player.IsCaptured && !player.Shoryukening;

    // $08:B634 aligns to camera + 48. The acceptance test runs before
    // horizontal motion. Preserve both fractional coordinates on arrival.
    public PlayerControlFrame AdvancePlayerControl(Player player)
    {
        if (hold) return new(player.Velocity, default, player.State, AnimationStart: -1);
        int dx = player.PixelOrigin.X.Floor() - Engine.Camera.LeftTop.X.Floor() - 48;
        switch (walk)
        {
            case 2:
                walk = 4;
                return new(default, default, PlayerState.STAND, true);
            case 4:
                speed = dx < 0 ? 376 : -376;
                player.Direction = speed > 0 ? Direction.RIGHT : Direction.LEFT;
                walk = 6;
                return new(Position(speed, 0), default, PlayerState.WALK);
            case 6 when dx is < -1 or > 1:
                return new(Position(speed, 0), Position(speed, 0), PlayerState.WALK, AnimationStart: -1);
            case 6:
                player.Direction = Direction.RIGHT;
                walk = 8;
                return new(default, default, PlayerState.STAND);
            default:
                return new(default, default, PlayerState.STAND, AnimationStart: -1);
        }
    }

    internal bool Printing => X2CapsuleDialogueHUD.FortressMessageOpen(dialogue);
    internal byte Mouth => dialogue?.Target?.DialogueSignals.Mouth ?? 0;
    internal bool Talking => dialogue?.Target?.DialogueSignals.Visible == true;

    protected override void OnThink()
    {
        base.OnThink();
        if (!Engine.X2FinalStage || Engine.Player is not { Alive: true } player) return;
        shake.Advance();
        bool rushing = Control.DashEffects;
        var previous = Control.State;
        if (previous == Phase.Waiting && (player.PixelOrigin.X < 3648 || player.Dying || player.NoClip ||
            player.Health <= 0 || player.PlayerSpawning || player.Teleporting || !Reserve() ||
            !TryBeginPlacedEncounter(rematch: true))) return;

        var input = new X2FinalZeroControl.Input(player.PixelOrigin.X.Floor(), player.PixelOrigin.Y.Floor(),
            Engine.Camera.LeftTop.X.Floor(), player.Landed, Engine.X2RecoveredZero, MaterialAt)
        {
            GraphicsBusy = Engine.X2ObjectGraphicsBusy || Engine.X2GraphicsTransfersPending,
            MessageOpen = Printing, Printing = Talking, Mouth = Mouth, PlayerReady = walk == 8,
            PlayerDead = player.Health <= 0 || player.Dying, Shooting = player.Shooting,
            Clock = unchecked((int)ILogicClockSource.GetTick(this))
        };
        var result = Control.Advance(input, X2HunterArt.Get(Engine, Bank));
        if (result.Seal)
        {
            X2BossRoom.SetRoom(new Box(3584, 272, 256, 224));
            X2FinalEffect.Gates();
        }
        if (result.Align)
        {
            hold = false;
            walk = 2;
            player.InputLocked = player.Invincible = true;
        }
        if (result.Load) Engine.NotifyX2ObjectGraphicsRequest(4);
        if (result.Project) X2FinalProjection.Launch(this);
        if (result.Message is byte message)
            dialogue = X2CapsuleDialogueHUD.RequestFortressMessage(Engine, message);
        if (result.Music is byte music && Consts.ENABLE_OST)
            Engine.PlayNativeMusic(SoundGame, music);
        if (result.Sound is byte sound)
            Engine.PlayNativeSound(SoundGame, sound, "Zero", GetType().FullName, "Common");

        if (result.Shot is int shot) X2FinalShot.Launch(this, shot, result.Low);
        if (result.Incoming is int selector) X2FinalEffect.Incoming(selector);
        if (result.Explode)
        {
            if (previous == Phase.Fragments) X2FinalEffect.Shatter(Origin);
            else X2FinalEffect.Explode(Position(Control.X256, Control.Y256));
        }
        if (result.Wave != 0) X2FinalShot.Erupt(this, result.Wave);
        if (result.OpenLeft) X2FinalTerrain.Apply(13, (3584, 416));
        if (result.OpenRight) X2FinalTerrain.Apply(13, (3824, 416));
        if (result.ClearFloor)
        {
            if (previous == Phase.Fight) X2FinalTerrain.Apply(8);
            X2FinalTerrain.Apply(9);
            X2FinalEffect.Rubble();
        }
        if (result.OpenFloor) X2FinalTerrain.Apply(11);
        if (result.Tremor) shake.Begin(60, result.OpenFloor ? (byte)6 : (byte)4, 1);

        if (previous == Phase.Gauge) DisplayHealth();
        if (result.HideMeter) HealthHUD.Visible = false;
        if (result.Release)
        {
            walk = 0;
            if (Control.State == Phase.Done)
            {
                Engine.FinishBossEncounter(this);
                Kill();
                return;
            }
            OnStartBattle();
        }

        if (previous == Phase.Fight)
        {
            if (result.Grab && !player.IsDamageImmune) player.TryCapture(this);
            if (result.CarryX is int x && player.CaptureOwner == this)
            {
                player.Direction = Control.Right ? Direction.LEFT : Direction.RIGHT;
                player.SetCapturedPose(this, new Vector(x + (Control.Right ? 32 : -32), Control.Y + 10),
                    hidden: false, allowWeapons: false);
                if (result.Slam)
                {
                    player.ReleaseCapture(this);
                    Hurt(player, 5);
                    Engine.PlayNativeSound(SoundGame, 0x0D, "Zero", GetType().FullName, "Common");
                }
            }
            PlaceWithoutCollision(Position(Control.X256, Control.Y256));
            if (ScanWeapons())
            {
                if (player.CaptureOwner == this) player.ReleaseCapture(this);
                hold = true;
            }
            else if (player.CaptureOwner != this) ScanPlayer(player);
        }
        if (result.Freeze) FreezeX2Defeat();
        if (previous == Phase.Shattered && Control.State == Phase.WaitForGround)
        {
            Engine.UnfreezeSprites();
            hold = false;
        }
        if (Control.State is >= Phase.Projection and < Phase.Drop ||
            Control.State == Phase.Chase && Control.Timer != 0)
        {
            PlaceWithoutCollision(Position(Control.X256, Control.Y256));
            Velocity = Position(Control.Horizontal, -Control.Upward);
            Visible = false;
            return;
        }
        if (Control.State < Phase.Projection)
        {
            Visible = false;
            return;
        }
        ShowBody(Control.X256, Control.Y256, Control.Horizontal, Control.Upward,
            Control.Right, Control.Cursor.Pose, Control.Flash);
        if (Control.Copy) PaletteName = Bank + ".Alternate";
        if (!rushing && Control.DashEffects) X2FinalEffect.Rush(this);
    }

    protected override void OnDeath()
    {
        if (Engine.Boss == this && Engine.Player is { Alive: true, Dying: false })
            Engine.FinishBossEncounter(this);
        if (Engine.Player is { } player && player.CaptureOwner == this) player.ReleaseCapture(this);
        dialogue?.Target?.Kill();
        base.OnDeath();
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        dispatch = 0x68, NativeSlot, walk, speed, hold, shake = shake.Remaining, state = Control.State.ToString(),
        Control.Timer, Control.Cursor, Control.Copy, Control.Health, Control.Step
    };
}
