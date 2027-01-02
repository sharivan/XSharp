using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    /// <summary>A moving support has resolved X's feet after the player pass
    /// and taken over movement. Action $1E holds the incoming vertical
    /// speed separately from the stationary ground displacement.</summary>
    public void BeginScriptedLanding(Direction facing)
    {
        var stored = Velocity.YVector;
        Direction = facing;
        Velocity = Vector.NULL_VECTOR;
        // The scripted wait replaces the firing row. Static movement
        // suspends the normal weapon clock, so it cannot expire the pose.
        EndFiringPose();
        WasLanded = true;
        OnLanded();
        Velocity = stored;
    }

    /// <summary>$08:B3C1 discards the weapon selection, queued shots
    /// and arm stock when the rocket command reaches the player.</summary>
    public void BeginRocketBuster()
    {
        Engine.TrySelectWeapon(null);
        CancelBusterCharge();
        EndFiringPose();
    }

    /// <summary>$08:B430 requests an ordinary shot without a button edge.
    /// Even a refused request takes the firing timer tail at $08:B957.</summary>
    public void AdvanceRocketBuster()
    {
        if (shots < Engine.PlayerBuster.MaximumShots && CanAllocateBasicBuster &&
            Engine.CanEmitPlayerWeaponFamily(this, "buster"))
        {
            Shooting = true;
            shotFrameCounter = 0;
            RefreshStandingShotAnimation();
            ShootLemon();
        }
        AdvanceWeaponFiringPoseClock();
    }

    public void EndRocketBuster() => EndFiringPose();
}
