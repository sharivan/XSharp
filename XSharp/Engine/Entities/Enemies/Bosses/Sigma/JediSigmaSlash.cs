using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.Bosses.Sigma;

public class JediSigmaSlash : Enemy
{
    #region Precache
    [Precache]
    new internal static void Precache()
    {
        Engine.CallPrecacheAction<JediSigma>();
    }
    #endregion

    internal EntityReference<JediSigma> OwnerBoss { get; set; }
    private int age;

    protected override void OnCreate()
    {
        base.OnCreate();

        DefaultDirection = Direction.LEFT;


        PaletteName = "JediSigmaPalette";
        SpriteSheetName = "JediSigma";

        SetAnimationNames("Slash");
        InitialAnimationName = "Slash";
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    protected override Box GetHitbox()
    {
        return JediSigma.SLASH_HITBOX;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        ContactDamage = JediSigma.SLASH_DAMAGE;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        HitResponse = HitResponse.IGNORE;
        Invincible = true;
        age = 0;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (++age >= 20 || OwnerBoss?.Target is not { Alive: true } parent || parent.Health <= 0)
        {
            Kill();
            return;
        }
        Visible = (age & 1) != 0;
    }
}