namespace XSharp.Engine;

/// <summary>
/// X3 movement overrides verified independently of the X2 profile.
/// </summary>
public sealed record MegaManX3PhysicsProfile : PlayerPhysicsProfile
{
    public MegaManX3PhysicsProfile()
    {
        Name = "x3";
        // X3 US idle, pre-walk and dash tail-call $04:A6FE. Full walk
        // ($04:841C) returns from it and enters $04:845C in the same update.
        PrepareGroundJumpImpulse = true;
        LaunchWalkingJumpImmediately = true;
    }
}
