using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.ChillPenguin;

namespace XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;

public class PenguinSculpture : Enemy
{
    #region Precache
    [Precache]
    new internal static void Precache()
    {
        Engine.CallPrecacheAction<ChillPenguin>();
    }
    #endregion

    private int frameCounter;
    private bool gravity;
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

        PenguinIce.SpawnFragments(Origin);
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
        if (frameCounter == PENGUIN_SCULPTURE_FRAMES_TO_GRAVITY)
        {
            ContactDamage = 4;
            Invincible = false;
            gravity = true;
        }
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
