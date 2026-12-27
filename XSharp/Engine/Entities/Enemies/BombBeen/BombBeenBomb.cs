using XSharp.Engine.Graphics;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using XSharp.Engine.Content;
using XSharp.Gameplay.X1;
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

public partial class BombBeenBomb : Sprite, IFSMEntity<BombBeenBombState>
{
    // The blast switches from assembly $24 to $25 and bypasses OBJ color math.
    public override byte? OriginalObjectPalette => Engine is { CurrentGame: OriginalGame.X1, CurrentLevel: 0 }
        ? PaletteName == BombBeen.BlastSheet ? (byte)2 : (byte)6
        : null;

    #region Precache
    [Precache]
    internal static void Precache()
    {
        Engine.CallPrecacheAction<BombBeen>();
    }
    #endregion

    private int tick;
    private bool ownsChildSlot;
    private NativeSpriteAnimation blast = new();

    private bool OriginalMotion => Engine.CurrentGame == OriginalGame.X1 && Engine.UpdatePlayerPhysicsBeforeActors;
    private bool HasBlastSequence => SpriteSheet?.GetFrameSequence("BombBlast") != null;
    protected override bool AutomaticallyRetireOffscreen => !OriginalMotion;

    // $82:8C54. A pending allocation has no live animation yet. Ground and
    // wall fuses use the same four timers with different assembly images.
    public byte OriginalPhase => Spawning ? (byte)0 : State switch
    {
        BombBeenBombState.DROPPED => (byte)2,
        BombBeenBombState.EXPLODING => (byte)8,
        _ => Direction == Direction.NONE ? (byte)4 : (byte)6
    };

    public byte OriginalImage => OriginalPhase switch
    {
        0 => 0,
        2 => 9,
        8 => blast.Frame,
        _ => (byte)((Direction == Direction.NONE ? 10 : 12) + BlinkFrame)
    };

    private int FuseLeft => FramesToExplode - tick;
    public byte OriginalFuseStage => FuseLeft <= 0 ? (byte)4 :
        (byte)(FuseLeft switch { > 40 => 0, > 20 => 1, > 10 => 2, _ => 3 });

    public byte OriginalFuseRemaining => (byte)System.Math.Clamp(OriginalFuseStage switch
    {
        0 => FuseLeft - 40,
        1 => FuseLeft - 20,
        2 => FuseLeft - 10,
        3 => FuseLeft,
        _ => 0
    }, 0, 255);

    // $AF:B676..B6B5. The contact tick loads image A. Subsequent stage
    // changes also execute $84:8EEA, consuming one tick immediately.
    private int BlinkFrame => (OriginalFuseStage switch
    {
        0 => tick / 8,
        1 => (41 - FuseLeft) / 4,
        2 => (21 - FuseLeft) / 2,
        _ => 11 - FuseLeft
    }) & 1;

    internal void InheritChildVelocity(SnesObjectPoolController slots)
    {
        if (!OriginalMotion)
            return;
        ownsChildSlot = true;
        // $82:A05B does not initialize velocity. PostSpawn applies the launch
        // velocity from the creation parameters on the following dispatch.
        Velocity = slots.RetainedVelocity(this);
    }

    protected override void OnDeath()
    {
        if (ownsChildSlot)
        {
            var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8).Pool;
            pool.WriteRetainedWord(Index, 26, unchecked((ushort)(Velocity.X.RawValue >> 8)));
            pool.WriteRetainedWord(Index, 28, unchecked((ushort)(-Velocity.Y.RawValue >> 8)));
            ownsChildSlot = false;
        }
        base.OnDeath();
    }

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

        if (HasBlastSequence)
            SetAnimationNames("BombDropped", "BombPlanted", "BombIdle", "BombAboutToExplode", "BombBlast");
        else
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
        if (State == BombBeenBombState.DROPPED && FrameCounter > 1)
            AdvanceFlight();

        // $82:80B4 updates +$0E even when the stopped actor no longer
        // checks for retirement. Its fuse and explosion keep running.
        int x = Origin.X.Floor() - Engine.Camera.Left.Floor();
        int y = Origin.Y.Floor() - Engine.Camera.Top.Floor();
        Visible = (ushort)(x + 32) < Engine.Camera.Width.Floor() + 64 &&
            (ushort)(y + 16) < Engine.Camera.Height.Floor() + 32 &&
            (State != BombBeenBombState.EXPLODING || HasBlastSequence);
    }

    private void AdvanceFlight()
    {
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
        // $82:8CB9 stops integrating after a hit without clearing VX/VY.
        Direction = (terrain.Contact & 4) != 0 ? Direction.NONE :
            (terrain.Contact & 1) != 0 ? Direction.RIGHT : Direction.LEFT;
        State = BombBeenBombState.PLANTED;
        Animating = false;
        CurrentAnimation.CurrentFrame = 0;
    }

    private void AdvanceFuse()
    {
        if (!OriginalMotion)
        {
            tick++;
            return;
        }
        // $82:8CF4 and $82:8D33 branch to the blast before decrementing
        // +$38 when support is gone. An ordinary timeout spends the fuse.
        int dx = 8 * Direction.GetHorizontalSignal();
        int dy = dx == 0 ? 12 : 0;
        if ((Sample(Origin.X.Floor() + dx, Origin.Y.Floor() + dy) & 0x3F) >= 0x34 && ++tick < FramesToExplode)
        {
            CurrentAnimation.CurrentFrame = 8 * BlinkFrame;
            return;
        }

        State = BombBeenBombState.EXPLODING;
        blast.Set(X1SkyClawData.BlastAnimationTable, 0, X1SkyClawData.Read);
        if (HasBlastSequence)
        {
            PaletteName = BombBeen.BlastSheet;
            SetCurrentAnimationByName("BombBlast", blast.Frame);
            if (!Engine.PlayNativeSound(OriginalGame.X1, 0x23, "Bomb Been bomb explosion", GetType().FullName))
                Engine.PlaySound(2, "Enemy Die (1)");
        }
        else
        {
            Visible = false;
            Engine.CreateExplosionEffect(Origin, useX1SmallEffectPool: false);
        }
    }

    private void OnExploding(EntityState state, long frameCounter)
    {
        // $82:8D5E checks the terminal flag after advancing, unlike Sky Claw.
        blast.Advance(0xAF0000, X1SkyClawData.Read);
        if ((blast.Flags & 0x80) != 0)
        {
            Kill();
            return;
        }
        if (HasBlastSequence)
            CurrentAnimation.CurrentFrame = blast.Frame;
        if (Engine.Player is { } player && IsTouching(player))
            Hurt(player, BombBeen.BOMB_EXPLOSION_DAMAGE);
    }

    private void OnPlanted(EntityState state, long frameCounter)
    {
        AdvanceFuse();
        if (!OriginalMotion && State == BombBeenBombState.PLANTED && frameCounter >= BombBeen.BOMB_PLANT_FRAMES)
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
