using System;

namespace XSharp.Engine.Entities.Logical;

/// <summary>Keep the foreground composition active independently of streamed crossing lines.</summary>
[Entity("env_foreground_blend")]
public sealed class ForegroundBlend : LogicalEntity
{
    [Property] public bool Active { get; set; }

    /// <summary>Use high-priority background tiles over the lower foreground and actors.</summary>
    [Property] public bool BlendUpperBackground { get; set; }

    [Input] public void StartBlend() => Active = true;
    [Input] public void StopBlend() => Active = false;

    // The subscreen contributes only where an object is present. Average in
    // five-bit space before expanding to eight bits, without saturating first.
    internal static void Composite(Span<int> foreground, ReadOnlySpan<int> objects)
    {
        for (int i = 0; i < foreground.Length; i++)
        {
            uint obj = (uint)objects[i];
            if ((obj >> 24) == 0) continue;
            uint tile = (uint)foreground[i];
            if ((tile >> 24) == 0)
            {
                foreground[i] = objects[i];
                continue;
            }
            uint sum = ((obj >> 3) & 0x1F1F1Fu) + ((tile >> 3) & 0x1F1F1Fu);
            uint half = (sum >> 1) & 0x1F1F1Fu;
            foreground[i] = unchecked((int)(0xFF000000u | (half << 3) | ((half >> 2) & 0x070707u)));
        }
    }
}
