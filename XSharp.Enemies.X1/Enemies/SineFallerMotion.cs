using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Entities.Enemies;

public enum SineFallerState
{
    FALLING,
    CHASING,
    ESCAPING
}

// The SNES routine stores positive Y velocity upward. All velocities here use
// the engine convention of positive Y downward.
[Serializable]
internal class SineFallerMotion
{
    internal SineFallerState State
    {
        get; private set;
    }
    internal Vector Velocity
    {
        get; private set;
    }
    internal bool MoveThisFrame
    {
        get; private set;
    }
    internal Vector Displacement
    {
        get; private set;
    }
    private int chasePhase;
    private int chaseDirection;
    private Vector spawnOrigin;
    private bool hurtPlayer;

    internal void Reset(Vector origin)
    {
        spawnOrigin = origin;
        State = SineFallerState.FALLING;
        Velocity = (0, 2);
        Displacement = Velocity;
        MoveThisFrame = true;
        chasePhase = 0;
        chaseDirection = 0;
        hurtPlayer = false;
    }

    internal void HurtPlayer()
    {
        hurtPlayer = true;
    }

    internal void Step(Vector origin, Vector playerOrigin, FixedSingle cameraTop)
    {
        MoveThisFrame = true;
        Displacement = Velocity;
        switch (State)
        {
            case SineFallerState.FALLING:
                if (origin.Y.Floor() + 2 > cameraTop.Floor() + 32)
                    State = SineFallerState.CHASING;
                CheckDistance(playerOrigin);
                break;

            case SineFallerState.CHASING:
                if (hurtPlayer)
                {
                    StartEscaping();
                    MoveThisFrame = false;
                    break;
                }
                Chase(origin, playerOrigin.X);
                CheckDistance(playerOrigin);
                break;

            case SineFallerState.ESCAPING:
                Velocity = (0, -4);
                Displacement = Velocity;
                break;

        }
    }

    private void Chase(Vector origin, FixedSingle playerX)
    {
        if (chasePhase == 0)
        {
            Velocity = (0, FixedSingle.FromSubpixels(64));
            chaseDirection = origin.X.Floor() >= playerX.Floor() ? -1 : 1;
            chasePhase = 1;
            MoveThisFrame = false;
            return;
        }

        if (chasePhase == 1)
        {
            var speed = Velocity.X + FixedSingle.FromSubpixels(64 * chaseDirection);
            var nextX = (origin.X + speed).Floor();
            if (chaseDirection > 0 ? nextX > playerX.Floor() : nextX <= playerX.Floor())
                chasePhase = 2;
            Displacement = (speed, Velocity.Y);
            Velocity = (speed.Clamp(-4, 4), Velocity.Y);
            return;
        }

        if (Velocity.X == 0)
        {
            chasePhase = 0;
            MoveThisFrame = false;
            return;
        }

        Velocity = (Velocity.X - FixedSingle.FromSubpixels(32 * chaseDirection), Velocity.Y);
        Displacement = Velocity;
    }

    private void CheckDistance(Vector playerOrigin)
    {
        if (System.Math.Abs(spawnOrigin.X.Floor() - playerOrigin.X.Floor()) >= 256
            || System.Math.Abs(spawnOrigin.Y.Floor() - playerOrigin.Y.Floor()) >= 192)
            StartEscaping();
    }

    private void StartEscaping()
    {
        State = SineFallerState.ESCAPING;
    }
}
