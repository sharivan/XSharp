using XSharp.Engine.Entities;
namespace XSharp.Engine;
public abstract partial class BaseEngine
{
    internal bool HasPlayerFiringPoseSource(Player player)
    {
        foreach(var entity in Entities)
            if((entity.Alive||entity.Spawning)&&!entity.MarkedToRemove&&entity is IPlayerFiringPoseSource source&&source.HoldsFiringPose(player))return true;
        return false;
    }
}
