using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

/// <summary>The upper half has its own enemy slot, contact row and reaction timer.</summary>
public sealed class DRexHead : Enemy, IMovieActorState
{
    private EntityReference<DRexRoom> owner;
    private long initialized;
    private int pendingDamage;
    private bool immediate;

    internal DRexHeadControl Control { get; private set; }
    internal int Slot { get; private set; }
    public override OriginalGame SoundGame => OriginalGame.X1;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool InitializeInCurrentUpdate => immediate;
    public override int ControllerPriority => owner?.Target is { } room && Slot < room.Slot ? -1 : 0;
    protected override byte? OriginalObjectQueue => 2;
    public override byte? OriginalObjectPalette => (byte)(Control?.Color ?? DRexColor.Normal);
    protected override bool UsesSingleHitFlash => false;
    public override byte? OriginalObjectPriority => 3;

    // $86:F013, row six. During the reaction the receiver uses row five.
    internal static ReadOnlySpan<byte> Damage =>
        [1, 1, 2, 2, 32, 2, 2, 1, 1, 1, 1, 1, 1, 3, 1, 1, 2, 0, 2, 2, 2, 2, 4, 2, 1, 1, 1, 127, 1, 1];

    internal void Attach(DRexRoom room, int slot, Vector position)
    {
        owner = Engine.Entities.GetReferenceTo(room);
        Slot = slot;
        immediate = slot == 0 || slot > room.Slot;
        Origin = position;
        Control = new();
        Control.Place(Origin);
        Layer = 1; // $88:B6C0 selects OBJ3 above the high BG2 jaw.
        Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = DRexRoom.Sheet;
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        InitializeHealth(32);
        pendingDamage = 0;
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = Animating = Visible = false;
        HitResponse = HitResponse.ACCEPT;
        ContactDamage = 4;
        initialized = Engine.FrameCounter;
    }

    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;
    protected override Box GetHitbox() => new((-1, -4), (-33, -18), (33, 18));
    protected override Box GetCollisionBox() => GetHitbox();
    public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (IgnoreShots || Control.Health <= 0 || pendingDamage != 0) return false;
        if (Control.Hurt != 0 && attacker is not INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: 27 })
        {
            if (attacker is Weapon shot) NotifyBlockedWeapon(shot);
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        damage > 0 && attacker is INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X1, NativeWeaponIndex: < 30 } native
            ? Damage[native.NativeWeaponIndex] : base.GetWeaponDamage(attacker, damage);

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        if (damage > 0) pendingDamage = damage.Floor();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, MarkedToRemove: false } room)
        {
            Kill();
            return;
        }
        if (initialized == Engine.FrameCounter) return;
        var player = Engine.Player;
        var motion = Control;
        int previous = motion.EndStep;
        motion.Advance(room.Platform, player.Origin.X.Floor(), room.Aligned, (player.X1LogicCounter & 1) != 0,
            () => Engine.RNG.NextValue());
        Origin = motion.Position;
        Velocity = motion.Speed;
        if (motion.Shoot) DRexShot.Fire(room, Origin + (0, 26));
        if (motion.Shake) room.Impact();
        if (motion.Health > 0 && !player.Dying)
        {
            ContactDamage = motion.ContactDamage;
            CheckOriginalWeapons(stopAfterContact: true);
            if (Health > 0 && IntersectsHitboxes(player)) Hurt(player, ContactDamage);
        }
        else ContactDamage = 0;
        if (pendingDamage != 0) room.PlayCue(0x13);
        motion.ResolveDamage(pendingDamage, player.Dying);
        pendingDamage = 0;
        if (motion.Health == 0) HitResponse = HitResponse.IGNORE;
        room.UpdateHead(previous);
        if (motion.Phase == DRexPhase.Gone)
        {
            Kill();
            return;
        }
        Visible = motion.Animation.Remaining > 0 && motion.EndStep < 8 && InX1Viewport();
        if (!Visible) return;
        PaletteName = motion.Color switch
        {
            DRexColor.Hit => "flashingPalette",
            DRexColor.Charge => DRexRoom.Charge,
            _ => DRexRoom.Sheet
        };
        SetCurrentAnimationByName("Original", motion.Animation.Image);
        Animating = false;
    }

    object IMovieActorState.DescribeMovieActor() => new
    {
        Slot, phase = Control.Phase, action = Control.Action, Control.Step, Control.Ticks, Control.Health,
        Control.Hurt, Control.ContactDamage, Control.Choices, Control.Volleys, Control.Attempts,
        Control.EndStep, Control.Shade, Control.Fade, Control.Animation.Image, Control.Animation.Remaining
    };
}
