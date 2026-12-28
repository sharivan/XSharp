using XSharp.Engine.Content;
using XSharp.Engine.World;
using XSharp.Graphics;
using XSharp.Graphics.Snes;

namespace XSharp.Engine;

/// <summary>Last write to the spotlight's fixed red register in the active dispatch.</summary>
public interface IX2SpotlightColor
{
    byte? AlarmRed { get; }
}

public abstract partial class BaseEngine
{
    internal bool ConfigureCentipedeAlarm()
    {
        if (CurrentGame != OriginalGame.X2 || CurrentStage != 5) return false;
        // $29:9A96 stores the entire countdown difference. $08:8118
        // retains the low five bits and then overwrites green and blue.
        int priority = int.MinValue;
        byte red = 0;
        foreach (var entity in Entities)
        {
            if (entity is not IX2SpotlightColor { AlarmRed: byte value } || !entity.Alive || entity.MarkedToRemove ||
                entity.ControllerPriority < priority || IsInterfaceEntity(entity)) continue;
            priority = entity.ControllerPriority;
            red = value;
        }
        if (red == 0) return false;
        snesColor.Configure(0x13, 0, 0, 0, 0, 0, 0, 0, 0x13, red, 0, 0, snesWindowOne, snesWindowTwo);
        return true;
    }

    private bool RenderX2WorldColor(Color backdrop)
    {
        if (!ConfigureX2WorldColor()) return false;

        // Only a window enabling bit 5 also adds to the uncovered backdrop.
        if ((snesColor.MathEnable & 0x20) != 0)
        {
            System.Array.Fill(snesPixels, backdrop.ToBgra());
            UploadSnesPass(SnesColorLayer.Backdrop);
        }
        BeginHighwayLighting();
        bool background = drawBackground && GameplayLayerVisible("background");
        bool lower = drawDownLayer && GameplayLayerVisible("foreground");
        bool upper = drawUpLayer && GameplayLayerVisible("foreground");
        bool actors = drawSprites && GameplayLayerVisible("actors");
        var scroll = background ? BackgroundLayout.FindScroll() : null;
        if (actors && HasRearSprites()) RenderSnesSprites(0, worldActorsOnly: true, rear: true);
        if (background || lower)
        {
            BeginSnesPass();
            RenderMapPlanes(0, background, lower, background, scroll?.UpperBackgroundOverTerrain == true, scroll, Color.Transparent);
            FinishSnesPass(SnesColorLayer.Bg1);
        }
        if (actors) RenderSnesSprites(0, worldActorsOnly: true);
        if (upper)
        {
            BeginSnesPass();
            RenderScrolledForeground(1);
            FinishSnesPass(SnesColorLayer.Bg1);
        }
        if (actors) RenderSnesSprites(1, worldActorsOnly: true);
        return true;
    }
}
