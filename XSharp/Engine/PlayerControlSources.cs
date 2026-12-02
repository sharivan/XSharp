using XSharp.Engine.Entities;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal IPlayerControlSource GetPlayerControlSource(Player player)
    {
        IPlayerControlSource selected = null;
        if (Entities == null) return null;
        foreach (var entity in Entities)
            if (entity.Alive && !entity.MarkedToRemove && entity is IPlayerControlSource source && source.ControlsPlayer(player))
                selected = source;
        return selected;
    }
}
