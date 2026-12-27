using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    /// <summary>A moving support has resolved X's feet after the player pass
    /// and taken over movement. Let normal landing select and time the pose.</summary>
    public void BeginScriptedLanding(Direction facing)
    {
        Direction = facing;
        Velocity = Vector.NULL_VECTOR;
        WasLanded = true;
        OnLanded();
    }
}
