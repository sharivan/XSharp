using System;
using System.Buffers.Binary;
using XSharp.Gameplay;

namespace XSharp.Engine.Parity;

// $02:D58A, D5AB, D5DA, D611 and D636 respectively.
internal enum X3WindowKind : byte { Lifetime, WideLifetime, Padded, Large, Ordinary }

internal readonly record struct X3ActorWindowClock(X3WindowKind Kind, ushort Page, ushort X, ushort Y,
    ushort CameraX, ushort CameraY, byte Margin, byte Priority)
{
    /// <summary>Return the lifetime or visibility decision. Only submission
    /// entries can append a pointer to one of the six sprite lists.</summary>
    public bool Advance(Span<byte> ram, out int clocks)
    {
        int penalty = (Page & 255) == 0 ? 0 : 6;
        int xMargin = Kind switch
        {
            X3WindowKind.Lifetime => 64,
            X3WindowKind.WideLifetime or X3WindowKind.Padded => Margin,
            X3WindowKind.Large => 96,
            X3WindowKind.Ordinary => 32,
            _ => throw new ArgumentOutOfRangeException(nameof(Kind))
        };
        bool insideX = X3ActorWindow.Contains(X, CameraX, 256, xMargin);
        if (Kind is X3WindowKind.Lifetime or X3WindowKind.WideLifetime)
        {
            clocks = (insideX ? 400 + 2 * penalty : 258 + penalty)
                + (Kind == X3WindowKind.WideLifetime ? 188 : 0);
            return insideX && X3ActorWindow.Contains(Y, CameraY, 224, 64);
        }

        // $D60A deliberately compares Y against the width stored at $04.
        bool square = Kind == X3WindowKind.Padded;
        if (!insideX)
        {
            clocks = (square ? 548 : 282) + 2 * penalty;
            return false;
        }
        if (!X3ActorWindow.Contains(Y, CameraY, square ? 256 : 224, Kind == X3WindowKind.Large ? 80 : xMargin))
        {
            clocks = (square ? 760 : 440) + 3 * penalty;
            return false;
        }

        // $D65B sets +0E before examining priority or list capacity.
        // $0C points to an RTL, negative selectors use the first list.
        clocks = (square ? 874 : 576) + 4 * penalty;
        if (Priority == 12) return true;
        if (Priority >= 128) clocks += 10;
        int group = Priority switch
        {
            >= 128 or 10 => 0,
            0 or 2 or 4 or 6 or 8 => 1 + Priority / 2,
            _ => throw new NotSupportedException("Unknown X3 sprite list selector.")
        };
        ref byte count = ref ram[0xE8 + group];
        if (count >= 32)
        {
            clocks += 70;
            return true;
        }
        BinaryPrimitives.WriteUInt16LittleEndian(ram[(0x700 + group * 64 + count * 2)..], Page);
        count++;
        clocks += 242;
        return true;
    }
}
