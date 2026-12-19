using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Menus;
using XSharp.Graphics;

namespace XSharp.Engine.Entities.HUD;

/// <summary>Owns the post-Intro menu clock. It advances on interface input, including
/// neutral updates, while the world and its normal random draw are stopped.</summary>
public sealed class X1PasswordHUD : MenuHUD
{
    public X1PasswordScreen Screen { get; private set; } = new();

    internal override void ReadMenuInput(Keys keys, Keys pressed)
    {
        // $80:F05E reads the current buttons. A key held through the fade counts.
        Screen.Advance((keys & (Keys.ACTION_KEYS | Keys.START)) != 0, Engine.RNG.NextValue);
        if (Screen.MusicRequested)
            Engine.PlayNativeMusic(OriginalGame.X1, 0x28);
    }

    public override void Render(IRenderTarget target)
    {
        var layout = MenuLayout;
        var (width, height) = layout.Canvas;
        int light = Screen.Brightness;
        Engine.FillRectangle(layout.ToScreen(0, 0, width, height), new Color(0, light, 3 * light));
        if (light == 0)
            return;

        float x = (width - 256) / 2, y = (height - 224) / 2;
        var ink = new Color(13 * light, 16 * light, 17 * light);
        Engine.DrawMenuText("PASSWORD", layout.ToScreen(x + 94, y + 6, 128, 18), ink);
        if (Screen.AcceptsInput)
            Engine.DrawMenuText("PRESS START", layout.ToScreen(x + 84, y + 189, 156, 24), ink);
    }
}

/// <summary>One of twelve independent display cells. Both controller banks have
/// their own positions. The presentation uses scalable geometry and the engine font.</summary>
public sealed class X1PasswordSlotHUD : MenuHUD
{
    [Property] public int Slot { get; set; }

    private X1PasswordScreen Screen => Engine.IntroPasswordScreen;
    public byte Digit => Screen.Digit(Slot);
    public byte Figure => Screen.Figure(Slot);
    public bool Flipped => Screen.Flipped(Slot);
    public byte PaletteIndex => Screen.DigitPalette(Slot);
    public (int X, int Y) DigitPosition => Screen.DigitPosition(Slot);
    public (int X, int Y) FigurePosition => Screen.FigurePosition(Slot);

    public override void Render(IRenderTarget target)
    {
        if (Screen is not { Ready: true, Brightness: > 0 } screen)
            return;
        var layout = MenuLayout;
        var (width, height) = layout.Canvas;
        float x = (width - 256) / 2, y = (height - 224) / 2;
        int b = screen.Brightness;
        var (cx, cy) = FigurePosition;
        var (dx, dy) = DigitPosition;
        var ink = PaletteIndex == 0 ? new Color(13 * b, 17 * b, 17 * b) : new Color(17 * b, 14 * b, 5 * b);
        Engine.FillRectangle(layout.ToScreen(x + cx - 21, y + cy - 27, 42, 42), new Color(2 * b, 4 * b, 7 * b));
        Engine.FillRectangle(layout.ToScreen(x + cx - 21, y + cy + 13, 42, 2), ink);
        int offset = Flipped ? -5 : 5;
        Engine.FillRectangle(layout.ToScreen(x + cx - 10, y + cy - 2, 20, 9), new Color(b, 2 * b, 5 * b));
        Engine.FillRectangle(layout.ToScreen(x + cx + offset - 2, y + cy, 4, Figure == 0 ? 5 : 2), ink);
        Engine.DrawMenuText((Digit + 1).ToString(), layout.ToScreen(x + dx, y + dy, 24, 18), ink);
    }
}
