using System;
using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Window = XSharp.Engine.Players.X3CapsuleDialogueWindowControl;

namespace XSharp.Engine.Demos;

/// <summary>
/// Project the ordinary X3 capsule window into the camera task's display
/// requests. The small-effect pass sees the previous text task. Its next
/// mask and new text request take effect at different scheduler boundaries.
/// </summary>
internal sealed class X3CapsuleWindowTask
{
    private readonly Window window = new();
    private readonly byte selector;
    private readonly byte[] shadow;
    private bool enabled;
    private int second;

    public Window.State State => window.Snapshot;
    public bool Active => window.Active;

    public X3CapsuleWindowTask(byte selector, ReadOnlySpan<byte> previousShadow)
    {
        if (selector >= 128 || previousShadow.Length != 80)
            throw new ArgumentException("Expected a capsule message and one complete window shadow.");
        this.selector = selector;
        shadow = previousShadow.ToArray();
    }

    public Window.Update Advance(Span<byte> scene, bool textRunning)
    {
        if (!Active)
            throw new InvalidOperationException("The window has already been released.");
        if (scene.Length != 8192)
            throw new ArgumentException("Expected the camera producer's low WRAM.", nameof(scene));
        if (scene[0xC4] != 0 || scene[0x8D1] != 0 || scene[0x8D8] != 0 || scene[0x60] != 0)
            throw new NotSupportedException("The window cannot overwrite a different display or text task.");
        if (textRunning && State.Phase != Window.Phase.WaitForText)
            throw new NotSupportedException("Expected the window to open before the message.");
        bool busy = scene[0x1F38] != 0;
        if (State.Phase == Window.Phase.WaitForFont && !busy)
            X3MessageClock.QueueFont(scene);

        // The NMI installed the preceding list before this actor ran.
        if (enabled)
        {
            scene[0xC4] = 0xC0;
            shadow.CopyTo(scene[0x902..]);
        }
        var update = window.Advance(new(ResourceBusy: busy, TextRunning: textRunning));
        if (update.BackupPalette || update.FinishPrinting)
            scene[0xA3] |= 4;
        if (update.PaletteResource.HasValue || update.RestorePreviousScene)
            scene[0xA1] = 1;
        if (update.BeginText)
        {
            // $00:E97B installs a fresh $E624 descriptor on the $01FF stack.
            scene[0x60] = scene[0x61] = 1;
            BinaryPrimitives.WriteUInt16LittleEndian(scene[0x62..], 0xE624);
            BinaryPrimitives.WriteUInt16LittleEndian(scene[0x66..], 0x1FF);
            scene[0x1F46] = selector;
            scene[0x1F47] = 1;
            scene[0x1F48] = 2;
            scene[0x1F49] = scene[0x1F4B] = 0;
        }
        if (update.Mask is { } mask)
        {
            second = Encode(shadow, mask, left: true);
            Encode(shadow.AsSpan(second), mask, left: false);
            enabled = true;
        }
        if (update.ClearMask)
            enabled = false;
        if (enabled)
        {
            Descriptor(scene[0x8D1..], 0x26, 0x902);
            Descriptor(scene[0x8D8..], 0x27, (ushort)(0x902 + second));
            shadow.CopyTo(scene[0x952..]);
        }
        return update;
    }

    private static void Descriptor(Span<byte> slot, byte register, ushort table)
    {
        slot[..7].Clear();
        slot[0] = 1;
        slot[2] = register;
        BinaryPrimitives.WriteUInt16LittleEndian(slot[3..], table);
    }

    // $02:FBDD leaves the bytes following the terminators untouched.
    // The negative left boundary at width zero is clamped to zero.
    private static int Encode(Span<byte> target, Window.Geometry mask, bool left)
    {
        byte outside = left ? (byte)255 : (byte)0;
        int x = left ? mask.CenterX - mask.HalfWidth : mask.CenterX + mask.HalfWidth;
        target[0] = (byte)(mask.CenterY - mask.HalfHeight);
        target[1] = outside;
        target[2] = (byte)(2 * mask.HalfHeight);
        target[3] = left && x >= 128 ? (byte)0 : (byte)x;
        int i = 4, tail = 224 - mask.CenterY - mask.HalfHeight;
        if (tail >= 128)
        {
            target[i++] = 127;
            target[i++] = outside;
            tail -= 127;
        }
        target[i++] = (byte)tail;
        target[i++] = outside;
        target[i++] = 0;
        return i;
    }
}
