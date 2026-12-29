using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Parity;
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
    internal int FlashCooldown => flashCooldown;

    private void SetFlashCooldown(byte value)
    {
        flashCooldown = value;
        if (nativeArrival && OwnedX1EnemyPool() is { UsesNativeSlots: true } pool)
            pool.WriteRetainedByte(Index, 0x3C, value);
    }

    // $83:D002..D00C gates both ordinary and rescue hits. A full effect
    // pool consumes the interval even when the allocation fails.
    private bool ArmFlash()
    {
        if (flashCooldown != 0)
            return false;
        SetFlashCooldown(5);
        return true;
    }

    private void AdvanceFlashCooldown()
    {
        if (flashCooldown != 0)
            SetFlashCooldown((byte)(flashCooldown - 1));
    }

    // $83:D6D2 blocks before the phase change and $82:80B4 submission.
    // Retain the prior display while the upload is in progress.
    internal void SuspendSubmission() => submissionSuspended = true;

    internal void BeginCombat(RoadAttackerArrival arrival)
    {
        submissionSuspended = false;
        Combat = new(arrival);
        CheckTouchingEntities = true;
        ContactDamage = 2;
    }

    public override bool OwnsWeaponCollisionPass => Engine.UpdatePlayerPhysicsBeforeActors;

    protected override Box GetHitbox() => Combat == null ? Box.EMPTY_BOX : new Box(-9, -38, 16, 72);

    private const int RecoveredArmorHealth = 0x30;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!base.OnTakeDamage(attacker, ref damage))
            return false;

        // $83:CFBD caches the pre-scan HP. $83:CFCB adds the same $30
        // to that cache and the depleted body, so the difference used by
        // $83:CBBD cannot exceed the HP the armor had before this shot.
        if (Combat != null && damage > Health)
            damage = Health;
        return true;
    }

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        // A depleted $32 stays in combat. Restore it before ApplyHurt
        // tests for ordinary enemy destruction and releases the rider.
        if (Combat != null && Health == 0)
            InitializeHealth(RecoveredArmorHealth);

        if (attacker != null && damage > 0 && Combat != null)
        {
            Combat.Hit(damage.Ceil(), attacker.Origin.X < Origin.X);
            if (ArmFlash())
                RoadAttackerCarrier.EmitArmorFlash(this);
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
        // $83:CB6C tests the integer position before movement and recoil.
        var punchOrigin = Combat.Position.RoundToFloor();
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
        SyncArmorMotion();
        Direction = Combat.Right ? Direction.RIGHT : Direction.LEFT;
        // $83:CFAC dispatches movement before $84:9B43 scans the player
        // shots. A newly armed recoil starts moving the body next update.
        if (OwnsWeaponCollisionPass)
        {
            CheckOriginalWeapons();
            // A hit callback can explicitly remove the rider, ending this visit.
            if (!Alive || MarkedToRemove)
                return;
        }
        // $83:D01D consumes the first tick on the impact update itself.
        AdvanceFlashCooldown();
        if (Combat.Sound != 0)
            PlayNativeSound((byte)Combat.Sound, Combat.Sound == 0x3B ? "Armored dash" : "Armored footstep");
        if (Combat.Fist >= 0 && capture == null)
        {
            var fist = XSharp.Objects.X1.NativeRideArmorData.PunchBox(Combat.Fist, punchOrigin, Direction.GetHorizontalSignal());
            Sprite target = player.MountedVehicle ?? player;
            if (fist.IsOverlaping(target.Hitbox))
            {
                var hp = target.Health;
                Hurt(target, 3);
                if (target.Health < hp)
                    PlayNativeSound(0x3C, "Armored punch impact");
            }
        }
        ApplyPose(Combat.Image, Combat.ImageTime);
        if (Origin.Y >= 768)
            Kill();
        else if (Combat is { Phase: 0x1A, Step: 8 })
        {
            CheckTouchingEntities = false;
            carrier.BeginRescue(this);
        }
    }

    internal bool StunActive { get; private set; } = true;

    internal bool SyncEscape(IntroRescueMotion rescue)
    {
        bool flash = false;
        StunActive = rescue.StunActive;
        if (rescue.HitThisUpdate)
        {
            // $83:CFCB restores $30 HP on a lethal hit. Only the recoil
            // calculation ($83:CBBD) clamps the damage to seven.
            // $83:CFF9 clears the palette bits on impact. $83:CFAC
            // reloads the regular bank on the next actor update.
            StartHitFlash();
            var remaining = Health - IntroRescueMotion.RescueDamage;
            // The rescue motion arms the full blast. Limit that impulse
            // before the first displacement when fewer HP were available.
            if (remaining < 0)
                Combat.Hit(Health.Ceil(), true);
            InitializeHealth(remaining > 0 ? remaining : RecoveredArmorHealth);
            flash = ArmFlash();
        }
        AdvanceFlashCooldown();
        SyncArmorMotion();
        ApplyPose(Combat.Image, Combat.ImageTime);
        return flash;
    }

    private void SyncArmorMotion()
    {
        Origin = Combat.Position;
        // Recoil and the boarding lift can move the armor without writing
        // these words. Publish the controller speeds, never the displacement.
        Velocity = new Vector(FixedSingle.FromSubpixels(Combat.Horizontal), FixedSingle.FromSubpixels(-Combat.Upward));
        if (nativeArrival)
            Visible = RoadAttacker.InDisplayWindow(Engine, Origin);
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
        shot.Visible = false;
        if (slots != null)
        {
            if (!shot.TryReserve(slots, out var slot))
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

internal sealed class IntroStunShot : IntroEncounterShot, IMovieActorState
{
    internal EntityReference<RoadAttackerPassenger> Owner;
    internal bool Right;
    private IntroStunMotion motion;
    internal bool Attached => motion?.Attached == true;
    private int imageTicks;

    object IMovieActorState.DescribeMovieActor() => new { remaining = imageTicks };

    protected override void OnReserve(ContentObjectSlotPool pool)
    {
        // $83:D722 stores only the low selector byte.
        pool.WriteRetainedByte(Index, 0x0A, 0x16);
        InitializeHealth(pool.ReadRetainedByte(Index, 0x27) & 127);
    }

    // $8D:9533, assembly $52 images 55..57. X/Y are top-left relative to
    // the projectile. The three cells use the same tiles in different poses.
    internal readonly record struct Piece(int X, int Y, int Tile, int Flags);
    private static readonly Piece[][] Shock =
    [
        [
            new(-3, -19, 0xAC, 0), new(9, -12, 0xAC, 0), new(-2, 6, 0xAC, 0x80),
            new(-14, -4, 0xC1, 0), new(-13, -11, 0xAC, 0x80), new(-16, 5, 0xC0, 0x80),
            new(2, -15, 0xC0, 0), new(-5, -8, 0xAC, 0x80), new(8, 1, 0xC1, 0x80),
            new(0, -3, 0xC0, 0), new(-8, 0, 0xAC, 0)
        ],
        [
            new(-5, 11, 0xAC, 0xC0), new(-17, 4, 0xAC, 0xC0), new(-6, -14, 0xAC, 0x40),
            new(6, -4, 0xC1, 0xC0), new(5, 3, 0xAC, 0x40), new(8, -13, 0xC0, 0x40),
            new(-10, 7, 0xC0, 0xC0), new(-3, 0, 0xAC, 0x40), new(-16, -9, 0xC1, 0x40),
            new(-8, -5, 0xC0, 0xC0), new(0, -8, 0xAC, 0xC0)
        ],
        [
            new(-2, -16, 0xAC, 0), new(-3, 11, 0xAC, 0x80), new(9, 4, 0xAC, 0x80),
            new(-14, -4, 0xC1, 0x80), new(-13, 3, 0xAC, 0), new(-16, -13, 0xC0, 0),
            new(2, 7, 0xC0, 0x80), new(-5, 0, 0xAC, 0), new(8, -9, 0xC1, 0),
            new(0, -5, 0xC0, 0x80), new(-8, -8, 0xAC, 0x80)
        ]
    ];

    internal static System.ReadOnlySpan<Piece> ShockPieces(int index) => Shock[index];

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (!Attached)
        {
            base.RenderAnimation(target, animation);
            return;
        }

        int pose = animation.CurrentFrame;
        try
        {
            foreach (var part in ShockPieces(pose))
            {
                animation.CurrentFrame = part.Tile switch { 0xAC => 0, 0xC0 => 1, _ => 2 };
                animation.Offset = (Right ? -part.X - 4 : part.X + 4, part.Y + 4);
                animation.Mirrored = ((part.Flags & 0x40) == 0) ^ Right;
                animation.Flipped = (part.Flags & 0x80) != 0;
                animation.Render(target);
            }
        }
        finally
        {
            animation.CurrentFrame = pose;
            animation.Offset = Vector.NULL_VECTOR;
            animation.Mirrored = animation.Flipped = false;
        }
    }

    private bool initialized;
    public override int ControllerPriority => 200;

    [Precache]
    internal static void Precache() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = RoadAttackerPassenger.Sheet;
        MirrorAnimationFromDirection = false;
        SetAnimationNames("Stun", "Shock");
        InitialAnimationName = "Stun";
    }

    protected override Box GetHitbox() => new(-8, -8, 16, 16);
    protected override void DoPhysics() { }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        // $81:B3E3 initializes and returns before $82:80B4 submits anything.
        // The first movement below computes visibility on the following update.
        Visible = false;
        initialized = false;
        Animating = false;
        imageTicks = 2;
        InitializeHealth(1);
        ShotRecord?.WriteRetainedByte(Index, 0x27, 1);
        motion = new(Origin);
        if (Engine.Player is { } player)
            motion.Aim(player.Origin, Right, Engine.RNG.NextValue());
        Velocity = new Vector(FixedSingle.FromSubpixels(motion.Horizontal), FixedSingle.FromSubpixels(-motion.Upward));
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
        bool previouslyVisible = Visible;
        motion.Advance(motion.Attached ? actor.AttachmentPoint : player.Origin);
        Origin = motion.Position;
        x = Origin.X.Floor() - camera.Left.Floor();
        y = Origin.Y.Floor() - camera.Top.Floor();
        Visible = x >= -32 && x < camera.Width.Floor() + 32 && y >= -16 && y < camera.Height.Floor() + 16;
        // $81:B465 / $81:B488 advance the selected script once per update.
        if (--imageTicks == 0)
        {
            imageTicks = 2;
            CurrentAnimation.CurrentFrame = (CurrentAnimation.CurrentFrame + 1) % (motion.Attached ? 3 : 2);
        }
        if (motion.Attached)
            return;
        var box = player.Hitbox;
        if (motion.Touches(box.Center, box.Width.Floor() / 2, box.Height.Floor() / 2, previouslyVisible) && actor.TryStun(player))
        {
            motion.Attached = true;
            // $81:B471 selects script $13 and $81:B479 consumes its first tick.
            SetCurrentAnimationByName("Shock", 0);
            Animating = false;
            imageTicks = 1;
            Engine.PlayNativeSound(OriginalGame.X1, 0x09, "Capture shot contact", GetType().FullName);
        }
    }
}
