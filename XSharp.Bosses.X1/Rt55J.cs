using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

/// <summary>The Chameleon cave's regular enemy $09. The room waits for
/// the end of its defeat countdown, without using a Maverick health bar.</summary>
public sealed class Rt55J : Enemy, IRt55JScene, ICameraShakeSource, IMovieActorState
{
    internal const string Sheet = "X1 RT-55J";
    internal Rt55JControl Control { get; private set; } = new();
    private X1HorizontalShakeControl shake = new();
    private bool guard, flash;
    private byte decrement;
    private long initialized;
    private int smokeAge;
    internal byte DamageRow { get; private set; }
    internal int Recovery { get; private set; }
    public ushort Parameter { get; private set; }
    public Vector CameraShakeOffset => (0, shake.Offset);
    public override OriginalGame SoundGame => OriginalGame.X1;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool UsesInclusiveWeaponContact => true;
    public override bool OwnsPlayerCollisionPass => true;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override byte? OriginalObjectQueue => 4;
    public override byte? OriginalObjectPalette => flash ? (byte)0 : (byte)5;
    public override byte? OriginalObjectPriority => 2;
    internal bool Defeated => Control.Phase == Rt55JControl.Action.Defeat;

    object IMovieActorState.DescribeMovieActor() => new
    {
        phase = (byte)Control.Phase, Control.Step, timer = Control.Remaining,
        Control.GuardOpen, Control.ClawReply, Control.Horizontal, Control.Upward, Parameter,
        Control.PoseClock.Image, Control.PoseClock.Marker, Control.PoseClock.Cursor, Control.PoseClock.Remaining,
        DamageRow, Recovery, smokeAge, CameraShakeOffset
    };

    internal static Sprite Request(BaseEngine engine, ushort parameter, Vector origin)
    {
        if (!SnesObjectPoolController.TryCreateX1Enemy<Rt55J>(engine, origin, out var body, out var pool))
            return null;
        body.Parameter = parameter;
        body.decrement = pool?.ReadRetainedByte(body.Index, 0x1F) ?? 0;
        return body;
    }

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheObjectGroup(typeof(Rt55J).Assembly, Sheet, "X1Cave.16.bin", maxHeight: 96);
        Engine.PrecacheEntityAssets<Rt55JClaw>();
        Engine.PrecacheEntityAssets<Rt55JLink>();
        Engine.PrecacheEntityAssets<X1BossSmoke>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X1);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Health = 64;
        ContactDamage = 2;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        CanGoOutOfMapBounds = true;
        initialized = Engine.FrameCounter;
        smokeAge = Recovery = 0;
        DamageRow = 6;
        Control.Initialize(Origin, decrement);
        Present();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused || Engine.FrameCounter == initialized || MarkedToRemove)
            return;
        shake.Advance();
        flash = false;
        Control.Tick(this);
        if (MarkedToRemove)
            return;
        Origin = Control.Center;
        Direction = Control.Right ? Direction.RIGHT : Direction.LEFT;
        if (!Defeated && Visible && Health > 0)
            CheckContacts();
        if (Health < 32 && ++smokeAge > 12 + 2 * System.Math.Max(0, Health.Floor() - 16))
        {
            smokeAge = 0;
            X1BossSmoke.EmitFromDamage(Origin);
        }
        Present();
    }

    private void Present()
    {
        Origin = Control.Center;
        Velocity = Control.Velocity;
        Direction = Control.Right ? Direction.RIGHT : Direction.LEFT;
        SetCurrentAnimationByName("Original", Control.PoseClock.Image);
        Animating = false;
        Visible = InX1Viewport();
    }

    // $81:CC0C. The first receiver guards the arm while the claw is
    // present on the body. Both sweeps inspect the same weapon list.
    private void CheckContacts()
    {
        var shots = Engine.Entities.OfType<Weapon>().ToArray();
        if (!Control.GuardOpen)
        {
            guard = true;
            DamageRow = 0;
            Contact();
            ResolveOriginalWeapons(shots, true);
            guard = false;
        }

        DamageRow = Recovery > 0 ? (byte)5 : (byte)6;
        if (Recovery > 0)
            Recovery--;
        var before = Health;
        Contact();
        ResolveOriginalWeapons(shots, true);
        if (Health >= before)
            return;
        Recovery = 30;
        flash = true;
        if (Health == 0)
            Control.Defeat();
    }

    private void Contact()
    {
        if (Engine.Player is { Alive: true, NoClip: false, MarkedToRemove: false, IsCaptured: false } player &&
            IntersectsHitboxes(player))
            Hurt(player, ContactDamage);
    }

    // $86:EF37 uses a row-offset directory. Only two attacks pass the
    // guard. Row five consumes the following thirty body visits.
    internal static int Damage(int row, int column)
    {
        if (column == 27)
            return 127;
        if (row == 0)
            return column == 28 ? 16 : 128;
        if (row == 5)
            return 0;
        return column switch
        {
            4 => 32, 22 => 4, 13 => 3, 17 => 0,
            2 or 3 or 5 or 6 or 16 or 18 or 19 or 20 or 21 or 23 => 2,
            _ => 1
        };
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (Defeated)
            return false;
        HitResponse = guard && attacker is not INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: 27 or 28 }
            ? HitResponse.REFLECT : HitResponse.ACCEPT;
        try { return base.OnTakeDamage(attacker, ref damage); }
        finally { HitResponse = HitResponse.ACCEPT; }
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: < 30 } native
            ? Damage(DamageRow, native.NativeWeaponIndex) : base.GetWeaponDamage(attacker, damage);

    protected override Box GetHitbox() => guard ? new(-38, -4, 70, 26) : new(-18, -27, 36, 54);
    protected override bool OnBreak() => false;
    protected override void DoPhysics() { }
    public override FixedSingle GetGravity() => 0;

    internal static byte MaterialAt(int x, int y) =>
        (byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);

    Vector IRt55JScene.Target => Engine.Player?.PixelOrigin ?? PixelOrigin;
    byte IRt55JScene.Material(int x, int y) => MaterialAt(x, y);
    byte IRt55JScene.Roll() => (byte)Engine.RNG.NextValue();
    bool IRt55JScene.RequestClaw(bool throwing) => Rt55JClaw.Request(this, throwing);
    void IRt55JScene.PlaceCaptive(Vector center) => Pin(center);

    internal void Pin(Vector center)
    {
        if (Engine.Player is { } player && player.CaptureOwner == this)
            player.SetCapturedPose(this, center + player.Origin - player.PixelOrigin, false, false);
    }

    internal void Pull(int pixels)
    {
        Control.Pull(pixels);
        Origin = Control.Center;
    }

    void IRt55JScene.Land()
    {
        shake.Begin(16, 3, 1);
        Engine.PlayNativeSound(OriginalGame.X1, 0x1A, "RT-55J landing", GetType().FullName);
    }

    void IRt55JScene.Explode()
    {
        // The shared $84:A4C6 selects sound and two coordinates before
        // trying to allocate. Pool pressure cannot suppress these rolls.
        if (((Engine.Player?.X1LogicPhase ?? (int)Engine.FrameCounter) & 3) != 0)
            return;
        var cue = (byte)(0x93 + (Engine.RNG.NextValue() & 3));
        int x = -31 + (Engine.RNG.NextValue() & 63);
        int y = -31 + (Engine.RNG.NextValue() & 63);
        Engine.PlayNativeSound(OriginalGame.X1, cue, "RT-55J defeat", GetType().FullName);
        Engine.SpawnX1ImpactExplosion(PixelOrigin + (x, y));
    }

    void IRt55JScene.Retire() => Kill();

    protected override void OnDeath()
    {
        if (Engine.Player?.CaptureOwner == this)
            Engine.Player.ReleaseCaptureIntoFall(this);
        base.OnDeath();
    }
}
