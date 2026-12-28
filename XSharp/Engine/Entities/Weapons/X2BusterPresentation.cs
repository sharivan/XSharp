using XSharp.Engine.Graphics;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Color = XSharp.Graphics.Color;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>Bind the two X2 charge scripts to their existing Weapons.png cells.
/// The weapon controller owns the clock, including the stationary impact scripts.</summary>
public static class X2BusterPresentation
{
    private const string PaletteName = "X2 Buster";
    private const string Semi = "X2/SemiChargedShotNative";
    private const string Full = "X2/ChargedShotNative";

    internal static void AddSequences(SpriteSheet sheet)
    {
        var previous = sheet.CurrentPalette;
        if (sheet.CurrentTexture != null)
        {
            // USA $05:B160, indices 1..14. Two matching silhouettes are in
            // a different color row of the common sheet. Look up those colors
            // only for these indexed crops and keep every other user untouched.
            Color[] colors =
            [
                Color.Transparent, new(248,248,248), new(104,248,176), new(0,224,104),
                new(0,200,104), new(0,168,88), new(192,240,248), new(48,232,248),
                new(248,192,240), new(0,200,248), new(200,56,112), new(248,160,216),
                new(248,80,168), new(0,160,248), new(0,96,248)
            ];
            Color[] source = [.. colors, new(224,232,224), new(160,224,160), new(112,224,112),
                new(64,192,64), new(32,160,32), new(80,160,224), new(160,224,224), new(120,192,224)];
            Color[] display = [.. colors, colors[1], colors[2], colors[3], colors[4],
                colors[5], colors[9], colors[6], colors[7]];
            var engine = BaseEngine.Engine;
            engine.PrecachePalette(PaletteName, display, raiseExceptionIfNameAlreadyExists: false);
            sheet.CurrentPalette = engine.PrecachePalette("X2 Buster.Source", source, raiseExceptionIfNameAlreadyExists: false);
        }

        try
        {
            // $0D:86C0 and $0D:B057, in native image order, facing right.
            // Each rectangle is followed by its pivot inside the trimmed crop.
            Add(Semi, [
                (138, 274, 16, 14, 4, 7), (158, 269, 24, 24, 4, 12),
                (187, 275, 28, 12, 4, 6), (221, 277, 32, 8, 4, 4),
                (379, 562, 38, 16, 2, 8), (344, 275, 38, 12, 4, 6),
                (303, 270, 36, 22, 3, 10), (487, 273, 16, 16, 8, 8),
                (507, 269, 24, 24, 12, 12), (555, 270, 22, 22, 11, 11),
                (581, 269, 24, 24, 12, 12), (609, 269, 24, 24, 12, 12)
            ]);
            Add(Full, [
                (144, 440, 14, 20, 7, 10), (170, 321, 23, 16, 8, 8),
                (261, 432, 46, 32, 34, 16), (164, 433, 47, 32, 32, 16),
                (216, 433, 40, 32, 27, 16), (387, 599, 14, 20, 7, 10),
                (336, 434, 24, 28, 8, 14), (368, 434, 28, 28, 14, 14),
                (400, 435, 26, 26, 13, 13), (462, 433, 30, 30, 15, 15),
                (496, 432, 32, 32, 16, 16), (532, 432, 32, 32, 16, 16)
            ]);
        }
        finally
        {
            sheet.CurrentPalette = previous;
        }

        void Add(string name, (int X, int Y, int Width, int Height, int PivotX, int PivotY)[] cells)
        {
            var sequence = sheet.AddFrameSquence(name);
            foreach (var c in cells)
                sequence.AddFrame(new Box(c.X + c.PivotX, c.Y + c.PivotY, c.X, c.Y, c.Width, c.Height), Box.EMPTY_BOX);
        }
    }

    public static void Apply(Weapon shot, X2BusterControl control)
    {
        if (control.TransferUnits != 0 && shot.Shooter is Player player)
            player.RecordX2BusterTransfer();
        var state = control.OriginalState;
        string name = state.Id == 1 ? Semi : Full;
        if (shot.CurrentAnimation?.Name != name)
        {
            shot.SetCurrentAnimationByName(name, 0);
            shot.PaletteName = PaletteName;
        }
        shot.Animating = false;
        shot.CurrentAnimation.CurrentFrame = state.AnimationFrame;
        shot.Visible = control.DrawRequested;
    }
}
