using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using XSharp.Engine.Input;
using Xunit;

namespace XSharp.Tests;

public sealed class CachedJoystickDiscoveryTests
{
    [Fact]
    public void InitialInventoryIsSynchronousAndSlowRefreshNeverBlocksOrDuplicatesWork()
    {
        IReadOnlyList<JoystickDevice> original = [new("first", "First")], changed = [new("second", "Second")];
        var completion = new TaskCompletionSource<IReadOnlyList<JoystickDevice>>();
        int initialCalls = 0, schedules = 0, refreshCalls = 0;
        var inventory = new CachedJoystickDiscovery(() => { initialCalls++; return original; },
            () => { refreshCalls++; return changed; }, _ => { schedules++; return completion.Task; });
        Assert.Same(original, inventory.ReadLatest());
        Assert.Equal(0, schedules);
        for (int i = 0; i < 100; i++) Assert.Same(original, inventory.ReadLatest());
        Assert.Equal(1, initialCalls); Assert.Equal(1, schedules); Assert.Equal(0, refreshCalls);
        completion.SetResult(changed);
        Assert.Same(changed, inventory.ReadLatest());
        Assert.Equal(2, schedules);
    }

    [Fact]
    public void FailedRefreshIsReportedOnceAndRetainsTheLastGoodInventory()
    {
        IReadOnlyList<JoystickDevice> original = [new("first", "First")];
        var failed = new TaskCompletionSource<IReadOnlyList<JoystickDevice>>();
        var next = new TaskCompletionSource<IReadOnlyList<JoystickDevice>>();
        int schedules = 0;
        var inventory = new CachedJoystickDiscovery(() => original, () => [],
            _ => ++schedules == 1 ? failed.Task : next.Task);
        Assert.Same(original, inventory.ReadLatest()); Assert.Same(original, inventory.ReadLatest());
        failed.SetException(new InvalidOperationException("Unplug during discovery"));
        Assert.Throws<InvalidOperationException>(() => inventory.ReadLatest());
        Assert.Same(original, inventory.ReadLatest()); Assert.Equal(2, schedules);
        next.SetResult([]);
        Assert.Empty(inventory.ReadLatest());
    }

    [Fact]
    public void InitialDiscoveryFailureCanBeRetriedWithoutPublishingAnEmptyDisconnect()
    {
        int calls = 0;
        IReadOnlyList<JoystickDevice> attached = [new("one", "Controller")];
        var inventory = new CachedJoystickDiscovery(() => ++calls == 1 ? throw new InvalidOperationException("Busy") : attached,
            () => attached, _ => throw new Exception("No refresh before initial discovery"));
        Assert.Throws<InvalidOperationException>(() => inventory.ReadLatest());
        Assert.Same(attached, inventory.ReadLatest()); Assert.Equal(2, calls);
    }
}
