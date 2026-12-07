using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace XSharp.Engine.Input;

/// <summary>Initial inventory is read during host initialization. Later discovery
/// runs off the frame thread and publishes complete snapshots on the caller's
/// next poll. This owns no active input handle and never runs simulation code.</summary>
public sealed class CachedJoystickDiscovery
{
    private readonly Func<IReadOnlyList<JoystickDevice>> initial, refresh;
    private readonly Func<Func<IReadOnlyList<JoystickDevice>>, Task<IReadOnlyList<JoystickDevice>>> schedule;
    private IReadOnlyList<JoystickDevice> snapshot;
    private Task<IReadOnlyList<JoystickDevice>> pending;

    public CachedJoystickDiscovery(Func<IReadOnlyList<JoystickDevice>> initial,
        Func<IReadOnlyList<JoystickDevice>> refresh) : this(initial, refresh, work => Task.Run(work)) { }

    internal CachedJoystickDiscovery(Func<IReadOnlyList<JoystickDevice>> initial,
        Func<IReadOnlyList<JoystickDevice>> refresh,
        Func<Func<IReadOnlyList<JoystickDevice>>, Task<IReadOnlyList<JoystickDevice>>> schedule)
    {
        this.initial = initial ?? throw new ArgumentNullException(nameof(initial));
        this.refresh = refresh ?? throw new ArgumentNullException(nameof(refresh));
        this.schedule = schedule ?? throw new ArgumentNullException(nameof(schedule));
    }

    /// <summary>Call only from the host/input thread. At most one refresh runs.
    /// A failed refresh is observed once; the last good inventory remains intact.</summary>
    public IReadOnlyList<JoystickDevice> ReadLatest()
    {
        if (snapshot == null) return snapshot = initial();
        if (pending is { IsCompleted: true })
        {
            var completed = pending;
            pending = null;
            snapshot = completed.GetAwaiter().GetResult();
        }
        pending ??= schedule(refresh);
        return snapshot;
    }
}
