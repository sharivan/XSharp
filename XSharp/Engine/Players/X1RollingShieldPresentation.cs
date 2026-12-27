using System;
using System.Collections.Generic;
using XSharp.Engine.Graphics;

namespace XSharp.Engine.Players;

/// <summary>Sprite crops in the common weapons sheet for groups $48 and $8E.
/// Image numbers identify both an assembly and its current tile transfers.</summary>
internal static class X1RollingShieldPresentation
{
    internal const string Art = "Sprites.X.Weapons.png";
    internal const string Pieces = "Rolling Shield pieces";

    internal readonly record struct Part(int Crop, int X, int Y, int Size, bool Mirror, bool Flip, int Inset)
    {
        public int CenterX => X + Size / 2 + Inset;
        public int CenterY => Y + Size / 2;
        public Part Reflected => this with { X = -X - Size, Mirror = !Mirror, Inset = -Inset };
    }

    private readonly record struct Crop(int Left, int Top, int Width, int Height);
    private static readonly List<Crop> Crops = [];
    private static readonly Part[][] Left = Prepare();
    private static readonly Part[][] Right = Array.ConvertAll(Left, row => Array.ConvertAll(row, part => part.Reflected));

    internal static ReadOnlySpan<Part> Frame(int image, bool right) => (right ? Right : Left)[image];

    private static Part[][] Prepare()
    {
        var poses = new List<Part[]>();
        var parts = new List<Part>();
        void Add(int left, int top, int x, int y, int size, bool mirror = false, bool flip = false, int inset = 0)
        {
            var cell = new Crop(left, top, inset == 0 ? size : 2, size);
            int crop = Crops.IndexOf(cell);
            if (crop < 0)
            {
                crop = Crops.Count;
                Crops.Add(cell);
            }
            parts.Add(new(crop, x, y, size, mirror, flip, inset));
        }
        void Finish()
        {
            poses.Add(parts.ToArray());
            parts.Clear();
        }

        // Muzzle. The common sheet separates the two sparks from the flare
        // and leaves a blank column at 83 before the last column at 84.
        // Draw that strip at its original position under the same OBJ clip.
        foreach (bool flip in new[] { false, true })
        {
            int y = flip ? 0 : -8;
            Add(56, 849, -2, flip ? 8 : -16, 8, true, flip);
            Add(68, 849, 0, y, 8, true, flip);
            Add(76, 849, -8, y, 8, true, flip);
            Add(83, 849, -8, y, 8, true, flip, -3);
        }
        Finish();

        // $85:AF87. Rotation uses 1,2,4,3. The two vertical poses have
        // opposite one-pixel offsets. Images 1 and 4 load different tiles.
        void Orb(int left, int dy)
        {
            for (int x = 0; x < 32; x += 16)
            {
                Add(left + x, 841, x - 16, dy - 16, 16);
                Add(left + x, 857, x - 16, dy, 16);
            }
            Finish();
        }
        Orb(87, 0);
        Orb(120, 1);
        Orb(186, -1);
        Orb(153, 0);

        // The barrier repeats the upper-left cells across both axes.
        // Specify the source cell and its top-left offset relative to X.
        void Quadrants(int left, int top, int x, int y, int size = 8, int rightShift = 0)
        {
            int right = -x - size + rightShift;
            Add(left, top, x, y, size);
            Add(left, top, right, y, size, true);
            Add(left, top, x, -y - size, size, false, true);
            Add(left, top, right, -y - size, size, true, true);
        }
        // The contracting particles use asymmetric spacing in the middle row.
        Quadrants(239, 824, -8, -32);
        Quadrants(229, 832, -18, -24);
        Quadrants(237, 832, -10, -24);
        Quadrants(224, 840, -24, -16, rightShift: -1);
        Quadrants(232, 840, -16, -16, rightShift: -1);
        Quadrants(222, 848, -25, -8);
        Finish();
        Quadrants(282, 832, -16, -24);
        Quadrants(290, 832, -8, -24);
        Quadrants(290, 840, -8, -16);
        Quadrants(274, 840, -24, -16, 16);
        Finish();
        Quadrants(324, 840, -16, -16, 16);
        Finish();
        Quadrants(358, 848, -8, -8);
        Finish();
        Quadrants(376, 840, -16, -16, 16);
        Finish();

        // Pose 6 reuses pose 5's tiles at a greater radius. The top and
        // bottom arcs win the native overlaps, so draw the sides first.
        foreach (int radius in new[] { 18, 22 })
        {
            Quadrants(460, 840, -radius, -16, 16);
            Quadrants(476, 824, -16, -radius, 16);
            Finish();
        }
        Quadrants(418, 832, -16, -24);
        Quadrants(410, 840, -24, -16);
        Quadrants(414, 848, -20, -8);
        Quadrants(418, 840, -16, -16);
        Quadrants(426, 837, -8, -19);
        Finish();

        // $85:AFB9. The last of the sheet's five sustained orbs uses the
        // base row ($0184). The four preceding orbs already have a pulse.
        void Ring(int left, int centerSize)
        {
            Quadrants(left + 8, 832, -16, -24);
            Quadrants(left + 16, 832, -8, -24);
            Quadrants(left, 840, -24, -16);
            Quadrants(left, 848, -24, -8);
            Quadrants(left + 8, 840, -16, -16, centerSize);
            Finish();
        }
        Ring(526, 8);
        Ring(576, 16);
        Ring(826, 16);
        return poses.ToArray();
    }

    internal static void Bind(SpriteSheet sheet)
    {
        var sequence = sheet.AddFrameSquence("Original", 0);
        var pieces = sheet.AddFrameSquence(Pieces);
        foreach (var crop in Crops)
            pieces.AddFrame(crop.Left, crop.Top, crop.Width, crop.Height);
        foreach (var row in Left)
            sequence.Add(pieces[row[^1].Crop]);
    }
}
