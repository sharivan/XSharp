using XSharp.Engine.Entities;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal Keys ApplyPlayerInputEffects(Player player, Keys physical)
    {
        Keys held = physical;
        if (Entities == null)
            return held;
        foreach (var entity in Entities)
        {
            if (!entity.Alive || entity.MarkedToRemove || entity is not IPlayerInputEffect effect)
                continue;
            effect.ReadPhysicalInput(player, physical);
            held |= effect.GetInputOverlay(player).Held;
        }
        return held;
    }

    internal Keys GetForcedPlayerPresses(Player player)
    {
        Keys pressed = Keys.NONE;
        if (Entities == null)
            return pressed;
        foreach (var entity in Entities)
            if (entity.Alive && !entity.MarkedToRemove && entity is IPlayerInputEffect effect)
                pressed |= effect.GetInputOverlay(player).Pressed;
        return pressed;
    }
}
