using System;
using System.Collections.Generic;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Players;

/// <summary>Source rectangles in the existing trilogy atlas. The atlas explicitly
/// specifies base/helmet, arms, boots, then body as its bottom-to-top layer order.</summary>
public static class ArmorSpriteAtlas
{
    public static bool TrySource(Box source, ArmorParts slot, OriginalGame game, out Box result)
    {
        return TrySource(source, slot, game, out result, PoseCell(source, Array.Empty<Box>()));
    }

    /// <summary>Allows protruding armor inside its packed pose cell. A blind halo
    /// crosses into neighboring poses in the dash/landing rows of this atlas.</summary>
    public static Box PoseCell(Box source, IEnumerable<Box> poses)
    {
        int left = source.Left.Floor() - 4, top = source.Top.Floor() - 4;
        int right = source.Right.Floor() + 4, bottom = source.Bottom.Floor() + 4;
        foreach (var other in poses)
        {
            if (other.Left == source.Left && other.Top == source.Top && other.Right == source.Right && other.Bottom == source.Bottom)
                continue;
            if (other.Top < source.Bottom && other.Bottom > source.Top)
            {
                if (other.Right <= source.Left)
                    left = System.Math.Max(left, (source.Left.Floor() + other.Right.Floor() + 1) / 2);
                if (other.Left >= source.Right)
                    right = System.Math.Min(right, (source.Right.Floor() + other.Left.Floor()) / 2);
            }
            if (other.Left < source.Right && other.Right > source.Left)
            {
                if (other.Bottom <= source.Top)
                    top = System.Math.Max(top, (source.Top.Floor() + other.Bottom.Floor() + 1) / 2);
                if (other.Top >= source.Bottom)
                    bottom = System.Math.Min(bottom, (source.Bottom.Floor() + other.Top.Floor()) / 2);
            }
        }
        // Common panels end at369; the next row contains another complete pose
        // family rather than transparent padding.
        if (source.Left >= 0 && source.Right <= 473 && source.Top >= 0 && source.Bottom < 369)
        {
            left = System.Math.Max(0, left);
            right = System.Math.Min(473, right);
            top = System.Math.Max(0, top);
            bottom = System.Math.Min(369, bottom);
        }
        return new Box(left, top, right - left, bottom - top);
    }

    public static bool TrySource(Box source, ArmorParts slot, OriginalGame game, out Box result, Box poseCell)
    {
        int family = (int) game;
        int layer = slot switch
        {
            ArmorParts.Helmet => 0,
            ArmorParts.Arms => 1,
            ArmorParts.Legs => 2,
            ArmorParts.Body => 3,
            _ => -1
        };
        if (family is < 0 or > 2)
            throw new ArgumentOutOfRangeException(nameof(game));
        if (layer < 0)
            throw new ArgumentOutOfRangeException(nameof(slot));
        if (source.Width <= 0 || source.Height <= 0)
        {
            result = default;
            return false;
        }
        int x = source.Left.Floor(), y = source.Top.Floor();
        int column = family switch
        {
            0 => 0,
            1 => 473,
            _ => 947
        };
        Vector offset;
        if (x >= 0 && x < 473 && y >= 0 && source.Bottom < 369)
        {
            offset = (column, (layer + 1) * 369);
            // Armor extends differently for each family/part. Shared blue-pose
            // midpoints can cut a boot while still including a neighbor's arm.
            // Reviewed packing cells retain whole owned components and exclude
            // other poses, without changing the source pivot.
            if (CommonArmorCrops.TryGet(source, slot, game, out var reviewed))
                poseCell = reviewed;
        }
        else
        {
            // Specific poses have a shared local layout inside their family panels.
            int sourceColumn, sourceTop;
            if (x >= 473 && x < 947 && y < 141)
            {
                sourceColumn = 473;
                sourceTop = 0;
            }
            else if (x >= 473 && x < 947 && y >= 141 && source.Bottom < 342)
            {
                sourceColumn = 473;
                sourceTop = 141;
            }
            else if (x >= 947 && x < 1420 && y >= 0 && source.Bottom < 362)
            {
                sourceColumn = 947;
                sourceTop = 0;
            }
            else
            {
                result = default;
                return false;
            }
            int panelHeight = family switch
            {
                0 => 141,
                1 => 201,
                _ => 362
            };
            if (y - sourceTop + source.Height >= panelHeight)
            {
                result = default;
                return false;
            }
            offset = (column - sourceColumn, 1845 + layer * panelHeight - sourceTop);
            // The damage row uses X2 coordinates in X[small]. Its equivalents
            // in X.png have different gutters, even for otherwise identical poses.
            if (sourceColumn == 473 && sourceTop == 141 && y >= 149 && source.Bottom <= 197)
            {
                int localX = x - sourceColumn;
                int left = family switch
                {
                    0 => localX switch
                    {
                        5 => 5, 36 => 36, 70 => 71, 105 => 108, 143 => 147,
                        181 => 184, 219 => 222, 254 => 257, 297 => 294, 331 => 333,
                        _ => localX
                    },
                    1 => localX,
                    _ => localX + 4
                };
                offset += new Vector(left - localX, family == 0 ? -3 : 0);
                poseCell = source;
            }
            // The X2 helmet extends a row above the blue wall-shot poses.
            if (family == 1 && layer == 0 && y == 241 && x is 867 or 911)
                poseCell = new Box(x, y - 1, source.Width, source.Height + 1);
        }
        result = new Box(source.Origin + offset, poseCell.LeftTop - source.Origin, poseCell.RightBottom - source.Origin);
        return true;
    }
}
