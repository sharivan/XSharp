using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.DigLabour;

public class DigLabourPickaxe : Enemy
{
    #region Precache
    [Precache]
    new internal static void Precache()
    {
        Engine.CallPrecacheAction<DigLabour>();
    }
    #endregion

    internal EntityReference<DigLabour> pitcher;

    public DigLabour Pitcher => pitcher;

    public DigLabourPickaxe()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        DefaultDirection = Direction.LEFT;
        SpawnFacedToPlayer = false;

        PaletteName = "DigLabourPalette";
        SpriteSheetName = "DigLabour";

        SetAnimationNames("Pickaxe");
        InitialAnimationName = "Pickaxe";
    }

    protected override Box GetHitbox()
    {
        return DigLabour.PICKAXE_HITBOX;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        CheckCollisionWithWorld = false;
        ContactDamage = DigLabour.PICKAXE_DAMAGE;
        HitResponse = HitResponse.IGNORE;
        Invincible = true;
    }

    internal bool StageLaunch { get; set; }
    protected override byte? OriginalObjectQueue => StageLaunch ? (byte)2 : base.OriginalObjectQueue;
    protected override bool AutomaticallyRetireOffscreen => !StageLaunch;
    public override bool OwnsPlayerCollisionPass => StageLaunch;

    protected override void DoPhysics()
    {
        if (!StageLaunch)
        {
            base.DoPhysics();
            return;
        }
        // $83:A6FF checks the incoming position. The setup visit has
        // no displacement and each later step adds gravity before Y.
        if (FrameCounter > 1)
        {
            CheckStagePlayerContact(Hitbox);
            if (MarkedToRemove || !Alive)
                return;
            Velocity += (0, 0.25);
            Origin += Velocity;
        }
        int x = Origin.X.Floor() - Engine.Camera.Left.Floor();
        int y = Origin.Y.Floor() - Engine.Camera.Top.Floor();
        if (x is < -64 or >= 320 || y is < -64 or >= 288)
            Kill();
    }

    protected override void OnContactDamage(Player player)
    {
        var health = player.Health;
        base.OnContactDamage(player);
        // $83:A703 consumes the projectile only on an accepted hit.
        if (StageLaunch && player.Health == health)
            return;

        Pitcher?.NotifyPlayerDamagedByPickaxe();
        Kill();
    }
}