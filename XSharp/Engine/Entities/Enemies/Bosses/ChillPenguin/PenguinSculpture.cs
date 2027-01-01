using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.ChillPenguin;

namespace XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;

public class PenguinSculpture : Enemy, IX1HostileProjectile
{
    #region Precache
    [Precache]
    new internal static void Precache()
    {
        Engine.CallPrecacheAction<ChillPenguin>();
    }
    #endregion

    [field: XSharp.Serialization.NamedSnapshotOnly] internal byte RetainedQueue { get; set; }
    internal bool Slotted => CameraEventSlotAddress is >= 0x1428 and < 0x1628;
    bool IX1HostileProjectile.FinishMotionBeforeEnemies => Slotted;
    public override int ControllerPriority => Slotted ? AxeMax.AxeMaxTrunkBase.ProjectilePriority(this) : base.ControllerPriority;
    protected override bool AutomaticallyRetireOffscreen => !Slotted && base.AutomaticallyRetireOffscreen;
    public override byte? OriginalObjectPalette => Slotted ? (byte)5 : base.OriginalObjectPalette;

    private int frameCounter;
    private bool gravity;
    [XSharp.Serialization.NamedSnapshotOnly] private byte phase;
    internal byte Phase => phase;
    internal int GrowthTimer => phase == 4 ? 18 - (frameCounter - 1) % 18 : 18;
    private bool breakOnWall;
    private EntityReference<ChillPenguin> shooter;

    public ChillPenguin Shooter
    {
        get => shooter;
        internal set => shooter = Engine.Entities.GetReferenceTo(value);
    }

    public bool Exploding
    {
        get;
        private set;
    }

    public PenguinSculpture()
    {
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = "ChillPenguin";

        SetAnimationNames("Sculpture");
    }

    public override FixedSingle GetGravity()
    {
        return gravity ? base.GetGravity() : 0;
    }

    protected override Box GetHitbox()
    {
        return PENGUIN_SCULPTURE_HITBOX;
    }

    public void Explode()
    {
        if (Exploding)
            return;

        Exploding = true;
        if (!PlayNativeSound(0x4C, "Penguin ice sculpture break"))
            Engine.PlaySound(4, "Ice Freeze"); // $81:BDAC/BDE9.

        PenguinIce.SpawnFragments(Origin, Shooter);
        Kill();
    }

    protected override void OnBlockedLeft()
    {
        base.OnBlockedLeft();
        breakOnWall = true;
    }

    protected override void OnBlockedRight()
    {
        base.OnBlockedRight();
        breakOnWall = true;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (!gravity)
            return false;

        switch (attacker)
        {
            case BusterLemon lemon:
                damage = lemon.DashLemon ? 2 : 1;
                break;

            case BusterSemiCharged:
                damage = 2;
                break;

            case BusterCharged:
                damage = 3;
                break;
        }

        return base.OnTakeDamage(attacker, ref damage);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        Direction = Shooter.Direction;
        Health = 8;
        Invincible = true;

        Exploding = false;
        frameCounter = 0;
        gravity = false;
        breakOnWall = false;
        phase = 4;
        if (Slotted)
        {
            CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
            Animating = false;
            ContactDamage = 0;
        }

        SetCurrentAnimationByName("Sculpture");
    }

    protected override void OnThink()
    {
        base.OnThink();

        // $81:BDE9 breaks on the update following arrival at the wall.
        if (breakOnWall)
        {
            Break();
            return;
        }

        frameCounter++;
        if (Slotted)
        {
            // $AF:D100: three 18-visit growth cells and the final pose.
            CurrentAnimation.CurrentFrame = System.Math.Min(3, (frameCounter - 1) / 18) * 19;
        }
        if (frameCounter == PENGUIN_SCULPTURE_FRAMES_TO_GRAVITY)
        {
            ContactDamage = 4;
            Invincible = false;
            gravity = true;
        }
    }

    protected override void OnContactDamage(Player player)
    {
        if (!Engine.UpdatePlayerPhysicsBeforeActors)
            base.OnContactDamage(player);
    }

    private void AdvanceSculpture()
    {
        // $81:BD4A checks the initial placement at the end of growth.
        // $BD79 uses the same terrain descriptor on both arcs. Each
        // landing preserves the fractional Y and leaves +$0200 in +$1C.
        // Consume the gust scheduled by the parent for this pass only.
        var drift = ExternalVelocity.X;
        ResetExternalVelocity();
        if (frameCounter < PENGUIN_SCULPTURE_FRAMES_TO_GRAVITY - 1) return;
        Vector previous = Origin;
        Vector moved = previous;
        if (phase is 6 or 8)
        {
            Velocity += (0, FixedSingle.FromSubpixels(0x40));
            moved += Velocity;
        }
        else if (phase == 10 && drift != 0)
        {
            Velocity = (drift, Velocity.Y);
            moved += Velocity.XVector;
        }

        // $81:BD71 sets +$2F only for the first descent. After contact
        // the floor probe gains the four-pixel allowance for a bounce.
        var ground = XSharp.Enemies.X1.X1EnemyTerrain.Resolve(moved,
            (ushort)previous.X.Floor(), (ushort)previous.Y.Floor(), (short)-(Velocity.Y.RawValue >> 8),
            0x40, phase == 6 ? (byte)0xFF : (byte)0, Direction == Direction.RIGHT, new(0, 2, 8, 16, 5),
            static p => (byte)(Engine.World.ForegroundLayout.GetMapFrom(new Vector(p.X, p.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0));
        PlaceWithoutCollision(ground.Origin);
        if (phase == 4)
        {
            if (ground.Contact != 0)
            {
                PenguinIce.SpawnFragments(Origin, Shooter);
                Kill();
                return;
            }
            phase = 6;
            Velocity = Vector.NULL_VECTOR;
        }
        else if (phase is 6 or 8 && (ground.Contact & 4) != 0)
        {
            phase += 2;
            Velocity = (0, -2);
        }
        if ((ground.Contact & 3) != 0)
            Break();
    }

    protected override void DoPhysics()
    {
        if (Slotted)
            AdvanceSculpture();
        else
            base.DoPhysics();
        // Moving exactly to the edge leaves the sculpture alive. Crossing
        // it within this step breaks it immediately ($81:BDE9).
        if (breakOnWall && RequestedPhysicsOrigin.X.Floor() != Origin.X.Floor())
        {
            Break();
            return;
        }
        // X1 tests contact after the sculpture moves, including a shared
        // boundary pixel. Do not wait for a second overlapping update.
        if (Engine.UpdatePlayerPhysicsBeforeActors && ContactDamage > 0 && !MarkedToRemove && !Broke &&
            Engine.Player is { Alive: true } player &&
            XSharp.Gameplay.X2.X2BusterControl.Intersects(Hitbox, player.Hitbox))
            base.OnContactDamage(player);
    }

    protected override void OnBroke()
    {
        Explode();
    }

    protected override void OnStartTouch(Entity entity)
    {
        base.OnStartTouch(entity);

        if (entity is ChillPenguin)
            Break();
    }
}
