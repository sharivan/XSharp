using System.Collections.Generic;
using System.Runtime.InteropServices;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private readonly Dictionary<(int, ArmorParts), SpriteSheet.Frame> rabbitPunchFrames = new();

    // The shared sheet contains the entire shoulder. X2 $6A..$6E switch
    // tiles during the punch, exposing more of the hull below the pilot.
    // Work in right-facing crop coordinates, before mirroring. Row -1 is
    // the spare helmet row. A negative column means no pixel is submitted.
    internal static (int X, int Y) RabbitPunchSource(int image, ArmorParts part, int x, int y)
    {
        if (image is 9 or 16)
        {
            if (part == ArmorParts.Body && image == 16) return (x, y - 1);
            if (part is ArmorParts.None or ArmorParts.Helmet &&
                (y == 16 && x < 3 || y == 17 && x < 5)) return (-1, y);
            return (x, y);
        }

        if (part == ArmorParts.Body)
            return (x < (y == 17 ? 6 : y >= 15 ? 5 : 4) ? -1 : x, y);
        if (part == ArmorParts.Arms)
        {
            // OBJ $15 gives way to $1F on the last extension.
            return (image, y, x) switch
            {
                (10 or 17, 17, >= 17) => (-1, y),
                (11 or 18, 16, 13) => (x, 17),
                (11 or 18, 16, >= 16) or (11 or 18, 17, >= 13) => (-1, y),
                _ => (x, y)
            };
        }

        // The top 8x8 of image 18 sits one pixel farther back than
        // the rest of the head. The lower fist has a shorter last row.
        if (image == 18 && y is 0 or 1) return (x + 1, y);
        if (y < 13) return (x, y);
        int left = y switch { 13 => 4, 17 => 6, _ => 5 };
        int right = (image, y) switch
        {
            (11, 16) => part == ArmorParts.Helmet ? 13 : 12,
            (11, 17) when part == ArmorParts.None => 11,
            (18, 16) => 16,
            (10 or 17, 17) when x == 19 => 20,
            (_, 17) => 12,
            _ => 20
        };
        return (x < left || x >= right ? -1 : x, y);
    }

    private void BuildRabbitPunchFrames(SpriteSheet sheet)
    {
        foreach (int image in new[] { 9, 10, 11, 16, 17, 18 })
        foreach (var part in new[] { ArmorParts.None, ArmorParts.Helmet, ArmorParts.Arms, ArmorParts.Body })
        {
            var cell = image is 9 or 16 ? PilotCell.Windup : PilotCell.StrikeX2;
            var game = part == ArmorParts.None ? default : OriginalGame.X2;
            var frame = rideArmorPilotFrames[(cell, part, game, false)];
            if (frame.Texture is not { Format: Format.L8 } source) continue;
            // DX9 pads the original crop to a power of two.
            int width = frame.SourceBox.Width.Floor(), height = frame.SourceBox.Height.Floor();
            var texture = CreateEmptyTexture(width, height, Format.L8);
            try
            {
                var input = source.LockRectangle();
                try
                {
                    var output = texture.LockRectangle();
                    try
                    {
                        for (int y = 0; y < height; y++)
                        for (int x = 0; x < width; x++)
                        {
                            var (u, v) = RabbitPunchSource(image, part, x, y - 1);
                            byte ink = (uint)u < width && (uint)(v + 1) < height
                                ? Marshal.ReadByte(input.DataPointer, (v + 1) * input.Pitch + u) : (byte)0;
                            Marshal.WriteByte(output.DataPointer, y * output.Pitch + x, ink);
                        }
                    }
                    finally { texture.UnlockRectangle(); }
                }
                finally { source.UnlockRectangle(); }
                rabbitPunchFrames[(image, part)] = sheet.AddPreparedFrame(texture, frame.SourceBox, Box.EMPTY_BOX);
            }
            catch
            {
                texture.Dispose();
                throw;
            }
        }
    }
}
