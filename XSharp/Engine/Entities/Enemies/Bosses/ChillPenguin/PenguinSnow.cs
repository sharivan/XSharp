using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin.ChillPenguin;

namespace XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;

internal class PenguinSnow : Enemy
{
    #region Precache
    [Precache]
    new internal static void Precache()
    {
        Engine.CallPrecacheAction<ChillPenguin>();
    }
    #endregion

    private int frameCounter;

    public ChillPenguin Shooter
    {
        get;
        internal set;
    }

    public PenguinSnow()
    {
        Layer = 1;
        SpriteSheetName = "ChillPenguin";
        ContactDamage = 0;

        SetAnimationNames("Snow");
    }

    protected override Box GetHitbox()
    {
        return PENGUIN_SNOW_HITBOX;
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        return false;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        CheckCollisionWithWorld = false;
        Direction = Shooter.Direction;
        Origin = Shooter.Origin + (Shooter.Direction == Shooter.DefaultDirection ? -PENGUIN_SHOT_ORIGIN_OFFSET.X : PENGUIN_SHOT_ORIGIN_OFFSET.X, PENGUIN_SHOT_ORIGIN_OFFSET.Y);
        HitResponse = HitResponse.IGNORE;
        Invincible = true;
        ContactDamage = 0;

        frameCounter = 0;

        SetCurrentAnimationByName("Snow");
    }

    protected override void OnThink()
    {
        base.OnThink();

        // Initialization occupies one update at the muzzle.
        if (frameCounter++ == 0)
        {
            Velocity = Vector.NULL_VECTOR;
            return;
        }
        Velocity = (Direction == Direction.RIGHT ? PENGUIN_SNOW_SPEED : -PENGUIN_SNOW_SPEED, 0);
        if (frameCounter > PENGUIN_SNOW_FRAMES)
            Kill();
    }

    protected override void DoPhysics()
    {
        base.DoPhysics();
        // $81:BD16 moves snow before testing the current player box.
        if (!MarkedToRemove && Engine.Player is { Alive: true } player &&
            XSharp.Gameplay.X2.X2BusterControl.Intersects(Hitbox, player.Hitbox))
            Shooter.FreezePlayer();
    }
}
