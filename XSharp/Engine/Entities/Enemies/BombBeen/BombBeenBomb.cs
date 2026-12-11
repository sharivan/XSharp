using XSharp.Engine.Graphics;
using XSharp.Enemies.X1;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.BombBeen;

public enum BombBeenBombState
{
    DROPPED = 0,
    PLANTED = 1,
    IDLE = 2,
    ABOUT_TO_EXPLODE = 3,
    EXPLODING = 4
}

public class BombBeenBomb : Sprite, IFSMEntity<BombBeenBombState>
{
    #region Precache
    [Precache]
    internal static void Precache()
    {
        Engine.CallPrecacheAction<BombBeen>();
    }
    #endregion

    private int tick;

    private bool OriginalMotion => Engine.CurrentGame == OriginalGame.X1 && Engine.UpdatePlayerPhysicsBeforeActors;
    protected override bool AutomaticallyRetireOffscreen => !OriginalMotion;

    public BombBeenBombState State
    {
        get => GetState<BombBeenBombState>();
        set => SetState(value);
    }

    public int FramesToExplode
    {
        get;
        set;
    } = BombBeen.BOMB_FRAMES_TO_EXPLODE;

    public BombBeenBomb()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        DefaultDirection = Direction.LEFT;

        PaletteName = "bombBeenPalette";
        SpriteSheetName = "BombBeen";

        SetAnimationNames("BombDropped", "BombPlanted", "BombIdle", "BombAboutToExplode");

        SetupStateArray<BombBeenBombState>();
        RegisterState(BombBeenBombState.DROPPED, OnDropped, "BombDropped");
        RegisterState(BombBeenBombState.PLANTED, OnPlanted, "BombPlanted");
        RegisterState(BombBeenBombState.IDLE, OnIdle, "BombIdle");
        RegisterState(BombBeenBombState.ABOUT_TO_EXPLODE, OnAboutToExplode, "BombAboutToExplode");
        RegisterState(BombBeenBombState.EXPLODING, OnExploding, "BombAboutToExplode");
    }

    private void OnDropped(EntityState state, long frameCounter)
    {
    }

    private byte Sample(int x, int y)
    {
        return (byte) (Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);
    }

    // X1 $82:8C9B runs the camera check after integration, only during
    // free flight. Planted bombs stay in the same slot through the blast.
    protected override void DoPhysics()
    {
        if (!OriginalMotion)
        {
            base.DoPhysics();
            return;
        }
        if (State != BombBeenBombState.DROPPED || FrameCounter <= 1)
            return;

        Vector previous = Origin;
        Velocity += new Vector(0, 0.25);
        Origin += Velocity;
        if (KillOnOffscreen && !IsInLiveArea(VectorKind.ORIGIN))
        {
            Kill();
            return;
        }

        var terrain = X1EnemyTerrain.Resolve(Origin, (ushort) previous.X.Floor(), (ushort) previous.Y.Floor(),
            (short) -(Velocity.Y.RawValue >> 8), 0x40, 0, false, new(0, 2, 4, 4, 3),
            p => Sample(p.X, p.Y));
        Origin = terrain.Origin;
        if ((terrain.Contact & 7) == 0)
            return;
        Velocity = Vector.NULL_VECTOR;
        Direction = (terrain.Contact & 4) != 0 ? Direction.NONE :
            (terrain.Contact & 1) != 0 ? Direction.RIGHT : Direction.LEFT;
        State = BombBeenBombState.PLANTED;
    }

    private void AdvanceFuse()
    {
        tick++;
        if (!OriginalMotion)
            return;
        int dx = 8 * Direction.GetHorizontalSignal();
        int dy = dx == 0 ? 12 : 0;
        if (tick < FramesToExplode && (Sample(Origin.X.Floor() + dx, Origin.Y.Floor() + dy) & 0x3F) >= 0x34)
            return;

        State = BombBeenBombState.EXPLODING;
        Visible = false;
        tick = 0;
        Engine.CreateExplosionEffect(Origin, useX1SmallEffectPool: false);
    }

    private void OnExploding(EntityState state, long frameCounter)
    {
        if (++tick >= 42)
        {
            Kill();
            return;
        }
        if (Engine.Player is { } player && IsTouching(player))
            Hurt(player, BombBeen.BOMB_EXPLOSION_DAMAGE);
    }

    private void OnPlanted(EntityState state, long frameCounter)
    {
        AdvanceFuse();
        if (State == BombBeenBombState.PLANTED && frameCounter >= BombBeen.BOMB_PLANT_FRAMES)
            State = BombBeenBombState.IDLE;
    }

    private void OnIdle(EntityState state, long frameCounter)
    {
        AdvanceFuse();
        if (State == BombBeenBombState.IDLE && tick + BombBeen.BOMB_ABOUT_TO_EXPLODE_FRAMES >= FramesToExplode)
            State = BombBeenBombState.ABOUT_TO_EXPLODE;
    }

    private void OnAboutToExplode(EntityState state, long frameCounter)
    {
        AdvanceFuse();
        if (!OriginalMotion && tick >= FramesToExplode)
            Break();
    }

    protected override void OnLanded()
    {
        base.OnLanded();

        Velocity = Vector.NULL_VECTOR;
        State = BombBeenBombState.PLANTED;
    }

    protected override Box GetHitbox()
    {
        return State == BombBeenBombState.EXPLODING ? new Box((0, 0), (-10, -10), (10, 10)) : BombBeen.BOMB_HITBOX;
    }

    protected override Box GetCollisionBox()
    {
        return BombBeen.BOMB_COLLISION_BOX;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        KillOnOffscreen = true;
        Health = BombBeen.BOMB_HEALTH;

        tick = 0;

        State = BombBeenBombState.DROPPED;
    }

    protected override void OnBroke()
    {
        base.OnBroke();

        Engine.CreateExplosionEffect(Origin);

        var player = Engine.Player;
        if (player != null && IsTouching(player))
            Hurt(player, BombBeen.BOMB_EXPLOSION_DAMAGE);
    }

}
