using System;
using XSharp.Engine.Entities;
using XSharp.Engine.Levels;
using XSharp.Graphics;
using XSharp.Graphics.Snes;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private readonly PowerPlantWindows plantWindows = new();

    private Color PreparePowerPlantLighting(Color backdrop)
    {
        plantWindows.Begin(0);
        foreach (var light in plantLights)
        {
            int subtraction = light.DisplayedSubtraction;
            if (subtraction == 0) continue;
            plantWindows.Begin(subtraction);
            if (!Editing && snesPass != null)
                foreach (var entity in aliveEntities)
                    if (entity is IPowerPlantWindowSource source && entity.Alive &&
                        !entity.MarkedToRemove && !IsInterfaceEntity(entity))
                        source.CollectWindows(plantWindows, snesPass.Width, snesPass.Height);
            break;
        }

        int amount = plantWindows.SubtractionFor(SnesColorLayer.Backdrop);
        if (amount == 0 || backdrop.A == 0) return backdrop;
        uint rgb = SnesTileRenderer.SubtractFixedColor((uint)backdrop.ToBgra(), amount, amount, amount);
        return Color.FromBgra((rgb & 0xFFFFFF) | ((uint)backdrop.A << 24));
    }

    // Draw the current priority group normally. Only while windows are open,
    // restore its unshaded texels from the same map draw on the GPU. Upper
    // tiles keep their alpha, so transparent texels leave lower OBJ intact.
    private void RenderMapPlanes(int layer, bool lowerBackground, bool terrain, bool upperBackground,
        bool backgroundOverTerrain, IBackgroundScrollSource scroll, Color backdrop)
    {
        void DrawPlanes()
        {
            if (lowerBackground)
            {
                RenderParallaxPlanes();
                World.RenderBackground(0, scroll);
            }
            if (upperBackground && !backgroundOverTerrain) World.RenderBackground(1, scroll);
            if (terrain) RenderScrolledForeground(layer);
            if (backgroundOverTerrain) World.RenderBackground(1, scroll);
        }

        if (visibleMapBandCount != 0)
        {
            if (!lowerBackground && !terrain && !upperBackground) return;
            var output = GetRenderTarget(0);
            try
            {
                SetRenderTarget(0, snesPass.RenderTarget);
                Clear(Color.Transparent);
                DrawPlanes();
            }
            finally
            {
                SetRenderTarget(0, output);
            }
            DrawPowerPlantBands(snesPass, visibleMapBands.AsSpan(0, visibleMapBandCount));
            return;
        }

        DrawPlanes();
        if (plantWindows.Bands.IsEmpty || plantWindows.SubtractionFor(SnesColorLayer.Bg1) == 0 ||
            layer == 1 && !terrain && !upperBackground) return;
        var destination = GetRenderTarget(0);
        var foreground = RenderForegroundPalette;
        var background = RenderBackgroundPalette;
        try
        {
            SetRenderTarget(0, snesPass.RenderTarget);
            Clear(backdrop);
            RenderBackgroundPalette = RenderForegroundPalette = null;
            DrawPlanes();
        }
        finally
        {
            RenderForegroundPalette = foreground;
            RenderBackgroundPalette = background;
            SetRenderTarget(0, destination);
        }
        DrawPowerPlantBands(snesPass, plantWindows.Bands);
    }

    protected virtual void DrawPowerPlantBands(ITexture texture, ReadOnlySpan<PowerPlantBand> bands) { }
}
