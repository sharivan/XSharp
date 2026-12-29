using XSharp.Engine.Content;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // $2A:BB24 loads $82, $83, $83. The two maps match the single
    // repeated page used by the direct stage-four graphics service.
    private bool warnedOstrichSky;

    internal void PrepareOstrichSky()
    {
        warnedOstrichSky = false;
        PrepareStagScenery();
        CheckOstrichSky();
    }

    private void CheckOstrichSky()
    {
        if (warnedOstrichSky || scenerySources.ContainsKey((StagPlane, true))) return;
        warnedOstrichSky = true;
        LogWarning($"Missing {StagPlane}. Continuing without the sky layer.", "Ostrich");
    }

    internal void SelectOstrichSky(int objectSet)
    {
        if (objectSet is 8 or 9)
        {
            if (Player != null) Player.X2OstrichSkyScroll = null;
            return;
        }
        // A graphics transfer can occur long after the stage has closed its asset cache.
        if (LevelAssetsPrecached && (objectSet == 11 || Player?.X2OstrichSkyScroll != null))
            CheckOstrichSky();
    }

    public void AdvanceOstrichSky(bool boarding, int deltaY)
    {
        if (customLevel is not { Game: OriginalGame.X2, Stage: 7, NativeBackdrop: not null } ||
            Player is not { } player) return;
        if (boarding && ObjectTile == 11)
            player.X2OstrichSkyScroll ??= 0;
        if (player.X2OstrichSkyScroll is { } scroll)
            player.X2OstrichSkyScroll = unchecked((ushort)(scroll + deltaY));
    }

    private void DrawOstrichScenery()
    {
        if (customLevel is not { Game: OriginalGame.X2, Stage: 7, NativeBackdrop: not null } ||
            Player?.X2OstrichSkyScroll is not { } scroll ||
            !sceneryPlanes.TryGetValue((StagPlane, true), out var plane)) return;

        // The first visible scanline reads BG3 VOFS + 1. Every cell
        // in this page has low priority. BG1 and BG2 both cover it.
        DrawRepeatedScenery(plane.Image, BackgroundPalette, FadingControl, 0, scroll + 1);
    }
}
