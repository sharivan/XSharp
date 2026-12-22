using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 projectile $2F. Vertical and horizontal drills have different release conditions.</summary>
public sealed class HellCrusherDrill : Enemy, INativeProjectileContact
{
    internal EntityReference<HellCrusher> Owner { get; set; }
    public bool Vertical { get; set; }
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

    [Precache]
    internal static void Precache() { }

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;
        SpriteSheetName = PaletteName = nameof(HellCrusher);
        SetAnimationNames("Drill");
        InitialAnimationName = "Drill";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Health = 1;
        ContactDamage = 3;
        HitResponse = HitResponse.REFLECT;
        hold = 0;
        returning = retiring = false;
        start = Origin;
        SetCurrentAnimationByName("Drill", Vertical ? 1 : 0);
        Animating = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Velocity = Vertical ? new Vector(0, -2.5) : new Vector(-2.5, 0);
    }

    protected override Box GetHitbox() => Vertical ? new(-11, -23, 22, 44) : new(-23, -13, 38, 26);
    protected override void DoPhysics() { }

    internal void Return()
    {
        returning = true;
        Velocity = Vertical ? new Vector(0, 1) : new Vector(1, 0);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!X3ProjectileSlots.BeginPass(this, CameraEventSlotAddress, retiring)) return;
        if (Owner?.Target is not { Alive: true, ClearingParts: false } body)
        {
            Kill();
            return;
        }
        Visible = X3ProjectileSlots.InDrawWindow(Origin);
        if (returning)
        {
            Origin += Velocity;
            if (Vertical ? PixelOrigin.Y >= start.Y.Floor() : PixelOrigin.X >= start.X.Floor())
            {
                body.Signal(Vertical);
                X3ProjectileSlots.Retire(this, CameraEventSlotAddress, ref retiring);
                return;
            }
        }
        else if (hold > 0)
        {
            if (!Vertical && --hold == 0) Return();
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
        }
        else
        {
            Origin += Velocity;
            if (body.PixelOrigin.X - PixelOrigin.X >= 88) hold = 60;
        }
        if (!Visible) return;
        CheckOriginalWeapons();
        X3EnemyContact.CheckPlayer(this, Hitbox);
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
        SetAnimationNames("Debris");
        InitialAnimationName = "Debris";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Visible = Animating = KillOnOffscreen = CheckCollisionWithSolidSprites = false;
        initialized = Engine.FrameCounter;
        SetCurrentAnimationByName("Debris", image);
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
