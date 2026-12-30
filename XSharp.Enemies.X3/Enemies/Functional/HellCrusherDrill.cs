using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 projectile $2F. Vertical and horizontal drills have different release conditions.</summary>
public sealed class HellCrusherDrill : Enemy, INativeProjectileContact
{
    internal EntityReference<HellCrusher> Owner { get; set; }
    public bool Vertical { get; set; }
    // $39:B3A9 / $B3CC. The overhead attack passes behind the arm.
    protected override byte? OriginalObjectQueue => Vertical ? (byte)6 : (byte)0;
    public override byte? OriginalObjectPriority => Vertical ? (byte)2 : (byte)3;
    public override byte? OriginalObjectPalette => 4;
    public OriginalGame ProjectileGame => OriginalGame.X3;
    public byte NativeProjectileId => 0x2F;
    public bool ExcludeFromShieldScan => true;
    public override OriginalGame SoundGame => OriginalGame.X3;
    // $00:D9BB runs the drill pool before $00:D9C8 runs the body.
    // Its ceiling impact must reach $3C:A884 on this same update even
    // when the optional slot allocator is disabled.
    public override int ControllerPriority => CameraEventSlotAddress == 0
        ? -100 : SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    public override bool OwnsPlayerCollisionPass => true;
    public override bool OwnsWeaponCollisionPass => true;
    private Vector start;
    private int hold;
    private bool returning, retiring;
    [XSharp.Serialization.NamedSnapshotOnly]
    private int linkCount;

    [Precache]
    internal static void Precache() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = nameof(HellCrusher);
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Health = 1;
        ContactDamage = 3;
        HitResponse = HitResponse.REFLECT;
        hold = linkCount = 0;
        returning = retiring = false;
        start = Origin;
        SetCurrentAnimationByName("Original", Vertical ? 20 : 19);
        Animating = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Velocity = Vertical ? new Vector(0, -2.5) : new Vector(-2.5, 0);
    }

    protected override Box GetHitbox() => Vertical ? new(-11, -23, 22, 44) : new(-23, -13, 38, 26);
    protected override void DoPhysics() { }

    // $39:B3A2 uses row $0D. Zero still consumes the weapon via $04:CF4E.
    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (ReflectShots && X3EnemyDamage.TryReceiver0D(attacker, damage, out bool reflect) && !reflect)
        {
            if (attacker is Weapon shot) NotifyBlockedWeapon(shot);
            damage = 0;
            return false;
        }
        return base.OnTakeDamage(attacker, ref damage);
    }

    private void Return()
    {
        returning = true;
        Velocity = Vertical ? new Vector(0, 1) : new Vector(1, 0);
    }

    private static int LinkDistance(int index) => index == 0 ? 1 : 16 * index;

    private bool AddLink(Vector point)
    {
        var link = Engine.CreateX3SmallEffect<HellCrusherLink>(point);
        if (link == null) return false;
        link.Drill = Engine.Entities.GetReferenceTo(this);
        if (!Vertical) link.Layer = 1;
        link.LinkIndex = linkCount++;
        link.Spawn();
        return true;
    }

    internal bool KeepsLink(int index) => !retiring && !MarkedToRemove && index <= linkCount;

    protected override void OnThink()
    {
        base.OnThink();
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        if (CameraEventSlotAddress == 0 && FrameCounter == 0)
        {
            Visible = false;
            return;
        }
        if (Owner?.Target is not { Alive: true, ClearingParts: false } body)
        {
            Kill();
            return;
        }
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        // $39:B402 checks the owner's defeat flag before dispatching either
        // axis or testing contacts. Keep the links in place until the hide.
        if (body.Action == HellCrusher.Phase.Defeat)
        {
            HitResponse = HitResponse.IGNORE;
            ContactDamage = 0;
            return;
        }
        if (returning)
        {
            Origin += Velocity;
            if (Vertical ? PixelOrigin.Y >= start.Y.Floor() : PixelOrigin.X >= start.X.Floor())
            {
                body.Signal(Vertical);
                X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
                return;
            }
            // $39:B4A4/$39:B565 test the next unused index first. Only one
            // command changes per visit. Equality releases only on the vertical path.
            if (linkCount > 0 && (Vertical ? PixelOrigin.Y >= body.VerticalLinkY(linkCount)
                : start.X.Floor() - PixelOrigin.X < LinkDistance(linkCount)))
                linkCount--;
        }
        else if (hold > 0)
        {
            if (Vertical ? body.WaitingForDrill : --hold == 0) Return();
        }
        else if (Vertical)
        {
            var hit = X3ProjectileTerrain.ProbeBothAxes(Engine.World.ForegroundLayout,
                Origin, Velocity, new Box(-11, -10, 22, 30), 4, floorLookahead: 0);
            Origin = hit.Position;
            if ((hit.Flags & 8) != 0 || Origin.Y < body.Origin.Y - 256)
            {
                hold = 1;
                body.Signal(true);
                Engine.BeginX3ImpactShake(horizontal: true, duration: 60);
            }
            else if (linkCount < 6 && PixelOrigin.Y < body.VerticalLinkY(linkCount)
                && !AddLink((PixelOrigin.X, body.VerticalLinkY(linkCount))))
            {
                body.AbortLift();
                Return();
            }
        }
        else
        {
            Origin += Velocity;
            // $39:B43A checks the moving body before the launch-relative link table.
            int distance = LinkDistance(linkCount);
            if (body.PixelOrigin.X - PixelOrigin.X >= 88 ||
                (linkCount < 8 && start.X.Floor() - PixelOrigin.X >= distance &&
                    !AddLink((start.X.Floor() - distance + 5, PixelOrigin.Y))))
                hold = 60;
        }
        if (!Visible) return;
        CheckFirstX3Weapon();
        X3EnemyContact.CheckPlayer(this, Hitbox);
    }
}

/// <summary>Small effect $35. Each segment stays at its original threshold until released.</summary>
public sealed class HellCrusherLink : SpriteEffect
{
    internal EntityReference<HellCrusherDrill> Drill { get; set; }
    internal int LinkIndex { get; set; }
    // $39:B59D / $B5D8. The small-effect sweep follows the enemy sweep
    // even when both the casing and chain use the same queue.
    private bool Vertical => Drill?.Target?.Vertical == true;
    protected override byte? OriginalObjectQueue => Vertical ? (byte)8 : (byte)2;
    public override byte? OriginalObjectPriority => Vertical ? (byte)2 : (byte)3;
    public override byte? OriginalObjectPalette => 4;
    private long initialized;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal static void Precache() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = nameof(HellCrusher);
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = CheckCollisionWithSolidSprites = false;
        initialized = Engine.FrameCounter;
        SetCurrentAnimationByName("Original", Vertical ? 18 : 17);
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        if (initialized == Engine.FrameCounter) return;
        if (Drill?.Target is not { Alive: true } drill || !drill.KeepsLink(LinkIndex))
        {
            Kill();
            return;
        }
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
    }
}

/// <summary>Small effect $20, launched in groups of seven at $3C:A96A.</summary>
public sealed class HellCrusherDebris : SpriteEffect
{
    private int image, speed;
    private long initialized;
    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal static void Precache() { }

    internal static void Burst(Vector room)
    {
        ReadOnlySpan<int> heights = [88, 136, 160, 184, 192, 104, 112, 128, 152, 176, 96, 120, 144, 168, 200];
        ReadOnlySpan<int> offsets = [0, 0, 8, 0, 8, 0, 8, 8, 0, 8, 8, 0, 8, 0, 0];
        int group = (Engine.RNG.NextValue() & 3) switch { 0 => 0, 1 => 10, _ => 5 };
        for (int i = group + 5; i >= group; i--)
        {
            // $06:C4DC is immediately followed by $06:C4FA. The last
            // group reads the first word of the adjacent table.
            int y = i < heights.Length ? heights[i] : 0;
            int x = i < offsets.Length ? offsets[i] : 0xF0E;
            Engine.EmitX3SmallExplosion(room + (248 - x, y));
        }
        for (int i = 0; i < 7; i++)
        {
            var chip = Engine.CreateX3SmallEffect<HellCrusherDebris>(room + (240, 0));
            if (chip == null) return;
            chip.image = (Engine.RNG.NextValue() & 3) % 3;
            chip.speed = (Engine.RNG.NextAccumulatorValue() & 511) - 768;
            chip.Origin += (0, heights[(Engine.RNG.NextAccumulatorValue() & 14)]);
            chip.Spawn();
        }
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = PaletteName = nameof(HellCrusher);
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = CheckCollisionWithSolidSprites = false;
        initialized = Engine.FrameCounter;
        SetCurrentAnimationByName("Original", 21 + image);
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Velocity = (FixedSingle.FromSubpixels(speed), FixedSingle.FromSubpixels(-(Engine.RNG.NextAccumulatorValue() & 1023)));
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
    protected override void DoPhysics() { }
    protected override void OnThink()
    {
        base.OnThink();
        if (initialized == Engine.FrameCounter) return;
        Velocity += (0, FixedSingle.FromSubpixels(48));
        Origin += Velocity;
        Visible = (Engine.FrameCounter & 1) == 0;
        if (Visible && !X3ProjectileSlots.InDrawWindow(Origin)) Kill();
    }
}
