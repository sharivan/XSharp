using System;
using System.Collections.Generic;
using XSharp.Graphics.Snes;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>Prepared native BG3 glyph layer for the ordinary/Hadouken X1 capsule text.
/// Loading/validation belongs to level precache. The host applies the separate
/// window mask and scene composition; no replacement system font is used.</summary>
[Serializable]
public sealed class X1CapsuleDialogueCanvas
{
    public const int Width = 256, Height = 224, TileCount = 256;
    private readonly byte[] vram = new byte[65536];
    private readonly uint[] palette;
    // The Intro displays BG3 starting at PPU scanline 1. Keep this
    // separate from the task's saved scroll register.
    public int FirstScanline { get; init; }
    public ushort ScrollOffset { get; private set; }

    public X1CapsuleDialogueCanvas(ReadOnlySpan<byte> font, ReadOnlySpan<byte> textPalette)
    {
        if (font.Length != TileCount * 16 || textPalette.Length != 64)
            throw new ArgumentException("Expected the native256-tile 2bpp font and32-color text palette.");
        font.CopyTo(vram);
        byte[] cgram = new byte[512]; textPalette.CopyTo(cgram);
        palette = SnesTileRenderer.Palette(cgram);
    }

    public void Apply(IReadOnlyList<X1CapsuleDialogueTextControl.Command> commands)
    {
        ArgumentNullException.ThrowIfNull(commands);
        // Reject a malformed command batch before modifying any saved surface state.
        foreach (var command in commands)
        {
            bool valid = command.Kind switch
            {
                X1CapsuleDialogueTextControl.CommandKind.Scroll => command.Address == 0,
                X1CapsuleDialogueTextControl.CommandKind.WriteTile => command.Address is >= 0x800 and < 0x1000 && (command.Value & 1023) < TileCount,
                X1CapsuleDialogueTextControl.CommandKind.ClearRow => command.Address is >= 0x800 and <= 0xFE0 && (command.Address & 31) == 0,
                _ => false
            };
            if (!valid) throw new ArgumentException("Invalid native capsule text drawing command.", nameof(commands));
        }
        foreach (var command in commands)
            switch (command.Kind)
            {
                case X1CapsuleDialogueTextControl.CommandKind.Scroll:
                    ScrollOffset = command.Value; break;
                case X1CapsuleDialogueTextControl.CommandKind.ClearRow:
                    Array.Clear(vram, command.Address * 2, 64); break;
                case X1CapsuleDialogueTextControl.CommandKind.WriteTile:
                    vram[command.Address * 2] = (byte)command.Value;
                    vram[command.Address * 2 + 1] = (byte)(command.Value >> 8); break;
            }
    }

    /// <summary>Render a transparent native-sized glyph layer. A reusable caller
    /// buffer avoids allocating a new image on each simulation/render update.</summary>
    public void Render(Span<uint> pixels)
    {
        if (pixels.Length != Width * Height) throw new ArgumentException("Expected a256x224 glyph buffer.", nameof(pixels));
        pixels.Clear();
        SnesTileRenderer.Background(pixels, Width, Height, vram, palette,
            new SnesTileLayer(0x1000, 0, 2, ScrollY: ScrollOffset + FirstScanline, Tall: true));
    }

    /// <summary>Compose the native rectangular window over the scene. WH0/WH1
    /// include both horizontal edges; the HDMA middle span has2*half-height rows.
    /// The host positions this native surface in its chosen viewport layout.</summary>
    public void RenderWindow(Span<uint> pixels, X1CapsuleDialogueWindowControl.Geometry? window)
    {
        Render(pixels);
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                int index = y * Width + x;
                bool inside = window is { } box && y >= box.CenterY - box.HalfHeight && y < box.CenterY + box.HalfHeight &&
                    x >= box.CenterX - box.HalfWidth && x <= box.CenterX + box.HalfWidth;
                if (!inside) pixels[index] = 0;
                else if (pixels[index] == 0) pixels[index] = 0xFF000000;
            }
    }
}
