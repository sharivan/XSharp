using System;

namespace XSharp.Engine.Menus;

/// <summary>Native menu UI writes are queued by the CPU and become visible at the next NMI.
/// Keeping the front and queued views separate also preserves the final reserve/selection update.</summary>
public sealed class NativePauseMenuVideo
{
    public readonly record struct Frame(NativePauseMenuView View, bool ShowsEquipment, int Brightness);
    public Frame Front
    {
        get; private set;
    }
    public Frame Queued
    {
        get; private set;
    }
    public NativePauseMenuVideo(Frame front, Frame queued) => Restore(front, queued);
    public void Advance()
    {
        Front = Queued;
    }

    public void Queue(Frame frame, bool retainQueuedCursor = false, bool updateHdma = true)
    {
        Validate(frame);
        // X2 $00:C65C..C6BF copies the previous window table into the
        // active HDMA buffer before rebuilding the alternate one. Palettes,
        // labels and the logical cursor do not share this additional NMI.
        if (frame.View is X2PauseMenuView view && Queued.View is X2PauseMenuView previous)
            frame = frame with
            {
                View = view with
                {
                    HdmaCursor = updateHdma ? previous.Cursor :
                previous.HdmaCursor < 0 ? previous.Cursor : previous.HdmaCursor
                }
            };
        Queued = retainQueuedCursor ? frame with
        {
            View = frame.View with
            {
                Cursor = Queued.View.Cursor
            }
        } : frame;
    }
    public void Restore(Frame front, Frame queued)
    {
        Validate(front);
        Validate(queued);
        if (front.View.GetType() != queued.View.GetType())
            throw new ArgumentException("Mixed native menu video families.");
        Front = front;
        Queued = queued;
    }
    private static void Validate(Frame frame)
    {
        if (frame.View == null || (uint) frame.Brightness > 15)
            throw new ArgumentException("Invalid native menu video frame.");
    }
}
