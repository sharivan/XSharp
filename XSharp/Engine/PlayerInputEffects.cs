using XSharp.Engine.Entities;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal Keys ApplyPlayerInputEffects(Player player, Keys physical)
    {
        Keys held = physical;
        PlayerInputOverlay? replacement = null;
        if (Entities == null)
            return held;
        foreach (var entity in Entities)
        {
            if (!entity.Alive || entity.MarkedToRemove || entity is not IPlayerInputEffect effect)
                continue;
            effect.ReadPhysicalInput(player, physical);
            var overlay = effect.GetInputOverlay(player);
            if (overlay.ReplaceInput) replacement = overlay;
            else held |= overlay.Held;
        }
        return replacement?.Held ?? held;
    }

    internal Keys GetForcedPlayerPresses(Player player)
    {
        Keys pressed = Keys.NONE;
        PlayerInputOverlay? replacement = null;
        if (Entities == null)
            return pressed;
        foreach (var entity in Entities)
            if (entity.Alive && !entity.MarkedToRemove && entity is IPlayerInputEffect effect)
            {
                var overlay = effect.GetInputOverlay(player);
                if (overlay.ReplaceInput) replacement = overlay;
                else pressed |= overlay.Pressed;
            }
        return replacement?.Pressed ?? pressed;
    }
}
