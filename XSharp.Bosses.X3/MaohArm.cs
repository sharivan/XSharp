using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>$02:EBB8 and $02:ED2A. A single sweep from Maoh advances
/// leaders before followers even in the dynamic object mode.</summary>
public sealed class MaohArm : Enemy, INativeRecoilContact
{
    private EntityReference<Maoh> owner;
    private NativeSpriteAnimation animation = new();
    private bool detached, retire;
    private int delay, fall;
    public int Part { get; private set; }
    public MaohArmControl Control { get; private set; } = new();
    public OriginalGame RecoilGame => OriginalGame.X3;
    public bool DefersPlayerRecoil => true;
    public override bool OwnsWeaponCollisionPass => true;
    public override bool OwnsPlayerCollisionPass => true;
    protected override byte? OriginalObjectQueue => 4;
    public override byte? OriginalObjectPriority => 2;
    public override byte? OriginalObjectPalette => 4;

    // $02:E8F4 copies the parent's current row after each visible arm.
    public override Palette Palette
    {
        get => !detached && owner?.Target is { } body ? body.Palette : base.Palette;
        set => base.Palette = value;
    }

    [Precache]
    internal static void Precache() { }

    internal void Attach(Maoh body, int part)
    {
        owner = Engine.Entities.GetReferenceTo(body);
        Part = part;
        Spawn();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = Maoh.Sheet;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = KillOnOffscreen = false;
        Visible = Animating = detached = retire = false;
        delay = fall = 0;
        Control = new();
        HitResponse = HitResponse.IGNORE;
        InitializeHealth(32);
        animation = new();
        animation.Set(Maoh.Scripts, Part < 2 ? 0 : 1, Maoh.Read);
    }

    protected override Box GetHitbox() => new(-16, -16, 32, 32);
    protected override Box GetCollisionBox() => GetHitbox();
    protected override void DoPhysics() { }
    protected override void DropItems() { }
    protected override bool OnBreak() => false;

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, MarkedToRemove: false }) KillOnNextFrame();
    }

    internal void Advance(Maoh body)
    {
        var step = Control.Advance(Part, body.Control, Maoh.Material);
        PlaceWithoutCollision(Control.Origin);
        Velocity = Control.Velocity;
        Visible = Control.Visible;
        if (!Visible) return;
        animation.Advance(0x3F0000, Maoh.Read);
        SetCurrentAnimationByName("Original", animation.Frame);
        Animating = false;
        if (step == MaohArmControl.Step.Impact)
        {
            body.Impact();
            MaohDebris.Emit(Origin, Part == 1);
        }
        if (step == MaohArmControl.Step.Break) Maoh.BreakFloor(Origin.X.Floor(), Origin.Y.Floor());
        Disarm();
        if (Part >= 2 || Control.State == MaohArmControl.Phase.Resting) return;

        HitResponse = HitResponse.ACCEPT;
        ContactDamage = 1;
        if (Engine.Player is { Alive: true, Dying: false } player && X3BusterControl.Intersects(Hitbox, player.Hitbox))
            Hurt(player, ContactDamage);
        CheckFirstX3Weapon();
    }

    internal void Disarm()
    {
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
    }

    // $02:EB43..EBB4. Each live slot consumes one draw on separation.
    // The motion runs every tick but only odd ticks submit and test Y.
    internal void Separate(int age)
    {
        if (age < 0 || MarkedToRemove) return;
        if (retire) return;
        if (!detached)
        {
            ReadOnlySpan<byte> delays = [120, 10, 40, 60, 100, 70, 80, 140];
            ReadOnlySpan<byte> sequences = [10, 12, 13, 11, 12, 13, 12, 11];
            detached = true;
            delay = delays[Part];
            Visible = false;
            int offset = 64 + 2 * (Engine.RNG.NextValue() & 63);
            PlaceWithoutCollision(Engine.WorldCameraLeftTop + (offset, -48));
            Velocity = (0, 5);
            Direction = Part == 1 ? Direction.RIGHT : Direction.LEFT;
            animation.Set(Maoh.Scripts, sequences[Part], Maoh.Read);
            return;
        }
        if (delay > 0)
        {
            delay--;
            return;
        }
        PlaceWithoutCollision(Origin + Velocity);
        Visible = (++fall & 1) != 0;
        if (!Visible) return;
        SetCurrentAnimationByName("Original", animation.Frame);
        animation.Advance(0x3F0000, Maoh.Read);
        Animating = false;
        retire = Origin.Y.Floor() > Engine.WorldCameraLeftTop.Y.Floor() + 256;
        if (retire) KillOnNextFrame();
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!IgnoreShots && attacker is Weapon shot)
        {
            if (NeonTiger.Column(attacker) is byte column && MaohControl.Response(13, column) == 0)
                NotifyBlockedWeapon(shot);
            else
            {
                shot.ReflectionSoundGame = SoundGame;
                shot.Reflect();
            }
        }
        damage = 0;
        return false;
    }
}
