using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>X1 ordinary full charge ($03). The muzzle and collision clocks
/// are independent of the presentation sheet's animation lengths.</summary>
public sealed class X1FullCharge : BusterCharged
{
    private const int LaunchAge = 6;
    private const int ReflectionTicks = 14;
    private byte boxIndex;
    private byte impactTicks;
    private Vector? pendingImpact;
    private bool reflectedImpact;

    public byte GunPose { get; set; }

    // Assembly $9E uses four parts for flight images $02 and $03,
    // six for the muzzle, the wide flight cell and a normal impact.
    // The reflected images $07..$0B all use four parts ($8D:A7BD).
    internal int X1TransferParts => reflectedImpact && Exploding ? 4 : Hitting || boxIndex != 2 ? 6 : 4;

    // $85:AB9A and $AF:E4FA. A repeated image only costs an upload
    // when the animation script actually starts its next entry.
    internal int X1TransferTiles => reflectedImpact && Exploding ? (ReflectionTicks - impactTicks) switch
        {
            0 or 4 => 16, 10 or 12 => 4, _ => 0
        } : Firing ? (FrameCounter == 2 ? 12 : 0)
        : State == ChargedState.SHOOTING ? ((FrameCounter - 1 - LaunchAge) % 6) switch
        {
            0 or 2 or 5 => 16, 3 => 9, _ => 0
        } : 0;

    protected override bool UsesClosedX1Contact => true;

    // $83:8C52 excludes the initial muzzle until $83:8C7D. Recording
    // an overlap early would consume this receiver's only OnStartTouch.
    protected override bool CheckTouching(Entity entity) =>
        (entity is not Enemy || !Firing || Damage > 0) && base.CheckTouching(entity);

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
        reflectedImpact = false;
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
            AdvanceX1ShotExclusion(); // $83:8CFF and $83:8D56
            Origin = WithX1ShotFractions(point);
            if (reflectedImpact)
            {
                // $83:8D34 selects animation 3. Six two-tick cells and a
                // terminal cell hold the slot until $83:8D29 releases it.
                Vector storedSpeed = Velocity;
                SetState(ChargedState.EXPLODING);
                Velocity = storedSpeed;
                impactTicks = ReflectionTicks;
            }
            else
            {
                SetState(ChargedState.HITTING);
                // Clip 5: contacts at 159/416, impact for eight updates,
                // removal at 168/425, independent of rendering.
                impactTicks = 8;
            }
        }
        else if (impactTicks > 0 && --impactTicks == 0)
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
                SetX1ShotExclusion(0); // $83:8C7D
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
                Origin += Velocity.XVector;
            boxIndex = (byte)((FrameCounter - LaunchAge) % 6 is 3 or 4 ? 3 : 2);
            // $83:8C88 selects the terminal phase. $83:8D29 releases the
            // projectile on the next update without another movement step.
            if (HasLeftX1Viewport())
            {
                Damage = 0;
                Visible = false;
                SetX1ShotExclusion(4); // $83:8C98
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
        else if (reflectedImpact && Exploding && impactTicks > 0)
            animation.RenderFrame(target, System.Math.Min(5, (ReflectionTicks - impactTicks) / 2));
        else if (State == ChargedState.SHOOTING)
            animation.RenderFrame(target, (int)((age - LaunchAge) % 6));
        else
            base.RenderAnimation(target, animation);
    }

    protected override void OnStartShooting(EntityState state, EntityState lastState)
    {
        // $83:8CD4 only replaces +$1A. $82:823E integrates X in isolation.
        Velocity = new Vector(Direction == Direction.RIGHT ? Profile.ChargedSpeed : -Profile.ChargedSpeed, Velocity.Y);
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

    // Rev 1 $84:9EEE requests routine $04. $84:9ECE stores the inclusive
    // contact point, consumed by $83:8D46 on the next weapon update.
    public override void ReflectFrom(Enemy enemy)
    {
        Damage = 0;
        reflectedImpact = true;
        BeginImpact(enemy);
        PlayReflectionSound();
    }

    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        // $84:9E99..9EDE also records a lethal contact while the shot
        // continues flying. Only a survivor enters the impact routine.
        if (UsesX1ShotSlot)
            RetainX1ShotContact(enemy, damage);
        base.OnHit(enemy, damage);
    }

    protected override void BeginImpact(Enemy enemy)
    {
        var point = X1ContactPoint(enemy);
        pendingImpact = point;
        if (reflectedImpact && UsesX1ShotSlot)
            RetainX1ShotPoint(point, true); // $84:9F00
    }

    protected override void OnAnimationEnd(Animation animation)
    {
        if (!Firing && !Hitting && !(Exploding && reflectedImpact))
            base.OnAnimationEnd(animation);
    }
}
