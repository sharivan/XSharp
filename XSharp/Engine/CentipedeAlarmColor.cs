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

public readonly record struct X2RaiderWindow(int Radius, byte Red, byte Green, byte Blue);

public interface IX2RaiderDisplay
{
    X2RaiderWindow? Materialization { get; }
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
            if (entity is IX2RaiderDisplay { Materialization: { } frame } && entity.Alive &&
                !entity.MarkedToRemove && !IsInterfaceEntity(entity))
            {
                // $03:9F2E. Outside both windows, hide OBJ. The second
                // window keeps the player's side of the room visible.
                for (int i = 0; i < snesWindowOne.Length; i += 2)
                {
                    snesWindowOne[i] = (byte)(184 - frame.Radius);
                    snesWindowOne[i + 1] = (byte)(184 + frame.Radius);
                    snesWindowTwo[i] = 0;
                    snesWindowTwo[i + 1] = 136;
                }
                snesColor.Configure(0x13, 0x10, 0, 0, 0x0F, 0, 1, 0, 0x10,
                    frame.Red, frame.Green, frame.Blue, snesWindowOne, snesWindowTwo);
                return true;
            }
            if (entity is not IX2SpotlightColor { AlarmRed: byte value } || !entity.Alive || entity.MarkedToRemove ||
                entity.ControllerPriority < priority || IsInterfaceEntity(entity)) continue;
            priority = entity.ControllerPriority;
            red = value;
        }
        if (red == 0) return false;
        snesColor.Configure(0x13, 0, 0, 0, 0, 0, 0, 0, 0x13, red, 0, 0, snesWindowOne, snesWindowTwo);
        return true;
    }

    private bool RenderStageColor(Color backdrop)
    {
        if (!ConfigureX2WorldColor() && !ConfigureX3StageFlash()) return false;

        // Only a window enabling bit 5 also adds to the uncovered backdrop.
        if (backdrop.A == 255 && snesColor.FixedWhiteAddition(SnesColorLayer.Backdrop).HasValue)
        {
            // An opaque, uniform backdrop needs only one color calculation, even at 4x.
            System.Span<int> sample = stackalloc int[] { backdrop.ToBgra() };
            snesColor.Apply(sample, 1, 1, SnesColorLayer.Backdrop);
            Clear(Color.FromBgra(sample[0]));
        }
        else if ((snesColor.MathEnable & 0x20) != 0)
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
        RenderLowerWorld(background, lower, background, actors, scroll, Color.Transparent, colorMath: true);
        if (actors) RenderSnesSprites(0, worldActorsOnly: true);
        if (upper)
        {
            BeginSnesPass();
            RenderScrolledForeground(1);
            FinishMapPass(SnesColorLayer.Bg1, 1, false, false, scroll);
        }
        if (actors) RenderSnesSprites(1, worldActorsOnly: true);
        return true;
    }
}
