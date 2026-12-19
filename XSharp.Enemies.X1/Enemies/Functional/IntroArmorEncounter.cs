using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

internal sealed partial class RoadAttackerPassenger : ICapturePausePolicy
{
    // $83:D4F5 creates the panel, setting $1F3B via $83:F74A.
    // $80:9E68 refuses Start from then through the rescue.
    bool ICapturePausePolicy.BlocksPause =>
        Combat is { Phase: 0x1A, Step: >= 8 } or { Phase: >= 0x1C };

    internal IntroArmorCombat Combat { get; private set; }
    private IntroCaptureMotion capture;
    internal IntroPlayerControl CapturedControl { get; private set; }

    internal IntroPlayerControl TransferControl()
    {
        var control = CapturedControl;
        CapturedControl = null;
        return control;
    }
    internal Vector AttachmentPoint => capture.AttachmentPoint;
    private EntityReference<Player> captive;
    private int captureTicks;
    private byte flashCooldown;

    internal void BeginCombat(RoadAttackerArrival arrival)
    {
        Combat = new(arrival);
        flashCooldown = 0;
        CheckTouchingEntities = true;
        ContactDamage = 2;
    }

    public override bool OwnsWeaponCollisionPass => Engine.UpdatePlayerPhysicsBeforeActors;

    protected override Box GetHitbox() => Combat == null ? Box.EMPTY_BOX : new Box(-9, -38, 16, 72);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (attacker != null && damage > 0 && Combat != null)
        {
            Combat.Hit(damage.Ceil(), attacker.Origin.X < Origin.X);
            // $83:D002..D00C gates the armor flash independently of recoil.
            // A full effect pool still consumes this five-update interval.
            if (flashCooldown == 0)
            {
                flashCooldown = 5;
                RoadAttackerCarrier.EmitArmorFlash(this);
            }
        }
        base.OnDamaged(attacker, damage);
    }

    internal bool TryStun(Player player)
    {
        if (Combat == null || capture != null || player.IsDamageImmune || !player.TryCapture(this))
            return false;
        captive = Engine.Entities.GetReferenceTo(player);
        capture = new(player.Origin, player.Origin.X < Origin.X);
        captureTicks = 0;
        CapturedControl = new();
        ContactDamage = 0;
        return true;
    }

    internal void AdvanceCombat(RoadAttackerCarrier carrier, Player player, Func<X1TerrainSample, byte> terrain)
    {
        if (!Alive || MarkedToRemove)
            return;
        if (player.Dying || !player.Alive || player.MarkedToRemove)
        {
            Kill();
            return;
        }
        if (capture != null)
        {
            if (captive.Target != player || player.CaptureOwner != this || player.GodMode || player.NoClip ||
                ++captureTicks > 360)
            {
                Kill();
                return;
            }
            capture.Advance(terrain);
            CapturedControl.AdvanceCapture(capture.Ready);
            // $81:8F27 checks the same animation bit as normal recoil.
            if (CapturedControl is { Mode: IntroPlayerControl.Phase.Stun, Step: 2, Flags: 1 })
                XSharp.Engine.Entities.Effects.X1HurtPulse.Emit();
        }
        bool center = Combat.Phase == 0x1A && Combat.Step == 0;
        Combat.Advance((capture?.Position ?? player.Origin).X.Floor(), player.Health.Ceil(), capture?.Ready == true,
            () => Engine.RNG.NextValue(), terrain, Fire,
            player.X1LogicPhase == 0 ? RoadAttackerCarrier.TryEmitArmorDust : null);
        if (capture != null)
        {
            capture.Grip(Combat);
            if (Combat is { Phase: 0x1A, Step: 6, Image: 33 or 32 })
                CapturedControl.Request(IntroPlayerControl.Phase.Grip);
            player.SetCapturedPose(this, capture.Position, false, false, capture.ControllerVelocity);
        }
        if (center)
            carrier.CenterOnPlayer();
        Origin = Combat.Position;
        Direction = Combat.Right ? Direction.RIGHT : Direction.LEFT;
        // $83:CFAC dispatches movement before $84:9B43 scans the player
        // shots. A newly armed recoil starts moving the body next update.
        if (OwnsWeaponCollisionPass)
            CheckOriginalWeapons();
        // $83:D01D consumes the first tick on the impact update itself.
        if (flashCooldown != 0)
            flashCooldown--;
        if (Combat.Sound != 0)
            PlayNativeSound((byte)Combat.Sound, Combat.Sound == 0x3B ? "Armored dash" : "Armored footstep");
        if (Combat.Fist >= 0 && capture == null)
        {
            var fist = XSharp.Objects.X1.NativeRideArmorData.PunchBox(Combat.Fist, Origin, Direction.GetHorizontalSignal());
            Sprite target = player.MountedVehicle ?? player;
            if (fist.IsOverlaping(target.Hitbox))
            {
                var hp = target.Health;
                Hurt(target, 3);
                if (target.Health < hp)
                    PlayNativeSound(0x3C, "Armored punch impact");
            }
        }
        CurrentAnimation.CurrentFrame = Combat.Image switch
        {
            >= 1 and <= 8 => Combat.Image + 5,
            12 => 1,
            >= 13 and <= 16 => Combat.Image - 11,
            >= 20 and <= 22 => Combat.Image - 6,
            >= 9 and <= 11 => Combat.Image + 8,
            >= 17 and <= 19 => Combat.Image,
            >= 23 and <= 25 => Combat.Image - 3,
            33 => 23,
            32 => 24,
            _ => 0
        };
        if (Origin.Y >= 768)
            Kill();
        else if (Combat is { Phase: 0x1A, Step: 8 })
        {
            CheckTouchingEntities = false;
            carrier.BeginRescue(this);
        }
    }

    internal bool StunActive { get; private set; } = true;

    internal void SyncEscape(IntroRescueMotion rescue)
    {
        StunActive = rescue.StunActive;
        if (rescue.HitThisUpdate)
        {
            // $83:CFCB restores $30 HP on a lethal hit. Only the recoil
            // calculation ($83:CBBD) clamps the damage to seven.
            var remaining = Health - IntroRescueMotion.RescueDamage;
            InitializeHealth(remaining > 0 ? remaining : 0x30);
        }
        Origin = Combat.Position;
        CurrentAnimation.CurrentFrame = Combat.Image switch
        {
            40 => 25, 34 => 26, 27 => 27, 31 => 28, 52 => 29, _ => 24
        };
    }

    private void Fire(Vector origin, bool right)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return;
        var slots = Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8) : null;
        if (slots?.Pool.HasFree == false)
            return;
        IntroStunShot shot = Engine.Entities.Create<IntroStunShot>();
        shot.Owner = Engine.Entities.GetReferenceTo(this);
        shot.Right = right;
        shot.Origin = origin;
        shot.Spawn();
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(shot, out var slot))
                shot.Kill();
            else
                shot.Origin = slot.ApplyFractions(origin);
        }
    }

    protected override void OnDeath()
    {
        captive?.Target?.ReleaseCapture(this, Vector.NULL_VECTOR);
        captive = null;
        capture = null;
        CapturedControl = null;
        Combat = null;
        base.OnDeath();
    }
}

internal sealed class IntroStunShot : Sprite
{
    internal EntityReference<RoadAttackerPassenger> Owner;
    internal bool Right;
    private IntroStunMotion motion;
    private bool initialized;
    public override int ControllerPriority => 200;

    [Precache]
    internal static void Precache() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = RoadAttackerPassenger.Sheet;
        SetAnimationNames("Stun");
        InitialAnimationName = "Stun";
    }

    protected override Box GetHitbox() => new(-8, -8, 16, 16);
    protected override void DoPhysics() { }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        initialized = false;
        motion = new(Origin);
        if (Engine.Player is { } player)
            motion.Aim(player.Origin, Right, Engine.RNG.NextValue());
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Owner?.Target is not { Alive: true, MarkedToRemove: false } actor ||
            Engine.Player is not { Alive: true, Dying: false } player ||
            motion.Attached && (player.CaptureOwner != actor || !actor.StunActive))
        {
            Kill();
            return;
        }
        if (!initialized)
        {
            initialized = true;
            return;
        }
        // $81:B444 checks the larger lifetime window ($82:806E) before
        // moving. The smaller window at $82:80B4 only hides the sprite.
        var camera = Engine.Camera;
        int x = Origin.X.Floor() - camera.Left.Floor();
        int y = Origin.Y.Floor() - camera.Top.Floor();
        if (x < -64 || x >= camera.Width.Floor() + 64 || y < -64 || y >= camera.Height.Floor() + 64)
        {
            Kill();
            return;
        }
        motion.Advance(motion.Attached ? actor.AttachmentPoint : player.Origin);
        Origin = motion.Position;
        x = Origin.X.Floor() - camera.Left.Floor();
        y = Origin.Y.Floor() - camera.Top.Floor();
        Visible = x >= -32 && x < camera.Width.Floor() + 32 && y >= -16 && y < camera.Height.Floor() + 16;
        if (motion.Attached)
            return;
        var box = player.Hitbox;
        if (motion.Touches(box.Center, box.Width.Floor() / 2, box.Height.Floor() / 2) && actor.TryStun(player))
        {
            motion.Attached = true;
            Engine.PlayNativeSound(OriginalGame.X1, 0x09, "Capture shot contact", GetType().FullName);
        }
    }
}
