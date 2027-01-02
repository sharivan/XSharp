using System;
using System.Collections.Generic;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using PlayerEntity = XSharp.Engine.Entities.Player;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private readonly Dictionary<(PilotCell, ArmorParts, OriginalGame, bool), SpriteSheet.Frame> rideArmorPilotFrames = new();

    private RideArmorPilotPalette? x2PilotPalette;

    // X2 OBJ1 at $05:B100 uses slot 1 for #702008. The X2 pilot cells
    // also contain both shared whites (1 and 13). Keep the extra swatch
    // private to those crops so the ordinary player and effects retain
    // their original 32 entries, including transparent slot 16.
    internal sealed class RideArmorPilotPalette(Palette target, Palette normal)
    {
        internal Palette Target { get; } = target;
        private Palette? source;
        private long revision;
        private bool rabbit;

        internal Palette? Apply(Palette? current, bool rabbitHighlights = false)
        {
            if (current == null) return null;
            if (current == source && current.ContentRevision == revision && rabbit == rabbitHighlights) return Target;
            Span<Color> colors = stackalloc Color[17];
            colors.Clear();
            current.CopyColors(colors[..System.Math.Min(16, current.Capacity)]);
            // A weapon or flash palette still owns the native color.
            colors[16] = current == normal && colors[1] == PlayerEntity.PALETTE[1]
                ? new Color(112, 32, 8, 255) : colors[1];
            // The shared sheet needs two distinct whites during indexing.
            // Rabbit OBJ1 displays both as $9D, retaining $91 for the brown.
            if (rabbitHighlights) colors[1] = colors[13];
            rabbit = rabbitHighlights;
            Target.SetColors(0, colors);
            source = current;
            revision = current.ContentRevision;
            return Target;
        }
    }

    internal Palette? RideArmorPilotColors(PlayerEntity player, OriginalGame vehicle, OriginalGame? part)
    {
        var palette = WorldSpritePalette(player);
        // Start from the shared row so slot 16 can hold X2's armor shade.
        if (palette?.Name == X2BusterPalette)
            palette = GetPaletteByName(PlayerProfile.NormalPaletteName);
        bool rabbit = vehicle == OriginalGame.X2 && PlayerProfile.SourceGame == OriginalGame.X2;
        return part == OriginalGame.X2 || rabbit && part == null
            ? x2PilotPalette?.Apply(palette, rabbit) ?? palette
            : palette;
    }

    private void DisposeRideArmorPilotGraphics()
    {
        rideArmorPilotFrames.Clear();
        rabbitPunchFrames.Clear();
        x2PilotPalette?.Target.Dispose();
        x2PilotPalette = null;
    }

    private void BuildRideArmorPilotGraphics(SpriteSheet armor)
    {
        DisposeRideArmorPilotGraphics();
        if (armor.CurrentPalette is { } normal)
        {
            // Match the 256-wide shader lookup without registering another
            // named palette in snapshots or allocating textures at draw time.
            var target = CreatePalette(CreateEmptyTexture(256, 1, Format.A8R8G8B8), -1, "X2 Ride Armor pilot", 17);
            x2PilotPalette = new(target, normal);
            x2PilotPalette.Apply(normal);
        }

        // The six upper-body cells occupy rows 306..323 of X.png. Retain
        // row 305 for the taller helmets. Their X3 equipment column begins
        // 946 pixels after the blue cell, one pixel before the panel offset
        // used by the general pose cropper. The boots row is empty here.
        foreach (var (cell, x, width, pivot) in new[]
        {
            (PilotCell.Narrow, 306, 18, 7),
            (PilotCell.Middle, 330, 20, 8),
            (PilotCell.Wide, 355, 22, 9),
            (PilotCell.Windup, 383, 17, 8),
            (PilotCell.StrikeX2, 405, 20, 8),
            (PilotCell.StrikeX3, 438, 22, 10)
        })
        {
            Add(ArmorParts.None, default, 0, 0);
            foreach (var game in new[] { OriginalGame.X1, OriginalGame.X2, OriginalGame.X3 })
            {
                int column = game switch { OriginalGame.X1 => 0, OriginalGame.X2 => 473, _ => 946 };
                Add(ArmorParts.Helmet, game, column, 369);
                Add(ArmorParts.Arms, game, column, 738);
                Add(ArmorParts.Body, game, column, 1476);
                if (cell == PilotCell.Narrow && game == OriginalGame.X3)
                {
                    // $6C/$6D images 25 and 46. The three leading columns
                    // on the arm row belong to the stationary underlay.
                    Add(ArmorParts.Arms, game, column, 738, shifted: true, trim: 3);
                    Add(ArmorParts.Body, game, column, 1476, shifted: true);
                }
            }

            void Add(ArmorParts part, OriginalGame game, int column, int row, bool shifted = false, int trim = 0)
            {
                var crop = new Box(x + pivot + column + (shifted ? 1 : 0), 306 + row,
                    x + column + trim, 305 + row, width - trim, 19);
                var shared = armor.CurrentPalette;
                try
                {
                    if (game == OriginalGame.X2 && x2PilotPalette != null)
                        armor.CurrentPalette = x2PilotPalette.Target;
                    var frame = armor.AddFrame(crop, Box.EMPTY_BOX);
                    frame.SourceBox = crop;
                    // OBJ1 $98 is visible at the bottom of the rear arm
                    // in all three walk cells, including the arms-only suit.
                    if (game == OriginalGame.X2 && part == ArmorParts.Arms &&
                        cell is PilotCell.Narrow or PilotCell.Middle or PilotCell.Wide &&
                        frame.Texture is { Format: Format.L8, Width: >= 3, Height: >= 19 } texture)
                    {
                        var pixels = texture.LockRectangle();
                        try { System.Runtime.InteropServices.Marshal.WriteByte(pixels.DataPointer, 18 * pixels.Pitch + 2, 8); }
                        finally { texture.UnlockRectangle(); }
                    }
                    rideArmorPilotFrames[(cell, part, game, shifted)] = frame;
                }
                finally { armor.CurrentPalette = shared; }
            }
        }
        if (armor.CurrentTexture != null) BuildRabbitPunchFrames(armor);
    }

    internal bool TryGetRideArmorPilotLayers(PilotCell cell, ArmorLoadout equipment, out ArmorRenderLayers result,
        bool shiftShoulders = false, int rabbitImage = -1)
    {
        result = default;
        if (!rideArmorPilotFrames.TryGetValue((cell, ArmorParts.None, default, false), out var blue))
            return false;
        if (rabbitPunchFrames.TryGetValue((rabbitImage, ArmorParts.None), out var punch) &&
            equipment.Helmet is null or { Game: OriginalGame.X2 } &&
            equipment.Arms is null or { Game: OriginalGame.X2 } &&
            equipment.Body is null or { Game: OriginalGame.X2 })
        {
            SpriteSheet.Frame Part(ArmorParts slot) =>
                equipment.Get(slot) == null ? null : rabbitPunchFrames[(rabbitImage, slot)];
            result = new(Part(ArmorParts.Helmet) ?? punch, Part(ArmorParts.Arms), null, Part(ArmorParts.Body));
            return true;
        }
        SpriteSheet.Frame Layer(ArmorParts slot)
        {
            if (equipment.Get(slot) is not { } part) return null;
            bool shifted = shiftShoulders && cell == PilotCell.Narrow && part.Game == OriginalGame.X3 &&
                slot is ArmorParts.Arms or ArmorParts.Body;
            return rideArmorPilotFrames[(cell, slot, part.Game, shifted)];
        }
        result = new(Layer(ArmorParts.Helmet) ?? blue, Layer(ArmorParts.Arms), null, Layer(ArmorParts.Body));
        return true;
    }
}
