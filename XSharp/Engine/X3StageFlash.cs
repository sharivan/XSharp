using XSharp.Engine.Content;
using XSharp.Graphics;
using XSharp.Graphics.Snes;

namespace XSharp.Engine;

public interface IX3StageFlash
{
    byte? FixedWhite { get; }
}

/// <summary>$03:B984 supplies inclusive columns and an exclusive bottom scanline.</summary>
public interface IX3CorridorWindow
{
    byte WhiteSteps { get; }
    (int Left, int Right, int Top, int Bottom)? ColorWindow { get; }
}

public abstract partial class BaseEngine
{
    // Once the rectangle fills the screen the palette ramp includes all
    // 256 entries, including low OBJ and the HUD. Apply it after composition.
    private void ApplyX3CorridorWhite()
    {
        if (Editing || CurrentGame != OriginalGame.X3 || CurrentStage != 13) return;
        foreach (var entity in Entities)
        {
            if (!entity.Alive || entity.MarkedToRemove ||
                entity is not IX3CorridorWindow { WhiteSteps: > 0 } corridor) continue;
            byte level = corridor.WhiteSteps;
            if (level == 31)
                Clear(Color.White);
            else if (snesPass != null)
            {
                BeginSnesPass();
                DrawSnesComposedTexture(stageTexture);
                snesColor.Configure(0x13, 0, 0, 0, 0, 0, 0, 0, 0x37, level, level, level, snesWindowOne, snesWindowTwo);
                FinishSnesPass(SnesColorLayer.Bg1);
            }
            return;
        }
    }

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
        if (CurrentGame == OriginalGame.X3 && CurrentStage == 13)
        {
            foreach (var entity in Entities)
            {
                if (!entity.Alive || entity.MarkedToRemove ||
                    entity is not IX3CorridorWindow { ColorWindow: { } window }) continue;
                for (int y = 0; y < 224; y++)
                {
                    bool inside = y >= window.Top && y < window.Bottom;
                    snesWindowOne[2 * y] = inside ? (byte)window.Left : (byte)255;
                    snesWindowOne[2 * y + 1] = inside ? (byte)window.Right : (byte)0;
                }
                // $03:B891..B8BC. Apply +15 to the maps and high OBJ
                // palettes only. Window masks for the screens stay off.
                snesColor.Configure(0x13, 0, 0, 0, 0x20, 0, 0, 0x10, 0x13, 15, 15, 15,
                    snesWindowOne, snesWindowTwo);
                return true;
            }
        }
        if (X3FixedWhite() is not byte level) return false;
        snesColor.Configure(0x13, 0, 0, 0, 0, 0, 0, 0, 0x37, level, level, level, snesWindowOne, snesWindowTwo);
        return true;
    }
}
