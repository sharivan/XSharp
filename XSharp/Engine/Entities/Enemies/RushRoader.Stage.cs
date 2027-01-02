using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies;

public partial class RushRoader
{
    // $88:8FA7, $8FB6 and $8FEB install three different descriptors.
    // The spatial index needs the union of the two weapon receivers.
    private static readonly Box BodyContact = ((0, 2), (-14, -14), (14, 14));
    private static readonly Box LowerReceiver = ((0, 8), (-16, -6), (16, 6));
    private static readonly Box ReceiverBounds = ((0, 0), (-16, -14), (16, 14));

    private bool UsesStageMotion => SpawnOnCameraColumn && Engine.CurrentGame == Content.OriginalGame.X1;
    public override bool OwnsPlayerCollisionPass => UsesStageMotion;
    public override int HitboxPartCount => UsesStageMotion && Alive && State != RushRoaderState.OUT_OF_CONTROL ? 2 : 1;

    public override Box GetHitboxPart(int index)
    {
        if (HitboxPartCount == 1)
            return base.GetHitboxPart(index);
        if (index == 0)
            return LowerReceiver + Origin;
        if (index != 1)
            throw new System.ArgumentOutOfRangeException(nameof(index));
        Box body = HITBOX + Origin;
        return Direction == DefaultDirection ? body : body.Mirror(Origin);
    }

    private bool cruising;
    private FixedSingle brakingSpeed;

    private void Chase(long tick)
    {
        // $88:8F42 initializes the object, then $9028 sets up acceleration.
        if (FrameCounter < 2 || tick == 0)
            return;

        var target = Engine.Player;
        if (cruising && target != null &&
            (target.Origin.X.Floor() < Origin.X.Floor()) != (Direction == Direction.LEFT))
        {
            State = RushRoaderState.TURNING;
            return;
        }

        if ((Direction == Direction.RIGHT && BlockedRight) || (Direction == Direction.LEFT && BlockedLeft))
        {
            State = cruising ? RushRoaderState.BUMPING : RushRoaderState.TURNING;
            return;
        }

        if (!cruising)
            Velocity += (CHASING_ACCELERATION * Direction.GetHorizontalSignal(), 0);
    }

    private void Brake(long tick)
    {
        // The movement selection and the first brake visit each hold X.
        if (tick == 0)
            return;
        if (brakingSpeed == 0)
        {
            Velocity = Velocity.YVector;
            State = RushRoaderState.POST_TURNING;
            return;
        }
        brakingSpeed -= CHASING_DECELERATION * Direction.GetHorizontalSignal();
        Velocity = (brakingSpeed, Velocity.Y);
    }

    protected override void DoPhysics()
    {
        if (!UsesStageMotion)
        {
            base.DoPhysics();
            return;
        }
        if (FrameCounter <= 1)
            return;
        var vx = Velocity.X;
        var requestedX = Origin.X + vx;
        base.DoPhysics();

        // $84:91BE resolves the integer center, retaining the integrated
        // fraction. The brake reads the side flag on the following visit.
        if (State == RushRoaderState.TURNING && vx != 0 &&
            (vx < 0 && BlockedLeft || vx > 0 && BlockedRight))
        {
            var resolved = Origin.X.Floor();
            if (resolved != requestedX.Floor())
                brakingSpeed = 0;
            Origin = (resolved + (requestedX - requestedX.Floor()), Origin.Y);
        }

        // $88:9090..90A0 applies the speed cap AFTER integration. Right
        // crosses the cap strictly, left switches at equality.
        if (State == RushRoaderState.CHASING && (vx <= -CHASING_MAX_SPEED || vx > CHASING_MAX_SPEED))
        {
            cruising = true;
            Velocity = (CHASING_MAX_SPEED * Direction.GetHorizontalSignal(), Velocity.Y);
        }
        else if (State == RushRoaderState.TURNING && vx != 0 && vx.Abs < 64 / 256.0)
        {
            Velocity = Velocity.YVector;
            State = RushRoaderState.POST_TURNING;
        }

        if (Alive && !MarkedToRemove)
            CheckStagePlayerContact(BodyContact + Origin);
    }
}
