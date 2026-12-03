using System;
using System.Runtime.InteropServices;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Menus;
using XSharp.Engine.Stages;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private NativeSettingsSkin nativeSettingsSkin;
    private ITexture[] nativeSettingsFrame, nativeSettingsGlyphs;
    private void PrecacheNativeSettingsPresentation()
    {
        if (PauseMenu?.SourceGame == null || nativePausePackage == null) return;
        if (nativeSettingsFrame != null && nativeSettingsSkin?.Game == nativePausePackage.Manifest.Game) return;
        DisposeNativeSettingsPresentation();
        nativeSettingsSkin = new(nativePausePackage);
        ITexture Texture(uint[] pixels)
        {
            var texture = CreateEmptyTexture(8, 8, Format.A8R8G8B8);
            var mapped = texture.LockRectangle();
            try
            {
                var row = new int[8];
                for (int y = 0; y < 8; y++)
                {
                    for (int x = 0; x < 8; x++) row[x] = unchecked((int)pixels[y * 8 + x]);
                    Marshal.Copy(row, 0, IntPtr.Add(mapped.DataPointer, y * mapped.Pitch), 8);
                }
            }
            finally { texture.UnlockRectangle(); }
            return texture;
        }
        nativeSettingsFrame = Array.ConvertAll(nativeSettingsSkin.FrameTiles, Texture);
        nativeSettingsGlyphs = Array.ConvertAll(nativeSettingsSkin.Glyphs, Texture);
    }
    private void DisposeNativeSettingsPresentation()
    {
        if (nativeSettingsFrame != null) foreach (var texture in nativeSettingsFrame) DisposeResource(texture);
        if (nativeSettingsGlyphs != null) foreach (var texture in nativeSettingsGlyphs) DisposeResource(texture);
        nativeSettingsFrame = nativeSettingsGlyphs = null;
    }
    private static Color SettingsColor(uint color) => new((byte)(color >> 16), (byte)(color >> 8), (byte)color, (byte)(color >> 24));
    private void DrawSettingsTile(ITexture texture, MenuLayout layout, float x, float y, float width = 8, float height = 8)
    {
        var rect = layout.ToScreen(x, y, width, height);
        float sx = (float)StageSize.X / RenderRectangle.Width, sy = (float)StageSize.Y / RenderRectangle.Height;
        DrawTexture(new Box((rect.Left - RenderRectangle.Left) * sx, (rect.Top - RenderRectangle.Top) * sy,
            rect.Width * sx, rect.Height * sy), texture, linear: false);
    }
    internal bool DrawNativeSettingsPanel(ProfileSettingsPanelHUD panel)
    {
        if (PauseMenu?.SourceGame == null || nativeSettingsFrame == null) return false;
        var layout = panel.MenuLayout;
        var rect = layout.ToScreen(panel.X, panel.Y, panel.Width, panel.Height);
        if (!panel.Selection)
            FillRectangle(layout.ToScreen(panel.X - 8, 0, panel.Width + 16, panel.Height + 16), SettingsColor(nativeSettingsSkin.Background));
        FillRectangle(rect, SettingsColor(nativeSettingsSkin.Background));
        if (panel.Selection)
        {
            // Native X1/X2 select by a bright foreground window, while X3
            // changes label palettes. Keep that contrast instead of a host UI box.
            for (int row = 0; row < 7; row++)
            {
                int length = 4 - System.Math.Abs(3 - row);
                FillRectangle(layout.ToScreen(panel.X + 1, panel.Y + row + 3, length, 1), SettingsColor(nativeSettingsSkin.Accent));
            }
            return true;
        }
        // Tile straight edges; never stretch native corners or decorative pixels.
        for (int x = 8; x < panel.Width - 8; x += 8)
        {
            float width = System.Math.Min(8, panel.Width - 8 - x);
            DrawSettingsTile(nativeSettingsFrame[1], layout, panel.X + x, panel.Y, width);
            DrawSettingsTile(nativeSettingsFrame[7], layout, panel.X + x, panel.Y + panel.Height - 8, width);
        }
        for (int y = 8; y < panel.Height - 8; y += 8)
        {
            float height = System.Math.Min(8, panel.Height - 8 - y);
            DrawSettingsTile(nativeSettingsFrame[3], layout, panel.X, panel.Y + y, 8, height);
            DrawSettingsTile(nativeSettingsFrame[5], layout, panel.X + panel.Width - 8, panel.Y + y, 8, height);
        }
        DrawSettingsTile(nativeSettingsFrame[0], layout, panel.X, panel.Y);
        DrawSettingsTile(nativeSettingsFrame[2], layout, panel.X + panel.Width - 8, panel.Y);
        DrawSettingsTile(nativeSettingsFrame[6], layout, panel.X, panel.Y + panel.Height - 8);
        DrawSettingsTile(nativeSettingsFrame[8], layout, panel.X + panel.Width - 8, panel.Y + panel.Height - 8);
        return true;
    }
    internal bool DrawNativeSettingsText(ProfileSettingsTextHUD label)
    {
        if (PauseMenu?.SourceGame == null || nativeSettingsGlyphs == null) return false;
        int columns = System.Math.Max(0, (int)label.Width / 8), index = 0;
        foreach (char ch in label.Text)
        {
            if (index >= columns) break;
            char glyph = ch is >= ' ' and < (char)128 ? ch : ' ';
            DrawSettingsTile(nativeSettingsGlyphs[(label.Selected ? 96 : 0) + glyph - 32], label.MenuLayout,
                label.X + index++ * 8, label.Y);
        }
        return true;
    }
}
