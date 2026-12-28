using XSharp.Engine.Content;

namespace XSharp.Engine;

public interface IX3StageFlash
{
    byte? FixedWhite { get; }
}

public abstract partial class BaseEngine
{
    // $07:EF10..EFAF. TM remains $13 (BG1, BG2 and OBJ). CGADSUB
    // $37 also selects BG3, which is not on this room's main screen.
    // Fixed addition includes the backdrop and palettes
    // 4..7. X, the HUD and the small explosions keep their own colors.
    internal byte? X3FixedWhite()
    {
        if (CurrentGame != OriginalGame.X3 || CurrentStage != 6) return null;
        foreach (var entity in Entities)
            if (entity.Alive && !entity.MarkedToRemove && entity is IX3StageFlash { FixedWhite: byte white })
                return white;
        return null;
    }

    internal bool ConfigureX3StageFlash()
    {
        if (X3FixedWhite() is not byte level) return false;
        snesColor.Configure(0x13, 0, 0, 0, 0, 0, 0, 0, 0x37, level, level, level, snesWindowOne, snesWindowTwo);
        return true;
    }
}
