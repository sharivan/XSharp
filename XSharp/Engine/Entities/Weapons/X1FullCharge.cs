using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>X1 ordinary full charge ($03). The muzzle and collision clocks
/// are independent of the presentation sheet's animation lengths.</summary>
public sealed class X1FullCharge : BusterCharged
{
    private const int LaunchAge = 6;
    private byte boxIndex;
    private byte impactTicks;
    private Vector? pendingImpact;

    public byte GunPose { get; set; }

    // Assembly $9E uses four parts for flight images $02 and $03,
    // six for the muzzle, the wide flight cell and the impact.
    internal int X1TransferParts => Hitting || boxIndex != 2 ? 6 : 4;

    // $85:AB9A and $AF:E4FA. A repeated image only costs an upload
    // when the animation script actually starts its next entry.
    internal int X1TransferTiles => Firing ? (FrameCounter == 2 ? 12 : 0)
        : State == ChargedState.SHOOTING ? ((FrameCounter - 1 - LaunchAge) % 6) switch
        {
            0 or 2 or 5 => 16, 3 => 9, _ => 0
        } : 0;

    protected override bool UsesClosedX1Contact => true;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        DefaultDirection = Direction.RIGHT;
        Origin = Muzzle();
        Damage = 0;
        // $83:8C4E prepares the slot before the first submission to OAM.
        Visible = false;
        boxIndex = 0;
        impactTicks = 0;
        pendingImpact = null;
    }

    private Vector Muzzle() => X1ArmBusterControl.GunOrigin(X1GunAnchor, GunPose, Direction == Direction.RIGHT);

    protected override void OnFrame()
    {
        if (frameToKill > 0 && LifecycleFrame >= frameToKill)
        {
            base.OnFrame();
            return;
        }
        // $83:8C4E..8CC0. Update before contacts, including enemy-owned passes.
        if (pendingImpact is Vector point)
        {
            pendingImpact = null;
            Origin = WithX1ShotFractions(point);
            SetState(ChargedState.HITTING);
            // Clip 5: contacts at 159/416, impact for eight updates, removal
            // at 168/425. Count controller updates, independent of rendering.
            impactTicks = 8;
        }
        else if (Hitting && impactTicks > 0 && --impactTicks == 0)
        {
            Kill();
            return;
        }
        else if (Firing && FrameCounter < LaunchAge)
        {
            Vector muzzle = WithX1ShotFractions(Muzzle());
            Origin = FrameCounter == 0 ? muzzle : new Vector(muzzle.X, Origin.Y);
            if (FrameCounter == 1)
            {
                Visible = true;
                Damage = BaseDamage;
            }
            boxIndex = (byte)(FrameCounter < 2 ? 0 : 1);
        }
        else if (Firing || State == ChargedState.SHOOTING)
        {
            if (Firing)
                SetState(ChargedState.SHOOTING);
            else
                Origin += Velocity;
            boxIndex = (byte)((FrameCounter - LaunchAge) % 6 is 3 or 4 ? 3 : 2);
            // $83:8C88 selects the terminal phase. $83:8D29 releases the
            // projectile on the next update without another movement step.
            if (HasLeftX1Viewport())
            {
                Damage = 0;
                Visible = false;
                KillOnNextFrame();
            }
        }

        base.OnFrame();
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        // $83:8C4E submits the current pose before consuming its duration.
        // OnFrame already completed and incremented FrameCounter before
        // post-think advanced Animation. Use the same age as collision.
        long age = FrameCounter - 1;
        if (Engine.Editing)
            base.RenderAnimation(target, animation);
        else if (Firing)
            animation.RenderFrame(target, (int)age);
        else if (Hitting && impactTicks > 0)
            animation.RenderFrame(target, 8 - impactTicks);
        else if (State == ChargedState.SHOOTING)
            animation.RenderFrame(target, (int)((age - LaunchAge) % 6));
        else
            base.RenderAnimation(target, animation);
    }

    protected override void OnStartShooting(EntityState state, EntityState lastState)
    {
        Velocity = Profile.ChargedSpeed * (Direction == Direction.RIGHT ? Vector.RIGHT_VECTOR : Vector.LEFT_VECTOR);
    }

    protected override void DoPhysics()
    {
        // Motion already ran in OnFrame. Launch sets speed without advancing.
    }

    protected override Box GetHitbox() => boxIndex switch
    {
        0 => new((0, 0), (-9, -11), (9, 11)),
        1 => new((4, 0), (-13, -11), (13, 11)),
        2 => new((-4, 0), (-18, -17), (18, 17)),
        _ => new((-1, 0), (-21, -17), (21, 17))
    };

    protected override void BeginImpact(Enemy enemy)
    {
        pendingImpact = X2BusterControl.ContactPoint(TargetBox(enemy), Hitbox, Origin);
    }

    protected override void OnAnimationEnd(Animation animation)
    {
        if (!Firing && !Hitting)
            base.OnAnimationEnd(animation);
    }
}
