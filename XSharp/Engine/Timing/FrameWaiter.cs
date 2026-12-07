using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace XSharp.Engine.Timing;

/// <summary>Waits on Windows' high-resolution timer when available, leaving only
/// the final fraction to the monotonic clock. Unlike Sleep(milliseconds), this
/// does not round a frame's remainder up to the system's coarse timer interval.</summary>
internal sealed class FrameWaiter : IDisposable
{
    private SafeWaitHandle timer;

    public FrameWaiter()
    {
        if (OperatingSystem.IsWindows())
        {
            timer = CreateWaitableTimerExW(IntPtr.Zero, null, 2, 0x1F0003);
            if (timer.IsInvalid) { timer.Dispose(); timer = null; }
        }
    }

    public void Wait(Stopwatch clock, FrameDeadlineClock deadline)
    {
        long remaining;
        while ((remaining = deadline.Remaining(clock.ElapsedTicks)) > 0)
        {
            // Wake slightly early to absorb scheduler latency without spending
            // an entire frame spinning. Unsupported systems retain a fallback.
            long sleepTicks = remaining - Stopwatch.Frequency / 2000;
            if (sleepTicks > Stopwatch.Frequency / 1000 && timer != null)
            {
                long due = -System.Math.Max(1, sleepTicks * 10_000_000 / Stopwatch.Frequency);
                if (SetWaitableTimer(timer, ref due, 0, IntPtr.Zero, IntPtr.Zero, false))
                    WaitForSingleObject(timer, uint.MaxValue);
                else { timer.Dispose(); timer = null; }
            }
            else if (sleepTicks > Stopwatch.Frequency / 500) Thread.Sleep(1);
            else Thread.SpinWait(64);
        }
    }

    public void Dispose() => timer?.Dispose();

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern SafeWaitHandle CreateWaitableTimerExW(IntPtr attributes, string name, uint flags, uint access);
    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWaitableTimer(SafeWaitHandle timer, ref long due, int period,
        IntPtr completion, IntPtr argument, [MarshalAs(UnmanagedType.Bool)] bool resume);
    [DllImport("kernel32.dll")]
    private static extern uint WaitForSingleObject(SafeWaitHandle handle, uint milliseconds);
}
