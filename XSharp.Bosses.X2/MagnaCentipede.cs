using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Phase = XSharp.Bosses.X2.MagnaCentipedeState;
using Contact = XSharp.Bosses.X2.MagnaCentipedeContact;

namespace XSharp.Bosses.X2;

public sealed class MagnaCentipede : X2Maverick, IMagneticDrainSource, IVerticalAnimationScale
{
    public override byte RematchCheckpoint => 6;
    private const string Overlay = "Overlay-5B";
    private EntityReference<MagnaCentipedeTail>? tail;
    private MagnaCentipedeCapture capture = new();
    private bool ground, ceiling, flight;
    private PendingHit? pendingHit;

    [XSharp.Serialization.Serializable]
    private readonly record struct PendingHit(byte Health, byte Weapon, bool FacingRight);

    public MagnaCentipedeControl Control { get; private set; } = new();
    public FixedSingle? VerticalScale { get; private set; }
    public int MagneticDrain => Alive && !MarkedToRemove && Control.State is >= Phase.Idle and < Phase.Defeat ? Control.DrainCount : 0;
    public int AnimationAge { get; private set; }
    public MagnaCentipedeTail? Tail => tail?.Target;
    public override bool ControlsDoorIntroduction => !FortressRoom;
    public override bool OwnsWeaponCollisionPass => true;
    public override OriginalGame SoundGame => OriginalGame.X2;

    [Precache]
    internal static void Precache()
    {
        MagnaCentipedeAtlas.Precache(Engine);
        Engine.PrecacheEntityAssets<MagnaCentipedeShot>();
        Engine.PrecacheEntityAssets<MagnaCentipedeTail>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2);
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, Overlay);
        Engine.PrecacheNativeMusic(OriginalGame.X2, 0x27, 0x1A);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = MagnaCentipedeAtlas.Sheet;
        SetAnimationNames("Body");
        InitialAnimationName = "Body";
    }

    protected override void OnSpawn()
    {
        PaletteName = MagnaCentipedeAtlas.Sheet;
        base.OnSpawn();
        Control = new();
        capture = new();
        tail = null;
        AnimationAge = 0;
        pendingHit = null;
        ground = ceiling = flight = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        Visible = Animating = HealthHUD.Visible = false;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    protected override void DoPhysics() { }
    protected override void OnPlayBossBattleOST() { }
    protected override Box GetHitbox() => Contact.Hitbox;
    protected override Box GetCollisionBox() => Contact.CollisionBox;

    internal static Vector FromQ8(int horizontal, int vertical) =>
        new(FixedSingle.FromRawValue(horizontal << 8), FixedSingle.FromRawValue(vertical << 8));

    internal static CollisionData MaterialAt(int x, int y) =>
        Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)
            ?.CollisionData ?? CollisionData.NONE;

    internal static byte Draw() => (byte)Engine.RNG.NextValue();

    internal void PlayCue(byte command) => Engine.PlayNativeSound(SoundGame, command, "Magna Centipede",
        GetType().FullName, command >= 0x70 ? Overlay : "Common", channelIndex: command == 0x15 ? 0 : null);

    protected override void OnThink()
    {
        if (AwaitFortressAdmission()) return;
        bool dying = X2Dying;
        base.OnThink();
        if (dying)
        {
            if (!X2Dying)
            {
                Control.Advance(new(DefeatComplete: true));
                KillOnNextFrame();
            }
            else if (!Visible)
                Visible = true; // $04:B1D6 reaches the shared submission.
            return;
        }
        var player = Engine.Player;
        if (player == null) return;
        var camera = Engine.Camera.LeftTop;
        var before = Control.State;
        MagnaCentipedeStep step;
        if (before == Phase.Inactive)
        {
            bool cleared = Engine.GameManager?.Context is CampaignContext campaign &&
                (campaign.DefeatedMavericks.TryGetValue(SoundGame, out var stages) && stages.Contains(5) ||
                 Engine.HasNativeStageExitWeapon(SoundGame, 5));
            step = Control.Begin(Origin.X.Floor(), Origin.Y.Floor(), Engine.CurrentStage, cleared);
            if (step.SkipEncounter)
            {
                EndPlacedIntroduction();
                NotifyDefeated();
                KillOnNextFrame();
                return;
            }
            player.InputLocked = player.Invincible = true;
            player.StopMoving();
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x27);
        }
        else
        {
            var input = new MagnaCentipedeInput(player.Origin.X.Floor(), player.Origin.Y.Floor(),
                MagnaCentipedeAnimation.Flags(Control.Assembly, Control.Animation, AnimationAge), ground, ceiling,
                OddFrame: (Engine.FrameCounter & 1) != 0, TailVolleyComplete: Tail?.VolleyComplete ?? true,
                CameraLeft: camera.X.Floor(), CameraTop: camera.Y.Floor());
            step = Control.Advance(capture.Prepare(this, player, input), Draw, ResolveContacts);
        }

        if (Health != Control.Health) InitializeHealth(Control.Health);
        if (Control.State == Phase.FillingGauge) HealthHUD.Visible = true;
        if (step.BeginFight)
        {
            if (Consts.ENABLE_OST) Engine.PlayNativeMusic(SoundGame, 0x1A);
            OnStartBattle();
        }

        SyncBody(step);
        if (step.Sound is byte cue) PlayCue(cue);
        if (step.HitSound) PlayCue(0x21);
        if (step.SpawnTail) tail = MagnaCentipedeTail.SpawnFor(this);
        Tail?.Handle(step);
        if (step.ProjectileCount > 0) MagnaCentipedeShot.Launch(this);
        if (step.BeginDefeat)
        {
            ClearChildren();
            Die();
            return;
        }

        if (before >= Phase.Idle && ContactDamage > 0)
        {
            var target = player.MountedVehicle ?? player;
            if (IntersectsHitboxes(target)) Hurt(target, ContactDamage);
        }
        capture.Handle(this, player, step);
    }

    private void SyncBody(MagnaCentipedeStep step)
    {
        PlaceWithoutCollision(FromQ8(Control.X256, Control.Y256));
        Direction = Control.FacingRight ? Direction.RIGHT : Direction.LEFT;
        UpsideDown = Control.Inverted;
        Velocity = Control.State == Phase.Defeat ? Vector.NULL_VECTOR : FromQ8(Control.SpeedX, -Control.Upward);
        bool combat = Control.State is >= Phase.Idle and < Phase.Defeat;
        ContactDamage = combat && Control.State is not (Phase.Grab or Phase.Teleport) ? 4 : 0;
        HitResponse = combat && !Control.WeaponGateClosed ? HitResponse.ACCEPT : HitResponse.IGNORE;
        // $04:ACE8 selects the pose, then $04:ACFA returns before
        // submitting it. The first shared visit publishes that same pose.
        Visible = !Control.Hidden && !step.BeginDefeat;
        if (step.SetAnimation) AnimationAge = 0;
        if (step.AdvanceAnimation && (!step.SetAnimation || step.AdvanceAfterSet)) AnimationAge++;
        SetCurrentAnimationByName("Body", MagnaCentipedeAnimation.Pose(Control.Assembly, Control.Animation, AnimationAge));
        if (step.Transform)
        {
            CurrentAnimation.Scale = (FixedSingle)256 / step.TransformScaleX;
            VerticalScale = (FixedSingle)256 / step.TransformScaleY;
        }
        else if (!Control.WeaponGateClosed)
        {
            CurrentAnimation.Scale = 1;
            VerticalScale = null;
        }
        Animating = false;
        PaletteName = combat && Control.HitWait > 0 && (Engine.FrameCounter & 2) != 0
            ? "flashingPalette" : MagnaCentipedeAtlas.Sheet;
    }

    private (byte Health, byte Weapon)? ResolveContacts()
    {
        var result = Contact.Resolve(Control, Origin.X.RawValue >> 8, Origin.Y.RawValue >> 8, MaterialAt, flight);
        (ground, ceiling, flight) = (result.Ground, result.Ceiling, result.Flight);
        Control.ApplyTerrain(result.X256, result.Y256);
        PlaceWithoutCollision(FromQ8(Control.X256, Control.Y256));
        if (!Control.WeaponGateClosed && pendingHit == null)
        {
            HitResponse = HitResponse.ACCEPT;
            CheckOriginalWeapons();
        }
        if (pendingHit is not { } hit) return null;
        pendingHit = null;
        if (hit.Health == 0) Control.ApplyDefeatDirection(hit.FacingRight);
        return (hit.Health, hit.Weapon);
    }

    // $04:B2EB requests a single $21 after the weapon sweep, even on a lethal hit.
    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;

    private static byte Column(Sprite attacker) =>
        attacker is INativeWeaponAttack { WeaponGame: OriginalGame.X2, UsesOriginalWeaponDamage: true,
            NativeWeaponIndex: < Contact.ColumnCount } native ? native.NativeWeaponIndex : byte.MaxValue;

    private byte? Response(Sprite attacker)
    {
        byte column = Column(attacker);
        return column < Contact.ColumnCount ? Contact.Response(Control.HitWait == 0 ? 6 : 5, column) :
            Control.HitWait > 0 ? (byte)0 : null;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Exploding || pendingHit != null || Control.State < Phase.Idle) return false;
        byte? response = Response(attacker);
        if (response is not (0 or Contact.Reflect)) return base.OnTakeDamage(attacker, ref damage);
        if (attacker is Weapon weapon)
        {
            if (response == Contact.Reflect)
            {
                weapon.ReflectionSoundGame = SoundGame;
                weapon.Reflect();
            }
            else NotifyBlockedWeapon(weapon);
        }
        damage = 0;
        return false;
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && Response(attacker) is byte code ? code == Contact.Reflect ? 0 : code :
            base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0) pendingHit = new((byte)Health.Floor(), Column(attacker), X2HitFacesRight(attacker));
    }

    protected override bool OnBreak() => false;

    private void ClearChildren()
    {
        capture.Clear(this, Engine.Player);
        Tail?.Clear();
        tail = null;
        MagnaCentipedeShot.Clear(this);
    }

    protected override void OnDeath()
    {
        ClearChildren();
        base.OnDeath();
    }
}
