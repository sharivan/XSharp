using System;
using System.Buffers.Binary;
using System.IO;
using XSharp.Engine.Entities.HUD;
using XSharp.Graphics;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal CountdownData VileTimerData { get; private set; }

    internal void PrecacheVileCountdown()
    {
        if (GetSpriteSheetByName(nameof(VileCountdown)) != null) return;
        using var stream = OpenAssetForPrecache("Objects/X3/VileCountdown.bin");
        VileTimerData = new CountdownData(stream);
        var frames = new NativeObjectArt.Frame[10];
        for (int digit = 0; digit < frames.Length; digit++)
            frames[digit] = VileTimerData.ReadDigit(digit);
        UploadObjectGroup(CreateSpriteSheet(nameof(VileCountdown), true, true), new("Original", frames));
    }

    internal sealed class CountdownData
    {
        private readonly byte[] bytes = new byte[320 + 114 + 224 + 100];

        internal CountdownData(Stream stream) => stream.ReadExactly(bytes);

        private int Word(int address) =>
            BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(320 + address - 0xC6FC));

        // $05:C30D reads the first zero color after the last alarm as a final cue.
        internal bool Alarm(int index, int remaining) => index <= 25 && Word(0xC73C + index * 2) == remaining;
        internal bool ChangeColor(int index, int remaining) => index < 32 && Word(0xC6FC + index * 2) == remaining;

        internal void Tint(Span<Color> colors, int steps)
        {
            // $02:E016 advances each CGRAM component one unit per step.
            int Approach(int from, int to) => System.Math.Clamp(to & 31, (from >> 3) - steps, (from >> 3) + steps) << 3;
            for (int i = 16; i < 128; i++)
            {
                int target = Word(0xC76E + 2 * (i - 16));
                var c = colors[i];
                if (c.A != 0)
                    colors[i] = new Color(Approach(c.R, target), Approach(c.G, target >> 5),
                        Approach(c.B, target >> 10), c.A);
            }
        }

        internal NativeObjectArt.Frame ReadDigit(int digit)
        {
            // Stage 09 BG3 row zero, CGRAM $77BB / $7ACC / $18A5, packed
            // for the BGRA object atlas. The transfer selects tiles, not colors.
            ReadOnlySpan<uint> palette = [0, 0xFFD8E8E8, 0xFF60B0F0, 0xFF282830];
            int transfer = Word(0xC84E + digit * 2);
            int[] pixels = new int[128];
            for (int y = 0; y < 16; y++)
            {
                int tile = Word(transfer + 3 + 2 * (y / 8)) & 0x3FF;
                int row = (tile - 0x10) * 16 + (y % 8) * 2;
                for (int x = 0; x < 8; x++)
                {
                    int shift = 7 - x;
                    int color = ((bytes[row] >> shift) & 1) | (((bytes[row + 1] >> shift) & 1) << 1);
                    pixels[y * 8 + x] = unchecked((int)palette[color]);
                }
            }
            return new(0, 0, 8, 16, pixels);
        }
    }
}
