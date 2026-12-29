using XSharp.Enemies.Common.Native;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[NativeSoundGame(OriginalGame.X3)]
public sealed class X3RaySplasherWeapon : X3SpecialWeapon, INativeWeaponAttack, IPlayerFiringPoseSource
{
    [Precache] internal new static void Precache() => Engine.PrecacheRaySplasherArt();

    private enum Phase { Arm, Throw, Rise, Hover, Travel, Impact, Drain, Contact, StartDrain, Release }
    private Phase phase;
    private NativeSpriteAnimation animation = new();
    private long initialized;
    private int timer, patternCursor, castTick, samples, missing;
    private bool groundCast;
    private Vector last, near, far;
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }
    public Direction InitialDirection { get; set; }
    public bool Charged { get; set; }
    public int PatternIndex { get; set; } = -1;
    public bool IsRay => PatternIndex >= 0;
    public bool Casting { get; private set; }
    public byte CastImage { get; private set; }
    public OriginalGame WeaponGame => OriginalGame.X3;
    public byte NativeWeaponIndex => IsRay ? (byte)0x1C : Charged ? (byte)0x14 : (byte)0x0B;
    public override WeaponAttackIdentity AttackIdentity => new(BaseEngine.RaySplasherWeaponId, Charged ? "charged" : "normal");
    public override bool InitializeInCurrentUpdate => true;

    // Only the ordinary emitter holds the late-pass counter ($01:A1AC / A209).
    internal override bool DelaysWeaponPassUntilAfterItems => !Charged && !IsRay;

    private bool CanEmit(Player player) => CanUseArm(player, BaseEngine.RaySplasherWeaponId);

    public bool HoldsFiringPose(Player player) => !Charged && !IsRay && CanEmit(player);

    protected override void OnDeath()
    {
        Casting = false;
        base.OnDeath();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = BaseEngine.RaySplasherSheet;
        SetAnimationNames("Original");
    }

    private void Select(int selector) => animation.Set(X3RayProgram.Table, selector, Engine.RayProgram.Read);
    private void Advance() => animation.Advance(0x3F0000, Engine.RayProgram.Read);

    private void Sync()
    {
        Visible = phase is not (Phase.Throw or Phase.Drain or Phase.Release) && X3WeaponArea.Contains(Origin, Engine.Camera);
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        initialized = Engine.FrameCounter;
        DefaultDirection = Direction.LEFT;
        Direction = InitialDirection;
        Layer = PlayerOwner.Layer;
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = AutoAdjustOnTheFloor = false;
        if (IsRay)
        {
            phase = Phase.Travel;
            Velocity = Engine.RayProgram.Speed(Charged, Direction == Direction.RIGHT, PatternIndex);
            PublishWeaponRecord(0xB9C4, null);
            Select(3);
            for (int i = 1; i >= 0; i--)
            {
                var trail = Engine.CreateX3SmallEffect<X3RayTrail>(Origin);
                if (trail == null) break;
                trail.Layer = Layer;
                trail.Far = i != 0;
                trail.Ray = this;
                trail.Spawn();
            }
        }
        else if (!Charged)
        {
            phase = Phase.Arm;
            CheckTouchingEntities = false;
            Select(10);
            Engine.PlayNativeSound(OriginalGame.X3, 0x43, "Ray Splasher", GetType().FullName);
            Arm();
        }
        else
        {
            phase = Phase.Throw;
            Casting = true;
            groundCast = PlayerOwner.Landed;
            CastImage = Engine.RayProgram.Cast(groundCast, 0).Image;
            // $01:B7E3 places the orb once, before the first receiver
            // scan. The hidden throw pose already carries an attack.
            PlaceOrb();
            PublishWeaponRecord(0xBAC6, null);
            Select(0);
        }
    }

    // Preserve the hand position chosen by the initial weapon pass.
    protected override bool RestorePropertyOnSpawn(string name) =>
        (name != nameof(Origin) || !Charged || IsRay) && base.RestorePropertyOnSpawn(name);

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }

    private void FireRay()
    {
        // $01:A210 increments after writing the index. $01:B8E0 increments
        // first. A failed allocation consumes the interval but not the angle.
        int index = Charged ? (patternCursor + 1) & 15 : patternCursor;
        if (Engine.SpawnRayPart(PlayerOwner, Origin.RoundToFloor(), Direction, Charged, index) != null)
            patternCursor = Charged ? index : (patternCursor + 1) & 7;
    }

    private void Arm()
    {
        var player = PlayerOwner;
        Direction = player.X3ArmFacing;
        if (!HoldsFiringPose(player) || !X3BusterControl.TryGunOrigin(player.ArmAttachmentOrigin,
                player.X3BladeGunPose, Direction == Direction.RIGHT, out var socket) || ++timer >= 60)
        {
            if (HoldsFiringPose(player)) player.EndFiringPose();
            Kill();
            return;
        }
        Origin = socket + (Origin - Origin.RoundToFloor());
        if ((timer & 7) == 0) FireRay();
        Advance();
    }

    private void UpdateCast()
    {
        var player = PlayerOwner;
        if (!CanEmit(player))
        {
            Casting = false;
            if (phase == Phase.Throw) Kill();
            return;
        }
        var pose = Engine.RayProgram.Cast(groundCast, ++castTick);
        CastImage = pose.Image;
        if ((pose.Flags & 128) != 0) Casting = false;
        if ((pose.Flags & 64) == 0 || phase != Phase.Throw) return;
        PlaceOrb();
        Velocity = (0, -3);
        phase = Phase.Rise;
    }

    private void PlaceOrb()
    {
        var offset = new Vector(Direction == Direction.RIGHT ? -2 : 2,
            Engine.PlayerArmorEquipment.Arms?.Game == OriginalGame.X3 ? -44 : -36);
        Origin = PlayerOwner.Origin.RoundToFloor() + offset + (Origin - Origin.RoundToFloor());
    }

    private void Orb()
    {
        if (phase == Phase.Rise)
        {
            Advance();
            Velocity += (0, FixedSingle.FromSubpixels(32));
            Origin += Velocity;
            if (Velocity.Y == 0)
            {
                phase = Phase.Hover;
                timer = 0;
                Select(1);
            }
        }
        else
        {
            if (++timer >= 180) { Burst(); return; }
            if ((timer & 7) == 0) FireRay();
            Advance();
        }
        if (!X3WeaponArea.Contains(Origin, Engine.Camera)) Kill();
    }

    private void Burst()
    {
        // $01:B890 leaves the record at the second cap until the next
        // visit. A lethal contact can still reach another body here.
        Casting = false;
        phase = Phase.Release;
        Engine.EmitWeaponFragments<X3RayFragment>(Origin, Direction, Layer, 8, 4);
        Engine.EmitWeaponFragments<X3RayFragment>(Origin - (8, 0), Direction.LEFT, Layer, 7, 1);
        Origin += (8, 0);
        Engine.EmitWeaponFragments<X3RayFragment>(Origin, Direction.RIGHT, Layer, 7, 1);
    }

    // $7F:B800 stores a ring per live ray. Only the two preceding samples
    // are observed by the two trail records ($06:B7DA).
    internal bool TrailEnded(bool distant) => missing >= (distant ? 3 : 2);
    internal bool TryTrail(bool distant, out Vector position)
    {
        position = distant ? far : near;
        return samples >= (distant ? 3 : 2) && !TrailEnded(distant);
    }

    private void StepRay()
    {
        far = near;
        near = last;
        samples++;
        if (phase == Phase.Travel)
        {
            if (X3WeaponArea.Contains(Origin, Engine.Camera)) Origin += Velocity;
            else phase = Phase.StartDrain;
            last = Origin.RoundToFloor();
            return;
        }
        missing++;
        switch (phase)
        {
            case Phase.Contact:
                // $01:A2E0 submits the first impact frame without advancing.
                Select(6);
                phase = Phase.Impact;
                break;
            case Phase.Impact:
                Advance();
                if ((animation.Flags & 128) != 0) phase = Phase.StartDrain;
                break;
            case Phase.StartDrain:
                // $01:A316 closes the gate one visit after the last frame.
                Damage = 0;
                phase = Phase.Drain;
                timer = 8;
                break;
            case Phase.Drain:
                if (--timer == 0) phase = Phase.Release;
                break;
        }
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (MarkedToRemove) return;
        // $00:D9D8 reads the counter again after the first arm visit,
        // so the emitter advances twice during that controller frame.
        if (initialized == Engine.FrameCounter && phase != Phase.Arm) return;
        if (phase == Phase.Release || PlayerOwner is not { Alive: true, Dying: false }) { Kill(); return; }
        var previous = phase;
        if (IsRay) StepRay();
        else if (phase == Phase.Arm) Arm();
        else if (phase == Phase.Contact) Burst();
        else
        {
            if (Casting) UpdateCast();
            if (previous is Phase.Hover or Phase.Rise) Orb();
        }
        if (!MarkedToRemove) Sync();
    }

    protected override FixedSingle GetBaseDamage() => !IsRay && !Charged ? 0 : X3BusterDamageData.Common(NativeWeaponIndex);
    protected override Box GetHitbox() => IsRay ? new((0, 0), (-8, -8), (8, 8)) :
        Charged ? new((0, 0), (-16, -8), (16, 8)) : Box.EMPTY_BOX;
    protected override Box GetCollisionBox() => GetHitbox();
    protected override void DoPhysics() { }
    public override bool CanHit(Enemy enemy) => Damage > 0 && !MarkedToRemove && X2BusterControl.Intersects(Hitbox, enemy.Hitbox);
    protected override void OnStartTouch(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void OnTouching(Entity entity) { if (entity is Enemy enemy && CanHit(enemy)) Hit(enemy); }
    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);
        // The receiver publishes this callback before committing its HP.
        Impact(!enemy.Invincible && damage > 0 && damage >= enemy.Health);
    }
    public override void Reflect()
    {
        if (Damage == 0) return;
        PlayReflectionSound();
        Impact(false);
    }
    private void Impact(bool lethal)
    {
        // $04:CF3D changes the response even on a kill. Only a surviving
        // or reflected contact spends the hit before the next receiver.
        if (!lethal) Damage = 0;
        if (phase != Phase.Impact) phase = Phase.Contact;
    }
}
