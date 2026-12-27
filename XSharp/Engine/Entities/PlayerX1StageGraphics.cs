using XSharp.Engine.Timing;

namespace XSharp.Engine.Entities;

public partial class Player
{
    internal (int Parts, int Tiles) X1StageGraphicsPose()
    {
        if (!Shooting && (Dashing || PostDashing))
            return X1StageGraphicsWork.GroundDashPose(dashFrameCounter, PostDashing);
        return X1HighwayPose();
    }
}
