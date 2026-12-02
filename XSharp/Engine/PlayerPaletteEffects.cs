using XSharp.Engine.Entities;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal string GetPlayerPaletteEffect(Player player)
    {
        string palette = null;
        if (Entities == null) return null;
        foreach (var entity in Entities)
            if (entity.Alive && !entity.MarkedToRemove && entity is IPlayerPaletteEffect effect &&
                effect.GetPlayerPaletteName(player) is { } selected)
                palette = selected;
        return palette;
    }
}
